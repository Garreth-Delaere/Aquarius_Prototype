using System;using System.Collections.Generic;using System.IO;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
 public static class Narrative01Builder
 {
  public const string Folder="Assets/Prototype/Narrative01",Root="Narrative 01 - Awakening and rescue",Output="Builds/Narrative01Preview";
  [MenuItem("Aquarius/Narrative 01/Open Rescue Setup")]
  public static void Open(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Selection.activeGameObject=GameObject.Find(Root);SceneView.lastActiveSceneView?.FrameSelected();}
  public static void Install()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);if(UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>()!=null)return;
   var player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();var tutorial=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>();
   if(player==null||tutorial==null||GameObject.Find(NaturalCaveBuilder.RootName)==null)throw new Exception("Approved Valley cave/player missing");
   var root=new GameObject(Root);root.transform.SetPositionAndRotation(tutorial.tutorialSpace.position,tutorial.tutorialSpace.rotation);
   var rock=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");
   var spiritMaterial=Material("M_WeakenedSpirit","Universal Render Pipeline/Lit",new Color(.12f,.29f,.34f),true);
   var eyes=Material("M_SpiritEyes","Universal Render Pipeline/Unlit",new Color(.015f,.025f,.035f));
   var water=Material("M_SpiritWater_NarrativeOnly","Universal Render Pipeline/Unlit",new Color(.10f,.62f,.76f));
   var dark=Material("M_CeilingCrevice","Universal Render Pipeline/Unlit",new Color(.025f,.035f,.045f));
   var trickleMat=Material("M_SpiritTrickle","Universal Render Pipeline/Particles/Unlit",new Color(.3f,.8f,1));
   Mesh orb=Orb();AssetDatabase.CreateAsset(orb,Folder+"/SpiritLowPoly.asset");var disc=Disc();AssetDatabase.CreateAsset(disc,Folder+"/SpiritPoolDisc.asset");
   var route=Group(root.transform,"Rescue nook - additional natural ascent");
   Rock(route,"Low approach stone",new Vector3(-1.4f,1.55f,-11.4f),new Vector2(1.35f,1.1f),.4f,rock,"RescueApproach");
   Rock(route,"Upper refuge rock",new Vector3(-3.65f,1.5f,-10.4f),new Vector2(1.9f,1.7f),.9f,rock,"RescueRefuge");
   var home=Group(root.transform,"Spirit resting marker - reset destination");home.localPosition=new Vector3(-3.75f,2.67f,-10.4f);home.localRotation=Quaternion.Euler(0,0,70);
   var creature=Group(root.transform,"Weakened water spirit - rescue only");creature.SetPositionAndRotation(home.position,home.rotation);
   var surfaces=new List<Renderer>();
   foreach(var part in new[]{("Drooping body",Vector3.zero,new Vector3(.29f,.23f,.22f)),("Small head",new Vector3(0,.22f,-.02f),new Vector3(.24f,.23f,.2f)),("Left fin",new Vector3(-.27f,-.02f,0),new Vector3(.17f,.065f,.12f)),("Right fin",new Vector3(.27f,-.02f,0),new Vector3(.17f,.065f,.12f)),("Water tail",new Vector3(0,-.22f,.02f),new Vector3(.11f,.20f,.10f))})
    surfaces.Add(Visual(creature,part.Item1,part.Item2,part.Item3,orb,spiritMaterial).GetComponent<Renderer>());
   var eyeLeft=Visual(creature,"Closed left eye",new Vector3(-.085f,.25f,-.205f),new Vector3(.038f,.008f,.025f),orb,eyes);
   var eyeRight=Visual(creature,"Closed right eye",new Vector3(.085f,.25f,-.205f),new Vector3(.038f,.008f,.025f),orb,eyes);
   var pool=Group(root.transform,"Spirit-water pool - narrative only, not a WaterSource");pool.localPosition=new Vector3(-1.55f,1.575f,-9.75f);
   Visual(pool,"Small luminous spirit-water pool",Vector3.zero,new Vector3(.72f,1,.62f),disc,water);
   for(int i=0;i<9;i++){float angle=i*Mathf.PI*2/9;Visual(pool,"Low decorative rim stone",new Vector3(Mathf.Cos(angle)*.78f,-.015f,Mathf.Sin(angle)*.68f),new Vector3(.16f,.065f,.13f),orb,rock).localRotation=Quaternion.Euler(0,i*37,0);}
   var rest=Group(pool,"Rejuvenation placement marker");rest.localPosition=Vector3.up*.35f;
   var light=Group(pool,"Pool readability - one shadowless point").gameObject.AddComponent<Light>();light.transform.localPosition=new Vector3(0,1.2f,0);light.type=LightType.Point;light.color=new Color(.35f,.8f,1);light.intensity=1.3f;light.range=5;light.shadows=LightShadows.None;
   Physics.SyncTransforms();Vector3 ceiling=pool.position+Vector3.up*3.7f;
   if(Physics.Raycast(pool.position+Vector3.up*.25f,Vector3.up,out var roof,8,~0,QueryTriggerInteraction.Ignore))ceiling=roof.point-Vector3.up*.035f;
   var hole=Group(root.transform,"Ceiling crevice - placeholder opening");hole.position=ceiling;hole.rotation=Quaternion.Euler(180,0,0);
   Visual(hole,"Dark crevice attached beneath existing roof",Vector3.zero,new Vector3(.22f,1,.17f),disc,dark);
   var drip=Group(root.transform,"Cheap spirit-water trickle - no gameplay droplets");drip.position=ceiling-Vector3.up*.035f;drip.rotation=Quaternion.Euler(90,0,0);
   var ps=drip.gameObject.AddComponent<ParticleSystem>();ps.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);var main=ps.main;main.loop=true;main.playOnAwake=true;main.startSpeed=.05f;main.startLifetime=.92f;main.startSize=.035f;main.gravityModifier=.8f;main.maxParticles=16;main.simulationSpace=ParticleSystemSimulationSpace.World;main.startColor=new Color(.3f,.8f,1,.8f);
   var emission=ps.emission;emission.rateOverTime=8;var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Circle;shape.radius=.045f;
   var renderer=ps.GetComponent<ParticleSystemRenderer>();renderer.sharedMaterial=trickleMat;renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
   var story=player.gameObject.AddComponent<CavernRescueOnboarding>();story.player=player;story.bending=player.GetComponent<StreamManipulator>();story.look=player.GetComponent<FirstPersonLook>();story.cameraOwner=player.GetComponent<FirstPersonHeadBob>();story.tutorial=tutorial;
   story.spirit=creature;story.spiritHome=home;story.pondRestPoint=rest;story.spiritSurfaces=surfaces.ToArray();story.eyes=new[]{eyeLeft,eyeRight};
   story.shortCry=AssetDatabase.LoadAssetAtPath<AudioClip>(Folder+"/DistressShort.wav");story.longCry=AssetDatabase.LoadAssetAtPath<AudioClip>(Folder+"/DistressLong.wav");story.recoverySound=AssetDatabase.LoadAssetAtPath<AudioClip>(Folder+"/PartialRecovery.wav");story.cavernAmbience=AssetDatabase.LoadAssetAtPath<AudioClip>(Folder+"/CavernAmbience.wav");
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();Directory.CreateDirectory(Output);
   int triangles=0;foreach(var f in root.GetComponentsInChildren<MeshFilter>())triangles+=f.sharedMesh.triangles.Length/3;
   File.WriteAllText(Output+"/build.txt",$"Stage 1 only. Reused existing cavern, .6m jump, 1.55m climb and water-room route. Two added low-poly outcrops (1.95m and 2.40m top), spirit on upper refuge, narrative pool/trickle. New triangles={triangles}; new static colliders=2; lights=1 shadowless/range5; particle cap16/rate8; narrative component=1. Pool has no WaterSource or gameplay collision. Existing sandbox not changed.\n");
  }
  static Transform Group(Transform parent,string name){var obj=new GameObject(name);obj.transform.SetParent(parent,false);return obj.transform;}
  static Transform Visual(Transform parent,string name,Vector3 at,Vector3 scale,Mesh mesh,Material material){var t=Group(parent,name);t.localPosition=at;t.localScale=scale;t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=material;t.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;return t;}
  static Material Material(string name,string shader,Color color,bool glow=false){var path=Folder+"/"+name+".mat";var old=AssetDatabase.LoadAssetAtPath<Material>(path);if(old!=null)return old;var mat=new Material(Shader.Find(shader)){name=name,color=color};if(glow){mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",color*.08f);}AssetDatabase.CreateAsset(mat,path);return mat;}
  static Mesh Orb(){var v=new List<Vector3>();var tri=new List<int>();const int sides=8,rings=5;for(int y=0;y<rings;y++){float a=y*Mathf.PI/(rings-1);for(int x=0;x<sides;x++){float b=x*Mathf.PI*2/sides;v.Add(new Vector3(Mathf.Sin(a)*Mathf.Cos(b),Mathf.Cos(a),Mathf.Sin(a)*Mathf.Sin(b)));}}for(int y=0;y<rings-1;y++)for(int x=0;x<sides;x++){int a=y*sides+x,b=y*sides+(x+1)%sides;tri.AddRange(new[]{a,a+sides,b,b,a+sides,b+sides});}return Mesh(v,tri,"Shared 64-triangle spirit form",true);}
  static Mesh Disc(){var v=new List<Vector3>{Vector3.zero};for(int i=0;i<16;i++){float a=i*Mathf.PI*2/16;v.Add(new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)));}var t=new List<int>();for(int i=0;i<16;i++)t.AddRange(new[]{0,(i+1)%16+1,i+1});return Mesh(v,t,"Spirit pool disc");}
  static Mesh Mesh(List<Vector3> v,List<int> t,string name,bool reverse=false){if(reverse)for(int i=0;i<t.Count;i+=3){int temp=t[i+1];t[i+1]=t[i+2];t[i+2]=temp;}var mesh=new Mesh{name=name};mesh.SetVertices(v);var uv=new List<Vector2>();foreach(var point in v)uv.Add(new Vector2(point.x+point.z*.5f,point.y+point.z*.5f));mesh.SetUVs(0,uv);mesh.SetTriangles(t,0);mesh.RecalculateNormals();mesh.RecalculateBounds();return mesh;}
  static Mesh MakeRock(Vector2 size,float height,string name)
  {
   float[] uneven={1,.89f,1.08f,.94f,1.03f,.88f,.96f,1.06f};var v=new List<Vector3>();
   for(int layer=0;layer<2;layer++)for(int i=0;i<8;i++){float a=(i+.5f)*Mathf.PI/4;float spread=uneven[i]*(layer==0?1.12f:1);v.Add(new Vector3(Mathf.Cos(a)*size.x*.5f*spread+(layer==0?.04f:0),layer*height,Mathf.Sin(a)*size.y*.5f*spread));}
   var t=new List<int>();for(int i=0;i<8;i++){int j=(i+1)%8;t.AddRange(new[]{i,j,i+8,j,j+8,i+8});}for(int i=1;i<7;i++)t.AddRange(new[]{0,i+1,i,8,8+i,8+i+1});return Mesh(v,t,name,true);
  }
  static void Rock(Transform root,string name,Vector3 centre,Vector2 size,float height,Material material,string asset)
  {var mesh=MakeRock(size,height,name);AssetDatabase.CreateAsset(mesh,Folder+"/"+asset+".asset");var obj=Visual(root,name,centre,Vector3.one,mesh,material);obj.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;obj.gameObject.isStatic=true;}
  public static void RefreshGeneratedRockMeshes()
  {
   foreach(var item in new[]{("RescueApproach",new Vector2(1.35f,1.1f),.4f),("RescueRefuge",new Vector2(1.9f,1.7f),.9f)})
   {var existing=AssetDatabase.LoadAssetAtPath<Mesh>(Folder+"/"+item.Item1+".asset");var generated=MakeRock(item.Item2,item.Item3,item.Item1);existing.Clear();existing.vertices=generated.vertices;existing.triangles=generated.triangles;existing.uv=generated.uv;existing.RecalculateNormals();existing.RecalculateBounds();UnityEngine.Object.DestroyImmediate(generated);EditorUtility.SetDirty(existing);}
   AssetDatabase.SaveAssets();
  }
 }
}
