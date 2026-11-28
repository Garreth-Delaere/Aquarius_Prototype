using UnityEngine;
using UnityEngine.InputSystem;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.IO;
using System.Reflection;
using System.Collections.Generic;
namespace Aquarius.Prototype.Editor
{
    public static class PrimaryGameplayValidation
    {
        static void Need(bool v,string why){if(!v)throw new InvalidOperationException(why);}
        static void Place(FirstPersonMotor p,Vector3 at,float velocity=0)
        {
            p.ResetPlayer();
            // A real frame ticks the projectile reset observer before firing; mirror that after test-only respawns.
            var water=p.GetComponent<StreamManipulator>()?.water;if(water!=null&&water.Projectiles!=null)water.Projectiles.SimulateStep(0);
            var c=p.GetComponent<CharacterController>();c.enabled=false;p.transform.SetPositionAndRotation(at,Quaternion.identity);c.enabled=true;Physics.SyncTransforms();c.Move(Vector3.up*.001f);
            typeof(FirstPersonMotor).GetField("verticalVelocity",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(p,velocity);
        }
        static GameObject Box(Vector3 at,Vector3 size)
        {var b=GameObject.CreatePrimitive(PrimitiveType.Cube);b.transform.position=at;b.transform.localScale=size;Physics.SyncTransforms();return b;}
        [MenuItem("Aquarius/Primary Gameplay/Validate Jump And Water")]
        public static void RunAll()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            string previous=UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
            try{RunJump();RunWater();WaterLifecycleValidation.RunAll();WaterProjectileValidation.RunCore();}
            finally{if(!Application.isBatchMode&&!string.IsNullOrEmpty(previous))EditorSceneManager.OpenScene(previous);}
        }
        static Vector3 Mean(WaterStream w){Vector3 sum=Vector3.zero;foreach(var d in w.Droplets)sum+=d.position;return sum/Mathf.Max(1,w.Droplets.Count);}
        static void Guide(StreamManipulator input,int steps,Vector2 delta=default)
        {for(int i=0;i<steps;i++){input.ProcessBendingInput(true,false,false,delta,0,1f/90);input.water.SimulateStep(1f/90);}}
        public static void RunWater()
        {
            EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);
            var tutorial=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>();var p=tutorial.player;var input=tutorial.bending;var water=input.water;water.Initialize();water.ResetWater();water.magneticGathering=false;
            typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(p,null);
            var actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(p);var camera=input.view;var report=new System.Text.StringBuilder();
            try{
                input.useHeldWaterOffset=true;
                Place(p,tutorial.tutorialSpace.TransformPoint(new Vector3(-2.5f,.03f,-3.5f)));camera.transform.LookAt(tutorial.puddle.transform.position);
                input.ProcessBendingInput(true,true,false,Vector2.zero,0,1f/90);Guide(input,100);Need(water.IsHeld&&water.Droplets.Count>80,"Tutorial puddle acquisition broken");water.ResetWater();input.ResetHeldWaterOffset();
                bool outdoor=false;
                foreach(var source in UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None))
                {
                    if(!source.name.StartsWith("Grass puddle"))continue;
                    var filter=source.waterSurfaceRenderer.GetComponent<MeshFilter>();var b=filter.sharedMesh.bounds;Vector3 surface=filter.transform.TransformPoint(new Vector3(b.center.x,b.max.y,b.center.z));
                    foreach(var direction in new[]{Vector3.forward,Vector3.back,Vector3.right,Vector3.left})
                    {
                        camera.transform.position=surface+Vector3.up*2-direction*2.5f;camera.transform.LookAt(surface);
                        input.ProcessBendingInput(true,true,false,Vector2.zero,0,1f/90);
                        if(water.IsHeld){Guide(input,100);outdoor=water.Droplets.Count>80;break;}
                    }
                    if(outdoor)break;
                }
                Need(outdoor,"Outdoor source acquisition failed");water.ResetWater();camera.transform.localPosition=new Vector3(0,1.6f,0);camera.transform.localRotation=Quaternion.identity;
                Vector3 at=new Vector3(1600,3.4f,1600);Box(at+Vector3.down*.1f,new Vector3(80,.2f,80));Place(p,at+Vector3.up*.03f);camera.transform.localRotation=Quaternion.identity;camera.aspect=16f/9;
                input.SetHoldDistance(3);input.ResetHeldWaterOffset();water.BeginSource(input.CenteredManipulationTarget);
                for(int i=0;i<4;i++)water.SimulateStep(1f/90);var before=new List<Vector3>();foreach(var d in water.Droplets)before.Add(d.position);
                input.ProcessBendingInput(true,false,false,Vector2.zero,0,1f/90);
                for(int i=0;i<before.Count;i++)Need(water.Droplets[i].position==before[i],"Controller teleported water particles");
                Need(input.AppliedHeldOffset.x>0&&input.AppliedHeldOffset.x<input.heldWaterHorizontalOffset,"Acquisition offset did not blend");Guide(input,270);
                Vector3 expected=input.CenteredManipulationTarget+camera.transform.right*.9f-camera.transform.up*.55f;
                Need(Vector3.Distance(input.ManipulationTarget,expected)<.01f,"Neutral target not camera-relative bottom-right");
                Vector3 mean=Mean(water);Vector3 viewport=camera.WorldToViewportPoint(mean);
                Need(viewport.x>.56f&&viewport.x<.9f&&viewport.y<.47f&&viewport.y>.08f,"Water rest not comfortably visible bottom-right: "+viewport);
                foreach(var d in water.Droplets){var v=camera.WorldToViewportPoint(d.position);Need(new Vector2(v.x-.5f,v.y-.5f).magnitude>.035f,"Resting water obscures crosshair");}
                report.AppendLine("PASS: tutorial/outdoor acquisition; actual world-space water rests bottom-right at viewport "+viewport+"; center aim clear; initial offset blends with no particle teleport.");
                Vector3 target=input.ManipulationTarget;input.ApplyScrollDepth(2);
                Need(Vector3.Distance(input.ManipulationTarget-target,camera.transform.forward*1.2f)<.001f,"Scroll no longer camera-forward");Guide(input,100);
                input.ApplyScrollDepth(-10000);Guide(input,120);Need(Mathf.Abs(input.CurrentHoldDistance-input.closeDepthSafetyDistance)<.001f,"Close safety changed");
                input.ApplyScrollDepth(10000);Guide(input,180);Need(Mathf.Abs(input.CurrentHoldDistance-input.maximumManipulationDistance)<.001f,"Long-range depth changed");
                input.useHeldWaterOffset=false;input.UpdateHeldWaterOffset(1f/60);Need(Vector3.Distance(input.ManipulationTarget,input.CenteredManipulationTarget)<.001f,"A/B off does not restore original centered guide");input.useHeldWaterOffset=true;input.SetHoldDistance(3);Guide(input,180);
                Vector3 bodyBefore=p.transform.position;for(int i=0;i<60;i++){p.SimulateMovement(Vector2.right,false,1f/90);input.ProcessBendingInput(true,false,false,Vector2.zero,0,1f/90);water.SimulateStep(1f/90);}
                Need(p.transform.position.x-bodyBefore.x>1.8f&&water.IsHeld,"Movement while bending regressed");
                for(int i=0;i<120;i++){camera.transform.rotation=Quaternion.Euler(Mathf.Sin(i*.07f)*12,Mathf.Sin(i*.04f)*55,0);Guide(input,1,new Vector2(80,20));}
                Need(water.FreezeHeld(),"Curved/elongated offset water cannot freeze");Need(water.FrozenStructures[0].Surface.Collision.bounds.size.magnitude>2,"Fast gestures lost expressive shape");Need(water.Melt(water.FrozenStructures[0]),"Manual melting broken");Need(water.BeginPickup(0),"Released/melted water not reclaimable");
                report.AppendLine("PASS: forward-only scroll; close-depth guard; long depth; A/B restoration; WASD while bending; rapid direction changes, curved/elongated freeze, manual melt and reclaim.");
                water.ResetWater();Place(p,at+Vector3.up*.03f);camera.transform.localRotation=Quaternion.identity;input.SetHoldDistance(3);input.ResetHeldWaterOffset();water.BeginSource(input.CenteredManipulationTarget);Guide(input,270);
                var shots=water.Projectiles;
                foreach(float range in new[]{8f,40f})
                {
                    var board=Box(camera.transform.position+Vector3.forward*range,new Vector3(1.2f,1.2f,.2f));var receiver=board.AddComponent<WaterPracticeTarget>();receiver.face=board.GetComponent<Renderer>();
                    int count=water.SelectedCount;Vector3 paidOrigin=Vector3.zero;for(int i=0;i<40;i++)paidOrigin+=water.Droplets[i].position;paidOrigin/=40;
                    Need(shots.TryShoot(new Ray(camera.transform.position,(board.transform.position-camera.transform.position).normalized)),"Offset projectile rejected");
                    Need(Vector3.Distance(shots.LastShotOrigin,paidOrigin)<.001f&&water.SelectedCount==count-40&&water.IsHeld,"Shot origin/cost/remainder changed");shots.SimulateStep(range/22f+.3f);
                    Need(receiver.HitCount==1&&receiver.WaterReceived==40,"Offset parallax missed target at "+range+"m");UnityEngine.Object.DestroyImmediate(board);
                }
                // A flat supporting patch isolates the offset from the existing compact-blob safety rejection.
                float oldRest=water.restingRadius,oldWobble=water.wobbleAmplitude;water.restingRadius=0;water.wobbleAmplitude=0;
                water.ResetWater();Place(p,at+Vector3.up*.03f);camera.transform.localRotation=Quaternion.Euler(80,0,0);input.SetHoldDistance(.1f);input.ResetHeldWaterOffset();water.BeginSource(p.transform.position+Vector3.forward*.25f+Vector3.up*.08f);Guide(input,180);
                water.Release();for(int i=0;i<180;i++)water.SimulateStep(1f/90);
                Need(water.BeginPickup(0),"Underfoot ground-patch recollection failed");Guide(input,180);
                Need(input.AppliedHeldOffset.magnitude<.01f&&Vector3.Distance(input.ManipulationTarget,input.CenteredManipulationTarget)<.001f,"Looking down cannot remove neutral bias for underfoot placement");
                input.ProcessBendingInput(true,false,true,Vector2.zero,0,1f/90);Need(water.FrozenCount==1&&water.FrozenStructures[0].IsSolid,"Offset blocked actual underfoot freezing: "+water.FreezeMessage);
                water.restingRadius=oldRest;water.wobbleAmplitude=oldWobble;
                water.ResetWater();Place(p,at+Vector3.up*.03f);camera.transform.localRotation=Quaternion.identity;input.SetHoldDistance(3);input.ResetHeldWaterOffset();
                var wall=Box(input.CenteredManipulationTarget+new Vector3(.75f,-.4f,0),new Vector3(.2f,2,3));
                for(int i=0;i<90;i++)input.UpdateHeldWaterOffset(1f/90);Need(input.AppliedHeldOffset.x<.6f&&input.ManipulationTarget.x+input.offsetObstacleRadius<=wall.GetComponent<Collider>().bounds.min.x+.03f,"Neutral bias forced water into adjacent wall");UnityEngine.Object.DestroyImmediate(wall);
                report.AppendLine("PASS: actual 40-unit offset-origin shots hit 8 m and 40 m targets; down-looking placement freezes beneath player; adjacent-wall bias safely reduced. Projectile implementation unchanged.");
                input.useHeldWaterOffset=false;var clock=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<5000;i++)input.UpdateHeldWaterOffset(1f/60);clock.Stop();double off=clock.Elapsed.TotalMilliseconds/5000;
                input.useHeldWaterOffset=true;clock.Restart();for(int i=0;i<5000;i++)input.UpdateHeldWaterOffset(1f/60);clock.Stop();double on=clock.Elapsed.TotalMilliseconds/5000;
                report.AppendLine("PERF: guide-offset CPU per call in clear-space fixture: off="+off.ToString("F5")+" ms; on="+on.ToString("F5")+" ms. Up to three extra nonalloc physics queries per held frame; no new fluid/render system. Not live FPS.");
                File.WriteAllText("primary-water-validation.txt",report.ToString());Debug.Log(report.ToString());
            }catch(Exception e){report.AppendLine("FAIL: "+e);File.WriteAllText("primary-water-validation.txt",report.ToString());Debug.LogException(e);}finally{water.ResetWater();if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);}
        }
        public static void RunJump()
        {
            EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);
            var p=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();
            typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(p,null);
            var actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(p);
            var report=new System.Text.StringBuilder();Vector3 at=new Vector3(1600,0,1600);Box(at+Vector3.down*.1f,new Vector3(30,.2f,30));p.jumpBufferDuration=.15f;
            try{
                Place(p,at+Vector3.up*.03f);for(int i=0;i<20;i++)p.SimulateMovement(Vector2.zero,false,1f/60);
                int count=p.JumpCount;p.SimulateMovement(Vector2.zero,true,1f/60);Need(p.JumpCount==count+1&&p.BufferedJumpRemaining==0,"Ground jump not immediate/consumed");
                for(int i=0;i<180;i++)p.SimulateMovement(Vector2.zero,false,1f/60);Need(p.JumpCount==count+1,"Ground press fired twice");
                foreach(float dt in new[]{1f/30,1f/60,1f/144})
                {
                    Place(p,at+Vector3.up*.28f,-3);count=p.JumpCount;p.SimulateMovement(Vector2.zero,true,dt);
                    for(int i=0;i<Mathf.CeilToInt(2/dt);i++)p.SimulateMovement(Vector2.zero,false,dt);
                    Need(p.JumpCount==count+1&&p.BufferedJumpRemaining==0,"Pre-landing press failed at dt="+dt);
                }
                Place(p,at+Vector3.up*2);count=p.JumpCount;p.SimulateMovement(Vector2.zero,true,1f/60);for(int i=0;i<180;i++)p.SimulateMovement(Vector2.zero,false,1f/60);
                Need(p.JumpCount==count,"Expired request jumped on later landing");
                Place(p,at+Vector3.up*.03f);p.SimulateMovement(Vector2.zero,false,1f/60);count=p.JumpCount;p.SimulateMovement(Vector2.zero,true,1f/60);
                for(int i=0;i<8;i++)p.SimulateMovement(Vector2.zero,false,1f/60);p.SimulateMovement(Vector2.zero,true,1f/60);
                Need(p.JumpCount==count+1,"Mid-air request caused double jump");for(int i=0;i<120;i++)p.SimulateMovement(Vector2.zero,false,1f/60);Need(p.JumpCount==count+1,"Mid-air request was not expired");
                // The controller receives a press edge, not a held button. The real held-key action is also checked in Play Mode.
                Place(p,at+Vector3.up*.28f,-3);count=p.JumpCount;p.SimulateMovement(Vector2.zero,true,1f/60);
                for(int i=0;i<180;i++)p.SimulateMovement(Vector2.zero,false,1f/60);
                Need(p.JumpCount==count+1,"One press repeated after a later landing");
                p.jumpBufferDuration=0;Place(p,at+Vector3.up*.28f,-3);count=p.JumpCount;p.SimulateMovement(Vector2.zero,true,1f/60);for(int i=0;i<120;i++)p.SimulateMovement(Vector2.zero,false,1f/60);Need(p.JumpCount==count,"Zero duration did not disable buffering");p.jumpBufferDuration=.15f;
                report.AppendLine("PASS: immediate grounded jump; 0.15 s pre-landing buffer at 30/60/144 Hz; one consumption; too-early requests discarded; no double jump; single press edge does not repeat (real held-key check separately in Play Mode); duration-zero A/B.");
                Place(p,at+Vector3.right*10);var drops=new List<WaterStream.Droplet>();for(int i=0;i<160;i++)drops.Add(new WaterStream.Droplet{position=at+new Vector3((i%5-2)*.08f,2,(i/5-16)*.1f),shapeId=80});
                var ice=new GameObject("Buffered-jump ice").AddComponent<FrozenWaterStructure>();Need(ice.Build(water,drops,water.GetComponent<WaterIceSurface>(),out string why),why);((List<FrozenWaterStructure>)water.FrozenStructures).Add(ice);
                for(int repeat=0;repeat<3;repeat++){Place(p,at+Vector3.up*2.34f,-3);count=p.JumpCount;p.SimulateMovement(Vector2.zero,true,1f/60);for(int i=0;i<120;i++)p.SimulateMovement(Vector2.zero,false,1f/60);Need(p.JumpCount==count+1,"Repeated ice-platform buffered jump failed");}
                var slope=Box(at+new Vector3(40,1,0),new Vector3(10,.3f,20));slope.transform.rotation=Quaternion.Euler(-30,0,0);Physics.SyncTransforms();
                Need(Physics.Raycast(at+new Vector3(40,10,0),Vector3.down,out RaycastHit top,20),"Slope fixture missing");Place(p,top.point+Vector3.up*.28f,-3);count=p.JumpCount;p.SimulateMovement(Vector2.zero,true,1f/60);for(int i=0;i<120;i++)p.SimulateMovement(Vector2.zero,false,1f/60);Need(p.JumpCount==count+1,"Slope landing buffer failed");
                var ledge=p.GetComponent<PlayerLedgeClimb>();Box(at+new Vector3(80,.7f,1),new Vector3(4,1.4f,2));Place(p,at+new Vector3(80,.05f,-.6f));
                p.SimulateMovement(Vector2.zero,true,1f/60);Need(p.BufferedJumpRemaining>0,"Climb fixture needs queued request");Need(ledge.TryBegin(Vector2.up,0,.2f),"Approved ledge catch regressed");count=p.JumpCount;
                for(int i=0;i<100;i++)p.SimulateMovement(Vector2.up,ledge.IsClimbing,1f/60);
                Need(!ledge.IsClimbing&&p.BufferedJumpRemaining==0&&p.JumpCount==count,"Climb request leaked into a jump on top");
                Place(p,at+Vector3.right*10+Vector3.up*2);p.SimulateMovement(Vector2.zero,true,1f/60);Need(p.BufferedJumpRemaining>0,"Reset fixture has no request");count=p.JumpCount;p.ResetPlayer();Need(p.BufferedJumpRemaining==0,"Reset retained buffered jump");for(int i=0;i<120;i++)p.SimulateMovement(Vector2.zero,false,1f/60);Need(p.JumpCount==count,"Respawn auto-jumped");
                report.AppendLine("PASS: repeated generated-ice landings; sloped ground; requests before/during climbing cleared with no top bounce; reset/respawn clears buffer. Existing ground queries and ledge settings unchanged.");
                File.WriteAllText("primary-jump-validation.txt",report.ToString());Debug.Log(report.ToString());
            }catch(Exception e){report.AppendLine("FAIL: "+e);File.WriteAllText("primary-jump-validation.txt",report.ToString());Debug.LogException(e);}finally{water.ResetWater();if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);}
        }
    }
}
