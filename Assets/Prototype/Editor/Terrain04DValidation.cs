using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor {
 public static class Terrain04DValidation {
 const float Dt=1f/60;static int failures,passes;const string O=Terrain04D.O;
 static void Check(bool yes,string msg){File.AppendAllText(O+"/validation.txt",(yes?"PASS ":"FAIL ")+msg+"\n");if(!yes)throw new Exception(msg);passes++;}
 static void Group(string name,Action a){try{a();}catch(Exception e){failures++;File.AppendAllText(O+"/validation.txt","GROUP FAILURE "+name+": "+e+"\n");}}
 static void Set(object o,string n,object v)=>o.GetType().GetProperty(n).SetValue(o,v);
 static void Invoke(Type t,string n,params object[] a)=>t.GetMethod(n,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,a);
 static WitheredEncounter Encounter(CavernRescueOnboarding s)=>s.player.GetComponent<CombatSurvival>().encounter;
 static void Pose(CavernRescueOnboarding s,Vector3 p,bool away=true)=>Terrain03C.Pose(s,p,p+(away?Vector3.right:Vector3.left)*20+Vector3.up);
 static void Tick(WitheredEncounter e,float sec){for(int k=0;k<Mathf.CeilToInt(sec/Dt);k++){e.Simulate(Dt);foreach(var g in e.population)if(g.gameObject.activeSelf&&g.Arriving)g.Simulate(Dt);}}
 static CavernRescueOnboarding Journey(){var s=Terrain03C.Setup();var e=Encounter(s);Set(e,"HasBegun",true);Set(e,"Running",true);Set(e,"Stage",WitheredEncounter.EncounterStage.Pursuit);Pose(s,new Vector3(7,.05f,-26));e.journey.BeginJourney();return s;}
 public static void Run(){Directory.CreateDirectory(O);File.WriteAllText(O+"/validation.txt","Terrain04D native CharacterController and scheduling, arranged inputs/positions. Not human usability or rendered FPS.\n");passes=failures=0;
 Group("terrain and walking",Walking);Group("ambient lifecycle",Ambient);Group("preserved major pressure",Major);Group("native gully bridge/recovery",()=>{Directory.CreateDirectory(Terrain03.Output);Invoke(typeof(Terrain03Validation),"Gully");Check(true,"native ice bridge and western recovery remain achievable");});
 Group("final ice ascent",()=>{SpiritFountain01Validation.AscentOnly();Check(true,"real freeform ice reaches preserved fountain landings");});
 Group("cave freeform",()=>{CoreRefocus01Validation.Chamber();Check(true,"existing cavern freeform crossing remains achievable");});
 Group("sanctuary and chapter",()=>{Directory.CreateDirectory(SpiritFountain01.Output);Invoke(typeof(SpiritFountain01Validation),"Sanctuary");Invoke(typeof(SpiritFountain01Validation),"Ending",Dt);Check(true,"fountain sanctuary, Umi revelation, completion and restart remain functional");});
 File.AppendAllText(O+"/validation.txt","SUMMARY passes="+passes+" failed groups="+failures+"\n");if(failures>0)throw new Exception(failures+" Terrain04D groups failed");}
 static void Walking(){
 var s=Terrain03C.Setup();var p=AssetDatabase.LoadAssetAtPath<Terrain04DWalkProfile>(Terrain04D.Folder+"/Walking banks profile.asset");var c=GameObject.Find("Expanded continuous valley - terrain 01").GetComponent<MeshCollider>();var m=c.sharedMesh;Check(c.GetComponent<MeshFilter>().sharedMesh==m&&m.vertexCount==34807&&m.triangles.Length/3==56100,"same terrain topology shared by rendering and physical collider");
 foreach(var r in p.corridors)Group(r.name,()=>{var start=r.points[0];start.y=Terrain04DEnvironment.Height(c,start)+.03f;Pose(s,start);foreach(var point in r.points.Skip(1)){var goal=point;goal.y=Terrain04DEnvironment.Height(c,point)+.03f;bool arrived=false;for(int f=0;f<1200;f++){var delta=Vector3.ProjectOnPlane(goal-s.player.transform.position,Vector3.up);if(delta.magnitude<.45f){arrived=true;break;}s.player.transform.rotation=Quaternion.LookRotation(delta);s.player.SimulateMovement(Vector2.up,false,Dt);}File.AppendAllText(O+"/walking.txt",r.name+" goal="+goal+" actual="+s.player.transform.position+" normal="+s.player.LastGroundNormal+"\n");Check(arrived&&Mathf.Abs(s.player.transform.position.y-goal.y)<1.5f,"ordinary walking without jump/ice: "+r.name+" "+point);}
 });
 var centre=new Vector3(17,31.1f,103);int clear=0;foreach(float x in new[]{-2f,0f,2f})foreach(float z in new[]{-1f,0f,1f}){var point=centre+new Vector3(x,0,z);float y=Terrain04DEnvironment.Height(c,point);if(Mathf.Abs(y-31.1f)<.3f&&!Physics.CheckCapsule(new Vector3(point.x,y+.55f,point.z),new Vector3(point.x,y+1.5f,point.z),.33f,~0,QueryTriggerInteraction.Ignore))clear++;}Check(clear>=7,"fountain-foot observation space has generous nearly level capsule clearance: "+clear+"/9");
 var floor=Terrain02.Top(-6,59);var bank=Terrain02.Top(-6,53);var oldObject=new GameObject("Temporary baseline gully");var old=oldObject.AddComponent<MeshCollider>();old.sharedMesh=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Prototype/Terrain03/Dry saddle gully.asset");float oldY=Terrain04DEnvironment.Height(old,new Vector3(-6,0,59));UnityEngine.Object.DestroyImmediate(oldObject);Check(Mathf.Abs(floor.y-oldY)<.001f&&bank.y>floor.y+1,"original dry-gully floor unchanged; ice shortcut and western recovery preserved");Check(Terrain02.Top(30,99.5f).y-Terrain02.Top(18,103).y>5,"elevated western shoulder remains deliberate ice construction");
 File.AppendAllText(O+"/walking.txt","Terrain topology="+m.vertexCount+"/"+m.triangles.Length/3+"; new lights="+GameObject.Find("Terrain04D - comfortable walking banks").GetComponentsInChildren<Light>().Length+"; static paint tris="+GameObject.Find("Worn walking banks - visual only").GetComponent<MeshFilter>().sharedMesh.triangles.Length/3+"\n");
 }
 static void Ambient(){var s=Journey();var e=Encounter(s);var j=e.journey;Check(j.regions.Length==6&&j.regions.Skip(4).All(r=>r.activity==WitheredJourney.Activity.Ambient&&r.totalBudget==1&&r.maximumAlive==1),"two isolated finite one-enemy regions; no ambient replenishment");Check(e.maximumActive==16&&!e.allowLargeWithered&&!e.allowSmallWithered,"global sixteen cap and standards-only flags retained");
 Vector3[] activate={new Vector3(21,17,49),new Vector3(4.9f,28,95.3f)};
 for(int i=4;i<6;i++){
 var r=j.regions[i];var g=r.ambientActor;Check(g!=null&&j.IsReservedActor(g),"ambient actor reserved from ordinary recycling "+i);Pose(s,activate[i-4]);Tick(e,3);Check(j.Emitted(i)==1&&g.gameObject.activeSelf&&!g.Arriving,"one low-pressure survivor activated "+i);Set(g,"RemainingHealth",73f);var at=g.transform.position;
 // A visible distant actor must not disappear. Aim explicitly at its body.
 var far=at+Vector3.right*35;far.y=at.y+2;Terrain03C.Pose(s,far,at+Vector3.up);bool occluded=(bool)typeof(WitheredJourney).GetMethod("HiddenFromPlayer",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(j,new object[]{at});Tick(e,1);Check(occluded||g.gameObject.activeSelf,"no retirement while survivor remains visibly on screen "+i);
 Pose(s,new Vector3(7,.05f,-26));Tick(e,1);Check(!g.gameObject.activeSelf&&g.RemainingHealth==73&&Vector3.Distance(at,g.transform.position)<.001f,"distant hidden ambient sleeps in place without healing or teleport "+i);
 var obstacle=Terrain03C.Box("Temporary waking capsule obstruction",at+Vector3.up,new Vector3(1,2,1));Pose(s,activate[i-4]);Tick(e,1);Check(!g.gameObject.activeSelf,"obstructed survivor waits instead of waking inside new geometry "+i);UnityEngine.Object.DestroyImmediate(obstacle);Physics.SyncTransforms();Tick(e,1);Check(g.gameObject.activeSelf&&g.RemainingHealth==73&&j.Emitted(i)==1,"returning awakens original wounded survivor without new emission "+i);
 var next=typeof(WitheredEncounter).GetMethod("NextAvailableEnemy",BindingFlags.Instance|BindingFlags.NonPublic);bool reserved=true;for(int k=0;k<30;k++)reserved&=!ReferenceEquals(next.Invoke(e,null),g);Check(reserved,"reserved survivor cannot be reused by major encounter across a full pool rotation");
 InvokeDefeat(g);Tick(e,3);Pose(s,new Vector3(7,.05f,-26));Tick(e,1);Pose(s,activate[i-4]);Tick(e,25);Check(j.Emitted(i)==1&&!g.gameObject.activeSelf&&g.Defeated,"defeated ambient has no replacement or resurrection "+i);
 }
 int n=j.TotalEmitted;Pose(s,Terrain02.Top(-6,59)+Vector3.up*.03f);Tick(e,60);Check(j.CurrentRegion==-1&&j.TotalEmitted==n,"gully traversal stays peaceful for sixty seconds");e.ResetEncounter(true);Check(!j.Started&&j.TotalEmitted==0&&e.ActiveCount==0,"retry clears scheduling including sleeping ambient actors");
 }
 static void InvokeDefeat(FireGhoul g){Set(g,"RemainingHealth",0f);typeof(FireGhoul).GetMethod("Defeat",BindingFlags.Instance|BindingFlags.NonPublic).Invoke(g,new object[]{g.transform.position});g.Simulate(1.2f);}
 static void Major(){var s=Journey();var e=Encounter(s);var j=e.journey;int[] wanted={2,3,4,14};for(int i=0;i<4;i++)Check(j.regions[i].totalBudget==wanted[i]&&j.regions[i].initialCount==new[]{2,3,4,7}[i],"approved major encounter budget unchanged "+i);
 foreach(var r in j.regions)foreach(var p in r.posts){Check(Physics.Raycast(p.position+Vector3.up*.5f,Vector3.down,out var h,1)&&h.normal.y>=.6f,"supported arrival "+r.name+" "+p.position);Check(!e.atmosphere.Contains(p.position)&&!e.fountain.Contains(p.position),"arrival outside sanctuaries");}
 foreach(var p in new[]{new Vector3(-3,9,15),new Vector3(-10,8,40),new Vector3(-9,24,80)}){Pose(s,p);Tick(e,13);}Check(j.Alive(0)==2&&j.Alive(1)==3&&j.Alive(2)==4,"bypassed ordinary groups retain nine local survivors");Pose(s,new Vector3(22,31.05f,101));Tick(e,35);Check(j.Alive(3)>=7&&e.ActiveCount<=16,"final foot pressure retains seven threats even after bypassing combat");Check(e.population.Where(g=>g.gameObject.activeSelf&&!g.Defeated).All(g=>g.meleeVariant==FireGhoul.MeleeVariant.Standard),"only standards active");
 // Bounded CPU scheduling sample, not a graphics/FPS claim.
 var sw=System.Diagnostics.Stopwatch.StartNew();for(int k=0;k<600;k++)j.Simulate(Dt);sw.Stop();File.WriteAllText(O+"/performance.txt","Journey scheduling 600 arranged ticks="+sw.Elapsed.TotalMilliseconds+" ms; fixed26 actors, active cap16; ambient checks two actors at2Hz; no extra lights or terrain triangles. Not GPU/rendered FPS.\n");
 }
 public static void Navigation(){
 Directory.CreateDirectory(O);File.WriteAllText(O+"/navigation.txt","Native standard-enemy movement on revised ground; arranged player positions, not human combat pacing.\n");int failed=0;
 foreach(var route in new[]{new[]{new Vector3(6,0,50),new Vector3(17,0,50)},new[]{new Vector3(1,0,77),new Vector3(-6,0,84)},new[]{new Vector3(16,0,100),new Vector3(18,0,104)}}){
 var s=Journey();var e=Encounter(s);var terrain=GameObject.Find("Expanded continuous valley - terrain 01").GetComponent<MeshCollider>();var a=route[0];var b=route[1];a.y=Terrain04DEnvironment.Height(terrain,a)+.03f;b.y=Terrain04DEnvironment.Height(terrain,b)+.03f;
 Pose(s,b);for(int k=0;k<30;k++)s.player.SimulateMovement(Vector2.zero,false,Dt);
 var g=e.population.First(x=>!x.gameObject.activeSelf&&x.meleeVariant==FireGhoul.MeleeVariant.Standard&&!e.journey.IsReservedActor(x));g.gameObject.SetActive(true);g.PlaceWaiting(a,Quaternion.identity);g.activationArea=new Bounds((a+b)*.5f,Vector3.one*40);
 Set(g,"Active",true);for(int k=0;k<600;k++)g.Simulate(Dt);
 bool yes=!g.Defeated&&(Vector3.ProjectOnPlane(g.transform.position-b,Vector3.up).magnitude<3||g.AttackCount>0);if(!yes)failed++;
 File.AppendAllText(O+"/navigation.txt",(yes?"PASS ":"FAIL ")+"from="+a+" player="+b+" enemy="+g.transform.position+" attacks="+g.AttackCount+" groundedPlayer="+s.player.HasWalkableGround+" waiting="+g.WaitingForReachableTarget+"\n");
 }
 if(failed>0)throw new Exception(failed+" revised ground navigation checks failed");
 }

 }
}
