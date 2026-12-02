using System;using System.IO;using System.Linq;using System.Reflection;using System.Text;using System.Globalization;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.InputSystem;
namespace Aquarius.Prototype.Editor
{
 public static class Refinement06Validation
 {
  public const string Output=Refinement06Comparison.Output;
  static readonly BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
  static void Need(bool ok,string reason){if(!ok)throw new Exception(reason);}
  [MenuItem("Aquarius/Refinement06/Validate Close Sculpting and Invitation")]
  public static void Menu(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var setup=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}}
  public static void Run()
  {
   Directory.CreateDirectory(Output);var report=new StringBuilder();
   try{
    foreach(float dt in new[]{1f/30,1f/60,1f/144})
    {
     EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var m=s.player;var c=s.companion;var route=s.tutorial.traversal;
     typeof(FirstPersonMotor).GetMethod("Awake",Hidden).Invoke(m,null);var actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Hidden).GetValue(m);
     try{
      s.cameraOwner.Initialize();s.Initialize();NarrativeStageCValidation.Unlock(s,dt);s.education.Initialize();
      typeof(WaterbendingEducation).GetProperty("CurrentLesson").SetValue(s.education,WaterbendingEducation.Lesson.Freeze);
      var action=typeof(WaterbendingEducation).GetMethod("ActionText",Hidden);Need((string)action.Invoke(s.education,null)=="You can freeze it with LMB.","Freeze wording");
      typeof(WaterbendingEducation).GetProperty("CurrentLesson").SetValue(s.education,WaterbendingEducation.Lesson.StandOnIce);
      Need(!((string)action.Invoke(s.education,null)).Contains("low"),"Low shape instruction remains");
      c.ResetCompanion();s.spirit.position=route.companionPoints[0].position;c.BeginGuidance();c.FollowPlayer();
      Refinement03Validation.Place(s,new Vector3(7,.08f,-5.5f),route.companionPoints[1].position);route.Evaluate(dt);
      Need(!route.InvitedIndependentCrossing&&!c.IsLeading,"Invitation still triggers too early");
      Refinement03Validation.Place(s,new Vector3(12,.08f,-5.5f),route.companionPoints[1].position);route.Evaluate(dt,false);
      Need(!route.InvitedIndependentCrossing,"Hidden/unfocused invitation consumed");route.Evaluate(dt,true);
      Need(route.IndependenceHintActive&&route.CurrentHint=="Water Spirit: I'll wait for you on the other side."&&!c.IsLeading,"Edge invitation/expanded bank trigger");
      Need(!s.ControlsLocked&&!s.bending.ExternalInputBlocked,"Invitation blocked water/movement");
      var start=s.spirit.position;
      for(int i=0;i<20;i++){s.Advance(dt);route.Evaluate(dt,false);}
      Need(route.IndependenceHintActive&&!c.IsLeading&&Vector3.Distance(start,s.spirit.position)<.11f,"Hidden invitation expired or spirit departed");
      for(int i=0;i<Mathf.FloorToInt((route.independenceHintDuration-.2f)/dt);i++){s.Advance(dt);route.Evaluate(dt);Need(!c.IsLeading,"Departed before line display finished");}
      for(int i=0;i<Mathf.CeilToInt(.4f/dt);i++){s.Advance(dt);route.Evaluate(dt);}
      Need(c.LeadDestination==route.companionPoints[1]&&!route.IndependenceHintActive,"Invitation did not release departure");
      m.ResetPlayer();s.Advance(dt);route.Evaluate(dt);Need(!route.InvitedIndependentCrossing&&!c.IsLeading,"Invitation reset");
      report.AppendLine($"PASS {1/dt:F0}Hz: exact freeze/shape text; former outside-trigger bank lane, near-edge timing, no hidden consumption, full nonblocking line before departure, focus/presentation pause and reset.");
     }finally{UnityEngine.Object.DestroyImmediate(actions);}
    }
    CloseFreeze(report);
    Refinement06Comparison.After();
    if(File.Exists(Output+"/before-comparison.csv"))
    {
     foreach(float d in new[]{3f,4f,7f})foreach(string g in new[]{"slow","fast","turns","body"})
     {string key=d.ToString("F5",CultureInfo.InvariantCulture)+"-"+g+".bin";Need(File.ReadAllBytes(Output+"/before-"+key).SequenceEqual(File.ReadAllBytes(Output+"/after-"+key)),"Medium/far particle trajectory changed "+key);}
     report.AppendLine("PASS: original-code before/after particle coordinates at3m,4m and7m match byte for byte for all4 identical gesture/body sequences.");
    }
    Refinement05Validation.Run();IceConstruction01Validation.Continuity();IceConstruction01Validation.InclinationAndTraversal();IceLifecycle02Validation.Run();
    report.AppendLine("PASS: Task05 companion/intro/parkour/traversal, continuous inclined ice/collision, manual/natural melting and accounting regressions. Scripted fixtures, not human freehand.");
    File.WriteAllText(Output+"/validation.txt",report.ToString());
   }catch(Exception e){File.WriteAllText(Output+"/validation.txt",report+"FAIL: "+e);throw;}
  }
  static void CloseFreeze(StringBuilder report)
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var m=s.player;var input=s.bending;var w=input.water;
   typeof(FirstPersonMotor).GetMethod("Awake",Hidden).Invoke(m,null);var actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Hidden).GetValue(m);GameObject floor=null;
   try{
    s.cameraOwner.Initialize();s.Initialize();s.SkipOpening();input.ExternalInputBlocked=false;m.ExternalInputBlocked=false;
    var body=m.GetComponent<CharacterController>();body.enabled=false;m.transform.SetPositionAndRotation(new Vector3(4500,6,4500),Quaternion.identity);body.enabled=true;
    floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=new Vector3(4500,5.45f,4500);floor.transform.localScale=new Vector3(60,1,60);Physics.SyncTransforms();
    w.Initialize();w.ResetWater();input.SetHoldDistance(2);Refinement06Comparison.Pose(m,input,-45);w.BeginSource(input.CenteredManipulationTarget);const float dt=1f/60;
    void Step(float yaw,float delta,bool freeze){Refinement06Comparison.Pose(m,input,yaw);input.ProcessGameplayInput(true,false,false,new Vector2(delta/.1f,0),0,dt,freeze);for(int i=0;i<2;i++)w.SimulateStep(dt*.5f);}
    for(int i=0;i<120;i++)Step(-45,0,false);
    float old=-45;for(int i=0;i<84;i++){float yaw=Mathf.Lerp(-45,45,(i+1)/84f);Step(yaw,yaw-old,false);old=yaw;}
    Need(w.SelectedCount==160,"Draw quantity");float length=Refinement06Comparison.OrderedLength(w);
    for(int i=0;i<18;i++)Step(45,0,true);Need(w.FrozenCount==1&&w.SelectedCount>0,"Close progressive partial construction: "+w.FreezeMessage);
    var ice=w.FrozenStructures[0];var fixedVertices=ice.Surface.Collision.sharedMesh.vertices;int frozen=ice.Snapshot.Count;
    for(int i=0;i<12;i++)Step(45,0,false);Need(ice.Snapshot.Count==frozen&&ice.Surface.Collision.sharedMesh.vertices.SequenceEqual(fixedVertices),"Paused close freeze changed ice");
    for(int i=0;i<120&&w.IsHeld;i++)Step(45,0,true);
    Need(!w.IsHeld&&w.FrozenStructures.Sum(x=>x.Snapshot.Count)==160,"Close pause/resume/accounting: "+w.FreezeMessage);
    var point=ice.Snapshot[ice.Snapshot.Count/2].position;Need(ice.Surface.Collision.Raycast(new Ray(point+Vector3.up*3,Vector3.down),out _,6),"Frozen close curve collision");
    Need(w.Melt(ice)&&w.Droplets.Count==160,"Manual close melting volume");
    report.AppendLine($"PASS: actual2m guided gesture, ordered length{length:F3}m, progressive freeze/pause/immutable prefix/resume, matching collision and manual melt recovers160 units. Initial source/body arranged, no particle poses edited.");
   }finally{if(floor!=null)UnityEngine.Object.DestroyImmediate(floor);UnityEngine.Object.DestroyImmediate(actions);}
  }
 }
}
