using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
 public static class Onboarding03Builder
 {
  public const string Folder="Assets/Prototype/Onboarding03",Output="Builds/Onboarding03",Root="Narrative Onboarding03 - Composition";
  [MenuItem("Aquarius/Onboarding03/Focus Refinements")]
  public static void Open(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Selection.activeGameObject=GameObject.Find(Root);SceneView.lastActiveSceneView?.FrameSelected();}
  static Material Rock=>AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");
  static void Save(Mesh mesh,string name){AssetDatabase.CreateAsset(mesh,Folder+"/"+name+".asset");}
  public static void Inspect()
  {
   Directory.CreateDirectory(Output);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();var r=new System.Text.StringBuilder();
   foreach(var name in new[]{"Landmark 1 - Broken mesa - challenge deferred","Landmark 2 - Twin spires - placeholder","Landmark 3 - Stone gate - placeholder"}){var go=GameObject.Find(name);var cs=go.GetComponentsInChildren<Collider>();var b=cs[0].bounds;foreach(var c in cs)b.Encapsulate(c.bounds);r.AppendLine(name+" bounds="+b+" top="+b.max.y);foreach(var c in cs)r.AppendLine("  "+c.name+" top="+c.bounds.max.y);}
   File.WriteAllText(Output+"/landmark-inspection.txt",r.ToString());
  }
  public static void Batch2()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);if(GameObject.Find(Root)!=null)throw new Exception("Onboarding03 already installed");if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","Onboarding03");Directory.CreateDirectory(Output);
   var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var frame=story.tutorial.tutorialSpace;var root=new GameObject(Root).transform;root.SetPositionAndRotation(frame.position,frame.rotation);var ids=new List<string>();
   int slopes=0;foreach(var f in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
   {
    var c=f.GetComponent<MeshCollider>();if(c==null||f.sharedMesh==null||f.transform.position.z> -25||f.sharedMesh.triangles.Length!=6)continue;
    var source=f.sharedMesh;var positions=source.vertices;var triangles=source.triangles;if(Vector3.Cross(positions[triangles[1]]-positions[triangles[0]],positions[triangles[2]]-positions[triangles[0]]).normalized.y<.2f)continue;
    var mesh=Enclose(source,.55f);Save(mesh,"EnclosedSlope"+(++slopes));f.sharedMesh=mesh;c.sharedMesh=mesh;ids.Add(Id(f));ids.Add(Id(c));
   }
   var corridor=GameObject.Find("Descending natural exit corridor");if(corridor!=null){corridor.SetActive(false);ids.Add(Id(corridor));}
   var mouth=new GameObject("Irregular stone throat - clear original walking route").transform;mouth.SetParent(root,false);var shell=Tube(new Vector3(14,3.6f,17),new Vector3(6,3.1f,13.27f));Save(shell,"OrganicMouth");Attach(mouth,shell);
   File.WriteAllText(Output+"/authorized-records.txt",string.Join("\n",ids));File.WriteAllText(Output+"/slope-build.txt",slopes+" active single-sided cavern slopes replaced by enclosed .55m-thick meshes. Top vertices/triangles preserved; same mesh assigned to visible surface and collider. No material culling changes.\n");
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Inspect();
  }
  public static void CaptureGeometry()
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var f=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>().tutorial.tutorialSpace;ShaderUtil.allowAsyncCompilation=false;
   foreach(var item in new[]{("organic-mouth-interior",new Vector3(15,5.25f,17),new Vector3(5,4.4f,12)),("enclosed-slope-inspection",new Vector3(-8,.1f,-52),new Vector3(-8,.8f,-54))}){var c=new GameObject("Geometry inspection camera").AddComponent<Camera>();c.fieldOfView=75;c.aspect=1.6f;c.farClipPlane=100;c.transform.position=f.TransformPoint(item.Item2);c.transform.LookAt(f.TransformPoint(item.Item3));try{Narrative01Evidence.Capture(c,Output+"/"+item.Item1+".png");}finally{UnityEngine.Object.DestroyImmediate(c.gameObject);}}
  }
  static string Id(UnityEngine.Object o)=>GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId.ToString();
  public static Mesh Enclose(Mesh source,float thickness)
  {
   var top=source.vertices;var tri=source.triangles;var v=new List<Vector3>(top);v.AddRange(top.Select(p=>p-Vector3.up*thickness));var t=new List<int>(tri);int n=top.Length;for(int i=0;i<tri.Length;i+=3)t.AddRange(new[]{tri[i]+n,tri[i+2]+n,tri[i+1]+n});
   var edges=new Dictionary<string,(int a,int b,int count)>();string Key(Vector3 p)=>$"{p.x:F4},{p.y:F4},{p.z:F4}";
   for(int i=0;i<tri.Length;i+=3)for(int j=0;j<3;j++){int a=tri[i+j],b=tri[i+(j+1)%3];string ka=Key(top[a]),kb=Key(top[b]),key=string.CompareOrdinal(ka,kb)<0?ka+"/"+kb:kb+"/"+ka;if(edges.TryGetValue(key,out var e))edges[key]=(e.a,e.b,e.count+1);else edges[key]=(a,b,1);}
   foreach(var e in edges.Values)if(e.count==1)t.AddRange(new[]{e.a,e.a+n,e.b,e.b,e.a+n,e.b+n});return Flat(v,t,source.name+" enclosed");
  }
  static void Attach(Transform go,Mesh mesh){go.gameObject.isStatic=true;go.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;var r=go.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=Rock;r.shadowCastingMode=ShadowCastingMode.Off;go.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;}
  static void Panel(List<Vector3> v,List<int> t,Vector3[] points)
  {int start=v.Count;v.AddRange(points);var center=points.Aggregate(Vector3.zero,(a,b)=>a+b)/8;int[] faces={0,1,2,3,4,5,6,7,0,4,5,1,1,5,6,2,2,6,7,3,3,7,4,0};for(int i=0;i<faces.Length;i+=4){int a=faces[i],b=faces[i+1],c=faces[i+2],d=faces[i+3];if(Vector3.Dot(Vector3.Cross(points[b]-points[a],points[c]-points[a]),(points[a]+points[b]+points[c])/3-center)<0)(b,d)=(d,b);t.AddRange(new[]{start+a,start+b,start+c,start+a,start+c,start+d});}}
  static Mesh Tube(Vector3 from,Vector3 to)
  {
   var v=new List<Vector3>();var t=new List<int>();var dir=(to-from).normalized;var side=new Vector3(dir.z,0,-dir.x).normalized;
   Vector3[] Ring(int i){float u=i/5f;var at=Vector3.Lerp(from,to,u)+side*(Mathf.Sin(i*1.4f)*.12f);float w=2.0f+new[]{.12f,.05f,.3f,.15f,.4f,.2f}[i],h=new[]{3.35f,3.7f,3.4f,4,3.65f,3.5f}[i];return new[]{at-side*(w+.1f)-Vector3.up*.5f,at-side*w+Vector3.up*1.7f,at-side*w*.7f+Vector3.up*(h-.35f),at+side*.15f+Vector3.up*h,at+side*w*.72f+Vector3.up*(h-.15f),at+side*w+Vector3.up*1.6f,at+side*(w+.15f)-Vector3.up*.5f};}
   for(int i=0;i<5;i++){var a=Ring(i);var b=Ring(i+1);for(int j=0;j<6;j++){Vector3 offset=(j<2?-side:j>3?side:Vector3.up)*.75f;Panel(v,t,new[]{a[j],a[j+1],b[j+1],b[j],a[j]+offset,a[j+1]+offset,b[j+1]+offset,b[j]+offset});}}
   return Flat(v,t,"Irregular enclosed cave mouth");
  }
  public static Mesh Flat(List<Vector3> source,List<int> tri,string name){var v=new Vector3[tri.Count];var uv=new Vector2[tri.Count];var ids=new int[tri.Count];for(int i=0;i<tri.Count;i++){v[i]=source[tri[i]];ids[i]=i;var p=v[i];var normal=Vector3.Cross(source[tri[i/3*3+1]]-source[tri[i/3*3]],source[tri[i/3*3+2]]-source[tri[i/3*3]]).normalized;uv[i]=Mathf.Abs(normal.y)>.6f?new Vector2(p.x,p.z):Mathf.Abs(normal.x)>.6f?new Vector2(p.z,p.y):new Vector2(p.x,p.y);}var mesh=new Mesh{name=name};mesh.vertices=v;mesh.triangles=ids;mesh.uv=uv;mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;}
 }
}
