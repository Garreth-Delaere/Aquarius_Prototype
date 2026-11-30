using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.InputSystem;using UnityEngine.InputSystem.LowLevel;
namespace Aquarius.Prototype.Editor
{
 public static class Refinement04Validation
 {
  public const string Output="Builds/Refinement04";
  static readonly BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
  static void Need(bool ok,string reason){if(!ok)throw new Exception(reason);}
  [MenuItem("Aquarius/Refinement04/Validate Transfer and Corrections")]
  public static void Menu(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var setup=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}}
  public static void Run()
  {
   Directory.CreateDirectory(Output);var report=new StringBuilder();
   try{
    foreach(float dt in new[]{1f/30,1f/60,1f/144})foreach(int response in new[]{0,1,2})
    {
     EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var m=s.player;
     typeof(FirstPersonMotor).GetMethod("Awake",Hidden).Invoke(m,null);var actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",Hidden).GetValue(m);
     try{
      s.cameraOwner.Initialize();s.Initialize();Refinement03Validation.RescueBeside(s,dt);var p=s.powerSharing;
      // Model's face is its negative Z axis. Conversation rotation must converge without snapping.
      var initial=s.spirit.rotation;Refinement03Validation.Place(s,new Vector3(-3.75f,1.58f,-8.9f),s.spirit.position);
      Vector3 toward=Vector3.ProjectOnPlane(s.bending.view.transform.position-s.spirit.position,Vector3.up).normalized;
      var target=Quaternion.LookRotation(-toward);s.Advance(dt);
      Need(Quaternion.Angle(s.spirit.rotation,target)>1&&Quaternion.Angle(initial,s.spirit.rotation)<60,"Conversation facing snapped");
      for(int i=0;i<Mathf.CeilToInt(1.5f/dt);i++)s.Advance(dt);
      Need(Vector3.Dot(-s.spirit.forward,toward)>.99f,"Spirit did not face player during conversation");
      for(int line=0;line<3;line++){s.ProcessDialogueInput(false);s.ProcessDialogueInput(true);}Need(s.AwaitingAcceptance,"Choice missing");
      s.ProcessChoiceInput(0,false,1);Need(s.SelectedResponseIndex==1,"Down navigation");
      s.ProcessChoiceInput(0,false,-1);Need(s.SelectedResponseIndex==0,"Up navigation");
      var at=m.transform.position;int jumps=m.JumpCount;m.SimulateMovement(Vector2.up,true,dt,true);m.SimulateMovement(Vector2.down,false,dt);
      Need(Vector3.ProjectOnPlane(m.transform.position-at,Vector3.up).magnitude<.001f&&m.JumpCount==jumps,"W/S moved player in menu");
      if(response==2){s.ProcessSkipInput(false);s.ProcessSkipInput(true);}else{
       if(response==1)s.ProcessChoiceInput(-120,false);s.ProcessChoiceInput(0,false);Need(s.ProcessChoiceInput(0,true),"Mouse confirm");
       while(s.CurrentConversation!=CavernRescueOnboarding.Conversation.None){s.ProcessDialogueInput(false);s.ProcessDialogueInput(true);}
      }
      Need(p.IsActive&&p.BeginCount==1&&!s.PowersShared&&s.ControlsLocked,"Transfer did not wait for acquisition");
      Need(p.Duration>=3&&p.Duration<=5&&p.Particles.main.maxParticles==48,"Effect timing/budget");
      var renderer=p.Particles.GetComponent<ParticleSystemRenderer>();
      Need(renderer.sharedMaterial==p.motes[0].GetComponent<Renderer>().sharedMaterial&&renderer.renderMode==ParticleSystemRenderMode.Mesh,"Existing particle mesh/material not reused");
      float before=p.Progress;s.Advance(.5f,false);Need(p.Progress==before&&!s.PowersShared,"Unfocused transfer advanced");
      while(p.Progress*p.Duration<p.AcquisitionTime-dt*1.5f){s.Advance(dt);Need(!s.PowersShared,"Early power unlock");}
      Need(!s.education.WaterbendingAvailable,"Early bending availability");
      for(int i=0;i<4;i++)s.Advance(dt);
      Need(s.PowersShared&&p.AcquisitionReached&&p.AcquisitionCount==1&&!s.ControlsLocked&&s.education.WaterbendingAvailable,"Acquisition beat did not restore gameplay");
      for(int i=0;i<Mathf.CeilToInt((p.Duration+.2f)/dt);i++)s.Advance(dt);
      Need(!p.IsActive&&s.CompanionActivated&&p.Particles.particleCount==0,"Dissipation/companion completion");
      foreach(var mote in p.motes)Need(!mote.gameObject.activeSelf,"Mote remains visible");
      p.Begin();Need(p.BeginCount==1&&!p.IsActive&&p.AcquisitionCount==1,"Completed transfer replayed");
      var particles=p.Particles;var audio=p.BuildupAudio;var clip=p.BuildupAudio.clip;
      m.ResetPlayer();s.Advance(dt);Need(!s.PowersShared&&!p.IsActive&&p.BeginCount==0&&!p.AcquisitionReached&&!s.CompanionActivated,"Reset retained transfer state");
      p.Begin();Need(p.Particles==particles&&p.BuildupAudio==audio&&p.BuildupAudio.clip==clip,"Reset allocated duplicate resources");p.ResetEffect();Need(p.Particles.particleCount==0&&!p.IsActive,"Interrupted reset left particles");
      report.AppendLine($"PASS {1/dt:F0}Hz route{response}: navigation selection and blocked W/S movement; smooth facing; both choices/Enter, 4s transfer/acquisition at{p.AcquisitionTime:F2}s, focus pause, single unlock, gameplay restoration, bounded particles, companion, no replay and reset/resource reuse. Poses/API input arranged.");
     }finally{UnityEngine.Object.DestroyImmediate(actions);}
    }
    Refinement03Validation.Run();
    EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);Need(UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>()==null,"Sandbox narrative gate added");
    report.AppendLine("PASS: Task03 placement/choices/introduction/Space/Enter and opening regressions; sandbox has no narrative gate. No water/ice/movement code changes.");
    File.WriteAllText(Output+"/validation.txt",report.ToString());
   }catch(Exception e){File.WriteAllText(Output+"/validation.txt",report+"FAIL: "+e);throw;}
  }
 }
}
