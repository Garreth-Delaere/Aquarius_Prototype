using System;using System.Linq;using System.IO;using System.Collections.Generic;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor {
public static class StageBRefinementsBuilder {
public const string Output="Builds/StageBRefinements",Folder="Assets/Prototype/StageBRefinements",RootName="Stage B refinements - crystal guidance and stone joins";
static Transform root,frame;static Material stone,glow;static Mesh crystal;static readonly List<string> changed=new List<string>();
static void Track(UnityEngine.Object o)=>changed.Add(GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId.ToString());
public static void Apply(){
 var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Directory.CreateDirectory(Output);if(GameObject.Find(RootName)!=null)throw new Exception("Refinements already installed; preserve hand edits.");
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","StageBRefinements");
 var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();frame=s.tutorial.tutorialSpace;root=new GameObject(RootName).transform;root.SetPositionAndRotation(frame.position,frame.rotation);
 stone=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");
 glow=new Material(Shader.Find("Universal Render Pipeline/Unlit"));glow.SetColor("_BaseColor",new Color(.22f,.83f,1));AssetDatabase.CreateAsset(glow,Folder+"/CrystalGlow.mat");crystal=CrystalMesh();AssetDatabase.CreateAsset(crystal,Folder+"/Crystal.asset");
 string report="Unmotivated broad fills disabled:\n";foreach(var light in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None)){
 if(light.type==LightType.Directional||light.transform.position.z> -35||!light.name.ToLowerInvariant().Contains("fill"))continue;
 report+=light.name+" local="+frame.InverseTransformPoint(light.transform.position)+" intensity="+light.intensity+" range="+light.range+"\n";light.enabled=false;Track(light);}
 var controller=root.gameObject.AddComponent<CaveCrystalGuidance>();controller.story=s;
 var renderers=new List<Renderer>();var lights=new List<Light>();
 Cluster("Awakening crystal",new Vector3(1.7f,3.3f,-57.7f),true,true,renderers,lights);
 Cluster("Parkour passage crystal",new Vector3(-3,4,-44),true,true,renderers,lights);
 Cluster("Cryward descent crystal",new Vector3(-2.5f,2,-26),true,true,renderers,lights);
 Cluster("Awakened ordinary-water crystal",new Vector3(3.2f,.25f,1.8f),false,true,renderers,lights);
 Cluster("Awakened crossing crystal",new Vector3(24,1.3f,3.7f),false,true,renderers,lights);
 Cluster("Awakened spire resting crystal",new Vector3(25.6f,5.7f,39),false,true,renderers,lights);
 Cluster("Awakened mouth crystal",new Vector3(6,10.65f,49.5f),false,false,renderers,lights);
 controller.routeCrystals=renderers.ToArray();controller.routeLights=lights.ToArray();controller.Evaluate(0);
 var poolLight=UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Single(l=>l.name.StartsWith("Pool readability"));poolLight.intensity=2;poolLight.range=5.5f;poolLight.color=new Color(.2f,.82f,1);Track(poolLight);
 var pool=s.pondRestPoint.parent;var water=pool.GetComponentsInChildren<MeshRenderer>().First(r=>r.name.Contains("luminous")||r.name.Contains("water surface")||r.name.Contains("Water surface"));
 var magic=new Material(Shader.Find("Universal Render Pipeline/Lit"));magic.SetColor("_BaseColor",new Color(.04f,.6f,.72f));magic.EnableKeyword("_EMISSION");magic.SetColor("_EmissionColor",new Color(.08f,.75f,.95f)*1.5f);AssetDatabase.CreateAsset(magic,Folder+"/SpiritPoolGlow.mat");water.sharedMaterial=magic;Track(water);
 foreach(var ps in UnityEngine.Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include,FindObjectsSortMode.None)){
 string name=ps.name.ToLowerInvariant();if(ps.transform.position.z> -35||(!name.Contains("leak")&&!name.Contains("trickle")))continue;
 var emission=ps.emission;var main=ps.main;float oldRate=emission.rateOverTimeMultiplier,oldSize=main.startSizeMultiplier;
 emission.rateOverTimeMultiplier=oldRate*.5f;main.startSizeMultiplier=oldSize*1.25f;main.maxParticles=Mathf.Min(main.maxParticles,32);Track(ps);report+=$"Leak {ps.name}: rate {oldRate}->{emission.rateOverTimeMultiplier}, size {oldSize}->{main.startSizeMultiplier}\n";
 }
 // Close the obsolete southwest return opening, leaving the intended south entrance intact.
 for(int i=36;i<=40;i++){float angle=i*Mathf.PI*2/64;Rock("Southwest chamber seam closure "+i,new Vector3(15+Mathf.Sin(angle)*14.8f,-.2f,38+Mathf.Cos(angle)*14.8f),new Vector3(3.6f,21,2.5f),angle*Mathf.Rad2Deg);}
 // The close right-hand mass is static, not spawned by progression. Give the exit more breathing room.
 foreach(var t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t=>t.name.StartsWith("Mouth side crag right"))){t.position+=frame.right*3;Track(t);report+="Moved static mouth crag outward: "+t.name+"\n";}
 ExitJoin();
 float before=s.pickupDistance;s.pickupDistance+=.35f;Track(s);report+=$"Spirit pickup range {before}->{s.pickupDistance}; LOS/facing logic unchanged.\n";
 EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Track(root);Track(root.gameObject);File.WriteAllLines(Output+"/changed.txt",changed);File.WriteAllText(Output+"/changes.txt",report);
}
static Transform Marker(string name,Vector3 position){var t=new GameObject(name).transform;t.SetParent(root,false);t.localPosition=position;return t;}
static void Cluster(string name,Vector3 at,bool always,bool actualLight,List<Renderer> renderers,List<Light> lights){var group=Marker(name,at);GroundCluster(group);for(int i=0;i<2;i++){var t=new GameObject("Visible crystal "+i).transform;t.SetParent(group,false);t.localPosition=new Vector3(i*.43f,0,i*.16f);t.localRotation=Quaternion.Euler(0,i*35,i==0?-12:17);t.localScale=i==0?new Vector3(.42f,1.2f,.42f):new Vector3(.29f,.85f,.29f);t.gameObject.AddComponent<MeshFilter>().sharedMesh=crystal;var r=t.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=glow;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;if(!always)renderers.Add(r);}
 if(!actualLight)return;var l=new GameObject("Crystal light - motivated, shadowless").AddComponent<Light>();l.transform.SetParent(group,false);l.transform.localPosition=Vector3.up*.8f;l.type=LightType.Point;l.shadows=LightShadows.None;l.range=always?11:12;l.intensity=always?1.15f:0;l.color=new Color(.36f,.75f,1);l.enabled=always;if(!always)lights.Add(l);}
