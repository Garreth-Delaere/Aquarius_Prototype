using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class StageACorrectionsBuilder
 {
  public const string Root="Stage A corrections - foundation and stone passage";
  public const string Output="Builds/StageACorrections";
  public static void Install()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var frame=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>().tutorialSpace;
   if(GameObject.Find(Root)!=null)throw new Exception("Corrections already installed");
   Directory.CreateDirectory(Output);var root=new GameObject(Root).transform;root.SetPositionAndRotation(frame.position,frame.rotation);
   var rock=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");
   typeof(Narrative02ParkourBuilder).GetMethod("Slab",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{root,"Continuous visible bedrock foundation",-69f,-29.5f,-1.2f,-1.2f,6.6f,rock});
   Block(root,"Left overlapping stone shoulder",new Vector3(-3.8f,2.4f,-35.5f),new Vector3(5,6,1.5f),-9,rock);
   Block(root,"Right passage shoulder",new Vector3(4,2.4f,-33.8f),new Vector3(3,6,1.4f),12,rock);
   Block(root,"Stone passage crown - visible opening below",new Vector3(.5f,4.9f,-34.8f),new Vector3(4.4f,1.4f,1.8f),0,rock);
   var extension=GameObject.Find(Narrative02ParkourBuilder.Root);int colliders=0;
   foreach(var filter in extension.GetComponentsInChildren<MeshFilter>())if(filter.name.StartsWith("Natural edge outcrop")&&filter.GetComponent<Collider>()==null){filter.gameObject.AddComponent<MeshCollider>().sharedMesh=filter.sharedMesh;colliders++;}
   ShapePassageStones();DisableOldCatchFloors();OpenExteriorRearCap(frame);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
   File.WriteAllText(Output+"/build.txt","Foundation closes uncovered strips below the ramp channels and bridges all approach floors to the old cave. Three solid stone passage pieces reinforce existing climb; five formerly visual-only outcrops gain matching mesh colliders. New geometry is static; no runtime collision queries.\nAdded decorative colliders="+colliders);
   InspectVisualRays(frame);
  }
  public static void FinishExterior()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var frame=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>().tutorialSpace;
   ShapePassageStones();DisableOldCatchFloors();OpenExteriorRearCap(frame);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();InspectVisualRays(frame);
  }
  static void ShapePassageStones()
  {
   string path=Narrative02ParkourBuilder.Folder+"/PassageStone.asset";var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
   if(mesh==null)
   {
    var ring=new[]{new Vector2(-.5f,-.35f),new Vector2(-.36f,-.5f),new Vector2(.35f,-.5f),new Vector2(.5f,-.35f),new Vector2(.5f,.32f),new Vector2(.34f,.5f),new Vector2(-.37f,.5f),new Vector2(-.5f,.33f)};
    var vertices=new System.Collections.Generic.List<Vector3>();var indices=new System.Collections.Generic.List<int>();
    for(int layer=0;layer<2;layer++)for(int i=0;i<8;i++){float scale=layer==0?1:.9f;vertices.Add(new Vector3(ring[i].x*scale+(layer==0?0:.025f),layer==0?-.5f:.5f-(i%3)*.025f,ring[i].y*scale));}
    for(int i=0;i<8;i++){int j=(i+1)%8;indices.AddRange(new[]{i,i+8,j,j,i+8,j+8});}
    for(int i=1;i<7;i++)indices.AddRange(new[]{0,i,i+1,8,8+i+1,8+i});
    var flat=new Vector3[indices.Count];var uv=new Vector2[indices.Count];var order=new int[indices.Count];for(int i=0;i<flat.Length;i++){flat[i]=vertices[indices[i]];uv[i]=new Vector2(flat[i].x+flat[i].z,flat[i].y+flat[i].z);order[i]=i;}
    mesh=new Mesh{name="Faceted tapered passage rock"};mesh.vertices=flat;mesh.triangles=order;mesh.uv=uv;mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,path);
   }
   foreach(var f in GameObject.Find(Root).GetComponentsInChildren<MeshFilter>())if(f.name.Contains("shoulder")||f.name.Contains("crown"))
   {f.sharedMesh=mesh;var box=f.GetComponent<BoxCollider>();if(box!=null)UnityEngine.Object.DestroyImmediate(box);var collider=f.GetComponent<MeshCollider>();if(collider==null)collider=f.gameObject.AddComponent<MeshCollider>();collider.sharedMesh=mesh;}
  }
  static void DisableOldCatchFloors()
  {
   var root=GameObject.Find(Narrative02ParkourBuilder.Root).transform;
   foreach(string name in new[]{"Timing jump catch floor","Sprint jump catch floor"}){var t=root.Find(name);if(t!=null)t.gameObject.SetActive(false);}
  }
  static void OpenExteriorRearCap(Transform frame)
  {
   var filter=GameObject.Find("Exterior faceted shell - decorative, shadows off").GetComponent<MeshFilter>();
   string path=Narrative02ParkourBuilder.Folder+"/ExteriorEnvelope_OpenedForPassage.asset";
   var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(existing!=null){filter.sharedMesh=existing;return;}
   var source=filter.sharedMesh;var vertices=source.vertices;var indices=source.triangles;var kept=new System.Collections.Generic.List<int>();int removed=0;
   for(int i=0;i<indices.Length;i+=3)
   {
    bool rear=true;for(int j=0;j<3;j++){var local=frame.InverseTransformPoint(filter.transform.TransformPoint(vertices[indices[i+j]]));rear&=Mathf.Abs(local.z+35)<.01f;}
    if(rear){removed++;continue;}kept.Add(indices[i]);kept.Add(indices[i+1]);kept.Add(indices[i+2]);
   }
   if(removed==0)throw new Exception("Expected old decorative rear cap not found; stop instead of changing unrelated geometry");
   var mesh=UnityEngine.Object.Instantiate(source);mesh.name="Exterior shell with rear passage opened";mesh.triangles=kept.ToArray();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,path);filter.sharedMesh=mesh;
   File.WriteAllText(Output+"/transition-cause.txt","Confirmed visual-only old exterior envelope cap at local z=-35 intersects expanded cave route. Removed only "+removed+" rear-cap triangles in a cloned mesh; original asset and exterior sides/front remain. New physical stone passage frames this opening.\n");
  }
  static void Block(Transform root,string name,Vector3 at,Vector3 size,float yaw,Material material)
  {var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(root,false);go.transform.localPosition=at;go.transform.localScale=size;go.transform.localRotation=Quaternion.Euler(0,yaw,0);go.GetComponent<Renderer>().sharedMaterial=material;go.isStatic=true;}
  static void InspectVisualRays(Transform frame)
  {
   var report=new StringBuilder();var ray=new Ray(frame.TransformPoint(new Vector3(0,3,-40)),Vector3.forward);
   foreach(var f in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
   {
    var r=f.GetComponent<Renderer>();if(r==null||!r.enabled||f.sharedMesh==null)continue;var vertices=f.sharedMesh.vertices;var tris=f.sharedMesh.triangles;float nearest=1000;
    for(int i=0;i<tris.Length;i+=3){Vector3 a=f.transform.TransformPoint(vertices[tris[i]]),b=f.transform.TransformPoint(vertices[tris[i+1]]),c=f.transform.TransformPoint(vertices[tris[i+2]]);Vector3 e=b-a,g=c-a,p=Vector3.Cross(ray.direction,g);float det=Vector3.Dot(e,p);if(Mathf.Abs(det)<.00001f)continue;float inv=1/det;var t=ray.origin-a;float u=Vector3.Dot(t,p)*inv;if(u<0||u>1)continue;var q=Vector3.Cross(t,e);float v=Vector3.Dot(ray.direction,q)*inv;if(v<0||u+v>1)continue;float distance=Vector3.Dot(g,q)*inv;if(distance>0)nearest=Mathf.Min(nearest,distance);}
    if(nearest<25)report.AppendLine(f.name+" visible-ray hit at local z="+(-40+nearest)+" collider="+(f.GetComponent<Collider>()!=null));
   }
   File.WriteAllText(Output+"/transition-ray-inspection.txt",report.ToString());
  }
 }
}
