using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.InputSystem;
namespace Aquarius.Prototype.Editor
{
 public static class Narrative01Validation
 {
  [MenuItem("Aquarius/Narrative 01/Validate Awakening and Rescue")]
  public static void RunFromMenu()
  {
   if(EditorApplication.isPlayingOrWillChangePlaymode)return;
   if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
   var previous=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{if(previous.Length>0)EditorSceneManager.RestoreSceneManagerSetup(previous);}
  }
  const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
  static void Need(bool value,string message){if(!value)throw new Exception(message);}
  public static void Run()
  {
   Directory.CreateDirectory(Narrative01Builder.Output);var report=new StringBuilder();InputActionAsset actions=null;
   try
   {
    foreach(float dt in new[]{1f/30,1f/60,1f/144})
    {
     EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();Need(story!=null,"Narrative not installed");
     var player=story.player;typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(player,null);actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Private).GetValue(player);
     var body=player.GetComponent<CharacterController>();var input=story.bending;var reserve=player.GetComponent<PortableWaterStorage>();reserve.Initialize();int stored=reserve.StoredQuantity;var bob=story.cameraOwner;bob.Initialize();Need(story.Initialize(),"References invalid");
     Need(story.shortCry!=null&&story.longCry!=null&&story.recoverySound!=null&&story.cavernAmbience!=null,"Placeholder audio not imported");
     var start=player.transform.position;int jumps=player.JumpCount;player.SimulateMovement(Vector2.up,true,dt,true);Need(Vector3.ProjectOnPlane(player.transform.position-start,Vector3.up).magnitude<.001f&&player.JumpCount==jumps,"Opening did not block movement/jump");
     input.ProcessGameplayInput(true,true,false,Vector2.zero,0,dt,true,true);Need(!input.water.IsHeld&&reserve.StoredQuantity==stored,"Opening spent or bent water");Need(!story.TryInteract(),"Opening interaction bypass");
     story.Advance(dt,true);Need(story.BlackOpacity>.99f&&story.CurrentSubtitle.Contains("Heeeelp"),"Opening black/first line");
     for(int line=0;line<5;line++){Need(story.TryContinueOpening(),"Manual opening acknowledgement failed");story.Advance(dt,true);}
     for(int i=0;i<Mathf.CeilToInt((story.GetUpDuration+.1f)/dt);i++)story.Advance(dt,true);
     Need(story.AwakeningCompleted&&!story.ControlsLocked&&!player.ExternalInputBlocked&&!story.look.ExternalInputBlocked&&(input.ExternalInputBlocked==(story.education!=null&&!story.education.WaterbendingAvailable))&&story.BlackOpacity==0&&bob.NarrativeCameraOffset==Vector3.zero,"Opening failed to restore controls/camera");Need(story.ScheduledCryCount==2,"Opening cries repeated or missing");
     story.RestartRescue(true);story.SkipOpening();Need(!story.ControlsLocked&&story.AwakeningCompleted,"Skip failed");
     void Place(Vector3 point,Vector3 lookAt){body.enabled=false;player.transform.SetPositionAndRotation(point,Quaternion.identity);body.enabled=true;input.view.transform.LookAt(lookAt);Physics.SyncTransforms();}
     void ReachSpirit(){Place(story.spiritHome.position+new Vector3(.2f,-.20f,-.5f),story.spirit.position);story.Advance(dt,true);}
     ReachSpirit();Need(story.SpiritDiscovered&&story.CanPickUp,"Spirit not discoverable/reachable on refuge");
     var occlusion=GameObject.CreatePrimitive(PrimitiveType.Cube);occlusion.transform.position=(input.view.transform.position+story.spirit.position)*.5f;occlusion.transform.localScale=Vector3.one*.25f;Physics.SyncTransforms();Need(!story.TryInteract(),"Picked up through a wall");UnityEngine.Object.DestroyImmediate(occlusion);Physics.SyncTransforms();
     Need(story.TryInteract()&&story.Phase==CavernRescueOnboarding.RescuePhase.CarryingSpirit,"Pickup failed");for(int i=0;i<15;i++)story.Advance(dt,true);Need(Vector3.Distance(story.spirit.position,story.spiritHome.position)>.1f,"Carried spirit did not follow");Need(!story.TryInteract()&&story.Phase==CavernRescueOnboarding.RescuePhase.CarryingSpirit,"Spirit dropped outside pond");
     player.ResetPlayer();reserve.SynchronizeReset();story.Advance(dt,true);Need(story.Phase==CavernRescueOnboarding.RescuePhase.SeekingSpirit&&!story.ControlsLocked&&Vector3.Distance(story.spirit.position,story.spiritHome.position)<.02f&&reserve.StoredQuantity==stored,"Reset while carried lost spirit/resources or replayed intro");
     ReachSpirit();Need(story.TryInteract(),"Pickup after reset");Place(story.pondRestPoint.position+new Vector3(.8f,-.27f,.4f),story.pondRestPoint.position);for(int i=0;i<20;i++)story.Advance(dt,true);
     Need(story.CanPlaceAtPond&&story.TryInteract(),"Contextual pond placement failed");var carried=story.spirit.position;story.Advance(dt,true);Need(story.Phase==CavernRescueOnboarding.RescuePhase.Rejuvenating&&story.spirit.position!=story.pondRestPoint.position,"Placement teleported/finished instantly");
     for(int i=0;i<Mathf.CeilToInt((story.rejuvenationDuration+.2f)/dt);i++)story.Advance(dt,true);
     Need(story.SpiritPartiallyRejuvenated&&story.RescueCount==1&&Vector3.Distance(story.spirit.position,story.pondRestPoint.position)<.15f,"Rejuvenation failed");Need(story.eyes[0].localScale.y>.035f,"Recovered eyes still closed");Need(!story.TryInteract(),"Rescued spirit repeat pickup");for(int i=0;i<60;i++)story.Advance(dt,true);Need(story.RescueCount==1,"Rescue repeated");Need(reserve.StoredQuantity==stored,"Narrative changed portable quantity");
     Need(story.spirit.GetComponentsInChildren<Collider>().Length==0&&story.spirit.GetComponentsInChildren<Rigidbody>().Length==0,"Spirit can block/escape");Need(story.pondRestPoint.GetComponentInParent<WaterSource>()==null&&UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None).Length==(story.tutorial.traversal!=null?15:story.stageBEnabled?12:11),"Narrative pool entered gameplay water accounting");
     story.RestartRescue(true);story.enabled=false;if(!Application.isPlaying)typeof(CavernRescueOnboarding).GetMethod("OnDisable",Private).Invoke(story,null);Need(!player.ExternalInputBlocked&&!input.ExternalInputBlocked&&bob.NarrativeCameraOffset==Vector3.zero&&!story.tutorial.ExternalPresentationSuppressed,"Disable strands controls");story.enabled=true;story.SkipOpening();
     story.replayOpeningOnReset=true;player.ResetPlayer();story.Advance(dt,true);Need(story.ControlsLocked,"Optional replay setting ignored");story.SkipOpening();
     report.AppendLine($"PASS {1/dt:F0}Hz: opening sequence/two cries/skip, movement-water-camera restoration, discovery/occlusion/pickup, safe carry/no off-pond drop, near-pond visible placement/rejuvenation exactly once, eyes/appearance, R/disable/replay recovery, quantity/source preservation. Test poses arranged; not human route/emotional engagement.");
     UnityEngine.Object.DestroyImmediate(actions);actions=null;
    }
    EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);Need(UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>()==null,"Sandbox gained narrative");report.AppendLine("PASS: independent sandbox has no narrative component. No flash-freeze/player input reintroduced.");
    File.WriteAllText(Narrative01Builder.Output+"/validation.txt",report.ToString());
   }
   catch(Exception e){report.AppendLine("FAIL: "+e);File.WriteAllText(Narrative01Builder.Output+"/validation.txt",report.ToString());throw;}
   finally{if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);}
  }
 }
}
