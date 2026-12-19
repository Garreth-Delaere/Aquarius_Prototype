using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor {
 public static class Combat06BRevision {
 public const string O="Builds/Combat06BRevision";const float Dt=1f/60;
 static int passed,failed;
 static void Check(bool ok,string message){File.AppendAllText(O+"/validation.txt",(ok?"PASS ":"FAIL ")+message+"\n");if(!ok)throw new Exception(message);passed++;}
 static void Group(string name,Action a){try{a();}catch(Exception e){failed++;File.AppendAllText(O+"/validation.txt",name+": "+e+"\n");}}
 static void Invoke(Type t,string n,params object[] args)=>t.GetMethod(n,BindingFlags.Static|BindingFlags.NonPublic).Invoke(null,args);
 public static void Apply(){Directory.CreateDirectory(O);EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var l=s.look;var b=s.bending;var h=s.player.GetComponent<FirstPersonHeadBob>();var r=b.water.GetComponent<WaterDropletRenderer>();
 l.enableBendingFocus=true;l.allowBendingCameraLock=true;l.bendingLookMultiplier=.6f;l.controlledWater=b.water;
 h.bendingFovIncrease=10;h.bendingFovBlendSpeed=8;b.manipulationAreaFraction=.8f;b.gestureResponsiveness=1;
 r.smoothLeadingSurface=true;r.neckBodyFraction=.3f;r.neckLengthInHeadRadii=2.5f;r.surfaceTaper=1.1f;
 var ids=new System.Collections.Generic.List<string>();foreach(var o in new UnityEngine.Object[]{l,b,h,r}){EditorUtility.SetDirty(o);ids.Add(unchecked((long)GlobalObjectId.GetGlobalObjectIdSlow(o).targetObjectId).ToString());}
 EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());File.WriteAllLines(O+"/changed.txt",ids);
 Run();}
 public static void Run(){Directory.CreateDirectory(O);File.WriteAllText(O+"/validation.txt","Native camera, physics and arranged raw input. Not physical keyboard or human comfort testing.\n");passed=failed=0;
 Group("focus and lock",Controls);Group("surface",Surface);
 Group("extension/recollection",()=>{Directory.CreateDirectory(Combat06B.O);Invoke(typeof(Combat06BValidation),"Traces");Check(true,"all four unchanged slow/fast near/far physical extension and rapid recollection traces pass");});
 Group("slow bridge",()=>{Invoke(typeof(Combat06BValidation),"Bridge",1.2f,8f);Check(true,"native player crosses actual gap on slowly sculpted, progressively frozen bridge");});
 Group("fast bridge",()=>{Invoke(typeof(Combat06BValidation),"Bridge",6f,2f);Check(true,"fast sculpting and progressive freezing preserve paid water and walkable support");});
 Group("combat",()=>{Directory.CreateDirectory(Combat06A.O);Invoke(typeof(Combat06AValidation),"Impacts");Check(true,"existing liquid durability, launch, tactical freeze/melt at30/60/144Hz pass");});
 File.AppendAllText(O+"/validation.txt","SUMMARY passes="+passed+" failed groups="+failed+"\n");if(failed>0)throw new Exception(failed+" revision validation groups failed");Evidence();Performance();}
 static void Controls(){var s=Terrain04C.Arena();var l=s.look;var b=s.bending;var w=b.water;var h=s.player.GetComponent<FirstPersonHeadBob>();var cam=b.view;
 l.ExternalInputBlocked=false;l.ExternalCursorReleased=false;s.player.transform.rotation=Quaternion.identity;l.ResetPitch();w.ResetWater();l.ApplyLookDelta(new Vector2(10,0));Check(Mathf.Abs(s.player.transform.eulerAngles.y-1)<.01f&&!l.CameraLocked,"exploration retains100% sensitivity");
 b.PreparePortableDraw(4,out var origin);w.AddControlledWater(160,origin);l.ApplyLookDelta(new Vector2(10,0));Check(Mathf.Abs(s.player.transform.eulerAngles.y-1.6f)<.01f&&l.BendingFocusActive,"bending uses60% camera sensitivity");
 var rotation=s.player.transform.rotation;var pitch=l.cameraPivot.localRotation;l.ApplyLookDelta(new Vector2(80,40),true);b.ProcessGameplayInput(true,false,false,new Vector2(80,40),0,Dt,false);Check(l.CameraLocked&&Quaternion.Angle(rotation,s.player.transform.rotation)<.001f&&Quaternion.Angle(pitch,l.cameraPivot.localRotation)<.001f&&b.FocusPoint.magnitude>.01f,"Ctrl locks both look axes while raw gestures still move guide");
 for(int k=0;k<200;k++){l.ApplyLookDelta(new Vector2(100,100),true);b.ProcessGameplayInput(true,false,false,new Vector2(100,100),0,Dt,false);w.SimulateStep(Dt);w.GetComponent<WaterDropletRenderer>().Show(w);}
 var area=b.ManipulationHalfArea;var point=b.FocusPoint;var vp=cam.WorldToViewportPoint(b.ManipulationTarget);Check(Mathf.Abs(point.x)<=area.x+.001f&&Mathf.Abs(point.y)<=area.y+.001f&&vp.x>0&&vp.x<1&&vp.y>0&&vp.y<1,"repeated gestures stay inside finite camera-relative visible target area");
 l.ApplyLookDelta(new Vector2(-30,-30),true);b.ProcessGameplayInput(true,false,false,new Vector2(-30,-30),0,Dt,false);Check(b.FocusPoint.x<point.x&&b.FocusPoint.y<point.y,"direction reversal responds immediately without accumulated edge debt");
 float oldDistance=b.CurrentHoldDistance;b.ProcessGameplayInput(true,false,false,Vector2.zero,120,Dt,false);Check(b.CurrentHoldDistance>oldDistance&&l.CameraLocked,"depth scroll works during lock");
 for(int k=0;k<90;k++)h.Simulate(Dt,true);Check(Mathf.Abs(h.FovOffset-10)<.1f&&Mathf.Abs(cam.fieldOfView-h.NormalFov-10)<.1f,"existing FOV writer smoothly reaches+10 degrees while locked");
 point=b.FocusPoint;l.ApplyLookDelta(Vector2.zero,false);Check(!l.CameraLocked&&Quaternion.Angle(rotation,s.player.transform.rotation)<.001f&&b.FocusPoint==point,"unlock has no camera backlog or water recenter");l.ApplyLookDelta(new Vector2(10,0),false);Check(Mathf.Abs(Mathf.DeltaAngle(rotation.eulerAngles.y,s.player.transform.eulerAngles.y)-.6f)<.01f,"next unlocked delta uses ordinary bending sensitivity");
 var pos=s.player.transform.position;s.player.SimulateMovement(Vector2.up,false,Dt);Check(Vector3.Distance(pos,s.player.transform.position)>.001f,"player movement remains available");Check(l.ConsumesCrouch(true),"bending camera lock takes contextual priority over crouch");
 l.enableBendingFocus=false;l.ApplyLookDelta(new Vector2(10,0),true);Check(l.AppliedLookMultiplier==1&&!l.CameraLocked&&!l.ConsumesCrouch(true),"single focus toggle restores original coupled100% camera and Ctrl crouch");
 for(int k=0;k<90;k++)h.Simulate(Dt,true);Check(h.FovOffset<.1f,"baseline toggle restores normal FOV");l.enableBendingFocus=true;l.ApplyLookDelta(Vector2.zero,true);w.Release();Check(!l.CameraLocked&&!l.BendingFocusActive&&!l.ConsumesCrouch(true),"water release immediately exits lock and restores crouch context");
 w.AddControlledWater(20,origin);l.ApplyLookDelta(Vector2.zero,true);l.ExternalInputBlocked=true;Check(!l.CameraLocked&&!l.BendingFocusActive,"defeat/dialogue input blocking exits focus");l.ExternalInputBlocked=false;l.ResetPitch();Check(!l.CameraLocked,"reset clears lock request");
 w.ResetWater();b.PreparePortableDraw(4,out origin);w.AddControlledWater(160,origin);l.ApplyLookDelta(Vector2.zero,true);b.ProcessPrimaryClick();Check(b.CompleteFreezeActive&&l.CameraLocked,"LMB starts complete progressive freezing during camera lock");
 for(int k=0;k<300&&w.IsHeld;k++){b.ProcessGameplayInput(true,false,false,Vector2.zero,0,Dt,true);w.SimulateStep(Dt);}
 Check(!w.IsHeld&&w.FrozenStructures.Sum(f=>f.Snapshot.Count)==160&&!l.CameraLocked,"locked freezing completes all paid water and exits focus");
 foreach(var f in w.FrozenStructures.ToArray())w.Melt(f);Check(w.Droplets.Count==160,"melting returns exactly the locked frozen quantity");

 }
 static void Surface(){var s=Terrain04C.Arena();var w=s.bending.water;var r=w.GetComponent<WaterDropletRenderer>();w.ResetWater();w.AddControlledWater(160,new Vector3(7000,34,7000));var drops=(System.Collections.Generic.List<WaterStream.Droplet>)w.Droplets;
 foreach(var mode in new[]{0,1,2}){for(int i=0;i<drops.Count;i++){var d=drops[i];float t=i/(float)(drops.Count-1);d.position=new Vector3(7000,34,7000)+(mode==0?Vector3.zero:mode==1?new Vector3(-t*3,Mathf.Sin(t*4)*.3f,-t*2):Vector3.down*t*4);d.velocity=Vector3.right*10;drops[i]=d;}
 var before=drops.Select(d=>d.position).ToArray();r.Show(w);var mf=w.GetComponentsInChildren<MeshFilter>().First(f=>f.sharedMesh.name.StartsWith("Continuous rounded"));var mesh=mf.sharedMesh;
 Check(r.LeadingSurfaceVisible&&mesh.vertexCount==194&&mesh.triangles.Length/3==384,"fixed rounded mesh bounds compact/curved/vertical mode"+mode);
 Check(mesh.vertices.All(v=>float.IsFinite(v.x)&&float.IsFinite(v.y)&&float.IsFinite(v.z))&&mesh.normals.All(v=>v.sqrMagnitude>.8f)&&mf.GetComponent<Collider>()==null,"finite mesh and normals; no cosmetic collision in mode"+mode);
 Check(drops.Count==160&&drops.Select(d=>d.position).SequenceEqual(before),"rendering preserves physical count and positions mode"+mode);}
 r.smoothLeadingSurface=false;r.Show(w);Check(!r.LeadingSurfaceVisible&&w.GetComponent<ParticleSystem>().particleCount==161,"old particle silhouette remains available for A/B");r.smoothLeadingSurface=true;w.Release();r.Show(w);Check(!r.LeadingSurfaceVisible,"release hides controlled surface and preserves loose droplets");}
 static void Performance(){var s=Terrain04C.Arena();var w=s.bending.water;var r=w.GetComponent<WaterDropletRenderer>();w.ResetWater();w.AddControlledWater(160,new Vector3(7000,34,7000));var lines=new System.Collections.Generic.List<string>();
 foreach(bool mode in new[]{false,true}){r.smoothLeadingSurface=mode;for(int k=0;k<40;k++)r.Show(w);var clock=System.Diagnostics.Stopwatch.StartNew();for(int k=0;k<600;k++)r.Show(w);clock.Stop();lines.Add("smooth="+mode+" renderer.Show CPU="+(clock.Elapsed.TotalMilliseconds/600).ToString("F4")+"ms/call, displayed particles="+w.GetComponent<ParticleSystem>().particleCount);}
 lines.Add("Warm native Editor CPU microbenchmark, static160-unit compact fixture,600 calls. Excludes GPU/frame pacing and is not rendered FPS. Added surface fixed194vertices/384triangles/one draw; suppressed head particles reduce particle draw geometry. No per-frame managed mesh arrays or new physics.");File.WriteAllLines(O+"/costs.txt",lines);}
 static void Evidence(){var s=Terrain03C.Setup();s.player.GetComponent<CombatSurvival>().encounter.atmosphere.Apply(.65f);var w=s.bending.water;var origin=new Vector3(17,32.6f,101);w.ResetWater();w.AddControlledWater(160,origin);var drops=(System.Collections.Generic.List<WaterStream.Droplet>)w.Droplets;
 for(int n=0;n<drops.Count;n++){var d=drops[n];float t=n/(float)(drops.Count-1);d.position=origin+new Vector3(-Mathf.Sin(t*4)*1.3f,-t*.6f,-t*3)+new Vector3(Mathf.Sin(n*2.4f),Mathf.Cos(n*2.4f),0)*.09f;d.velocity=Vector3.right*10;drops[n]=d;}
 var r=w.GetComponent<WaterDropletRenderer>();var cam=new GameObject("Temporary revision evidence").AddComponent<Camera>();cam.fieldOfView=65;cam.transform.position=origin+new Vector3(3,.7f,-2.5f);cam.transform.LookAt(origin+new Vector3(-.2f,-.2f,-.7f));foreach(bool revised in new[]{false,true}){r.smoothLeadingSurface=revised;r.Show(w);Narrative01Evidence.Capture(cam,O+(revised?"/water-after.png":"/water-before.png"));}UnityEngine.Object.DestroyImmediate(cam.gameObject);
 File.WriteAllText(O+"/evidence.txt","Identical arranged physical water, velocities, lighting and camera; native static renders, not freehand gameplay. Rounded surface194vertices/384triangles/one draw, reusable arrays, no physics queries or fluid grid. Covered leading particles are omitted. No measured rendered-FPS claim.\n");}
 }
}
