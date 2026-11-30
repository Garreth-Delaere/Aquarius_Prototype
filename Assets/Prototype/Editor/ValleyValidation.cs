using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Aquarius.Prototype.Editor
{
    public static class ValleyValidation
    {
        const string Output = "Builds/Valley01Preview";
        const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        static void Need(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        static void Place(FirstPersonMotor player, Vector3 at, Quaternion rotation)
        {
            player.ResetPlayer();
            var capsule = player.GetComponent<CharacterController>();
            capsule.enabled = false; player.transform.SetPositionAndRotation(at, rotation); capsule.enabled = true;
            Physics.SyncTransforms(); capsule.Move(Vector3.up * .001f);
        }
        static void Walk(FirstPersonMotor player, Vector2 direction, int frames, bool jump = false)
        {
            for (int i = 0; i < frames; i++) player.SimulateMovement(direction, jump && i == 0, 1f / 60);
        }
        static long Triangles() => UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)
            .Where(f => f.sharedMesh != null).Sum(f => (long)f.sharedMesh.triangles.Length / 3);

        [MenuItem("Aquarius/Exploration 01/Validate Valley Blockout")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode ||
                (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())) return;
            if(File.ReadAllText(ValleySceneBuilder.ScenePath).Contains(StageDSceneBuilder.Root)){var setup=EditorSceneManager.GetSceneManagerSetup();try{NarrativeStageDValidation.Parkour();StageDApplicationValidation.Run();StageDWorldValidation.Run();}finally{if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(setup);}return;}
            var previous = EditorSceneManager.GetSceneManagerSetup();
            var report = new StringBuilder(); InputActionAsset actions = null;
            Directory.CreateDirectory(Output);
            try
            {
                EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);
                long sandboxTriangles = Triangles();
                EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
                var tutorial = UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>();
                var player = tutorial.player; var controls = tutorial.bending; var water = controls.water;
                var capsule = player.GetComponent<CharacterController>(); var ledge = player.GetComponent<PlayerLedgeClimb>();
                var area = tutorial.tutorialSpace; var spawn = player.transform.position;
                typeof(FirstPersonMotor).GetMethod("Awake", Private).Invoke(player, null);
                actions = (InputActionAsset)typeof(FirstPersonMotor).GetField("actions", Private).GetValue(player);
                water.Initialize(); Physics.SyncTransforms();
                Need(UnityEngine.Object.FindObjectsByType<FirstPersonMotor>(FindObjectsSortMode.None).Length == 1, "Duplicate player");
                Need(UnityEngine.Object.FindObjectsByType<WaterStream>(FindObjectsSortMode.None).Length == 1, "Duplicate water solver");
                Need(Mathf.Approximately(ledge.maximumRise,1.45f), "Forgiving ledge height changed");
                Need(ledge.noProgressTimeout > 0 && ledge.climbTimeSlack > 0, "Softlock guards missing");
                Need(!player.GetComponent<FirstPersonLook>().showControlsOverlay && !controls.showLegacyFeedback, "Legacy HUD enabled");
                Need(tutorial.projectilePracticeTarget == null, "Outdoor reveal is interrupted by projectile lesson");
                Need(!UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Any(t=>t.name.StartsWith("Joshua Tree")), "Expensive decorative trees copied");
                Walk(player, Vector2.zero, 60);
                Need(Mathf.Abs(area.InverseTransformPoint(player.transform.position).y) < .12f, "Spawn has no support");

                Need(Physics.Raycast(spawn + Vector3.up * 1.65f, Vector3.up, 10), "Spawn not sheltered");
                tutorial.ResetLessons(); tutorial.Evaluate(); Need(tutorial.CurrentPrompt.StartsWith("WASD"), "Spawn lesson missing");
                Walk(player, Vector2.up, 60); Need(player.transform.position.z > spawn.z + 2.8f, "Walk blocked");
                Place(player, area.TransformPoint(new Vector3(0,.03f,-25)), Quaternion.identity);
                float start = player.transform.position.z; for(int i=0;i<30;i++)player.SimulateMovement(Vector2.up,false,1f/60,true);
                Need(player.transform.position.z-start>2.6f,"Sprint blocked");
                Place(player, area.TransformPoint(new Vector3(0,.03f,-19.5f)), Quaternion.identity);
                Walk(player,Vector2.up,61,true); Need(area.InverseTransformPoint(player.transform.position).z>-17,"Jump barrier blocked");
                Place(player,area.TransformPoint(new Vector3(0,.03f,-13.25f)),Quaternion.identity);
                int catches=ledge.ClimbCount; Walk(player,Vector2.up,241,true);
                Need(ledge.ClimbCount>catches && area.InverseTransformPoint(player.transform.position).z>-6,"Room 1 climb/entrance blocked");
                report.AppendLine("PASS: saved valley loads; one existing player/solver; sheltered safe spawn; walk/sprint/jump; Room 1 catch and Room 2 entrance; approved climb guards/tuning retained.");

                // Exercise registered environmental sources through the real input handler, not direct particle injection.
                var sources=UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None);
                int expectedSources=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>()?.stageBEnabled==true?12:11;
                Need(sources.Length==expectedSources && controls.additionalSources.Length==expectedSources-1,"Expected registered ordinary sources");
                foreach(var source in sources)
                {
                    water.ResetWater();
                    Vector3 centre=source.transform.position;
                    Place(player,centre+new Vector3(0,.1f,-1),Quaternion.identity);
                    controls.view.transform.LookAt(centre);
                    controls.ProcessBendingInput(true,true,false,Vector2.zero,0,1f/60);
                    Need(water.IsHeld,"Source not accessible/registered: "+source.name);
                    for(int i=0;i<160;i++)water.SimulateStep(1f/90);
                    Need(water.SelectedCount==160,"Full draw failed: "+source.name);
                    controls.ProcessBendingInput(false,false,false,Vector2.zero,0,1f/60);
                    Need(source.infiniteSupply,"Source can be depleted: "+source.name);
                }
                report.AppendLine($"PASS: all {sources.Length} sources selectable and produce full 160-droplet draws via existing RMB handler; endless supplies, no idle droplet simulation.");
                water.ResetWater();
                // Retain existing water-required exit, including the approved forgiving climb tuning.
                foreach(float x in new[]{-1.5f,0,1.5f})
                {
                    Place(player,area.TransformPoint(new Vector3(x,.03f,4.2f)),Quaternion.identity);
                    for(int n=0;n<3;n++)Walk(player,Vector2.up,100,true);
                    Need(area.InverseTransformPoint(player.transform.position).z<5.8f,"Movement-only tutorial bypass");
                }
                var iceReport=new StringBuilder();
                typeof(EnvironmentalOnboardingValidation).GetMethod("TestIceExit",BindingFlags.Static|BindingFlags.NonPublic)
                    .Invoke(null,new object[]{player,water,area,iceReport});
                report.Append(iceReport);
                Place(player,new Vector3(0,12.85f,-36),Quaternion.identity);tutorial.Evaluate();
                Need(tutorial.Finished && string.IsNullOrEmpty(tutorial.CurrentPrompt),"Reveal still has tutorial text");
                // Walk off the actual authored terrace; no teleport to pond landing.
                Walk(player,Vector2.up,160);
                Need(player.transform.position.z>-34 && player.transform.position.y<.2f,"Cave drop did not land on pond bed: "+player.transform.position);
                Need(player.transform.position.y>-.1f,"Pond bed absent");
                var pond=sources.Single(s=>s.name.StartsWith("Landing pond"));
                Need(pond.TryPick(new Ray(player.transform.position+Vector3.up*3,Vector3.down),5,out _),"Drop missed visible pond footprint");
                Walk(player,Vector2.up,600);
                Need(player.transform.position.z>-5 && player.transform.position.y<3,"Pond exit or valley floor blocked");
                report.AppendLine("PASS: movement-only tutorial exit rejected at three approach positions; existing 160-droplet generated ice ramp reaches reveal; no reveal prompt; actual terrace drop reaches pond; walk-out reaches valley floor.");

                // Probe and push against continuous natural rim in all four quadrants, away from the sheltered cave portal.
                foreach(var test in new[]{new Vector3(40,0,0),new Vector3(-40,0,0),new Vector3(20,0,40),new Vector3(-20,0,-40)})
                {
                    var direction=Mathf.Abs(test.x)==40?new Vector3(Mathf.Sign(test.x),0,0):new Vector3(0,0,Mathf.Sign(test.z));
                    Place(player,new Vector3(test.x,ValleySceneBuilder.GroundHeight(test.x,test.z)+.08f,test.z),Quaternion.LookRotation(direction));
                    for(int i=0;i<600;i++)player.SimulateMovement(Vector2.up,i%60==0,1f/60,true);
                    Need(Mathf.Abs(player.transform.position.x)<50 && Mathf.Abs(player.transform.position.z)<50,"Ordinary movement escaped cliff rim");
                    Need(!ledge.IsClimbing,"Rim left player in climbing state");
                }
                player.ResetPlayer();Need(Vector3.Distance(player.transform.position,spawn)<.001f,"R reset wrong");
                Place(player,new Vector3(0,-20,0),Quaternion.identity);
                typeof(FirstPersonMotor).GetMethod("Update",Private).Invoke(player,null);
                Need(Vector3.Distance(player.transform.position,spawn)<.1f,"Out-of-bounds recovery wrong");
                report.AppendLine("PASS: sprint/jump against four cliff quadrants cannot escape; no persistent climb state; R and below-world reset restore tutorial spawn.");
                report.AppendLine("GEOMETRY: active sandbox triangles="+sandboxTriangles+"; valley triangles="+Triangles()+"; valley static colliders="+UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Length+". Counts are not live frame times.");
                report.AppendLine("MANUAL: verify novice freeform tutorial solutions, reveal composition/landmark readability, all boundary corners and player-created ice at rim; same-machine live FPS comparison still required. Deliberate ice construction can exceed natural boundaries; no invisible ceiling added.");
            }
            catch(Exception error){report.AppendLine("FAIL: "+error);Debug.LogException(error);}
            finally
            {
                if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);
                File.WriteAllText(Output+"/validation.txt",report.ToString());Debug.Log(report.ToString());
                if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(previous);
            }
        }

        [MenuItem("Aquarius/Exploration 01/Capture Valley Previews")]
        public static void Capture()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || (!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()))return;
            var previous=EditorSceneManager.GetSceneManagerSetup();
            RenderTexture target=null;GameObject cameraObject=null;
            Directory.CreateDirectory(Output);
            try
            {
                EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
                ShaderUtil.allowAsyncCompilation=false;
                cameraObject=new GameObject("Temporary preview camera");var camera=cameraObject.AddComponent<Camera>();
                camera.fieldOfView=70;camera.aspect=16f/10;camera.nearClipPlane=.1f;camera.farClipPlane=350;camera.clearFlags=CameraClearFlags.Skybox;
                target=new RenderTexture(1440,900,24,RenderTextureFormat.ARGB32);target.Create();
                Shot(camera,target,"01-cave-reveal",new Vector3(0,14.4f,-35.1f),new Vector3(0,0,15));
                Shot(camera,target,"02-overhead",new Vector3(58,100,-80),new Vector3(0,0,-10));
                Shot(camera,target,"03-landing-pond",new Vector3(22,18,-37),new Vector3(0,0,-24));
                Shot(camera,target,"04-landmark-silhouettes",new Vector3(0,14.4f,-35.1f),new Vector3(0,10,22));
                Shot(camera,target,"05-tutorial-spawn",new Vector3(0,11.65f,-77.5f),new Vector3(0,11.4f,-62));
                File.WriteAllText(Output+"/render.txt","PASS: five URP GPU previews captured; no shader-error pixels. GPU="+SystemInfo.graphicsDeviceName+". Captures are not live gameplay FPS.");
            }
            catch(Exception error){File.WriteAllText(Output+"/render.txt","FAIL: "+error);Debug.LogException(error);}
            finally
            {
                RenderTexture.active=null;if(target!=null){target.Release();UnityEngine.Object.DestroyImmediate(target);}
                if(cameraObject!=null)UnityEngine.Object.DestroyImmediate(cameraObject);
                if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(previous);
            }
        }
        [MenuItem("Aquarius/Exploration 01/Compare Blockout Cost")]
        public static void CompareCost()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || (!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()))return;
            var previous=EditorSceneManager.GetSceneManagerSetup();var report=new StringBuilder();
            Directory.CreateDirectory(Output);
            try
            {
                ShaderUtil.allowAsyncCompilation=false;
                foreach(string path in new[]{IsolatedStartingAreaBuilder.ScenePath,ValleySceneBuilder.ScenePath,ValleySceneBuilder.ScenePath,IsolatedStartingAreaBuilder.ScenePath})
                {
                    EditorSceneManager.OpenScene(path);Physics.SyncTransforms();
                    var tutorial=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>();
                    var go=new GameObject("Temporary matched benchmark camera");var camera=go.AddComponent<Camera>();
                    camera.fieldOfView=70;camera.aspect=1.6f;camera.nearClipPlane=.1f;camera.farClipPlane=350;camera.clearFlags=CameraClearFlags.Skybox;
                    camera.transform.position=tutorial.tutorialSpace.TransformPoint(new Vector3(0,4.4f,12.9f));
                    camera.transform.LookAt(camera.transform.position+new Vector3(0,-14.4f,50.1f));
                    var target=new RenderTexture(1440,900,24,RenderTextureFormat.ARGB32);target.Create();
                    try
                    {
                        var request=new RenderPipeline.StandardRequest{destination=target};
                        Need(RenderPipeline.SupportsRenderRequest(camera,request),"Unsupported render benchmark");
                        for(int i=0;i<30;i++)RenderPipeline.SubmitRenderRequest(camera,request);
                        var times=new double[80];var watch=new System.Diagnostics.Stopwatch();
                        for(int i=0;i<times.Length;i++){watch.Restart();RenderPipeline.SubmitRenderRequest(camera,request);watch.Stop();times[i]=watch.Elapsed.TotalMilliseconds;}
                        Array.Sort(times);
                        watch.Restart();int hits=0;
                        for(int i=0;i<10000;i++)if(Physics.Raycast(new Vector3((i*17%81)-40,60,(i*31%81)-40),Vector3.down,100,~0,QueryTriggerInteraction.Ignore))hits++;
                        watch.Stop();
                        report.AppendLine(path+": active triangles="+Triangles()+"; offscreen render-request CPU median="+times[40].ToString("F3")+" ms, p95="+times[75].ToString("F3")+" ms; 10,000 down-rays="+watch.Elapsed.TotalMilliseconds.ToString("F3")+" ms, hits="+hits+".");
                    }
                    finally{target.Release();UnityEngine.Object.DestroyImmediate(target);UnityEngine.Object.DestroyImmediate(go);}
                }
                report.AppendLine("METHOD: same Unity process, URP settings, 1440x900, FOV70, ABBA scene order, 30 warmups/80 samples per pass, equivalent tutorial-exit camera offsets; GPU="+SystemInfo.graphicsDeviceName+". Submission CPU time includes editor/driver work and may wait on GPU. Physics fixtures use identical rays but hit different authored geometry. These are controlled offscreen/editor measurements, not GPU frame times or live gameplay FPS. Human same-machine FPS comparison remains required.");
            }
            catch(Exception error){report.AppendLine("FAIL: "+error);Debug.LogException(error);}
            finally{File.WriteAllText(Output+"/performance.txt",report.ToString());if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(previous);}
        }
        static void Shot(Camera camera,RenderTexture target,string name,Vector3 at,Vector3 look)
        {
            camera.transform.position=at;camera.transform.LookAt(look);
            var request=new RenderPipeline.StandardRequest{destination=target};
            Need(RenderPipeline.SupportsRenderRequest(camera,request),"URP capture unsupported");
            RenderPipeline.SubmitRenderRequest(camera,request);RenderPipeline.SubmitRenderRequest(camera,request);
            RenderTexture.active=target;var image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            try
            {
                image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);image.Apply();
                foreach(var pixel in image.GetPixels32())Need(!(pixel.r>200&&pixel.b>200&&pixel.g<50),"Shader error in "+name);
                File.WriteAllBytes(Output+"/"+name+".png",image.EncodeToPNG());
            }
            finally{RenderTexture.active=null;UnityEngine.Object.DestroyImmediate(image);}
        }
    }
}
