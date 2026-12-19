using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using System.Collections.Generic;
namespace Aquarius.Prototype.Editor {
 public static class Terrain04C {
 public const string O="Builds/Terrain04C",Folder="Assets/Prototype/Terrain04C";
 static void Set(object o,string n,object v)=>o.GetType().GetProperty(n).SetValue(o,v);
 public static CavernRescueOnboarding Arena(){var s=Terrain03C.Setup();Terrain03C.Box("04C damage test floor",new Vector3(7000,29.5f,7000),new Vector3(100,1,100));Terrain03C.Pose(s,new Vector3(7000,30.03f,6990),new Vector3(7000,31,7000));return s;}
 public static void Motion(CavernRescueOnboarding s,FireGhoul g,Vector3 velocity,float seconds){for(int i=0;i<Mathf.CeilToInt(seconds*60)&&!g.Defeated;i++){typeof(Combat04Task04BValidation).GetMethod("Motion",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{s.bending.water,g,velocity});g.Simulate(1f/60);}}
 public static void Before(){Directory.CreateDirectory(O);var lines=new System.Collections.Generic.List<string>();foreach(float speed in new[]{2f,4f,6f,8.5f,10f,12f}){var s=Arena();var g=Terrain03C.Actor(s,new Vector3(7000,30.03f,7000));Motion(s,g,Vector3.right*speed,.3f);lines.Add("speed="+speed+" damage="+(100-g.RemainingHealth)+" events="+g.LiquidDamageCount);}
 {var s=Arena();var g=Terrain03C.Actor(s,new Vector3(7000,30.03f,7000));for(int pass=0;pass<2;pass++){Motion(s,g,Vector3.right*6,.04f);s.bending.water.ResetWater();for(int k=0;k<8;k++)g.Simulate(1f/60);}lines.Add("Two separated same-direction sections of an arranged sweep: damage="+(100-g.RemainingHealth)+" events="+g.LiquidDamageCount);}
 File.WriteAllLines(O+"/before-damage.txt",lines);}

