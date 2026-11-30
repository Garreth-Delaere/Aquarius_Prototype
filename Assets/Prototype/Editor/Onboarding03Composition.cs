using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
 public static class Onboarding03Composition
 {
  static string Id(UnityEngine.Object o)=>GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId.ToString();
  public static void Build()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var root=GameObject.Find(Onboarding03Builder.Root).transform;var ids=new List<string>();if(root.Find("A - Framed panorama")!=null)throw new InvalidOperationException("Onboarding03 composition already installed");
   var ground=GameObject.Find("Valley floor and continuous cliff rim - 116 x 116 m mesh");var f=ground.GetComponent<MeshFilter>();var mesh=UnityEngine.Object.Instantiate(f.sharedMesh);mesh.name="Existing valley with raised landing shelf and descending walk-out";var v=mesh.vertices;for(int i=0;i<v.Length;i++){var p=f.transform.TransformPoint(v[i]);p.y+=Lift(p.x,p.z);v[i]=f.transform.InverseTransformPoint(p);}mesh.vertices=v;mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,Onboarding03Builder.Folder+"/DescendingValleyFloor.asset");f.sharedMesh=mesh;ground.GetComponent<MeshCollider>().sharedMesh=mesh;ids.Add(Id(f));ids.Add(Id(ground.GetComponent<MeshCollider>()));
   var pond=UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None).First(p=>p.name.StartsWith("Landing pond"));pond.transform.position+=Vector3.up*2;ids.Add(Id(pond.transform));
   Physics.SyncTransforms();var bed=ground.GetComponent<Collider>();foreach(var pool in UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None)){var at=pool.transform.position;if(pool==pond||at.y>=5||Lift(at.x,at.z)<.01f)continue;if(bed.Raycast(new Ray(new Vector3(at.x,8,at.z),Vector3.down),out var floor,15)){pool.transform.position=new Vector3(at.x,floor.point.y+.045f,at.z);ids.Add(Id(pool.transform));}}
   var gate=GameObject.Find("Short split spire").GetComponent<Collider>();var c=gate.bounds.center;if(!gate.Raycast(new Ray(new Vector3(c.x,40,c.z),Vector3.down),out var hit,50))throw new Exception("Cannot locate Short Split Spire summit");s.fountainGoal.position=hit.point+Vector3.up*.35f;s.fountainGoal.name="Spirit Fountain - provisional Short Split Spire summit";ids.Add(Id(s.fountainGoal.gameObject));ids.Add(Id(s.fountainGoal));s.education.temporaryExplanationTime=2.5f;ids.Add(Id(s.education));
   MakeFrame(root,"A - Framed panorama",new Vector3(-4,-.8f,14),new Vector3(3.8f,18,5),new Vector3(8,-1,20),new Vector3(3.5f,18,4));
   MakeFrame(root,"B - Progressive reveal",new Vector3(-2.9f,-.8f,14.7f),new Vector3(3.5f,18,6),new Vector3(3.6f,-1,17.5f),new Vector3(3.2f,18,5));SetOption("A");
   File.AppendAllText(Onboarding03Builder.Output+"/authorized-records.txt","\n"+string.Join("\n",ids));EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();CaptureComparison();
  }
  public static float Lift(float x,float z)=>2*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(11,17,Mathf.Abs(x))))*Mathf.SmoothStep(0,1,Mathf.InverseLerp(-44,-38,z))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(-10,8,z)));
  static void MakeFrame(Transform root,string name,Vector3 left,Vector3 ls,Vector3 right,Vector3 rs)
  {var group=new GameObject(name).transform;group.SetParent(root,false);var shared=GameObject.Find("Broad asymmetric base").GetComponent<MeshFilter>().sharedMesh;int n=0;foreach(var item in new[]{(left,ls),(right,rs)}){var t=new GameObject("Mouth framing crag "+n).transform;t.SetParent(group,false);t.localPosition=item.Item1;t.localScale=item.Item2;t.localRotation=Quaternion.Euler(0,n++==0?13:-17,0);t.gameObject.isStatic=true;t.gameObject.AddComponent<MeshFilter>().sharedMesh=shared;var r=t.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");r.shadowCastingMode=ShadowCastingMode.Off;t.gameObject.AddComponent<MeshCollider>().sharedMesh=shared;}}
  public static void SetOption(string option){var r=GameObject.Find(Onboarding03Builder.Root).transform;foreach(Transform t in r)if(t.name.StartsWith("A -")||t.name.StartsWith("B -"))t.gameObject.SetActive(t.name.StartsWith(option+" -"));Physics.SyncTransforms();}
  public static void CaptureComparison()
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);ShaderUtil.allowAsyncCompilation=false;
   foreach(string option in new[]{"A","B"}){SetOption(option);foreach(var view in new[]{("mouth",new Vector3(0,14.45f,-37)),("descent",new Vector3(0,9,-30)),("landing",new Vector3(0,3.65f,-24))}){var cam=new GameObject("First-person composition comparison").AddComponent<Camera>();cam.fieldOfView=75;cam.aspect=1.6f;cam.farClipPlane=400;cam.transform.position=view.Item2;cam.transform.rotation=Quaternion.Euler(3,0,0);try{Narrative01Evidence.Capture(cam,Onboarding03Builder.Output+"/"+option+"-"+view.Item1+".png");}finally{UnityEngine.Object.DestroyImmediate(cam.gameObject);}}}
  }
  [MenuItem("Aquarius/Onboarding03/Preview A - Framed panorama")]
  public static void SelectA(){Select("A");}
  [MenuItem("Aquarius/Onboarding03/Preview B - Progressive reveal")]
  public static void SelectB(){Select("B");}
  static void Select(string option){if(EditorApplication.isPlayingOrWillChangePlaymode||(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()))return;var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);SetOption(option);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);}
 }
}
