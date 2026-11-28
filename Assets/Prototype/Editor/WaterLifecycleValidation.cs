using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
namespace Aquarius.Prototype.Editor
{
    public static class WaterLifecycleValidation
    {
        static void Need(bool valid,string message){if(!valid)throw new InvalidOperationException(message);}
        static List<WaterStream.Droplet> Drops(WaterStream water)=>(List<WaterStream.Droplet>)water.Droplets;
        [MenuItem("Aquarius/Iteration 03/Validate Water Lifecycle")]
        public static void RunAll()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            string previous=SceneManager.GetActiveScene().path;
            try{RunLiquid();RunIce();RunUnderfoot();RunScene();EnvironmentalOnboardingValidation.Run();}
            finally{if(!Application.isBatchMode&&!string.IsNullOrEmpty(previous))EditorSceneManager.OpenScene(previous);}
        }
        public static void RunScene()
        {
            EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);
            var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();
            try{
                int labels=0;foreach(var text in UnityEngine.Object.FindObjectsByType<TextMesh>(FindObjectsInactive.Include,FindObjectsSortMode.None))
                    if(text.text=="START"||text.text=="WATER"){labels++;Need(!text.gameObject.activeInHierarchy,"Legacy instruction still visible");}
                Need(labels==3,"Legacy label count changed unexpectedly");
                Need(UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>()!=null,"Contextual onboarding lost");
                Need(water.expireLooseWater&&water.expireFrozenWater&&!water.reclaimAutomaticallyExpiredIce,"Saved lifecycle flags wrong");
                var tutorial=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>();
                Need(Mathf.Approximately(water.GetFrozenLifetime(tutorial.puddle.transform.position),60)&&Mathf.Approximately(water.GetFrozenLifetime(new Vector3(1800,3,1800)),30),"Tutorial and outdoor ice lifetimes not independent");
                water.BeginSource(tutorial.puddle.transform.position+Vector3.up);for(int i=0;i<180;i++)water.SimulateStep(1f/90);water.Release();
                Need(water.Droplets.Count>0&&Mathf.Approximately(water.Droplets[0].looseLifetime,30),"Tutorial liquid lifetime not applied");
                File.WriteAllText("lifecycle-scene-validation.txt","PASS: 3 legacy START/WATER labels inactive; contextual onboarding retained; saved defaults; tutorial 30 s loose/60 s ice and outdoor 15/30 s.");
            }catch(Exception e){File.WriteAllText("lifecycle-scene-validation.txt","FAIL: "+e);Debug.LogException(e);}finally{water.ResetWater();}
        }
        public static void RunUnderfoot()
        {
            EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);
            var motor=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();water.ResetWater();water.magneticGathering=false;
            typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(motor,null);
            var actions=(UnityEngine.InputSystem.InputActionAsset)typeof(FirstPersonMotor).GetField("actions",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(motor);
            var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=new Vector3(1500,-.1f,1500);floor.transform.localScale=new Vector3(50,.2f,50);Physics.SyncTransforms();
            var origin=new Vector3(1500,0,1500);var capsule=motor.GetComponent<CharacterController>();
            try{
                foreach(string state in new[]{"standing","moving","falling"}){
                    water.ResetWater();float foot=state=="falling"?.4f:.03f;
                    Place(motor,origin+Vector3.up*foot);SetVelocity(motor,state=="falling"?-12:0,state=="moving"?Vector3.forward*3:Vector3.zero);
                    HeldPatch(water,origin+Vector3.up*(foot+.045f));Vector3 before=motor.transform.position;
                    Need(water.FreezeHeld(),state+" underfoot freeze failed: "+water.FreezeMessage);
                    float lift=motor.transform.position.y-before.y;Need(lift>0&&lift<=water.GetComponent<WaterIceSurface>().maximumUnderfootLift+.001f,state+" unbounded/no support adjustment");
                    Need((float)typeof(FirstPersonMotor).GetField("verticalVelocity",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(motor)>=0,"Falling velocity not stopped on new support");
                    var solid=water.FrozenStructures[0];Need(solid.IsSolid,"New underfoot ice is not solid");
                    if(state=="moving")Need(((Vector3)typeof(FirstPersonMotor).GetField("horizontalVelocity",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(motor)).z>2.9f,"Support erased horizontal motion");
                    for(int i=0;i<12;i++)motor.SimulateMovement(state=="moving"?Vector2.up:Vector2.zero,false,1f/60);
                    Need(motor.transform.position.y>origin.y+foot,"Player fell through supporting ice");
                    float baseY=motor.transform.position.y;motor.SimulateMovement(Vector2.zero,true,1f/60);
                    for(int i=0;i<20;i++)motor.SimulateMovement(Vector2.zero,false,1f/60);
                    Need(motor.transform.position.y>baseY+.6f,"Cannot jump from new supporting ice");
                    solid.AdvanceLifetime(solid.Lifetime+.1f);Need(water.FrozenCount==0,"Occupied ice did not expire");
                    for(int i=0;i<180;i++)motor.SimulateMovement(Vector2.zero,false,1f/60);
                    Need(Mathf.Abs(motor.transform.position.y-origin.y)<.12f,"Fall from expired ice not recovered by normal ground collision");
                }
                water.ResetWater();Place(motor,origin+Vector3.up*.03f);SetVelocity(motor,0,Vector3.zero);
                var ceiling=GameObject.CreatePrimitive(PrimitiveType.Cube);ceiling.transform.position=origin+new Vector3(0,1.88f,0);ceiling.transform.localScale=new Vector3(3,.1f,3);Physics.SyncTransforms();
                HeldPatch(water,origin+Vector3.up*.075f);Vector3 unchanged=motor.transform.position;
                Need(!water.FreezeHeld()&&water.FrozenCount==0&&Vector3.Distance(unchanged,motor.transform.position)<.001f,"Low-ceiling freeze clipped/moved player");UnityEngine.Object.DestroyImmediate(ceiling);
                water.ResetWater();Place(motor,origin+Vector3.up*.03f);HeldPatch(water,origin+Vector3.up*.65f);unchanged=motor.transform.position;
                Need(!water.FreezeHeld()&&Vector3.Distance(unchanged,motor.transform.position)<.001f,"Body-level freeze accepted or teleported player");
                water.ResetWater();Place(motor,origin+Vector3.up*.03f);water.GetComponent<WaterIceSurface>().allowUnderfootFreezing=false;HeldPatch(water,origin+Vector3.up*.075f);
                Need(!water.FreezeHeld(),"Underfoot toggle did not restore old guard");water.GetComponent<WaterIceSurface>().allowUnderfootFreezing=true;
                water.ResetWater();Place(motor,origin+Vector3.right*10+Vector3.up*3);var ledgeIce=CreateIce(water,origin+Vector3.up*.9f);var bounds=ledgeIce.Surface.Collision.bounds;
                Place(motor,new Vector3(origin.x,.35f,bounds.min.z-.36f));SetVelocity(motor,0,Vector3.zero);var ledge=motor.GetComponent<PlayerLedgeClimb>();
                Need(ledge.TryBegin(Vector2.up,0,.3f),"Ledge assistance no longer accepts ice");ledgeIce.AdvanceLifetime(ledgeIce.Lifetime+.1f);ledge.Advance(.02f);Need(!ledge.IsClimbing,"Climb did not cancel when support expired");
                water.ResetWater();motor.ResetPlayer();
                File.WriteAllText("lifecycle-underfoot-validation.txt","PASS: actual FreezeHeld beneath standing/moving/falling capsule; bounded lift/no launch; horizontal momentum preserved; support and jumping; low headroom/body-level geometry rejected without movement; optional old guard; ice expiration removes support and normal falling resumes; ledge climb cancels when support expires.");
            }catch(Exception e){File.WriteAllText("lifecycle-underfoot-validation.txt","FAIL: "+e);Debug.LogException(e);}finally{water.ResetWater();if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);}
        }
        static void Place(FirstPersonMotor motor,Vector3 at)
        {var capsule=motor.GetComponent<CharacterController>();capsule.enabled=false;motor.transform.SetPositionAndRotation(at,Quaternion.identity);capsule.enabled=true;Physics.SyncTransforms();capsule.Move(Vector3.up*.001f);motor.GetComponent<PlayerLedgeClimb>()?.Cancel();}
        static void SetVelocity(FirstPersonMotor motor,float vertical,Vector3 horizontal)
        {typeof(FirstPersonMotor).GetField("verticalVelocity",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(motor,vertical);typeof(FirstPersonMotor).GetField("horizontalVelocity",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(motor,horizontal);}
        static void HeldPatch(WaterStream water,Vector3 centre)
        {
            water.BeginSource(centre+Vector3.up*3);for(int i=0;i<180;i++)water.SimulateStep(1f/90);
            var list=Drops(water);Need(list.Count==160&&water.SelectedCount==160,"Underfoot fixture must hold a complete draw");
            for(int i=0;i<list.Count;i++){var drop=list[i];drop.position=centre+new Vector3((i%5-2)*.08f,0,(i/5-16)*.1f);drop.velocity=Vector3.zero;list[i]=drop;}
        }
        public static void RunIce()
        {
            EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);
            var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();water.ResetWater();water.tutorialLifetimeSpace=null;
            water.frozenWaterLifetime=30;water.iceWarningDuration=5;water.expireFrozenWater=true;water.reclaimAutomaticallyExpiredIce=false;
            try{
                var first=CreateIce(water,new Vector3(1700,5,1700));var mesh=first.Surface.Collision.sharedMesh;var collider=first.Surface.Collision;
                first.AdvanceLifetime(26);Need(first.IsSolid&&first.WarningFraction>.1f&&collider.sharedMesh==mesh&&first.Surface.AppliedMeltFraction>0&&first.RecoverableWaterCount<160,"Gradual melting did not preserve shared render/collision or reduce volume");
                var renderer=collider.GetComponent<Renderer>();var block=new MaterialPropertyBlock();renderer.GetPropertyBlock(block);
                Need(!block.isEmpty&&block.GetColor("_BaseColor").a>.99f,"No opaque material warning");
                var second=CreateIce(water,new Vector3(1710,5,1700));first.AdvanceLifetime(5);
                Need(first==null&&mesh==null&&collider==null&&water.FrozenCount==1&&second.Age==0&&water.Droplets.Count==0,"Auto-expiry did not release native resources independently or spawned liquid");
                Need(water.Melt(second)&&water.Droplets.Count==160&&water.FrozenCount==0,"Manual melt did not reclaim snapshot");
                water.ResetWater();var persistent=CreateIce(water,new Vector3(1700,5,1700));water.expireFrozenWater=false;persistent.AdvanceLifetime(100);Need(persistent.IsSolid&&persistent.Age==0,"Ice expiration toggle failed");
                water.expireFrozenWater=true;water.reclaimAutomaticallyExpiredIce=true;persistent.AdvanceLifetime(31);Need(water.Droplets.Count==0&&water.FrozenCount==0,"Natural melting must not respawn the original snapshot");water.reclaimAutomaticallyExpiredIce=false;
                water.ResetWater();var clearing=CreateIce(water,new Vector3(1700,5,1700));mesh=clearing.Surface.Collision.sharedMesh;water.ResetWater();Need(water.FrozenCount==0&&water.Droplets.Count==0&&mesh==null&&clearing==null,"Reset leaked ice resources");
                File.WriteAllText("lifecycle-ice-validation.txt","PASS: independent 30 s clocks; opaque cool tint and physical contraction share one mesh/collider; natural expiration removes resources without returning vanished mass; stable manual reclaim, independent toggles and reset cleanup.");
            }catch(Exception e){File.WriteAllText("lifecycle-ice-validation.txt","FAIL: "+e);Debug.LogException(e);}finally{water.ResetWater();}
        }
        static FrozenWaterStructure CreateIce(WaterStream water,Vector3 origin)
        {
            var drops=new List<WaterStream.Droplet>();for(int i=0;i<160;i++)drops.Add(new WaterStream.Droplet{position=origin+new Vector3((i%5-2)*.05f,0,(i/5)*.1f),shapeId=50});
            var ice=new GameObject("Lifecycle test ice").AddComponent<FrozenWaterStructure>();
            Need(ice.Build(water,drops,water.GetComponent<WaterIceSurface>(),out string why),"Ice fixture failed: "+why);
            ((List<FrozenWaterStructure>)water.FrozenStructures).Add(ice);return ice;
        }
        public static void RunLiquid()
        {
            var scene=EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);
            var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();water.ResetWater();water.magneticGathering=false;
            water.looseWaterLifetime=15;water.looseWaterFadeDuration=3;water.tutorialLifetimeSpace=null;
            try{
                var origin=new Vector3(1800,10,1800);water.BeginSource(origin);water.SetTarget(origin,0);
                for(int i=0;i<1800;i++)water.SimulateStep(1f/90);
                Need(water.Droplets.Count==160&&water.IsHeld,"Held water expired or stopped drawing");
                water.Release();for(int i=0;i<1260;i++)water.SimulateStep(1f/90);
                Need(water.Droplets.Count==160&&water.DropletVisibility(water.Droplets[0])<.4f,"Loose water not fading near 15 s deadline");
                Need(water.BeginPickup(0),"Loose fading water not reclaimable");
                Need(water.DropletVisibility(water.Droplets[0])>.99f,"Pickup did not restore visual size");
                for(int i=0;i<1800;i++)water.SimulateStep(1f/90);
                Need(water.Droplets.Count>0&&water.IsHeld,"Reclaimed held water expired");water.Release();
                for(int i=0;i<1400;i++)water.SimulateStep(1f/90);
                Need(water.Droplets.Count==0,"Expired drops remain active");
                water.BeginSource(origin);for(int i=0;i<180;i++)water.SimulateStep(1f/90);water.Release();water.expireLooseWater=false;
                for(int i=0;i<1500;i++)water.SimulateStep(1f/90);Need(water.Droplets.Count==160,"Liquid expiration toggle does not restore persistent loose water");water.ResetWater();water.expireLooseWater=true;
                // Earlier expired indices must not corrupt a held selection that follows them.
                Drops(water).Add(new WaterStream.Droplet{position=origin+Vector3.right*10,looseAge=14.99f,looseLifetime=15,grounded=true,shapeId=101});
                water.BeginSource(origin);for(int i=0;i<180;i++)water.SimulateStep(1f/90);
                Need(water.Droplets.Count==160&&water.SelectedCount==160&&water.FreezeHeld(),"Expired prefix broke held index remapping/freezing");water.ResetWater();
                // The existing cosmetic return into source surfaces still removes water.
                var source=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>().puddle;
                var mesh=source.waterSurfaceRenderer.GetComponent<MeshFilter>();var bounds=mesh.sharedMesh.bounds;
                Vector3 surface=mesh.transform.TransformPoint(new Vector3(bounds.center.x,bounds.max.y,bounds.center.z));
                Need(source.ContainsReturnedWater(surface+Vector3.up*water.dropletRadius),"Basin test surface not accepted");
                Drops(water).Add(new WaterStream.Droplet{position=surface+Vector3.up*water.dropletRadius,grounded=true});
                for(int i=0;i<100;i++)water.SimulateStep(1f/90);
                Need(water.Droplets.Count==0,"Basin absorption broken");
                File.WriteAllText("lifecycle-liquid-validation.txt","PASS: held water survives 20 s; released 15 s lifetime/fade/removal; reclaim refresh; independent toggle; expired-prefix selection remap/freeze; existing basin returns.");
            }catch(Exception e){File.WriteAllText("lifecycle-liquid-validation.txt","FAIL: "+e);Debug.LogException(e);}
            finally{water.ResetWater();}
        }
    }
}
