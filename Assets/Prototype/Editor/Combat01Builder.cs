using System;using System.Linq;using System.IO;using System.Collections.Generic;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor {
public static class Combat01Builder {
public const string Output="Builds/Combat01",Folder="Assets/Prototype/Combat01",RootName="Combat01 - coherent cave exit and contact encounter";
static readonly List<string> changed=new List<string>();static Transform root,frame;
static void Track(UnityEngine.Object o)=>changed.Add(GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId.ToString());
public static void Apply(){
var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Directory.CreateDirectory(Output);if(GameObject.Find(RootName)!=null)throw new Exception("Combat01 already authored; preserve scene edits.");if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","Combat01");
var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();frame=s.tutorial.tutorialSpace;root=new GameObject(RootName).transform;root.SetPositionAndRotation(frame.position,frame.rotation);
s.introductionWaitingPoint=s.companion.guidePoints[1];Track(s);
// Previous thin floor/lip patches are replaced, not layered underneath a new surface.
foreach(string name in new[]{"Broad stone approach to natural mouth","Mouth right stone lip - closed floor join"}){var old=GameObject.Find(name);if(old!=null){old.SetActive(false);Track(old);}}
var clearance=new Bounds(new Vector3(7,13.3f,49.5f),new Vector3(12.2f,6.2f,14));int meshId=0;string report="Existing exit surfaces trimmed out of the closed passage:\n";
foreach(var mf in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)){
 if(mf.sharedMesh==null||mf.GetComponent<MeshCollider>()==null)continue;string n=mf.name.ToLowerInvariant();
 if(!(n.Contains("wall")||n.Contains("backing")||n.Contains("crag")||n.Contains("crown")||n.Contains("mountain")))continue;
 var bounds=mf.GetComponent<Renderer>().bounds;var worldClear=new Bounds(frame.TransformPoint(clearance.center),clearance.size);if(!bounds.Intersects(worldClear))continue;
 var trimmed=CaveOpeningClipper.Subtract(mf.sharedMesh,mf.transform,frame,clearance);AssetDatabase.CreateAsset(trimmed,Folder+"/ExitClearance"+(meshId++)+".asset");mf.sharedMesh=trimmed;mf.GetComponent<MeshCollider>().sharedMesh=trimmed;Track(mf);Track(mf.GetComponent<MeshCollider>());report+=mf.name+"\n";
}
BuildPassage();
CutIntrudingTerrain();
var guidance=UnityEngine.Object.FindFirstObjectByType<CaveCrystalGuidance>();guidance.Evaluate(0);foreach(var r in guidance.routeCrystals)Track(r);Track(guidance);
var gh=UnityEngine.Object.FindObjectsByType<FireGhoul>(FindObjectsSortMode.None).OrderBy(g=>g.name).ToArray();
for(int i=0;i<gh.Length;i++){gh[i].transform.position=i==0?new Vector3(19.2f,1.18f,-3):new Vector3(21,1.18f,-5.7f);gh[i].activationArea=new Bounds(new Vector3(19,3,-3),new Vector3(24,12,22));gh[i].detectionRange=12;gh[i].speed=1.5f;Track(gh[i]);Track(gh[i].transform);}
EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Track(root);Track(root.gameObject);File.WriteAllLines(Output+"/changed.txt",changed);File.WriteAllText(Output+"/exit-rebuild.txt",report+"Single closed floor/walls/roof mesh: no progression activation. Two regular enemies share the existing replenishing terrace spring.\n");
}
static void BuildPassage(){
var vertices=new List<Vector3>();var indices=new List<int>();
void Prism(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 thickness){int k=vertices.Count;vertices.AddRange(new[]{a,b,c,d,a+thickness,b+thickness,c+thickness,d+thickness});foreach(int index in new[]{0,2,1,1,2,3,4,5,6,5,7,6,0,4,2,2,4,6,1,3,5,3,7,5,0,1,4,1,5,4,2,6,3,3,6,7})indices.Add(k+index);}
float[] z={42,43,46,49,52,55.8f},left={3,3,2.8f,2.5f,2.7f,3.1f},right={11.2f,11.2f,11.3f,11.5f,11,10.8f},y={10.08f,10.33f,10.33f,10.6f,10.9f,11.28f};
for(int i=0;i<z.Length-1;i++){
 var a=new Vector3(left[i],y[i],z[i]);var b=new Vector3(right[i],y[i],z[i]);var c=new Vector3(left[i+1],y[i+1],z[i+1]);var d=new Vector3(right[i+1],y[i+1],z[i+1]);
 Prism(a,b,c,d,Vector3.down*1.2f); // floor; shared stations eliminate cracks between segments.
 var roofA=a+new Vector3(.1f,4.7f,0);var roofB=b+new Vector3(-.1f,4.7f,0);var roofC=c+new Vector3(.1f,4.7f,0);var roofD=d+new Vector3(-.1f,4.7f,0);
 Prism(a,c,roofA,roofC,Vector3.left);if(i>=3)Prism(d,b,roofD,roofB,Vector3.right);
 if(i>=3)Prism(roofB,roofA,roofD,roofC,Vector3.up*.9f);
}
// Flat normals and face-oriented UVs; collision uses the identical closed prisms.
var v=indices.Select(i=>vertices[i]).ToArray();var uv=new Vector2[v.Length];for(int i=0;i<v.Length;i+=3){var normal=Vector3.Cross(v[i+1]-v[i],v[i+2]-v[i]);for(int j=0;j<3;j++){var p=v[i+j];uv[i+j]=(Mathf.Abs(normal.y)>Mathf.Max(Mathf.Abs(normal.x),Mathf.Abs(normal.z))?new Vector2(p.x,p.z):Mathf.Abs(normal.x)>Mathf.Abs(normal.z)?new Vector2(p.z,p.y):new Vector2(p.x,p.y))*.18f;}}
var mesh=new Mesh{name="Coherent faceted exit passage - floor walls roof"};mesh.vertices=v;mesh.uv=uv;mesh.triangles=Enumerable.Range(0,v.Length).ToArray();mesh.RecalculateNormals();var saved=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"/ClosedExitPassage.asset");if(saved==null)AssetDatabase.CreateAsset(mesh,Folder+"/ClosedExitPassage.asset");else{EditorUtility.CopySerialized(mesh,saved);UnityEngine.Object.DestroyImmediate(mesh);mesh=saved;EditorUtility.SetDirty(mesh);}
var go=new GameObject("Single enclosed stone passage - gourd and valley exit");go.transform.SetParent(root,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");go.AddComponent<MeshCollider>().sharedMesh=mesh;go.isStatic=true;
}
public static void RebuildPassage(){var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);root=GameObject.Find(RootName).transform;var old=root.Find("Single enclosed stone passage - gourd and valley exit");UnityEngine.Object.DestroyImmediate(old.gameObject);BuildPassage();EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();}
public static void OpenApproach(){var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);frame=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>().tutorial.tutorialSpace;
foreach(var mf in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)){string path=AssetDatabase.GetAssetPath(mf.sharedMesh);if(!path.StartsWith(Folder+"/ExitClearance")&&!path.EndsWith("ValleyTerrainExitClearance.asset"))continue;
bool terrain=path.EndsWith("ValleyTerrainExitClearance.asset");var cut=CaveOpeningClipper.Subtract(mf.sharedMesh,mf.transform,frame,new Bounds(new Vector3(14,terrain?40:13.3f,44.75f),new Vector3(5,terrain?70:6.2f,4.5f)));EditorUtility.CopySerialized(cut,mf.sharedMesh);UnityEngine.Object.DestroyImmediate(cut);EditorUtility.SetDirty(mf.sharedMesh);mf.GetComponent<MeshCollider>().sharedMesh=null;mf.GetComponent<MeshCollider>().sharedMesh=mf.sharedMesh;}
root=GameObject.Find(RootName).transform;UnityEngine.Object.DestroyImmediate(root.Find("Single enclosed stone passage - gourd and valley exit").gameObject);BuildPassage();EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();}
static void CutIntrudingTerrain(){var mf=GameObject.Find("Valley floor and continuous cliff rim - 116 x 116 m mesh").GetComponent<MeshFilter>();var cleared=CaveOpeningClipper.Subtract(mf.sharedMesh,mf.transform,frame,new Bounds(new Vector3(7,40,49.5f),new Vector3(12.2f,70,14)));AssetDatabase.CreateAsset(cleared,Folder+"/ValleyTerrainExitClearance.asset");mf.sharedMesh=cleared;mf.GetComponent<MeshCollider>().sharedMesh=cleared;Track(mf);Track(mf.GetComponent<MeshCollider>());}
public static void FixTerrainClearance(){var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);frame=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>().tutorial.tutorialSpace;changed.Clear();CutIntrudingTerrain();EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.AppendAllLines(Output+"/changed.txt",changed);}
public static void Inspect(){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var frame=s.tutorial.tutorialSpace;string report="Companion guide points:\n";foreach(var t in s.companion.guidePoints)report+=t.name+" "+frame.InverseTransformPoint(t.position)+"\n";
var probe=new GameObject("Temporary capsule clearance probe").AddComponent<CapsuleCollider>();probe.height=1.8f;probe.radius=.32f;probe.center=Vector3.up*.9f;probe.isTrigger=true;
var colliders=UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Where(c=>c!=probe&&!c.isTrigger&&!c.transform.IsChildOf(s.player.transform)).ToArray();
foreach(float x in new[]{3.5f,7,9,10})for(float z=43;z<=55;z+=.5f){var p=frame.TransformPoint(new Vector3(x,10.08f+(z-43)*.1f,z));foreach(var c in colliders)if(Physics.ComputePenetration(probe,p,frame.rotation,c,c.transform.position,c.transform.rotation,out var dir,out float depth)&&depth>.045f)report+=$"CAPSULE local{x},{z}: penetrates {c.name}, depth={depth:F3}, normal={dir}\n";}
UnityEngine.Object.DestroyImmediate(probe.gameObject);File.WriteAllText(Output+"/before-exit-clearance.txt",report);}
}}


