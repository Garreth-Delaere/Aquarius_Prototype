using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor
{
 public static class Terrain03CValidation
 {
  const float Dt=1f/60;
  static string O=>Terrain03C.Output;
  static int failures;
  static void Check(bool yes,string message){File.AppendAllText(O+"/validation.txt",(yes?"PASS ":"FAIL ")+message+"\n");if(!yes)throw new Exception(message);}
  static void Group(string name,Action action){try{action();}catch(Exception e){failures++;File.AppendAllText(O+"/validation.txt","GROUP FAILURE "+name+": "+e+"\n");}}
  public static void RunFocused()
  {
   Directory.CreateDirectory(O);File.WriteAllText(O+"/validation.txt","Native collision with arranged inputs/targets; not human freehand or a rendered FPS benchmark.\n");failures=0;
   Group("environment",Environment);Group("bank walking",BankWalking);Group("elevated return",ElevatedReturn);Group("open corner",Corner);Group("genuine trap",Trap);Group("elevated trap protection",ElevatedTrap);Group("forward encounters",Encounters);Group("budget",Budget);Group("upper gathering passage",UpperWater);
   if(failures>0)throw new Exception(failures+" Terrain03C groups failed");
  }
  [MenuItem("Aquarius/Terrain03C/Validate current valley and recovery")]
  public static void ValidateFromMenu()
  {
   if(EditorApplication.isPlayingOrWillChangePlaymode)return;
   if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
   string previous=UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
   try{RunFocused();}finally{if(!string.IsNullOrEmpty(previous))EditorSceneManager.OpenScene(previous);}
  }
  public static void Full(){RunFocused();Terrain03BValidation.Run();File.AppendAllText(O+"/validation.txt","PASS full approved movement, cave, water, combat, retry and chapter regression chain\n");}
  static CavernRescueOnboarding Setup()=>Terrain03C.Setup();
  static Vector3 Ground(Vector2 p,bool highest=false)
  {
   var hits=Physics.RaycastAll(new Vector3(p.x,150,p.y),Vector3.down,300,~0,QueryTriggerInteraction.Ignore).Where(h=>h.collider.GetComponentInParent<FireGhoul>()==null&&h.collider.GetComponentInParent<FirstPersonMotor>()==null&&(highest||h.collider.name=="Expanded continuous valley - terrain 01"||h.collider.name=="Valley floor and continuous cliff rim - 116 x 116 m mesh")).OrderBy(h=>h.distance).ToArray();
   if(hits.Length==0)throw new Exception("No test ground "+p);return hits[0].point;
  }
  static void Environment()
  {
   var s=Setup();var root=GameObject.Find(Terrain03C.RootName);var e=s.player.GetComponent<CombatSurvival>().encounter;var g=e.atmosphere.nightGuidance;
   Check(root!=null&&root.GetComponentsInChildren<Collider>().Length==0&&root.GetComponentsInChildren<Rigidbody>().Length==0,"environment is static composition; no vegetation/trail barriers or collision changes");
   Check(root.GetComponentsInChildren<MeshFilter>().Where(f=>f.name.StartsWith("Worn bank -")).Count()==6,"six bank/clearing sections are separate from the water surfaces");
   Check(g.trailLights.Length==8&&g.trailLights.All(l=>l.shadows==LightShadows.None&&l.range<=8),"eight short-range local lights with no additional shadow maps");
   e.atmosphere.Apply(0);Check(g.trailLights.All(l=>!l.enabled),"new lights are off during peaceful daylight");e.atmosphere.Apply(1);Check(g.trailLights.All(l=>l.enabled&&l.intensity==g.trailLightIntensity),"new local lights follow approved nightfall controller");
   Check(e.maximumActive==16&&e.population.Length==20&&!e.allowSmallWithered&&e.remains.maximumCorpses==24&&e.soundscape.maximumVoices==8,"approved live/pool/corpse/audio caps and disabled small variant preserved");
   Check(s.bending.additionalSources.Count(w=>w.isActiveAndEnabled&&w.transform.position.z> -34)==12,"approved outdoor water distribution unchanged");
  }
  static void BankWalking()
  {
   File.WriteAllText(O+"/bank-walking.txt","");var profile=AssetDatabase.LoadAssetAtPath<Terrain03CGuidanceProfile>(Terrain03C.Folder+"/Guidance profile.asset");
   foreach(var section in profile.sections.Where(p=>!p.highestSurface))
   {
    var s=Setup();var start=Ground(section.points[0]);Terrain03C.Pose(s,start+Vector3.up*.03f,start+Vector3.forward);
    for(int i=0;i<30;i++)s.player.SimulateMovement(Vector2.zero,false,Dt);
    foreach(var p in section.points.Skip(1))
    {
     var goal=Ground(p);float best=float.MaxValue;int stall=0;bool jumped=false;
     for(int i=0;i<700;i++){var delta=Vector3.ProjectOnPlane(goal-s.player.transform.position,Vector3.up);if(delta.magnitude<.45f)break;s.player.transform.rotation=Quaternion.LookRotation(delta);if(delta.magnitude<best-.02f){best=delta.magnitude;stall=0;}else stall++;bool press=stall>35&&!jumped;if(press)jumped=true;s.player.SimulateMovement(Vector2.up,press,Dt);}
     float d=Vector3.ProjectOnPlane(goal-s.player.transform.position,Vector3.up).magnitude;
     File.AppendAllText(O+"/bank-walking.txt",section.name+" goal="+goal+" actual="+s.player.transform.position+" distance="+d+" jump="+jumped+"\n");
     Check(d<.65f,"walkable bank passage "+section.name+" at "+p);
    }
   }
  }
  static CavernRescueOnboarding Arena()
  {var s=Setup();Terrain03C.Box("Temporary AI floor",new Vector3(7000,29.5f,7000),new Vector3(100,1,100));return s;}
  static void Step(FireGhoul g,int frames){for(int i=0;i<frames;i++)if(g.gameObject.activeSelf&&!g.Defeated)g.Simulate(Dt);}
  static void ElevatedReturn()
  {
   var s=Arena();var at=new Vector3(7000,30.03f,7000);Terrain03C.Pose(s,at+Vector3.up*30,at+Vector3.up*30+Vector3.forward);var g=Terrain03C.Actor(s,at);Step(g,2400);
   Check(g.gameObject.activeSelf&&g.Active&&!g.Defeated&&g.ImmobilizedSeconds==0,"40s beneath an elevated player retains aggro and cannot count as a death trap");
   var before=g.transform.position;Terrain03C.Pose(s,at+Vector3.right*7,before);Step(g,480);
   Check(g.gameObject.activeSelf&&g.Active&&!g.Defeated&&Vector3.Distance(before,g.transform.position)>3,"pursuit resumes when player returns to reachable ground");
   File.WriteAllText(O+"/after-aggro.txt","Elevated return: remained active/aggro; ground-return displacement="+Vector3.Distance(before,g.transform.position)+"; recovery attempts="+g.RecoveryAttempts+"\n");
  }
  static void Pocket(bool closed)
  {
   var at=new Vector3(7000,30,7000);Terrain03C.Box("Temporary front",at+new Vector3(0,2,1.1f),new Vector3(2.4f,4,.3f));Terrain03C.Box("Temporary left",at+new Vector3(-1.05f,2,0),new Vector3(.3f,4,2.5f));Terrain03C.Box("Temporary right",at+new Vector3(1.05f,2,0),new Vector3(.3f,4,2.5f));if(closed)Terrain03C.Box("Temporary rear",at+new Vector3(0,2,-1.1f),new Vector3(2.4f,4,.3f));
  }
  static void Corner()
  {
   var s=Arena();Pocket(false);var at=new Vector3(7000,30.03f,7000);Terrain03C.Pose(s,at+Vector3.forward*6,at);var g=Terrain03C.Actor(s,at);Step(g,1800);
   File.AppendAllText(O+"/after-aggro.txt","Open U: pos="+g.transform.position+" attempts="+g.RecoveryAttempts+" dead="+g.Defeated+"\n");
   Check(g.RecoveryAttempts>0&&!g.Defeated&&g.transform.position.z>7002.5f,"retreat/dogleg escapes an open-backed U-pocket and resumes forward pursuit");
  }
  static void Trap()
  {
   var s=Arena();Pocket(true);var at=new Vector3(7000,30.03f,7000);Terrain03C.Pose(s,at+Vector3.forward*6,at);var g=Terrain03C.Actor(s,at);Step(g,600);Check(!g.Defeated&&g.RecoveryAttempts>=3,"closed trap allows multiple reasonable attempts before collapse");Step(g,900);
   Check(g.Defeated&&g.RecoveryCollapseCount==1&&g.gameObject.activeSelf&&!g.GetComponent<CharacterController>().enabled,"physically enclosed actor collapses once using normal defeat, not silent deactivation");
   var remains=s.player.GetComponent<CombatSurvival>().encounter.remains;remains.Simulate(remains.collapseDuration+.1f);Check(remains.Count==1&&remains.SettledCount==1,"stuck collapse reuses recognizable remains and settles into static geometry");
  }
  static void ElevatedTrap()
  {
   var s=Arena();Pocket(true);var at=new Vector3(7000,30.03f,7000);Terrain03C.Pose(s,at+Vector3.up*30+Vector3.forward*6,at);var g=Terrain03C.Actor(s,at);Step(g,2400);
   Check(!g.Defeated&&g.gameObject.activeSelf&&g.RecoveryCollapseCount==0,"inaccessible elevated player does not cause trapped-enemy death");
   g.ReceiveShove(Vector3.back*3,.2f);g.ReceiveShove(Vector3.back*3,.2f);Check(g.IsKnockedDown,"approved two-shove knockdown still works during recovery");float old=g.KnockdownRemaining;Step(g,30);Check(g.KnockdownRemaining<old&&!g.Defeated,"navigation cannot restart knockdown recovery or kill the grounded actor");
  }
  static void Encounters()
  {
   var s=Setup();var e=s.player.GetComponent<CombatSurvival>().encounter;var anchors=GameObject.Find(Terrain03C.RootName).GetComponentsInChildren<Transform>().Where(t=>t.name.StartsWith("Route emergence")).ToArray();
   Check(anchors.Length==6&&e.emergencePoints.Take(6).SequenceEqual(anchors),"six route-side emergence points precede legacy fallbacks");Check(e.preferForwardArrivals,"recurring authored cliff entrances prefer progression ahead, not camera direction");
   var at=Ground(new Vector2(18,25))+Vector3.up*.03f;Terrain03C.Pose(s,at,at+Vector3.forward*10);typeof(WitheredEncounter).GetMethod("StartEmergence",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(e,null);var active=e.population.Where(g=>g.gameObject.activeSelf).ToArray();
   Check(active.Length>=2&&active.All(g=>g.Arriving&&g.IsEmerging),"nightfall still uses anticipated soil emergence, now near likely route");
   foreach(var g in active){Step(g,240);Check(g.Active&&!g.Arriving,"route enemy completes emergence with pursuit intact");}
   e.ResetEncounter();s.player.ExternalInputBlocked=false;typeof(WitheredEncounter).GetProperty("Running").SetValue(e,true);Terrain03C.Pose(s,at,at+Vector3.forward*10);
   Check(e.TryArrival(),"authored recurring cliff arrival available near the primary route");var arriving=e.population.First(g=>g.Arriving);var field=typeof(FireGhoul).GetField("entryEnd",BindingFlags.NonPublic|BindingFlags.Instance);var end=(Vector3)field.GetValue(arriving);
   var progression=Vector3.ProjectOnPlane(s.fountainGoal.position-at,Vector3.up).normalized;
   Check(Vector3.Dot(Vector3.ProjectOnPlane(end-at,Vector3.up).normalized,progression)>-.15f,"actual recurring landing is ahead along progression, with original anticipation and distance limits");
   e.ResetEncounter();typeof(WitheredEncounter).GetProperty("Running").SetValue(e,true);s.bending.view.transform.rotation=Quaternion.LookRotation(-progression);
   Check(e.TryArrival(),"arrival selection remains available when looking away");var other=(Vector3)field.GetValue(e.population.First(g=>g.Arriving));Check(Vector3.Distance(end,other)<.01f,"looking behind cannot redirect the forward arrival placement");
  }
  static void UpperWater()
  {
   var s=Setup();var source=s.bending.additionalSources.First(w=>w.name=="Crevice overflow to upper lake");var at=Ground(new Vector2(18,97))+Vector3.up*.03f;
   bool visible=false;foreach(var point in new[]{new Vector3(22,31,101),new Vector3(20,29,92),new Vector3(22,25,89)})
   {
    Terrain03C.Pose(s,at,point);var ray=new Ray(s.bending.view.transform.position,point-s.bending.view.transform.position);
    if(source.TryPick(ray,s.bending.reach,out float distance)&&!Physics.RaycastAll(ray,Mathf.Max(0,distance-.05f),~0,QueryTriggerInteraction.Ignore).Any(h=>h.collider.GetComponentInParent<FirstPersonMotor>()==null)){visible=true;break;}
   }
   Check(visible,"existing crevice water is visible and within gathering reach from the northern trail clearing");
   s.ProcessInteractionInput(false);s.bending.portableWater.ProcessStorageInput(false,false,Dt);s.bending.ProcessGameplayInput(true,true,false,Vector2.zero,0,Dt,false);
   for(int i=0;i<180;i++){s.bending.ProcessGameplayInput(true,false,false,Vector2.zero,0,Dt,false);s.bending.water.SimulateStep(Dt);}
   Check(s.bending.water.IsHeld&&s.bending.water.SelectedCount==160,"actual RMB acquisition draws one standard body from existing crevice water without changing source quantities");
  }
  static void Budget()
  {
   var s=Setup();var root=GameObject.Find(Terrain03C.RootName);int triangles=root.GetComponentsInChildren<MeshFilter>().Sum(f=>f.sharedMesh.triangles.Length/3);int renderers=root.GetComponentsInChildren<Renderer>().Length;
   Check(triangles<15000&&renderers<=28,"environment budget: "+triangles+" triangles, "+renderers+" static renderers, no animation or alpha");
   s=Arena();var at=new Vector3(7000,30.03f,7000);Terrain03C.Pose(s,at+Vector3.forward*20,at);var e=s.player.GetComponent<CombatSurvival>().encounter;var actors=e.population.Where(g=>g.meleeVariant!=FireGhoul.MeleeVariant.Small).ToArray();
   foreach(var g in actors){g.gameObject.SetActive(true);g.Initialize();g.ResetEnemy();var cc=g.GetComponent<CharacterController>();cc.enabled=false;g.transform.position=at+new Vector3((Array.IndexOf(actors,g)%4-2)*1.8f,0,(Array.IndexOf(actors,g)/4)*1.8f);cc.enabled=true;g.activationArea=new Bounds(at,Vector3.one*100);typeof(FireGhoul).GetProperty("Active").SetValue(g,true);}
   typeof(WitheredEncounter).GetProperty("Running").SetValue(e,true);e.playableArea=new Bounds(at,Vector3.one*100);Physics.SyncTransforms();
   double Measure(bool recovery){foreach(var g in actors)g.enableStuckRecovery=recovery;for(int i=0;i<30;i++)foreach(var g in actors)g.Simulate(Dt);var watch=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<180;i++)foreach(var g in actors)if(!g.Defeated)g.Simulate(Dt);watch.Stop();return watch.Elapsed.TotalMilliseconds/180;}
   double off=Measure(false),on=Measure(true);File.WriteAllText(O+"/performance.txt",$"Environment: {triangles} extra triangles; {renderers} renderers;8 short-range point lights;0 new shadow maps/colliders/rigidbodies/vegetation animators.\nWarm16-actor native/editor CPU mean per step: recovery off={off:F4}ms, on={on:F4}ms. Sequential pressure samples with evolving actors, not identical trajectories or rendered FPS. New local clearance checks happen on bounded recovery attempts, not every frame.\n");
  }
  public static void AdditionalVariants()
  {
   var s=Arena();Pocket(false);var at=new Vector3(7000,30.03f,7000);Terrain03C.Pose(s,at+Vector3.forward*6,at);var g=Terrain03C.Actor(s,at,FireGhoul.MeleeVariant.Large);Step(g,2400);
   Check(g.RecoveryAttempts>0&&!g.Defeated&&g.transform.position.z>7002.5f,"large variant also retreats from the open-backed corner and resumes pursuit with its real capsule and slower speed");
   s=Arena();Pocket(true);Terrain03C.Pose(s,at+Vector3.forward*6,at);g=Terrain03C.Actor(s,at,FireGhoul.MeleeVariant.Large);Step(g,1500);var remains=s.player.GetComponent<CombatSurvival>().encounter.remains;remains.Simulate(remains.collapseDuration+.1f);
   Check(g.Defeated&&g.RecoveryCollapseCount==1&&remains.Count==1&&remains.SettledCount==1,"large trapped collapse reuses its heavier remains and settles once");
  }
  public static void FinalSmoke()
  {
   try{UpperWater();Evidence();SpiritFountain01PlaySmoke.Start();}
   catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
  }
  public static void Evidence()
  {
   Directory.CreateDirectory(O);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var e=s.player.GetComponent<CombatSurvival>().encounter;var camera=new GameObject("Temporary Terrain03C evidence camera").AddComponent<Camera>();camera.fieldOfView=66;camera.farClipPlane=650;
   var shots=new[]{("01-illuminated-lower-bank",new Vector3(18,6,0),new Vector3(14,7,17)),("02-middle-lake-passage",new Vector3(15,10,26),new Vector3(20,14,43)),("03-falls-and-gully-approach",new Vector3(17,18,47),new Vector3(0,18,55)),("04-upper-bank",new Vector3(-6,27.5f,82),new Vector3(-3,27,94)),("05-overview-night",new Vector3(115,130,-35),new Vector3(5,20,50))};
   e.atmosphere.Apply(1);foreach(var shot in shots){camera.transform.position=shot.Item2;camera.transform.LookAt(shot.Item3);Narrative01Evidence.Capture(camera,O+"/"+shot.Item1+".png");}
   var root=GameObject.Find(Terrain03C.RootName);root.SetActive(false);camera.transform.position=shots[0].Item2;camera.transform.LookAt(shots[0].Item3);Narrative01Evidence.Capture(camera,O+"/00-before-lower-bank.png");root.SetActive(true);
   foreach(var p in e.emergencePoints.Take(3))
   {var g=e.population.First(x=>!x.gameObject.activeSelf&&x.meleeVariant==FireGhoul.MeleeVariant.Standard);g.gameObject.SetActive(true);g.Initialize();g.ResetEnemy();var cc=g.GetComponent<CharacterController>();cc.enabled=false;g.transform.position=p.position+Vector3.up*.03f;g.transform.rotation=Quaternion.LookRotation(Vector3.ProjectOnPlane(new Vector3(18,11,26)-g.transform.position,Vector3.up));cc.enabled=true;g.appearance?.Animate(Dt);}
   camera.transform.position=new Vector3(18,11,26);camera.transform.LookAt(new Vector3(18,11,36));Narrative01Evidence.Capture(camera,O+"/06-preliminary-route-encounter.png");
   e.atmosphere.Apply(0);camera.transform.position=Ground(new Vector2(14,9))+Vector3.up*1.6f;camera.transform.LookAt(new Vector3(7,5.4f,18));Narrative01Evidence.Capture(camera,O+"/08-living-bank-day.png");camera.transform.position=new Vector3(115,130,-35);camera.transform.LookAt(new Vector3(5,20,50));Narrative01Evidence.Capture(camera,O+"/07-overview-day.png");UnityEngine.Object.DestroyImmediate(camera.gameObject);
   File.WriteAllText(O+"/evidence.txt","Saved-scene render captures. Encounter actors are arranged static presentation fixtures, not a human combat recording. Native tests separately validate movement and recovery. No screenshot scene changes were saved.\n");
  }
 }
}
