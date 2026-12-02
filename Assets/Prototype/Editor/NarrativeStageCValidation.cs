using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class NarrativeStageCValidation
 {
  const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
  public static void Need(bool value,string reason){if(!value)throw new Exception(reason);}
  public static void Place(FirstPersonMotor motor,Camera camera,Vector3 point,Vector3 target,float dt)
  {
   var body=motor.GetComponent<CharacterController>();body.enabled=false;motor.transform.SetPositionAndRotation(point,Quaternion.identity);body.enabled=true;
   typeof(FirstPersonMotor).GetField("verticalVelocity",Private).SetValue(motor,0f);typeof(FirstPersonMotor).GetField("horizontalVelocity",Private).SetValue(motor,Vector3.zero);
   camera.transform.LookAt(target);Physics.SyncTransforms();for(int i=0;i<8;i++)motor.SimulateMovement(Vector2.zero,false,dt);
  }
  public static void Unlock(CavernRescueOnboarding story,float dt)
  {
   var motor=story.player;var input=story.bending;var body=motor.GetComponent<CharacterController>();story.SkipOpening();
   Place(motor,input.view,story.spiritHome.position+new Vector3(.2f,-.2f,-.5f),story.spirit.position,dt);story.Advance(dt);Need(story.TryInteract(),"Actual E pickup failed");
   Place(motor,input.view,story.pondRestPoint.position+new Vector3(.8f,-.27f,.4f),story.pondRestPoint.position,dt);story.Advance(dt);Need(story.TryInteract(),"Actual pond placement failed");
   for(int i=0;i<Mathf.CeilToInt((story.rejuvenationDuration+.1f)/dt);i++)story.Advance(dt);
   Need(story.SkipCurrentConversation()&&story.SharedPurposeEstablished,"Shared purpose skip");
   for(int power=0;power<Mathf.CeilToInt(((story.powerSharing!=null?story.powerSharing.Duration:.7f)+.2f)/dt);power++)story.Advance(dt);
   var frame=story.tutorial.tutorialSpace;Place(motor,input.view,frame.TransformPoint(new Vector3(3.4f,.08f,-.8f)),frame.TransformPoint(new Vector3(3.4f,.035f,1.1f)),dt);story.Advance(dt);
   Need(story.SkipCurrentConversation()&&story.OrdinaryWaterIntroduced,"Ordinary introduction skip");
  }
  public static void Exercise(CavernRescueOnboarding story,float dt,bool initializeMotor)
  {
    var motor=story.player;var input=story.bending;var water=input.water;var lesson=story.education;
    Need(lesson!=null,"Education not installed");if(initializeMotor)typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(motor,null);story.cameraOwner.Initialize();lesson.Initialize();story.Initialize();water.Initialize();water.ResetWater();input.portableWater.Initialize();int reserve=input.portableWater.StoredQuantity;
    input.ProcessGameplayInput(true,true,false,Vector2.zero,0,dt,false);Need(!water.IsHeld&&!lesson.WaterbendingAvailable,"Water available before narrative unlock");
    Unlock(story,dt);lesson.Evaluate(dt);Need(lesson.WaterbendingAvailable&&!story.ControlsLocked,"Unlock blocks player");
    input.view.transform.LookAt(input.view.transform.position+Vector3.up*10);input.ProcessGameplayInput(true,true,false,Vector2.zero,0,dt,false);lesson.Evaluate(dt);Need(!lesson.Acquired,"Empty RMB press counted as acquisition");
    var source=GameObject.Find("Ordinary discovery puddle - endless").GetComponent<WaterSource>();input.view.transform.LookAt(source.transform.position);
    input.ProcessGameplayInput(true,true,false,Vector2.zero,0,dt,false);water.SimulateStep(dt);lesson.Evaluate(dt);Need(lesson.Acquired,"Actual drawn water not counted");
    // Early construction before its lesson: an explicitly arranged water fixture, actual LMB pipeline.
    water.ResetWater();var frame=story.tutorial.tutorialSpace;ProgressiveFreeze01Validation.Arrange(water,frame.TransformPoint(new Vector3(0,.22f,1.6f)),frame.TransformPoint(new Vector3(0,.22f,3.6f)));
    for(int i=0;i<Mathf.CeilToInt(.35f/dt)&&water.FrozenCount==0;i++){input.ProcessGameplayInput(true,false,false,Vector2.zero,0,dt,true);lesson.Evaluate(dt);}
    Need(lesson.Constructed&&!lesson.Sculpted&&water.IsHeld,"Early partial ice not remembered");
    input.view.transform.localRotation=Quaternion.Euler(0,-25,0);
    for(int i=0;i<Mathf.CeilToInt((lesson.manipulationExperienceTime+.5f)/dt);i++)
    {motor.SimulateMovement(i*dt<.4f?Vector2.left:Vector2.zero,false,dt);input.ProcessGameplayInput(true,false,false,new Vector2(6,0),0,dt,false);water.SimulateStep(dt);lesson.Evaluate(dt);}
    Need(lesson.Sculpted,"Sculpt not recognized; held="+water.IsHeld+" selected="+water.SelectedCount+" time="+typeof(WaterbendingEducation).GetField("heldTime",Private).GetValue(lesson)+" first="+typeof(WaterbendingEducation).GetField("firstWater",Private).GetValue(lesson)+" playerStart="+typeof(WaterbendingEducation).GetField("firstPlayer",Private).GetValue(lesson)+" playerNow="+motor.transform.position+" acquired="+lesson.Acquired+" lesson="+lesson.CurrentLesson);
    input.SetHoldDistance(input.maximumManipulationDistance);lesson.Evaluate(dt);input.ApplyScrollDepth(100);lesson.Evaluate(dt);Need(!lesson.DistanceAdjusted,"Clamped scroll counted as depth movement");
    input.ApplyScrollDepth(-1);lesson.Evaluate(dt);Need(lesson.DistanceAdjusted&&lesson.CurrentLesson==WaterbendingEducation.Lesson.StandOnIce,"Meaningful depth or early construction skip failed");
    var ice=water.FrozenStructures[0];var bounds=ice.Surface.Collision.bounds;Need(Physics.Raycast(bounds.center+Vector3.up*5,Vector3.down,out var top,10)&&top.collider==ice.Surface.Collision,"Ice support fixture surface");
    Place(motor,input.view,top.point+Vector3.up*.04f,top.point+Vector3.forward,dt);
    for(int i=0;i<Mathf.CeilToInt(.5f/dt);i++){motor.SimulateMovement(Vector2.zero,false,dt);lesson.Evaluate(dt);}
    Need(lesson.Supported&&motor.GroundIce==ice&&!motor.IsSliding,"Actual owned ice support not detected");
    Place(motor,input.view,frame.TransformPoint(new Vector3(1.8f,.08f,1.5f)),ice.Surface.Collision.bounds.center,dt);
    ice.AdvanceLifetime(ice.StableDuration+ice.MeltingDuration*.15f);lesson.Evaluate(dt);int recoverable=ice.RecoverableWaterCount,loose=water.Droplets.Count;
    input.view.transform.LookAt(ice.Surface.Collision.bounds.center);input.ProcessGameplayInput(false,false,true,Vector2.zero,0,dt,false);lesson.Evaluate(dt);
    Need(lesson.ManuallyMelted&&water.Droplets.Count==loose+recoverable&&!lesson.Reclaimed,"Manual F/recoverable accounting failed");
    for(int i=0;i<Mathf.CeilToInt((lesson.temporaryExplanationTime+.2f)/dt);i++)lesson.Evaluate(dt);
    Need(lesson.Completed&&!lesson.Reclaimed&&lesson.TemporaryIceIntroduced&&!story.ControlsLocked,"Completion still requires reacquisition");Need(input.portableWater.StoredQuantity==reserve,"Lessons spent portable reserve");
    var recovered=water.Droplets[water.Droplets.Count-1].position;input.view.transform.LookAt(recovered);input.ProcessGameplayInput(true,true,false,Vector2.zero,0,dt,false);water.SimulateStep(dt);lesson.Evaluate(dt);
    Need(lesson.Reclaimed&&lesson.Completed,"Optional reacquisition regressed");
    motor.ResetPlayer();story.Advance(dt);lesson.Evaluate(dt);Need(!lesson.Completed&&!lesson.Acquired&&!lesson.WaterbendingAvailable,"Reset did not restore narrative/lesson gates");
  }
  [MenuItem("Aquarius/Narrative Stage C/Validate Waterbending Education")]
  public static void Menu(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var setup=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}}
  public static void Run()
  {
   Directory.CreateDirectory(StageCPresentationValidation.Output);var report=new StringBuilder();
   try{foreach(float dt in new[]{1f/30,1f/60,1f/144}){
    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();Exercise(story,dt,true);
    report.AppendLine($"PASS {1/dt:F0}Hz: narrative unlock and empty-click rejection; real acquisition, actual moving water/actor sculpting, clamped-scroll rejection/effective depth; early partial LMB construction remembered, physical ice support, targeted F with exact remaining-water accounting, real reclaimed pickup, temporary lesson/completion and reset. Water/body poses arranged for fixtures; not human freehand play.");
   }
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var frame=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>().tutorialSpace;int probes=0;
   for(float z=-4;z<=5;z++)for(float x=-5;x<=5;x++){Need(Physics.Raycast(frame.TransformPoint(new Vector3(x,3.5f,z)),Vector3.down,out var floor,5),"Missing practice/continuation floor "+x+","+z);probes++;}
   var overlaps=new Collider[16];foreach(var point in new[]{new Vector3(0,.08f,2.2f),new Vector3(1.2f,.08f,2),new Vector3(-.8f,.08f,2.5f)}){var at=frame.TransformPoint(point);Need(Physics.OverlapCapsuleNonAlloc(at+Vector3.up*.35f,at+Vector3.up*1.45f,.32f,overlaps,~0,QueryTriggerInteraction.Ignore)==0,"Clear experimentation spot obstructed");}
   report.AppendLine("PASS: "+probes+" practice/continuation floor probes and three clear standing-capsule spots; no new mandatory gap or climb.");
   EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);Need(UnityEngine.Object.FindFirstObjectByType<WaterbendingEducation>()==null,"Sandbox gained education gate");report.AppendLine("PASS: independent sandbox has no education component/gate.");
   File.WriteAllText(StageCPresentationValidation.Output+"/education-validation.txt",report.ToString());
   }catch(Exception e){File.WriteAllText(StageCPresentationValidation.Output+"/education-validation.txt",report+"FAIL: "+e);throw;}
  }
 }
}
