using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class StageACorrectionsValidation
 {
  static void Need(bool value,string message){if(!value)throw new Exception(message);}
  public static void Run()
  {
   Directory.CreateDirectory(StageACorrectionsBuilder.Output);var report=new StringBuilder();
   try
   {
    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var tutorial=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>();var frame=tutorial.tutorialSpace;var motor=tutorial.player;
    typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(motor,null);
    int probes=0;for(float z=-68;z<=-30;z+=.5f)for(float x=-4;x<=4;x+=.5f)
    {
     Need(Physics.Raycast(frame.TransformPoint(new Vector3(x,3.8f,z)),Vector3.down,out var hit,6,~0,QueryTriggerInteraction.Ignore),"Missing floor at "+x+","+z);
     Need(frame.InverseTransformPoint(hit.point).y>=-1.21f,"Support below expected bedrock at "+x+","+z);probes++;
    }
    foreach(float dt in new[]{1f/30,1f/60,1f/144})foreach(float z in new[]{-58,-57.6f,-57.1f,-49,-48.6f,-48.1f})foreach(float x in new[]{2.8f,3.5f,4.2f})
    {
     motor.ResetPlayer();var body=motor.GetComponent<CharacterController>();body.enabled=false;motor.transform.position=frame.TransformPoint(new Vector3(x,.6f,z));body.enabled=true;Physics.SyncTransforms();int version=motor.ResetVersion;
     for(int i=0;i<Mathf.CeilToInt(2/dt);i++)motor.SimulateMovement(Vector2.zero,false,dt);
     Need(motor.ResetVersion==version&&frame.InverseTransformPoint(motor.transform.position).y>=-1.25f,"Fell below repaired return channel "+x+","+z+" dt="+dt);
    }
    Need(!Physics.Raycast(frame.TransformPoint(new Vector3(0,3,-40)),Vector3.forward,12,~0,QueryTriggerInteraction.Ignore),"Passage head path obstructed");
    Need(Physics.Raycast(frame.TransformPoint(new Vector3(-3,3,-40)),Vector3.forward,out var wall,10)&&wall.collider.name.Contains("shoulder"),"Stone shoulder lacks matching collision");
    report.AppendLine("PASS: "+probes+" editor-only floor probes cover x[-4,4]/z[-68,-30]; 54 arranged drop tests at30/60/144Hz around previously uncovered channels settle without reset; passage is open at head height, shoulders block physically.");
    report.AppendLine("No screenshot was attached to this correction request. Specific hole inferred from authored geometry and reproduced with the channel coverage test; human check of the exact location remains required.");
    File.WriteAllText(StageACorrectionsBuilder.Output+"/geometry-validation.txt",report.ToString());
   }
   catch(Exception e){File.WriteAllText(StageACorrectionsBuilder.Output+"/geometry-validation.txt",report+"FAIL: "+e);throw;}
  }
  public static void Evidence()
  {
   Narrative02ParkourValidation.Evidence();var dest=StageACorrectionsBuilder.Output+"/after";Directory.CreateDirectory(dest);foreach(var f in Directory.GetFiles(Narrative02ParkourBuilder.Output,"*.png"))File.Copy(f,Path.Combine(dest,Path.GetFileName(f)),true);
  }
 }
}
