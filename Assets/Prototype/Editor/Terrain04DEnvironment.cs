using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor {
 public static class Terrain04DEnvironment {
 static readonly HashSet<string> changed=new HashSet<string>();
 static MeshCollider terrain;static Terrain04DWalkProfile profile;static Terrain01WaterProfile watershed;static WaterSource[] water;
 static Vector3 P(float x,float z)=>new Vector3(x,0,z);
 static void Track(UnityEngine.Object o){EditorUtility.SetDirty(o);changed.Add(unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId).ToString());}
 public static float Height(MeshCollider c,Vector3 p){if(c.Raycast(new Ray(new Vector3(p.x,120,p.z),Vector3.down),out var h,240))return h.point.y;throw new Exception("No terrain at "+p);}
 public static float Influence(Terrain04DWalkProfile p,Vector3 point,out float y){float weight=0,nearest=float.MaxValue;y=point.y;
 foreach(var r in p.corridors)for(int i=1;i<r.points.Length;i++){
 var a=r.points[i-1];var b=r.points[i];var delta=new Vector2(b.x-a.x,b.z-a.z);var rel=new Vector2(point.x-a.x,point.z-a.z);float t=Mathf.Clamp01(Vector2.Dot(rel,delta)/Mathf.Max(.001f,delta.sqrMagnitude));float d=(rel-delta*t).magnitude;
 float w=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(r.halfWidth,r.halfWidth+r.feather,d));if(w<weight||Mathf.Approximately(w,weight)&&d>=nearest)continue;
 weight=w;nearest=d;y=point.y+Mathf.Clamp(Mathf.Lerp(a.y,b.y,t)-point.y,-r.maximumHeightChange,r.maximumHeightChange);
 }return weight;}
 static bool Protected(Vector3 p){
 // Actual source footprints protect water beds, puddles and river outlets, including angled surfaces.
 foreach(var source in water){if(source.TryPick(new Ray(p+Vector3.up*15,Vector3.down),30,out float d)&&Mathf.Abs(15-d)<2.5f)return true;}
 foreach(var course in watershed.rivers)for(int i=1;i<course.points.Length;i++){var a=course.points[i-1];var b=course.points[i];var d=new Vector2(b.x-a.x,b.z-a.z);var q=new Vector2(p.x-a.x,p.z-a.z);float t=Mathf.Clamp01(Vector2.Dot(q,d)/Mathf.Max(.001f,d.sqrMagnitude));if((q-d*t).magnitude<course.width*.5f+.8f)return true;}
 return false;
 }
 public static void Apply(){
 Directory.CreateDirectory(Terrain04D.O);var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();if(GameObject.Find("Terrain04D - comfortable walking banks")!=null)throw new Exception("Already authored; preserve human edits.");changed.Clear();
 if(!AssetDatabase.IsValidFolder(Terrain04D.Folder))AssetDatabase.CreateFolder("Assets/Prototype","Terrain04D");
 terrain=GameObject.Find("Expanded continuous valley - terrain 01").GetComponent<MeshCollider>();var original=terrain.sharedMesh;var mf=terrain.GetComponent<MeshFilter>();var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;water=s.bending.additionalSources.Where(w=>w!=null&&w.isActiveAndEnabled).ToArray();watershed=AssetDatabase.LoadAssetAtPath<Terrain01WaterProfile>("Assets/Prototype/Terrain01Corrections/Watershed profile.asset");
 profile=ScriptableObject.CreateInstance<Terrain04DWalkProfile>();profile.corridors=new[]{
 new Terrain04DWalkProfile.Corridor("Middle lake eastern walking bank",P(18,30),P(18,35.5f),P(20,41),P(22,46.5f),P(18,50),P(8,50),P(-6,53)),
 new Terrain04DWalkProfile.Corridor("Gully landing and northern rock passage",P(-6,67),P(1,69),P(1,77),P(-6,84),P(-7,90),P(-7,96),P(0,100),P(8,99),P(16,98),P(18,103)),
 new Terrain04DWalkProfile.Corridor("Crevice stream western walking bench",P(10,85),P(13,90),P(15,95),P(17,100),P(18,103)){halfWidth=2.1f,feather=2.5f},
 new Terrain04DWalkProfile.Corridor("Fountain foot observation and sculpting space",P(17,102),P(17,105)){halfWidth=4,feather=3,maximumHeightChange=4},
 new Terrain04DWalkProfile.Corridor("Large waterfall western riverside bench",P(37,89),P(47,93)){halfWidth=2.5f,feather=3}
 };
 foreach(var r in profile.corridors)for(int k=0;k<r.points.Length;k++){var p=r.points[k];p.y=Height(terrain,p);r.points[k]=p;}
 var apron=profile.corridors[3];for(int k=0;k<apron.points.Length;k++)apron.points[k].y=31.1f;
 AssetDatabase.CreateAsset(profile,Terrain04D.Folder+"/Walking banks profile.asset");
 // Keep the old collider available for exact reprojection and rollback; never overwrite its asset.
 var oldObject=new GameObject("Temporary old terrain sample");var old=oldObject.AddComponent<MeshCollider>();old.sharedMesh=original;oldObject.transform.SetPositionAndRotation(terrain.transform.position,terrain.transform.rotation);oldObject.transform.localScale=terrain.transform.lossyScale;
 var mesh=UnityEngine.Object.Instantiate(original);mesh.name="Graded walking banks - same valley topology";var verts=mesh.vertices;int modified=0;float maxDelta=0;
 for(int k=0;k<verts.Length;k++){var p=terrain.transform.TransformPoint(verts[k]);float w=Influence(profile,p,out float target);if(w<=0||Protected(p))continue;float before=p.y;p.y=Mathf.Lerp(p.y,target,w);maxDelta=Mathf.Max(maxDelta,Mathf.Abs(p.y-before));if(Mathf.Abs(p.y-before)>.001f)modified++;verts[k]=terrain.transform.InverseTransformPoint(p);}
 mesh.vertices=verts;mesh.RecalculateNormals();var grass=new List<int>();var rock=new List<int>();foreach(var sub in Enumerable.Range(0,mesh.subMeshCount)){var tris=mesh.GetTriangles(sub);for(int k=0;k<tris.Length;k+=3){var a=verts[tris[k]];var b=verts[tris[k+1]];var c=verts[tris[k+2]];var n=Vector3.Cross(b-a,c-a).normalized;var list=n.y>=.8660254f?grass:rock;list.Add(tris[k]);list.Add(tris[k+1]);list.Add(tris[k+2]);}}
 mesh.SetTriangles(grass,0);mesh.SetTriangles(rock,1);mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,Terrain04D.Folder+"/Graded walking banks.asset");terrain.sharedMesh=mesh;mf.sharedMesh=mesh;Track(terrain);Track(mf);Physics.SyncTransforms();
 // Existing vegetation and trail meshes follow the changed terrain, without touching shared originals.
 int visual=0,removed=0;var roots=new[]{GameObject.Find(Terrain03C.RootName),GameObject.Find("Terrain04C - fountain approach guidance")};
 foreach(var root in roots)foreach(var filter in root.GetComponentsInChildren<MeshFilter>()){
 var path=AssetDatabase.GetAssetPath(filter.sharedMesh);if(!path.Contains("Terrain03C/")&&!path.EndsWith("Launch and landing clearings.asset"))continue;
 var copy=UnityEngine.Object.Instantiate(filter.sharedMesh);var v=copy.vertices;bool plants=!filter.name.StartsWith("Worn")&&!filter.name.Contains("clearings");bool moved=false;
 for(int i=0;i<v.Length;i++){var p=filter.transform.TransformPoint(v[i]);if(Influence(profile,p,out _)<=0)continue;float dy=Height(terrain,p)-Height(old,p);if(Mathf.Abs(dy)>.001f){p.y+=dy;v[i]=filter.transform.InverseTransformPoint(p);moved=true;}}
 var ix=copy.triangles;var kept=new List<int>();for(int i=0;i<ix.Length;i+=3){var mid=filter.transform.TransformPoint((v[ix[i]]+v[ix[i+1]]+v[ix[i+2]])/3);float weight=Influence(profile,mid,out _);if(plants&&weight>.999f){removed++;moved=true;continue;}kept.AddRange(new[]{ix[i],ix[i+1],ix[i+2]});}
 if(moved){copy.vertices=v;copy.SetTriangles(kept,0);copy.RecalculateNormals();copy.RecalculateBounds();AssetDatabase.CreateAsset(copy,Terrain04D.Folder+"/Adapted visual "+visual+++".asset");filter.sharedMesh=copy;Track(filter);}else UnityEngine.Object.DestroyImmediate(copy);
 }
 // Crystal and light anchors retain their lateral location, following only local ground changes.
 var guidance=e.atmosphere.nightGuidance;foreach(var t in guidance.crystals.Where(r=>r!=null).Select(r=>r.transform).Concat(guidance.trailLights.Where(l=>l!=null).Select(l=>l.transform))){var p=t.position;if(Influence(profile,p,out _)<=0)continue;float dy=Height(terrain,p)-Height(old,p);if(Mathf.Abs(dy)>.001f&&p.y<Height(old,p)+6){t.position+=Vector3.up*dy;Track(t);}}
 // Reseat existing arrival posts only in height; all group budgets, timing and horizontal positions survive.
 foreach(var region in e.journey.regions)foreach(var t in region.posts){var p=t.position;if(Influence(profile,p,out _)<=0)continue;float dy=Height(terrain,p)-Height(old,p);if(Mathf.Abs(dy)>.001f&&Mathf.Abs(p.y-Height(old,p))<.2f){t.position+=Vector3.up*dy;Track(t);}}
 UnityEngine.Object.DestroyImmediate(oldObject);
 var owner=new GameObject("Terrain04D - comfortable walking banks").transform;BakeTrail(owner);Ambient(e,owner);Physics.SyncTransforms();
 EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();File.WriteAllLines(Terrain04D.O+"/changed.txt",changed);
 File.WriteAllText(Terrain04D.O+"/authoring.txt","Graded vertices="+modified+" max height change="+maxDelta+"; same vertices="+mesh.vertexCount+" triangles="+mesh.triangles.Length/3+"; adapted static meshes="+visual+" plant triangles removed from walking cores="+removed+". No runtime terrain work.\n");Terrain04D.Capture("after");
 }
 static void BakeTrail(Transform owner){var v=new List<Vector3>();var uv=new List<Vector2>();var ix=new List<int>();
 foreach(var r in profile.corridors)for(int k=1;k<r.points.Length;k++){var a=r.points[k-1];var b=r.points[k];var forward=Vector3.ProjectOnPlane(b-a,Vector3.up).normalized;var side=Vector3.Cross(Vector3.up,forward)*profile.trailWidth*.5f;int steps=Mathf.CeilToInt(Vector3.Distance(a,b)/profile.sampleSpacing);
 for(int j=0;j<steps;j++){var p=Vector3.Lerp(a,b,j/(float)steps);var q=Vector3.Lerp(a,b,(j+1)/(float)steps);var corners=new[]{p-side,q-side,q+side,p+side};bool valid=true;for(int z=0;z<4;z++){var c=corners[z];c.y=Height(terrain,c);if(Protected(c)||Mathf.Abs(Terrain02.Top(c.x,c.z).y-c.y)>.25f){valid=false;break;}corners[z]=c+Vector3.up*profile.surfaceLift;}if(!valid)continue;
 int start=v.Count;v.AddRange(corners);uv.AddRange(corners.Select(c=>new Vector2(c.x,c.z)*.35f));ix.AddRange(new[]{start,start+1,start+2,start,start+2,start+3});}}
 var m=new Mesh{name="Worn walking banks"};m.SetVertices(v);m.SetUVs(0,uv);m.SetTriangles(ix,0);m.RecalculateNormals();m.RecalculateBounds();AssetDatabase.CreateAsset(m,Terrain04D.Folder+"/Worn walking banks.asset");var go=new GameObject("Worn walking banks - visual only");go.transform.SetParent(owner,false);go.AddComponent<MeshFilter>().sharedMesh=m;var rr=go.AddComponent<MeshRenderer>();rr.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Terrain03C/Worn bank earth.mat");rr.shadowCastingMode=ShadowCastingMode.Off;go.isStatic=true;
 }
 static void Ambient(WitheredEncounter e,Transform owner){var actors=e.population.ToList();var template=actors.First(g=>g.meleeVariant==FireGhoul.MeleeVariant.Standard);var regions=e.journey.regions.ToList();
 foreach(var info in new[]{("Riverside lone watcher",P(6,50),new Bounds(new Vector3(8,18,51),new Vector3(26,22,7)),new Bounds(new Vector3(8,18,50),new Vector3(30,26,9))), ("Northern ridge lone watcher",P(-6,97),new Bounds(new Vector3(-2,29,99),new Vector3(14,18,8)),new Bounds(new Vector3(-2,29,99),new Vector3(18,20,10)))}){
 var clone=UnityEngine.Object.Instantiate(template.gameObject,template.transform.parent);clone.name="Reserved ambient standard - "+info.Item1;clone.SetActive(false);var g=clone.GetComponent<FireGhoul>();actors.Add(g);
 var point=info.Item2;point.y=Height(terrain,point)+.03f;var post=new GameObject(info.Item1+" - finite arrival").transform;post.SetParent(owner,false);post.position=point;
 regions.Add(new WitheredJourney.Region{name=info.Item1,activity=WitheredJourney.Activity.Ambient,triggerArea=info.Item3,pursuitArea=info.Item4,posts=new[]{post},ambientActor=g,preplaced=0,largePreplaced=0,initialCount=1,totalBudget=1,maximumAlive=1,cliffEntries=new int[0]});
 }e.population=actors.ToArray();e.journey.regions=regions.ToArray();Track(template.transform.parent);Track(e);Track(e.journey);
 var guidance=e.atmosphere.nightGuidance;guidance.enemyBodies=guidance.enemyBodies.Concat(actors.Where(g=>g.name.StartsWith("Reserved ambient")&&g.bodyRenderer!=null).Select(g=>g.bodyRenderer)).ToArray();Track(guidance);
 }
 }
}
