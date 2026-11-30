using System;using System.Collections.Generic;using System.IO;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
 public static class NarrativeStageBBuilder
 {
  public const string Root="Narrative Stage B - Shared purpose and discovery";
  public const string Folder="Assets/Prototype/NarrativeStageB";
  [MenuItem("Aquarius/Narrative Stage B/Open Shared Purpose Setup")]
  public static void Open(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Selection.activeGameObject=GameObject.Find(Root);SceneView.lastActiveSceneView?.FrameSelected();}
  public static void Install()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);if(GameObject.Find(Root)!=null)throw new Exception("Stage B already installed; refusing to overwrite authored content");
   var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var tutorial=story.tutorial;var frame=tutorial.tutorialSpace;
   if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","NarrativeStageB");
   var root=new GameObject(Root).transform;root.SetPositionAndRotation(frame.position,frame.rotation);
   var stone=AssetDatabase.LoadAssetAtPath<Mesh>(Narrative02ParkourBuilder.Folder+"/PassageStone.asset");var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");
   Rock(root,"Low western shoulder - continuation framing",new Vector3(-3.9f,1,-6.4f),new Vector3(2.4f,2.2f,1.5f),-14,stone,material);
   Rock(root,"Eastern rock - curved approach",new Vector3(5.7f,1.3f,-4.9f),new Vector3(1.4f,2.8f,2.8f),16,stone,material);
   Rock(root,"Low practice alcove - optional stable surface",new Vector3(-5.1f,.15f,2.1f),new Vector3(1.5f,.3f,2.5f),-8,stone,material);
   // Existing central outcrop conceals the room and supplies two real walk-around routes.
   var companion=story.gameObject.AddComponent<WaterSpiritCompanion>();companion.player=story.player;companion.view=story.bending.view;companion.spirit=story.spirit;
   var guides=new List<Transform>();
   foreach(var point in new[]{new Vector3(2.6f,2.5f,-7.6f),new Vector3(3.8f,1.7f,-3.7f),new Vector3(2.2f,1.45f,.4f),new Vector3(-1.7f,1.35f,0)})
   {var marker=new GameObject("Companion guide point "+guides.Count).transform;marker.SetParent(root,false);marker.localPosition=point;guides.Add(marker);}
   companion.guidePoints=guides.ToArray();
   var second=UnityEngine.Object.Instantiate(tutorial.puddle.gameObject,root);second.name="Ordinary discovery puddle - endless";second.transform.localPosition=new Vector3(3.4f,.035f,1.1f);second.transform.localRotation=Quaternion.identity;
   var source=second.GetComponent<WaterSource>();source.infiniteSupply=true;source.ResetDraws();
   var sources=new List<WaterSource>(story.bending.additionalSources??Array.Empty<WaterSource>());sources.Add(source);story.bending.additionalSources=sources.ToArray();
   story.stageBEnabled=true;story.companion=companion;story.ordinaryWaterSource=tutorial.puddle;story.player.enableIceSliding=false;
   story.ordinaryWaterArea=new Bounds(new Vector3(0,1,.1f),new Vector3(14,7,10));
   // Inspect actual saved collider crowns, not nominal builder coordinates or Broken Mesa assumptions.
   Directory.CreateDirectory(StageBCorrectionsValidation.Output);var report=new System.Text.StringBuilder();float highest=float.NegativeInfinity;Collider highestCollider=null;
   foreach(var group in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None))if(group.name.StartsWith("Landmark 1 -")||group.name.StartsWith("Landmark 2 -")||group.name.StartsWith("Landmark 3 -"))
   {
    float top=float.NegativeInfinity;foreach(var collider in group.GetComponentsInChildren<Collider>()){top=Mathf.Max(top,collider.bounds.max.y);if(collider.bounds.max.y>highest){highest=collider.bounds.max.y;highestCollider=collider;}}
    report.AppendLine(group.name+": highest collider top "+top.ToString("F2")+"m");
   }
   if(highestCollider==null)throw new Exception("No existing landmark crown found");
   var centre=highestCollider.bounds.center;Vector3 goal=new Vector3(centre.x,highest+.05f,centre.z);
   Physics.SyncTransforms();if(Physics.Raycast(new Vector3(centre.x,highest+2,centre.z),Vector3.down,out var hit,8,~0,QueryTriggerInteraction.Ignore))goal=hit.point+Vector3.up*.05f;
   var goalMarker=new GameObject("Spirit Fountain - future highest crown site, no final model").transform;goalMarker.SetParent(root,false);goalMarker.position=goal;story.fountainGoal=goalMarker;
   report.AppendLine("Intended fountain placeholder site: "+highestCollider.name+" at "+goal+". Existing highest flat crown designated; current spire silhouette needs future mesa/fountain art. Broken Mesa reward unchanged; no new completion or fountain model.");
   File.WriteAllText(StageBCorrectionsValidation.Output+"/landmark-inspection.txt",report.ToString());
   var lightObject=new GameObject("Discovery chamber fill - shadowless");lightObject.transform.SetParent(root,false);lightObject.transform.localPosition=new Vector3(3,3.6f,-1);
   var light=lightObject.AddComponent<Light>();light.type=LightType.Point;light.shadows=LightShadows.None;light.range=9;light.intensity=.65f;light.color=new Color(.65f,.8f,.9f);
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
   File.WriteAllText(StageBCorrectionsValidation.Output+"/build.txt","Stage B reuses the existing ~14x12m ordinary-water cavern and physical descent from rescue. Three low-poly framing/practice stones, four guide markers, one duplicate endless ordinary source (12 total), one shadowless point light, one non-rendered future fountain marker. Existing spirit-water pond remains narrative-only. Source/valley exits preserved, no Stage C lessons or Stage D obstacles.\n");
  }
  static void Rock(Transform root,string name,Vector3 at,Vector3 size,float yaw,Mesh mesh,Material material)
  {var go=new GameObject(name);go.transform.SetParent(root,false);go.transform.localPosition=at;go.transform.localScale=size;go.transform.localRotation=Quaternion.Euler(0,yaw,0);go.isStatic=true;go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;renderer.shadowCastingMode=ShadowCastingMode.Off;go.AddComponent<MeshCollider>().sharedMesh=mesh;}
 }
}
