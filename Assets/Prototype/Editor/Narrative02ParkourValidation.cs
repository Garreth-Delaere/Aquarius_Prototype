using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class Narrative02ParkourValidation
 {
  static void Need(bool ok,string why){if(!ok)throw new Exception(why);}
  static FirstPersonMotor Load(out CavernRescueOnboarding story)
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();
   var motor=story.player;typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(motor,null);story.cameraOwner.Initialize();story.Initialize();story.SkipOpening();Physics.SyncTransforms();return motor;
  }
  static void Place(FirstPersonMotor motor,Transform frame,Vector3 local,float yaw=0)
  {
   motor.ResetPlayer();var body=motor.GetComponent<CharacterController>();body.enabled=false;motor.transform.SetPositionAndRotation(frame.TransformPoint(local),Quaternion.Euler(0,yaw,0));body.enabled=true;Physics.SyncTransforms();
   for(int i=0;i<8;i++)motor.SimulateMovement(Vector2.zero,false,1f/60);
  }
  static bool Gap(FirstPersonMotor motor,Transform frame,float start,float jumpAt,float end,bool sprint,float dt)
  {
   Place(motor,frame,new Vector3(0,.48f,start));bool jumped=false;
   for(int i=0;i<Mathf.CeilToInt(4/dt);i++)
   {
    var at=frame.InverseTransformPoint(motor.transform.position);bool press=!jumped&&at.z>=jumpAt;if(press)jumped=true;
    motor.SimulateMovement(Vector2.up,press,dt,sprint);at=frame.InverseTransformPoint(motor.transform.position);
    if(at.z>end&&at.y>.3f)return true;if(at.y< -.2f)return false;
   }
   return false;
  }
  [MenuItem("Aquarius/Narrative 02/Validate Expanded Parkour")]
  public static void Menu(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var setup=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}}
  public static void Run()
  {
   if(File.ReadAllText(ValleySceneBuilder.ScenePath).Contains(StageDSceneBuilder.Root)){NarrativeStageDValidation.Parkour();return;}
   Directory.CreateDirectory(Narrative02ParkourBuilder.Output);var report=new StringBuilder();
   try
   {
    foreach(float dt in new[]{1f/30,1f/60,1f/144})
    {
     var motor=Load(out var story);var frame=story.tutorial.tutorialSpace;
     Need(Gap(motor,frame,-58.5f,-56.7f,-53.7f,false,dt),"Timing jump not achievable "+dt);
     Need(Gap(motor,frame,-50,-47.65f,-42.5f,true,dt),"Sprint jump not achievable "+dt);
     Need(!Gap(motor,frame,-50,-47.65f,-42.5f,false,dt),"Walking unexpectedly crosses sprint gap "+dt);
     Place(motor,frame,new Vector3(0,.48f,-40));int climbs=motor.GetComponent<PlayerLedgeClimb>().ClimbCount;bool pressed=false,reached=false;
     for(int i=0;i<Mathf.CeilToInt(3/dt);i++){var at=frame.InverseTransformPoint(motor.transform.position);bool jump=!pressed&&at.z> -39;if(jump)pressed=true;motor.SimulateMovement(Vector2.up,jump,dt);at=frame.InverseTransformPoint(motor.transform.position);if(at.z> -37&&at.y>1.7f){reached=true;break;}}
     Need(reached&&motor.GetComponent<PlayerLedgeClimb>().ClimbCount>climbs,"High ledge did not complete with jump/forward "+dt);
     foreach(var pos in new[]{new Vector3(3.5f,-1.12f,-55),new Vector3(3.5f,-1.12f,-45)})
     {
      Place(motor,frame,pos,180);bool returned=false;
      for(int i=0;i<Mathf.CeilToInt(2f/dt);i++){motor.SimulateMovement(Vector2.up,false,dt);if(frame.InverseTransformPoint(motor.transform.position).y>.35f){returned=true;break;}}
      Need(returned,"Recovery ramp not walkable "+pos+" final="+frame.InverseTransformPoint(motor.transform.position));
     }
     // Deliberately fall into each catch floor; no respawn or persistent climb state.
     foreach(float z in new[]{-55f,-45.5f})
     {
      Place(motor,frame,new Vector3(0,.48f,z));int version=motor.ResetVersion;
      for(int i=0;i<Mathf.CeilToInt(1.5f/dt);i++)motor.SimulateMovement(Vector2.zero,false,dt);
      var at=frame.InverseTransformPoint(motor.transform.position);
      Need(motor.ResetVersion==version&&at.y> -1.25f&&at.y< -.9f&&!motor.IsClimbing,"Failed jump did not settle safely "+at);
     }
     motor.ResetPlayer();story.Advance(dt);Need(Vector3.Distance(frame.InverseTransformPoint(motor.transform.position),new Vector3(0,.08f,-65.5f))<.02f&&!story.ControlsLocked,"Reset did not use new safe spawn");
     Need(UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None).Length==(story.tutorial.traversal!=null?15:story.stageBEnabled?12:11),"Sources changed");
     report.AppendLine($"PASS {1/dt:F0}Hz: walking timing jump; sprint-only gap compared with walking; jump/forward high ledge; both no-jump return ramps and deliberate catch-floor falls without reset; safe new spawn/reset; source count. Scene controller fixtures, not freehand human play.");
    }
    File.WriteAllText(Narrative02ParkourBuilder.Output+"/validation.txt",report.ToString());
   }
   catch(Exception e){File.WriteAllText(Narrative02ParkourBuilder.Output+"/validation.txt",report+"FAIL: "+e);throw;}
  }
  public static void Evidence()
  {
   Directory.CreateDirectory(Narrative02ParkourBuilder.Output);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();
   var frame=story.tutorial.tutorialSpace;
   foreach(var view in new[]{("01-awakening",new Vector3(1,2,-66),new Vector3(0,1,-59)),("02-timing-gap",new Vector3(2,2.3f,-59),new Vector3(0,.3f,-53)),("03-sprint-gap",new Vector3(-2,2.8f,-50),new Vector3(0,.5f,-42)),("04-high-ledge",new Vector3(2,2.6f,-41),new Vector3(0,2,-35)),("05-combined-ascent",new Vector3(2.5f,3,-20),new Vector3(-2,2,-10.4f)),("06-rescue-rest",new Vector3(3,3.8f,-15),new Vector3(-2.3f,2.1f,-10.5f))})
   {
    var cam=new GameObject("Temporary evidence camera").AddComponent<Camera>();cam.fieldOfView=65;cam.farClipPlane=100;cam.transform.position=frame.TransformPoint(view.Item2);cam.transform.LookAt(frame.TransformPoint(view.Item3));
    try{Narrative01Evidence.Capture(cam,Narrative02ParkourBuilder.Output+"/"+view.Item1+".png");}finally{UnityEngine.Object.DestroyImmediate(cam.gameObject);}
   }
  }
 }
}
