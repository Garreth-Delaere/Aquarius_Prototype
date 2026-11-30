using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
    public static class ProgressiveFreeze01Validation
    {
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        public static readonly Vector3 Origin=new Vector3(2800,4,2800);
        static void Need(bool value,string message){if(!value)throw new InvalidOperationException(message);}
        // Deterministic ordered sculpting fixture: first lanes are the head, last lanes the tail.
        public static void Arrange(WaterStream water,Vector3 tail,Vector3 head,int quantity=160)
        {
            water.AddControlledWater(quantity,head);
            var points=(List<WaterStream.Droplet>)water.Droplets;
            for(int i=0;i<quantity;i++)
            {var d=points[i];float t=1-i/(float)Mathf.Max(1,quantity-1);d.position=Vector3.Lerp(tail,head,t)+Vector3.right*((i%5-2)*.025f);d.velocity=Vector3.zero;points[i]=d;}
            var guide=(List<Vector3>)typeof(WaterStream).GetField("guide",Private).GetValue(water);guide.Clear();guide.Add(tail);guide.Add(head);
            var distances=(List<float>)typeof(WaterStream).GetField("distances",Private).GetValue(water);distances.Clear();distances.Add(0);distances.Add(Vector3.Distance(tail,head));
            foreach(string name in new[]{"guidedTarget","target"})typeof(WaterStream).GetField(name,Private).SetValue(water,head);
            typeof(WaterStream).GetField("guideLength",Private).SetValue(water,Vector3.Distance(tail,head));
        }
        static void Wait(WaterStream water,float seconds=.27f){for(int i=0;i<Mathf.CeilToInt(seconds*90);i++)water.SimulateStep(1f/90);}

        [MenuItem("Aquarius/Progressive Freeze 01/Validate Partial Freezing")]
        public static void Run()
        {
            var previous=EditorSceneManager.GetSceneManagerSetup();var report=new StringBuilder();InputActionAsset actions=null;WaterStream water=null;
            Directory.CreateDirectory(ProgressiveFreeze01Builder.Output);
            try
            {
                foreach(var path in new[]{ValleySceneBuilder.ScenePath,IsolatedStartingAreaBuilder.ScenePath})
                {
                    EditorSceneManager.OpenScene(path);water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();water.ResetWater();
                    var player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();var input=player.GetComponent<StreamManipulator>();var storage=input.portableWater;storage.Initialize();
                    Arrange(water,Origin,Origin+Vector3.forward*6);var before=water.Droplets.Select(d=>d.position).ToArray();Vector3 head=water.SmoothedTarget;int reserve=storage.StoredQuantity;
                    input.ProcessBendingInput(true,false,false,Vector2.zero,0,1f/60,false,false,false,true);
                    Need(water.SelectedCount==120&&water.PartialStructureCount==1&&water.IsHeld&&water.FrozenStructures[0].Snapshot.Count==40,"First partial freeze count/session wrong");
                    Need(water.SmoothedTarget==head&&storage.StoredQuantity==reserve,"Partial freeze moves head/spends reserve");
                    for(int i=0;i<120;i++)Need(water.Droplets[i].position==before[i],"Remaining liquid teleported");
                    Need(water.FrozenStructures[0].Snapshot.Select(d=>d.position).SequenceEqual(before.Skip(120)),"Frozen snapshot does not reflect actual tail");
                    Need(!water.FreezeTail()&&water.SelectedCount==120,"Cooldown did not reject rapid creation");
                    for(int i=0;i<2;i++){Wait(water);Need(water.FreezeTail(),"Consecutive tail freeze failed: "+water.PartialFreezeMessage);}
                    Need(water.SelectedCount==40&&water.FrozenCount==3&&water.IsHeld,"Consecutive freezing lost control");
                    Shot("three-chunks-"+(path.Contains("Valley")?"valley":"sandbox"),water);
                    Need(water.FreezeHeld()&&water.FrozenCount==4&&water.FrozenStructures.Sum(f=>f.Snapshot.Count)==160,"F/full freeze no longer available");
                    var first=water.FrozenStructures[0];first.AdvanceLifetime(17.5f);Need(first.RecoverableWaterCount==10,"Partial melt remaining count wrong");
                    Need(water.Melt(first)&&water.Droplets.Count==10&&water.PartialStructureCount==2,"Partial manual melt count/cap cleanup wrong");
                    var second=water.FrozenStructures[0];Need(second.Age==0,"Partial lifetimes shared");second.AdvanceLifetime(31);Need(water.PartialStructureCount==1&&storage.StoredQuantity==reserve,"Expiry fails cleanup or refills reserve");
                    water.ResetWater();Need(water.PartialStructureCount==0&&water.FrozenCount==0,"Reset leaves partial count");
                    report.AppendLine("PASS: "+path+": three consecutive C tail freezes in one held session, exact 40/120 -> 80 -> 40 accounting, unchanged remaining positions/head/reserve; cooldown; F commits remainder; independent physical melting/manual recovery/expiry and reset cleanup.");
                }
                EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();water.ResetWater();
                var motor=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();var body=motor.GetComponent<CharacterController>();var controls=motor.GetComponent<StreamManipulator>();var gourd=controls.portableWater;
                typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(motor,null);actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Private).GetValue(motor);gourd.Initialize();gourd.gateWithTutorial=false;
                foreach(float dt in new[]{1f/30,1f/60,1f/144})
                {
                    water.ResetWater();Arrange(water,Origin,Origin+Vector3.forward*4);
                    body.enabled=false;motor.transform.SetPositionAndRotation(Origin-Vector3.forward*.2f,Quaternion.identity);body.enabled=true;Physics.SyncTransforms();
                    int count=water.SelectedCount;controls.ProcessBendingInput(true,false,false,Vector2.zero,0,dt,false,false,false,true);
                    Need(water.IsHeld&&water.SelectedCount==count-40&&water.FrozenCount==1,"Airborne partial freeze failed");
                    for(int i=0;i<Mathf.CeilToInt(.3f/dt);i++){motor.SimulateMovement(Vector2.up,i==0,dt);water.SimulateStep(dt);}
                    Need(water.IsHeld&&water.SelectedCount==120,"Moving/jumping lost remaining selection");
                }
                water.ResetWater();Arrange(water,Origin,Origin+Vector3.forward*4,30);Need(!water.FreezeTail()&&water.Droplets.Count==30&&water.FreezeHeld(),"Small-water C refusal/F fallback failed");
                water.ResetWater();Arrange(water,Origin,Origin+Vector3.forward*4);var drops=(List<WaterStream.Droplet>)water.Droplets;
                var last=drops[drops.Count-1];last.position+=Vector3.right*10;drops[drops.Count-1]=last;Need(!water.FreezeTail()&&water.SelectedCount==160,"Scattered tail frozen arbitrarily");
                water.ResetWater();Arrange(water,Origin,Origin+Vector3.forward*4);water.maximumPartialStructures=1;Need(water.FreezeTail(),"Cap fixture failed");Wait(water);Need(!water.FreezeTail()&&water.FreezeHeld(),"Cap must preserve F/full freeze");
                water.ResetWater();Arrange(water,Origin,Origin+Vector3.forward*4);Need(water.FreezeTail(),"Budget fixture failed");var frozen=water.FrozenStructures[0];water.dropletBudget=120;
                Need(!water.Melt(frozen)&&frozen.IsSolid&&water.PartialStructureCount==1,"Manual melt overflows liquid budget or destroys blocked ice");water.dropletBudget=4096;
                report.AppendLine("PASS: 30/60/144 Hz airborne/moving held selection; minimum-size refusal with F fallback; scattered-tail rejection; partial-object cap keeps full freeze accessible; manual melt budget rejection is atomic.");
                water.ResetWater();water.maximumPartialStructures=8;Arrange(water,Origin,Origin+Vector3.forward*6);
                Need(water.FreezeTail(),"Partial traversal fixture failed");var platform=water.FrozenStructures[0];var bounds=platform.Surface.Collision.bounds;
                motor.ResetPlayer();gourd.SynchronizeReset();body.enabled=false;motor.transform.SetPositionAndRotation(new Vector3(bounds.center.x,bounds.max.y+.04f,bounds.min.z+.35f),Quaternion.identity);body.enabled=true;Physics.SyncTransforms();
                for(int i=0;i<25;i++){platform.SimulateHover(1f/60);motor.SimulateMovement(Vector2.up,false,1f/60);}
                Need(motor.transform.position.y>Origin.y-.1f,"Cannot walk on newly partial-frozen ice");int jumps=motor.JumpCount;motor.SimulateMovement(Vector2.zero,true,1f/60);Need(motor.JumpCount==jumps+1,"Cannot jump from partial ice");
                water.ResetWater();Arrange(water,Origin,Origin+Vector3.forward*6);Need(water.FreezeTail(),"Partial climb fixture failed");platform=water.FrozenStructures[0];bounds=platform.Surface.Collision.bounds;
                motor.ResetPlayer();gourd.SynchronizeReset();body.enabled=false;motor.transform.SetPositionAndRotation(new Vector3(bounds.center.x,bounds.max.y-.65f,bounds.min.z-.4f),Quaternion.identity);body.enabled=true;Physics.SyncTransforms();
                var ledge=motor.GetComponent<PlayerLedgeClimb>();Need(ledge.TryBegin(Vector2.up,0,.3f),"Partial ledge not detected");
                for(int i=0;i<120&&ledge.IsClimbing;i++)motor.SimulateMovement(Vector2.up,false,1f/60);
                Need(!ledge.IsClimbing&&ledge.LastEndReason==PlayerLedgeClimb.EndReason.Completed,"Partial ledge climb failed");
                platform.AdvanceLifetime(31);float y=motor.transform.position.y;for(int i=0;i<40;i++)motor.SimulateMovement(Vector2.zero,false,1f/60);Need(motor.transform.position.y<y-.2f,"Expired partial leaves invisible support");
                water.ResetWater();Arrange(water,Origin,Origin+Vector3.forward*6);
                motor.ResetPlayer();gourd.SynchronizeReset();body.enabled=false;motor.transform.position=Origin-Vector3.up;body.enabled=true;Physics.SyncTransforms();
                Need(!water.FreezeTail()&&water.SelectedCount==160&&water.PartialStructureCount==0,"Unsafe torso-level partial freeze was not rejected atomically");
                report.AppendLine("PASS: walking/jumping on actual partial surface, successful ledge climb, falling when partial support expires, and atomic torso/capsule-intersection rejection.");
                water.ResetWater();gourd.gateWithTutorial=false;body.enabled=false;motor.transform.position=Origin+Vector3.up*4;body.enabled=true;controls.view.transform.localRotation=Quaternion.identity;Physics.SyncTransforms();
                for(int i=0;i<60;i++){controls.ProcessBendingInput(false,false,false,Vector2.zero,0,1f/60,false,true,false);water.SimulateStep(1f/60);}
                int total=gourd.StoredQuantity+water.SelectedCount;
                controls.ProcessBendingInput(false,false,false,Vector2.zero,0,1f/60,false,true,false,true);
                Need(water.IsHeld&&water.SelectedCount==120&&gourd.StoredQuantity+water.SelectedCount+water.FrozenStructures.Sum(f=>f.Snapshot.Count)==total,"Gourd partial freeze duplicates/charges reserve");
                // A compact chunk can overlap the remaining liquid. Guide it clear of solid ice before shooting.
                controls.view.transform.localRotation=Quaternion.Euler(0,60,0);
                for(int i=0;i<90;i++){controls.ProcessBendingInput(false,false,false,new Vector2(80,0),0,1f/90,false,true,false);water.SimulateStep(1f/90);}
                Need(water.Projectiles.TryShoot(new Ray(controls.view.transform.position,controls.view.transform.forward))&&water.SelectedCount==80,"Projectile from partial remainder failed: "+water.Projectiles.Feedback);
                for(int i=0;i<60;i++)gourd.ProcessStorageInput(false,true,1f/60);
                Need(gourd.StoredQuantity==80&&water.SelectedCount==0,"Returning partial remainder wrong");
                report.AppendLine("PASS: actual Q draw -> C freezes 40, remainder stays held; one 40-unit projectile and E returning the remaining 80 preserve original total. C never silently refills liquid or spends reserve.");
                report.AppendLine("METHOD: ordered sculpting fixtures are arranged actual droplet positions, not freehand human input. Existing traversal, underfoot, expiry/climb/softlock, tutorial and Mesa regressions run separately. Manual continuity, slopes, discovery, comfort and live FPS remain playtest checks.");
            }
            catch(Exception e){report.AppendLine("FAIL: "+e);Debug.LogException(e);}
            finally{if(water!=null)water.ResetWater();if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);File.WriteAllText(ProgressiveFreeze01Builder.Output+"/validation.txt",report.ToString());Debug.Log(report.ToString());if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(previous);}
        }
        public static void Shot(string name,WaterStream water)
        {
            ShaderUtil.allowAsyncCompilation=false;water.GetComponent<WaterDropletRenderer>().Show(water);
            var camera=new GameObject("Temporary progressive evidence camera").AddComponent<Camera>();camera.transform.position=Origin+new Vector3(6,4,-5);camera.transform.LookAt(Origin+Vector3.forward*3);camera.fieldOfView=60;camera.aspect=1.6f;camera.farClipPlane=100;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(.08f,.12f,.16f);
            var target=new RenderTexture(1440,900,24);target.Create();
            try{var request=new RenderPipeline.StandardRequest{destination=target};for(int i=0;i<3;i++)RenderPipeline.SubmitRenderRequest(camera,request);RenderTexture.active=target;var image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);try{image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);image.Apply();File.WriteAllBytes(ProgressiveFreeze01Builder.Output+"/"+name+".png",image.EncodeToPNG());}finally{UnityEngine.Object.DestroyImmediate(image);RenderTexture.active=null;}}
            finally{target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(camera.gameObject);}
        }
    }
}