static Mesh CrystalMesh(){var points=new List<Vector3>();for(int ring=0;ring<2;ring++)for(int i=0;i<6;i++){float a=i*Mathf.PI/3;points.Add(new Vector3(Mathf.Cos(a)*(ring==0?.45f:.55f),ring==0?0:.65f,Mathf.Sin(a)*(ring==0?.45f:.55f)));}points.Add(Vector3.up*1.5f);var ix=new List<int>();for(int i=0;i<6;i++){int j=(i+1)%6;ix.AddRange(new[]{i,6+i,j,j,6+i,6+j,6+i,12,6+j});}for(int i=1;i<5;i++)ix.AddRange(new[]{0,i,i+1});var m=new Mesh();m.vertices=ix.Select(i=>points[i]).ToArray();m.triangles=Enumerable.Range(0,ix.Count).ToArray();m.RecalculateNormals();return m;}
static void Rock(string name,Vector3 bottom,Vector3 size,float yaw){var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Prototype/GameFeel01/MouthRockUV.asset");var t=Marker(name,bottom);var scale=new Vector3(size.x/mesh.bounds.size.x,size.y/mesh.bounds.size.y,size.z/mesh.bounds.size.z);t.localRotation=Quaternion.Euler(0,yaw,0);t.localScale=scale;t.localPosition=bottom+Vector3.up*size.y*.5f-t.localRotation*Vector3.Scale(mesh.bounds.center,scale);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=stone;t.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;t.gameObject.isStatic=true;}
static void ExitJoin(){
 var v=new Vector3[8];for(int i=0;i<4;i++){float z=i<2?45:54.6f;v[i]=new Vector3(i%2==0?9.75f:11.3f,10+(z-43)*.1f,z);v[i+4]=v[i]-Vector3.up;}
 var mesh=new Mesh{name="Closed stone lip along mouth floor seam"};mesh.vertices=v;mesh.triangles=new[]{0,2,1,1,2,3,4,5,6,5,7,6,0,4,2,2,4,6,1,3,5,3,7,5,0,1,4,1,5,4,2,6,3,3,6,7};mesh.uv=v.Select(p=>new Vector2(p.x,p.z)*.15f).ToArray();mesh.RecalculateNormals();AssetDatabase.CreateAsset(mesh,Folder+"/MouthStoneJoin.asset");var t=Marker("Mouth right stone lip - closed floor join",Vector3.zero);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=stone;t.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;t.gameObject.isStatic=true;
}
public static void FinishExitJoin(){var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);root=GameObject.Find(RootName).transform;stone=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");ExitJoin();EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();}
static void GroundCluster(Transform cluster){if(Physics.Raycast(cluster.position+Vector3.up*.5f,Vector3.down,out var hit,6,~0,QueryTriggerInteraction.Ignore)&&hit.normal.y>.5f)cluster.position=hit.point+Vector3.up*.015f;}
public static void GroundCrystalBases(){var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);root=GameObject.Find(RootName).transform;root.Find("Awakening crystal").localPosition=new Vector3(1.7f,3.3f,-57.7f);Physics.SyncTransforms();foreach(Transform child in root)if(child.name.ToLowerInvariant().Contains("crystal"))GroundCluster(child);EditorSceneManager.SaveScene(scene);}
public static void Inspect(){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var f=s.tutorial.tutorialSpace;string text="";
foreach(var l in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsInactive.Include,FindObjectsSortMode.None))text+=$"LIGHT {l.name} enabled={l.enabled} local={f.InverseTransformPoint(l.transform.position)} intensity={l.intensity} range={l.range} shadows={l.shadows}\n";
foreach(var c in UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None)){var at=f.InverseTransformPoint(c.bounds.center);if(at.z>20&&at.z<58&&at.y<23)text+=$"GEO {c.name} centre={at} size={c.bounds.size} id={GlobalObjectId.GetGlobalObjectIdSlow(c).targetObjectId}\n";}
File.WriteAllText(Output+"/inspection.txt",text);
var camera=new GameObject("Temporary refinement inspection").AddComponent<Camera>();camera.farClipPlane=400;int i=0;
foreach(var pair in new[]{(new Vector3(9,12,46),new Vector3(11,12,50)),(new Vector3(9,12,48),new Vector3(7,12,54)),(new Vector3(15,4.3f,27),new Vector3(5,3,28)),(new Vector3(24,7.3f,38),new Vector3(14,6,26))}){camera.transform.position=f.TransformPoint(pair.Item1);camera.transform.LookAt(f.TransformPoint(pair.Item2));Narrative01Evidence.Capture(camera,Output+"/before-"+(i++)+".png");}
UnityEngine.Object.DestroyImmediate(camera.gameObject);
}
}}
