using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
namespace Aquarius.Prototype.Editor {
 public static class Combat06BEvidence {
 public static void Run(){Combat06B.Capture("after");Water();Interruptions();}
 static void Water(){var s=Terrain03C.Setup();s.player.GetComponent<CombatSurvival>().encounter.atmosphere.Apply(.65f);var w=s.bending.water;var origin=new Vector3(17,32.6f,101);w.ResetWater();w.AddControlledWater(160,origin);var drops=(System.Collections.Generic.List<WaterStream.Droplet>)w.Droplets;for(int n=0;n<drops.Count;n++){var d=drops[n];float t=n/(float)(drops.Count-1);d.position=origin+new Vector3(-Mathf.Sin(t*4)*1.3f,-t*.6f,-t*3)+new Vector3(Mathf.Sin(n*2.4f),Mathf.Cos(n*2.4f),0)*.09f;d.velocity=Vector3.right*10;drops[n]=d;}
 var renderer=w.GetComponent<WaterDropletRenderer>();var cam=new GameObject("Temporary06B water silhouette camera").AddComponent<Camera>();cam.fieldOfView=65;cam.transform.position=origin+new Vector3(3,.7f,-2.5f);cam.transform.LookAt(origin+new Vector3(-.2f,-.2f,-.7f));renderer.tailVisualScale=renderer.neckVisualScale=renderer.headVolumeShare=1;renderer.Show(w);Narrative01Evidence.Capture(cam,Combat06B.O+"/water-original-silhouette.png");renderer.tailVisualScale=.45f;renderer.neckVisualScale=.78f;renderer.headVolumeShare=.85f;renderer.Show(w);Narrative01Evidence.Capture(cam,Combat06B.O+"/water-revised-silhouette.png");UnityEngine.Object.DestroyImmediate(cam.gameObject);File.WriteAllText(Combat06B.O+"/evidence.txt","Matching native cameras; same arranged physical water, velocities and lighting. Visual A/B only, not human freehand input. Traversal views are native saved-scene renders. Temporary evidence scene not saved.\n");}
 static void Interruptions(){File.WriteAllText(Combat06B.O+"/interruptions.txt","");foreach(bool freeze in new[]{false,true}){var s=Terrain04C.Arena();Terrain03C.Pose(s,new Vector3(7001.5f,30.03f,7000),new Vector3(7000,31,7000));for(int i=0;i<20;i++)s.player.SimulateMovement(Vector2.zero,false,1f/60);var g=Terrain03C.Actor(s,new Vector3(7000,30.03f,7000));for(int k=0;k<100&&!(g.AttackAnticipating&&g.AttackPose>.55f);k++)g.Simulate(1f/60);
 if(freeze)typeof(Combat05BValidation).GetMethod("Freeze",BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,new object[]{s,g});else Terrain04C.Motion(s,g,Vector3.right*6,.04f);for(int k=0;k<30;k++)g.Simulate(1f/60);
 bool pass=g.AttackCount==0&&(!freeze||g.IsFrozen);File.AppendAllText(Combat06B.O+"/interruptions.txt",(pass?"PASS ":"FAIL ")+(freeze?"tactical freezing":"liquid strike")+" interrupts pending attack; attackCount="+g.AttackCount+" frozen="+g.IsFrozen+"\n");if(!pass)throw new Exception("Attack interruption failed");}}
 }
}
