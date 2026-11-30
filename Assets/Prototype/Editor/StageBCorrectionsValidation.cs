using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class StageBCorrectionsValidation
 {
  public const string Output="Builds/NarrativeStageB";
  static void Need(bool value,string reason){if(!value)throw new Exception(reason);}
  public static void Run()
  {
   Directory.CreateDirectory(Output);var report=new StringBuilder();
   try{foreach(float dt in new[]{1f/30,1f/60,1f/144}){
    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var motor=story.player;
    typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(motor,null);story.cameraOwner.Initialize();story.Initialize();
    for(int line=0;line<5;line++){for(int i=0;i<Mathf.CeilToInt(3/dt);i++)story.Advance(dt);Need(story.BlackOpacity==1&&story.ControlsLocked,"Cavern revealed while reading");story.TryContinueOpening();}
    story.Advance(dt);Need(story.BlackOpacity<1&&story.BlackOpacity>0&&story.ControlsLocked,"No fade/get-up after final beat");for(int i=0;i<Mathf.CeilToInt((story.GetUpDuration+.1f)/dt);i++)story.Advance(dt);Need(!story.ControlsLocked&&story.BlackOpacity==0,"Get-up did not complete");
    story.RestartRescue(true);story.ProcessSkipInput(true);Need(story.OpeningLineIndex==0,"Held Enter on restart skipped");story.ProcessSkipInput(false);story.ProcessSkipInput(true);Need(story.OpeningLineIndex==5&&!story.AwakeningCompleted&&story.ControlsLocked,"Enter skipped mandatory getting-up");for(int i=0;i<Mathf.CeilToInt((story.GetUpDuration+.1f)/dt);i++)story.Advance(dt);Need(story.AwakeningCompleted&&!story.SpiritPartiallyRejuvenated&&!story.SpiritDiscovered,"Enter bypassed rescue");
    var water=story.bending.water;water.Initialize();water.ResetWater();var origin=new Vector3(3600,4,3600);ProgressiveFreeze01Validation.Arrange(water,origin,origin+Vector3.forward*20);Need(water.FreezeHeld(),"Ice fixture");var body=motor.GetComponent<CharacterController>();motor.ResetPlayer();body.enabled=false;motor.transform.SetPositionAndRotation(origin+new Vector3(0,.14f,1),Quaternion.identity);body.enabled=true;Physics.SyncTransforms();
    Need(!motor.enableIceSliding,"Gameplay ice slide toggle enabled");for(int i=0;i<15;i++)motor.SimulateMovement(Vector2.zero,false,dt);
    for(int i=0;i<Mathf.CeilToInt(.3f/dt);i++)motor.SimulateMovement(Vector2.up,false,dt,true);Need(!motor.IsSliding&&motor.HorizontalSpeed>5,"Standing sprint not ordinary traction");motor.SimulateMovement(Vector2.zero,false,dt);Need(!motor.IsSliding&&motor.HorizontalSpeed<.01f,"Standing coasts while disabled");
    for(int i=0;i<Mathf.CeilToInt(.4f/dt);i++)motor.SimulateMovement(Vector2.up,false,dt,true,true);Need(motor.IsCrouched&&!motor.IsSliding&&motor.HorizontalSpeed<=motor.crouchingSpeed+.01f,"Crouch slide activated");int jumps=motor.JumpCount;motor.SimulateMovement(Vector2.up,true,dt,false,true);Need(motor.JumpCount==jumps+1&&!motor.IsSliding,"Ice jump disabled");
    report.AppendLine($"PASS {1/dt:F0}Hz: black during all opening beats, fade/get-up only after final acknowledgement or Enter, held Enter guard, no rescue skip; default standing/sprint/crouch traction, no glide, ice jump.");
   }
   File.WriteAllText(Output+"/corrections-validation.txt",report.ToString());
   }catch(Exception e){File.WriteAllText(Output+"/corrections-validation.txt",report+"FAIL: "+e);throw;}
  }
 }
}
