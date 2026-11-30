using UnityEngine;
using UnityEngine.InputSystem;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
namespace Aquarius.Prototype.Editor
{
    public static class ClimbSafetyValidation
    {
        static FirstPersonMotor player;static CharacterController body;static PlayerLedgeClimb climb;static WaterStream water;
        static GameObject group;static readonly Vector3 origin=new Vector3(1700,5,1700);
        static readonly System.Text.StringBuilder report=new System.Text.StringBuilder();
        static void Need(bool v,string message){if(!v)throw new InvalidOperationException(message);}
        [MenuItem("Aquarius/Movement Safety/Validate Climb Recovery")]
        public static void RunAll()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)return;
            if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
            string previous=SceneManager.GetActiveScene().path;
            try{RunCases();PrimaryGameplayValidation.RunAll();}
            finally{if(!Application.isBatchMode&&!string.IsNullOrEmpty(previous))EditorSceneManager.OpenScene(previous);}
        }
        public static void RunCases()
        { RunCasesCore(true); }
        // Keep the exact historical pose strict. This separate entry runs all other safety cases
        // when that pose is unavailable on an unchanged saved-scene baseline.
        public static void RunComparableCases()
        { RunCasesCore(false); }
        static void RunCasesCore(bool includeRecordedPose)
        {
            string output=includeRecordedPose?"climb-safety-validation.txt":"climb-safety-comparable.txt";
            EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);report.Clear();
            player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();body=player.GetComponent<CharacterController>();climb=player.GetComponent<PlayerLedgeClimb>();water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();
            typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(player,null);
            var actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(player);
            try{
                Need(Mathf.Approximately(climb.maximumRise,1.45f)&&Mathf.Approximately(climb.forwardReach,1)&&Mathf.Approximately(climb.minimumFaceAngle,40),"Approved forgiving climb settings changed");
                if(includeRecordedPose){foreach(float dt in new[]{1f/30,1f/60,1f/144})
                {
                    Place(new Vector3(30.688510f,2.726575f,-17.417930f),Quaternion.Euler(0,150.655f,0));int completed=climb.ClimbCount;
                    Need(climb.TryBegin(Vector2.up,0,.3f),"Recorded Rock 15 candidate unavailable in saved scene");RunAttempt(dt);
                    Need(climb.ClimbCount==completed+1,"Recorded irregular-rock landing did not complete safely");Escape(dt);
                }
                report.AppendLine("PASS: actual Terrain extension - Rock 15 reproduction completes and releases movement at 30/60/144 Hz; no pose teleport or reduced catch range.");}
                else report.AppendLine("NOT RUN: historical Rock 15 pose has no detected face on the approved baseline; strict RunCases still reports that failure. Comparable safety fixtures follow.");
                NewFixture();Box("floor",new Vector3(0,-.1f,0),new Vector3(100,.2f,100));
                Box("ledge",new Vector3(0,.7f,1),new Vector3(4,1.4f,2));Place(origin+new Vector3(0,.1f,-.9f),Quaternion.identity);
                Need(climb.TryBegin(Vector2.up,0,.3f),"Stall fixture not accepted");body.minMoveDistance=.05f;
                RunAttempt(1f/144);Need(climb.LastEndReason==PlayerLedgeClimb.EndReason.NoProgress,"No-progress watchdog did not cancel stalled native movement");
                Need((float)typeof(FirstPersonMotor).GetField("verticalVelocity",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(player)<0,"Gravity not restored in cancellation frame");
                Need(climb.RetryTimeRemaining>0&&!climb.TryBegin(Vector2.up,0,.3f),"Failed attempt immediately reacquired");body.minMoveDistance=0;Escape(1f/144);
                report.AppendLine("PASS: sub-tolerance native movement stall cancels within bounded time; gravity resumes in that frame; retry cooldown prevents immediate reacquisition; backward input escapes.");
                Place(origin+new Vector3(0,.1f,-.9f),Quaternion.identity);Need(climb.TryBegin(Vector2.up,0,.3f),"Timeout fixture failed");climb.climbSpeed=.25f;
                RunAttempt(1f/144);Need(climb.LastEndReason==PlayerLedgeClimb.EndReason.TimedOut,"Attempt time budget did not cancel");climb.climbSpeed=6;Escape(1f/144);
                report.AppendLine("PASS: whole-attempt timeout cancels a progressing attempt that outlives its budget.");
                NewFixture();Box("floor",new Vector3(0,-.1f,0),new Vector3(100,.2f,100));Box("ledge",new Vector3(0,.7f,1),new Vector3(4,1.4f,2));
                Box("mid-route overhang",new Vector3(0,2.95f,-.25f),new Vector3(4,.15f,.1f));Place(origin+new Vector3(0,.1f,-.9f),Quaternion.identity);
                Need(!climb.TryBegin(Vector2.up,0,.3f)&&!climb.IsClimbing,"Overhang along route was missed");Escape(1f/60);
                report.AppendLine("PASS: overhang between otherwise clear endpoints rejected by full-route capsule sweep; ordinary movement remains available.");
                NewFixture();Box("floor",new Vector3(0,-.1f,0),new Vector3(100,.2f,100));Box("ledge",new Vector3(0,.7f,1),new Vector3(4,1.4f,2));Place(origin+new Vector3(0,.1f,-.9f),Quaternion.identity);
                Need(climb.TryBegin(Vector2.up,0,.3f),"Dynamic obstruction fixture not accepted");Box("new ceiling",new Vector3(0,2.1f,-.9f),new Vector3(4,.15f,.8f));RunAttempt(1f/60);
                Need(climb.LastEndReason==PlayerLedgeClimb.EndReason.Obstructed,"New obstruction did not safely cancel");Escape(1f/60);
                report.AppendLine("PASS: obstruction appearing during an accepted climb cancels before clipping, then permits falling/backward control.");
                NewFixture();Box("floor",new Vector3(0,-.1f,0),new Vector3(100,.2f,100));Box("ledge",new Vector3(0,.7f,1),new Vector3(4,1.4f,2));
                var left=Box("left concave wall",new Vector3(-.55f,1.5f,.8f),new Vector3(.2f,3,2.4f));left.transform.rotation=Quaternion.Euler(0,25,0);
                var right=Box("right concave wall",new Vector3(.55f,1.5f,.8f),new Vector3(.2f,3,2.4f));right.transform.rotation=Quaternion.Euler(0,-25,0);Physics.SyncTransforms();
                Place(origin+new Vector3(0,.1f,-.8f),Quaternion.identity);if(climb.TryBegin(Vector2.up,0,.3f))RunAttempt(1f/144);Escape(1f/144);
                report.AppendLine("PASS: concave V-corner either refuses or finishes/cancels the attempt and permits retreat; no persistent climbing state.");
                NewFixture();Box("floor",new Vector3(0,-.1f,0),new Vector3(100,.2f,100));var ramp=Box("50 degree slope",new Vector3(0,.6f,1),new Vector3(4,.25f,3));ramp.transform.rotation=Quaternion.Euler(-50,0,0);Physics.SyncTransforms();
                Place(origin+new Vector3(0,.05f,-.4f),Quaternion.identity);int count=climb.ClimbCount;Need(climb.TryBegin(Vector2.up,3,.1f),"Approved steep catch rejected");RunAttempt(1f/144);Need(climb.ClimbCount==count+1,"Approved 50 degree landing no longer completes");Escape(1f/144);
                NewFixture();Box("floor",new Vector3(0,-.1f,0),new Vector3(100,.2f,100));Box("narrow ledge",new Vector3(0,.7f,1),new Vector3(.45f,1.4f,2));Place(origin+new Vector3(0,.1f,-.6f),Quaternion.identity);
                count=climb.ClimbCount;Need(climb.TryBegin(Vector2.up,3,.1f),"Narrow ledge detection failed");RunAttempt(1f/144);Need(climb.ClimbCount==count+1,"Narrow ledge failed to complete");Escape(1f/144);
                report.AppendLine("PASS: approved steep 50 degree landing and narrow ledge still complete, with normal controls afterward.");
                for(int iceCase=0;iceCase<2;iceCase++)
                {
                    NewFixture();Box("floor",new Vector3(0,-.1f,0),new Vector3(100,.2f,100));Place(origin+new Vector3(10,.1f,0),Quaternion.identity);
                    var ice=Ice(1,0,false);var bounds=ice.Surface.Collision.bounds;Place(new Vector3(origin.x,origin.y+.35f,bounds.min.z-.36f),Quaternion.identity);
                    Need(climb.TryBegin(Vector2.up,0,.3f),"Generated ice catch failed");
                    if(iceCase==0){Ice(2.7f,.4f,true);RunAttempt(1f/144);Need(climb.LastEndReason!=PlayerLedgeClimb.EndReason.Completed,"Intersecting overhead ice should block path");}
                    else {ice.AdvanceLifetime(ice.Lifetime+.1f);RunAttempt(1f/144);Need(climb.LastEndReason==PlayerLedgeClimb.EndReason.SupportLost,"Expiring support did not cancel climb");}
                    Escape(1f/144);water.ResetWater();
                }
                report.AppendLine("PASS: intersecting generated ice and ice expiring during the climb cancel safely; movement/gravity recover.");
                File.WriteAllText(output,report.ToString());Debug.Log(report.ToString());
            }catch(Exception e){report.AppendLine("FAIL: "+e);File.WriteAllText(output,report.ToString());Debug.LogException(e);}
            finally{body.minMoveDistance=0;climb.climbSpeed=6;climb.Cancel();water.ResetWater();if(group!=null)UnityEngine.Object.DestroyImmediate(group);if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);}
        }
        static void Place(Vector3 at,Quaternion rotation)
        {player.ResetPlayer();body.enabled=false;player.transform.SetPositionAndRotation(at,rotation);body.enabled=true;Physics.SyncTransforms();body.Move(Vector3.up*.001f);typeof(FirstPersonMotor).GetField("verticalVelocity",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(player,0f);}
        static void RunAttempt(float dt)
        {
            for(int i=0;i<Mathf.CeilToInt(2.5f/dt)&&climb.IsClimbing;i++)player.SimulateMovement(Vector2.down,false,dt);
            Need(!climb.IsClimbing,"Attempt remained climbing after 2.5 s");
        }
        static void Escape(float dt)
        {
            Vector3 start=player.transform.position;for(int i=0;i<Mathf.CeilToInt(.75f/dt);i++)player.SimulateMovement(Vector2.down,false,dt);
            Need(!climb.IsClimbing&&Vector3.Distance(player.transform.position,start)>.3f,"Unsuccessful attempt did not restore move/fall control");
        }
        static void NewFixture(){climb.Cancel();water.ResetWater();if(group!=null)UnityEngine.Object.DestroyImmediate(group);group=new GameObject("Climb safety fixture");}
        static GameObject Box(string name,Vector3 at,Vector3 size)
        {var b=GameObject.CreatePrimitive(PrimitiveType.Cube);b.name=name;b.transform.SetParent(group.transform,false);b.transform.position=origin+at;b.transform.localScale=size;Physics.SyncTransforms();return b;}
        static FrozenWaterStructure Ice(float height,float z,bool across)
        {
            var drops=new List<WaterStream.Droplet>();for(int i=0;i<160;i++)drops.Add(new WaterStream.Droplet{position=origin+(across?new Vector3((i/5-16)*.1f,height,z+(i%5-2)*.06f):new Vector3((i%5-2)*.08f,height,(i/5)*.1f)),shapeId=50});
            var o=new GameObject("Safety test ice");var ice=o.AddComponent<FrozenWaterStructure>();Need(ice.Build(water,drops,water.GetComponent<WaterIceSurface>(),out string why),"Ice fixture failed: "+why);((List<FrozenWaterStructure>)water.FrozenStructures).Add(ice);return ice;
        }
    }
}
