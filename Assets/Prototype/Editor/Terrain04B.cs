using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor.SceneManagement;
using UnityEditor;
using System.Collections.Generic;
namespace Aquarius.Prototype.Editor {
 public static class Terrain04B {
 public const string O="Builds/Terrain04B";
 public static void Inspect(){Directory.CreateDirectory(O);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var lines=new System.Collections.Generic.List<string>();
 foreach(var source in s.bending.additionalSources.Where(x=>x!=null&&x.isActiveAndEnabled))lines.Add("SOURCE "+source.name+" "+source.transform.position+" bounds="+source.waterSurfaceRenderer.bounds);
 foreach(var z in new[]{18f,24f,32f,40f,48f,54f,64f,76f,84f,92f,98f,104f,112f,118f})foreach(var x in new[]{-10f,0f,10f,18f,26f,34f,42f}){
 var hits=Physics.RaycastAll(new Vector3(x,150,z),Vector3.down,300,~0,QueryTriggerInteraction.Ignore).Where(h=>h.collider.GetComponentInParent<FireGhoul>()==null&&h.collider.GetComponentInParent<FirstPersonMotor>()==null).OrderBy(h=>h.distance).ToArray();if(hits.Length==0)continue;var h=hits[0];lines.Add("GROUND "+x+","+z+" "+h.point+" slope="+Vector3.Angle(h.normal,Vector3.up).ToString("F1")+" "+h.collider.name);}
 File.WriteAllLines(O+"/inspection.txt",lines);}

 public static void Apply(){
 Directory.CreateDirectory(O);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=story.player.GetComponent<CombatSurvival>().encounter;
 if(e.journey!=null)throw new Exception("Journey already authored; preserve human edits.");
 var root=new GameObject("Terrain04B - staged Chapter I encounters");var journey=root.AddComponent<WitheredJourney>();journey.encounter=e;e.journey=journey;
 var names=new[]{"03 Lower shore - first emergence","05 Middle lake - contested bank","07 Upper lake - demanding combat","08 Fountain foot - escape pressure"};
 var centres=new[]{new Vector3(12,10,16),new Vector3(13,13,39),new Vector3(10,26,81),new Vector3(31,35.5f,108)};
 var sizes=new[]{new Vector3(42,24,24),new Vector3(56,28,22),new Vector3(64,28,24),new Vector3(42,23,28)};
 var pursuits=new[]{new Bounds(new Vector3(12,10,15),new Vector3(48,28,28)),new Bounds(new Vector3(10,14,39),new Vector3(60,32,25)),new Bounds(new Vector3(10,26,82),new Vector3(68,30,25)),new Bounds(new Vector3(35,35.5f,112),new Vector3(62,23,42))};
 Vector2[][] points={new[]{new Vector2(16,12),new Vector2(12,20),new Vector2(20,21),new Vector2(18,8)},new[]{new Vector2(14,30),new Vector2(10,41),new Vector2(21,46),new Vector2(12,43),new Vector2(26,35)},new[]{new Vector2(0,76),new Vector2(0,84),new Vector2(10,88),new Vector2(16,91),new Vector2(6,84),new Vector2(10,73)},new[]{new Vector2(18,104),new Vector2(30,98),new Vector2(34,108),new Vector2(26,110),new Vector2(16,99),new Vector2(36,98),new Vector2(40,115),new Vector2(32,116),new Vector2(47,116),new Vector2(53,105)}};
 int[] initial={2,3,4,7},preplaced={0,2,2,3},large={0,1,1,2};float[] maxY={16,18,33,46.5f};var regions=new List<WitheredJourney.Region>();var report=new List<string>();
 for(int i=0;i<names.Length;i++){
 var group=new GameObject(names[i]);group.transform.SetParent(root.transform,false);var posts=new List<Transform>();
 foreach(var point in points[i]){var feet=FindPost(point,maxY[i],story);var post=new GameObject("Supported arrival post "+posts.Count);post.transform.SetParent(group.transform,false);post.transform.position=feet;post.transform.LookAt(new Vector3(centres[i].x,feet.y,centres[i].z));posts.Add(post.transform);report.Add(names[i]+" POST "+feet);}
 regions.Add(new WitheredJourney.Region{name=names[i],activity=i==3?WitheredJourney.Activity.Escape:WitheredJourney.Activity.Combat,triggerArea=new Bounds(centres[i],sizes[i]),pursuitArea=pursuits[i],posts=posts.ToArray(),preplaced=preplaced[i],largePreplaced=large[i],initialCount=initial[i],totalBudget=i==3?14:initial[i],maximumAlive=i==3?10:initial[i],deployInterval=i==3?1.4f:2,reinforcementInterval=6,cliffEntries=i==3?new[]{8,9}:new int[0]});
 }
 journey.regions=regions.ToArray();var changed=new List<string>();foreach(var g in e.population){g.strongLiquidDamage=45;g.powerfulLiquidDamage=65;g.powerfulWaterSpeed=10;g.launchSpeedThreshold=8.5f;g.launchLift=5.8f;g.airborneDrag=1.5f;Track(g,changed);}Track(e,changed);
 EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());File.WriteAllLines(O+"/changed.txt",changed);File.WriteAllLines(O+"/posts.txt",report);
 Terrain04BValidation.Run();
 }

