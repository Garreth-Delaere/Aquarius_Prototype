using System;using System.IO;using System.Linq;using System.Collections.Generic;using System.Diagnostics;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class IceConstruction01Benchmark
 {
  public const string Output="Builds/IceConstruction01";
  public static Vector3 Point(string scenario,float t){switch(scenario){case "curve":return new Vector3(3*Mathf.Sin(t*2.5f),0,3*(1-Mathf.Cos(t*2.5f)));case "ascending":return new Vector3(0,t*3,t*7);case "descending":return new Vector3(0,3-t*3,t*7);case "near-gap":return new Vector3(0,0,t*6+(t>.5f?1.1f:0));case "separate":return new Vector3(t>.5f?4:0,0,t*6);default:return new Vector3(0,0,t*6);}}
  public static void Arrange(WaterStream water,string scenario,int quantity=160)
  {var origin=new Vector3(2800,4,2800);water.ResetWater();ProgressiveFreeze01Validation.Arrange(water,origin,origin+Vector3.forward*6,quantity);var drops=(List<WaterStream.Droplet>)water.Droplets;for(int i=0;i<quantity;i++){var d=drops[i];d.position=origin+Point(scenario,1-i/(float)(quantity-1));d.velocity=Vector3.zero;drops[i]=d;}}
  public static void Baseline(){Run("baseline");}public static void Improved(){Run("improved");}
  static void Run(string label)
  {
   Directory.CreateDirectory(Output);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var w=UnityEngine.Object.FindFirstObjectByType<WaterStream>();w.Initialize();var report=new StringBuilder();
   foreach(string scenario in new[]{"straight","curve","ascending","descending","near-gap","separate"})foreach(int quantity in new[]{160,320})
   {
    for(int sample=0;sample<3;sample++){Arrange(w,scenario,quantity);GameObject obstacle=null;if(scenario=="curve"||scenario=="ascending"||scenario=="descending"){obstacle=GameObject.CreatePrimitive(PrimitiveType.Cube);obstacle.name="Noncontact anchoring broadphase fixture";obstacle.transform.position=new Vector3(2800,4,2800)+(scenario=="curve"?new Vector3(1.3f,.5f,2):Point(scenario,.5f)+Vector3.up);obstacle.transform.localScale=scenario=="curve"?new Vector3(.2f,4,.2f):Vector3.one*.2f;Physics.SyncTransforms();}int meshes=Resources.FindObjectsOfTypeAll<Mesh>().Length;double total=0,max=0;int commits=0;for(int frame=0;frame<1200&&w.IsHeld;frame++){var timer=Stopwatch.StartNew();int n=w.AdvanceProgressiveFreeze(true,1f/60);timer.Stop();total+=timer.Elapsed.TotalMilliseconds;if(n>0){commits++;max=Math.Max(max,timer.Elapsed.TotalMilliseconds);}}
    if(w.IsHeld||w.FrozenStructures.Sum(x=>x.Snapshot.Count)!=quantity)throw new Exception("Freeze stalled/accounting "+scenario+" "+w.PartialFreezeMessage);var anchor=Stopwatch.StartNew();foreach(var ice in w.FrozenStructures)for(int k=0;k<3;k++)ice.CheckAnchoring();anchor.Stop();report.AppendLine($"{scenario},{quantity},{sample},cpuMs={total:F3},maxMs={max:F3},anchorMs={anchor.Elapsed.TotalMilliseconds/3:F3},triangles={w.FrozenStructures.Sum(x=>x.Surface.Collision.sharedMesh.triangles.Length/3)},objects={w.FrozenCount},commits={commits},detached={w.ProgressiveDetachedSections},meshDelta={Resources.FindObjectsOfTypeAll<Mesh>().Length-meshes}");w.ResetWater();if(obstacle!=null)UnityEngine.Object.DestroyImmediate(obstacle);}
   }
   report.AppendLine("Matched editor API timings with real mesh cooking, no fluid waits; first samples include warm-up. NOT FPS or genuine freehand input. Each frozen object capped by existing unit budgets.\n");File.WriteAllText(Output+"/"+label+"-performance.txt",report.ToString());
  }
 }
}
