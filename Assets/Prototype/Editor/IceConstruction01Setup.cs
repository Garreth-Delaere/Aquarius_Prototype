using System;using System.IO;using System.Linq;using System.Collections.Generic;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
 public static class IceConstruction01Setup
 {
  public const string Folder="Assets/Prototype/IceConstruction01",Root="Ice Construction01 - Rock seam repairs";
  public static void Run()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);if(GameObject.Find(Root)!=null)throw new Exception("Seam repairs already installed");if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","IceConstruction01");
   var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var frame=s.tutorial.tutorialSpace;var v=new List<Vector3>();var tris=new List<int>();int joins=0;
   foreach(var f in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
   {
    if(f.sharedMesh==null||!AssetDatabase.GetAssetPath(f.sharedMesh).Contains("Onboarding03/EnclosedSlope"))continue;
    if(!f.name.StartsWith("Retry slope")&&!f.name.Contains("return slope")&&!f.name.Contains("Gentle approach"))continue;
    var points=f.sharedMesh.vertices.Take(6).Select(p=>f.transform.TransformPoint(p)).Distinct().ToArray();var high=points.OrderByDescending(p=>p.y).Take(2).ToArray();var low=points.OrderBy(p=>p.y).Take(2).ToArray();var end=(high[0]+high[1])*.5f;var start=(low[0]+low[1])*.5f;var dir=Vector3.ProjectOnPlane(end-start,Vector3.up).normalized;var side=Vector3.Cross(Vector3.up,dir);float width=Vector3.Distance(high[0],high[1])+.1f;
    Box(v,tris,frame.InverseTransformPoint(end+dir*.25f+Vector3.down*.214f),frame.InverseTransformDirection(side)*width,Vector3.up*.44f,frame.InverseTransformDirection(dir)*.5f);joins++;
   }
   // These lips cover the aperture's lower/upper overcut while leaving its walking/head space clear.
   Box(v,tris,new Vector3(11.5f,2.9f,15.4f),Vector3.right*1.4f,Vector3.up*.9f,Vector3.forward*4.8f);
   Box(v,tris,new Vector3(11.25f,7.65f,15.4f),Vector3.right*1.25f,Vector3.up*.5f,Vector3.forward*4.8f);
   // Fill below the existing route: shell sides end below its floor and otherwise expose daylight.
   var bedVertices=new List<Vector3>();var bedTriangles=new List<int>();
   var from=new Vector3(14,3.48f,17);var to=new Vector3(6,2.98f,13.27f);var tangent=(to-from).normalized;
   var across=Vector3.Cross(Vector3.up,tangent).normalized;var normal=Vector3.Cross(tangent,across).normalized;
   Box(bedVertices,bedTriangles,(from+to)*.5f-normal*.5f,across*6.3f,normal,(to-from)+tangent*.8f);
   var bed=Onboarding03Builder.Flat(bedVertices,bedTriangles,"Throat underfloor bedrock - original walking surface retained");
   AssetDatabase.CreateAsset(bed,Folder+"/ThroatBedrock.asset");
   int collarVertices=v.Count,bedOffset=v.Count;v.AddRange(bedVertices);foreach(int index in bedTriangles)tris.Add(index+bedOffset);
   var mesh=Onboarding03Builder.Flat(v,tris,"Visible rock lips - recovery joins and cave threshold");AssetDatabase.CreateAsset(mesh,Folder+"/RockSeamLips.asset");var root=new GameObject(Root);root.transform.SetPositionAndRotation(frame.position,frame.rotation);root.isStatic=true;root.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=root.AddComponent<MeshRenderer>();renderer.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");renderer.shadowCastingMode=ShadowCastingMode.Off;for(int i=0;i<collarVertices*36/8;i+=36){var b=new Bounds(mesh.vertices[i],Vector3.zero);for(int j=i+1;j<i+36;j++)b.Encapsulate(mesh.vertices[j]);var part=new GameObject("Stone join - exact box collision");part.transform.SetParent(root.transform,false);part.transform.localPosition=b.center;part.AddComponent<BoxCollider>().size=b.size;part.isStatic=true;}var bedCollision=new GameObject("Throat bedrock - local precise collision");bedCollision.transform.SetParent(root.transform,false);bedCollision.isStatic=true;bedCollision.AddComponent<MeshCollider>().sharedMesh=bed;EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
   Directory.CreateDirectory(IceConstruction01Benchmark.Output);File.WriteAllText(IceConstruction01Benchmark.Output+"/onboarding-corrections.txt",$"{joins} short recovery-ledge collars, plus lower/upper throat aperture lips. Original slope tops and intended openings retained; one rendered mesh, eight exact local boxes and one small underfloor mesh collider; no cavern-sized compound mesh AABB. Follow hint now says 'Follow the spirit to the water.' Dialogue lightly shortened. Screenshots were absent; user identified exit throat and recovery slopes.\n");
   ConfigureScenes();NarrativeStageDValidation.Narrative();NarrativeStageDValidation.Parkour();StageDApplicationValidation.Run();
  }
  public static void ConfigureScenes()
  {
   foreach(string path in new[]{ValleySceneBuilder.ScenePath,IsolatedStartingAreaBuilder.ScenePath}){var scene=EditorSceneManager.OpenScene(path);var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();var ice=water.GetComponent<WaterIceSurface>();ice.maximumConnectionGap=1.6f;EditorUtility.SetDirty(ice);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);}AssetDatabase.SaveAssets();
  }
  static void Box(List<Vector3> v,List<int> t,Vector3 centre,Vector3 across,Vector3 up,Vector3 along)
  {int start=v.Count;var p=new[]{centre-across*.5f-up*.5f-along*.5f,centre+across*.5f-up*.5f-along*.5f,centre+across*.5f+up*.5f-along*.5f,centre-across*.5f+up*.5f-along*.5f,centre-across*.5f-up*.5f+along*.5f,centre+across*.5f-up*.5f+along*.5f,centre+across*.5f+up*.5f+along*.5f,centre-across*.5f+up*.5f+along*.5f};v.AddRange(p);int[] faces={0,1,2,3,4,5,6,7,0,4,5,1,1,5,6,2,2,6,7,3,3,7,4,0};for(int i=0;i<faces.Length;i+=4){int a=faces[i],b=faces[i+1],c=faces[i+2],d=faces[i+3];if(Vector3.Dot(Vector3.Cross(p[b]-p[a],p[c]-p[a]),(p[a]+p[b]+p[c])/3-centre)<0)(b,d)=(d,b);t.AddRange(new[]{start+a,start+b,start+c,start+a,start+c,start+d});}}
 }
}

