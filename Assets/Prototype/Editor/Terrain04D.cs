using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor {
 public static class Terrain04D {
 public const string O="Builds/Terrain04D",Folder="Assets/Prototype/Terrain04D";
 public static void Inspect(){
 Directory.CreateDirectory(O);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();var t=GameObject.Find("Expanded continuous valley - terrain 01");var m=t.GetComponent<MeshFilter>().sharedMesh;
 var lines=new System.Collections.Generic.List<string>{"Terrain transform="+t.transform.position+" scale="+t.transform.lossyScale+" rotation="+t.transform.rotation+" mesh="+AssetDatabase.GetAssetPath(m)+" vertices="+m.vertexCount+" triangles="+m.triangles.Length/3};
 foreach(var p in new[]{new Vector2(18,30),new Vector2(18,35.5f),new Vector2(20,41),new Vector2(22,46.5f),new Vector2(18,50),new Vector2(8,50),new Vector2(-6,53),new Vector2(-6,67),new Vector2(1,69),new Vector2(1,77),new Vector2(-6,84),new Vector2(-6,90),new Vector2(-6,96),new Vector2(0,100),new Vector2(8,99),new Vector2(16,98),new Vector2(18,103),new Vector2(10,85),new Vector2(13,90),new Vector2(15,95),new Vector2(17,100),new Vector2(37,89),new Vector2(47,93),new Vector2(58,99),new Vector2(68,107)}){
 t.GetComponent<MeshCollider>().Raycast(new Ray(new Vector3(p.x,120,p.y),Vector3.down),out var h,200);var top=Terrain02.Top(p.x,p.y);lines.Add(p+" ground="+h.point+" slope="+Vector3.Angle(h.normal,Vector3.up)+" highest="+top);}
 File.WriteAllLines(O+"/inspection.txt",lines);Capture("before");
 }
 public static void Capture(string suffix){var s=Terrain03C.Setup();var e=s.player.GetComponent<CombatSurvival>().encounter;var c=new GameObject("Temporary Terrain04D evidence camera").AddComponent<Camera>();c.fieldOfView=65;c.farClipPlane=400;
 Vector3[] from={new Vector3(7,29,53),new Vector3(-15,43,91),new Vector3(10,36,96),new Vector3(32,40,96)};
 Vector3[] to={new Vector3(19,12,39),new Vector3(4,27,96),new Vector3(23,32,104),new Vector3(58,31,96)};
 string[] n={"01-middle-riverside","02-northern-walk","03-fountain-foot","04-main-river-bank"};
 for(int k=0;k<n.Length;k++){e.atmosphere.Apply(0);c.transform.position=from[k];c.transform.LookAt(to[k]);Narrative01Evidence.Capture(c,O+"/"+n[k]+"-"+suffix+"-day.png");e.atmosphere.Apply(1);Narrative01Evidence.Capture(c,O+"/"+n[k]+"-"+suffix+"-night.png");}UnityEngine.Object.DestroyImmediate(c.gameObject);
 }
 public static void Diagnose(){
 var s=Terrain03C.Setup();var e=s.player.GetComponent<CombatSurvival>().encounter;var lines=new System.Collections.Generic.List<string>();
 foreach(var name in new[]{"West gate support","East gate support","Bridge stone"}){var t=GameObject.Find(name).transform;lines.Add(name+" pos="+t.position+" scale="+t.lossyScale+" bounds="+t.GetComponent<Renderer>().bounds+" axis="+t.parent.right);}
 foreach(var h in Physics.SphereCastAll(new Ray(new Vector3(20.89f,14,42),Vector3.forward),.4f,3,~0,QueryTriggerInteraction.Ignore))lines.Add("Obstruction "+h.collider.name+" "+h.point+" normal="+h.normal);
 e.GetType().GetProperty("HasBegun").SetValue(e,true);e.GetType().GetProperty("Running").SetValue(e,true);e.GetType().GetProperty("Stage").SetValue(e,WitheredEncounter.EncounterStage.Pursuit);Terrain03C.Pose(s,new Vector3(7,.05f,-26),Vector3.zero);e.journey.BeginJourney();
 Terrain03C.Pose(s,new Vector3(21,17,49),new Vector3(40,18,49));for(int k=0;k<200;k++){e.Simulate(1f/60);foreach(var g in e.population)if(g.gameObject.activeSelf&&g.Arriving)g.Simulate(1f/60);}
 var r=e.journey.regions[4];var actor=r.ambientActor;var feet=r.posts[0].position;lines.Add("Ambient player="+s.player.transform.position+" here="+r.triggerArea.Contains(s.player.transform.position)+" started="+e.journey.Started+" running="+e.Running+" emitted="+e.journey.Emitted(4)+" activeCount="+e.ActiveCount+" g="+actor.gameObject.activeSelf+" arriving="+actor.Arriving+" post="+feet+" minDistance="+e.minimumPlayerDistance+" lake="+e.atmosphere.Contains(feet));
 foreach(var col in Physics.OverlapCapsule(feet+Vector3.up*.45f,feet+Vector3.up*1.6f,.36f,~0,QueryTriggerInteraction.Ignore))lines.Add("Ambient overlap "+col.name+" "+col.bounds);
 foreach(var h in Physics.RaycastAll(feet+Vector3.up*2,Vector3.down,4,~0,QueryTriggerInteraction.Ignore))lines.Add("Ambient floor "+h.collider.name+" "+h.point+" normal="+h.normal);
 File.WriteAllLines(O+"/diagnose.txt",lines);
 }

 }
}
