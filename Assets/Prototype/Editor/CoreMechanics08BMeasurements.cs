using System;using System.IO;using System.Linq;using System.Reflection;using UnityEngine;
namespace Aquarius.Prototype.Editor {
 public static class CoreMechanics08BMeasurements {
 public const string O="Builds/CoreMechanics08B";
 public static float[] Follow(bool precision,float swipe){var s=Terrain04C.Arena();var w=s.bending.water;var origin=new Vector3(7000,34,7000);w.ResetWater();w.AddControlledWater(160,origin);typeof(WaterStream).GetMethod("SetPrecisionControl")?.Invoke(w,new object[]{precision});float total=0,maxSpeed=0;int samples=0;for(int k=0;k<240;k++){float t=k/60f;var target=origin+Vector3.right*Mathf.Sin(t*(swipe>.5f?5:1))*(swipe>.5f?2:.6f);w.SetTarget(target,swipe,4);w.SimulateStep(1f/60);w.LeadingMotion(out var p,out var v,out _);if(k>30){total+=Vector3.Distance(p,target);samples++;}maxSpeed=Mathf.Max(maxSpeed,v.magnitude);}return new[]{total/samples,maxSpeed};}
 public static void Before(){Directory.CreateDirectory(O);File.WriteAllLines(O+"/before-controls.csv",new[]{"ordinaryFast,"+string.Join(",",Follow(false,.95f).Select(v=>v.ToString(System.Globalization.CultureInfo.InvariantCulture))),"lockedFast,"+string.Join(",",Follow(true,.95f).Select(v=>v.ToString(System.Globalization.CultureInfo.InvariantCulture))),"lockedSlow,"+string.Join(",",Follow(true,.03f).Select(v=>v.ToString(System.Globalization.CultureInfo.InvariantCulture)))});}
 }
}
