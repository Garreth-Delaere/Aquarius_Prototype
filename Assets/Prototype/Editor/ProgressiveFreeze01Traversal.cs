using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Aquarius.Prototype.Editor
{
    public static class ProgressiveFreeze01Traversal
    {
        public static void Run()
        {
            var report=new StringBuilder();InputActionAsset actions=null;WaterStream water=null;
            try
            {
                foreach(float rise in new[]{0f,2f})
                {
                    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();
                    typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(player,null);
                    actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(player);
                    var input=player.GetComponent<StreamManipulator>();var body=player.GetComponent<CharacterController>();water=input.water;water.Initialize();water.ResetWater();
                    Vector3 origin=ProgressiveFreeze01Validation.Origin;
                    ProgressiveFreeze01Validation.Arrange(water,origin,origin+new Vector3(0,rise,6));
                    for(int i=0;i<3;i++){if(i>0)for(int j=0;j<25;j++)water.SimulateStep(1f/90);if(!water.FreezeTail())throw new Exception(water.PartialFreezeMessage);}
                    var first=water.FrozenStructures[0];var last=water.FrozenStructures[2];var start=first.Surface.Collision.bounds;
                    var ray=new Ray(new Vector3(start.center.x,start.max.y+2,start.min.z+.35f),Vector3.down);
                    if(!first.Surface.Collision.Raycast(ray,out var hit,5))throw new Exception("No initial top support");
                    player.ResetPlayer();input.portableWater.SynchronizeReset();body.enabled=false;player.transform.SetPositionAndRotation(hit.point+Vector3.up*.04f,Quaternion.identity);body.enabled=true;Physics.SyncTransforms();input.SetHoldDistance(4);
                    float target=last.Surface.Collision.bounds.max.z-.4f;
                    int frames=0;
                    for(;frames<240&&player.transform.position.z<target;frames++)Step(player,input,water,Vector2.up,frames%50==45);
                    if(frames>=240)throw new Exception("Consecutive path blocked at "+player.transform.position);
                    for(int i=0;i<75;i++)Step(player,input,water,Vector2.zero,false);
                    if(player.transform.position.y<last.Surface.Collision.bounds.max.y-.4f||!water.IsHeld||water.SelectedCount!=40)throw new Exception("Did not retain support/liquid at path end: "+player.transform.position);
                    ProgressiveFreeze01Validation.Shot(rise==0?"traversed-bridge":"traversed-ascending-path",water);
                    float standing=player.transform.position.y;last.AdvanceLifetime(31);for(int i=0;i<30;i++)player.SimulateMovement(Vector2.zero,false,1f/60);
                    if(player.transform.position.y>=standing-.2f)throw new Exception("Expired partial path retained invisible support");
                    report.AppendLine($"PASS: {(rise==0?"bridge":"ascending path")} fixture: three consecutive 40-unit C freezes; existing motor walked/jumped across neighboring ice while guiding the 40-unit remainder, final z={player.transform.position.z:F2}; expiring final support allowed a normal fall.");
                    water.ResetWater();UnityEngine.Object.DestroyImmediate(actions);actions=null;
                }
                report.AppendLine("METHOD: temporary deterministic sculpting fixtures, real FreezeTail, motor/jump/ledge and collision/lifetime APIs. Starting pose placed once; no teleport thereafter, no saved route, snapping or runtime path assistance. This is not freehand human gameplay; steep deck inclination remains unresolved.");
            }
            catch(Exception e){report.AppendLine("FAIL: "+e);Debug.LogException(e);}
            finally{if(water!=null)water.ResetWater();if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);File.WriteAllText(ProgressiveFreeze01Builder.Output+"/traversal.txt",report.ToString());Debug.Log(report.ToString());}
        }
        static void Step(FirstPersonMotor player,StreamManipulator input,WaterStream water,Vector2 move,bool jump)
        {
            player.SimulateMovement(move,jump,1f/60);input.ProcessBendingInput(true,false,false,Vector2.zero,0,1f/60);water.SimulateStep(1f/60);
            foreach(var ice in water.FrozenStructures.ToArray())if(ice!=null)ice.SimulateStep(1f/60);
        }
    }
}
