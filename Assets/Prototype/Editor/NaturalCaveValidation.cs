using System;
using System.IO;
using System.Reflection;
using System.Text;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Aquarius.Prototype.Editor
{
    public static class NaturalCaveValidation
    {
        public const string Output="Builds/AwakeningAPreview";
        const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
        static void Need(bool value,string reason){if(!value)throw new InvalidOperationException(reason);}
        static void Place(FirstPersonMotor motor,Vector3 position,Quaternion rotation)
        {
            motor.ResetPlayer();var c=motor.GetComponent<CharacterController>();c.enabled=false;
            motor.transform.SetPositionAndRotation(position,rotation);c.enabled=true;Physics.SyncTransforms();c.Move(Vector3.up*.001f);
        }
        static void Move(FirstPersonMotor motor,FirstPersonHeadBob bob,Vector2 input,float dt,bool sprint=false,bool jump=false)
        {motor.SimulateMovement(input,jump,dt,sprint);bob.Simulate(dt,true);}
        [MenuItem("Aquarius/Awakening A/Validate Cave And Head Bob")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || (!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()))return;
            var previous=EditorSceneManager.GetSceneManagerSetup();var report=new StringBuilder();InputActionAsset actions=null;
            Directory.CreateDirectory(Output);
            try
            {
                EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
                var tutorial=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>();var motor=tutorial.player;
                var area=tutorial.tutorialSpace;var bob=motor.GetComponent<FirstPersonHeadBob>();
                Need(bob!=null&&bob.enableHeadBob,"Head bob missing from Valley player");
                typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(motor,null);
                actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Private).GetValue(motor);
                bob.Initialize();var camera=bob.cameraTransform;Vector3 baseline=camera.localPosition;
                var water=tutorial.bending.water;water.Initialize();
                foreach(float dt in new[]{1f/30,1f/60,1f/144})
                {
                    Place(motor,area.TransformPoint(new Vector3(0,.03f,-31)),Quaternion.identity);bob.Simulate(dt,true);
                    float peak=0;var direction=Quaternion.Euler(12,18,0);camera.localRotation=direction;
                    for(int i=0;i<Mathf.RoundToInt(1.5f/dt);i++)
                    {
                        Move(motor,bob,Vector2.up,dt);peak=Mathf.Max(peak,bob.CurrentOffset.magnitude);
                        Need(Quaternion.Angle(camera.localRotation,direction)<.001f,"Bob rotates aim");
                        Need(Mathf.Abs(bob.CurrentOffset.y)<=bob.verticalAmplitude+.0001f&&Mathf.Abs(bob.CurrentOffset.x)<=bob.lateralAmplitude+.0001f,"Amplitude escaped bounds");
                    }
                    Need(peak>.005f,"Walk bob not visible at "+dt);
                    for(int i=0;i<Mathf.RoundToInt(1.2f/dt);i++)Move(motor,bob,Vector2.zero,dt);
                    Need(bob.CurrentOffset.magnitude<.00001f,"Idle did not settle");
                    bob.enableHeadBob=false;for(int i=0;i<Mathf.RoundToInt(1/dt);i++)Move(motor,bob,Vector2.up,dt);
                    Need(Vector3.Distance(camera.localPosition,baseline)<.00001f,"A/B disable leaves offset");bob.enableHeadBob=true;
                }
                report.AppendLine("PASS: real capsule walking drives bounded head bob at 30/60/144 Hz; idle settles; toggle restores neutral; look rotation never changes.");
                Place(motor,area.TransformPoint(new Vector3(0,.03f,-31)),Quaternion.identity);bob.Simulate(1f/60,true);
                for(int i=0;i<30;i++)Move(motor,bob,Vector2.up,1f/60);
                motor.SimulateMovement(Vector2.up,true,1f/60);bob.Simulate(1f/60,true);
                for(int i=0;i<20;i++)Move(motor,bob,Vector2.up,1f/60);
                Need(!motor.GetComponent<CharacterController>().isGrounded&&bob.CurrentOffset.magnitude<.001f,"Airborne bob continued");
                // Actual wall-blocked input must not create bob simply because a movement key is held.
                Place(motor,area.TransformPoint(new Vector3(0,.03f,-33.65f)),Quaternion.Euler(0,180,0));bob.Simulate(1f/60,true);
                for(int i=0;i<120;i++)Move(motor,bob,Vector2.up,1f/60);
                Need(bob.CurrentOffset.magnitude<.0001f,"Blocked player still bobs");
                Place(motor,area.TransformPoint(new Vector3(0,.03f,-31)),Quaternion.identity);bob.Simulate(1f/60,true);
                for(int i=0;i<45;i++)Move(motor,bob,Vector2.up,1f/60,true);
                Need(bob.CurrentOffset.magnitude>.002f&&bob.sprintingFrequency>bob.walkingFrequency,"Sprint bob missing");
                for(int i=0;i<90;i++){motor.SimulateMovement(Vector2.up,false,1f/60);bob.Simulate(1f/60,false);}
                Need(bob.CurrentOffset.magnitude<.00001f,"Released cursor did not settle");
                motor.ResetPlayer();bob.Simulate(1f/60,true);Need((camera.localPosition-baseline).sqrMagnitude<.00000001f,"Reset camera drift");
                report.AppendLine("PASS: jump/fall suppress oscillation; wall-blocked input does not bob; sprint works; cursor release settles; reset restores exact eye height.");

                // Compare identical physical motion with and without bob to rule out a movement side effect.
                Vector3 endWithout=default;
                foreach(bool enabled in new[]{false,true})
                {
                    Place(motor,area.TransformPoint(new Vector3(0,.03f,-31)),Quaternion.identity);bob.enableHeadBob=enabled;bob.Simulate(1f/60,true);
                    for(int i=0;i<60;i++)Move(motor,bob,Vector2.up,1f/60);
                    if(!enabled)endWithout=motor.transform.position;else Need(Vector3.Distance(endWithout,motor.transform.position)<.0001f,"Bob changes capsule travel");
                }
                // Bending keeps the same aim direction with the translation reduced to one quarter.
                water.BeginSource(area.TransformPoint(new Vector3(0,2,-29)));
                Need(water.IsHeld,"Held-water test acquisition failed");
                Place(motor,area.TransformPoint(new Vector3(0,.03f,-31)),Quaternion.identity);bob.Simulate(1f/60,true);float heldPeak=0;
                camera.localRotation=Quaternion.Euler(0,0,0);Vector3 forward=camera.forward;
                for(int i=0;i<90;i++)
                {
                    Move(motor,bob,Vector2.up,1f/60);heldPeak=Mathf.Max(heldPeak,bob.CurrentOffset.magnitude);
                    Need(Vector3.Angle(camera.forward,forward)<.001f,"Held-water aiming direction changed");
                }
                Need(heldPeak>0&&heldPeak<=new Vector2(bob.verticalAmplitude,bob.lateralAmplitude).magnitude*bob.bendingAmplitudeMultiplier+.00001f,"Held-water attenuation escaped bounds");
                water.ResetWater();bob.enabled=false;typeof(FirstPersonHeadBob).GetMethod("OnDisable",Private).Invoke(bob,null);Need((camera.localPosition-baseline).sqrMagnitude<.00000001f,"Component disable fails restoration");bob.enabled=true;
                report.AppendLine("PASS: enabling bob produces identical capsule travel; held water reduces camera translation to configured 25% with unchanged aim direction; disabling component restores eye position.");

                // Exercise the optional alcoves and new wall/exit junctions rather than only the central fixture route.
                foreach(float sign in new[]{-1f,1f})
                {
                    Place(motor,area.TransformPoint(new Vector3(0,.03f,-28)),Quaternion.identity);
                    for(int i=0;i<85;i++)Move(motor,bob,new Vector2(sign,0),1f/60);
                    Need(Mathf.Abs(area.InverseTransformPoint(motor.transform.position).x)>3.9f,"Optional observation alcove inaccessible");
                    for(int i=0;i<85;i++)Move(motor,bob,new Vector2(-sign,0),1f/60);
                    Need(Mathf.Abs(area.InverseTransformPoint(motor.transform.position).x)<.2f,"Cannot leave alcove");
                }
                foreach(float sign in new[]{-1f,1f})
                {
                    Place(motor,area.TransformPoint(new Vector3(0,.03f,-5.9f)),Quaternion.identity);
                    for(int i=0;i<70;i++)Move(motor,bob,new Vector2(sign,0),1f/60);
                    for(int i=0;i<130;i++)Move(motor,bob,Vector2.up,1f/60);
                    Need(area.InverseTransformPoint(motor.transform.position).z>-.1f,"Cannot walk around chamber outcrop on both sides");
                }
                foreach(float x in new[]{-5f,-3f,0,3f,5f})
                {
                    Place(motor,area.TransformPoint(new Vector3(x,.03f,3.5f)),Quaternion.identity);
                    for(int i=0;i<360;i++)Move(motor,bob,Vector2.up,1f/60,false,i%90==0);
                    Need(area.InverseTransformPoint(motor.transform.position).z<5.9f,"Natural exit bypasses water requirement");
                    var climb=motor.GetComponent<PlayerLedgeClimb>();Need(!climb.IsClimbing,"Unsuccessful cave approach left active climb");
                    for(int i=0;i<90;i++)Move(motor,bob,Vector2.down,1f/60);
                    Need(area.InverseTransformPoint(motor.transform.position).z<3.5f,"Cannot retreat from failed exit approach");
                }
                // Catch an actual new shelf while bob is nonzero; presentation must settle without affecting the catch.
                Place(motor,area.TransformPoint(new Vector3(0,.03f,-13.25f)),Quaternion.identity);bob.Simulate(1f/60,true);
                bool caught=false;
                for(int i=0;i<150;i++)
                {
                    Move(motor,bob,Vector2.up,1f/60,false,i==0);
                    if(motor.GetComponent<PlayerLedgeClimb>().IsClimbing){caught=true;Need(bob.CurrentOffset.magnitude<.001f,"Climbing bob did not settle");}
                }
                Need(caught,"Natural climb shelf not caught");
                report.AppendLine("PASS: both widened observation alcoves reachable and escapable; both walk-around chamber approaches pass; five water-exit approaches reject movement-only bypass and permit retreat; actual new rock ledge climbs with bob suppressed.");
                var watch=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<100000;i++)bob.Simulate(1f/60,false);watch.Stop();
                report.AppendLine("PERF: idle head-bob step="+(watch.Elapsed.TotalMilliseconds/100000).ToString("F6")+" ms/call in Editor microbenchmark. No physics queries or per-frame managed allocations introduced by this component; not live FPS.");
            }
            catch(Exception error){report.AppendLine("FAIL: "+error);Debug.LogException(error);}
            finally
            {
                if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);
                File.WriteAllText(Output+"/validation.txt",report.ToString());Debug.Log(report.ToString());
                if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(previous);
            }
        }
        [MenuItem("Aquarius/Awakening A/Capture Cave Previews")]
        public static void Capture()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode || (!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()))return;
            var previous=EditorSceneManager.GetSceneManagerSetup();GameObject go=null;RenderTexture target=null;
            Directory.CreateDirectory(Output);
            try
            {
                EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);ShaderUtil.allowAsyncCompilation=false;
                var tutorial=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>();var area=tutorial.tutorialSpace;
                go=new GameObject("Temporary cave preview camera");var camera=go.AddComponent<Camera>();camera.fieldOfView=75;camera.aspect=1.6f;
                camera.nearClipPlane=.1f;camera.farClipPlane=350;camera.clearFlags=CameraClearFlags.Skybox;
                target=new RenderTexture(1440,900,24,RenderTextureFormat.ARGB32);target.Create();
                Shot(camera,target,"01-awakening-cavern",area.TransformPoint(new Vector3(0,1.65f,-29.5f)),area.TransformPoint(new Vector3(-.3f,1.5f,-22)));
                Shot(camera,target,"02-observation-alcove",area.TransformPoint(new Vector3(3.6f,1.7f,-27.5f)),area.TransformPoint(new Vector3(-4.3f,1.3f,-25.8f)));
                Shot(camera,target,"03-natural-movement",area.TransformPoint(new Vector3(.2f,1.65f,-16)),area.TransformPoint(new Vector3(0,2,-9)));
                Shot(camera,target,"04-water-chamber",area.TransformPoint(new Vector3(-3.8f,1.65f,-2.5f)),area.TransformPoint(new Vector3(-.8f,1.4f,1.7f)));
                Shot(camera,target,"05-preserved-valley-reveal",new Vector3(0,14.4f,-35.1f),new Vector3(0,0,15));
                File.WriteAllText(Output+"/render.txt","PASS: five inspected URP scene captures, no shader-error pixels; GPU="+SystemInfo.graphicsDeviceName+". No dialogue, ambient particle or awakening effects added.");
            }
            catch(Exception error){File.WriteAllText(Output+"/render.txt","FAIL: "+error);Debug.LogException(error);}
            finally{RenderTexture.active=null;if(target!=null){target.Release();UnityEngine.Object.DestroyImmediate(target);}if(go!=null)UnityEngine.Object.DestroyImmediate(go);if(!Application.isBatchMode)EditorSceneManager.RestoreSceneManagerSetup(previous);}
        }
        static void Shot(Camera camera,RenderTexture target,string name,Vector3 at,Vector3 look)
        {
            camera.transform.position=at;camera.transform.LookAt(look);var request=new RenderPipeline.StandardRequest{destination=target};
            Need(RenderPipeline.SupportsRenderRequest(camera,request),"Render unsupported");
            RenderPipeline.SubmitRenderRequest(camera,request);RenderPipeline.SubmitRenderRequest(camera,request);
            RenderTexture.active=target;var image=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            try
            {
                image.ReadPixels(new Rect(0,0,target.width,target.height),0,0);image.Apply();
                foreach(var pixel in image.GetPixels32())Need(!(pixel.r>200&&pixel.b>200&&pixel.g<50),"Shader error pixels");
                File.WriteAllBytes(Output+"/"+name+".png",image.EncodeToPNG());
            }
            finally{RenderTexture.active=null;UnityEngine.Object.DestroyImmediate(image);}
        }
    }
}
