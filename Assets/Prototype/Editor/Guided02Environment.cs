using System;using System.IO;using System.Collections.Generic;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
 public static class Guided02Environment
 {
  public const string Root="Guided Traversal 02 - Spire chamber",Folder="Assets/Prototype/Guided02";
  static Transform root,frame;static Material rock;static int meshId;static readonly List<long> changed=new List<long>();
  static long Id(UnityEngine.Object o)=>GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId>long.MaxValue?0:(long)GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId;
  static void Track(UnityEngine.Object o){changed.Add(Id(o));}
  public static void Apply()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);if(GameObject.Find(Root)!=null)throw new Exception("Already installed");
   if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","Guided02");
   var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var input=story.bending;frame=story.tutorial.tutorialSpace;
   root=new GameObject(Root).transform;root.SetPositionAndRotation(frame.position,frame.rotation);
   rock=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");
   Cut("Room2 north wall",new Bounds(new Vector3(15,5.2f,20.75f),new Vector3(3.4f,5.6f,1.3f)),"EntranceAperture");
   Cut("Irregular stone throat - clear original walking route",new Bounds(new Vector3(8,4.8f,16.3f),new Vector3(3.4f,4,4.2f)),"ReturnAperture");
   Box("Natural stone closing former ascent shortcut",new Vector3(11.25f,5,15.4f),new Vector3(.5f,5,4.8f));
   Disk("Broad safe recovery bedrock",new Vector3(15,1.35f,28),new Vector3(13.6f,.3f,13.6f));
   Disk("High vaulted rock ceiling",new Vector3(15,11.6f,28),new Vector3(13,.5f,13));
   Rock("Central natural spire - no direct crossing",new Vector3(15,1.65f,28),new Vector3(6.8f,9.3f,6.8f),23,true);
   for(int i=0;i<16;i++)
   {
    float a=i*Mathf.PI*2/16;Vector3 at=new Vector3(15+Mathf.Sin(a)*6.05f,1.65f,28+Mathf.Cos(a)*6.05f);
    // Real south entrance and north exit apertures, rather than invisible barriers.
    if(i==4||i==8)continue;
    var t=Rock("Faceted circular chamber wall "+i,at,new Vector3(2.8f,10.2f,1.2f),i*22.5f,false);
   }
   BuildShell();
   Box("Entrance broad takeoff ledge",new Vector3(15,2.15f,23.5f),new Vector3(3,1,4.2f));
   Corridor("Join preserved ascent to new chamber",new Vector3(15,3.6f,17.4f),new Vector3(15,2.65f,23),2.8f);
   Box("Elevated destination ledge",new Vector3(20,3.075f,28.8f),new Vector3(2.6f,2.85f,3));
   // Outer recovery ramp, separated from the intended ice arc around the spire.
   Ramp("Recovery slope - walk back to entrance",new Vector3(11,1.65f,25.9f),new Vector3(14,2.65f,23),1.9f);
   Box("Recovery ramp lower approach",new Vector3(11,1.55f,26.2f),new Vector3(2,.2f,2));
   Corridor("Elevated east exit",new Vector3(19.5f,4.5f,28),new Vector3(23,4.5f,28),2.5f);
   Corridor("Around outer east wall",new Vector3(23,4.5f,28),new Vector3(23,4.7f,35.8f),2.5f);
   Box("East return corner",new Vector3(23,4.37f,28),new Vector3(2.5f,.26f,2.5f));
   Corridor("Return around chamber north",new Vector3(23,4.7f,35.8f),new Vector3(7,4.7f,35.8f),2.5f);
   Corridor("Return passage to original mouth",new Vector3(7,4.7f,35.8f),new Vector3(7,3.8f,18),2.5f);
   Corridor("Reconnect before existing gourd",new Vector3(7,3.8f,18.3f),new Vector3(8,3.25f,14.4f),2.6f);
   // Adjacent corridor junction pads remove tiny seam gaps without changing the route.
   Box("North return corner",new Vector3(23,4.57f,35.8f),new Vector3(2.5f,.26f,2.5f));
   Box("West return corner",new Vector3(7,4.57f,35.8f),new Vector3(2.5f,.26f,2.5f));
   var sources=new List<WaterSource>(input.additionalSources);
   var leakTemplate=GameObject.Find("Cheap spirit-water trickle - no gameplay droplets").GetComponent<ParticleSystem>();
   foreach(var at in new[]{new Vector3(15,2.71f,23),new Vector3(19.5f,1.71f,25.8f),new Vector3(10.3f,1.71f,28)})
   {
    var go=UnityEngine.Object.Instantiate(story.tutorial.puddle.gameObject,root);go.name="Finite chamber puddle - three draws";go.transform.localPosition=at;go.transform.localRotation=Quaternion.identity;go.transform.localScale=Vector3.one;
    var source=go.GetComponent<WaterSource>();source.limitDraws=true;source.drawLimit=3;source.ResetDraws();sources.Add(source);
    var leak=UnityEngine.Object.Instantiate(leakTemplate.gameObject,root);leak.name="Ceiling leak over "+go.name;leak.transform.localPosition=new Vector3(at.x,11.3f,at.z);
    var ps=leak.GetComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.maxParticles=16;
    var pr=ps.GetComponent<ParticleSystemRenderer>();pr.renderMode=ParticleSystemRenderMode.Mesh;pr.mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Narrative01Builder.Folder+"/SpiritLowPoly.asset");
    float gravity=Mathf.Max(.01f,Physics.gravity.magnitude*main.gravityModifier.constant);main.startLifetime=Mathf.Sqrt(2*(11.3f-at.y)/gravity);
   }
   input.additionalSources=sources.ToArray();input.guidedLookAhead=2.65f;Track(input);
   var feedback=input.gameObject.AddComponent<GuidedConstructionFeedback>();feedback.bending=input;feedback.moteSize=.065f;
   feedback.waterMaterial=AssetDatabase.LoadAssetAtPath<Material>(Narrative01Builder.Folder+"/M_SpiritTrickle.mat");
   feedback.iceMaterial=input.water.GetComponent<WaterIceSurface>().iceMaterial;feedback.moteMesh=AssetDatabase.LoadAssetAtPath<Mesh>(Narrative01Builder.Folder+"/SpiritLowPoly.asset");Track(input.gameObject);Track(feedback);
   var chamber=root.gameObject.AddComponent<GuidedTraversalChamber>();chamber.story=story;chamber.traversal=story.tutorial.traversal;chamber.space=frame;
   chamber.entranceAttention=Marker("Spirit invites at chamber entrance",new Vector3(15,4.2f,24));
   chamber.departure=Marker("Spirit passes east of spire",new Vector3(18.7f,5.8f,24.5f));
   chamber.destination=Marker("Spirit waits above elevated destination",new Vector3(20,5.9f,28));
   story.tutorial.traversal.guidedChamber=chamber;Track(story.tutorial.traversal);
   Fill(new Vector3(15,8,25),11,2);Fill(new Vector3(16,8,31),10,1.5f);Fill(new Vector3(8,7,28),12,1);
   EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Track(root);Track(root.gameObject);
   Directory.CreateDirectory("Builds/Guided02");File.WriteAllLines("Builds/Guided02/changed-records.txt",changed.ConvertAll(x=>x.ToString()));
   File.WriteAllText("Builds/Guided02/environment.txt","12.4m chamber, central6.8m spire, lower floor1.65; takeoff2.65 -> destination4.5 (~7.1m rising quarter curve). Three finite puddles, three160-unit draws each. Original exit/gourd retained. New effects24 motes, one front marker, reused crackle, no gameplay droplets.");
  }
  static void BuildShell()
  {
   // One cheap continuous backing surface closes sightlines between reused irregular wall rocks.
   float[] angles={0,22.5f,45,67.5f,77,103,112.5f,135,157.5f,165,195,202.5f,225,247.5f,270,292.5f,315,337.5f,360};
   var vertices=new List<Vector3>();var indices=new List<int>();var uv=new List<Vector2>();
   for(int i=0;i<angles.Length-1;i++)
   {
    if(angles[i]==77||angles[i]==165)continue;
    int n=vertices.Count;foreach(float a in new[]{angles[i],angles[i+1]})foreach(float y in new[]{1.3f,11.3f})
    {float r=a*Mathf.Deg2Rad;vertices.Add(new Vector3(15+Mathf.Sin(r)*6.45f,y,28+Mathf.Cos(r)*6.45f));uv.Add(new Vector2(a*.1f,y*.5f));}
    indices.AddRange(new[]{n,n+1,n+2,n+1,n+3,n+2});
   }
   var mesh=new Mesh{name="Continuous faceted chamber wall backing"};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,Folder+"/ChamberShell.asset");
   var t=Marker(mesh.name,Vector3.zero);t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=rock;t.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;t.gameObject.isStatic=true;
  }
  public static void SealShell()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();frame=s.tutorial.tutorialSpace;root=GameObject.Find(Root).transform;
   rock=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");BuildShell();var t=root.Find("Broad safe recovery bedrock");var size=t.localScale;size.x=size.z=13.6f;t.localScale=size;EditorSceneManager.SaveScene(scene);
  }
  public static void AddSandboxFeedback()
  {
   changed.Clear();var scene=EditorSceneManager.OpenScene("Assets/Scenes/PillarCourse.unity");var input=UnityEngine.Object.FindFirstObjectByType<StreamManipulator>();
   if(input.GetComponent<GuidedConstructionFeedback>()!=null)throw new Exception("Sandbox feedback already installed");
   var feedback=input.gameObject.AddComponent<GuidedConstructionFeedback>();feedback.bending=input;feedback.moteSize=.065f;
   feedback.waterMaterial=AssetDatabase.LoadAssetAtPath<Material>(Narrative01Builder.Folder+"/M_SpiritTrickle.mat");
   feedback.iceMaterial=input.water.GetComponent<WaterIceSurface>().iceMaterial;feedback.moteMesh=AssetDatabase.LoadAssetAtPath<Mesh>(Narrative01Builder.Folder+"/SpiritLowPoly.asset");input.guidedLookAhead=2.65f;
   EditorSceneManager.SaveScene(scene);Track(input.gameObject);Track(input);Track(feedback);
   File.WriteAllLines("Builds/Guided02/sandbox-changed.txt",changed.ConvertAll(x=>x.ToString()));
  }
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
   var roof=Box(name+" roof",(a+b)*.5f+Vector3.up*3.35f,new Vector3(width+1,.5f,(b-a).magnitude+1));roof.localRotation=Quaternion.LookRotation(direction);
  }
  static void Cut(string name,Bounds opening,string asset)
  {
   var go=GameObject.Find(name);if(go==null)throw new Exception("Missing "+name);var filter=go.GetComponent<MeshFilter>();var collider=go.GetComponent<MeshCollider>();var mesh=CaveOpeningClipper.Subtract(filter.sharedMesh,filter.transform,frame,opening);AssetDatabase.CreateAsset(mesh,Folder+"/"+asset+".asset");filter.sharedMesh=mesh;collider.sharedMesh=mesh;Track(filter);Track(collider);
  }
 }
}
