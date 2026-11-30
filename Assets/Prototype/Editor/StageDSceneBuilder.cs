using System;using System.Collections.Generic;using System.IO;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.Rendering;
namespace Aquarius.Prototype.Editor
{
 public static class StageDSceneBuilder
 {
  public const string Root="Narrative Stage D - Creating your own path",Folder="Assets/Prototype/NarrativeStageD";
  static Material Rock=>AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseRockDetail.mat");
  static Material Dirt=>AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Valley/Readability02/CourseWoodDetail.mat");
  [MenuItem("Aquarius/Narrative Stage D/Open Complete Cavern")]
  public static void Open(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Selection.activeGameObject=GameObject.Find(Root);SceneView.lastActiveSceneView?.FrameSelected();}
  public static void InstallParkour()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);if(GameObject.Find(Root)!=null)throw new Exception("Stage D already installed");if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","NarrativeStageD");
   var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var frame=story.tutorial.tutorialSpace;var root=Group(null,Root);root.SetPositionAndRotation(frame.position,frame.rotation);var parkour=Group(root,"Elevated winding parkour");
   var old=GameObject.Find(Narrative02ParkourBuilder.Root).transform;foreach(var light in old.GetComponentsInChildren<Light>(true))light.gameObject.SetActive(false);
   foreach(var f in old.GetComponentsInChildren<MeshFilter>(true))if(!f.name.StartsWith("Natural edge outcrop")&&f.name!="Natural descending join to existing cave")f.gameObject.SetActive(false);
   GameObject.Find("Continuous visible bedrock foundation").SetActive(false);
   Solid(parkour,"Broad continuous recovery bedrock",-12.5f,12.5f,-70,-34,-1.8f,-1.2f,Dirt);
   Solid(parkour,"Awakening elevated platform A",.5f,5.5f,-68,-60.5f,-1.4f,2,Rock);
   Solid(parkour,"Forward jump landing B",.5f,5.5f,-58.2f,-52.5f,-1.4f,2,Rock);
   Solid(parkour,"Left turn landing and sprint runway C",-6.5f,-1.5f,-57.5f,-51,-1.4f,2,Rock);
   Solid(parkour,"Long jump higher ledge D",-6.5f,-1.5f,-47f,-41,-1.4f,2.8f,Rock);
   Solid(parkour,"High rock sill - no recovery-floor bypass",-12,12,-41,-39.5f,-1.4f,2.8f,Rock);
   Ramp(parkour,"Retry slope A",new Vector3(9.5f,-1.2f,-64),new Vector3(5.5f,2,-64),2.2f);
   Ramp(parkour,"Retry slope B",new Vector3(9.5f,-1.2f,-54.5f),new Vector3(5.5f,2,-54.5f),2.2f);
   Ramp(parkour,"Retry slope C",new Vector3(-10.5f,-1.2f,-54),new Vector3(-6.5f,2,-54),2.2f);
   Ramp(parkour,"Turning descent to rescue passage",new Vector3(-4,2.8f,-39.5f),new Vector3(0,1.75f,-36.7f),3);
   Ramp(parkour,"Flat portal approach",new Vector3(0,1.75f,-36.7f),new Vector3(0,1.75f,-34.4f),3);
   var shell=ParkourShell();Piece(parkour,"Spacious varied cave shell",shell,Rock,"ParkourShell");
   var fallen=GameObject.Find("Fallen stone - jump");if(fallen!=null)fallen.SetActive(false);
   Ramp(parkour,"Gentle approach to preserved rescue shelf",new Vector3(0,0,-18),new Vector3(0,1.55f,-12.4f),3);
   story.player.transform.position=frame.TransformPoint(new Vector3(3,2.08f,-65.5f));story.player.transform.rotation=frame.rotation;
   foreach(var marker in frame.GetComponentsInChildren<Transform>(true))if(marker.name.StartsWith("Spawn marker"))marker.position=story.player.transform.position;
   var guidance=story.player.gameObject.AddComponent<WindingParkourGuidance>();guidance.player=story.player;guidance.space=frame;story.tutorial.windingParkour=guidance;
   var sharing=story.player.gameObject.AddComponent<SpiritPowerSharing>();sharing.motes=new Transform[3];story.powerSharing=sharing;
   for(int i=0;i<3;i++){var mote=Group(root,"Shared-power mote "+i);mote.localScale=Vector3.one*.065f;mote.gameObject.AddComponent<MeshFilter>().sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>(Narrative01Builder.Folder+"/SpiritLowPoly.asset");var renderer=mote.gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>(Narrative01Builder.Folder+"/M_SpiritWater_NarrativeOnly.mat");renderer.shadowCastingMode=ShadowCastingMode.Off;sharing.motes[i]=mote;mote.gameObject.SetActive(false);}
   Fill(parkour,new Vector3(3,6,-64),18,1.7f);Fill(parkour,new Vector3(-4,6,-52),18,1.6f);Fill(parkour,new Vector3(-3,6,-42),13,1.2f);
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  }
  public static void InstallApplication()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var root=GameObject.Find(Root).transform;if(root.Find("Waterbending application")!=null)throw new Exception("Application already installed");
   var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var frame=story.tutorial.tutorialSpace;var area=Group(root,"Waterbending application");
   var opening=new Bounds(new Vector3(9.65f,.45f,-.5f),new Vector3(8.7f,7.9f,12)); // x5.3..14, y-3.5..4.4, z-6.5..5.5
   ClipObject("Continuous faceted cavern",opening,frame,"InteriorShellOpening");ClipObject("Exterior faceted shell - decorative, shadows off",opening,frame,"ExteriorShellOpening");
   // Preserve the original cliff boundary everywhere except the new physical passage.
   foreach(var collider in UnityEngine.Object.FindObjectsByType<BoxCollider>(FindObjectsSortMode.None))if(collider.name=="Southern cliff join"&&collider.bounds.center.x>0)
   {var b=collider.bounds;var min=frame.InverseTransformPoint(b.min);var max=frame.InverseTransformPoint(b.max);collider.enabled=false;DifferenceBoxes(area,min,max,opening);break;}
   var terrain=GameObject.Find("Valley floor and continuous cliff rim - 116 x 116 m mesh");
   if(terrain!=null){var filter=terrain.GetComponent<MeshFilter>();Mesh original=filter.sharedMesh,clipped=CaveOpeningClipper.Subtract(original,filter.transform,frame,new Bounds(new Vector3(17.65f,2.65f,-.5f),new Vector3(24.7f,11.7f,12)));var second=CaveOpeningClipper.Subtract(clipped,filter.transform,frame,new Bounds(new Vector3(22.25f,3.25f,13),new Vector3(21.5f,12.5f,15)));UnityEngine.Object.DestroyImmediate(clipped);clipped=second;AssetDatabase.CreateAsset(clipped,Folder+"/TerrainBuriedCaveOpening.asset");filter.sharedMesh=clipped;terrain.GetComponent<MeshCollider>().sharedMesh=clipped;}
   Solid(area,"Room1 continuous catch floor",5.3f,30,-6.5f,5.5f,-3.6f,-3,Dirt);
   Solid(area,"Room2 continuous catch floor",21,33,5.5f,20.5f,-3.6f,-3,Dirt);
   Solid(area,"Ascent continuous catch floor",11.5f,21,13,20.5f,-3.6f,-3,Dirt);
   Solid(area,"Crossing1 takeoff -7m to far bank",5.3f,14,0,5.5f,-3.3f,.025f,Rock);
   Solid(area,"Crossing1 island and crossing2 takeoff",21,30,-6.5f,5.5f,-3.3f,.3f,Rock);
   Solid(area,"Crossing2 destination - turned7.5m gap",21,26,13,19,-3.3f,.8f,Rock);
   Solid(area,"Final ascending crown -2.8m gain",12,18,14,19,-3.3f,3.6f,Rock);
   Ramp(area,"Crossing1 return slope",new Vector3(11,-3,-6),new Vector3(11,.025f,0),2.5f);
   Ramp(area,"Crossing2 side return slope",new Vector3(29,-3,11.5f),new Vector3(29,.3f,5.5f),2.2f);
   // Side passage below route height: recovery access without a walkable bypass bridge.
   Solid(area,"Recovery lane divider south",27,27.7f,5.5f,11.2f,-3.3f,5,Rock);
   Solid(area,"Recovery lane divider north",27,27.7f,13,20.5f,-3.3f,5,Rock);
   Solid(area,"Recovery underpass crown",27,27.7f,11.2f,13,-.7f,5,Rock);
   // Closed shells meet at actual openings, not invisible trigger gates.
   Solid(area,"Room1 south wall",5.3f,30,-7,-6.5f,-3.4f,10,Rock);
   Solid(area,"Room1 north west wall",5.3f,21,5.5f,6,-3.4f,10,Rock);
   Solid(area,"Room1 east wall",30,30.5f,-6.5f,5.5f,-3.4f,10,Rock);
   Solid(area,"Room1 roof",5.3f,30,-6.5f,5.5f,8.5f,10,Rock);
   Solid(area,"Low stone throat over new entrance",5.3f,14,-6.5f,5.5f,4.4f,8.5f,Rock);
   Solid(area,"Room2 east wall",33,33.5f,5.5f,20.5f,-3.4f,11,Rock);
   Solid(area,"Room2 north wall",11.5f,33,20.5f,21,-3.4f,11,Rock);
   Solid(area,"Room2 west wall below ascent opening",20.5f,21,5.5f,13,-3.4f,11,Rock);
   Solid(area,"Room2 roof",11.5f,33,5.5f,20.5f,9.5f,11,Rock);
   Solid(area,"Ascent south wall",11.5f,21,12.5f,13,-3.4f,11,Rock);
   Solid(area,"Ascent west boundary",11,11.5f,13,20.5f,-3.4f,11,Rock);
   // Old direct exit is physically sealed; the new route rejoins its preserved reveal from outside.
   Solid(area,"Closed former practice exit",-2.2f,2.2f,5.8f,7.2f,2.8f,6.8f,Rock);
   Ramp(area,"Cavern mouth return walk",new Vector3(15,3.6f,17),new Vector3(0,2.8f,10.5f),3.5f);
   Corridor(area,new Vector3(14,3.6f,17),new Vector3(6,3.1f,13.27f),3.7f,3.2f);
   // Cut a real opening from ascent into the descending exit corridor.
   var west=area.Find("Ascent west boundary");if(west!=null){var cut=new Bounds(new Vector3(11.25f,5,15.4f),new Vector3(1.2f,5,4.8f));var mesh=CaveOpeningClipper.Subtract(west.GetComponent<MeshFilter>().sharedMesh,west,frame,cut);AssetDatabase.CreateAsset(mesh,Folder+"/AscentExitAperture.asset");west.GetComponent<MeshFilter>().sharedMesh=mesh;west.GetComponent<MeshCollider>().sharedMesh=mesh;}
   var sources=new List<WaterSource>(story.bending.additionalSources);foreach(var point in new[]{new Vector3(11,.06f,2.5f),new Vector3(24,.335f,2.5f),new Vector3(23.5f,.835f,16)}){var clone=UnityEngine.Object.Instantiate(story.tutorial.puddle.gameObject,area);clone.name="Traversal endless water "+sources.Count;clone.transform.localPosition=point;clone.transform.localRotation=Quaternion.identity;var supply=clone.GetComponent<WaterSource>();supply.infiniteSupply=true;supply.ResetDraws();sources.Add(supply);}story.bending.additionalSources=sources.ToArray();
   var traversal=story.player.gameObject.AddComponent<WaterbendingTraversal>();traversal.player=story.player;traversal.story=story;traversal.education=story.education;traversal.space=frame;traversal.companionPoints=new Transform[5];
   var points=new[]{new Vector3(11,1.5f,2),new Vector3(24,1.7f,2),new Vector3(23.5f,2.1f,16),new Vector3(15,5,17),new Vector3(1,4.2f,11)};
   for(int i=0;i<points.Length;i++){var marker=Group(area,"Traversal companion point "+i);marker.localPosition=points[i];traversal.companionPoints[i]=marker;}
   story.education.continuationAttention=traversal.companionPoints[0];story.tutorial.traversal=traversal;
   Fill(area,new Vector3(12,5,2),15,1.6f);Fill(area,new Vector3(24,5,3),14,1.5f);Fill(area,new Vector3(24,6,15),14,1.5f);Fill(area,new Vector3(14,6,17),10,1.1f);
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  }
  static bool JoinedSurface(string name){name=name.ToLowerInvariant();return name.Contains("wall")||name.Contains("roof")||name.Contains("throat")||name.Contains("floor")||name.Contains("bedrock")||name.Contains("boundary")||name.Contains("divider")||name.Contains("underpass")||name.Contains("sill")||name.Contains("closed former");}
  public static void RefineGeometry()
  {
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var root=GameObject.Find(Root).transform;
   foreach(var filter in root.GetComponentsInChildren<MeshFilter>(true))
   {
    var mesh=filter.sharedMesh;if(mesh==null||!AssetDatabase.GetAssetPath(mesh).StartsWith(Folder)||filter.name=="Ascent west boundary")continue;
    var vertices=mesh.vertices;var uv=new Vector2[vertices.Length];var triangles=mesh.triangles;
    // Original prisms have 84 flat-shaded vertices. Enlarge rock corners, close joined-wall corners.
    if(vertices.Length==84){var b=mesh.bounds;float old=Mathf.Min(.25f,Mathf.Min(b.size.x,b.size.z)*.15f);float bevel=JoinedSurface(filter.name)?0:Mathf.Min(1,Mathf.Min(b.size.x,b.size.z)*.2f);for(int i=0;i<vertices.Length;i++){var v=vertices[i];if(Mathf.Abs(v.x-(b.min.x+old))<.002f)v.x=b.min.x+bevel;else if(Mathf.Abs(v.x-(b.max.x-old))<.002f)v.x=b.max.x-bevel;if(Mathf.Abs(v.z-(b.min.z+old))<.002f)v.z=b.min.z+bevel;else if(Mathf.Abs(v.z-(b.max.z-old))<.002f)v.z=b.max.z-bevel;vertices[i]=v;}mesh.vertices=vertices;mesh.RecalculateNormals();}
    var normals=mesh.normals;for(int i=0;i<vertices.Length;i++){var p=vertices[i];var n=normals[i];uv[i]=Mathf.Abs(n.y)>.65f?new Vector2(p.x,p.z):Mathf.Abs(n.x)>Mathf.Abs(n.z)?new Vector2(p.z,p.y):new Vector2(p.x,p.y);}mesh.uv=uv;mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);var collider=filter.GetComponent<MeshCollider>();if(collider!=null){collider.sharedMesh=null;collider.sharedMesh=mesh;}
   }
   var shared=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Prototype/Valley/BlockoutRock.asset");
   if(root.Find("Crag at cavern edge")==null)foreach(var at in new[]{new Vector3(-10,-.8f,-65),new Vector3(10,-.8f,-58),new Vector3(-10,-.8f,-48),new Vector3(10,-.8f,-43),new Vector3(30,-2.8f,-5),new Vector3(32,-2.8f,18)}){var go=Group(root,"Crag at cavern edge");go.localPosition=at;go.localRotation=Quaternion.Euler(0,at.z*17,0);go.localScale=new Vector3(2,4,2.5f);go.gameObject.isStatic=true;go.gameObject.AddComponent<MeshFilter>().sharedMesh=shared;var r=go.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=Rock;r.shadowCastingMode=ShadowCastingMode.Off;go.gameObject.AddComponent<MeshCollider>().sharedMesh=shared;}
   var application=root.Find("Waterbending application");if(application!=null){if(application.Find("Room1 lower west retaining wall")==null)Solid(application,"Room1 lower west retaining wall",4.8f,5.3f,-6.5f,5.5f,-3.4f,0,Rock);if(application.Find("Room2 south outer wall")==null)Solid(application,"Room2 south outer wall",30,33.5f,5,5.5f,-3.4f,11,Rock);var corridor=application.Find("Descending natural exit corridor");if(corridor!=null)UnityEngine.Object.DestroyImmediate(corridor.gameObject);Corridor(application,new Vector3(14,3.6f,17),new Vector3(6,3.1f,13.27f),3.7f,3.2f);}
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  }
  static Transform Group(Transform parent,string name){var t=new GameObject(name).transform;if(parent!=null)t.SetParent(parent,false);return t;}
  static void Fill(Transform root,Vector3 point,float range,float intensity){var t=Group(root,"Shadowless cave fill");t.localPosition=point;var l=t.gameObject.AddComponent<Light>();l.type=LightType.Point;l.range=range;l.intensity=intensity;l.shadows=LightShadows.None;l.color=new Color(.65f,.78f,.9f);}
  public static void Solid(Transform parent,string name,float x0,float x1,float z0,float z1,float bottom,float top,Material material)
  {
   float bevel=JoinedSurface(name)?0:Mathf.Min(1,Mathf.Min(x1-x0,z1-z0)*.2f);var poly=new[]{new Vector2(x0+bevel,z0),new Vector2(x1-bevel,z0),new Vector2(x1,z0+bevel),new Vector2(x1,z1-bevel),new Vector2(x1-bevel,z1),new Vector2(x0+bevel,z1),new Vector2(x0,z1-bevel),new Vector2(x0,z0+bevel)};var v=new List<Vector3>();foreach(var p in poly)v.Add(new Vector3(p.x,bottom,p.y));foreach(var p in poly)v.Add(new Vector3(p.x,top,p.y));var tri=new List<int>();for(int i=0;i<8;i++){int j=(i+1)%8;tri.AddRange(new[]{i,i+8,j,j,i+8,j+8});}for(int i=1;i<7;i++)tri.AddRange(new[]{0,i,i+1,8,8+i+1,8+i});Piece(parent,name,Mesh(v,tri,name),material,name);
  }
  public static void Ramp(Transform parent,string name,Vector3 from,Vector3 to,float width)
  {var delta=to-from;var side=new Vector3(delta.z,0,-delta.x).normalized*width*.5f;var v=new List<Vector3>{from-side,from+side,to-side,to+side};var tri=new List<int>{0,2,1,1,2,3};if(Vector3.Cross(v[2]-v[0],v[1]-v[0]).y<0)tri=new List<int>{0,1,2,1,3,2};Piece(parent,name,Mesh(v,tri,name),Rock,name);}
  static void Corridor(Transform root,Vector3 from,Vector3 to,float width,float height)
  {var along=(to-from).normalized;var side=new Vector3(along.z,0,-along.x).normalized;float length=Vector3.Distance(from,to);var group=Group(root,"Descending natural exit corridor");group.localPosition=(from+to)*.5f;group.localRotation=Quaternion.LookRotation(new Vector3(along.x,0,along.z));float slope=(to.y-from.y)/Mathf.Max(.1f,Vector3.ProjectOnPlane(to-from,Vector3.up).magnitude);for(int sign=-1;sign<=1;sign+=2){var wall=Group(group,"Corridor side "+sign);wall.localPosition=new Vector3(sign*(width*.5f+.2f),height*.5f,0);var go=GameObject.CreatePrimitive(PrimitiveType.Cube);go.name="Solid sloping corridor side";go.transform.SetParent(wall,false);go.transform.localScale=new Vector3(.4f,height+1,length);go.transform.localRotation=Quaternion.Euler(-Mathf.Atan(slope)*Mathf.Rad2Deg,0,0);go.GetComponent<Renderer>().sharedMaterial=Rock;go.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;}var roof=GameObject.CreatePrimitive(PrimitiveType.Cube);roof.name="Corridor low rock roof";roof.transform.SetParent(group,false);roof.transform.localPosition=Vector3.up*height;roof.transform.localScale=new Vector3(width+.8f,.6f,length);roof.transform.localRotation=Quaternion.Euler(-Mathf.Atan(slope)*Mathf.Rad2Deg,0,0);roof.GetComponent<Renderer>().sharedMaterial=Rock;roof.GetComponent<Renderer>().shadowCastingMode=ShadowCastingMode.Off;}
  static Mesh Mesh(List<Vector3> v,List<int> indices,string name){var p=new Vector3[indices.Count];var uv=new Vector2[indices.Count];var t=new int[indices.Count];for(int i=0;i<t.Length;i++){p[i]=v[indices[i]];var normal=Vector3.Cross(v[indices[i/3*3+1]]-v[indices[i/3*3]],v[indices[i/3*3+2]]-v[indices[i/3*3]]).normalized;uv[i]=Mathf.Abs(normal.y)>.65f?new Vector2(p[i].x,p[i].z):Mathf.Abs(normal.x)>Mathf.Abs(normal.z)?new Vector2(p[i].z,p[i].y):new Vector2(p[i].x,p[i].y);t[i]=i;}var m=new Mesh{name=name};m.vertices=p;m.uv=uv;m.triangles=t;m.RecalculateNormals();m.RecalculateBounds();return m;}
  static void Piece(Transform parent,string name,Mesh mesh,Material mat,string asset){string safe=System.Text.RegularExpressions.Regex.Replace(asset,"[^A-Za-z0-9_]","_");AssetDatabase.CreateAsset(mesh,Folder+"/"+safe+".asset");var t=Group(parent,name);t.gameObject.isStatic=true;t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=t.gameObject.AddComponent<MeshRenderer>();renderer.sharedMaterial=mat;renderer.shadowCastingMode=ShadowCastingMode.Off;t.gameObject.AddComponent<MeshCollider>().sharedMesh=mesh;}
  static Mesh ParkourShell(){var v=new List<Vector3>();var tri=new List<int>();float[] zs={-70,-66,-60,-55,-50,-46,-41,-37,-34};for(int i=0;i<zs.Length;i++){float w=i<7?11.8f+.4f*Mathf.Sin(i):i==7?8:4.5f,h=i<7?10+.7f*Mathf.Cos(i):i==7?7:5.2f;v.AddRange(new[]{new Vector3(-w,-1.8f,zs[i]),new Vector3(-w,3,zs[i]),new Vector3(-w*.8f,h*.9f,zs[i]),new Vector3(0,h,zs[i]),new Vector3(w*.8f,h*.9f,zs[i]),new Vector3(w,3,zs[i]),new Vector3(w,-1.8f,zs[i])});}for(int row=0;row<zs.Length-1;row++)for(int j=0;j<6;j++){int a=row*7+j,b=a+7;tri.AddRange(new[]{a,a+1,b,b,a+1,b+1});}v.AddRange(new[]{new Vector3(-13,-1.8f,-70),new Vector3(13,-1.8f,-70),new Vector3(-13,12,-70),new Vector3(13,12,-70)});int n=v.Count-4;tri.AddRange(new[]{n,n+1,n+2,n+1,n+3,n+2});return Mesh(v,tri,"Spacious winding cavern shell");}
  static void ClipObject(string name,Bounds opening,Transform frame,string asset){var go=GameObject.Find(name);if(go==null)throw new Exception("Missing aperture object "+name);var f=go.GetComponent<MeshFilter>();var mesh=CaveOpeningClipper.Subtract(f.sharedMesh,f.transform,frame,opening);AssetDatabase.CreateAsset(mesh,Folder+"/"+asset+".asset");f.sharedMesh=mesh;var c=go.GetComponent<MeshCollider>();if(c!=null)c.sharedMesh=mesh;}
  static void DifferenceBoxes(Transform parent,Vector3 min,Vector3 max,Bounds cut){var left=min;var right=max;for(int axis=0;axis<3;axis++){if(left[axis]<cut.min[axis]){var hi=right;hi[axis]=Mathf.Min(right[axis],cut.min[axis]);ColliderBox(parent,left,hi);left[axis]=hi[axis];}if(right[axis]>cut.max[axis]){var lo=left;lo[axis]=Mathf.Max(left[axis],cut.max[axis]);ColliderBox(parent,lo,right);right[axis]=lo[axis];}}}
  static void ColliderBox(Transform root,Vector3 min,Vector3 max){if((max-min).x<=0||(max-min).y<=0||(max-min).z<=0)return;var t=Group(root,"Retained buried cliff boundary");t.localPosition=(min+max)*.5f;t.gameObject.AddComponent<BoxCollider>().size=max-min;t.gameObject.isStatic=true;}
 }
}


