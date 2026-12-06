using System;using System.Linq;using System.IO;using System.Collections.Generic;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor {
public static class RefocusStageBBuilder {
public const string Output="Builds/RefocusStageB",Folder="Assets/Prototype/RefocusStageB",RootName="Refocus StageB - Valley ascent and cave repairs";
public static void Inspect(){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();Directory.CreateDirectory(Output);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var text="Goal="+s.fountainGoal.position+" frame="+s.tutorial.tutorialSpace.position+"\n";
foreach(var c in UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsSortMode.None)) {var b=c.bounds;if(b.center.z> -34&&b.center.y<60)text+=c.name+" centre="+b.center+" size="+b.size+"\n";}
text+="\nCave thin/open meshes\n";foreach(var mf in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)){if(mf.transform.position.z> -35||mf.sharedMesh==null)continue;var m=mf.sharedMesh;var vs=m.vertices;var ix=m.triangles;var edges=new Dictionary<string,int>();for(int i=0;i<ix.Length;i+=3)for(int j=0;j<3;j++){var a=vs[ix[i+j]];var b=vs[ix[i+(j+1)%3]];string sa=a.ToString("F3"),sb=b.ToString("F3");var k=string.CompareOrdinal(sa,sb)<0?sa+sb:sb+sa;edges[k]=edges.TryGetValue(k,out int n)?n+1:1;}int open=edges.Count(x=>x.Value==1);if(open>0)text+=mf.name+" path="+PathOf(mf.transform)+" mesh="+AssetDatabase.GetAssetPath(m)+" open="+open+" collider="+mf.GetComponent<Collider>()?.GetType().Name+"\n";}
File.WriteAllText(Output+"/inspection.txt",text);
var camera=new GameObject("Temporary valley composition camera").AddComponent<Camera>();camera.transform.position=new Vector3(70,80,-80);camera.transform.LookAt(new Vector3(0,12,10));camera.farClipPlane=500;Narrative01Evidence.Capture(camera,Output+"/before-overview.png");UnityEngine.Object.DestroyImmediate(camera.gameObject);
}
static string PathOf(Transform t)=>t.parent==null?t.name:PathOf(t.parent)+"/"+t.name;
static Transform root;static Material rock;static CavernRescueOnboarding story;
static readonly List<string> changed=new List<string>();
static void Track(UnityEngine.Object o)=>changed.Add(GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId.ToString());
public static void Apply(){
 var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Directory.CreateDirectory(Output);
 if(GameObject.Find(RootName)!=null)throw new Exception("Stage B already installed; preserve hand edits.");
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","RefocusStageB");
 story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();root=new GameObject(RootName).transform;
 rock=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");
 RepairCave();
 var sources=new List<WaterSource>(story.bending.additionalSources);
 foreach(var source in sources.ToArray())if(source!=null&&source.name.StartsWith("Natural pool")){source.gameObject.SetActive(false);Track(source.gameObject);sources.Remove(source);}
 var frame=story.tutorial.tutorialSpace;
 Pool("Spire midway resting puddle",frame.TransformPoint(new Vector3(25,5.67f,38)),new Vector2(2.6f,2.5f),sources);
 Leak("Spire midway ceiling leak",frame.TransformPoint(new Vector3(25,20.5f,38)),frame.TransformPoint(new Vector3(25,5.67f,38)));
 // One readable rising arc around the east side of the existing twin spires. Closed flat-topped rocks.
 Ledge("01 Contested spring terrace",new Vector3(18,1.15f,-5),new Vector3(12,2.5f,10));
 Ledge("02 Shoreward stepping rock",new Vector3(24,1.9f,-3),new Vector3(5,2.5f,5));
 Ledge("03 Deliberate jump shoulder",new Vector3(28,2.7f,-.2f),new Vector3(5.5f,3.5f,4.7f));
 Ledge("04 Exposed construction shelf",new Vector3(30,3.8f,5),new Vector3(10,4.8f,8));
 Ledge("05 East recovery ledge",new Vector3(37,7.3f,15),new Vector3(9,8.5f,9));
 Ledge("06 North turning ledge",new Vector3(32,10.5f,26),new Vector3(10,11.5f,8));
 Ledge("07 Upper parkour step",new Vector3(31,11.4f,30),new Vector3(4.5f,12,3));
 Ledge("08 Upper parkour shoulder",new Vector3(29.5f,12.3f,31),new Vector3(4.5f,13,3));
 Ledge("09 Final approach terrace",new Vector3(29,13.4f,34),new Vector3(11,14.4f,7));
 var goal=story.fountainGoal.position;
 Ledge("10 Spirit Fountain summit landing",new Vector3(goal.x,16.8f,goal.z),new Vector3(11,9,10));
 Pool("Contested spring",new Vector3(17,1.21f,-5),new Vector2(3.6f,3),sources);
 Pool("Exposed shelf pool",new Vector3(30,3.86f,4),new Vector2(3,2.8f),sources);
 Pool("East recovery spring",new Vector3(37,7.36f,15),new Vector2(3.5f,3),sources);
 Pool("Final approach spring",new Vector3(29,13.46f,34.3f),new Vector2(3.6f,2.8f),sources);
 Fall("East spire waterfall",new Vector3(37,14,15.4f),new Vector3(37,7.38f,15.4f));
 Fall("Final ledge waterfall",new Vector3(32,18,34.3f),new Vector3(29.6f,13.48f,34.3f));
 Fountain(goal);
 var enemies=UnityEngine.Object.FindObjectsByType<FireGhoul>(FindObjectsSortMode.None).OrderBy(g=>g.name).ToArray();
 for(int i=0;i<enemies.Length;i++){enemies[i].transform.position=i==0?new Vector3(20,1.2f,-2):new Vector3(30,3.85f,6);Track(enemies[i].transform);}
 story.bending.additionalSources=sources.ToArray();Track(story.bending);
 EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Track(root);Track(root.gameObject);
 File.WriteAllLines(Output+"/changed.txt",changed);
 var c=new GameObject("Temporary valley view").AddComponent<Camera>();c.farClipPlane=400;c.transform.position=new Vector3(4,4,-13);c.transform.LookAt(goal+Vector3.up*2);Narrative01Evidence.Capture(c,Output+"/shore-destination.png");c.transform.position=new Vector3(55,40,-7);c.transform.LookAt(new Vector3(28,9,17));Narrative01Evidence.Capture(c,Output+"/ascent-overview.png");UnityEngine.Object.DestroyImmediate(c.gameObject);
}
static Transform Marker(string name,Vector3 position){var t=new GameObject(name).transform;t.SetParent(root,false);t.position=position;return t;}
static Mesh ledgeMesh;
static Transform Ledge(string name,Vector3 top,Vector3 size){
 if(ledgeMesh==null){const int n=10;var v=new List<Vector3>();for(int ring=0;ring<2;ring++)for(int i=0;i<n;i++){float a=i*2*Mathf.PI/n;float r=(ring==0?.5f:.62f)*(1+.045f*Mathf.Sin(i*2.7f));v.Add(new Vector3(Mathf.Cos(a)*r,ring==0?0:-1,Mathf.Sin(a)*r));}var ix=new List<int>();for(int i=1;i<n-1;i++){ix.AddRange(new[]{0,i+1,i,n,n+i,n+i+1});}for(int i=0;i<n;i++){int j=(i+1)%n;ix.AddRange(new[]{i,j,n+i,j,n+j,n+i});}ledgeMesh=new Mesh{name="Solid natural flat-topped ledge"};ledgeMesh.SetVertices(v);ledgeMesh.SetTriangles(ix,0);var uv=v.Select(x=>new Vector2(x.x,x.z)).ToArray();ledgeMesh.uv=uv;ledgeMesh.RecalculateNormals();AssetDatabase.CreateAsset(ledgeMesh,Folder+"/SolidLedge.asset");}
 var t=Marker(name,top);t.localScale=size;t.gameObject.AddComponent<MeshFilter>().sharedMesh=ledgeMesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=rock;t.gameObject.AddComponent<MeshCollider>().sharedMesh=ledgeMesh;t.gameObject.isStatic=true;return t;
}
static WaterSource Pool(string name,Vector3 at,Vector2 size,List<WaterSource> sources){var t=Marker(name,at);var src=t.gameObject.AddComponent<WaterSource>();src.limitDraws=false;src.ellipticalSurface=true;src.surfaceSize=size;var disk=GameObject.CreatePrimitive(PrimitiveType.Cylinder);disk.name="Water surface";disk.transform.SetParent(t,false);disk.transform.localPosition=Vector3.down*.025f;disk.transform.localScale=new Vector3(size.x,.025f,size.y);UnityEngine.Object.DestroyImmediate(disk.GetComponent<Collider>());src.waterSurfaceRenderer=disk.GetComponent<Renderer>();src.waterSurfaceRenderer.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/CourseWater.mat");sources.Add(src);src.ResetDraws();return src;}
static void Leak(string name,Vector3 top,Vector3 bottom){
 var template=GameObject.Find("Cheap spirit-water trickle - no gameplay droplets").GetComponent<ParticleSystem>();var t=UnityEngine.Object.Instantiate(template.gameObject,root).transform;t.name=name;t.position=top;
 var ps=t.GetComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var m=ps.main;m.maxParticles=24;m.startLifetime=Mathf.Sqrt(2*(top.y-bottom.y)/Mathf.Max(.01f,Physics.gravity.magnitude*m.gravityModifier.constant));
}
static void Fall(string name,Vector3 top,Vector3 bottom){Leak(name,top,bottom);var ps=root.Find(name).GetComponent<ParticleSystem>();var emission=ps.emission;emission.rateOverTime=12;var m=ps.main;m.startSize=.11f;var shape=ps.shape;shape.radius=.32f;}
static void Fountain(Vector3 goal){
 var waterMat=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Materials/CourseWater.mat");
 for(int i=0;i<3;i++){var t=Ledge("Fountain broken stone crown "+i,goal+new Vector3(-3,2.5f+Mathf.Abs(i-1)*1.2f,(i-1)*2.1f),new Vector3(1.3f,3.5f+Mathf.Abs(i-1),1.6f));t.localRotation=Quaternion.Euler(0,0,(i-1)*12);}
 var basin=GameObject.CreatePrimitive(PrimitiveType.Cylinder);basin.name="Spirit Fountain - luminous ceremonial basin (not ordinary source)";basin.transform.SetParent(root,false);basin.transform.position=goal+Vector3.up*.12f;basin.transform.localScale=new Vector3(5,.12f,4);basin.GetComponent<Renderer>().sharedMaterial=rock;
 var water=GameObject.CreatePrimitive(PrimitiveType.Cylinder);water.name="Spirit Fountain bright water";water.transform.SetParent(root,false);water.transform.position=goal+Vector3.up*.38f;water.transform.localScale=new Vector3(4.5f,.035f,3.5f);UnityEngine.Object.DestroyImmediate(water.GetComponent<Collider>());var mat=new Material(Shader.Find("Universal Render Pipeline/Unlit"));mat.SetColor("_BaseColor",new Color(.25f,.9f,1));AssetDatabase.CreateAsset(mat,Folder+"/FountainGlow.mat");water.GetComponent<Renderer>().sharedMaterial=mat;
 Fall("Fountain falling water",goal+new Vector3(0,3.5f,.7f),goal+Vector3.up*.4f);
}
// Keep front faces exactly where authored; add a back skin and boundary caps behind them.
// Mesh/collider share the same closed geometry, so rendering and collision work from either side.
static void RepairCave(){int count=AssetDatabase.FindAssets("t:Mesh",new[]{Folder}).Count(x=>AssetDatabase.GUIDToAssetPath(x).Contains("CaveRepair"));var report="";
 foreach(var mf in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)){
 if(mf.sharedMesh==null||mf.GetComponent<MeshCollider>()==null||mf.transform.TransformPoint(mf.sharedMesh.bounds.center).z> -35||AssetDatabase.GetAssetPath(mf.sharedMesh).Contains(Folder+"/CaveRepair"))continue;
 string n=mf.name.ToLowerInvariant();if(!(n.Contains("shell")||n.Contains("wall")||n.Contains("boundary")||n.Contains("backing")||n.Contains("throat")||n.Contains("floor")||n.Contains("apron")||n.Contains("slope")||n.Contains("approach")||n.Contains("mountain")||n.Contains("cavern")))continue;
 var mesh=SolidSkin(mf.sharedMesh,.32f/mf.transform.lossyScale.magnitude*Mathf.Sqrt(3));if(mesh==null)continue;AssetDatabase.CreateAsset(mesh,Folder+"/CaveRepair"+(count++)+".asset");mf.sharedMesh=mesh;mf.GetComponent<MeshCollider>().sharedMesh=mesh;Track(mf);Track(mf.GetComponent<MeshCollider>());report+=PathOf(mf.transform)+" -> "+mesh.triangles.Length/3+" triangles\n";
 }
 File.AppendAllText(Output+"/cave-repairs.txt",report);
}
public static void RepairRemainingCave(){var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);changed.Clear();RepairCave();EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.AppendAllLines(Output+"/changed.txt",changed);}
public static Mesh SolidSkin(Mesh input,float depth){
 var vs=input.vertices;var tris=input.triangles;var keys=vs.Select(v=>v.ToString("F4")).ToArray();var edges=new Dictionary<string,(int a,int b,int count)>();var normal=new Dictionary<string,Vector3>();
 for(int k=0;k<tris.Length;k+=3){var a=tris[k];var b=tris[k+1];var c=tris[k+2];var n=Vector3.Cross(vs[b]-vs[a],vs[c]-vs[a]);foreach(int i in new[]{a,b,c})normal[keys[i]]=normal.TryGetValue(keys[i],out var prev)?prev+n:n;for(int e=0;e<3;e++){int x=tris[k+e],y=tris[k+(e+1)%3];var key=string.CompareOrdinal(keys[x],keys[y])<0?keys[x]+"/"+keys[y]:keys[y]+"/"+keys[x];edges[key]=edges.TryGetValue(key,out var old)?(old.a,old.b,old.count+1):(x,y,1);}}
 if(!edges.Any(x=>x.Value.count==1))return null;
 var points=new Vector3[vs.Length*2];var uv=new Vector2[points.Length];var originalUV=input.uv;
 for(int i=0;i<vs.Length;i++){points[i]=vs[i];points[i+vs.Length]=vs[i]-normal[keys[i]].normalized*depth;uv[i]=uv[i+vs.Length]=originalUV.Length==vs.Length?originalUV[i]:new Vector2(vs[i].x,vs[i].z)*.15f;}
 var ix=new List<int>(tris);int offset=vs.Length;for(int i=0;i<tris.Length;i+=3)ix.AddRange(new[]{tris[i]+offset,tris[i+2]+offset,tris[i+1]+offset});foreach(var edge in edges.Values.Where(e=>e.count==1))ix.AddRange(new[]{edge.a,edge.a+offset,edge.b,edge.b,edge.a+offset,edge.b+offset});
 var m=new Mesh{name=input.name+" - solid cave repair"};m.indexFormat=points.Length>65535?UnityEngine.Rendering.IndexFormat.UInt32:UnityEngine.Rendering.IndexFormat.UInt16;m.vertices=points;m.uv=uv;m.SetTriangles(ix,0);m.RecalculateNormals();m.RecalculateBounds();return m;
}
public static void RefinePresentation(){
 var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);root=GameObject.Find(RootName).transform;story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();
 var glow=AssetDatabase.LoadAssetAtPath<Material>(Folder+"/FountainGlow.mat");
 var halo=Marker("Fountain flowing crown - distant silhouette",story.fountainGoal.position+new Vector3(0,4.2f,-1));var line=halo.gameObject.AddComponent<LineRenderer>();line.useWorldSpace=false;line.loop=true;line.positionCount=24;line.widthMultiplier=.13f;line.sharedMaterial=glow;line.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;for(int i=0;i<24;i++){float a=i*2*Mathf.PI/24;line.SetPosition(i,new Vector3(Mathf.Cos(a)*1.25f,Mathf.Sin(a)*1.7f,0));}
 foreach(var ps in root.GetComponentsInChildren<ParticleSystem>()){
 if(!ps.name.Contains("waterfall")&&!ps.name.Contains("Fountain falling"))continue;
 var trail=new GameObject("Continuous visual water ribbon").AddComponent<LineRenderer>();trail.transform.SetParent(ps.transform,false);trail.useWorldSpace=true;trail.positionCount=3;trail.widthMultiplier=ps.name.Contains("Fountain")?.16f:.12f;trail.sharedMaterial=glow;trail.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;var start=ps.transform.position;Vector3 end=ps.name.Contains("East")?new Vector3(37,7.4f,15.4f):ps.name.Contains("Final")?new Vector3(29.6f,13.5f,34.3f):story.fountainGoal.position+Vector3.up*.4f;trail.SetPositions(new[]{start,Vector3.Lerp(start,end,.5f)+Vector3.forward*.18f,end});
 }
 var clip=AssetDatabase.LoadAssetAtPath<AudioClip>(Folder+"/WaterRill.wav");foreach(var src in root.GetComponentsInChildren<WaterSource>())AddRill(src.transform,clip,.1f);AddRill(halo,clip,.16f);
 // Flat facet normals and face-oriented UVs avoid the stretched vertical stripes of planar UVs.
 var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"/SolidLedge.asset");var vertices=mesh.vertices;var indices=mesh.triangles;var points=new Vector3[indices.Length];var uv=new Vector2[indices.Length];for(int i=0;i<indices.Length;i+=3){var a=vertices[indices[i]];var b=vertices[indices[i+1]];var c=vertices[indices[i+2]];var n=Vector3.Cross(b-a,c-a);for(int j=0;j<3;j++){var p=vertices[indices[i+j]];points[i+j]=p;uv[i+j]=Mathf.Abs(n.y)>Mathf.Max(Mathf.Abs(n.x),Mathf.Abs(n.z))?new Vector2(p.x,p.z):Mathf.Abs(n.x)>Mathf.Abs(n.z)?new Vector2(p.z,p.y):new Vector2(p.x,p.y);}}
 mesh.Clear();mesh.vertices=points;mesh.uv=uv;mesh.triangles=Enumerable.Range(0,points.Length).ToArray();mesh.RecalculateNormals();mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);
 foreach(var col in root.GetComponentsInChildren<MeshCollider>())if(col.sharedMesh==mesh){col.sharedMesh=null;col.sharedMesh=mesh;}
 EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
}
static void AddRill(Transform parent,AudioClip clip,float volume){var audio=parent.gameObject.AddComponent<AudioSource>();audio.clip=clip;audio.loop=true;audio.playOnAwake=true;audio.spatialBlend=1;audio.volume=volume;audio.rolloffMode=AudioRolloffMode.Linear;audio.minDistance=1;audio.maxDistance=10;audio.dopplerLevel=0;}
public static void ClearFountainArrival(){var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var r=GameObject.Find(RootName).transform;for(int i=0;i<3;i++)r.Find("Fountain broken stone crown "+i).position=s.fountainGoal.position+new Vector3(-3,2.5f+Mathf.Abs(i-1)*1.2f,(i-1)*2.1f);EditorSceneManager.SaveScene(scene);}
}}
