using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Diagnostics;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
namespace Aquarius.Prototype.Editor
{
    public static class EnvironmentalOnboardingValidation
    {
        [Serializable] public class ScenePatch { public List<string> ids = new List<string>(); public string root; }
        static void Need(bool value,string message) { if(!value) throw new InvalidOperationException(message); }
        static string Id(UnityEngine.Object o) => GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId.ToString();
        public static void BuildAndValidate()
        {
            var scene = EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);
            var root = EnvironmentalOnboardingBuilder.Build(scene);
            var area = IsolatedStartingAreaBuilder.FindArea(scene);
            var player = UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();
            var patch = new ScenePatch { root=Id(root.transform) };
            foreach(var t in root.GetComponentsInChildren<Transform>(true))
            { patch.ids.Add(Id(t.gameObject)); foreach(var c in t.GetComponents<Component>())patch.ids.Add(Id(c)); }
            foreach(var o in new UnityEngine.Object[]{player.gameObject,player.transform,player.GetComponent<FirstPersonLook>(),player.GetComponent<StreamManipulator>(),
                player.GetComponent<PlayerLedgeClimb>(),area.transform.Find("Spawn marker - player reset position"),
                area.transform.Find("Rock shelter boundaries/Back shelter wall").gameObject,area.transform.Find("Waterbending exit ledge - 2.8 m"),area.transform.Find("Waterbending exit ledge - 2.8 m").gameObject})patch.ids.Add(Id(o));
            File.WriteAllText("onboarding02-patch.json",JsonUtility.ToJson(patch,true));
            Validate(scene,root);
        }
        [MenuItem("Aquarius/Iteration 02/Validate Environmental Onboarding")]
        public static void Run()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            string previous=SceneManager.GetActiveScene().path;
            try {var scene=EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);Validate(scene,EnvironmentalOnboardingBuilder.Find(scene));}
            finally {if(!Application.isBatchMode&&!string.IsNullOrEmpty(previous))EditorSceneManager.OpenScene(previous);}
        }
        static void Validate(Scene scene,GameObject root)
        {
            var report=new System.Text.StringBuilder();InputActionAsset actions=null;
            try
            {
                Need(root!=null,"Saved tutorial layout missing");
                var tutorial=root.GetComponent<EnvironmentalOnboarding>();var player=tutorial.player;var controls=tutorial.bending;
                var water=controls.water;var capsule=player.GetComponent<CharacterController>();var ledge=player.GetComponent<PlayerLedgeClimb>();
                var area=tutorial.tutorialSpace;var spawn=player.transform.position;var spawnRot=player.transform.rotation;
                typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(player,null);
                actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(player);
                Physics.SyncTransforms();
                Need(!player.GetComponent<FirstPersonLook>().showControlsOverlay&&!controls.showLegacyFeedback,"Old overlays still enabled");
                foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None))
                    if(t.name=="Joshua Tree"||t.name=="Joshua Tree (1)")Need(!t.gameObject.activeInHierarchy,"Trees must remain disabled");
                Need(UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None).Length==18&&controls.source.infiniteSupply,"Sources lost");
                for(int i=0;i<60;i++)player.SimulateMovement(Vector2.zero,false,1f/60);
                Need(Mathf.Abs(area.InverseTransformPoint(player.transform.position).y)<.12f,"Unsafe spawn support");
                tutorial.ResetLessons();tutorial.Evaluate();Need(tutorial.CurrentPrompt.StartsWith("WASD"),"Initial movement prompt");
                float startZ=player.transform.position.z;for(int i=0;i<60;i++)player.SimulateMovement(Vector2.up,false,1f/60);
                Need(player.transform.position.z-startZ>2.8f,"Walking regression");
                Set(player,area.TransformPoint(new Vector3(0,.03f,-25)),Quaternion.identity);tutorial.Evaluate();Need(tutorial.CurrentPrompt.Contains("Shift"),"Sprint prompt location");
                startZ=player.transform.position.z;for(int i=0;i<30;i++)player.SimulateMovement(Vector2.up,false,1f/60,true);
                Need(player.transform.position.z-startZ>2.6f,"Sprint regression");
                Set(player,area.TransformPoint(new Vector3(0,.03f,-20.5f)),Quaternion.identity);tutorial.Evaluate();
                Need(tutorial.CurrentPrompt!=null&&tutorial.CurrentPrompt.Contains("Space"),"Jump prompt missing before barrier");
                player.SimulateMovement(Vector2.zero,true,1f/60);tutorial.Evaluate();
                Need(tutorial.CurrentPrompt!=null&&tutorial.CurrentPrompt.Contains("Space"),"Unsuccessful jump attempt hid prompt");
                // Traverse barrier with ordinary movement, then require a ledge catch on the final obstacle.
                Set(player,area.TransformPoint(new Vector3(0,.03f,-19.5f)),Quaternion.identity);SetVertical(player,0);
                player.SimulateMovement(Vector2.up,true,1f/60);for(int i=0;i<60;i++)player.SimulateMovement(Vector2.up,false,1f/60);
                Need(area.InverseTransformPoint(player.transform.position).z>-17,"Jump barrier not traversable");
                tutorial.Evaluate();
                Set(player,area.TransformPoint(new Vector3(0,.03f,-13.5f)),Quaternion.identity);tutorial.Evaluate();
                Need(tutorial.CurrentPrompt!=null&&tutorial.CurrentPrompt.Contains("ledge"),"Final ledge prompt missing");
                report.AppendLine("PASS stage 1/2: overlays off; movement/sprint/jump, positional prompts, safe spawn, disabled trees and 18 sources.");
                Set(player,area.TransformPoint(new Vector3(0,.03f,-13.25f)),Quaternion.identity);SetVertical(player,0);
                int climbs=ledge.ClimbCount;player.SimulateMovement(Vector2.up,true,1f/60);
                for(int i=0;i<150;i++)player.SimulateMovement(Vector2.up,false,1f/60);
                Need(ledge.ClimbCount>climbs,"Final Room 1 ledge did not catch");
                Need(area.InverseTransformPoint(player.transform.position).z>-7.1f,"Room 1 exit not reachable");
                for(int i=0;i<90;i++)player.SimulateMovement(Vector2.up,false,1f/60);
                Need(area.InverseTransformPoint(player.transform.position).z>-6,"Room 2 entrance blocked");
                TestLedgeSafety(player,ledge,area,report);
                // Source -> guide -> scroll -> release -> pickup -> freeze -> targeted melt through actual input handler.
                Set(player,area.TransformPoint(new Vector3(-2.5f,.03f,-3.5f)),Quaternion.identity);ledge.Cancel();SetVertical(player,0);
                controls.view.transform.LookAt(controls.source.transform.position);
                water.Initialize();controls.ProcessBendingInput(true,true,false,Vector2.zero,0,1f/60);
                Need(water.IsHeld&&controls.AcquisitionCount>0,"RMB path did not acquire puddle");
                tutorial.Evaluate();Need(tutorial.CurrentPrompt!=null&&tutorial.CurrentPrompt.Contains("Scroll"),"Scroll prompt not introduced while bending");
                var heldPosition=player.transform.position;var heldRotation=player.transform.rotation;
                Set(player,area.TransformPoint(new Vector3(0,.03f,1)),Quaternion.identity);tutorial.Evaluate();Need(tutorial.CurrentPrompt!=null&&tutorial.CurrentPrompt.Contains("freeze"),"Freeze prompt not contextual to exit approach");
                Set(player,heldPosition,heldRotation);
                float depth=controls.CurrentHoldDistance;controls.ProcessBendingInput(true,false,false,Vector2.zero,1,1f/60);
                Need(controls.CurrentHoldDistance>depth,"Scroll did not push forward");
                for(int i=0;i<180;i++)water.SimulateStep(1f/90);
                Need(water.Droplets.Count>100,"Water emission regression");
                controls.SetHoldDistance(.1f);Need(controls.CurrentHoldDistance>=controls.closeDepthSafetyDistance,"Close safety missing");
                controls.useCloseDepthSafety=false;controls.SetHoldDistance(.1f);Need(Mathf.Abs(controls.CurrentHoldDistance-controls.minimumManipulationDistance)<.01f,"Close safety toggle not independent");controls.useCloseDepthSafety=true;
                controls.ProcessBendingInput(false,false,false,Vector2.zero,0,1f/60);Need(!water.IsHeld,"Release failed");
                Need(water.BeginPickup(0),"Loose pickup failed");
                controls.ProcessBendingInput(true,false,true,Vector2.zero,0,1f/60);Need(water.FrozenCount==1&&controls.FreezeCount>0,"Freeze input failed");
                var ice=water.FrozenStructures[0];Need(ice.IsSolid,"Ice collision missing");
                Vector3 icePoint=ice.Surface.Collision.bounds.center;controls.view.transform.LookAt(icePoint);
                controls.ProcessBendingInput(false,false,false,Vector2.zero,0,1f/60);tutorial.Evaluate();
                Need(tutorial.CurrentPrompt!=null&&tutorial.CurrentPrompt.Contains("melt"),"Melt prompt not contextual to aimed ice");
                controls.ProcessBendingInput(false,false,true,Vector2.zero,0,1f/60);
                Need(water.FrozenCount==0&&controls.MeltCount>0&&water.Droplets.Count>0,"Targeted melt failed");
                TestIceLedge(player,ledge,water,area,report);
                report.AppendLine("PASS stage 4/5/6: real bending input handler acquisition/release/scroll/freeze/aimed melt; pickup; independently switchable close-depth guard.");
                // The exit is intentionally beyond both jump and ledge catch; normal movement must stay inside.
                water.ResetWater();Set(player,area.TransformPoint(new Vector3(0,.03f,4.2f)),Quaternion.identity);SetVertical(player,0);ledge.Cancel();
                for(int attempt=0;attempt<4;attempt++){player.SimulateMovement(Vector2.up,true,1f/60);for(int i=0;i<90;i++)player.SimulateMovement(Vector2.up,false,1f/60);}
                Need(area.InverseTransformPoint(player.transform.position).z<5.8f,"Movement bypassed water exit");
                // Step offset cannot also be added to an airborne catch. Keep a 0.3 m reach margin plus the actual bypass test above.
                Need(2.8f>player.jumpHeight+ledge.maximumRise+.3f,"Exit too low for climb budget");
                TestIceExit(player,water,area,report);
                Set(player,area.TransformPoint(new Vector3(0,2.85f,10)),Quaternion.identity);tutorial.Evaluate();Need(tutorial.Finished&&string.IsNullOrEmpty(tutorial.CurrentPrompt),"Tutorial prompts follow player outside");
                // Follow the real outdoor ramp all the way to the original grass.
                Set(player,area.TransformPoint(new Vector3(-1,2.85f,10)),Quaternion.Euler(0,-90,0));SetVertical(player,0);
                for(int i=0;i<720;i++)player.SimulateMovement(Vector2.up,false,1f/60);
                Need(player.transform.position.x<area.position.x-31 && player.transform.position.y<1,"Outdoor descent did not reach original grass: "+player.transform.position);
                player.ResetPlayer();tutorial.Evaluate();Need(!tutorial.Finished&&Vector3.Distance(player.transform.position,spawn)<.001f,"Reset did not restore tutorial");
                report.AppendLine("PASS stage 8: walking descent reaches original outdoor grass; prompts stop outdoors; R restores spawn and tutorial state.");
                var sw=Stopwatch.StartNew();for(int i=0;i<10000;i++)tutorial.Evaluate();sw.Stop();report.AppendLine("Prompt evaluation average="+(sw.Elapsed.TotalMilliseconds/10000).ToString("F4")+" ms (Editor CPU microbenchmark, not FPS).");
                report.AppendLine("Manual checks remain: real captured RMB/device input, prompt pacing and readability, freeform novice exit solutions, close-water feel, live FPS comparison.");
                File.WriteAllText("onboarding02-validation.txt",report.ToString());UnityEngine.Debug.Log(report.ToString());
            }
            catch(Exception e){report.AppendLine("FAIL: "+e);File.WriteAllText("onboarding02-validation.txt",report.ToString());UnityEngine.Debug.LogException(e);}
            finally {if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);}
        }
        static void Set(FirstPersonMotor p,Vector3 at,Quaternion rotation)
        {var c=p.GetComponent<CharacterController>();c.enabled=false;p.transform.SetPositionAndRotation(at,rotation);c.enabled=true;Physics.SyncTransforms();c.Move(Vector3.up*.001f);}
        static void SetVertical(FirstPersonMotor p,float value)=>typeof(FirstPersonMotor).GetField("verticalVelocity",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(p,value);
        static GameObject Box(string name,Vector3 at,Vector3 size)
        {var b=GameObject.CreatePrimitive(PrimitiveType.Cube);b.name=name;b.transform.position=at;b.transform.localScale=size;Physics.SyncTransforms();return b;}
        static void TestLedgeSafety(FirstPersonMotor player,PlayerLedgeClimb ledge,Transform area,System.Text.StringBuilder report)
        {
            Vector3 origin=area.TransformPoint(new Vector3(30,5,-20));
            var platform=Box("test ledge",origin+new Vector3(0,.5f,1),new Vector3(3,1,2));
            Set(player,origin+new Vector3(0,.3f,-.4f),Quaternion.identity);Need(ledge.TryBegin(Vector2.up,0,.3f),"Valid ledge detection failed");
            for(int i=0;i<90&&ledge.IsClimbing;i++)ledge.Advance(1f/60);
            Need(!ledge.IsClimbing&&player.transform.position.y>origin.y+.99f,"Valid climb failed");
            Set(player,origin+new Vector3(0,.3f,-.4f),Quaternion.identity);
            var ceiling=Box("test ceiling",origin+new Vector3(0,2.4f,1),new Vector3(3,.3f,3));Need(!ledge.TryBegin(Vector2.up,0,.3f),"Climbed into ceiling");UnityEngine.Object.DestroyImmediate(ceiling);
            Need(!ledge.TryBegin(Vector2.zero,0,.3f),"Unintended idle ledge snap");
            Need(!ledge.TryBegin(Vector2.up,0,5f),"Climbed without recent jump");
            UnityEngine.Object.DestroyImmediate(platform);ledge.Cancel();
            report.AppendLine("PASS stage 3: Room 1 climb and entrance; full capsule headroom/route checks reject ceiling; no idle or stale-jump auto-climb.");
        }
        static void TestIceLedge(FirstPersonMotor player,PlayerLedgeClimb ledge,WaterStream water,Transform area,System.Text.StringBuilder report)
        {
            Vector3 origin=area.TransformPoint(new Vector3(25,6,0));
            var drops=new List<WaterStream.Droplet>();for(int i=0;i<30;i++)drops.Add(new WaterStream.Droplet{position=origin+new Vector3(0,1,i*.09f),shapeId=77});
            var obj=new GameObject("test ice ledge");var ice=obj.AddComponent<FrozenWaterStructure>();Need(ice.Build(water,drops,water.GetComponent<WaterIceSurface>(),out string why),"Ice fixture: "+why);
            var bounds=ice.Surface.Collision.bounds;
            Set(player,new Vector3(origin.x,origin.y+.45f,bounds.min.z-.36f),Quaternion.identity);ledge.Cancel();
            Need(ledge.TryBegin(Vector2.up,0,.3f),"Ice ledge not detected");for(int i=0;i<120&&ledge.IsClimbing;i++)ledge.Advance(1f/60);
            Need(player.transform.position.y>bounds.max.y-.1f,"Ice ledge climb failed");UnityEngine.Object.DestroyImmediate(obj);ledge.Cancel();water.ResetWater();
            report.AppendLine("PASS stage 3 ice: same ledge detector climbs generated non-convex ice mesh.");
        }
        static void TestIceExit(FirstPersonMotor player,WaterStream water,Transform area,System.Text.StringBuilder report)
        {
            // Exercise generated ice collision with an example solution; no prescribed shape is installed in the scene.
            var drops=new List<WaterStream.Droplet>();
            for(int i=0;i<32;i++)for(int lane=0;lane<5;lane++)drops.Add(new WaterStream.Droplet{position=area.TransformPoint(new Vector3((lane-2)*.08f,.08f+i*.09f,-1+i*.22f)),shapeId=81});
            water.ResetWater();water.AddControlledWater(drops.Count,drops[drops.Count-1].position);
            var liquid=(List<WaterStream.Droplet>)water.Droplets;
            // Arrange an example sculpted solution, then build it with the primary LMB handler.
            // Selected[0] is its leading tip, so reverse the low-to-high fixture into guide order.
            for(int i=0;i<drops.Count;i++)liquid[i]=drops[drops.Count-1-i];
            var controls=player.GetComponent<StreamManipulator>();
            for(int i=0;i<180&&water.IsHeld;i++)controls.ProcessGameplayInput(true,false,false,Vector2.zero,0,1f/60,true);
            Need(!water.IsHeld&&water.FrozenCount==1&&water.FrozenStructures[0].Snapshot.Count==160,"Primary LMB did not complete tutorial ramp");
            var ice=water.FrozenStructures[0];
            Set(player,area.TransformPoint(new Vector3(0,.25f,-.7f)),Quaternion.identity);SetVertical(player,0);player.GetComponent<PlayerLedgeClimb>().Cancel();
            for(int i=0;i<240;i++)player.SimulateMovement(Vector2.up,false,1f/60);
            Vector3 at=area.InverseTransformPoint(player.transform.position);Need(at.z>8&&at.y>2.6f,"Ice ramp did not enable exit traversal: "+at);
            water.ResetWater();report.AppendLine("PASS stage 7: ordinary movement cannot reach exit; primary held LMB tail-to-tip builds an arranged 160-unit ramp and existing motor reaches outdoor terrace. Scripted solution, not human freehand gameplay.");
        }
    }
}
