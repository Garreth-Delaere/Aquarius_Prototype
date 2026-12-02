using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.InputSystem;
namespace Aquarius.Prototype.Editor
{
 public static class Refinement05Validation
 {
  public const string Output="Builds/Refinement05";
  static readonly BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
  static void Need(bool ok,string reason){if(!ok)throw new Exception(reason);}
  [MenuItem("Aquarius/Refinement05/Validate Independence and Guidance")]
  public static void Menu(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var setup=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}}
  public static void Run()
  {
   Directory.CreateDirectory(Output);var report=new StringBuilder();
   try{
    foreach(float dt in new[]{1f/30,1f/60,1f/144})
    {
     EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var m=s.player;var c=s.companion;var route=s.tutorial.traversal;var frame=s.tutorial.tutorialSpace;
     typeof(FirstPersonMotor).GetMethod("Awake",Hidden).Invoke(m,null);var actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Hidden).GetValue(m);
     try{
      s.cameraOwner.Initialize();s.Initialize();s.SkipOpening();
      void Place(Vector3 local){Refinement03Validation.Place(s,local,frame.TransformPoint(local+Vector3.forward));}
      var winding=s.tutorial.windingParkour;
      Place(new Vector3(3,2.08f,-65));Need(winding.CurrentPrompt=="Use WASD and Space to jump onto the next rock.","Initial instruction");
      Place(new Vector3(3,2.08f,-55));Need(winding.CurrentPrompt==null,"Left-turn hint remains/replaced");
      Place(new Vector3(-4,2.08f,-54.5f));Need(winding.CurrentPrompt=="Left Shift while walking to Sprint.","Sprint instruction");
      foreach(float z in new[]{-31f,-19f,-13f}){Place(new Vector3(0,1.55f,z));s.tutorial.Evaluate();Need(s.tutorial.CurrentPrompt==null,"Second-room/barrier hint remains at "+z);}
      var waterLines=(string[])typeof(CavernRescueOnboarding).GetField("WaterLines",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
      Need(waterLines.Length==1&&waterLines[0]=="Water Spirit: With a bit of my power, you can guide water.","Concise introduction");
      NarrativeStageCValidation.Unlock(s,dt);Need(s.PowersShared&&s.OrdinaryWaterIntroduced,"Introduction progression");
      s.education.Initialize();int liquid=s.bending.water.Droplets.Count,ice=s.bending.water.FrozenCount;
      void Tick(float seconds){for(int i=0;i<Mathf.CeilToInt(seconds/dt);i++){s.Advance(dt);route.Evaluate(dt);s.education.Evaluate(dt);}}
      c.ResetCompanion();s.spirit.position=route.companionPoints[0].position;c.BeginGuidance();c.FollowPlayer();
      Place(new Vector3(12,.08f,2));route.Evaluate(dt);
      Need(route.InvitedIndependentCrossing&&route.IndependenceHintActive&&route.CurrentHint=="Water Spirit: I'll wait for you on the other side.","First invitation missing");
      Need(!c.IsLeading,"Spirit left before invitation");Tick(route.independenceHintDuration+7);Need(c.LeadDestination==route.companionPoints[1],"First destination wrong");
      Need(c.WaitingAtDestination&&Vector3.Distance(s.spirit.position,route.companionPoints[1].position)<.55f,"First flight/wait failed: "+frame.InverseTransformPoint(s.spirit.position));
      int queries=c.CollisionQueries,recoveries=c.RecoveryCount;Tick(5);
      Need(c.WaitingAtDestination&&c.RecoveryCount==recoveries&&c.CollisionQueries-queries<80,"Wait snapped back or exceeded old query cadence");
      s.education.Evaluate(dt);Need(c.LeadDestination==route.companionPoints[1],"Practice attention stole crossing destination");
      Place(new Vector3(11,-2.95f,-5.5f));route.Evaluate(dt);Need(!c.IsLeading&&!route.FirstCrossing,"Failed attempt did not resume recovery");Tick(3);
      Need(c.RecoveryCount>recoveries||Vector3.Distance(s.spirit.position,m.transform.position)<5,"Existing recovery did not reunite companion");
      Place(new Vector3(12,.08f,2));route.Evaluate(dt);Need(c.IsLeading&&!route.IndependenceHintActive,"Retry repeated invitation or lost destination");Tick(7);
      Need(c.WaitingAtDestination,"Retry flight failed");
      Place(new Vector3(27,1.4f,3.5f));route.Evaluate(dt);Need(route.FirstCrossing&&c.LeadDestination==route.companionPoints[2],"Alternate first landing not accepted");Tick(7);
      Need(c.WaitingAtDestination&&string.IsNullOrEmpty(route.CurrentHint),"Second wait/repeated dialogue: "+frame.InverseTransformPoint(s.spirit.position));
      Place(new Vector3(26,1.2f,15));route.Evaluate(dt);Need(route.SecondCrossing&&c.LeadDestination==route.companionPoints[3],"Second reunion/ascent destination");Tick(7);
      Need(c.WaitingAtDestination,"Ascent flight blocked: "+frame.InverseTransformPoint(s.spirit.position));
      Place(new Vector3(15,3.65f,17));route.Evaluate(dt);Need(route.Ascended&&!c.IsLeading,"Upper reunion did not resume normal guidance");
      Need(s.bending.water.Droplets.Count==liquid&&s.bending.water.FrozenCount==ice,"Companion created water/ice");
      m.ResetPlayer();s.Advance(dt);route.Evaluate(dt);Need(!route.InvitedIndependentCrossing&&!route.FirstCrossing&&!route.SecondCrossing&&!route.Ascended&&!c.IsLeading&&!c.IsActive,"Reset retained progression/lead mode");
      report.AppendLine($"PASS {1/dt:F0}Hz: all5 instruction corrections (second room/barrier locations), concise intro/control compatibility; actual companion sphere-cast flight/wait at all3 destinations, no follow snap/attention override, fall recovery/retry without repeated speech, alternate landing positions, reunion, reset and no generated water/ice. Player poses arranged, companion motion simulated; not human route play.");
     }finally{UnityEngine.Object.DestroyImmediate(actions);}
    }
    NarrativeStageBValidation.Run();NarrativeStageDValidation.Parkour();StageDApplicationValidation.Run();
    report.AppendLine("PASS: existing shared-purpose/choice/skip/power/ordinary-water/reset checks, physical parkour and actual progressive-ice crossings/ascent in alternate lanes/heights with recovery routes.");
    File.WriteAllText(Output+"/validation.txt",report.ToString());
   }catch(Exception e){File.WriteAllText(Output+"/validation.txt",report+"FAIL: "+e);throw;}
  }
 }
}
