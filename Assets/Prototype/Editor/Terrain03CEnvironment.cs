using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor
{
 public static class Terrain03CEnvironment
 {
  static readonly HashSet<string> changed=new HashSet<string>();
  static readonly List<Vector3> trail=new List<Vector3>();
  static MeshCollider[] ground;
  static WaterSource[] water;
  static Terrain03CGuidanceProfile profile;
  static Transform root;
  static System.Random random;
  static float R(float lo,float hi)=>Mathf.Lerp(lo,hi,(float)random.NextDouble());
  static Vector2 P(float x,float z)=>new Vector2(x,z);
  static void Track(UnityEngine.Object o){changed.Add(unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId).ToString());EditorUtility.SetDirty(o);}
  public static void Apply()
  {
   Directory.CreateDirectory(Terrain03C.Output);var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();
   if(GameObject.Find(Terrain03C.RootName)!=null)throw new Exception("Terrain03C already authored; preserve human edits.");
   if(!AssetDatabase.IsValidFolder(Terrain03C.Folder))AssetDatabase.CreateFolder("Assets/Prototype","Terrain03C");
   changed.Clear();trail.Clear();random=new System.Random(230314);profile=ScriptableObject.CreateInstance<Terrain03CGuidanceProfile>();
   profile.sections=new[]{
    new Terrain03CGuidanceProfile.Section("Landing lake eastern bank",P(14,-8),P(14,0),P(14,9),P(12,18),P(15,23)),
    new Terrain03CGuidanceProfile.Section("Middle lake bank and stone gate",P(15,23),P(18,30),P(18,35.4f),P(20,41),P(22.1f,46.6f)),
    new Terrain03CGuidanceProfile.Section("Falls gathering clearing to dry gully",P(22.1f,46.6f),P(18,50),P(8,50),P(-1,53),P(-6,54)),
    new Terrain03CGuidanceProfile.Section("Gully landing to upper lake west bank",P(-6,67),P(1,69),P(1,77),P(-3,84),P(-3.5f,93.5f),P(-3.5f,96.5f),P(-1,99),P(2,99),P(4,97.5f),P(8,97.5f)),
    new Terrain03CGuidanceProfile.Section("Upper lake northern passage",P(8,97.5f),P(14,97),P(18,97)),
    new Terrain03CGuidanceProfile.Section("Final spring terrace",P(37,115),P(40,116),P(42,116)){highestSurface=true}
   };
   profile.lightAnchors=new[]{P(16.8f,8),P(16,34),P(15,49),P(-8,53),P(-1.6f,69),P(-3,87),P(12,97),P(41,116)};
   profile.encounterAnchors=new[]{P(16,12),P(18,34),P(17,47),P(-7,68),P(4,86),P(17,94)};
   AssetDatabase.CreateAsset(profile,Terrain03C.Folder+"/Guidance profile.asset");random=new System.Random(profile.seed);
   root=new GameObject(Terrain03C.RootName).transform;ground=UnityEngine.Object.FindObjectsByType<MeshCollider>(FindObjectsSortMode.None).Where(c=>c.name=="Expanded continuous valley - terrain 01"||c.name=="Valley floor and continuous cliff rim - 116 x 116 m mesh").ToArray();
   water=UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None).Where(w=>w.isActiveAndEnabled&&w.transform.position.z> -34).ToArray();
   var terrain=GameObject.Find("Expanded continuous valley - terrain 01").GetComponent<Renderer>();var earth=new Material(terrain.sharedMaterials[0]);earth.name="Worn bank earth";earth.SetColor("_BaseColor",new Color(.58f,.47f,.30f));earth.SetFloat("_Smoothness",.02f);AssetDatabase.CreateAsset(earth,Terrain03C.Folder+"/Worn bank earth.mat");
   var foliage=Mat("Watered leaves",new Color(.17f,.29f,.12f));var reed=Mat("River reeds",new Color(.30f,.34f,.15f));var flowers=Mat("Pale bank flowers",new Color(.69f,.64f,.40f));var wood=new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Combat02/Dry bark.mat"));wood.name="Exposed roots";AssetDatabase.CreateAsset(wood,Terrain03C.Folder+"/Exposed roots.mat");
   BakeTrail(earth);BakePlants(foliage,reed,flowers,wood);
   var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;Lighting(e.atmosphere.nightGuidance);Encounters(e);RefreshLighting();
   Physics.SyncTransforms();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllLines(Terrain03C.Output+"/changed.txt",changed);
   File.WriteAllText(Terrain03C.Output+"/authoring.txt","Static worn-earth bank clearings; sparse combined opaque plants/reeds/roots. No ground/water mesh edits, new barriers or colliders. Existing crystal style and eight local shadowless lights; original ambient/sun unchanged. Six forward route emergence positions added ahead of legacy fallbacks. Existing cliff arrivals retained, forward preference enabled.\n");
  }
  public static void RefineAndValidate()
  {
   var p=AssetDatabase.LoadAssetAtPath<Terrain03CGuidanceProfile>(Terrain03C.Folder+"/Guidance profile.asset");
   p.sections[3].points=new[]{P(-6,67),P(1,69),P(1,77),P(-3,84),P(-3.5f,93.5f),P(-3.5f,96.5f),P(-1,99),P(2,99),P(4,97.5f),P(8,97.5f)};
   p.sections[4].points=new[]{P(8,97.5f),P(14,97),P(18,97)};
   p.lightAnchors=new[]{P(16.8f,8),P(16,34),P(15,49),P(-8,53),P(-1.6f,69),P(-3,87),P(12,97),P(41,116)};
   EditorUtility.SetDirty(p);AssetDatabase.SaveAssets();RebakeVisuals();RefreshLighting();
   var earth=AssetDatabase.LoadAssetAtPath<Material>(Terrain03C.Folder+"/Worn bank earth.mat");earth.SetColor("_BaseColor",new Color(.58f,.47f,.30f));EditorUtility.SetDirty(earth);AssetDatabase.SaveAssets();
   try{Terrain03CValidation.RunFocused();}finally{Terrain03CValidation.Evidence();}
  }
  [MenuItem("Aquarius/Terrain03C/Rebake ground clearings and plants")]
  public static void RebakeVisuals()
  {
   if(EditorApplication.isPlayingOrWillChangePlaymode)return;
   if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
   var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();
   profile=AssetDatabase.LoadAssetAtPath<Terrain03CGuidanceProfile>(Terrain03C.Folder+"/Guidance profile.asset");
   root=GameObject.Find(Terrain03C.RootName)?.transform;if(profile==null||root==null)throw new Exception("Terrain03C has not been authored");
   random=new System.Random(profile.seed);trail.Clear();
   ground=UnityEngine.Object.FindObjectsByType<MeshCollider>(FindObjectsSortMode.None).Where(c=>c.name=="Expanded continuous valley - terrain 01"||c.name=="Valley floor and continuous cliff rim - 116 x 116 m mesh").ToArray();
   water=UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None).Where(w=>w.isActiveAndEnabled&&w.transform.position.z> -34).ToArray();
   // Retire only the first isolated bake's owned combined ribbon; subsequent bakes reuse section assets.
   var old=root.Find("Worn bank clearings - no collision");if(old!=null)UnityEngine.Object.DestroyImmediate(old.gameObject);
   if(AssetDatabase.LoadAssetAtPath<Mesh>(Terrain03C.Folder+"/Worn bank clearings - no collision.asset")!=null)AssetDatabase.DeleteAsset(Terrain03C.Folder+"/Worn bank clearings - no collision.asset");
   Material M(string n)=>AssetDatabase.LoadAssetAtPath<Material>(Terrain03C.Folder+"/"+n+".mat");
   BakeTrail(M("Worn bank earth"));BakePlants(M("Watered leaves"),M("River reeds"),M("Pale bank flowers"),M("Exposed roots"));
   foreach(var g in UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>().player.GetComponent<CombatSurvival>().encounter.population)Track(g);
   changed.UnionWith(File.ReadAllLines(Terrain03C.Output+"/changed.txt"));File.WriteAllLines(Terrain03C.Output+"/changed.txt",changed);
   EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
  }
  static Material Mat(string name,Color colour)
  {var m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.name=name;m.SetColor("_BaseColor",colour);m.SetFloat("_Smoothness",.04f);AssetDatabase.CreateAsset(m,Terrain03C.Folder+"/"+name+".mat");return m;}
  public static bool Ground(Vector2 p,bool highest,out RaycastHit hit)
  {
   if(highest){var all=Physics.RaycastAll(new Vector3(p.x,150,p.y),Vector3.down,300,~0,QueryTriggerInteraction.Ignore).Where(h=>h.collider.GetComponentInParent<FireGhoul>()==null&&h.collider.GetComponentInParent<FirstPersonMotor>()==null).OrderBy(h=>h.distance).ToArray();hit=all.Length>0?all[0]:default;return all.Length>0;}
   hit=default;float best=float.MaxValue;foreach(var c in ground)if(c.Raycast(new Ray(new Vector3(p.x,150,p.y),Vector3.down),out var h,300)&&h.distance<best){best=h.distance;hit=h;}return best<float.MaxValue;
  }
  static bool Wet(Vector3 p)
  {foreach(var w in water)if(w.TryPick(new Ray(p+Vector3.up*5,Vector3.down),10,out float d)&&d<5.2f)return true;return false;}
  static bool Clear(Vector3 feet,float radius=.32f,float height=1.75f)
  {var overlaps=Physics.OverlapCapsule(feet+Vector3.up*(radius+.08f),feet+Vector3.up*(height-radius+.08f),radius,~0,QueryTriggerInteraction.Ignore);return !overlaps.Any(c=>!ground.Contains(c as MeshCollider)&&c.GetComponentInParent<FireGhoul>()==null&&c.GetComponentInParent<FirstPersonMotor>()==null);}
  static Vector2 Curve(Vector2 a,Vector2 b,Vector2 c,Vector2 d,float t)
  {return .5f*((2*b)+(-a+c)*t+(2*a-5*b+4*c-d)*t*t+(-a+3*b-3*c+d)*t*t*t);}
  static List<Vector2> Samples(Terrain03CGuidanceProfile.Section section)
  {var list=new List<Vector2>();var p=section.points;for(int i=0;i<p.Length-1;i++){int n=Mathf.CeilToInt(Vector2.Distance(p[i],p[i+1])/profile.sampleSpacing);for(int j=0;j<n;j++)list.Add(Curve(p[Mathf.Max(0,i-1)],p[i],p[i+1],p[Mathf.Min(p.Length-1,i+2)],j/(float)n));}list.Add(p[p.Length-1]);return list;}
  static void BakeTrail(Material material)
  {
   var trace=new List<string>();foreach(var section in profile.sections)
   {
    var mesh=new Batch();var points=Samples(section);Vector3[] previous=null;Vector2 last=default;int quads=0;
    for(int k=0;k<points.Count;k++)
    {
     var p=points[k];var forward=(points[Mathf.Min(k+1,points.Count-1)]-points[Mathf.Max(0,k-1)]).normalized;var side=new Vector2(forward.y,-forward.x);
     if(!Ground(p,section.highestSurface,out var hit)||hit.normal.y<Mathf.Cos(profile.maximumPaintSlope*Mathf.Deg2Rad)||Wet(hit.point)||!Clear(hit.point)){previous=null;continue;}
     float width=profile.trailWidth*Mathf.Lerp(.85f,1.15f,Mathf.PerlinNoise(p.x*.2f,p.y*.2f))*Mathf.Lerp(1,.65f,Mathf.InverseLerp(25,49,Vector3.Angle(hit.normal,Vector3.up)));var strip=new Vector3[5];bool valid=true;
     for(int j=0;j<5;j++){var offset=p+side*((j-2)*width*.25f);if(!Ground(offset,section.highestSurface,out var edge)||edge.normal.y<.55f||Mathf.Abs(edge.point.y-hit.point.y)>.9f||Wet(edge.point)){valid=false;break;}strip[j]=edge.point+Vector3.up*profile.surfaceLift;}
     if(!valid){previous=null;continue;}trail.Add(hit.point);
     if(previous!=null&&Vector2.Distance(last,p)<1.5f&&Mathf.Abs(previous[2].y-strip[2].y)<.7f)
      for(int j=0;j<4;j++){PaintQuad(mesh,previous[j],strip[j],strip[j+1],previous[j+1],section.highestSurface);quads++;}
     previous=strip;last=p;
    }
    mesh.Save("Worn bank - "+section.name,material,root);
    trace.Add(section.name+" quads="+quads+" anchors="+string.Join(";",section.points.Select(p=>p.ToString())));
   }
   File.WriteAllLines(Terrain03C.Output+"/trail-bake.txt",trace);
  }
  static void PaintQuad(Batch mesh,Vector3 a,Vector3 b,Vector3 c,Vector3 d,bool high)
  {
   var centre=(a+b+c+d)*.25f;
   if(!Ground(new Vector2(centre.x,centre.z),high,out var h)||Wet(h.point)||h.normal.y<.65f||Mathf.Abs(h.point.y+profile.surfaceLift-centre.y)>.4f)return;
   centre.y=h.point.y+profile.surfaceLift;var corners=new[]{a,b,c,d};
   for(int i=0;i<4;i++)
   {
    var x=corners[i];var y=corners[(i+1)%4];var probe=(x+y+centre)/3;
    if(!Ground(new Vector2(probe.x,probe.z),high,out var floor)||Mathf.Abs(probe.y-floor.point.y-profile.surfaceLift)>.12f)continue;
    // Small grass breaks and irregular shoulders keep this a worn natural bank, not paving.
    if(Mathf.PerlinNoise(probe.x*.85f+7,probe.z*.85f+11)<.24f)continue;
    if(Vector3.Cross(y-x,centre-x).y>=0)mesh.Triangle(x,y,centre);else mesh.Triangle(y,x,centre);
   }
  }
  static void RefreshLighting()
  {
   var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var guidance=s.player.GetComponent<CombatSurvival>().encounter.atmosphere.nightGuidance;
   var crystals=root.GetComponentsInChildren<MeshRenderer>().Where(r=>r.name=="Bank crystal - destination glow").ToArray();
   for(int k=0;k<profile.lightAnchors.Length;k++)
   {
    var anchor=profile.lightAnchors[k];bool high=anchor.y>110;Ground(anchor,high,out var original);Vector3 spot=original.point;bool found=false;
    foreach(float radius in new[]{0f,1.5f,3f,4.5f})
    {for(int i=0;i<12;i++){var p=anchor+new Vector2(Mathf.Sin(i*Mathf.PI/6),Mathf.Cos(i*Mathf.PI/6))*radius;if(!Ground(p,high,out var h)||Mathf.Abs(h.point.y-original.point.y)>1.5f||h.normal.y<.7f||Wet(h.point)||!Clear(h.point)||TrailDistance(h.point)<1.55f)continue;spot=h.point;found=true;break;}if(found)break;}
    if(!found)throw new Exception("No clear off-trail light location "+anchor);
    guidance.trailLights[k].transform.position=spot+Vector3.up*1.1f;
    for(int j=0;j<2;j++){var r=crystals[k*2+j];var mesh=r.GetComponent<MeshFilter>().sharedMesh;r.transform.position=spot+new Vector3(j*.42f,-mesh.bounds.min.y*r.transform.localScale.y,.2f*j);}
   }
   EditorSceneManager.MarkSceneDirty(root.gameObject.scene);EditorSceneManager.SaveScene(root.gameObject.scene);
  }
  static float TrailDistance(Vector3 p){float d=float.MaxValue;foreach(var t in trail)d=Mathf.Min(d,Vector2.Distance(new Vector2(t.x,t.z),new Vector2(p.x,p.z)));return d;}
  static void Leaf(Batch batch,Vector3 foot,float height,float yaw,float width)
  {var side=Quaternion.Euler(0,yaw,0)*Vector3.right;var tip=foot+Vector3.up*height+Quaternion.Euler(0,yaw,0)*Vector3.forward*height*.22f;batch.Triangle(foot-side*width,tip,foot+side*width);batch.Triangle(foot+side*width,tip,foot-side*width);}
  static void BakePlants(Material foliage,Material reedMat,Material flowerMat,Material woodMat)
  {
   var leaves=new Batch();var reeds=new Batch();var flowers=new Batch();var roots=new Batch();var candidates=new List<Vector2>();
   foreach(var w in water.Where(w=>w.name.Contains("lake")||w.name.Contains("lake - ordinary")))
   {var b=w.waterSurfaceRenderer.bounds;for(int i=0;i<60;i++){float angle=i*Mathf.PI*2/60;float margin=R(1.3f,4);candidates.Add(new Vector2(b.center.x+Mathf.Cos(angle)*(b.extents.x+margin),b.center.z+Mathf.Sin(angle)*(b.extents.z+margin)));}}
   var watershed=AssetDatabase.LoadAssetAtPath<Terrain01WaterProfile>(Terrain01Corrections.Folder+"/Watershed profile.asset");foreach(var river in watershed.rivers)for(int i=1;i<river.points.Length;i++)
   {var a=river.points[i-1];var b=river.points[i];var flat=Vector3.ProjectOnPlane(b-a,Vector3.up);int n=Mathf.CeilToInt(flat.magnitude/2);for(int j=0;j<n;j++){var p=Vector3.Lerp(a,b,j/(float)Mathf.Max(1,n));var side=Vector3.Cross(flat.normalized,Vector3.up);foreach(float sign in new[]{-1f,1f}){var point=p+side*sign*(river.width*.5f+R(1.5f,3.8f));candidates.Add(new Vector2(point.x,point.z));}}}
   for(int i=0;i<trail.Count;i+=3){var d=trail[Mathf.Min(i+1,trail.Count-1)]-trail[Mathf.Max(0,i-1)];var side=Vector3.Cross(d.normalized,Vector3.up);foreach(float sign in new[]{-1f,1f}){var p=trail[i]+side*sign*R(2.1f,3.4f);candidates.Add(new Vector2(p.x,p.z));}}
   // Deterministic shuffle keeps wet banks and trail borders represented under the fixed budget.
   for(int i=candidates.Count-1;i>0;i--){int j=random.Next(i+1);var temp=candidates[i];candidates[i]=candidates[j];candidates[j]=temp;}
   int clusters=0;var used=new List<Vector3>();foreach(var p in candidates)
   {
    if(clusters>=profile.maximumPlantClusters)break;
    if(!Ground(p,false,out var h)||h.normal.y<.72f||Wet(h.point)||TrailDistance(h.point)<profile.clearTrailHalfWidth||!Clear(h.point,.3f,.6f)||used.Any(v=>Vector3.Distance(v,h.point)<1.25f))continue;
    used.Add(h.point);clusters++;
    for(int i=0;i<profile.tuftsPerCluster;i++)
    {var at=h.point+new Vector3(R(-.45f,.45f),.02f,R(-.45f,.45f));if(!Ground(new Vector2(at.x,at.z),false,out var foot)||Mathf.Abs(foot.point.y-h.point.y)>.3f)continue;at=foot.point+Vector3.up*.015f;
     for(int j=0;j<4;j++)Leaf(leaves,at,R(.25f,.6f),j*90+R(-20,20),R(.06f,.13f));
     if(clusters%3==0){float tall=R(.65f,1.15f);Leaf(reeds,at,tall,R(0,360),.025f);var cap=at+Vector3.up*tall;for(int j=0;j<4;j++){var a=Quaternion.Euler(0,j*90,0)*Vector3.right*.045f;var b=Quaternion.Euler(0,(j+1)*90,0)*Vector3.right*.045f;reeds.Triangle(cap+a,cap+Vector3.up*.18f,cap+b);}}
     if(clusters%5==0){var c=at+Vector3.up*.36f;for(int j=0;j<5;j++){var a=Quaternion.Euler(0,j*72,0)*Vector3.right*.11f;var b=Quaternion.Euler(0,(j+1)*72,0)*Vector3.right*.11f;flowers.Triangle(c,c+a+Vector3.up*.03f,c+b);flowers.Triangle(c,c+b,c+a+Vector3.up*.03f);}}
    }
    if(clusters%7==0){var a=h.point+Vector3.up*.07f;var b=a+new Vector3(R(.5f,1.2f),R(.02f,.12f),R(-.7f,.7f));roots.Branch(a,b,.055f);roots.Branch(Vector3.Lerp(a,b,.55f),b+new Vector3(.3f,.1f,.4f),.035f);}
   }
   leaves.Save("Bank leaves and small shrubs - no collision",foliage,root);reeds.Save("Sparse river reeds - no collision",reedMat,root);flowers.Save("Pale flower groups - no collision",flowerMat,root);roots.Save("Exposed roots and fallen twigs - no collision",woodMat,root);
   File.WriteAllText(Terrain03C.Output+"/vegetation-bake.txt","clusters="+clusters+" leafTriangles="+leaves.Triangles+" reeds="+reeds.Triangles+" flowers="+flowers.Triangles+" roots="+roots.Triangles+"; opaque static combined meshes; no colliders, scripts, alpha or runtime spawning.\n");
  }
  static void Lighting(ValleyNightGuidance guidance)
  {
   var template=guidance.crystals.First(r=>r!=null&&r.GetComponent<MeshFilter>()!=null);var mesh=template.GetComponent<MeshFilter>().sharedMesh;var crystals=guidance.crystals.ToList();var lights=new List<Light>();
   foreach(var anchor in profile.lightAnchors)
   {
    bool high=anchor.y>110;if(!Ground(anchor,high,out var h))continue;
    for(int j=0;j<2;j++){var go=new GameObject("Bank crystal - destination glow");go.transform.SetParent(root,false);go.transform.rotation=Quaternion.Euler(0,R(0,360),j==0?-8:12);float scale=(j==0?1.35f:.8f)/mesh.bounds.size.y;go.transform.localScale=Vector3.one*scale;go.transform.position=h.point+new Vector3(j*.42f,-mesh.bounds.min.y*scale,.2f*j);go.AddComponent<MeshFilter>().sharedMesh=mesh;var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=template.sharedMaterial;r.shadowCastingMode=ShadowCastingMode.Off;go.isStatic=true;crystals.Add(r);}
    var lamp=new GameObject("Trail destination light - no shadows");lamp.transform.SetParent(root,false);lamp.transform.position=h.point+Vector3.up*1.1f;var l=lamp.AddComponent<Light>();l.type=LightType.Point;l.color=new Color(.37f,.73f,1);l.range=profile.lightRange;l.intensity=0;l.shadows=LightShadows.None;lights.Add(l);
   }
   guidance.crystals=crystals.ToArray();guidance.trailLights=lights.ToArray();guidance.trailLightIntensity=profile.nightLightIntensity;Track(guidance);
  }
  static Vector3 SafeMarker(Vector2 anchor)
  {
   foreach(float radius in new[]{0f,1.5f,3f,4.5f})for(int i=0;i<12;i++){var p=anchor+new Vector2(Mathf.Sin(i*Mathf.PI/6),Mathf.Cos(i*Mathf.PI/6))*radius;if(Ground(p,false,out var h)&&h.normal.y>.72f&&!Wet(h.point)&&Clear(h.point,.48f,2.4f))return h.point;}
   throw new Exception("No clear encounter ground near "+anchor);
  }
  static void Encounters(WitheredEncounter e)
  {
   var points=new List<Transform>();foreach(var anchor in profile.encounterAnchors){var marker=new GameObject("Route emergence - ahead of traversal option").transform;marker.SetParent(root,false);marker.position=SafeMarker(anchor);points.Add(marker);}
   e.emergencePoints=points.Concat(e.emergencePoints).ToArray();e.preferForwardArrivals=true;Track(e);foreach(var g in e.population)Track(g);
   File.WriteAllLines(Terrain03C.Output+"/encounter-placements.txt",points.Select(p=>p.name+" "+p.position));
  }
  public sealed class Batch
  {
   readonly List<Vector3> vertices=new List<Vector3>();readonly List<Vector3> normals=new List<Vector3>();readonly List<Vector2> uv=new List<Vector2>();readonly List<int> indices=new List<int>();
   public int Triangles=>indices.Count/3;
   public void Triangle(Vector3 a,Vector3 b,Vector3 c){var n=Vector3.Cross(b-a,c-a).normalized;int start=vertices.Count;foreach(var v in new[]{a,b,c}){vertices.Add(v);normals.Add(n);uv.Add(new Vector2(v.x,v.z)*.35f);}indices.Add(start);indices.Add(start+1);indices.Add(start+2);}
   public void Quad(Vector3 a,Vector3 b,Vector3 c,Vector3 d){if(Vector3.Cross(b-a,c-a).y<0){Triangle(a,c,b);Triangle(a,d,c);}else{Triangle(a,b,c);Triangle(a,c,d);}}
   public void Branch(Vector3 a,Vector3 b,float radius){var forward=(b-a).normalized;var side=Vector3.Cross(forward,Vector3.up).normalized;var up=Vector3.Cross(side,forward).normalized;for(int i=0;i<6;i++){float x=i*Mathf.PI/3,y=(i+1)*Mathf.PI/3;var p=(side*Mathf.Cos(x)+up*Mathf.Sin(x))*radius;var q=(side*Mathf.Cos(y)+up*Mathf.Sin(y))*radius;Triangle(a+p,b+p,b+q);Triangle(a+p,b+q,a+q);}}
   public void Save(string name,Material material,Transform parent)
   {var mesh=new Mesh{name=name,indexFormat=vertices.Count>65000?IndexFormat.UInt32:IndexFormat.UInt16};mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.SetUVs(0,uv);mesh.SetTriangles(indices,0);mesh.RecalculateBounds();var path=Terrain03C.Folder+"/"+name+".asset";var saved=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(saved==null){AssetDatabase.CreateAsset(mesh,path);saved=mesh;}else{EditorUtility.CopySerialized(mesh,saved);UnityEngine.Object.DestroyImmediate(mesh);EditorUtility.SetDirty(saved);}var existing=parent.Find(name);var go=existing!=null?existing.gameObject:new GameObject(name);go.transform.SetParent(parent,false);var filter=go.GetComponent<MeshFilter>();if(filter==null)filter=go.AddComponent<MeshFilter>();filter.sharedMesh=saved;var r=go.GetComponent<MeshRenderer>();if(r==null)r=go.AddComponent<MeshRenderer>();r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;r.lightProbeUsage=LightProbeUsage.Off;go.isStatic=true;}
  }
 }
}
