using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class NarrativeStageBValidation
 {
  static void Need(bool value,string message){if(!value)throw new Exception(message);}
  [MenuItem("Aquarius/Narrative Stage B/Validate Shared Purpose")]
  public static void Menu(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var setup=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}}
  public static void Run()
  {
   Directory.CreateDirectory(StageBCorrectionsValidation.Output);var report=new StringBuilder();
   try{foreach(float dt in new[]{1f/30,1f/60,1f/144}){
    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();Need(story.stageBEnabled&&story.companion!=null,"Stage B references missing");var motor=story.player;var body=motor.GetComponent<CharacterController>();
    typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(motor,null);story.cameraOwner.Initialize();story.Initialize();story.SkipOpening();story.bending.portableWater.Initialize();int reserve=story.bending.portableWater.StoredQuantity;
    Need(!story.SkipCurrentConversation()&&!story.SharedPurposeEstablished,"Enter bypassed mandatory rescue");
    void Place(Vector3 point,Vector3 target){body.enabled=false;motor.transform.SetPositionAndRotation(point,Quaternion.identity);body.enabled=true;story.bending.view.transform.LookAt(target);Physics.SyncTransforms();for(int i=0;i<8;i++)motor.SimulateMovement(Vector2.zero,false,dt);}
    void Rescue(){Place(story.spiritHome.position+new Vector3(.2f,-.2f,-.5f),story.spirit.position);story.Advance(dt);Need(story.TryInteract(),"E pickup");Place(story.pondRestPoint.position+new Vector3(.8f,-.27f,.4f),story.pondRestPoint.position);story.Advance(dt);Need(story.TryInteract(),"E placement");for(int i=0;i<Mathf.CeilToInt((story.rejuvenationDuration+.1f)/dt);i++)story.Advance(dt);}
    Rescue();Need(story.SpiritPartiallyRejuvenated&&story.CurrentConversation==CavernRescueOnboarding.Conversation.SharedPurpose&&story.ControlsLocked&&!story.SharedPurposeEstablished&&!story.companion.IsActive,"Post-rescue conversation did not wait");
    int purposeBeats=story.ConversationLineCount;for(int line=0;line<purposeBeats;line++)
    {
     Need(story.ConversationLineIndex==line,"Conversation beat mismatch");if(story.powerSharing!=null&&line==3)Need(story.AwaitingAcceptance&&!story.PlayerOfferedHelp,"Silent acceptance was not explicit");if(story.powerSharing!=null&&line>3)Need(story.PlayerOfferedHelp&&!story.PowersShared,"Acceptance/power timing wrong");story.Advance(3);Need(story.ConversationLineIndex==line,"Important dialogue timed out");
     story.ProcessDialogueInput(false);story.ProcessDialogueInput(true);for(int i=0;i<10;i++)story.ProcessDialogueInput(true);
     if(line<purposeBeats-1)Need(story.ConversationLineIndex==line+1,"Held Space skipped conversation beats");
    }
    for(int power=0;power<Mathf.CeilToInt(((story.powerSharing!=null?story.powerSharing.Duration:.7f)+.2f)/dt);power++)story.Advance(dt);
    Need(story.PlayerOfferedHelp&&story.SharedPurposeEstablished&&story.ObjectiveText.Contains("Spirit Fountain")&&story.companion.IsActive&&!story.ControlsLocked,"Shared purpose completion events");Need(!story.look.ExternalInputBlocked,"Conversation left look locked");
    int queries=story.companion.CollisionQueries;for(int i=0;i<Mathf.CeilToInt(1/dt);i++)story.Advance(dt);Need(story.companion.CollisionQueries-queries<20,"Companion query budget exceeded");
    Place(new Vector3(3600,0,3600),new Vector3(3600,1,3601));for(int i=0;i<Mathf.CeilToInt(.5f/dt);i++)story.Advance(dt);Need(story.companion.RecoveryCount>0&&Vector3.Distance(story.spirit.position,motor.transform.position)<4,"Separated companion not recovered");
    var frame=story.tutorial.tutorialSpace;Place(frame.TransformPoint(new Vector3(1,.08f,1.2f)),story.ordinaryWaterSource.transform.position);story.Advance(dt);Need(story.OrdinaryWaterArrived&&story.CurrentConversation==CavernRescueOnboarding.Conversation.OrdinaryWater,"Ordinary-water arrival");
    story.ProcessSkipInput(false);story.ProcessSkipInput(true);Need(story.OrdinaryWaterIntroduced&&!story.ControlsLocked&&story.companion.IsActive&&!story.companion.IsGuiding,"Enter did not finish water introduction");
    story.Advance(4);Need(story.CurrentConversation==CavernRescueOnboarding.Conversation.None,"Completed dialogue repeated");
    Need(story.spirit.GetComponentsInChildren<Collider>().Length==0&&story.spirit.GetComponentsInChildren<Rigidbody>().Length==0,"Companion blocks movement or targeting");
    Need(story.fountainGoal!=null&&story.fountainGoal.position.y>16&&story.fountainGoal.position.y<17.5f,"Fountain not assigned to inspected second-highest individual structure");
    Need(story.bending.portableWater.StoredQuantity==reserve,"Narrative modified portable reserve");motor.ResetPlayer();story.Advance(dt);Need(!story.SharedPurposeEstablished&&!story.OrdinaryWaterIntroduced&&!story.companion.IsActive&&!story.ControlsLocked,"R failed to reset Stage B");
    Rescue();Need(story.SkipCurrentConversation()&&story.SharedPurposeEstablished,"Post-rescue Enter skip missing completion events");for(int power=0;power<Mathf.CeilToInt(((story.powerSharing!=null?story.powerSharing.Duration:.7f)+.2f)/dt);power++)story.Advance(dt);Need(story.PowersShared&&story.companion.IsActive,"Skipped transfer did not complete");
    motor.ResetPlayer();story.Advance(dt);Need(story.bending.portableWater.StoredQuantity==reserve,"Reset refilled or spent reserve");
    report.AppendLine($"PASS {1/dt:F0}Hz: real E rescue triggers authored silent-protagonist beats; held Space guards, shared objective/help/guide events, separation recovery/query cap; ordinary-water arrival/Enter skip/follow, no repeats, reset and reserve/source compatibility. Poses arranged; human readability remains unverified.");
   }
   File.WriteAllText(StageBCorrectionsValidation.Output+"/stage-b-validation.txt",report.ToString());
   }catch(Exception e){File.WriteAllText(StageBCorrectionsValidation.Output+"/stage-b-validation.txt",report+"FAIL: "+e);throw;}
  }
  public static void Evidence()
  {
   Directory.CreateDirectory(StageBCorrectionsValidation.Output);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var frame=story.tutorial.tutorialSpace;
   foreach(var view in new[]{("continuation",new Vector3(1,3,-9.8f),new Vector3(3,1,-4)),("ordinary-water-chamber",new Vector3(4.5f,2.8f,-2.5f),new Vector3(-1,1,1.2f))})
   {var camera=new GameObject("Temporary Stage B view").AddComponent<Camera>();camera.fieldOfView=65;camera.farClipPlane=100;camera.transform.position=frame.TransformPoint(view.Item2);camera.transform.LookAt(frame.TransformPoint(view.Item3));try{Narrative01Evidence.Capture(camera,StageBCorrectionsValidation.Output+"/"+view.Item1+".png");}finally{UnityEngine.Object.DestroyImmediate(camera.gameObject);}}
  }
 }
}
