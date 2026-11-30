using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class StageDWorldValidation
 {
  static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
  static void Need(bool value,string message){if(!value)throw new Exception(message);}
  [MenuItem("Aquarius/Narrative Stage D/Validate Complete Onboarding")]
  public static void Menu(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var previous=EditorSceneManager.GetSceneManagerSetup();try{NarrativeStageDValidation.Narrative();NarrativeStageDValidation.Parkour();StageDApplicationValidation.Run();Run();}finally{EditorSceneManager.RestoreSceneManagerSetup(previous);}}
  public static void Run()
  {
   Directory.CreateDirectory(NarrativeStageDValidation.Output);var r=new StringBuilder();try{EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var m=s.player;var f=s.tutorial.tutorialSpace;var body=m.GetComponent<CharacterController>();var climb=m.GetComponent<PlayerLedgeClimb>();typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(m,null);s.cameraOwner.Initialize();s.Initialize();s.SkipOpening();var spawn=m.transform.position;
    for(int i=0;i<60;i++)m.SimulateMovement(Vector2.zero,false,1f/60);Need(Mathf.Abs(f.InverseTransformPoint(m.transform.position).y-2)<.1f,"Saved spawn support missing");Need(Physics.Raycast(m.transform.position+Vector3.up*1.7f,Vector3.up,10),"Spawn cave shelter missing");
    foreach(var t in new[]{new Vector3(40,0,0),new Vector3(-40,0,0),new Vector3(20,0,40),new Vector3(-20,0,-40)}){var d=Mathf.Abs(t.x)==40?new Vector3(Mathf.Sign(t.x),0,0):new Vector3(0,0,Mathf.Sign(t.z));NarrativeStageCValidation.Place(m,s.bending.view,new Vector3(t.x,ValleySceneBuilder.GroundHeight(t.x,t.z)+.08f,t.z),t+d,1f/60);m.transform.rotation=Quaternion.LookRotation(d);for(int i=0;i<600;i++)m.SimulateMovement(Vector2.up,i%60==0,1f/60,true);Need(Mathf.Abs(m.transform.position.x)<50&&Mathf.Abs(m.transform.position.z)<50&&!climb.IsClimbing,"Outdoor cliff rim escape/softlock");}
    m.ResetPlayer();Need(Vector3.Distance(m.transform.position,spawn)<.01f,"Reset spawn changed");body.enabled=false;m.transform.position=new Vector3(0,-20,0);body.enabled=true;typeof(FirstPersonMotor).GetMethod("Update",Private).Invoke(m,null);Need(Vector3.Distance(m.transform.position,spawn)<.1f,"Below-world recovery failed");
    // Recover physically through the low side underpass, rather than posing directly on its ramp.
    NarrativeStageCValidation.Place(m,s.bending.view,f.TransformPoint(new Vector3(24,-2.95f,12.1f)),f.TransformPoint(new Vector3(29,-3,12.1f)),1f/60);m.transform.rotation=Quaternion.LookRotation(Vector3.right);for(int i=0;i<100;i++)m.SimulateMovement(Vector2.up,false,1f/60);Need(f.InverseTransformPoint(m.transform.position).x>28.5f,"Recovery underpass blocks standing capsule at "+f.InverseTransformPoint(m.transform.position)+" blocked="+m.ExternalInputBlocked+" overlaps="+string.Join(",",System.Array.ConvertAll(Physics.OverlapSphere(m.transform.position+Vector3.up*.9f,.5f),c=>c.name)));
    m.transform.rotation=Quaternion.LookRotation(Vector3.back);for(int i=0;i<150;i++)m.SimulateMovement(Vector2.up,false,1f/60);Need(f.InverseTransformPoint(m.transform.position).y>.2f,"Underpass does not connect to usable return slope: "+f.InverseTransformPoint(m.transform.position));
    int probes=0;foreach(var range in new[]{new Vector4(5.5f,29.5f,-6,5),new Vector4(21.5f,32.5f,6,20),new Vector4(12,20,13.5f,20)})for(float x=range.x;x<=range.y;x++)for(float z=range.z;z<=range.w;z++){Need(Physics.Raycast(f.TransformPoint(new Vector3(x,-2.8f,z)),Vector3.down,out _,1),"Missing application catch floor "+x+","+z);probes++;}
    var eye=f.TransformPoint(new Vector3(0,4.45f,11));var delta=s.fountainGoal.position-eye;Need(!Physics.Raycast(eye,delta.normalized,out var sight,Mathf.Min(15,delta.magnitude),~0,QueryTriggerInteraction.Ignore),"New exit passage blocks near-field fountain view: "+sight.collider?.name);
    r.AppendLine("PASS: sheltered elevated saved spawn; four original outdoor rim sprint/jump controls; manual and below-world reset; standing-capsule recovery underpass; "+probes+" application lower-floor probes; near-field reveal sightline toward actual provisional fountain is clear. Far valley silhouettes remain a human readability check.");
    EditorSceneManager.OpenScene(IsolatedStartingAreaBuilder.ScenePath);Need(UnityEngine.Object.FindFirstObjectByType<WaterbendingTraversal>()==null&&UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>()==null,"Sandbox gained narrative/traversal");r.AppendLine("PASS: independent sandbox remains separate.");File.WriteAllText(NarrativeStageDValidation.Output+"/world-validation.txt",r.ToString());
   }catch(Exception e){File.WriteAllText(NarrativeStageDValidation.Output+"/world-validation.txt",r+"FAIL: "+e);throw;}
  }
 }
}

