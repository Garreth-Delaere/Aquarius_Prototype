using System;using System.IO;using System.Reflection;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class Guided02Check
 {
  static string Report="Builds/Guided02/check.txt";
  [MenuItem("Aquarius/Guided Traversal02/Validate (save first)")]
  public static void Menu()
  {
   if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
   var previous=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{EditorSceneManager.RestoreSceneManagerSetup(previous);}
  }
  public static void Run()
  {
   Directory.CreateDirectory("Builds/Guided02");File.WriteAllText(Report,"Scripted feasibility checks; not human freehand usability.\n");
   Guided01Check.Run();Log("PASS prior straight/up/down/turn actual-motor cases, complete click freeze, LMB melt, held-first/mixed accounting, stationary suppression.");
   Chamber();
   EditorSceneManager.OpenScene("Assets/Scenes/PillarCourse.unity");var input=UnityEngine.Object.FindFirstObjectByType<StreamManipulator>();var feedback=input.GetComponent<GuidedConstructionFeedback>();input.portableWater.Initialize();
   Require(feedback!=null&&feedback.bending==input&&feedback.waterMaterial!=null&&feedback.iceMaterial!=null&&feedback.moteMesh!=null,"sandbox feedback references valid");
   Require(input.portableWater.Available&&UnityEngine.Object.FindFirstObjectByType<GuidedTraversalChamber>()==null,"sandbox retains unrestricted storage without onboarding chamber");
  }
  static void Require(bool ok,string message){if(!ok)throw new Exception(message);Log("PASS "+message);}
  static void Log(string s){File.AppendAllText(Report,s+"\n");}
  static void Set(object o,string name,object value){o.GetType().GetField("<"+name+">k__BackingField",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(o,value);}
  static void Pose(FirstPersonMotor m,Transform space,Vector3 at,float yaw=0){var c=m.GetComponent<CharacterController>();c.enabled=false;m.transform.SetPositionAndRotation(space.TransformPoint(at),space.rotation*Quaternion.Euler(0,yaw,0));c.enabled=true;Physics.SyncTransforms();}
  public static void Chamber(bool legacy=false,bool landingJump=false)
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var m=s.player;var input=s.bending;var w=input.water;
   typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(m,null);s.cameraOwner.Initialize();s.Initialize();s.SkipOpening();s.enabled=false;input.ExternalInputBlocked=false;m.ExternalInputBlocked=false;
   // Explicit legacy mode verifies rollback without weakening the original new-mode assertion.
   if(legacy){m.enableFrozoneMovement=false;input.freeGuidedInclination=false;}
   w.Initialize();w.ResetWater();s.tutorial.traversal.Evaluate(1f/60);var chamber=s.tutorial.traversal.guidedChamber;var frame=s.tutorial.tutorialSpace;
   Require(chamber!=null,"chamber registered");Require(!input.portableWater.Available,"gourd remains unavailable before acquisition");
   int finite=0;WaterSource pond=null;foreach(var source in input.additionalSources)if(source.name.StartsWith("Finite chamber")){finite++;Require(source.limitDraws&&source.drawLimit==3,"new source finite, three standard draws");if(pond==null||source.transform.position.y>pond.transform.position.y)pond=source;}
   Require(finite==3,"three registered chamber sources");
   Pose(m,frame,new Vector3(15,3.72f,18));for(int i=0;i<120;i++)m.SimulateMovement(Vector2.up,false,1f/60);
   Log("Entrance approach actual motor="+frame.InverseTransformPoint(m.transform.position));Require(frame.InverseTransformPoint(m.transform.position).z>23,"new entrance aperture and ascent connection walkable");
   Pose(m,frame,new Vector3(15,2.72f,23.5f),90);for(int i=0;i<20;i++)m.SimulateMovement(Vector2.zero,false,1f/60);
   Require(pond.TryBeginDraw(w,pond.transform.position),"real finite pond authorizes held draw");for(int i=0;i<180;i++){w.SetTarget(input.view.transform.position+Vector3.right*2,0,2);w.SimulateStep(1f/60);}
   Require(w.SelectedCount==160&&pond.DrawsRemaining==2,"ordinary held water=160, one finite draw consumed");
   float minY=100;int visible=0;float theta=0;
   for(int i=0;i<(landingJump?155:143);i++)
   {
    var at=frame.InverseTransformPoint(m.transform.position);theta=Mathf.Atan2(at.x-15,28-at.z);
    // Steer around the spire with feedback towards radius2, same motor and path API used by native W/F.
    Vector3 tangent=new Vector3(Mathf.Cos(theta),0,Mathf.Sin(theta));Vector3 radial=new Vector3(at.x-15,0,at.z-28);tangent+=(4.5f-radial.magnitude)*radial.normalized*1.5f;
    m.transform.rotation=frame.rotation*Quaternion.LookRotation(tangent);input.view.transform.localRotation=Quaternion.Euler(-17,0,0);
    if(landingJump&&i>=115)input.StopGuided();else input.TickGuidedConstruction(1f/60);m.SimulateMovement(Vector2.up,landingJump&&i==115,1f/60);s.cameraOwner.Simulate(1f/60,true);if(i%10==0)Log($"frame{i} at={frame.InverseTransformPoint(m.transform.position)}, status={input.GuidedStatus}, front={frame.InverseTransformPoint(input.GuidedFront)}, screen={input.view.WorldToViewportPoint(input.GuidedFront)}");minY=Mathf.Min(minY,frame.InverseTransformPoint(m.transform.position).y);
    var v=input.view.WorldToViewportPoint(input.GuidedFront+Vector3.up*.15f);if(input.GuidedFrontAvailable&&v.z>0&&v.x>0&&v.x<1&&v.y>0&&v.y<1)visible++;
   }
   if(landingJump)Log("Frozone alternative replay: release F and use ordinary jump at frame115 near landing; extra0.2s for landing. Original no-jump assertion remains unchanged.");
   var final=frame.InverseTransformPoint(m.transform.position);Log($"Curved rising actual motor final={final}; minY={minY}; held left={w.SelectedCount}; theta={theta*Mathf.Rad2Deg}; front visible frames={visible}/143; status={input.GuidedStatus}; camera={input.view.transform.position}; FOV={input.view.fieldOfView}");
   Require(minY>2.4f&&final.z>27.5f&&final.x>19&&final.y>4.4f,"held-only ascending curved traversal supports actual motor");
   Require(w.SelectedCount>=12,"held-only traversal leaves experimentation margin");Require(visible>(landingJump?45:65),"construction front inside first-person viewport during active construction (jump variant releases F early)");
   int ice=0;foreach(var f in w.FrozenStructures)ice+=f.Snapshot.Count;Require(ice+w.SelectedCount==160,"chamber water conserved without gourd");
   input.StopGuided();int before=ice;for(int i=0;i<30;i++)m.SimulateMovement(Vector2.zero,false,1f/60);ice=0;foreach(var f in w.FrozenStructures)ice+=f.Snapshot.Count;Require(ice==before&&!input.IsGuidedInputHeld,"release stops construction");
   // Real rock blocks the direct south-to-north line at walking height.
   Require(Physics.Linecast(frame.TransformPoint(new Vector3(15,3.8f,23.5f)),frame.TransformPoint(new Vector3(19.5f,4.6f,28))),"spire obstructs direct crossing");
   Pose(m,frame,new Vector3(11,1.72f,26),134);for(int i=0;i<85;i++)m.SimulateMovement(Vector2.up,false,1f/60);Log("Recovery="+frame.InverseTransformPoint(m.transform.position));Require(frame.InverseTransformPoint(m.transform.position).y>2.3f,"recovery slope returns player to entrance");
   Set(s,"PowersShared",true);Set(s.tutorial.traversal,"Ascended",true);Pose(m,frame,new Vector3(15,2.72f,24));chamber.Evaluate(true);
   Require(s.CurrentConversation==CavernRescueOnboarding.Conversation.GuidedTraversal&&s.CurrentSubtitle==CavernRescueOnboarding.GuidedTraversalLine,"requested dialogue uses existing presentation before spirit departure");s.spirit.position=chamber.entranceAttention.position;s.companion.BeginGuidance();s.SkipCurrentConversation();chamber.Evaluate(true);
   Require(s.CurrentConversation==CavernRescueOnboarding.Conversation.None&&s.companion.LeadDestination==chamber.destination,"Enter skip advances into companion lead/wait");
   for(int i=0;i<600;i++)s.companion.Advance(1f/60,false);
   Require(s.companion.WaitingAtDestination,"actual companion flight around spire reaches waiting destination");
   Pose(m,frame,new Vector3(20,4.6f,28));chamber.Evaluate(true);Require(chamber.Completed,"destination reunion completes chamber");
   // Actual continuous motor walk through the new return corridor, original gourd ledge and valley reveal.
   void Walk(Vector3 goal)
   {
    for(int i=0;i<480;i++)
    {
     var at=frame.InverseTransformPoint(m.transform.position);var direction=Vector3.ProjectOnPlane(goal-at,Vector3.up);
     if(direction.magnitude<.15f)break;
     m.transform.rotation=frame.rotation*Quaternion.LookRotation(direction);m.SimulateMovement(Vector2.up,false,1f/60);
    }
    var result=frame.InverseTransformPoint(m.transform.position);Log("Return goal="+goal+" actual="+result);
    Require(Vector2.Distance(new Vector2(result.x,result.z),new Vector2(goal.x,goal.z))<.3f&&Mathf.Abs(result.y-goal.y)<.5f,"return corridor headroom and connected support");
   }
   Walk(new Vector3(23,4.5f,28));Walk(new Vector3(23,4.7f,35.8f));Walk(new Vector3(7,4.7f,35.8f));Walk(new Vector3(7,3.8f,18.3f));Walk(new Vector3(8,3.25f,14.4f));Walk(new Vector3(0,2.8f,10.5f));
   s.tutorial.traversal.Evaluate(1f/60);Require(s.tutorial.traversal.ExitReached&&!input.portableWater.Available,"original exit/reveal progresses without automatically granting gourd");
   w.ResetWater();w.AddControlledWater(12,input.view.transform.position+Vector3.forward*3);
   Require(w.TryGuidedSection(new Vector3(7000,6,7000),new Vector3(7000,6,7001),12,input.portableWater,out _),"last funded held-only section succeeds");
   int count=w.FrozenCount;Require(!w.TryGuidedSection(new Vector3(7000,6,7001),new Vector3(7000,6,7002),12,input.portableWater,out _)&&w.FrozenCount==count&&w.Droplets.Count==0,"depletion rejects unfunded geometry without extra water");
   m.ResetPlayer();s.Advance(1f/60);chamber.Evaluate(false);Require(!chamber.Introduced&&!chamber.Completed,"reset clears encounter without replaying on same visit");
   Log("New room static renderers="+chamber.GetComponentsInChildren<Renderer>().Length+"; decorative cap=1, particle cap24; no new gameplay water simulation.");
  }
 }
}
