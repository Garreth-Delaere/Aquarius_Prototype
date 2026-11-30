using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class IceConstruction01Validation
 {
  static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
  static void Need(bool value,string reason){if(!value)throw new Exception(reason);}
  public static int Components(Mesh mesh){var p=Enumerable.Range(0,mesh.vertexCount).ToArray();int Find(int i){while(p[i]!=i){p[i]=p[p[i]];i=p[i];}return i;}var used=new HashSet<int>();var t=mesh.triangles;for(int i=0;i<t.Length;i+=3){int root=Find(t[i]);p[Find(t[i+1])]=root;p[Find(t[i+2])]=root;used.Add(t[i]);used.Add(t[i+1]);used.Add(t[i+2]);}return used.Select(Find).Distinct().Count();}
  public static void Continuity()
  {
   Directory.CreateDirectory(IceConstruction01Benchmark.Output);var report=new StringBuilder();try{foreach(float dt in new[]{1f/30,1f/60,1f/144}){
    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var w=UnityEngine.Object.FindFirstObjectByType<WaterStream>();w.Initialize();
    foreach(string scenario in new[]{"straight","curve","ascending","descending","near-gap","separate"})
    {
     IceConstruction01Benchmark.Arrange(w,scenario);int commits=0;for(int frame=0;frame<1200&&w.IsHeld;frame++){var old=w.FrozenCount>0?w.FrozenStructures[0].Surface.Collision.sharedMesh.vertices:null;int n=w.AdvanceProgressiveFreeze(true,dt);if(n>0){commits++;if(old!=null){var next=w.FrozenStructures[0].Surface.Collision.sharedMesh.vertices;Need(next.Length>=old.Length,"Geometry lost old vertices");for(int i=0;i<old.Length;i++)Need(next[i]==old[i],"Committed ice moved "+scenario);}}
      if(commits==3&&n>0){var before=w.SelectedCount;var shape=w.FrozenStructures[0].Surface.Collision.sharedMesh.vertices;w.AdvanceProgressiveFreeze(false,.5f);Need(w.IsHeld&&w.SelectedCount==before&&shape.SequenceEqual(w.FrozenStructures[0].Surface.Collision.sharedMesh.vertices),"Pause consumed water or changed ice");}
     }
     Need(!w.IsHeld&&w.FrozenCount==1&&w.FrozenStructures.Sum(x=>x.Snapshot.Count)==160,"Stall/count/object cap "+scenario+" "+w.PartialFreezeMessage);var ice=w.FrozenStructures[0];int components=Components(ice.Surface.Collision.sharedMesh);Need(components==(scenario=="separate"?2:1),"Unexpected fragmentation "+scenario+": "+components);
     if(scenario=="separate")Need(!ice.Surface.Collision.Raycast(new Ray(new Vector3(2802,10,2803),Vector3.down),out _,10),"Invented bridge across intentional gap");
     Need(ice.Surface.Collision.sharedMesh==ice.Surface.Collision.GetComponent<MeshFilter>().sharedMesh,"Render/collision mismatch");ice.AdvanceLifetime(ice.StableDuration+ice.MeltingDuration*.3f);int remaining=ice.RecoverableWaterCount;Need(remaining>0&&remaining<160&&w.Melt(ice)&&w.Droplets.Count==remaining,"Partial melt quantity mismatch");w.ResetWater();
     report.AppendLine($"PASS {1/dt:F0}Hz {scenario}: components={components}, commits={commits}, old vertices fixed, pause/resume, exact160 units, matching collision, partial melt/targeted mass recovery.");
    }
    // Separate held sessions stay independent even if spatially overlapping.
    IceConstruction01Benchmark.Arrange(w,"straight");while(w.IsHeld)w.AdvanceProgressiveFreeze(true,.1f);ProgressiveFreeze01Validation.Arrange(w,new Vector3(2801,4,2800),new Vector3(2801,4,2806));while(w.IsHeld)w.AdvanceProgressiveFreeze(true,.1f);Need(w.FrozenCount==2,"Unrelated sessions merged");var other=w.FrozenStructures[1];Need(w.Melt(w.FrozenStructures[0])&&w.Droplets.Count==160&&other.IsSolid,"Targeted melting consumed other structure");w.ResetWater();
   }
   File.WriteAllText(IceConstruction01Benchmark.Output+"/continuity-validation.txt",report.ToString());}catch(Exception e){File.WriteAllText(IceConstruction01Benchmark.Output+"/continuity-validation.txt",report+"FAIL: "+e);throw;}
  }
  public static void InclinationAndTraversal()
  {
   var report=new StringBuilder();try{foreach(float dt in new[]{1f/30,1f/60,1f/144})
   {
    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var w=UnityEngine.Object.FindFirstObjectByType<WaterStream>();var m=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(m,null);m.ExternalInputBlocked=false;w.Initialize();var view=m.GetComponent<StreamManipulator>().view;var origin=new Vector3(2800,4,2800);
    foreach(string scenario in new[]{"straight","curve","ascending","descending","near-gap"})
    {
     IceConstruction01Benchmark.Arrange(w,scenario);while(w.IsHeld)w.AdvanceProgressiveFreeze(true,dt);var ice=w.FrozenStructures[0];var at=origin+IceConstruction01Benchmark.Point(scenario,.4f);Need(ice.Surface.Collision.Raycast(new Ray(at+Vector3.up*5,Vector3.down),out var normal,10),"No deck at "+scenario);
     float angle=Vector3.Angle(normal.normal,Vector3.up);if(scenario=="ascending"||scenario=="descending")Need(angle>15&&angle<35,"Incorrect pitched deck "+angle);if(scenario=="curve")Need(angle>1,"Curve did not produce actual bank");
     float bankRise=0;var vertices=ice.Surface.ContactVertices;for(int i=0;i<vertices.Length;i+=8)bankRise=Mathf.Max(bankRise,Mathf.Abs(vertices[i+4].y-vertices[i+5].y));if(scenario=="curve")Need(bankRise>.04f,"Only sidewall taper changed; deck remains horizontal");
     var start=origin+IceConstruction01Benchmark.Point(scenario,0);Need(ice.Surface.Collision.Raycast(new Ray(start+Vector3.up*5,Vector3.down),out var top,10),"No takeoff deck");NarrativeStageCValidation.Place(m,view,top.point+Vector3.up*.04f,start+Vector3.forward,dt);float progress=0;
     for(int frame=0;frame<Mathf.CeilToInt(7/dt)&&progress<.96f;frame++)
     {
      var feet=m.transform.position-origin;float closest=float.PositiveInfinity;for(int k=Mathf.Max(0,Mathf.FloorToInt(progress*80)-2);k<=80;k++){float t=k/80f;float d=Vector3.ProjectOnPlane(IceConstruction01Benchmark.Point(scenario,t)-feet,Vector3.up).sqrMagnitude;if(d<closest){closest=d;progress=t;}}
      var target=origin+IceConstruction01Benchmark.Point(scenario,Mathf.Min(1,progress+.065f));var delta=Vector3.ProjectOnPlane(target-m.transform.position,Vector3.up);if(delta.sqrMagnitude>.001f)m.transform.rotation=Quaternion.LookRotation(delta);m.SimulateMovement(Vector2.up,false,dt);Need(m.transform.position.y>origin.y-.7f,"Traversal fell from "+scenario+" at "+m.transform.position);
     }
     Need(progress>=.96f&&!m.IsSliding,"Ordinary-traction traversal failed "+scenario+" progress="+progress);report.AppendLine($"PASS {1/dt:F0}Hz {scenario}: real deck normal {angle:F2}deg, lateral top rise {bankRise:F3}m, ordinary no-jump traversal, no slide physics.");w.ResetWater();
    }
   }
   File.WriteAllText(IceConstruction01Benchmark.Output+"/inclination-traversal.txt",report.ToString());}catch(Exception e){File.WriteAllText(IceConstruction01Benchmark.Output+"/inclination-traversal.txt",report+"FAIL: "+e);throw;}
  }
  public static void SafetyAndCleanup()
  {
   var report=new StringBuilder();try{
    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var w=UnityEngine.Object.FindFirstObjectByType<WaterStream>();var m=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(m,null);w.Initialize();var body=m.GetComponent<CharacterController>();
    IceConstruction01Benchmark.Arrange(w,"straight");while(w.IsHeld)w.AdvanceProgressiveFreeze(true,.1f);w.ResetWater();int baseline=Resources.FindObjectsOfTypeAll<Mesh>().Length;
    IceConstruction01Benchmark.Arrange(w,"straight");Need(w.AdvanceProgressiveFreeze(true,.1f)>0,"Safety fixture first slice");var ice=w.FrozenStructures[0];var before=ice.Surface.Collision.sharedMesh.vertices;var indices=ice.Surface.Collision.sharedMesh.triangles;int count=w.SelectedCount;
    body.enabled=false;m.transform.position=new Vector3(2800,3.4f,2801.2f);body.enabled=true;Physics.SyncTransforms();
    for(int retry=0;retry<8;retry++){Need(w.AdvanceProgressiveFreeze(true,.1f)==0,"Unsafe torso append accepted");Need(w.SelectedCount==count&&before.SequenceEqual(ice.Surface.Collision.sharedMesh.vertices)&&indices.SequenceEqual(ice.Surface.Collision.sharedMesh.triangles)&&ice.IsSolid,"Unsafe append was not atomic");}
    body.enabled=false;m.transform.position=new Vector3(2800,4.065f,2801.2f);body.enabled=true;Physics.SyncTransforms();Need(w.AdvanceProgressiveFreeze(true,.1f)>0,"Safe underfoot append rejected: "+w.PartialFreezeMessage);
    Need(w.FrozenStructures[0].GetComponentsInChildren<WaterIceSurface>(true).Length==2,"Growth scratch duplicated");w.ResetWater();Need(Resources.FindObjectsOfTypeAll<Mesh>().Length==baseline,"Scratch/combined native meshes leaked after cleanup");
    report.AppendLine("PASS: eight repeated unsafe torso appends reject atomically, preserving old collision/vertices/indices/water; safe underfoot append succeeds; exactly one reused scratch; native mesh count returns to warm baseline after reset. Poses arranged, not human recovery play.");File.WriteAllText(IceConstruction01Benchmark.Output+"/safety-cleanup.txt",report.ToString());
   }catch(Exception e){File.WriteAllText(IceConstruction01Benchmark.Output+"/safety-cleanup.txt",report+"FAIL: "+e);throw;}
  }
  public static void BankControl()
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var w=UnityEngine.Object.FindFirstObjectByType<WaterStream>();w.Initialize();var template=w.GetComponent<WaterIceSurface>();float strength=template.curveBankStrength;var origin=new Vector3(2800,4,2800);
   Vector3 Normal(bool mirror){IceConstruction01Benchmark.Arrange(w,"curve");if(mirror){var drops=(List<WaterStream.Droplet>)w.Droplets;for(int i=0;i<drops.Count;i++){var d=drops[i];d.position.x=2*origin.x-d.position.x;drops[i]=d;}}while(w.IsHeld)w.AdvanceProgressiveFreeze(true,.1f);var at=IceConstruction01Benchmark.Point("curve",.4f);if(mirror)at.x=-at.x;Need(w.FrozenStructures[0].Surface.Collision.Raycast(new Ray(origin+at+Vector3.up*5,Vector3.down),out var hit,10),"Missing bank test deck");return hit.normal;}
   try{template.curveBankStrength=0;var flat=Normal(false);Need(Vector3.Angle(flat,Vector3.up)<.2f,"Zero bank strength did not produce neutral horizontal curve");template.curveBankStrength=strength;var left=Normal(false);var right=Normal(true);Need(left.x*right.x<0&&Mathf.Abs(left.x)>.015f&&Mathf.Abs(right.x)>.015f,"Mirroring sculpted turn does not reverse bank");File.WriteAllText(IceConstruction01Benchmark.Output+"/bank-control.txt",$"PASS: zero-strength bank angle {Vector3.Angle(flat,Vector3.up):F2}deg; mirrored curve deck normals {left}/{right}. Bank direction derives from player-authored path curvature, not random particle spread or camera roll. No new input or movement physics.\n");}finally{template.curveBankStrength=strength;w.ResetWater();}
  }
  public static void ConcurrentBudget()
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var w=UnityEngine.Object.FindFirstObjectByType<WaterStream>();w.Initialize();w.ResetWater();var obstacles=new List<GameObject>();
   for(int i=0;i<8;i++){var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.transform.position=new Vector3(2800+i*25,4,2800)+new Vector3(1.3f,.5f,2);go.transform.localScale=new Vector3(.2f,4,.2f);obstacles.Add(go);}Physics.SyncTransforms();int meshes=Resources.FindObjectsOfTypeAll<Mesh>().Length;
   try{
    for(int k=0;k<8;k++){var origin=new Vector3(2800+k*25,4,2800);ProgressiveFreeze01Validation.Arrange(w,origin,origin+Vector3.forward*6);var drops=(List<WaterStream.Droplet>)w.Droplets;for(int i=0;i<160;i++){var d=drops[i];d.position=origin+IceConstruction01Benchmark.Point("curve",1-i/159f);drops[i]=d;}while(w.IsHeld)Need(w.AdvanceProgressiveFreeze(true,.1f)>0,"Concurrent construction unexpectedly blocked");}
    Need(w.FrozenCount==8&&w.FrozenStructures.Sum(x=>x.Snapshot.Count)==1280,"Concurrent object/quantity cap");var timer=System.Diagnostics.Stopwatch.StartNew();foreach(var ice in w.FrozenStructures)ice.CheckAnchoring();timer.Stop();int triangles=w.FrozenStructures.Sum(x=>x.Surface.Collision.sharedMesh.triangles.Length/3);
    ProgressiveFreeze01Validation.Arrange(w,new Vector3(3050,4,2800),new Vector3(3050,4,2806));Need(w.AdvanceProgressiveFreeze(true,.1f)==0&&w.SelectedCount==160&&w.FrozenCount==8,"Ninth structure cap consumed water");Need(w.Melt(w.FrozenStructures[0]),"Cannot free a structure slot");while(w.IsHeld)Need(w.AdvanceProgressiveFreeze(true,.1f)>0,"Cannot resume after freeing slot");Need(w.FrozenCount==8&&w.Droplets.Count+w.FrozenStructures.Sum(x=>x.Snapshot.Count)==1440,"Cap recovery duplicated/lost water");w.ResetWater();Need(Resources.FindObjectsOfTypeAll<Mesh>().Length==meshes,"Concurrent cleanup leaked meshes");File.WriteAllText(IceConstruction01Benchmark.Output+"/concurrent-budget.txt",$"PASS: eight actual160-unit curved structures, {triangles} triangles, one production anchoring sweep across all8 {timer.Elapsed.TotalMilliseconds:F3}ms (editor microbenchmark, not FPS); ninth cap consumes no water, targeted melt frees slot, resume conserves1440 total units; mesh count returns to baseline.\n");
   }finally{w.ResetWater();foreach(var go in obstacles)UnityEngine.Object.DestroyImmediate(go);}
  }
  [MenuItem("Aquarius/Ice Construction01/Validate Continuity and Shape")]
  public static void Menu(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var setup=EditorSceneManager.GetSceneManagerSetup();try{Continuity();InclinationAndTraversal();SafetyAndCleanup();BankControl();ConcurrentBudget();}finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}}
 }
}
