using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
namespace Aquarius.Prototype.Editor
{
 public static class Terrain03Validation
 {
  static string Output=>Terrain03.Output;static int failures;const float Dt=1f/60;
  static void Check(bool yes,string message){File.AppendAllText(Output+"/validation.txt",(yes?"PASS ":"FAIL ")+message+"\n");if(!yes)throw new Exception(message);}
  static void Group(string name,Action a){try{a();}catch(Exception e){failures++;File.AppendAllText(Output+"/validation.txt","GROUP FAILURE "+name+": "+e+"\n");}}
  static void Set(object o,string n,object v)=>o.GetType().GetProperty(n).SetValue(o,v);
  static CavernRescueOnboarding Setup(){var s=Frozone03Validation.SetupChamber();s.enabled=true;s.fountainChapter.Initialize();s.player.GetComponent<CombatSurvival>().Initialize();s.player.GetComponent<CombatSurvival>().encounter.Initialize();Check(s.SkipFullTutorial(),"full tutorial skip still grants standard powers/gourd");return s;}
  public static void Run()
  {
   Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Terrain03: arranged inputs/poses, native motor/physics and AI CPU timings; not human freehand or rendered FPS.\n");failures=0;
   Group("independent fountain entry",Fountain);Group("population and CPU",Population);Group("gully bridge and recovery",Gully);Group("buttress ascent and catchment",Shelf);Group("source recovery and landmarks",WaterAndLandmarks);
   Group("approved fountain/terrain/combat",()=>{Terrain01CorrectionsValidation.Run();Check(true,"updated fountain ending, approved terrain/water/cave, combat and retry regression chain pass");});
   if(failures>0)throw new Exception(failures+" Terrain03 groups failed");
  }
  public static void Focused(){Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Terrain03 focused native/arranged inputs, not human freehand.\n");failures=0;Group("fountain",Fountain);Group("population",Population);Group("gully",Gully);Group("shelf",Shelf);Group("water/landmarks",WaterAndLandmarks);if(failures>0)throw new Exception(failures+" focused groups failed");}
  public static void PopulationOnly(){Population();}
  static void Fountain()
  {
   var s=Setup();var c=s.fountainChapter;var before=s.spirit.position;SpiritFountain01Validation.Pose(s,s.fountainGoal.position+new Vector3(0,.02f,-2.8f),c.RestoredWaitingPosition);
   for(int i=0;i<130;i++)SpiritFountain01Validation.Tick(s);Check(c.Stage==SpiritFountainChapter.ChapterStage.Ready&&Vector3.Distance(before,s.spirit.position)>10,"spirit independently reaches fountain-side waiting position");
   Check(s.ObjectiveText=="Speak to the water spirit"&&!c.CanPickUp&&!c.CanPlace&&!c.CarryingSpirit,"exact speech objective and no fountain carrying/placement");
   for(int i=0;i<600;i++)c.Advance(1,true);c.ProcessDialogueInput(false,true,Dt);c.ProcessDialogueInput(true,true,2);Check(c.RejuvenationCount==0&&c.Stage==SpiritFountainChapter.ChapterStage.Ready&&!s.ControlsLocked,"ten-minute wait and Space cannot begin rejuvenation");
   SpiritFountain01Validation.Pose(s,s.fountainGoal.position+new Vector3(0,.02f,-12),c.RestoredWaitingPosition);Check(!c.CanConclude&&!c.TryInteract(),"cannot trigger the fountain remotely");
   SpiritFountain01Validation.Pose(s,s.fountainGoal.position+new Vector3(-2.2f,.02f,-3.3f),s.spirit.position);s.ProcessInteractionInput(false);int water=s.bending.portableWater.StoredQuantity;Check(s.ProcessInteractionInput(true)&&!s.ProcessInteractionInput(true)&&!c.CarryingSpirit,"one E begins independent entry once, with contextual priority");
   var start=s.spirit.position;for(int i=0;i<20;i++)SpiritFountain01Validation.Tick(s);Check(Vector3.Distance(s.spirit.position,c.waterContact.position)<Vector3.Distance(start,c.waterContact.position),"spirit moves into magical water without being carried");
   for(int i=0;i<400;i++)SpiritFountain01Validation.Tick(s);Check(c.Stage==SpiritFountainChapter.ChapterStage.Gratitude&&c.RejuvenationCount==1&&!c.NameRevealed&&s.bending.portableWater.StoredQuantity==water,"same E continues through effects into preserved anonymous introduction");
  }
  static void Population()
  {
   var s=Setup();var e=s.player.GetComponent<CombatSurvival>().encounter;Check(e.population.Length==20&&e.maximumActive==16&&e.population.Count(g=>g.meleeVariant==FireGhoul.MeleeVariant.Standard)==12&&e.population.Count(g=>g.meleeVariant==FireGhoul.MeleeVariant.Large)==4&&!e.allowSmallWithered,"fixed pool20 includes16 eligible actors; small4 remain disabled");
   Check(e.minimumInterval==3.5f&&e.maximumInterval==5&&e.arrivalsPerBatch==2&&e.minimumPlayerDistance==10&&e.entryDuration==2.4f,"faster recurring pairs preserve minimum spawn distance and readable cliff anticipation");
   Check(e.remains.maximumCorpses==24&&e.soundscape.maximumVoices==8,"corpse24 and voice8 budgets unchanged");
   var at=Terrain02.Top(20,28)+Vector3.up*.03f;SpiritFountain01Validation.Pose(s,at,at+Vector3.forward);Set(e,"HasBegun",true);Set(e,"Running",true);Set(e,"Stage",WitheredEncounter.EncounterStage.Pursuit);
   UnityEngine.Random.InitState(773);for(int i=0;i<64&&e.ActiveCount<16;i++)e.TryArrival();Check(e.ActiveCount==16&&!e.TryArrival(),"authored arrivals fill but never exceed16 actors");
   foreach(var g in e.population.Where(g=>g.gameObject.activeSelf))for(int i=0;i<300;i++)g.Simulate(Dt);
   var actors=e.population.Where(g=>g.gameObject.activeSelf&&!g.Defeated).ToArray();typeof(CombatSurvival).GetField("protection",BindingFlags.NonPublic|BindingFlags.Instance).SetValue(s.player.GetComponent<CombatSurvival>(),999f);
   double TimeActors(int count){var watch=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<240;i++)for(int j=0;j<count;j++)actors[j].Simulate(Dt);watch.Stop();return watch.Elapsed.TotalMilliseconds/240;}
   double eight=TimeActors(8),sixteen=TimeActors(16);File.WriteAllText(Output+"/performance.txt",$"Warm editor/native AI-only mean ms per240-step sample:8={eight:F3},16={sixteen:F3}. Includes native collision/steering, excludes rendering and human input; not an FPS benchmark. Pool20/live16/corpses24/voices8 remain bounded.\n");
   Check(e.ActiveCount<=16&&e.population.Length==20&&e.population.Where(g=>g.meleeVariant==FireGhoul.MeleeVariant.Small).All(g=>!g.gameObject.activeSelf),"pressure simulation does not grow the pool or activate small variants");
   e.ResetEncounter();Set(e,"HasBegun",true);Set(e,"Running",true);Set(e,"Stage",WitheredEncounter.EncounterStage.Pursuit);UnityEngine.Random.InitState(773);
   for(int i=0;i<240;i++)e.Simulate(.1f);Check(e.ArrivalCount>=10&&e.ActiveCount<=16,"actual24s recurring timer produces at least10 arrivals within live cap");File.AppendAllText(Output+"/performance.txt","Timed recurring arrivals over24 simulated seconds="+e.ArrivalCount+"; actual cadence path exercised, actors not advanced during this timer-only check.\n");
  }
  static bool Walk(CavernRescueOnboarding s,Vector3 goal,int frames=360,bool jump=false,bool held=false)
  {
   float best=float.MaxValue;int stalled=0;
   for(int i=0;i<frames;i++){var d=Vector3.ProjectOnPlane(goal-s.player.transform.position,Vector3.up);if(d.magnitude<.38f)return true;if(d.magnitude<best-.02f){best=d.magnitude;stalled=0;}else stalled++;s.player.transform.rotation=Quaternion.LookRotation(d);s.player.SimulateMovement(Vector2.up,jump&&(i==0||stalled==40),Dt);if(held){s.bending.water.SetTarget(s.bending.view.transform.position+s.player.transform.forward*2,0,2);s.bending.water.SimulateStep(Dt);}}
   File.AppendAllText(Output+"/routes.txt","walk goal="+goal+" actual="+s.player.transform.position+" normal="+s.player.LastGroundNormal+"\n");return Vector3.ProjectOnPlane(goal-s.player.transform.position,Vector3.up).magnitude<.6f;
  }
  static void Gather(CavernRescueOnboarding s,WaterSource source,Vector3 point)
  {
   var w=s.bending.water;var ray=new Ray(s.bending.view.transform.position,point-s.bending.view.transform.position);Check(source.TryPick(ray,s.bending.reach,out float pick),"source within unchanged gathering reach: "+source.name);Check(!Physics.RaycastAll(ray,Mathf.Max(0,pick-.05f),~0,QueryTriggerInteraction.Ignore).Any(h=>h.collider.GetComponentInParent<FirstPersonMotor>()==null),"unobstructed collection ray: "+source.name);Check(source.TryBeginDraw(w,point),"real source draw: "+source.name);
   for(int i=0;i<180;i++){w.SetTarget(s.bending.view.transform.position+s.player.transform.forward*2,0,2);w.SimulateStep(Dt);}Check(w.SelectedCount==160,"one standard160-unit body, no reserve spending");
  }
  static void FreezeAndWalk(CavernRescueOnboarding s,Vector3 end,string name,float clearanceArc=0,float tailLead=1.1f,float tailLift=.1f)
  {
   var w=s.bending.water;var start=s.player.transform.position;
   File.AppendAllText(Output+"/routes.txt",name+" initial support="+s.player.HasWalkableGround+" normal="+s.player.LastGroundNormal+"; test tailLead="+tailLead+" lift="+tailLift+" arc="+clearanceArc+"\n");
   var dir=Vector3.ProjectOnPlane(end-start,Vector3.up).normalized;var tail=start+dir*tailLead+Vector3.up*tailLift;var head=end-dir*.7f+Vector3.up*.15f;File.AppendAllText(Output+"/routes.txt",name+" span="+Vector3.Distance(tail,head)+" start="+start+" target="+end+"\n");Check(Vector3.Distance(tail,head)<=w.maximumStreamLength+.05f,"approved14m shape length respected: "+name);
   typeof(CoreRefocus01Validation).GetMethod("ArrangeExisting",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{w,tail,head});
   // Terrain03B: the previous straight buttress fixture ran inside a 60-degree
   // rock face and passed by wall re-jumping. Keep the route, but sculpt above it.
   if(clearanceArc>0)Terrain03BValidation.LiftArrangedCurve(w,tail,head,clearanceArc);
   s.bending.ProcessPrimaryClick();for(int i=0;i<300&&w.IsHeld;i++)s.bending.ProcessGameplayInput(true,false,false,Vector2.zero,0,Dt,s.bending.CompleteFreezeActive);Physics.SyncTransforms();Check(w.FrozenCount>0&&!w.IsHeld,"progressive freezing makes a real traversal structure: "+name);
   bool a=Walk(s,head,500,true),b=Walk(s,end,400,true);File.AppendAllText(Output+"/routes.txt",name+" start="+start+" endGoal="+end+" head="+head+" actual="+s.player.transform.position+" waypoints="+a+","+b+"\n");Check(b&&s.player.transform.position.y>end.y-.5f,"native movement reaches intended landing: "+name);
  }
  static void Gully()
  {
   File.WriteAllText(Output+"/routes.txt","");var s=Setup();var lake=GameObject.Find("Middle lake - ordinary water, not sanctuary").GetComponent<WaterSource>();var origin=new Vector3(-6,6.5f,30);origin=Terrain02.Top(origin.x,origin.z)+Vector3.up*.03f;SpiritFountain01Validation.Pose(s,origin,lake.transform.position);Gather(s,lake,new Vector3(-6,7,30));
   foreach(var p in new[]{new Vector2(10,35),new Vector2(17.87f,35.39f),new Vector2(22.13f,46.61f),new Vector2(18,50),new Vector2(8,50),new Vector2(-6,54)})Check(Walk(s,Terrain02.Top(p.x,p.y)+Vector3.up*.03f,600,true,true),"carry lake water towards gully: "+p);
   int reserve=s.bending.portableWater.StoredQuantity;FreezeAndWalk(s,Terrain02.Top(-6,64)+Vector3.up*.03f,"dry gully shortcut");Check(s.bending.portableWater.StoredQuantity==reserve,"gully bridge uses held lake water without gourd cost");
   s=Setup();var floor=Terrain02.Top(-6,59)+Vector3.up*.03f;SpiritFountain01Validation.Pose(s,floor,floor+Vector3.left);
   foreach(float x in new[]{-16f,-25f,-36f})Check(Walk(s,Terrain02.Top(x,59)+Vector3.up*.03f,900),"failed attempt can walk out along western gully taper: "+x);
   foreach(var p in new[]{new Vector2(-40,64),new Vector2(-40,74),new Vector2(-40,88),new Vector2(-40,98)})Check(Walk(s,Terrain02.Top(p.x,p.y)+Vector3.up*.03f,900),"longer western ground approach remains viable: "+p);
  }
  static void Shelf()
  {
   var s=Setup();var source=GameObject.Find("Upper lake outlet and smaller falls").GetComponent<WaterSource>();var start=Terrain02.Top(18,51)+Vector3.up*.03f;SpiritFountain01Validation.Pose(s,start,new Vector3(15,15,51));Gather(s,source,new Vector3(15,15.015f,51));Check(Walk(s,Terrain02.Top(23,54)+Vector3.up*.03f,400,false,true),"river collection feeds a buttress escape without an invented adjacent spring");
   FreezeAndWalk(s,Terrain02.Top(29,46)+Vector3.up*.03f,"attached buttress shoulder ascent");
   var pool=GameObject.Find("Buttress rain catchment").GetComponent<WaterSource>();var reserve=s.bending.portableWater;s.bending.view.transform.rotation=Quaternion.LookRotation(Vector3.up+s.player.transform.forward*.2f);s.ProcessInteractionInput(false);reserve.ProcessStorageInput(false,false,Dt);
   for(int i=0;i<180;i++){reserve.ProcessStorageInput(true,false,Dt);s.bending.water.SimulateStep(Dt);}File.AppendAllText(Output+"/routes.txt","gourd selected="+s.bending.water.SelectedCount+" stored="+reserve.StoredQuantity+" available="+reserve.Available+" await="+reserve.AwaitingAcquisitionInputRelease+" status="+reserve.Status+"\n");Check(s.bending.water.SelectedCount==160&&reserve.StoredQuantity==0,"portable reserve supplies a second construction without a shelf-side source");
   FreezeAndWalk(s,pool.transform.position+Vector3.up*.03f,"shared buttress catchment ascent",.9f);
   Check(Walk(s,pool.transform.position+new Vector3(0,.03f,1.8f),400),"step clear of arrival ice to collect exposed basin water");s.bending.view.transform.LookAt(pool.transform.position+Vector3.forward*.8f);Gather(s,pool,pool.transform.position+Vector3.forward*.8f);Check(Walk(s,Terrain02.Top(36,58)+Vector3.up*.03f,500,true,true),"held upper water can reach natural northern rim");
   FreezeAndWalk(s,Terrain02.Top(42,66)+Vector3.up*.03f,"descending shortcut to upper basin",.9f,.25f,-.15f);
  }
  static void WaterAndLandmarks()
  {
   var s=Setup();var e=s.player.GetComponent<CombatSurvival>().encounter;var sources=s.bending.additionalSources.Where(w=>w.isActiveAndEnabled).ToArray();Check(sources.Any(w=>w.name=="Buttress rain catchment")&&sources.Count(w=>w.name.Contains("lake - ordinary water"))==2,"one rock-top catchment relocated; lakes and river reservoirs remain primary");
   foreach(var view in Terrain02.Views(s))Check(!Physics.Linecast(view.position,view.target,~0,QueryTriggerInteraction.Ignore)==view.visible,"approved landmark sightline retained: "+view.name);
   var water=s.bending.water;var lake=GameObject.Find("Middle lake - ordinary water, not sanctuary").GetComponent<WaterSource>();SpiritFountain01Validation.Pose(s,new Vector3(0,6.4f,29),lake.transform.position);Gather(s,lake,lake.transform.position);
   var tail=new Vector3(0,9,29);var head=new Vector3(0,10,35);typeof(CoreRefocus01Validation).GetMethod("ArrangeExisting",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{water,tail,head});s.bending.ProcessPrimaryClick();for(int i=0;i<300&&water.IsHeld;i++)s.bending.ProcessGameplayInput(true,false,false,Vector2.zero,0,Dt,s.bending.CompleteFreezeActive);
   var structure=water.FrozenStructures.First();int before=structure.Snapshot.Count;Check(water.Melt(structure)&&water.Droplets.Count==before&&water.ManualMeltRecoveredTotal==before,"manual melting preserves consumed water quantity for reuse");Check(water.BeginPickup(0)&&water.ReclaimedAcquisitionCount>0,"melted water remains reclaimable through existing pickup");
   water.Release();water.ResetWater();Check(lake.TryBeginDraw(water,lake.transform.position)&&!lake.limitDraws,"empty reserve or failed construction never depletes primary recovery lake");
  }
 }
}
