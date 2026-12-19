using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor {
 public static class Combat06B {
 public const string O="Builds/Combat06B",Folder="Assets/Prototype/Combat06B";
 public static float Length(WaterStream w)=>(float)typeof(WaterStream).GetField("guideLength",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(w);
 public static float Span(WaterStream w){var drops=w.Droplets;return drops.Count==0?0:drops.Max(d=>d.position.x)-drops.Min(d=>d.position.x);}
 public static float[] Trace(float speed,float seconds,float distance){var s=Terrain04C.Arena();var w=s.bending.water;var origin=new Vector3(7000,34,7000);w.ResetWater();w.AddControlledWater(160,origin);Vector3 target=origin;
 for(int i=1;i<=Mathf.RoundToInt(seconds*60);i++){target=origin+Vector3.right*(speed*i/60f);w.SetTarget(target,speed>=5?.95f:.05f,distance);w.SimulateStep(1f/60);}float len=Length(w),span=Span(w);for(int i=0;i<120;i++){w.SetTarget(target,0,distance);w.SimulateStep(1f/60);}return new[]{len,span,Length(w),Span(w)};}
 public static void Before(){Directory.CreateDirectory(O);var lines=new System.Collections.Generic.List<string>();foreach(float d in new[]{2f,4f})foreach(float v in new[]{1.2f,6f})lines.Add("distance="+d+" speed="+v+" [activeGuide,activeSpan,idle2sGuide,idle2sSpan]="+string.Join(",",Trace(v,v<5?8:2,d)));
 EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();foreach(var p in new[]{new Vector2(18,51),new Vector2(23,54),new Vector2(29,46),new Vector2(30,46),new Vector2(36,50),new Vector2(36,58)})lines.Add("Buttress ground "+p+" "+Terrain02.Top(p.x,p.y));File.WriteAllLines(O+"/before.txt",lines);Capture("before");}
 public static void Capture(string tag){var s=Terrain03C.Setup();var e=s.player.GetComponent<CombatSurvival>().encounter;var cam=new GameObject("Temporary06B composition camera").AddComponent<Camera>();cam.fieldOfView=65;cam.farClipPlane=400;
 for(int k=0;k<2;k++){cam.transform.position=k==0?Terrain02.Top(23,54)+Vector3.up*1.65f:new Vector3(10,42,37);cam.transform.LookAt(k==0?Terrain02.Top(29,46)+Vector3.up*1.5f:new Vector3(30,23,49));foreach(float night in new[]{0f,1f}){e.atmosphere.Apply(night);Narrative01Evidence.Capture(cam,O+"/buttress-"+k+"-"+tag+(night==0?"-day":"-night")+".png");}}UnityEngine.Object.DestroyImmediate(cam.gameObject);}
 public static void Validate(){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();s.bending.horizontalGuideLead=180;s.bending.verticalGuideLead=80;EditorUtility.SetDirty(s.bending);EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());Combat06BValidation.Run();}

 public static void RefineAndValidate(){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var root=GameObject.Find(Combat06BEnvironment.RootName).transform;for(int j=0;j<2;j++){var t=root.Find("Sheltered rain catchment - onward destination crystal "+j);var mesh=t.GetComponent<MeshFilter>().sharedMesh;float foot=t.position.y+mesh.bounds.min.y*t.localScale.y;float scale=2.8f*(j==0?1:.52f)/mesh.bounds.size.y;t.localScale=Vector3.one*scale;var p=t.position;p.y=foot-mesh.bounds.min.y*scale;t.position=p;EditorUtility.SetDirty(t);}EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());Combat06BValidation.Run();Capture("after");}

 public static void CaptureFinal(){Capture("after");var root=GameObject.Find(Combat06BEnvironment.RootName);File.WriteAllText(O+"/costs.txt","Localized composition: "+root.GetComponentsInChildren<MeshFilter>().Sum(f=>f.sharedMesh.triangles.Length/3)+" triangles, "+root.GetComponentsInChildren<Renderer>().Length+" renderers, "+root.GetComponentsInChildren<Light>().Length+" short-range shadowless lights, "+root.GetComponentsInChildren<Collider>().Length+" colliders. Existing water particle count and spray64/impact256/audio8/active-enemy16 limits retained. No rendered-FPS claim.\n");}

 }
}
