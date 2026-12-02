using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.InputSystem;
namespace Aquarius.Prototype.Editor
{
 public static class Refinement07Validation
 {
  public const string Output="Builds/Refinement07";
  static readonly BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
  static void Need(bool ok,string reason){if(!ok)throw new Exception(reason);}
  [MenuItem("Aquarius/Refinement07/Validate Shared E Interaction")]
  public static void Menu(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var setup=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}}
  public static void Run()
  {
   Directory.CreateDirectory(Output);var report=new StringBuilder();
   try{
    foreach(float dt in new[]{1f/30,1f/60,1f/144})
    {
     EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var m=s.player;var p=s.bending.portableWater;var w=s.bending.water;
     typeof(FirstPersonMotor).GetMethod("Awake",Hidden).Invoke(m,null);var actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Hidden).GetValue(m);
     try{
      s.cameraOwner.Initialize();s.Initialize();s.SkipOpening();p.requireGourdPickup=false;p.gateWithTutorial=false;p.initialDrawQuantity=40;p.drawingRate=1;p.Initialize();
      Need(s.interactionKey==Key.E&&p.refillKey==Key.E,"Shared E bindings");
      // Make both systems available together to exercise priority despite the normal tutorial gate.
      var body=m.GetComponent<CharacterController>();body.enabled=false;m.transform.SetPositionAndRotation(new Vector3(4500,6,4500),Quaternion.identity);body.enabled=true;s.bending.view.transform.localRotation=Quaternion.identity;Physics.SyncTransforms();s.ProcessInteractionInput(false);
      p.ProcessStorageInput(true,false,dt);Need(p.StoredQuantity==120&&w.SelectedCount==40,"Conflict accounting fixture");
      Refinement03Validation.Place(s,new Vector3(-.75f,1.6f,-10.1f),s.spirit.position);s.Advance(dt);s.ProcessInteractionInput(false);
      Need(s.HasInteractionTarget&&s.InteractionPrompt.StartsWith("E - gently")&&p.RefillControlHint=="E interact","Pickup prompt/priority");
      s.ProcessInteractionInput(true,false);Need(!s.ProcessInteractionInput(true)&&s.Phase==CavernRescueOnboarding.RescuePhase.SeekingSpirit,"Refocus held E picked up");
      s.ProcessInteractionInput(false);Need(s.ProcessInteractionInput(true)&&s.Phase==CavernRescueOnboarding.RescuePhase.CarryingSpirit,"E pickup");
      p.ProcessStorageInput(false,true,dt);Need(p.StoredQuantity==120&&w.SelectedCount==40&&p.RefillControlHint=="Release E","Pickup press also returned/refilled");
      Refinement03Validation.Place(s,new Vector3(-2.3f,1.58f,-10.4f),s.pondRestPoint.position);s.Advance(dt);
      Need(s.CanPlaceAtPond&&s.InteractionPrompt.StartsWith("E - place"),"Beside-pool tolerance/prompt changed");
      for(int i=0;i<20;i++){Need(!s.ProcessInteractionInput(true),"Held pickup E also placed");p.ProcessStorageInput(false,true,dt);}
      Need(s.Phase==CavernRescueOnboarding.RescuePhase.CarryingSpirit&&p.StoredQuantity==120,"Held press priority");
      s.ProcessInteractionInput(false);Need(s.ProcessInteractionInput(true),"Fresh E placement");p.ProcessStorageInput(false,true,dt);
      Need(p.StoredQuantity==120&&w.Droplets.Count==40,"Placement press also touched storage");
      for(int i=0;i<Mathf.CeilToInt((s.rejuvenationDuration+.1f)/dt);i++)s.Advance(dt);
      Need(s.SpiritPartiallyRejuvenated&&s.ControlsLocked,"Rejuvenation/dialogue");int line=s.ConversationLineIndex;
      s.ProcessInteractionInput(false);Need(!s.ProcessInteractionInput(true),"E acted during dialogue");p.ProcessStorageInput(true,true,dt);
      Need(s.ConversationLineIndex==line&&p.StoredQuantity==120&&w.Droplets.Count==40,"E/Q leaked through dialogue");
      s.ProcessSkipInput(false);s.ProcessSkipInput(true);for(int i=0;i<Mathf.CeilToInt((s.powerSharing.Duration+.2f)/dt);i++)s.Advance(dt);
      Need(s.PowersShared&&s.SharedPurposeEstablished&&s.CompanionActivated,"Narrative continuation");
      p.ProcessStorageInput(false,true,dt);Need(p.StoredQuantity==120,"Held dialogue E leaked after unlock");
      m.ResetPlayer();s.Advance(dt);p.SynchronizeReset();Need(!s.ProcessInteractionInput(true),"Reset manufactured E edge");p.ProcessStorageInput(false,true,dt);
      Need(p.StoredQuantity==120&&w.Droplets.Count==40,"Reset/held E duplicated or returned water");
      s.ProcessInteractionInput(false);Need(!p.RefillBlockedByInteraction&&p.RefillControlHint=="E refill / return","Release did not restore storage context");
      report.AppendLine($"PASS {1/dt:F0}Hz: E pickup and beside-pool E placement/prompts; reserve force-enabled to test simultaneous context; same press/hold/refocus/reset cannot place twice or refill/return, dialogue Q/E blocked, rejuvenation/skip/power/companion/reset preserved. Poses/input arranged.");
     }finally{UnityEngine.Object.DestroyImmediate(actions);}
     StorageHold(dt,report);
    }
    NarrativeStageBValidation.Run();Refinement03Validation.Run();
    PortableWater01Validation.Run();Need(!File.ReadAllText(PortableWater01Builder.Output+"/validation.txt").Contains("FAIL:"),"Storage-only regression failed; see portable validation report");
    report.AppendLine("PASS: existing narrative/menu/placement/Space/Enter/reset and storage-only Valley/sandbox/accounting regression suites. Storage-only fixtures explicitly disable narrative; enabled overlap tested above.");
    File.WriteAllText(Output+"/validation.txt",report.ToString());
   }catch(Exception e){File.WriteAllText(Output+"/validation.txt",report+"FAIL: "+e);throw;}
  }
  static void StorageHold(float dt,StringBuilder report)
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var m=s.player;var input=s.bending;var p=input.portableWater;var w=input.water;
   typeof(FirstPersonMotor).GetMethod("Awake",Hidden).Invoke(m,null);var actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Hidden).GetValue(m);
   try{
    s.cameraOwner.Initialize();s.Initialize();s.SkipOpening();s.enabled=false;p.requireGourdPickup=false;p.gateWithTutorial=false;p.initialDrawQuantity=40;p.drawingRate=1;p.Initialize();input.ExternalInputBlocked=false;
    var body=m.GetComponent<CharacterController>();
    void ClearPose(){body.enabled=false;m.transform.SetPositionAndRotation(new Vector3(4500,6,4500),Quaternion.identity);body.enabled=true;input.view.transform.localRotation=Quaternion.identity;Physics.SyncTransforms();}
    ClearPose();input.ProcessGameplayInput(false,false,false,Vector2.zero,0,dt,false,true,false);Need(p.StoredQuantity==120&&w.SelectedCount==40,"Q draw fixture");w.Release();
    var source=s.ordinaryWaterSource;body.enabled=false;m.transform.position=source.transform.position+new Vector3(0,.1f,-1);body.enabled=true;input.view.transform.LookAt(source.transform.position);Physics.SyncTransforms();
    Need(input.TryFindSource(new Ray(input.view.transform.position,input.view.transform.forward),out _,out _),"Refill source not aimed");
    for(int i=0;i<Mathf.CeilToInt(.6f/dt);i++)input.ProcessGameplayInput(false,false,false,Vector2.zero,0,dt,false,false,true);
    Need(p.StoredQuantity==160&&w.Droplets.Count==40,"Holding E did not refill from source");
    ClearPose();input.ProcessGameplayInput(false,false,false,Vector2.zero,0,dt,false,true,false);Need(p.StoredQuantity==120&&w.SelectedCount==40,"Return fixture");
    for(int i=0;i<Mathf.CeilToInt(.3f/dt);i++){input.ProcessGameplayInput(false,false,false,Vector2.zero,0,dt,false,false,true);Need(p.StoredQuantity+w.Droplets.Count==200,"Return lost/duplicated units");}
    Need(p.StoredQuantity==160&&w.SelectedCount==0&&w.Droplets.Count==40,"Holding E did not return selected water");
    report.AppendLine($"PASS {1/dt:F0}Hz: native gameplay entry Q draw, held-E environmental source refill and selected-water return; exact units, no narrative target/sandbox-equivalent context.");
   }finally{UnityEngine.Object.DestroyImmediate(actions);}
  }
 }
}
