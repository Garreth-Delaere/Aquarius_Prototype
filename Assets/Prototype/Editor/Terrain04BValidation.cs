using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor {
 public static class Terrain04BValidation {
 const float Dt=1f/60;const string O=Terrain04B.O;
 static void Check(bool yes,string message){File.AppendAllText(O+"/validation.txt",(yes?"PASS ":"FAIL ")+message+"\n");if(!yes)throw new Exception(message);}
 static void Set(object o,string name,object value)=>o.GetType().GetProperty(name).SetValue(o,value);
 static void Invoke(Type t,string name,params object[] args)=>t.GetMethod(name,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,args);
 static CavernRescueOnboarding Arena(){var s=Terrain03C.Setup();Terrain03C.Box("04B collision test floor",new Vector3(7000,29.5f,7000),new Vector3(100,1,100));Terrain03C.Pose(s,new Vector3(7000,30.03f,6990),new Vector3(7000,31,7000));return s;}
 static void Motion(CavernRescueOnboarding s,FireGhoul g,Vector3 velocity,float seconds,float dt){for(int i=0;i<Mathf.CeilToInt(seconds/dt)&&!g.Defeated;i++){Invoke(typeof(Combat04Task04BValidation),"Motion",s.bending.water,g,velocity);g.Simulate(dt);}}
 static void Step(FireGhoul g,float seconds,float dt=Dt){for(int i=0;i<Mathf.CeilToInt(seconds/dt)&&!g.Defeated;i++)g.Simulate(dt);}
 static WitheredEncounter Encounter(CavernRescueOnboarding s)=>s.player.GetComponent<CombatSurvival>().encounter;
 static CavernRescueOnboarding Journey(){var s=Terrain03C.Setup();var e=Encounter(s);Set(e,"HasBegun",true);Set(e,"Stage",WitheredEncounter.EncounterStage.Pursuit);Set(e,"Running",true);Pose(s,new Vector3(7,.05f,-26));e.journey.BeginJourney();return s;}
 static void Pose(CavernRescueOnboarding s,Vector3 p)=>Terrain03C.Pose(s,p,p+Vector3.forward*10+Vector3.up);
 static void Kill(WitheredEncounter e,int region){foreach(var g in e.population.Where(x=>x.gameObject.activeSelf&&!x.Defeated).ToArray())if(e.journey.regions[region].pursuitArea.Contains(g.transform.position)){Set(g,"RemainingHealth",0f);typeof(FireGhoul).GetMethod("Defeat",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(g,new object[]{g.transform.position});g.Simulate(1.2f);}}
 static void Tick(WitheredEncounter e,float seconds){for(int i=0;i<Mathf.CeilToInt(seconds/Dt);i++){e.Simulate(Dt);foreach(var g in e.population)if(g.gameObject.activeSelf&&g.Arriving)g.Simulate(Dt);}}
 public static void Diagnose(){Directory.CreateDirectory(O);BypassAndReacquire();}
 public static void Run(){Directory.CreateDirectory(O);File.WriteAllText(O+"/validation.txt","Terrain04B Unity-native collision and scheduled encounters; arranged input/velocities, not human freehand or rendered FPS.\n");
 foreach(float dt in new[]{1f/30,1f/60,1f/144}){
 foreach(var kind in new[]{FireGhoul.MeleeVariant.Standard,FireGhoul.MeleeVariant.Large}){var s=Arena();var g=Terrain03C.Actor(s,new Vector3(7000,30.03f,7000),kind);int hits=kind==FireGhoul.MeleeVariant.Standard?3:4;for(int i=0;i<hits;i++){Motion(s,g,(i%2==0?Vector3.right:Vector3.left)*6,.16f,dt);if(i<hits-1)Check(!g.Defeated,kind+" survives solid hit "+(i+1)+" at "+1/dt+"Hz");}Check(g.Defeated&&g.LiquidDamageCount==hits,kind+" defeats after "+hits+" solid strikes");}
 float standardHeight=0,largeHeight=0;
 foreach(var kind in new[]{FireGhoul.MeleeVariant.Standard,FireGhoul.MeleeVariant.Large}){var s=Arena();var start=new Vector3(7000,30.03f,7000);var g=Terrain03C.Actor(s,start,kind);Motion(s,g,Vector3.right*10,dt,dt);Check(g.IsWaterborne&&g.WaterLaunchCount==1&&!g.Defeated,kind+" strong strike starts a real airborne survivor");s.bending.water.ResetWater();float peak=g.transform.position.y;int attacks=g.AttackCount;
 for(int i=0;i<Mathf.CeilToInt(2.5f/dt)&&g.WaterLandingCount==0;i++){g.Simulate(dt);peak=Mathf.Max(peak,g.transform.position.y);CheckNoNaN(g);}
 float height=peak-start.y;if(kind==FireGhoul.MeleeVariant.Standard)standardHeight=height;else largeHeight=height;
 Check(g.WaterLandingCount==1&&!g.IsWaterborne&&height>.25f&&height<1.6f,kind+" bounded flight lands; height="+height.ToString("F2"));Check(g.transform.position.x-start.x>(kind==FireGhoul.MeleeVariant.Standard?3:1.5f),kind+" travels horizontally through native capsule collision");Check(g.AttackCount==attacks&&g.RemainingHealth==g.health-65,"no airborne attack or added terrain collision damage");Step(g,1.3f,dt);Check(!g.IsRecoveringFromFall,"landing recovery finishes and control returns");}
 Check(largeHeight<standardHeight,"large retains heavier launch response at "+1/dt+"Hz");
 }
 {var s=Arena();var g=Terrain03C.Actor(s,new Vector3(7000,30.03f,7000));Motion(s,g,Vector3.right*2,1,Dt);Check(g.RemainingHealth==100,"passive slow overlap remains damage-free");Motion(s,g,Vector3.right*6,.7f,Dt);Check(g.LiquidDamageCount==1,"same-direction fast overlap remains one strike");}
 {var s=Arena();var g=Terrain03C.Actor(s,new Vector3(7000,30.03f,7000));Terrain03C.Box("Launch obstacle",new Vector3(7002,32,7000),new Vector3(.35f,4,8));Motion(s,g,Vector3.right*10,Dt,Dt);s.bending.water.ResetWater();Step(g,3);Check(!g.IsWaterborne&&g.WaterLandingCount==1&&g.RemainingHealth==35,"wall-obstructed launch lands safely without environment damage");}
 {var s=Arena();var g=Terrain03C.Actor(s,new Vector3(7000,30.03f,7000));Motion(s,g,Vector3.right*10,Dt,Dt);s.bending.water.ResetWater();Invoke(typeof(Combat05BValidation),"Freeze",s,g);var at=g.transform.position;Step(g,.5f);Check(g.IsFrozen&&g.transform.position==at&&g.RemainingHealth==35,"tactical freeze immobilizes airborne enemy without damage");foreach(var ice in s.bending.water.FrozenStructures.ToArray())s.bending.water.Melt(ice);Step(g,3);Check(!g.IsFrozen&&!g.IsWaterborne&&g.WaterLandingCount==1,"melting restores gravity and landing recovery");g.ResetEnemy();Check(!g.IsWaterborne&&g.WaterLaunchCount==0&&!g.IsFrozen,"pool/reset clears launch and freezing states");}
 {var s=Arena();var g=Terrain03C.Actor(s,new Vector3(7000,30.03f,7000));Motion(s,g,Vector3.right*10,.17f,Dt);Motion(s,g,Vector3.left*6,.16f,Dt);Check(g.Defeated&&!g.IsWaterborne&&Encounter(s).remains.Count==1&&g.HardImpactCount==2,"fatal midair follow-up preserves hard-hit feedback and persistent remains");}
 Distribution();BypassAndReacquire();
 Directory.CreateDirectory(Combat04Task04D.Output);Invoke(typeof(Combat04Task04DValidation),"Fainting");Invoke(typeof(Combat04Task04DValidation),"Repeat");Check(true,"native fainting and five repeated retries preserve progression/time/audio/gourd");
 Directory.CreateDirectory(SpiritFountain01.Output);Invoke(typeof(SpiritFountain01Validation),"Sanctuary");Invoke(typeof(SpiritFountain01Validation),"Ending",Dt);Check(true,"fountain sanctuary and complete narrative conclusion preserved");
 SpiritFountain01Validation.AscentOnly();Check(true,"existing final ascent remains achievable with real constructed ice");
 Invoke(typeof(Terrain03Validation),"Gully");Check(true,"interrupted trail ice bridge and forgiving recovery remain functional");
 Directory.CreateDirectory(Combat04Task04B.Output);Invoke(typeof(Combat04Task04BValidation),"Shoves");Check(true,"approved two-shove and cooldown behaviour retained");
 }
 static void CheckNoNaN(FireGhoul g){if(float.IsNaN(g.transform.position.x)||float.IsNaN(g.transform.position.y))throw new Exception("invalid flight coordinates");}
 static void Distribution(){
 var s=Journey();var e=Encounter(s);var j=e.journey;Check(j.regions.Length==4&&j.regions.Take(3).All(r=>r.totalBudget==r.initialCount)&&j.regions[3].activity==WitheredJourney.Activity.Escape,"three finite combat groups and one selective escape encounter");Check(j.StandingCount>0&&e.ActiveCount<=e.maximumActive,"offscreen predetermined presence uses existing bounded pool");
 foreach(var r in j.regions)foreach(var p in r.posts){Check(Physics.Raycast(p.position+Vector3.up*.5f,Vector3.down,out var h,1)&&h.normal.y>=.6f,"supported arrival: "+r.name+" "+p.position);Check(!e.atmosphere.Contains(p.position)&&!e.fountain.Contains(p.position),"post respects lake and fountain sanctuaries");}
 Pose(s,new Vector3(-3,9,15));Tick(e,12);Check(j.Emitted(0)==2,"first emergence deploys a finite two-enemy group");Kill(e,0);Tick(e,90);Check(j.Alive(0)==0&&j.Emitted(0)==2,"cleared ordinary encounter stays clear without replacements");int before=j.TotalEmitted;Pose(s,Terrain02.Top(-6,59)+Vector3.up*.03f);Tick(e,60);Check(j.CurrentRegion==-1&&j.TotalEmitted==before,"dry-gully traversal/recovery schedules no enemies for sixty seconds");
 Pose(s,new Vector3(22,31.05f,101));Tick(e,32);Check(j.Alive(3)>=7&&j.Alive(3)<=10&&e.ActiveCount<=16,"substantial bounded fountain-foot pressure reaches "+j.Alive(3)+" actors");Check(j.Emitted(3)<=14,"escape reinforcements have a finite fourteen-arrival budget");
 foreach(var g in e.population.Where(x=>x.gameObject.activeSelf&&!x.Defeated)){var target=j.PursuitTarget(g,s.player.transform.position);if(!j.IsEngaged(g))Check(Vector3.Distance(target,s.player.transform.position)>10,"earlier group returns locally instead of joining final horde");}
 before=j.TotalEmitted;Pose(s,s.fountainGoal.position+Vector3.up*.05f);Tick(e,30);Check(j.CurrentRegion==-1&&j.TotalEmitted==before,"reinforcements stop on the elevated final ascent/sanctuary");
 e.ResetEncounter(true);Check(!j.Started&&j.TotalEmitted==0&&e.ActiveCount==0,"retry clears scheduling and active actors without onboarding replay");e.ResetEncounter();Check(j.TotalEmitted==0&&e.remains.Count==0,"full restart clears encounter history and remains");
 }

 static void BypassAndReacquire(){
 var s=Journey();var e=Encounter(s);var j=e.journey;
 foreach(var p in new[]{new Vector3(-3,9,15),new Vector3(-10,8,40),new Vector3(-9,24,80)}){Pose(s,p);Tick(e,13);}
 Check(j.Alive(0)==2&&j.Alive(1)==3&&j.Alive(2)==4,"bypassing all three ordinary groups preserves their nine survivors locally");
 Pose(s,new Vector3(22,31.05f,101));Tick(e,35);Check(j.Alive(3)>=7&&e.ActiveCount==16,"even a complete combat bypass reserves seven final threats without raising global cap");
 var old=e.population.First(g=>g.gameObject.activeSelf&&!g.Defeated&&j.regions[0].pursuitArea.Contains(g.transform.position));var target=old.transform.position+Vector3.forward*5;target=Terrain02.Top(target.x,target.z)+Vector3.up*.03f;Pose(s,target);for(int i=0;i<20;i++)s.player.SimulateMovement(Vector2.zero,false,Dt);var start=old.transform.position;Step(old,6);File.WriteAllText(O+"/reacquire-diagnostic.txt","enemy active="+old.Active+" arriving="+old.Arriving+" recovering="+old.IsRecoveringFromFall+" from="+start+" to="+old.transform.position+" locomotion="+old.HasLocomotion+" attempts="+old.RecoveryAttempts+" waiting="+old.WaitingForReachableTarget+" running="+e.Running+" engaged="+j.IsEngaged(old)+" target="+j.PursuitTarget(old,s.player.transform.position)+" player="+s.player.transform.position+" ground="+s.player.HasGroundProbe+" downward="+s.player.DownwardSpeed+" blocked="+s.player.ExternalInputBlocked+" area="+old.activationArea+" HP="+s.player.GetComponent<CombatSurvival>().Health);Check(old.Active&&(Vector3.Distance(start,old.transform.position)>.2f||old.AttackAnticipating),"returning to an earlier group reacquires aggro and movement");
 Invoke(typeof(SpiritFountain01Validation),"Beside",s);Check(s.fountainChapter.Stage==SpiritFountainChapter.ChapterStage.Ready&&e.ActiveCount>0,"fountain remains reachable with living enemies; no kill gate");
 }
 }
}
