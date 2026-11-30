using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class StageDMovementMeasurement
 {
  public const string Output="Builds/NarrativeStageD";
  public static void Run()
  {
   Directory.CreateDirectory(Output);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var motor=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(motor,null);
   var body=motor.GetComponent<CharacterController>();var climb=motor.GetComponent<PlayerLedgeClimb>();var origin=new Vector3(3000,0,3000);
   GameObject Box(Vector3 centre,Vector3 size){var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.transform.position=origin+centre;go.transform.localScale=size;return go;}
   var start=Box(new Vector3(0,1,-4),new Vector3(6,2,8));var end=Box(new Vector3(0,1.4f,8),new Vector3(6,2.8f,8));var floor=Box(new Vector3(0,-1.3f,2),new Vector3(40,.2f,40));
   void Place(){motor.ResetPlayer();body.enabled=false;motor.transform.SetPositionAndRotation(origin+new Vector3(0,2.03f,-6),Quaternion.identity);body.enabled=true;Physics.SyncTransforms();for(int i=0;i<8;i++)motor.SimulateMovement(Vector2.zero,false,1f/60);}
   bool Trial(float gap,float margin,bool sprint,bool assistance,out int catches)
   {end.transform.position=origin+new Vector3(0,1.4f,gap+4);climb.assistanceEnabled=assistance;Place();bool jumped=false;int before=climb.ClimbCount;for(int i=0;i<240;i++){float z=motor.transform.position.z-origin.z;bool jump=!jumped&&z>=-margin;if(jump)jumped=true;motor.SimulateMovement(Vector2.up,jump,1f/60,sprint);var at=motor.transform.position-origin;if(at.z>gap+.6f&&at.y>2.75f&&!motor.IsClimbing){catches=climb.ClimbCount-before;return true;}if(jumped&&at.y<1.25f){break;}}catches=climb.ClimbCount-before;return false;}
   var report=new StringBuilder();report.AppendLine($"Saved controller: walk={motor.walkingSpeed}, sprint={motor.sprintSpeed}, jumpHeight={motor.jumpHeight}, gravity={motor.gravity}, maximumRise={climb.maximumRise}, reach={climb.forwardReach}, buffer={motor.jumpBufferDuration}. No parameters changed.");
   end.transform.position=origin+Vector3.forward*100;climb.assistanceEnabled=false;
   foreach(bool sprint in new[]{false,true}){Place();bool jumped=false;float launch=0,range=0;for(int i=0;i<240;i++){float z=motor.transform.position.z-origin.z;bool press=!jumped&&z>=-.5f;if(press){jumped=true;launch=z;}motor.SimulateMovement(Vector2.up,press,1f/60,sprint);if(jumped&&motor.transform.position.y-origin.y<=2){range=motor.transform.position.z-origin.z-launch;break;}}report.AppendLine($"Same-height feet displacement after takeoff ({(sprint?"sprint":"walk")}): {range:F3}m at60Hz.");}
   for(float gap=4;gap<=5.81f;gap+=.2f)foreach(float margin in new[]{.25f,.45f,.65f,.85f}){bool pass=Trial(gap,margin,true,true,out int count);report.AppendLine($"Higher ledge gap={gap:F2}, rise=.8, launchMargin={margin:F2}: {(pass?"PASS":"FAIL")} completedClimbs={count}");}
   foreach(bool sprint in new[]{false,true}){bool pass=Trial(4.6f,.45f,sprint,false,out _);report.AppendLine($"4.6m/.8m higher target, assistance OFF, sprint={sprint}: {pass}");}
   File.WriteAllText(Output+"/movement-measurement.txt",report.ToString());UnityEngine.Object.DestroyImmediate(start);UnityEngine.Object.DestroyImmediate(end);UnityEngine.Object.DestroyImmediate(floor);
  }
 }
}