 public static void EvidenceAndPlay(){Capture();Terrain04BPlaySmoke.Start();}
 public static void FinalFocusedAndEvidence(){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var j=UnityEngine.Object.FindFirstObjectByType<WitheredJourney>();EditorUtility.SetDirty(j);EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());Terrain04BValidation.Run();Capture();}
 public static void Capture(){
 var s=Terrain03C.Setup();var e=s.player.GetComponent<CombatSurvival>().encounter;e.GetType().GetProperty("HasBegun").SetValue(e,true);e.GetType().GetProperty("Running").SetValue(e,true);e.GetType().GetProperty("Stage").SetValue(e,WitheredEncounter.EncounterStage.Pursuit);
 Terrain03C.Pose(s,new Vector3(7,.05f,-26),new Vector3(7,5,20));e.journey.BeginJourney();
 var playerPoints=new[]{new Vector3(-3,9,15),new Vector3(-10,8,40),new Vector3(-9,24,80),new Vector3(22,31.05f,101)};
 foreach(var p in playerPoints){Terrain03C.Pose(s,p,p+Vector3.forward*10);for(int k=0;k<1100;k++){e.Simulate(1f/60);foreach(var g in e.population)if(g.gameObject.activeSelf&&g.Arriving)g.Simulate(1f/60);}}
 var cam=new GameObject("Temporary Terrain04B evidence camera").AddComponent<Camera>();cam.fieldOfView=65;cam.farClipPlane=400;
 Vector3[] from={new Vector3(27,22,0),new Vector3(-6,35,43),new Vector3(-12,39,68),new Vector3(10,53,88)};Vector3[] to={new Vector3(16,7,17),new Vector3(-6,17,60),new Vector3(13,25,82),new Vector3(34,39,107)};
 string[] files={"01-lower-emergence","02-quiet-gully","03-upper-lake","04-fountain-approach"};for(int k=0;k<files.Length;k++){cam.transform.position=from[k];cam.transform.LookAt(to[k]);Narrative01Evidence.Capture(cam,O+"/"+files[k]+".png");}
 var actor=e.population.First(g=>g.meleeVariant==FireGhoul.MeleeVariant.Standard);var start=e.journey.regions[0].posts[0].position;actor.PlaceWaiting(start,Quaternion.identity);var water=s.bending.water;water.ResetWater();water.AddControlledWater(32,start+Vector3.up);var drops=(List<WaterStream.Droplet>)water.Droplets;for(int k=0;k<drops.Count;k++){var d=drops[k];d.position=start+Vector3.up;d.velocity=Vector3.left*10;d.incomingVelocity=Vector3.zero;drops[k]=d;}actor.Simulate(1f/60);water.ResetWater();for(int k=0;k<13;k++){actor.Simulate(1f/60);actor.appearance.Animate(1f/60);}cam.transform.position=start+new Vector3(-2,3.8f,-6);cam.transform.LookAt(actor.transform.position+Vector3.up*.7f);Narrative01Evidence.Capture(cam,O+"/05-native-water-launch.png");
 File.WriteAllText(O+"/evidence.txt","Saved-scene native renders with scheduled/arranged actors; not human freehand gameplay or FPS measurement. Launch frame uses real water motion sampling and CharacterController integration. Region counts="+string.Join(",",Enumerable.Range(0,4).Select(k=>e.journey.Alive(k).ToString()))+". Temporary evidence scene was not saved.");UnityEngine.Object.DestroyImmediate(cam.gameObject);
 }
 static void Track(UnityEngine.Object o,List<string> ids){EditorUtility.SetDirty(o);ids.Add(unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId).ToString());}
 static Vector3 FindPost(Vector2 desired,float maxY,CavernRescueOnboarding story){
 for(int attempt=0;attempt<33;attempt++){
 var offset=attempt==0?Vector2.zero:new Vector2(Mathf.Cos((attempt-1)*Mathf.PI/4),Mathf.Sin((attempt-1)*Mathf.PI/4))*(1+(attempt-1)/8)*1.5f;
 var p=desired+offset;var hits=Physics.RaycastAll(new Vector3(p.x,120,p.y),Vector3.down,200,~0,QueryTriggerInteraction.Ignore).Where(h=>h.collider.GetComponentInParent<FireGhoul>()==null&&h.collider.GetComponentInParent<FirstPersonMotor>()==null).OrderBy(h=>h.distance).ToArray();if(hits.Length==0)continue;var h=hits[0];if(h.normal.y<.65f||h.point.y>maxY)continue;var feet=h.point+Vector3.up*.03f;
 if(story.player.GetComponent<CombatSurvival>().encounter.atmosphere.Contains(feet)||story.fountainChapter.Contains(feet))continue;
 if(Physics.CheckCapsule(feet+Vector3.up*.63f,feet+Vector3.up*2.15f,.52f,~0,QueryTriggerInteraction.Ignore))continue;
 bool wet=false;foreach(var source in story.bending.additionalSources)if(source!=null&&source.isActiveAndEnabled&&source.TryPick(new Ray(feet+Vector3.up*3,Vector3.down),3.35f,out float d)&&d<3.12f){wet=true;break;}if(wet)continue;
 return feet;
 }throw new Exception("No clear dry supported post near "+desired+" below"+maxY);
 }
 }
}
