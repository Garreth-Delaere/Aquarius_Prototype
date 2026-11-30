using System;using System.IO;using System.Linq;using System.Text;using System.Reflection;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.InputSystem;
namespace Aquarius.Prototype.Editor{
public static class ProgressiveFreeze02ExtendedValidation{
static void Need(bool ok,string why){if(!ok)throw new Exception(why);}
public static void Run(){var report=new StringBuilder();InputActionAsset actions=null;try{
EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();water.ResetWater();var motor=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(motor,null);actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(motor);var body=motor.GetComponent<CharacterController>();var origin=ProgressiveFreeze01Validation.Origin;
Need(water.AdvanceProgressiveFreeze(true,1)==0&&water.FrozenCount==0,"Empty C created ice");
ProgressiveFreeze01Validation.Arrange(water,origin,origin+Vector3.forward*6);water.AdvanceProgressiveFreeze(true,.1f);var ice=water.FrozenStructures[0];int count=water.SelectedCount;var vertices=ice.Surface.Collision.sharedMesh.vertices;
body.enabled=false;motor.transform.position=origin+new Vector3(0,-.6f,4.7f);body.enabled=true;Physics.SyncTransforms();
Need(water.AdvanceProgressiveFreeze(true,.1f)==0,"Unsafe torso append accepted");Need(water.SelectedCount==count&&ice.Surface.Collision.sharedMesh.vertices.SequenceEqual(vertices)&&ice.IsSolid,"Unsafe append changed old support/accounting");
body.enabled=false;motor.transform.position=origin+new Vector3(0,.06f,4.7f);body.enabled=true;Physics.SyncTransforms();Need(water.AdvanceProgressiveFreeze(true,.1f)>0,"Safe underfoot extension failed: "+water.PartialFreezeMessage);
body.enabled=false;motor.transform.position=origin+new Vector3(0,10,-10);body.enabled=true;Physics.SyncTransforms();
while(water.IsHeld)Need(water.AdvanceProgressiveFreeze(true,.1f)>0,"Append stalled");
ice.Surface.ApplyMeltStage(.5f,2);Need(ice.RecoverableWaterCount==40,"Growing geometry melt accounting");Need(water.Melt(ice)&&water.Droplets.Count==40,"Growing manual melt after shrink");water.ResetWater();
report.AppendLine("PASS: empty C no-op; unsafe torso append is atomic and preserves old solid mesh; safe underfoot append succeeds; completed growing mesh shrinks and returns exactly 40/160 at half cross-section.");
// Pulling liquid away must not stall C or fabricate collision across the empty gap.
ProgressiveFreeze01Validation.Arrange(water,origin,origin+Vector3.forward*6);water.AdvanceProgressiveFreeze(true,.1f);ice=water.FrozenStructures[0];
var loose=(System.Collections.Generic.List<WaterStream.Droplet>)water.Droplets;
for(int i=0;i<loose.Count;i++){var d=loose[i];d.position+=Vector3.right*4;loose[i]=d;}
Need(water.AdvanceProgressiveFreeze(true,.1f)>0&&water.FrozenCount==1&&water.ProgressiveDetachedSections==1,"Separated liquid stalled or created extra object");
Need(!ice.Surface.Collision.Raycast(new Ray(origin+new Vector3(2,2,5.4f),Vector3.down),out _,4),"Detached liquid created invented bridge across gap");
for(int i=0;i<20&&water.IsHeld;i++)water.AdvanceProgressiveFreeze(true,.1f);
Need(!water.IsHeld&&ice.Snapshot.Count==160,"Separated body could not fully freeze");water.ResetWater();
report.AppendLine("PASS: physically separated prefix continues freezing within one bounded object, finishes all 160 units, and leaves the actual empty gap without invented bridge collision.");
ProgressiveFreeze01Validation.Arrange(water,origin,origin+Vector3.forward*6);water.AdvanceProgressiveFreeze(true,.1f);ice=water.FrozenStructures[0];
body.enabled=false;motor.transform.position=origin+new Vector3(0,.12f,5.9f);motor.transform.rotation=Quaternion.Euler(0,180,0);body.enabled=true;Physics.SyncTransforms();
for(int i=0;i<300&&motor.transform.position.z>origin.z+.7f;i++){water.AdvanceProgressiveFreeze(true,1f/60);motor.SimulateMovement(Vector2.up,false,1f/60);}
Need(motor.transform.position.z<origin.z+1&&motor.transform.position.y>origin.y-.3f,"Growing path traversal lost support at "+motor.transform.position+"; "+water.PartialFreezeMessage);
ice.AdvanceLifetime(ice.Lifetime+.1f);for(int i=0;i<30;i++)motor.SimulateMovement(Vector2.zero,false,1f/60);Need(motor.transform.position.y<origin.y-.3f&&!motor.IsClimbing,"Expired growing ice did not release player");water.ResetWater();
report.AppendLine("PASS: existing motor traverses a growing six-metre path; expiration removes support and allows normal falling. Arranged stream/start pose, no teleport after traversal begins; not human freehand gameplay.");
body.enabled=false;motor.transform.position=origin+new Vector3(0,10,-10);body.enabled=true;
ProgressiveFreeze01Validation.Arrange(water,origin,origin+Vector3.forward*6);Directory.CreateDirectory(ProgressiveFreeze02Validation.Output+"/front-frames");
for(int frame=0;frame<=8;frame++){
if(frame>0)water.AdvanceProgressiveFreeze(true,.1f);
string name="front-"+frame.ToString("D2");ProgressiveFreeze01Validation.Shot(name,water);File.Copy(ProgressiveFreeze01Builder.Output+"/"+name+".png",ProgressiveFreeze02Validation.Output+"/front-frames/"+name+".png",true);
}
Need(!water.IsHeld&&water.FrozenCount==1,"Evidence freeze incomplete");water.ResetWater();
report.AppendLine("Evidence: nine captured actual mesh states over .8s of C time, arranged six-metre stream; visual explanation, not a human input recording.");File.WriteAllText(ProgressiveFreeze02Validation.Output+"/extended-validation.txt",report.ToString());}
catch(Exception e){report.AppendLine("FAIL: "+e);File.WriteAllText(ProgressiveFreeze02Validation.Output+"/extended-validation.txt",report.ToString());throw;}
finally{if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);}
}
}}
