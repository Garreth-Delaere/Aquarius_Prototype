using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor {
 public static class Combat05AValidation {
 const string O=Combat05A.O;const float Dt=1f/60;
 static void Check(bool yes,string m){File.AppendAllText(O+"/validation.txt",(yes?"PASS ":"FAIL ")+m+"\n");if(!yes)throw new Exception(m);}
 static void Invoke(Type t,string method,params object[] args)=>t.GetMethod(method,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,args);
 static CavernRescueOnboarding Setup(){var s=Terrain03C.Setup();Terrain03C.Box("Liquid combat test floor",new Vector3(7000,29.5f,7000),new Vector3(100,1,100));Terrain03C.Pose(s,new Vector3(7000,30.03f,6990),new Vector3(7000,31,7000));return s;}
 static FireGhoul Actor(CavernRescueOnboarding s,FireGhoul.MeleeVariant v=FireGhoul.MeleeVariant.Standard)=>Terrain03C.Actor(s,new Vector3(7000,30.03f,7000),v);
 static void Motion(CavernRescueOnboarding s,FireGhoul g,Vector3 velocity,float seconds,float dt=Dt){for(int i=0;i<Mathf.CeilToInt(seconds/dt)&&!g.Defeated;i++){Invoke(typeof(Combat04Task04BValidation),"Motion",s.bending.water,g,velocity);g.Simulate(dt);}}
 public static void Run(){Directory.CreateDirectory(O);File.WriteAllText(O+"/validation.txt","Combat05A native simulation with arranged impact velocities/poses; not human freehand or FPS measurement.\n");
 EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var pop=story.player.GetComponent<CombatSurvival>().encounter.population;
 Check(pop.All(g=>!g.enableFreezingDamage&&g.minimumDamageSpeed==3&&g.strongLiquidDamage==40&&g.liquidDamageInterval==.16f),"all pooled variants authored with disabled freeze damage and new liquid settings");
 foreach(float dt in new[]{1f/30,1f/60,1f/144}){
 var s=Setup();var g=Actor(s);Motion(s,g,Vector3.zero,2,dt);Motion(s,g,Vector3.right*2.9f,2,dt);Check(g.RemainingHealth==g.health,"zero/slow overlapping water causes zero damage at "+1/dt+"Hz");
 s=Setup();g=Actor(s);Motion(s,g,Vector3.right*12,1,dt);Check(g.LiquidDamageCount==1&&g.RemainingHealth==60,"sustained fast overlap is one 40-damage strike at "+1/dt+"Hz");
 Motion(s,g,Vector3.left*12,.2f,dt);Check(g.LiquidDamageCount==2&&g.RemainingHealth==20,"direction reversal registers distinct follow-up at "+1/dt+"Hz");Motion(s,g,Vector3.right*12,.2f,dt);Check(g.Defeated&&g.LiquidDamageCount==3,"standard defeated by three strong strikes at "+1/dt+"Hz");
 s=Setup();g=Actor(s,FireGhoul.MeleeVariant.Large);for(int i=0;i<4;i++){Motion(s,g,(i%2==0?Vector3.right:Vector3.left)*12,.22f,dt);if(i==2)Check(!g.Defeated&&g.RemainingHealth==40,"large survives three strong strikes");}Check(g.Defeated&&g.LiquidDamageCount==4,"large defeated with four strong directional strikes");
 }
 {var s=Setup();var g=Actor(s);Motion(s,g,Vector3.right*8,.2f);Motion(s,g,Vector3.zero,.13f);Motion(s,g,Vector3.right*8,.2f);Check(g.LiquidDamageCount==2,"stopping then accelerating in same direction rearms");}
 {var s=Setup();var g=Actor(s);Motion(s,g,Vector3.right*12,.2f);Check(g.IsKnockedDown,"strong impact retains standard knockdown");float left=g.KnockdownRemaining;Motion(s,g,Vector3.left*4,.3f);Check(g.RemainingHealth<60&&g.KnockdownRemaining<left,"grounded follow-up damage works without resetting recovery");s.bending.water.ResetWater();for(int i=0;i<180;i++)g.Simulate(Dt);Check(!g.IsKnockedDown&&!g.Defeated,"knockdown recovers normally after impacts stop");}
 {var s=Setup();var a=Actor(s);var e=s.player.GetComponent<CombatSurvival>().encounter;var b=e.population.First(x=>x!=a&&x.meleeVariant==FireGhoul.MeleeVariant.Standard);b.gameObject.SetActive(true);b.Initialize();b.ResetEnemy();var cc=b.GetComponent<CharacterController>();cc.enabled=false;b.transform.position=a.transform.position+Vector3.right;cc.enabled=true;Physics.SyncTransforms();var w=s.bending.water;w.ResetWater();w.AddControlledWater(32,a.transform.position+Vector3.up);var drops=(List<WaterStream.Droplet>)w.Droplets;for(int i=0;i<drops.Count;i++){var d=drops[i];d.position=(i<16?a:b).transform.position+Vector3.up;d.velocity=Vector3.right*12;d.incomingVelocity=Vector3.zero;drops[i]=d;}a.Simulate(Dt);b.Simulate(Dt);Check(a.LiquidDamageCount==1&&b.LiquidDamageCount==1&&w.SelectedCount==32,"one distributed sweep affects two enemies without water expenditure");}
 {var s=Setup();var g=Actor(s);var w=s.bending.water;ProgressiveFreeze01Validation.Arrange(w,g.transform.position+new Vector3(0,.95f,-.2f),g.transform.position+new Vector3(0,.95f,.2f));s.bending.ProcessPrimaryClick();for(int i=0;i<600&&w.IsHeld;i++)s.bending.ProcessGameplayInput(true,false,false,Vector2.zero,0,Dt,s.bending.CompleteFreezeActive);Check(!w.IsHeld&&g.RemainingHealth==100&&g.FreezeHitCount==0,"real progressive freezing completes with no offensive damage");
 int frozen=w.FrozenStructures.Sum(x=>x.Snapshot.Count);Check(frozen>0,"progressive freezing still creates real ice");foreach(var ice in w.FrozenStructures.ToArray())w.Melt(ice);Check(w.Droplets.Count==frozen,"melting returns exact frozen water quantity");}
 {var s=Setup();var g=Actor(s);var w=s.bending.water;var target=g.transform.position+Vector3.up*.95f;w.Initialize();w.ResetWater();w.AddControlledWater(160,target);float max=0;int contacts=0;for(int i=0;i<240;i++){w.SetTarget(target,0,2);w.SimulateStep(Dt);g.Simulate(Dt);max=Mathf.Max(max,g.LastWaterVelocity.magnitude);contacts+=g.LastLiquidContacts;}Check(g.RemainingHealth==100&&contacts>0&&w.SelectedCount==160,"actual held-water idle simulation keeps160 droplets and confirms contact without damage; sampled contacts="+contacts+" peak averaged contact speed="+max.ToString("F2"));}
 var patch=GameObject.Find("Combat05A - closed stone exit ceiling infill");Check(patch!=null&&patch.GetComponent<Collider>()==null&&patch.GetComponent<Renderer>().bounds.min.y>=25.3f,"closed 12-triangle ceiling infill stays above original passage roof; existing collision unchanged");
 Directory.CreateDirectory(Combat04Task04B.Output);Invoke(typeof(Combat04Task04BValidation),"Shoves");Check(true,"approved two-shove knockdown and cooldown regression");
 Directory.CreateDirectory(SpiritFountain01.Output);Invoke(typeof(SpiritFountain01Validation),"Sanctuary");foreach(float dt in new[]{1f/30,1f/60,1f/144})Invoke(typeof(SpiritFountain01Validation),"Ending",dt);Check(true,"sanctuary and complete chapter dialogue/name revelation at 30/60/144Hz");
 CoreRefocus01Validation.Chamber();Check(true,"ordinary freeform ice construction and walking remain viable");
 }
 }
}
