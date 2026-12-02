using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.InputSystem;
namespace Aquarius.Prototype.Editor
{
 public static class Refinement08Validation
 {
  public const string Output="Builds/Refinement08";
  static readonly BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
  static void Need(bool ok,string reason){if(!ok)throw new Exception(reason);}
  [MenuItem("Aquarius/Refinement08/Validate Physical Gourd")]
  public static void Menu(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var setup=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}}
  public static void Run()
  {
   Directory.CreateDirectory(Output);var report=new StringBuilder();
   try{
    foreach(float dt in new[]{1f/30,1f/60,1f/144})
    {
     EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var m=s.player;var input=s.bending;var p=input.portableWater;var w=input.water;var g=s.gourdPickup;
     typeof(FirstPersonMotor).GetMethod("Awake",Hidden).Invoke(m,null);var actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Hidden).GetValue(m);
     try{
      s.cameraOwner.Initialize();s.Initialize();p.Initialize();Need(g!=null&&g.gameObject.activeSelf&&p.requireGourdPickup&&!p.GourdAcquired,"Pickup not installed");
      Need(!p.Available&&!p.IndicatorVisible&&p.StoredQuantity==160,"Storage/HUD before acquisition");
      typeof(EnvironmentalOnboarding).GetProperty("Finished").SetValue(s.tutorial,true);p.gateWithTutorial=false;Need(!p.Available,"Automatic exit/config bypassed pickup");p.gateWithTutorial=true;
      NarrativeStageCValidation.Unlock(s,dt);Need(!p.Available&&!p.IndicatorVisible,"Powers/education auto-granted gourd");
      input.ProcessGameplayInput(false,false,false,Vector2.zero,0,dt,false,true,true);Need(p.StoredQuantity==160&&w.Droplets.Count==0,"Pre-pickup storage created water");
      var body=m.GetComponent<CharacterController>();var frame=s.tutorial.tutorialSpace;
      void Place(Vector3 at,Vector3 target){body.enabled=false;m.transform.SetPositionAndRotation(at,Quaternion.identity);body.enabled=true;input.view.transform.LookAt(target);Physics.SyncTransforms();s.Advance(dt);}
      void Beside(float side){Vector3 at=g.transform.position+frame.right*side;if(Physics.Raycast(at+Vector3.up,Vector3.down,out var hit,2))at.y=hit.point.y+.025f;Place(at,g.InteractionPoint);}
      Place(g.transform.position+frame.right*7,g.InteractionPoint);Need(!g.CanPickUp,"Distant pickup");
      Beside(-1.2f);Need(g.CanPickUp,"Cannot return from mouth side to collect");Beside(1.2f);s.ProcessInteractionInput(false);Need(g.CanPickUp&&s.InteractionPrompt=="E \u2014 Pick up water gourd.","Pickup prompt/reach");
      var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=(input.view.transform.position+g.InteractionPoint)*.5f;wall.transform.localScale=Vector3.one*.25f;Physics.SyncTransforms();Need(!g.CanPickUp&&!s.ProcessInteractionInput(true),"Pickup through wall");UnityEngine.Object.DestroyImmediate(wall);Physics.SyncTransforms();s.ProcessInteractionInput(false);
      Need(s.ProcessInteractionInput(true)&&p.GourdAcquired&&p.Available&&p.IndicatorVisible&&!g.gameObject.activeSelf,"E acquisition/HUD");
      Need(p.StoredQuantity==160&&!g.TryCollect()&&!p.TryAcquireGourd(),"Duplicate grant");
      for(int i=0;i<12;i++){s.ProcessInteractionInput(true);p.ProcessStorageInput(true,true,dt);}
      Need(p.StoredQuantity==160&&w.Droplets.Count==0&&p.AwaitingAcquisitionInputRelease,"Pickup E/Q also operated storage");
      s.ProcessInteractionInput(false);p.ProcessStorageInput(true,false,dt);Need(p.AwaitingAcquisitionInputRelease&&w.Droplets.Count==0,"Held Q drew on acquisition");p.ProcessStorageInput(false,false,dt);Need(!p.AwaitingAcquisitionInputRelease,"Release did not enable controls");
      p.initialDrawQuantity=40;p.drawingRate=1;
      void ClearPose(){Place(new Vector3(4500,6,4500),new Vector3(4500,7.6f,4510));input.view.transform.localRotation=Quaternion.identity;}
      ClearPose();input.ProcessGameplayInput(false,false,false,Vector2.zero,0,dt,false,true,false);Need(p.StoredQuantity==120&&w.SelectedCount==40,"Q after pickup");
      for(int i=0;i<Mathf.CeilToInt(.3f/dt);i++)input.ProcessGameplayInput(false,false,false,Vector2.zero,0,dt,false,false,true);
      Need(p.StoredQuantity==160&&w.Droplets.Count==0,"E return/accounting");
      input.ProcessGameplayInput(false,false,false,Vector2.zero,0,dt,false,true,false);w.Release();var source=s.ordinaryWaterSource;Place(source.transform.position+new Vector3(0,.1f,-1),source.transform.position);
      for(int i=0;i<Mathf.CeilToInt(.6f/dt);i++)input.ProcessGameplayInput(false,false,false,Vector2.zero,0,dt,false,false,true);
      Need(p.StoredQuantity==160&&w.Droplets.Count==40,"Held E refill after pickup");
      ClearPose();input.ProcessGameplayInput(false,false,false,Vector2.zero,0,dt,false,true,false);Need(p.StoredQuantity==120&&w.Droplets.Count==80,"R accounting fixture");
      m.ResetPlayer();s.Advance(dt);p.SynchronizeReset();Need(p.GourdAcquired&&p.Available&&!g.gameObject.activeSelf&&p.StoredQuantity==120&&w.Droplets.Count==80,"R respawned/refilled/lost gourd or water");
      Need(!g.TryCollect()&&!p.TryAcquireGourd(),"R enabled duplicate acquisition");
      report.AppendLine($"PASS {1/dt:F0}Hz: no pre-pickup HUD/storage or automatic exit unlock; visible/reachable prop from both directions, E prompt, range/LOS, one acquisition, E/Q release protection; native Q draw/E return/refill, exact quantities, R retains owned gourd/remaining water without respawn/refill. Poses/input arranged.");
     }finally{UnityEngine.Object.DestroyImmediate(actions);}
     EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();p=s.bending.portableWater;p.Initialize();Need(!p.GourdAcquired&&!p.Available&&!p.IndicatorVisible&&p.StoredQuantity==160&&s.gourdPickup.gameObject.activeSelf,"Scene restart not fresh");
    }
    EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);var sandbox=UnityEngine.Object.FindFirstObjectByType<PortableWaterStorage>();sandbox.Initialize();Need(!sandbox.requireGourdPickup&&sandbox.Available&&sandbox.StoredQuantity==160,"Sandbox storage restricted");
    Refinement07Validation.Run();StageDApplicationValidation.Run();
    report.AppendLine("PASS: scene restart fresh locked pickup/reserve, sandbox immediate storage; shared E/narrative/storage regressions and physical mandatory water crossings/ascent/exit (missing gourd stays locked).");
    File.WriteAllText(Output+"/validation.txt",report.ToString());
   }catch(Exception e){File.WriteAllText(Output+"/validation.txt",report+"FAIL: "+e);throw;}
  }
 }
}
