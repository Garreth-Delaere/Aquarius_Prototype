using System;using System.IO;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
 public static class NarrativeStageCBuilder
 {
  public const string Root="Narrative Stage C - Waterbending practice";
  [MenuItem("Aquarius/Narrative Stage C/Open Waterbending Practice")]
  public static void Open(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Selection.activeGameObject=GameObject.Find(Root);SceneView.lastActiveSceneView?.FrameSelected();}
  public static void Install()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);if(GameObject.Find(Root)!=null)throw new Exception("Stage C already authored; refusing to overwrite");
   var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var frame=story.tutorial.tutorialSpace;
   var root=new GameObject(Root).transform;root.SetPositionAndRotation(frame.position,frame.rotation);
   var education=story.gameObject.AddComponent<WaterbendingEducation>();education.story=story;education.player=story.player;education.bending=story.bending;education.companion=story.companion;story.education=education;
   education.sourceAttention=Marker(root,"Attention - ordinary water",new Vector3(-1.7f,1.3f,0));
   education.practiceAttention=Marker(root,"Attention - clear low-platform practice",new Vector3(0,1.4f,2.6f));
   education.continuationAttention=Marker(root,"Attention - existing cavern continuation",new Vector3(1,1.4f,4.3f));
   // A low edge outcrop frames the existing way onward; no new gap, gate or mandatory climb.
   var go=new GameObject("Low continuation edge stone - no new traversal gate");go.transform.SetParent(root,false);go.transform.localPosition=new Vector3(5.1f,.18f,3.6f);go.transform.localScale=new Vector3(1,.36f,1.6f);go.transform.localRotation=Quaternion.Euler(0,12,0);go.isStatic=true;
   var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Narrative02ParkourBuilder.Folder+"/PassageStone.asset");go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");renderer.shadowCastingMode=ShadowCastingMode.Off;go.AddComponent<MeshCollider>().sharedMesh=mesh;
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Directory.CreateDirectory(StageCPresentationValidation.Output);
   File.WriteAllText(StageCPresentationValidation.Output+"/build.txt","Stage C only: one observer on Player, three invisible companion attention markers and one28-triangle static edge stone/collider. Reuses two endless ordinary sources and the existing practice chamber/physical exit; no new mandatory construction challenge, water source, simulation, light or audio.\n");
  }
  static Transform Marker(Transform parent,string name,Vector3 at){var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=at;return t;}
 }
}
