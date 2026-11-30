using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEditor.SceneManagement;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
namespace Aquarius.Prototype.Editor
{
    public static class WaterProjectileValidation
    {
        static void Need(bool valid,string message){if(!valid)throw new InvalidOperationException(message);}
        static readonly Vector3 Origin=new Vector3(1600,5,1600);
        static List<WaterStream.Droplet> Drops(WaterStream w)=>(List<WaterStream.Droplet>)w.Droplets;
        static void Fill(WaterStream w)
        {w.ResetWater();w.magneticGathering=false;w.BeginSource(Origin);w.SetTarget(Origin,0);for(int i=0;i<180;i++)w.SimulateStep(1f/90);Need(w.SelectedCount==160,"Fixture must hold exactly one draw");}
        static GameObject Box(Vector3 at,Vector3 size)
        {var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.transform.position=at;go.transform.localScale=size;Physics.SyncTransforms();return go;}
        static void SetDrops(WaterStream w,Vector3 at){var d=Drops(w);for(int i=0;i<d.Count;i++){var drop=d[i];drop.position=at;drop.velocity=Vector3.zero;d[i]=drop;}}
        [MenuItem("Aquarius/Iteration 04/Validate Water Balls")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            string previous=SceneManager.GetActiveScene().path;
            try{RunCore();}finally{if(!Application.isBatchMode&&!string.IsNullOrEmpty(previous))EditorSceneManager.OpenScene(previous);}
        }
        public static void RunCore()
        {
            EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);
            var tutorial=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>();var input=tutorial.bending;var water=input.water;water.Initialize();var shots=water.Projectiles;var report=new System.Text.StringBuilder();
            try{
                // Real acquisition/input path, including same-frame acquire/fire and F/LMB priority.
                var player=tutorial.player;var capsule=player.GetComponent<CharacterController>();capsule.enabled=false;player.transform.position=tutorial.tutorialSpace.TransformPoint(new Vector3(-2.5f,.03f,-3.5f));player.transform.rotation=Quaternion.identity;capsule.enabled=true;Physics.SyncTransforms();
                input.view.transform.LookAt(tutorial.puddle.transform.position);water.ResetWater();
                input.ProcessBendingInput(false,false,false,Vector2.zero,0,1f/60,true);Need(shots.ActiveCount==0&&water.Droplets.Count==0,"LMB alone created water");
                input.ProcessBendingInput(true,true,false,Vector2.zero,0,1f/60,true);Need(water.IsHeld&&shots.ActiveCount==0,"Acquire/fire conflict");
                Vector3 raised=tutorial.puddle.transform.position+Vector3.up*1.8f;water.SetTarget(raised,0);for(int i=0;i<270;i++)water.SimulateStep(1f/90);input.view.transform.LookAt(raised);
                input.ProcessBendingInput(true,false,false,Vector2.zero,0,1f/60,true);Need(shots.ActiveCount==1&&water.SelectedCount==120&&water.IsHeld,"RMB plus LMB did not charge one shot");
                for(int i=0;i<10;i++)input.ProcessBendingInput(true,false,false,Vector2.zero,0,1f/60);Need(shots.ActiveCount==1,"Continuous firing without another press");
                input.ProcessBendingInput(true,false,true,Vector2.zero,0,1f/60,true);Need(shots.ActiveCount==1&&water.FrozenCount==1,"Freeze/fire priority conflict");
                input.view.transform.LookAt(water.FrozenStructures[0].Surface.Collision.bounds.center);input.ProcessBendingInput(false,false,true,Vector2.zero,0,1f/60);Need(water.FrozenCount==0&&water.Droplets.Count==120,"Melting after shooting failed");
                report.AppendLine("PASS: real input-handler RMB acquisition, LMB-only rejection, acquisition/fire exclusion, single press, remaining control and F priority/manual melt.");
                Fill(water);var aim=new Ray(Origin+new Vector3(2,1,-3),Vector3.forward);
                for(int n=0;n<4;n++){
                    Vector3 mean=Vector3.zero;for(int i=0;i<40;i++)mean+=water.Droplets[i].position;mean/=40;
                    Need(shots.TryShoot(aim),"Consecutive shot failed");Need(Vector3.Distance(shots.LastShotOrigin,mean)<.001f,"Projectile not emitted from paid controlled water");
                    Need(water.Droplets.Count==(3-n)*40&&shots.InFlightWaterQuantity==(n+1)*40,"Water accounting mismatch");
                    Need(water.IsHeld==(n<3),"Remainder control state incorrect");
                }
                Need(!shots.TryShoot(aim)&&shots.ActiveCount==4,"Insufficient water created shot");shots.SimulateStep(4.1f);Need(shots.ActiveCount==0,"Projectile lifetime did not remove it");
                // A partially emitted source must not create more than its original draw allowance.
                water.ResetWater();water.BeginSource(Origin);water.SetTarget(Origin,0);int partial=0;
                for(int i=0;i<400;i++){water.SimulateStep(1f/90);if(water.SelectedCount>=40&&shots.TryShoot(aim))partial++;}
                Need(partial==4&&water.Droplets.Count==0,"Shooting during emission duplicated or lost source accounting");
                Fill(water);shots.waterCost=41;for(int n=0;n<3;n++)Need(shots.TryShoot(aim),"Custom cost shot failed");Need(!shots.TryShoot(aim)&&water.SelectedCount==37&&water.IsHeld,"Insufficient remainder not preserved");shots.waterCost=40;
                report.AppendLine("PASS: 40-unit fixed cost, four shots/160 droplets, world-space origin, in-flight conservation, finite lifetime, partially emitted draw accounting and insufficient remainder.");
                Fill(water);var target=Box(Origin+Vector3.forward*8,new Vector3(1.2f,1.2f,.2f)).AddComponent<WaterPracticeTarget>();target.face=target.GetComponent<Renderer>();
                var targetAim=new Ray(Origin+new Vector3(2,1,-3),(target.transform.position-(Origin+new Vector3(2,1,-3))).normalized);
                Need(shots.TryShoot(targetAim),"Parallax shot failed");Need(Vector3.Distance(shots.LastAimPoint,target.transform.position)<1,"Camera aim did not select target");shots.SimulateStep(.6f);Need(target.HitCount==1&&target.WaterReceived==40&&shots.ActiveCount==0&&shots.SplashCount==1,"Parallax impact/receiver/splash failed");
                var colors=new MaterialPropertyBlock();target.face.GetPropertyBlock(colors);Need(!colors.isEmpty,"Target did not visibly react");shots.SimulateStep(.31f);Need(shots.SplashCount==0,"Splash did not expire");
                var wall=Box(Origin+Vector3.forward*.12f,new Vector3(3,3,.04f));Fill(water);Need(!shots.TryShoot(targetAim)&&water.SelectedCount==160,"Embedded spawn bypassed wall or charged water");
                wall.transform.position=Origin+Vector3.forward*.3f;Physics.SyncTransforms();shots.speed=200;Need(shots.TryShoot(targetAim),"Clear spawn near wall rejected");shots.SimulateStep(.1f);Need(shots.ActiveCount==0&&target.HitCount==1,"High-speed projectile bypassed thin nearby wall");shots.speed=22;UnityEngine.Object.DestroyImmediate(wall);UnityEngine.Object.DestroyImmediate(target.gameObject);
                Fill(water);SetDrops(water,player.transform.position+Vector3.up*.9f);Need(shots.TryShoot(new Ray(player.transform.position+Vector3.up*1.6f,Vector3.forward)),"Owner capsule blocked spawn");shots.SimulateStep(.005f);Need(shots.ActiveCount==1,"Immediate owner self-hit");
                report.AppendLine("PASS: camera/water parallax hits target; 40-unit receiver payload; visible feedback; short splash; overlapping spawn rejected without cost; thin wall blocks 200 m/s shot; owner ignored.");
                Fill(water);SetDrops(water,tutorial.puddle.transform.position+Vector3.up*.8f);Need(shots.TryShoot(new Ray(tutorial.puddle.transform.position+Vector3.up*3,Vector3.down)),"Basin return shot failed");shots.SimulateStep(.2f);Need(shots.ActiveCount==0&&shots.SplashCount==0&&water.Droplets.Count==120,"Absorbing basin generated splash/liquid or failed to remove shot");
                Fill(water);shots.enabled=false;Need(!shots.TryShoot(aim)&&water.SelectedCount==160,"Disabled projectile system accepted a shot");shots.enabled=true;
                Fill(water);shots.maximumActiveProjectiles=2;for(int i=0;i<2;i++)Need(shots.TryShoot(aim),"Cap setup failed");Need(!shots.TryShoot(aim)&&water.SelectedCount==80,"Active cap charged rejected shot");shots.maximumActiveProjectiles=16;water.ResetWater();Need(shots.ActiveCount==0&&shots.SplashCount==0,"Reset leaked outstanding projectiles/effects");
                report.AppendLine("PASS: basin absorption, no liquid refund, bounded active count, rejection without charge and full water-reset cleanup.");
                Fill(water);Need(shots.TryShoot(aim),"New-solid overlap setup failed");var appeared=Box(shots.LastShotOrigin,new Vector3(.3f,.3f,.3f));shots.SimulateStep(.01f);
                Need(shots.ActiveCount==0,"Solid forming around a flying ball was ignored");UnityEngine.Object.DestroyImmediate(appeared);
                Fill(water);shots.gravity=10;shots.speed=10;Need(shots.TryShoot(new Ray(Origin,Vector3.forward)),"Gravity setup shot failed");
                var ballVisual=shots.GetComponentsInChildren<MeshFilter>().First(x=>x.gameObject.name=="Water ball (temporary)").transform;Vector3 ballisticStart=ballVisual.position;shots.SimulateStep(.2f);
                Need(ballVisual.position.y<ballisticStart.y-.15f&&ballVisual.position.z>ballisticStart.z+1.8f,"Configurable gravity not applied");shots.gravity=0;shots.speed=22;
                // Projectiles are banked utilities; no ordinary gameplay prompt may advertise them.
                Fill(water);capsule.enabled=false;player.transform.position=tutorial.tutorialSpace.TransformPoint(new Vector3(0,2.85f,10));capsule.enabled=true;tutorial.ResetLessons();tutorial.Evaluate();
                if(tutorial.projectilePracticeTarget!=null){Need(tutorial.Finished&&(string.IsNullOrEmpty(tutorial.CurrentPrompt)||!tutorial.CurrentPrompt.Contains("shoot")),"Banked projectile prompt is still advertised");Need(shots.TryShoot(aim),"Prompt completion shot failed");tutorial.Evaluate();Need(string.IsNullOrEmpty(tutorial.CurrentPrompt),"Completed shot hint persists");}
                if(tutorial.projectilePracticeTarget!=null)
                {
                    Fill(water);SetDrops(water,tutorial.tutorialSpace.TransformPoint(new Vector3(0,4.1f,10.5f)));
                    input.view.transform.LookAt(tutorial.projectilePracticeTarget.transform.position);
                    int oldHits=tutorial.projectilePracticeTarget.HitCount;
                    input.ProcessBendingInput(true,false,false,Vector2.zero,0,1f/60,true);shots.SimulateStep(.5f);
                    Need(tutorial.projectilePracticeTarget.HitCount==oldHits+1,"Saved practice target obstructed from outdoor terrace");
                    report.AppendLine("PASS: banked utility can still reach saved target; projectile gameplay prompt remains absent; gravity parameter changes flight.");
                }
                water.ResetWater();
                // Repeated firing/collision using one persistent pair of shared meshes.
                var benchTarget=Box(Origin+Vector3.forward*5,new Vector3(5,5,.15f));Fill(water);shots.TryShoot(new Ray(Origin,Vector3.forward));shots.SimulateStep(.5f);shots.SimulateStep(.4f);water.ResetWater();
                int meshes=Resources.FindObjectsOfTypeAll<Mesh>().Length;double fireMs=0,simulationMs=0;var clock=new Stopwatch();
                for(int cycle=0;cycle<50;cycle++){
                    Fill(water);clock.Restart();for(int n=0;n<4;n++)Need(shots.TryShoot(new Ray(Origin,Vector3.forward)),"Repeated fire failed");clock.Stop();fireMs+=clock.Elapsed.TotalMilliseconds;
                    clock.Restart();for(int i=0;i<30;i++)shots.SimulateStep(1f/60);clock.Stop();simulationMs+=clock.Elapsed.TotalMilliseconds;
                    shots.SimulateStep(.4f);Need(shots.ActiveCount==0&&shots.SplashCount==0,"Repeated impacts accumulated");
                }
                water.ResetWater();Need(Resources.FindObjectsOfTypeAll<Mesh>().Length==meshes,"Repeated shots allocated persistent meshes");Need(shots.GetComponentsInChildren<MeshFilter>(true).Length==0,"Temporary projectile/effect objects remain");UnityEngine.Object.DestroyImmediate(benchTarget);
                report.AppendLine("PERF: 200 shots across 50 draws: "+(fireMs/200).ToString("F4")+" ms/shot creation; "+(simulationMs/1500).ToString("F4")+" ms/projectile-manager 1/60 s step (max 4 balls per batch). Zero outstanding balls/bursts; native mesh count stable after warmup. Editor CPU measurements, not live FPS.");
                File.WriteAllText("projectile04-validation.txt",report.ToString());UnityEngine.Debug.Log(report.ToString());
            }catch(Exception e){report.AppendLine("FAIL: "+e);File.WriteAllText("projectile04-validation.txt",report.ToString());UnityEngine.Debug.LogException(e);}finally{water.ResetWater();}
        }
    }
}
