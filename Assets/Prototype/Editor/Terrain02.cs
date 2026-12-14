using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor
{
 public static class Terrain02
 {
  public const string Output="Builds/Terrain02",RootName="Terrain 02 - landmarks and framed views";
  public static void Inspect()
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);
   var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var list=new System.Collections.Generic.List<string>();
   foreach(var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None).Where(r=>r.bounds.center.z> -34&&r.bounds.center.y> -5))
    if(r.name.Contains("gate")||r.name.Contains("pillar")||r.name.Contains("spire")||r.name.Contains("outcrop")||r.name.Contains("rock")||r.name.Contains("ridge"))list.Add(r.name+" pos="+r.transform.position+" scale="+r.transform.localScale+" bounds="+r.bounds+" parent="+r.transform.parent?.name);
   list.Add("LAKE "+s.player.GetComponent<CombatSurvival>().encounter.atmosphere.lake.waterSurfaceRenderer.bounds);
   foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t=>t.name.Contains("Stone gate")))list.Add("GATE "+t.name+" "+t.position+" "+t.localScale);
   File.WriteAllLines(Output+"/inspection.txt",list);
  }

  static System.Collections.Generic.HashSet<string> changed=new System.Collections.Generic.HashSet<string>();
  static void Track(UnityEngine.Object o){changed.Add(GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId.ToString());EditorUtility.SetDirty(o);}
  public static Vector3 Top(float x,float z,Transform ignore=null)
  {
   var hits=Physics.RaycastAll(new Vector3(x,150,z),Vector3.down,300,~0,QueryTriggerInteraction.Ignore).Where(h=>h.collider.GetComponentInParent<FireGhoul>()==null&&h.collider.GetComponentInParent<FirstPersonMotor>()==null&&(ignore==null||!h.collider.transform.IsChildOf(ignore))).OrderBy(h=>h.distance).ToArray();
   if(hits.Length==0)throw new Exception("No ground at "+x+","+z);return hits[0].point;
  }
  public static void Apply()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);changed.Clear();
   if(GameObject.Find(RootName)!=null)throw new Exception("Terrain02 already authored; preserve human edits.");
   var root=new GameObject(RootName).transform;var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var c=s.fountainChapter;
   var spot=new GameObject("Restored companion - summit waiting position").transform;spot.SetParent(c.transform,false);spot.position=s.fountainGoal.position+new Vector3(-2.2f,.9f,-1.4f);c.restoredWaitingSpot=spot;Track(c);Track(c.transform);
   // Reuse the existing three-piece gate as a single memorable middle-lake silhouette.
   SmoothArchBank(s);ConfigureArch(s);
   var guardian=GameObject.Find("Weathered outcrop 4").transform;var ground=Top(27,-20);guardian.localScale=new Vector3(5.5f,12,5);guardian.rotation=Quaternion.Euler(0,22,-12);guardian.position=ground+Vector3.up*5.5f;Track(guardian);
   var template=GameObject.Find("Weathered outcrop 1").GetComponent<MeshFilter>();var stone=template.GetComponent<Renderer>().sharedMaterial;
   var specs=new[]{("Upper lake - first broken finger",new Vector2(8,74),new Vector3(3.2f,11,4),new Vector3(0,12,-8)),("Upper lake - high leaning finger",new Vector2(5,81),new Vector3(4,17,4.7f),new Vector3(0,-17,9)),("Upper lake - split shoulder finger",new Vector2(9,88),new Vector3(3.4f,12,4),new Vector3(0,35,-13))};
   foreach(var spec in specs)
   {
    var t=new GameObject(spec.Item1).transform;t.SetParent(root,false);t.position=Top(spec.Item2.x,spec.Item2.y)+Vector3.up*(spec.Item3.y*.45f);t.localScale=spec.Item3;t.rotation=Quaternion.Euler(spec.Item4);
    t.gameObject.AddComponent<MeshFilter>().sharedMesh=template.sharedMesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=stone;t.gameObject.AddComponent<MeshCollider>().sharedMesh=template.sharedMesh;t.gameObject.isStatic=true;
   }
   var guidance=s.player.GetComponent<CombatSurvival>().encounter.atmosphere.nightGuidance;
   var crystals=guidance.crystals.Where(r=>r!=null&&r.transform.position.z>0).Take(3).ToArray();
   var places=new[]{new Vector2(14,30),new Vector2(10,74),new Vector2(34,85)};
   for(int i=0;i<crystals.Length;i++){crystals[i].transform.position=Top(places[i].x,places[i].y)+Vector3.up*.45f;Track(crystals[i].transform);}
   foreach(var view in Views(s))
   {var t=new GameObject("View - "+view.name).transform;t.SetParent(root,false);t.position=view.position;t.LookAt(view.target);}
   Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllLines(Output+"/changed.txt",changed);
  }
  static void SmoothArchBank(CavernRescueOnboarding s)
  {
   const string folder="Assets/Prototype/Terrain02",path=folder+"/Arch bank shoulder.asset";
   if(!AssetDatabase.IsValidFolder(folder))AssetDatabase.CreateFolder("Assets/Prototype","Terrain02");
   var original=AssetDatabase.LoadAssetAtPath<Mesh>(Terrain01Corrections.Folder+"/Three lake valley ground.asset");
   var probe=new GameObject("Temporary original bank sampler");var collider=probe.AddComponent<MeshCollider>();collider.sharedMesh=original;Physics.SyncTransforms();
   var centre=new Vector3(20,0,41);var forward=Vector3.ProjectOnPlane(s.fountainGoal.position-centre,Vector3.up).normalized;var right=Vector3.Cross(Vector3.up,forward);
   float Ground(Vector3 p){if(!collider.Raycast(new Ray(p+Vector3.up*150,Vector3.down),out var hit,300))throw new Exception("Missing original bank");return hit.point.y;}
   float lo=Ground(centre-forward*8),hi=Ground(centre+forward*8);var v=original.vertices;int count=0;
   for(int i=0;i<v.Length;i++)
   {
    var delta=v[i]-centre;float along=Vector3.Dot(delta,forward),across=Vector3.Dot(delta,right);
    float weight=(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.4f,4,Mathf.Abs(across))))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(6,8,Mathf.Abs(along))));
    if(weight<=0)continue;float height=Mathf.Lerp(lo,hi,Mathf.InverseLerp(-8,8,along));float value=Mathf.Lerp(v[i].y,height,weight);if(Mathf.Abs(v[i].y-value)>.0001f)count++;v[i].y=value;
   }
   var mesh=UnityEngine.Object.Instantiate(original);mesh.name="Arch bank shoulder";mesh.vertices=v;var grass=new System.Collections.Generic.List<int>();var rock=new System.Collections.Generic.List<int>();var ix=original.triangles;
   for(int i=0;i<ix.Length;i+=3){var normal=Vector3.Cross(v[ix[i+1]]-v[ix[i]],v[ix[i+2]]-v[ix[i]]).normalized;(normal.y>=.8660254f?grass:rock).AddRange(new[]{ix[i],ix[i+1],ix[i+2]});}
   mesh.SetTriangles(grass,0);mesh.SetTriangles(rock,1);mesh.RecalculateNormals();mesh.RecalculateBounds();var asset=AssetDatabase.LoadAssetAtPath<Mesh>(path);
   if(asset==null){AssetDatabase.CreateAsset(mesh,path);asset=mesh;}else{EditorUtility.CopySerialized(mesh,asset);UnityEngine.Object.DestroyImmediate(mesh);EditorUtility.SetDirty(asset);}
   var terrain=GameObject.Find("Expanded continuous valley - terrain 01");terrain.GetComponent<MeshFilter>().sharedMesh=asset;terrain.GetComponent<MeshCollider>().sharedMesh=asset;Track(terrain.GetComponent<MeshFilter>());Track(terrain.GetComponent<MeshCollider>());
   UnityEngine.Object.DestroyImmediate(probe);Physics.SyncTransforms();File.WriteAllText(Output+"/local-ground-patch.txt",count+" original vertices eased within an8×16m rotated bank patch; all other heights, XY coordinates and triangle count retained. Original approved mesh asset retained. Endpoint rise="+(hi-lo)+" over16m.\n");
  }
  static void ConfigureArch(CavernRescueOnboarding s)
  {
   var arch=GameObject.Find("Landmark 3 - Stone gate - placeholder").transform;var at=Top(20,41,arch);arch.position=at+Vector3.up*.35f;arch.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(s.fountainGoal.position-at,Vector3.up));arch.localScale=new Vector3(.65f,.9f,.65f);Track(arch);Physics.SyncTransforms();
   foreach(var name in new[]{"West gate support","East gate support"})
   {
    var t=GameObject.Find(name).transform;var r=t.GetComponent<Renderer>();float top=r.bounds.max.y;float bottom=Top(t.position.x,t.position.z,arch).y-.45f;
    var scale=t.localScale;scale.y=(top-bottom)/arch.lossyScale.y;t.localScale=scale;var p=t.position;p.y=(top+bottom)*.5f;t.position=p;Track(t);
   }
  }
  public static void RefineAndValidate()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();changed.Clear();var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();SmoothArchBank(s);ConfigureArch(s);
   var root=GameObject.Find(RootName).transform;foreach(var t in root.Cast<Transform>().Where(t=>t.name.StartsWith("View - ")).ToArray())UnityEngine.Object.DestroyImmediate(t.gameObject);
   foreach(var view in Views(s)){var t=new GameObject("View - "+view.name).transform;t.SetParent(root,false);t.position=view.position;t.LookAt(view.target);}
   File.WriteAllLines(Output+"/changed.txt",File.ReadAllLines(Output+"/changed.txt").Concat(changed).Distinct());EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();try{Terrain02Validation.Run();}finally{Evidence();}
  }
  public struct View { public string name;public Vector3 position,target;public bool visible;public View(string n,Vector3 p,Vector3 t,bool v=true){name=n;position=p;target=t;visible=v;} }
  public static View[] Views(CavernRescueOnboarding s)
  {
   var target=s.fountainGoal.position+Vector3.up*4.5f;
   Vector3 Eye(float x,float z)=>Top(x,z)+Vector3.up*1.6f;
   return new[]{new View("01-landing-lake",s.tutorialSkipExit.position+Vector3.up*1.6f,target),new View("02-middle-lake-arch",Eye(14,23),target),new View("03-upper-lake-fingers",Eye(39,70),target),new View("04-final-approach-rediscovery",Eye(42.03f,116.29f),target),new View("05-behind-buttress",Eye(34,30),target,false)};
  }
  public static void Evidence()
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var a=s.player.GetComponent<CombatSurvival>().encounter.atmosphere;
   var camera=new GameObject("Temporary Terrain02 evidence camera").AddComponent<Camera>();camera.fieldOfView=65;camera.farClipPlane=650;
   foreach(float night in new[]{0f,1f})
   {
    a.Apply(night);
    foreach(var view in Views(s)){camera.transform.position=view.position;camera.transform.LookAt(view.target);Narrative01Evidence.Capture(camera,Output+"/"+view.name+(night==0?"-day":"-night")+".png");}
    foreach(var lake in new[]{("07-original-lake-identity",new Vector3(-9,6,-9),new Vector3(10,2,-23)),("08-middle-lake-identity",new Vector3(-15,15,12),new Vector3(5,9,33)),("09-upper-lake-identity",new Vector3(51,34,65),new Vector3(24,25,78))})
    {camera.transform.position=lake.Item2;camera.transform.LookAt(lake.Item3);Narrative01Evidence.Capture(camera,Output+"/"+lake.Item1+(night==0?"-day":"-night")+".png");}
    camera.transform.position=new Vector3(110,120,-32);camera.transform.LookAt(new Vector3(8,16,45));Narrative01Evidence.Capture(camera,Output+(night==0?"/06-overview-day.png":"/06-overview-night.png"));
   }
   UnityEngine.Object.DestroyImmediate(camera.gameObject);
  }
  public static void FinalValidation(){try{Terrain02Validation.Run();}finally{Evidence();}}
  public static void ApplyAndValidate(){Apply();try{Terrain02Validation.Run();}finally{Evidence();}}
 }
}
