using System;using System.IO;using System.Collections.Generic;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor {
public static class Frozone03Environment {
const string Folder="Assets/Prototype/Frozone03";
static Transform root,frame;static Material rock;static int meshId;
public static void Apply(){
var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();frame=s.tutorial.tutorialSpace;root=GameObject.Find(Guided02Environment.Root).transform;
Directory.CreateDirectory("Builds/Frozone03");
var removed=new List<string>();foreach(var t in root.GetComponentsInChildren<Transform>(true)){if(t==root)continue;removed.Add(GlobalObjectId.GetGlobalObjectIdSlow(t.gameObject).targetObjectId.ToString());foreach(var c in t.GetComponents<Component>())removed.Add(GlobalObjectId.GetGlobalObjectIdSlow(c).targetObjectId.ToString());}
File.WriteAllLines("Builds/Frozone03/removed.txt",removed);
var sources=new List<WaterSource>(s.bending.additionalSources);sources.RemoveAll(x=>x!=null&&x.transform.IsChildOf(root));
while(root.childCount>0)UnityEngine.Object.DestroyImmediate(root.GetChild(0).gameObject);
if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","Frozone03");
rock=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");
Box("Natural stone closing former ascent shortcut",new Vector3(11.25f,5,15.4f),new Vector3(.5f,5,4.8f));
Disk("Broad safe recovery bedrock",new Vector3(15,.35f,38),new Vector3(29,.3f,29));
Disk("High vaulted rock ceiling",new Vector3(15,21,38),new Vector3(29,.4f,29));
Rock("Central natural spire - no direct crossing",new Vector3(15,.65f,38),new Vector3(8.8f,18.3f,8.8f),23,true);
for(int i=0;i<32;i++){if(i==16||i==18||i==19||i==20)continue;float a=i*Mathf.PI*2/32;Rock("Circular chamber wall "+i,new Vector3(15+Mathf.Sin(a)*14,.3f,38+Mathf.Cos(a)*14),new Vector3(3.4f,20.8f,1.8f),i*11.25f,false);}
Shell();
Box("Entrance broad takeoff ledge",new Vector3(15,1.6f,26),new Vector3(5,2.1f,9));
Corridor("Join preserved ascent to new chamber",new Vector3(15,3.6f,17.4f),new Vector3(15,2.65f,23),2.8f);
Box("Elevated generous destination",new Vector3(7,10.6f,35.8f),new Vector3(7,1,3.4f));
Ramp("Broad sloping arrival apron",new Vector3(7,10,43),new Vector3(7,11.1f,37.4f),7);
Ramp("Recovery slope - walk back to entrance",new Vector3(4,.65f,28),new Vector3(12.8f,2.65f,27),3);
Corridor("Return passage to original mouth",new Vector3(7,11.1f,35),new Vector3(7,3.8f,18.3f),4);
Corridor("Reconnect before existing gourd",new Vector3(7,3.8f,18.3f),new Vector3(8,3.25f,14.4f),2.6f);
var go=UnityEngine.Object.Instantiate(s.tutorial.puddle.gameObject,root);go.name="Replenishing spire puddle - retry here";go.transform.localPosition=new Vector3(15,2.71f,27);go.transform.localRotation=Quaternion.identity;go.transform.localScale=Vector3.one*1.35f;
var source=go.GetComponent<WaterSource>();source.limitDraws=false;source.ResetDraws();sources.Add(source);s.bending.additionalSources=sources.ToArray();
var template=GameObject.Find("Cheap spirit-water trickle - no gameplay droplets").GetComponent<ParticleSystem>();
var leak=UnityEngine.Object.Instantiate(template.gameObject,root);leak.name="Ceiling leak over replenishing spire puddle";leak.transform.localPosition=new Vector3(15,20.6f,27);
var ps=leak.GetComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.maxParticles=32;main.startLifetime=Mathf.Sqrt(2*(20.6f-2.71f)/Mathf.Max(.01f,Physics.gravity.magnitude*main.gravityModifier.constant));
var pr=ps.GetComponent<ParticleSystemRenderer>();pr.renderMode=ParticleSystemRenderMode.Mesh;pr.mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Narrative01Builder.Folder+"/SpiritLowPoly.asset");
var ch=root.GetComponent<GuidedTraversalChamber>();ch.entranceAttention=Marker("Spirit invites at chamber entrance",new Vector3(15,4.2f,29));ch.departure=Marker("Spirit passes above east side",new Vector3(25,6,30));ch.destination=Marker("Spirit waits above elevated destination",new Vector3(7,12.5f,36));
ch.flightWaypoints=new[]{Marker("Spirit east arc",new Vector3(25,8,40)),Marker("Spirit north arc",new Vector3(18,11,48)),Marker("Spirit west arc",new Vector3(7,12.5f,45))};
ch.invitationArea=new Bounds(new Vector3(15,4.5f,25),new Vector3(5,5,6));ch.arrivalArea=new Bounds(new Vector3(7,12,38),new Vector3(7,4,8));
Fill(new Vector3(15,15,29),25,2);Fill(new Vector3(22,14,43),22,1.8f);Fill(new Vector3(5,16,40),22,1.8f);
EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
File.WriteAllText("Builds/Frozone03/changed.txt",GlobalObjectId.GetGlobalObjectIdSlow(root).targetObjectId+"\n"+GlobalObjectId.GetGlobalObjectIdSlow(ch).targetObjectId+"\n"+GlobalObjectId.GetGlobalObjectIdSlow(s.bending).targetObjectId);
}
static void Shell(){var v=new List<Vector3>();var uv=new List<Vector2>();var ix=new List<int>();for(int i=0;i<64;i++){if(i==31||i==32||(i>=36&&i<=40))continue;int n=v.Count;for(int j=0;j<2;j++){float a=(i+j)*Mathf.PI*2/64;foreach(float y in new[]{.2f,20.8f}){v.Add(new Vector3(15+Mathf.Sin(a)*14.4f,y,38+Mathf.Cos(a)*14.4f));uv.Add(new Vector2(i+j,y*.5f));}}ix.AddRange(new[]{n,n+1,n+2,n+1,n+3,n+2});}var m=new Mesh();m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(ix,0);m.RecalculateNormals();AssetDatabase.CreateAsset(m,Folder+"/Shell.asset");var t=Marker("Continuous chamber backing",Vector3.zero);t.gameObject.AddComponent<MeshFilter>().sharedMesh=m;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=rock;t.gameObject.AddComponent<MeshCollider>().sharedMesh=m;}
  static Transform Marker(string name,Vector3 at){var t=new GameObject(name).transform;t.SetParent(root,false);t.localPosition=at;return t;}
  static void Fill(Vector3 at,float range,float intensity){var l=Marker("Shadowless chamber fill",at).gameObject.AddComponent<Light>();l.type=LightType.Point;l.range=range;l.intensity=intensity;l.color=new Color(.65f,.8f,1);l.shadows=LightShadows.None;}
  static Transform Box(string name,Vector3 at,Vector3 size){var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name=name;go.transform.SetParent(root,false);go.transform.localPosition=at;go.transform.localScale=size;go.GetComponent<Renderer>().sharedMaterial=rock;go.isStatic=true;return go.transform;}
  static void Disk(string name,Vector3 at,Vector3 scale){var go=GameObject.CreatePrimitive(PrimitiveType.Cylinder);go.name=name;go.transform.SetParent(root,false);go.transform.localPosition=at;go.transform.localScale=scale;UnityEngine.Object.DestroyImmediate(go.GetComponent<Collider>());go.AddComponent<MeshCollider>().sharedMesh=go.GetComponent<MeshFilter>().sharedMesh;go.GetComponent<Renderer>().sharedMaterial=rock;go.isStatic=true;}
  static Transform Rock(string name,Vector3 bottom,Vector3 size,float yaw,bool exact)
  {
   var mesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Prototype/Valley/BlockoutRock.asset");var go=new GameObject(name);go.transform.SetParent(root,false);var b=mesh.bounds;var scale=new Vector3(size.x/b.size.x,size.y/b.size.y,size.z/b.size.z);go.transform.localRotation=Quaternion.Euler(0,yaw,0);go.transform.localScale=scale;go.transform.localPosition=bottom+Vector3.up*size.y*.5f-go.transform.localRotation*Vector3.Scale(b.center,scale);
   go.AddComponent<MeshFilter>().sharedMesh=mesh;go.AddComponent<MeshRenderer>().sharedMaterial=rock;
   if(exact)go.AddComponent<MeshCollider>().sharedMesh=mesh;else {var c=go.AddComponent<BoxCollider>();c.center=b.center;c.size=b.size;}
   go.isStatic=true;return go.transform;
  }
  static void Ramp(string name,Vector3 a,Vector3 b,float width)
  {
   var delta=b-a;var side=Vector3.Cross(Vector3.up,delta).normalized*width*.5f;
   var mesh=new Mesh{name=name};mesh.vertices=new[]{a-side,a+side,b-side,b+side};mesh.triangles=new[]{0,2,1,1,2,3};mesh.uv=new[]{Vector2.zero,Vector2.right,Vector2.up,Vector2.one};mesh.RecalculateNormals();mesh.RecalculateBounds();
   AssetDatabase.CreateAsset(mesh,Folder+"/Ramp"+(meshId++)+".asset");var t=Marker(name,Vector3.zero);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=rock;t.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;t.gameObject.isStatic=true;
  }
  static void Corridor(string name,Vector3 a,Vector3 b,float width)
  {
   Ramp(name+" floor",a,b,width);var direction=Vector3.ProjectOnPlane(b-a,Vector3.up).normalized;var side=Vector3.Cross(Vector3.up,direction);
   for(int i=-1;i<=1;i+=2){var t=Box(name+" rock side",(a+b)*.5f+side*(width*.5f+.25f)*i+Vector3.up*1.6f,new Vector3(.5f,3.7f,Mathf.Max(.5f,(b-a).magnitude-width-1)));t.localRotation=Quaternion.LookRotation(direction);}
   var roof=Box(name+" roof",(a+b)*.5f+Vector3.up*3.35f,new Vector3(width+1,.5f,(b-a).magnitude+1));roof.localRotation=Quaternion.LookRotation((b-a).normalized);
  }
}}