 public static void Apply(){
 Directory.CreateDirectory(O);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;var ids=new List<string>();if(GameObject.Find("Terrain04C - fountain approach guidance")!=null)throw new Exception("Already authored; preserve human edits.");
 e.allowLargeWithered=e.allowSmallWithered=false;var actors=e.population.ToList();var template=actors.First(g=>g.meleeVariant==FireGhoul.MeleeVariant.Standard);
 for(int n=0;n<4;n++){var clone=UnityEngine.Object.Instantiate(template.gameObject,template.transform.parent);clone.name="Standard Withered - banked-large replacement "+(n+1);clone.SetActive(false);actors.Add(clone.GetComponent<FireGhoul>());}e.population=actors.ToArray();Track(template.transform.parent,ids);
 foreach(var g in actors)if(g.meleeVariant==FireGhoul.MeleeVariant.Standard){g.slowLiquidDamage=14;g.strongLiquidDamage=27;g.powerfulLiquidDamage=37;g.sameDirectionRepeatInterval=.35f;if(g!=template&&g.name.StartsWith("Standard Withered - banked-large replacement"))continue;Track(g,ids);}Track(e,ids);
 e.remains.fragmentFlightDuration=.9f;e.remains.fragmentRange=4;e.remains.fragmentArcHeight=1.1f;e.remains.maximumFlyingCorpses=4;Track(e.remains,ids);
 if(!AssetDatabase.IsValidFolder(Folder))AssetDatabase.CreateFolder("Assets/Prototype","Terrain04C");
 var root=new GameObject("Terrain04C - fountain approach guidance").transform;
 var profile=ScriptableObject.CreateInstance<Terrain04CRouteProfile>();profile.patches=new[]{
 new Terrain04CRouteProfile.Patch("Northern passage to crevice water",new Vector3(18,30.7f,99),new Vector3(20,31,101)),
 new Terrain04CRouteProfile.Patch("Crevice launch clearing",new Vector3(18,31,102),new Vector3(20,31,102)),
 new Terrain04CRouteProfile.Patch("Western shoulder landing",new Vector3(28.5f,37.5f,99.5f),new Vector3(30,37.5f,99.5f),new Vector3(32,37.5f,100.5f)),
 new Terrain04CRouteProfile.Patch("Upper saddle landing",new Vector3(30,41,107),new Vector3(32,41,108),new Vector3(34,41,110)),
  new Terrain04CRouteProfile.Patch("Summit approach landing",new Vector3(44,50.3f,110),new Vector3(45,50.3f,109.8f))};
 profile.crystalAnchors=new[]{new Vector3(20,31,103),new Vector3(28,37.5f,98.5f),new Vector3(31,41,106)};profile.crystalHeights=new[]{1.6f,2.8f,2.4f};AssetDatabase.CreateAsset(profile,Folder+"/Route profile.asset");
 BakePatches(profile,root,s);var guidance=e.atmosphere.nightGuidance;var crystal=guidance.crystals.First(r=>r!=null&&r.name=="Bank crystal - destination glow");var newCrystals=guidance.crystals.ToList();var lights=guidance.trailLights.ToList();
 for(int k=0;k<profile.crystalAnchors.Length;k++){
 var foot=Anchor(profile.crystalAnchors[k]);for(int j=0;j<2;j++){var go=new GameObject("Approach crystal - "+k+" - "+j);go.transform.SetParent(root,false);var mesh=crystal.GetComponent<MeshFilter>().sharedMesh;float scale=profile.crystalHeights[k]*(j==0?1:.5f)/mesh.bounds.size.y;go.transform.localScale=Vector3.one*scale;go.transform.position=foot+new Vector3(j*.4f,-mesh.bounds.min.y*scale,j*.15f);go.transform.rotation=Quaternion.Euler(0,20+k*31,j==0?-5:12);go.AddComponent<MeshFilter>().sharedMesh=mesh;var r=go.AddComponent<MeshRenderer>();r.sharedMaterial=crystal.sharedMaterial;r.shadowCastingMode=ShadowCastingMode.Off;go.isStatic=true;newCrystals.Add(r);}
 if(k>0){var go=new GameObject("Approach landing light - no shadows "+k);go.transform.SetParent(root,false);go.transform.position=foot+Vector3.up*1.2f;var light=go.AddComponent<Light>();light.type=LightType.Point;light.color=new Color(.37f,.73f,1);light.range=profile.lightRange;light.shadows=LightShadows.None;light.intensity=0;lights.Add(light);}
 }
 guidance.crystals=newCrystals.ToArray();guidance.trailLights=lights.ToArray();guidance.enemyBodies=guidance.enemyBodies.Concat(actors.Where(g=>g.name.StartsWith("Standard Withered - banked-large replacement")&&g.bodyRenderer!=null).Select(g=>g.bodyRenderer)).ToArray();Track(guidance,ids);
 EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());AssetDatabase.SaveAssets();File.WriteAllLines(O+"/changed.txt",ids.Distinct());
 RefineAndValidate();
 }
 static void Track(UnityEngine.Object o,List<string> ids){if(o==null)return;EditorUtility.SetDirty(o);ids.Add(unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId).ToString());}
 public static bool Ground(Vector3 expected,out RaycastHit result){result=default;float best=float.MaxValue;foreach(var h in Physics.RaycastAll(new Vector3(expected.x,120,expected.z),Vector3.down,200,~0,QueryTriggerInteraction.Ignore)){if(h.collider.GetComponentInParent<FireGhoul>()!=null||h.collider.GetComponentInParent<FirstPersonMotor>()!=null||h.normal.y<.65f||Mathf.Abs(h.point.y-expected.y)>1.4f)continue;float error=Mathf.Abs(h.point.y-expected.y);if(error<best){result=h;best=error;}}return best<float.MaxValue;}
 static Vector3 Anchor(Vector3 expected){for(int i=0;i<25;i++){var p=expected+new Vector3(Mathf.Cos(i*Mathf.PI/4),0,Mathf.Sin(i*Mathf.PI/4))*(i==0?0:((i-1)/8+1)*.65f);if(Ground(p,out var h))return h.point;}throw new Exception("Unsupported guidance anchor "+expected);}
 static void BakePatches(Terrain04CRouteProfile profile,Transform root,CavernRescueOnboarding s){
 var v=new List<Vector3>();var uv=new List<Vector2>();var ix=new List<int>();var counts=new List<string>();
 foreach(var patch in profile.patches){int begin=ix.Count;for(int seg=1;seg<patch.points.Length;seg++){var a=patch.points[seg-1];var b=patch.points[seg];int steps=Mathf.CeilToInt(Vector3.Distance(a,b)/.5f);var side=Vector3.Cross(Vector3.up,(b-a).normalized).normalized*profile.width*.5f;
 for(int k=0;k<steps;k++){var p=Vector3.Lerp(a,b,k/(float)steps);var q=Vector3.Lerp(a,b,(k+1)/(float)steps);Vector3[] corners={p-side,q-side,q+side,p+side};bool valid=true;for(int j=0;j<4;j++){if(!Ground(corners[j],out var h)){valid=false;break;}foreach(var water in s.bending.additionalSources)if(water!=null&&water.isActiveAndEnabled&&water.TryPick(new Ray(h.point+Vector3.up*3,Vector3.down),3.12f,out float d)&&d<3.1f){valid=false;break;}corners[j]=h.point+Vector3.up*profile.surfaceLift;}
 if(!valid)continue;int start=v.Count;v.AddRange(corners);uv.AddRange(corners.Select(c=>new Vector2(c.x,c.z)*.35f));if(Vector3.Cross(corners[1]-corners[0],corners[2]-corners[0]).y>0)ix.AddRange(new[]{start,start+1,start+2,start,start+2,start+3});else ix.AddRange(new[]{start,start+2,start+1,start,start+3,start+2});}}
 counts.Add(patch.name+" triangles="+(ix.Count-begin)/3);}
 var mesh=new Mesh{name="Worn stone launch and landing clearings"};mesh.SetVertices(v);mesh.SetUVs(0,uv);mesh.SetTriangles(ix,0);mesh.RecalculateNormals();mesh.RecalculateBounds();AssetDatabase.CreateAsset(mesh,Folder+"/Launch and landing clearings.asset");var go=new GameObject("Worn stone launch and landing clearings - no collision");go.transform.SetParent(root,false);go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();renderer.sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Prototype/Terrain03C/Worn bank earth.mat");renderer.shadowCastingMode=ShadowCastingMode.Off;go.isStatic=true;File.WriteAllLines(O+"/route-patches.txt",counts);
 }
 static bool ClearView(Vector3 eye,Vector3 target){var d=target-eye;return !Physics.Raycast(eye,d.normalized,Mathf.Max(0,d.magnitude-.12f),~0,QueryTriggerInteraction.Ignore);}
 public static Vector3 CreviceEye=>new Vector3(18,31.85f,98);
 public static Vector3 ShoulderEye{get{var profile=AssetDatabase.LoadAssetAtPath<Terrain04CRouteProfile>(Folder+"/Route profile.asset");var p=profile.crystalAnchors[1]+Vector3.forward*1.6f;if(Ground(p,out var h))p=h.point;return p+Vector3.up*1.65f;}}
 static Vector3 VisibleLanding(Vector3 preferred,Vector3 eye,ref float height){
 foreach(float extra in new[]{0f,.6f,1.2f})for(int ring=0;ring<=5;ring++)for(int k=0;k<(ring==0?1:16);k++){
 var p=preferred+new Vector3(Mathf.Cos(k*Mathf.PI/8),0,Mathf.Sin(k*Mathf.PI/8))*ring*.5f;
 if(!Ground(p,out var h)||Mathf.Abs(h.point.y-preferred.y)>.4f||h.normal.y<.85f)continue;
 var foot=h.point;if(Physics.CheckCapsule(foot+Vector3.up*.48f,foot+Vector3.up*1.45f,.35f,~0,QueryTriggerInteraction.Ignore))continue;
 float candidate=height+extra;if(ClearView(eye,foot+Vector3.up*candidate*.5f)){height=candidate;return foot;}
 }throw new Exception("No clear visible landing around "+preferred+" from "+eye);
 }
 public static void RefineGuidance(){
 EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();var root=GameObject.Find("Terrain04C - fountain approach guidance").transform;var profile=AssetDatabase.LoadAssetAtPath<Terrain04CRouteProfile>(Folder+"/Route profile.asset");profile.crystalAnchors=new[]{Anchor(new Vector3(20,31,103)),new Vector3(30,37.5f,99.5f),new Vector3(31,41,106)};profile.crystalHeights=new[]{1.6f,2.8f,2.4f};
 profile.crystalAnchors[1]=VisibleLanding(profile.crystalAnchors[1],CreviceEye,ref profile.crystalHeights[1]);profile.crystalAnchors[2]=VisibleLanding(profile.crystalAnchors[2],ShoulderEye,ref profile.crystalHeights[2]);
 for(int k=0;k<3;k++){var foot=profile.crystalAnchors[k];for(int j=0;j<2;j++){var t=root.Find("Approach crystal - "+k+" - "+j);var mesh=t.GetComponent<MeshFilter>().sharedMesh;float scale=profile.crystalHeights[k]*(j==0?1:.5f)/mesh.bounds.size.y;t.localScale=Vector3.one*scale;t.position=foot+new Vector3(j*.4f,-mesh.bounds.min.y*scale,j*.15f);}if(k>0)root.Find("Approach landing light - no shadows "+k).position=foot+Vector3.up*1.2f;}
 var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var guidance=story.player.GetComponent<CombatSurvival>().encounter.atmosphere.nightGuidance;
 var pair=guidance.crystals.Where(x=>x!=null&&x.name=="Bank crystal - destination glow").Reverse().Take(2).Reverse().ToArray();var ids=File.ReadAllLines(O+"/changed.txt").ToList();
 // Keep the accepted, genuinely supported final-water location; make its silhouette taller.
 for(int j=0;j<2;j++){var t=pair[j].transform;var mesh=pair[j].GetComponent<MeshFilter>().sharedMesh;float scale=2.6f*(j==0?1:.5f)/mesh.bounds.size.y;t.localScale=Vector3.one*scale;t.localPosition=new Vector3(41+j*.42f,45.9f-mesh.bounds.min.y*scale,117.50001f+j*.2f);Track(t,ids);}
 guidance.trailLights[7].transform.localPosition=new Vector3(41,47.229996f,117.50001f);ids.Remove("99031334");File.WriteAllLines(O+"/changed.txt",ids.Distinct());
 File.WriteAllText(O+"/visible-landings.txt","Crevice eye="+CreviceEye+" western="+profile.crystalAnchors[1]+" height="+profile.crystalHeights[1]+" saddle="+profile.crystalAnchors[2]+" height="+profile.crystalHeights[2]+" final water crystal="+pair[0].transform.position+" height=2.6; original final-light position retained.");
 EditorUtility.SetDirty(profile);AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());Terrain04CValidation.CheckGuidance();Capture();
 }
 public static void RefineAndValidate(){RefineGuidance();Terrain04CValidation.Run();Capture();}
 public static void EvidenceAndPlay(){Capture();Terrain04CPlaySmoke.Start();}
 public static void ValidateAndCapture(){Terrain04CValidation.Run();Capture();}
 public static void Capture(){
 var s=Terrain03C.Setup();var e=s.player.GetComponent<CombatSurvival>().encounter;var cam=new GameObject("Temporary Terrain04C evidence camera").AddComponent<Camera>();cam.fieldOfView=65;cam.farClipPlane=400;
 cam.transform.position=CreviceEye;var route=AssetDatabase.LoadAssetAtPath<Terrain04CRouteProfile>(Folder+"/Route profile.asset");cam.transform.LookAt(route.crystalAnchors[1]+Vector3.up);Narrative01Evidence.Capture(cam,O+"/01-upper-lake-approach-day.png");
 cam.transform.position=new Vector3(10,53,88);cam.transform.LookAt(new Vector3(34,39,107));Narrative01Evidence.Capture(cam,O+"/02-fountain-route-overview.png");e.atmosphere.Apply(1);
 cam.transform.position=CreviceEye;cam.transform.LookAt(route.crystalAnchors[1]+Vector3.up);Narrative01Evidence.Capture(cam,O+"/01-upper-lake-approach-night.png");
 cam.transform.position=ShoulderEye;cam.transform.LookAt(route.crystalAnchors[2]+Vector3.up*1.3f);Narrative01Evidence.Capture(cam,O+"/03-shoulder-to-saddle-night.png");e.atmosphere.Apply(0);UnityEngine.Object.DestroyImmediate(cam.gameObject);
 s=Terrain03C.Setup();e=s.player.GetComponent<CombatSurvival>().encounter;Set(e,"HasBegun",true);Set(e,"Running",true);Set(e,"Stage",WitheredEncounter.EncounterStage.Pursuit);var g=e.population.First(x=>x.meleeVariant==FireGhoul.MeleeVariant.Standard);g.gameObject.SetActive(true);g.Initialize();var start=new Vector3(16,7.1f,12);g.PlaceWaiting(start,Quaternion.identity);Set(g,"RemainingHealth",27f);Motion(s,g,Vector3.left*10,1f/60);
 var rem=e.remains;rem.Simulate(.25f);cam=new GameObject("Temporary wooden fragmentation evidence").AddComponent<Camera>();cam.fieldOfView=60;cam.farClipPlane=300;cam.transform.position=start+new Vector3(-2,3.6f,-6.5f);cam.transform.LookAt(start+new Vector3(-2,1.15f,0));Narrative01Evidence.Capture(cam,O+"/04-fragmentation-in-flight.png");rem.Simulate(1);Narrative01Evidence.Capture(cam,O+"/05-settled-wooden-remains.png");UnityEngine.Object.DestroyImmediate(cam.gameObject);
 File.WriteAllText(O+"/evidence.txt","Native scene views, arranged cameras and fatal strike against an actor with27 remaining health; not human freehand gameplay. Flight/settling are the actual pooled remains simulation. Evidence scene was not saved.");
 }

 }
}
