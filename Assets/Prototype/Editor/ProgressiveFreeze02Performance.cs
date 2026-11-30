using System;using System.Diagnostics;using System.IO;using System.Linq;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor{
public static class ProgressiveFreeze02Performance{
[MenuItem("Aquarius/Progressive Freeze 02/Compare Growing Ice Cost")]
public static void RunFromMenu(){
if(EditorApplication.isPlayingOrWillChangePlaymode)return;
if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
var previous=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{if(previous.Any(s=>s.isLoaded))EditorSceneManager.RestoreSceneManagerSetup(previous);}}
public static void Run(){Directory.CreateDirectory(ProgressiveFreeze02Validation.Output);var report=new StringBuilder();
EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();water.Initialize();water.ResetWater();
int meshes=Resources.FindObjectsOfTypeAll<Mesh>().Length;
foreach(int quantity in new[]{160,640})foreach(bool growing in new[]{false,true,true,false}){
water.ResetWater();ProgressiveFreeze01Validation.Arrange(water,ProgressiveFreeze01Validation.Origin,ProgressiveFreeze01Validation.Origin+Vector3.forward*(quantity/160f*6),quantity);
double cpu=0;var total=new Stopwatch();double maximum=0;int commits=0;
if(!growing){total.Start();if(!water.FreezeHeld())throw new Exception(water.FreezeMessage);total.Stop();maximum=total.Elapsed.TotalMilliseconds;commits=1;}
else for(int frame=0;frame<1200&&water.IsHeld;frame++){
var timer=Stopwatch.StartNew();int count=water.AdvanceProgressiveFreeze(true,1f/60);timer.Stop();if(count>0){commits++;maximum=Math.Max(maximum,timer.Elapsed.TotalMilliseconds);}
// Accumulate complete API CPU time, excluding fluid/real-time waiting.
cpu+=timer.Elapsed.TotalMilliseconds;
}
double cost=growing?cpu:total.Elapsed.TotalMilliseconds;cpu=0;
if(water.IsHeld||water.FrozenStructures.Sum(i=>i.Snapshot.Count)!=quantity)throw new Exception("Growing accounting/stall "+water.PartialFreezeMessage);
int triangles=water.FrozenStructures.Sum(i=>i.Surface.Collision.sharedMesh.triangles.Length/3);
var anchor=Stopwatch.StartNew();for(int j=0;j<3;j++)foreach(var ice in water.FrozenStructures)ice.CheckAnchoring();anchor.Stop();
report.AppendLine($"{(growing?"Growing":"Full")} {quantity} units: {water.FrozenCount} objects, {triangles} triangles, {commits} commits; summed CPU {cost:F3}ms, maximum transaction {maximum:F3}ms, anchor sweep {anchor.Elapsed.TotalMilliseconds/3:F3}ms.");
water.ResetWater();if(Resources.FindObjectsOfTypeAll<Mesh>().Length!=meshes)throw new Exception("Native mesh cleanup mismatch");
}
report.AppendLine("PASS: equal water ABBA fixtures; repeated cleanup returns native mesh count to baseline. Editor native mesh-cook/query CPU, not live FPS/GPU. First samples include warmup. Growing snapshots bounded to 320 units/object, at most one append per 67ms, default eight structures; no fluid simulation waits in these timing samples.");File.WriteAllText(ProgressiveFreeze02Validation.Output+"/performance.txt",report.ToString());}

}}
