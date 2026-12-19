using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor {
 public static class Combat05A {
 public const string O="Builds/Combat05A";
 static void Check(bool yes,string message){File.AppendAllText(O+"/validation.txt",(yes?"PASS ":"FAIL ")+message+"\n");if(!yes)throw new Exception(message);}
 public static void Inspect(){Directory.CreateDirectory(O);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var p=s.gourdPickup.transform.position;var lines=new List<string>{"GOURD "+p+" local "+s.tutorial.tutorialSpace.InverseTransformPoint(p)};
 foreach(var r in UnityEngine.Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None))if(r.bounds.SqrDistance(p)<100)lines.Add(r.name+" | parent="+r.transform.parent?.name+" | center="+r.bounds.center+" size="+r.bounds.size+" | local="+s.tutorial.tutorialSpace.InverseTransformPoint(r.bounds.center));
 File.WriteAllLines(O+"/ceiling-inspection.txt",lines);var c=new GameObject("Temporary ceiling evidence").AddComponent<Camera>();c.fieldOfView=70;c.farClipPlane=250;c.transform.position=p+new Vector3(0,1.8f,-5);c.transform.LookAt(p+new Vector3(0,3.8f,1));Narrative01Evidence.Capture(c,O+"/ceiling-before.png");}

 public static void Apply(){Directory.CreateDirectory(O);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var ids=new List<string>();
 foreach(var g in s.player.GetComponent<CombatSurvival>().encounter.population){g.enableFreezingDamage=false;g.slowLiquidDamage=8;g.strongLiquidDamage=40;g.minimumDamageSpeed=3;g.redirectAttackAngle=70;g.impactRearmTime=.1f;g.liquidDamageInterval=.16f;ids.Add(unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(g).targetObjectId).ToString());EditorUtility.SetDirty(g);}
 var shell=GameObject.Find("Single enclosed stone passage - gourd and valley exit");
 var p=s.gourdPickup.transform.position;Physics.SyncTransforms();var report=new List<string>();
 foreach(float z in new[]{-50f,-47f,-44f,-41f})foreach(float x in new[]{4f,7f,10f}){var hits=Physics.RaycastAll(new Vector3(x,21.5f,z),Vector3.up,20,~0,QueryTriggerInteraction.Ignore).OrderBy(h=>h.distance);foreach(var h in hits)report.Add("roof "+x+","+z+" "+h.point+" "+h.collider.name);}
 File.WriteAllLines(O+"/roof-rays.txt",report);
 var patch=GameObject.CreatePrimitive(PrimitiveType.Cube);patch.name="Combat05A - closed stone exit ceiling infill";patch.transform.position=new Vector3(7,28.66f,-44.1f);patch.transform.localScale=new Vector3(11,6.68f,13.8f);patch.GetComponent<Renderer>().sharedMaterial=shell.GetComponent<Renderer>().sharedMaterial;UnityEngine.Object.DestroyImmediate(patch.GetComponent<Collider>());patch.isStatic=true;
 EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());File.WriteAllLines(O+"/changed.txt",ids);
 var c=new GameObject("Temporary ceiling evidence").AddComponent<Camera>();c.fieldOfView=70;c.farClipPlane=250;c.transform.position=p+new Vector3(0,1.8f,-5);c.transform.LookAt(p+new Vector3(0,3.8f,1));Narrative01Evidence.Capture(c,O+"/ceiling-after.png");UnityEngine.Object.DestroyImmediate(c.gameObject);
 Combat05AValidation.Run();
 }
 public static void RefreshAndValidate(){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var patch=GameObject.Find("Combat05A - closed stone exit ceiling infill");patch.transform.position=new Vector3(7,28.66f,-44.1f);patch.transform.localScale=new Vector3(11,6.68f,13.8f);EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var p=s.gourdPickup.transform.position;var c=new GameObject("Temporary ceiling evidence").AddComponent<Camera>();c.fieldOfView=70;c.farClipPlane=250;c.transform.position=p+new Vector3(0,1.8f,-5);c.transform.LookAt(p+new Vector3(0,3.8f,1));Narrative01Evidence.Capture(c,O+"/ceiling-after.png");UnityEngine.Object.DestroyImmediate(c.gameObject);Combat05AValidation.Run();}
 }
}
