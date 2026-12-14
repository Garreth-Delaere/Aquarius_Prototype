using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor
{
 public static class Terrain03
 {
  public const string Output="Builds/Terrain03",Folder="Assets/Prototype/Terrain03",RootName="Terrain 03 - water-assisted routes";
  public static void Inspect()
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;
   var list=new System.Collections.Generic.List<string>{"Pool "+e.population.Length+" standard="+e.population.Count(g=>g.meleeVariant==FireGhoul.MeleeVariant.Standard)+" large="+e.population.Count(g=>g.meleeVariant==FireGhoul.MeleeVariant.Large)+" small="+e.population.Count(g=>g.meleeVariant==FireGhoul.MeleeVariant.Small),"active="+e.maximumActive+" interval="+e.minimumInterval+"-"+e.maximumInterval+" batch="+e.arrivalsPerBatch+" corpses="+e.remains.maximumCorpses+" voices="+e.soundscape.maximumVoices,"Reach="+s.bending.reach+" body="+s.bending.water.dropletsPerDraw+" length="+s.bending.water.maximumStreamLength+" reserve="+s.bending.portableWater.startingQuantity};
   foreach(var w in s.bending.additionalSources.Where(w=>w.isActiveAndEnabled&&w.transform.position.z> -34))list.Add("SOURCE "+w.name+" "+w.transform.position+" size="+w.surfaceSize);
   foreach(var p in new[]{new Vector2(-6,54),new Vector2(-6,64),new Vector2(-24,59),new Vector2(23,54),new Vector2(27,54),new Vector2(36,50),new Vector2(28,105)})list.Add("GROUND "+p+" "+Terrain02.Top(p.x,p.y));
   File.WriteAllLines(Output+"/inspection.txt",list);
  }

  static System.Collections.Generic.HashSet<string> changed=new System.Collections.Generic.HashSet<string>();
  static void Track(UnityEngine.Object o){changed.Add(GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId.ToString());EditorUtility.SetDirty(o);}
  public static void Apply()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);changed.Clear();if(GameObject.Find(RootName)!=null)throw new Exception("Terrain03 already authored; preserve human edits.");
   AssetDatabase.CreateFolder("Assets/Prototype","Terrain03");var root=new GameObject(RootName).transform;var profile=ScriptableObject.CreateInstance<Terrain03RouteProfile>();AssetDatabase.CreateAsset(profile,Folder+"/Route profile.asset");BakeGully();
   var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;
   var template=GameObject.Find("Weathered outcrop 1").GetComponent<MeshFilter>();var stone=template.GetComponent<Renderer>().sharedMaterial;
   var shelf=new GameObject("Sheared buttress shoulder - attached elevated escape").transform;shelf.SetParent(root,false);shelf.position=new Vector3(31,21.5f,46);shelf.localScale=new Vector3(10,9,12);shelf.rotation=Quaternion.Euler(0,-6,0);shelf.gameObject.AddComponent<MeshFilter>().sharedMesh=template.sharedMesh;shelf.gameObject.AddComponent<MeshRenderer>().sharedMaterial=stone;shelf.gameObject.AddComponent<MeshCollider>().sharedMesh=template.sharedMesh;shelf.gameObject.isStatic=true;Physics.SyncTransforms();
   // One catchment serves the whole formation, not every separate foothold.
   var source=GameObject.Find("Upper saddle seep").GetComponent<WaterSource>();var old=source.transform.position;source.transform.position=new Vector3(36,31.07f,50);source.gameObject.name="Buttress rain catchment";Track(source.gameObject);Track(source.transform);
   var rim=GameObject.Find("Upper saddle seep - collecting rock depression").transform;rim.position=source.transform.position;var rimScale=rim.localScale;rimScale.y=.6f;rim.localScale=rimScale;rim.name="Buttress rain catchment - collecting rock depression";Track(rim.gameObject);Track(rim);
   var guidance=e.atmosphere.nightGuidance;
   foreach(var light in guidance.waterLights.Where(l=>l!=null&&Vector3.Distance(l.transform.position,old)<4)){light.transform.position=source.transform.position+Vector3.up*2;Track(light.transform);}
   foreach(var crystal in guidance.crystals.Where(r=>r!=null&&Vector3.Distance(r.transform.position,old)<5)){crystal.transform.position=Terrain02.Top(38,49)+Vector3.up*.45f;Track(crystal.transform);}
   // The old cap exceeded its eligible pool: eight non-small actors. Double that actual pool.
   var pool=e.population.ToList();var standard=pool.First(g=>g.meleeVariant==FireGhoul.MeleeVariant.Standard);var large=pool.First(g=>g.meleeVariant==FireGhoul.MeleeVariant.Large);
   for(int i=0;i<8;i++){var actor=UnityEngine.Object.Instantiate((i%4==3?large:standard).gameObject,standard.transform.parent);actor.name="Terrain03 pooled Withered "+i;actor.SetActive(false);pool.Add(actor.GetComponent<FireGhoul>());}
   e.population=pool.ToArray();e.maximumActive=16;e.minimumInterval=3.5f;e.maximumInterval=5;e.arrivalsPerBatch=2;Track(e);Track(standard.transform.parent);
   File.WriteAllText(Output+"/authoring.txt","Dry gully has a recoverable western taper and optional east/west detours. Attached buttress shoulder supports ascent/descending shortcuts. Upper saddle seep moved into a natural buttress-top catchment; main lake/river/upper/final sources retained. Enemy pool8 eligible ->16, total12 ->20; cap12 ->16, interval6-9 ->3.5-5s, batch2 unchanged, corpses24/voices8 unchanged. No per-enemy tuning changed.\n");
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllLines(Output+"/changed.txt",changed);
  }
  [MenuItem("Aquarius/Terrain 03/Rebake dry gully")]
  public static void BakeGully()
  {
   if(EditorApplication.isPlayingOrWillChangePlaymode)return;var profile=AssetDatabase.LoadAssetAtPath<Terrain03RouteProfile>(Folder+"/Route profile.asset");if(profile==null)return;
   var original=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Prototype/Terrain02/Arch bank shoulder.asset");var mesh=UnityEngine.Object.Instantiate(original);mesh.name="Dry saddle gully";var v=mesh.vertices;int edits=0;
   for(int i=0;i<v.Length;i++)
   {
    float x=v[i].x-profile.gullyCentre.x,z=Mathf.Abs(v[i].z-profile.gullyCentre.y);float length=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(profile.gullyHalfLength,profile.gullyHalfLength+(x<0?profile.westRecoveryFade:profile.eastFade),Mathf.Abs(x)));float width=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(profile.gullyHalfWidth,profile.gullyHalfWidth+profile.bankBlend,z));
    float cut=profile.gullyDepth*length*width;if(cut>.0001f){v[i].y-=cut;edits++;}
   }
   mesh.vertices=v;var grass=new System.Collections.Generic.List<int>();var rock=new System.Collections.Generic.List<int>();var ix=original.triangles;
   for(int i=0;i<ix.Length;i+=3){var n=Vector3.Cross(v[ix[i+1]]-v[ix[i]],v[ix[i+2]]-v[ix[i]]).normalized;(n.y>=.8660254f?grass:rock).AddRange(new[]{ix[i],ix[i+1],ix[i+2]});}
   mesh.SetTriangles(grass,0);mesh.SetTriangles(rock,1);mesh.RecalculateNormals();mesh.RecalculateBounds();var path=Folder+"/Dry saddle gully.asset";var asset=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(asset==null){AssetDatabase.CreateAsset(mesh,path);asset=mesh;}else{EditorUtility.CopySerialized(mesh,asset);UnityEngine.Object.DestroyImmediate(mesh);EditorUtility.SetDirty(asset);}
   var ground=GameObject.Find("Expanded continuous valley - terrain 01");ground.GetComponent<MeshFilter>().sharedMesh=asset;ground.GetComponent<MeshCollider>().sharedMesh=asset;Track(ground.GetComponent<MeshFilter>());Track(ground.GetComponent<MeshCollider>());Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(ground.scene);AssetDatabase.SaveAssets();File.WriteAllText(Output+"/gully-bake.txt",edits+" localized vertices cut; approved arch shoulder, all lake/river geometry and footprint retained.\n");
  }
  public static void RefineAndValidate()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);changed.Clear();var shelf=GameObject.Find("Sheared buttress shoulder - attached elevated escape").transform;shelf.position=new Vector3(31,21.5f,46);shelf.localScale=new Vector3(10,9,12);Track(shelf);var rim=GameObject.Find("Buttress rain catchment - collecting rock depression").transform;var size=rim.localScale;size.y=.6f;rim.localScale=size;Track(rim);Physics.SyncTransforms();
   File.WriteAllLines(Output+"/changed.txt",File.ReadAllLines(Output+"/changed.txt").Concat(changed).Distinct());EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();try{Terrain03Validation.Focused();}finally{Evidence();}
  }
  public static void Evidence()
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();foreach(var ice in UnityEngine.Object.FindObjectsByType<FrozenWaterStructure>(FindObjectsInactive.Include,FindObjectsSortMode.None))UnityEngine.Object.DestroyImmediate(ice.gameObject);var camera=new GameObject("Temporary Terrain03 evidence camera").AddComponent<Camera>();camera.fieldOfView=70;camera.farClipPlane=600;
   var shots=new[]{("01-dry-gully",new Vector3(-3,28,47),new Vector3(-9,16,60)),("02-western-recovery",new Vector3(-32,26,53),new Vector3(-17,17,59)),("03-buttress-shoulder",new Vector3(9,24,41),new Vector3(30,26,54)),("04-catchment-and-descent",new Vector3(42,36,47),new Vector3(30,26,67)),("05-overview",new Vector3(115,130,-35),new Vector3(5,20,50))};
   foreach(var shot in shots){camera.transform.position=shot.Item2;camera.transform.LookAt(shot.Item3);Narrative01Evidence.Capture(camera,Output+"/"+shot.Item1+".png");}UnityEngine.Object.DestroyImmediate(camera.gameObject);
  }
  public static void ApplyAndValidate(){Apply();try{Terrain03Validation.Run();}finally{Evidence();}}
  public static void NativeSmoke(){Terrain03Validation.PopulationOnly();SpiritFountain01PlaySmoke.Start();}
  public static void FinalValidation(){try{Terrain03Validation.Run();}finally{Evidence();}}
 }
}
