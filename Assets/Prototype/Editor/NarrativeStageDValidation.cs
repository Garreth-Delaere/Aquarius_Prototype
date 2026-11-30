using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class NarrativeStageDValidation
 {
  public const string Output="Builds/NarrativeStageD";
  static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
  static void Need(bool condition,string reason){if(!condition)throw new Exception(reason);}
  public static void Parkour()
  {
   Directory.CreateDirectory(Output);var report=new StringBuilder();
   try{foreach(float dt in new[]{1f/30,1f/60,1f/144}){
    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var m=story.player;var frame=story.tutorial.tutorialSpace;var climb=m.GetComponent<PlayerLedgeClimb>();typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(m,null);story.cameraOwner.Initialize();story.Initialize();story.SkipOpening();
    void Place(Vector3 p,Vector3 direction){NarrativeStageCValidation.Place(m,story.bending.view,frame.TransformPoint(p),frame.TransformPoint(p+direction),dt);m.transform.rotation=Quaternion.LookRotation(frame.TransformDirection(direction));Physics.SyncTransforms();}
    bool Jump(Vector3 from,Vector3 direction,float launchCoordinate,float targetCoordinate,float minimumHeight,bool sprint,bool assist,out int catches)
    {Place(from,direction);climb.assistanceEnabled=assist;int before=climb.ClimbCount;bool jumped=false;for(int i=0;i<Mathf.CeilToInt(5/dt);i++){Vector3 at=frame.InverseTransformPoint(m.transform.position);float progress=Vector3.Dot(at,direction);bool press=!jumped&&progress>=launchCoordinate;if(press)jumped=true;m.SimulateMovement(Vector2.up,press,dt,sprint);at=frame.InverseTransformPoint(m.transform.position);if(Vector3.Dot(at,direction)>targetCoordinate&&at.y>minimumHeight&&!m.IsClimbing){catches=climb.ClimbCount-before;return true;}if(jumped&&at.y<.5f)break;}catches=climb.ClimbCount-before;return false;}
    Need(Jump(new Vector3(3,2.05f,-64),Vector3.forward,-60.95f,-57.5f,1.9f,true,true,out _),"Forward jump failed "+1/dt+" at "+frame.InverseTransformPoint(m.transform.position));
    Need(Jump(new Vector3(3,2.05f,-54.5f),Vector3.left,-1.0f,2.2f,1.9f,true,true,out _),"Left jump failed "+1/dt+" at "+frame.InverseTransformPoint(m.transform.position));
    foreach(float margin in new[]{.25f,.45f,.65f,.85f}){Need(Jump(new Vector3(-4,2.05f,-55.5f),Vector3.forward,-51-margin,-46.3f,2.7f,true,true,out int count)&&count>0,"Sprint/climb failed "+1/dt+" margin "+margin+" at "+frame.InverseTransformPoint(m.transform.position));}
    Need(!Jump(new Vector3(-4,2.05f,-55.5f),Vector3.forward,-51.45f,-46.3f,2.7f,false,true,out _),"Walking bypasses required sprint");
    Need(!Jump(new Vector3(-4,2.05f,-55.5f),Vector3.forward,-51.45f,-46.3f,2.7f,true,false,out _),"Sprint bypasses required climb");climb.assistanceEnabled=true;
    foreach(var ramp in new[]{(new Vector3(9,-1.1f,-64),Vector3.left),(new Vector3(9,-1.1f,-54.5f),Vector3.left),(new Vector3(-10,-1.1f,-54),Vector3.right)}){Place(ramp.Item1,ramp.Item2);for(int i=0;i<Mathf.CeilToInt(2/dt);i++)m.SimulateMovement(Vector2.up,false,dt);Need(frame.InverseTransformPoint(m.transform.position).y>1.9f,"Retry slope inaccessible "+ramp.Item1+" now "+frame.InverseTransformPoint(m.transform.position));}
    int probes=0;for(float z=-68;z<=-34;z+=1)for(float x=-10;x<=10;x+=1){Need(Physics.Raycast(frame.TransformPoint(new Vector3(x,-1.05f,z)),Vector3.down,out var hit,.5f),"Recovery opening "+x+","+z);probes++;}
    report.AppendLine($"PASS {1/dt:F0}Hz: actual forward2.3m and left2m jumps; 4.0m gap/.8m rise sprint+completed climb at four .25-.85m takeoff margins; walk and no-climb controls fail; three retry slopes climbed without jumping; {probes} overhead support probes.");
   }File.WriteAllText(Output+"/parkour-validation.txt",report.ToString());}catch(Exception e){File.WriteAllText(Output+"/parkour-validation.txt",report+"FAIL: "+e);throw;}
  }
  public static void Narrative()
  {
   Directory.CreateDirectory(Output);var report=new StringBuilder();try{NarrativeStageBValidation.Run();StageCPresentationValidation.Run();NarrativeStageCValidation.Run();
    foreach(float dt in new[]{1f/30,1f/60,1f/144}){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(s.player,null);s.cameraOwner.Initialize();s.Initialize();NarrativeStageCValidation.Unlock(s,dt);Need(s.PowersShared&&s.education.WaterbendingAvailable,"Powers unavailable");Need(s.powerSharing!=null&&s.powerSharing.motes.Length==3,"Missing power motes");s.player.ResetPlayer();s.Advance(dt);Need(!s.PowersShared&&!s.education.WaterbendingAvailable,"Power gate reset failed");foreach(var mote in s.powerSharing.motes)Need(!mote.gameObject.activeSelf,"Power mote remains after reset");report.AppendLine($"PASS {1/dt:F0}Hz: narrative acceptance/skip, authored power transfer and water unlock, education discovery outcomes, reset, mote cleanup.");}
    File.WriteAllText(Output+"/narrative-validation.txt",report.ToString());}catch(Exception e){File.WriteAllText(Output+"/narrative-validation.txt",report+"FAIL: "+e);throw;}
  }
 }
}

