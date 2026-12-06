using System;using System.Linq;using System.IO;using System.Reflection;using System.Collections.Generic;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor {
public static class StageBRefinementsValidation {
const float Dt=1f/60;
static readonly BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
public static void Check(bool success,string text){Directory.CreateDirectory(StageBRefinementsBuilder.Output);File.AppendAllText(StageBRefinementsBuilder.Output+"/validation.txt",(success?"PASS ":"FAIL ")+text+"\n");if(!success)throw new Exception(text);}
public static void Run(){File.WriteAllText(StageBRefinementsBuilder.Output+"/validation.txt","Scripted validation, not human freehand.\n");HUD();PickupAndLight();Geometry();RefocusStageBValidation.Run();Check(true,"Stage B narrative, input-only valley ascent, water accounting/recovery, spire and cave-mouth regressions");}
public static void GroundingOnly(){EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Physics.SyncTransforms();var root=GameObject.Find(StageBRefinementsBuilder.RootName).transform;var groups=root.Cast<Transform>().Where(t=>t.name.ToLowerInvariant().EndsWith("crystal")).ToArray();Check(groups.Length==7,"seven visible guidance clusters");foreach(var t in groups)Check(Physics.Raycast(t.position+Vector3.up*.1f,Vector3.down,out var hit,.3f,~0,QueryTriggerInteraction.Ignore)&&hit.normal.y>.5f,"crystal base supported by rock: "+t.name);}
static CavernRescueOnboarding Setup(){var s=Frozone03Validation.SetupChamber();s.enabled=true;return s;}
static void Set(object target,string property,object value)=>target.GetType().GetProperty(property).SetValue(target,value);
static void Tick(MechanicCues cues,float seconds){for(int i=0;i<Mathf.CeilToInt(seconds/Dt);i++)cues.Simulate(Dt);}
static void HUD(){
 var s=Setup();var m=s.player;var cues=m.GetComponent<MechanicCues>();var f=s.tutorial.tutorialSpace;
 Frozone03Validation.Pose(m,f,new Vector3(3,2.1f,-65.5f));for(int i=0;i<20;i++)m.SimulateMovement(Vector2.zero,false,Dt);
 cues.Simulate(Dt);Check(cues.ActiveControl=="jump"&&cues.LearnedControls.Count==0,"movement card precedes learned entries");m.SimulateMovement(Vector2.up,true,Dt);
 Tick(cues,cues.minimumReadTime+.05f);Check(cues.IsTransitioning&&cues.LearnedControls.Count==0,"successful jump starts a visible transition, not immediate disappearance");Tick(cues,cues.transitionDuration*.4f);Check(cues.TransitionProgress>0&&cues.TransitionProgress<1,"transition progresses smoothly");Tick(cues,cues.transitionDuration);
 Check(cues.LearnedControls.Count==2&&cues.LearnedControls.Any(x=>x.key=="WASD")&&cues.LearnedControls.Any(x=>x.key=="SPACE"),"movement/jump references accumulate");
 Frozone03Validation.Pose(m,f,new Vector3(-2,3.8f,-49));cues.Simulate(Dt);Check(cues.ActiveControl=="sprint","sprint region always offers prominent card");Check((string)typeof(MechanicCues).GetField("key",Hidden).GetValue(cues)=="LEFT SHIFT"&&(string)typeof(MechanicCues).GetField("text",Hidden).GetValue(cues)=="Sprint while walking.","exact sprint wording");for(int i=0;i<80;i++)m.SimulateMovement(Vector2.up,false,Dt,true);Tick(cues,1.3f);Check(cues.LearnedControls.Any(x=>x.key=="LEFT SHIFT"),"actual sprint becomes compact reference");Tick(cues,3);Check(cues.LearnedControls.Count==3,"no duplicate learned bindings");
 // Presentation observers: synthesize already-verified lesson discovery flags, never gameplay geometry.
 Set(s,"PowersShared",true);Set(s,"OrdinaryWaterIntroduced",true);Frozone03Validation.Pose(m,f,new Vector3(3.4f,.08f,-.8f));
 var e=s.education;foreach(var lesson in new[]{WaterbendingEducation.Lesson.Draw,WaterbendingEducation.Lesson.Sculpt,WaterbendingEducation.Lesson.Distance,WaterbendingEducation.Lesson.Freeze,WaterbendingEducation.Lesson.Melt}){
 Set(e,"CurrentLesson",lesson);cues.Simulate(Dt);string flag=lesson==WaterbendingEducation.Lesson.Draw?"Acquired":lesson==WaterbendingEducation.Lesson.Sculpt?"Sculpted":lesson==WaterbendingEducation.Lesson.Distance?"DistanceAdjusted":lesson==WaterbendingEducation.Lesson.Freeze?"Constructed":"ManuallyMelted";
 Set(e,flag,true);Tick(cues,1.4f);
 }
 Check(cues.LearnedControls.Count(x=>x.key=="LMB")==1&&cues.LearnedControls.Single(x=>x.key=="LMB").description.Contains("melt"),"freeze and melt update one LMB entry");Check(cues.LearnedControls.Any(x=>x.key=="SCROLL")&&cues.LearnedControls.Any(x=>x.key=="RMB"),"water references persist after successful actions");
 Set(e,"CurrentLesson",WaterbendingEducation.Lesson.StandOnIce);Check(typeof(WaterbendingEducation).GetMethod("ActionText",Hidden).Invoke(e,null)==null,"no redundant jump-on-ice instruction");
 Set(e,"CurrentLesson",WaterbendingEducation.Lesson.FreePractice);var storage=s.bending.portableWater;storage.TryAcquireGourd();cues.Simulate(Dt);int full=storage.StoredQuantity;
 // A brief draw followed by an immediate return must remain learned through the read/animation delay.
 Set(storage,"StoredQuantity",full-10);cues.Simulate(Dt);Set(storage,"StoredQuantity",full);Tick(cues,3);
 Check(cues.LearnedControls.Count(x=>x.key=="Q")==1&&cues.LearnedControls.Count(x=>x.key=="E")==1,"brief Q draw and E return observations survive animation delays, without duplicate E");
 m.ResetPlayer();s.Advance(Dt);cues.Simulate(Dt);Check(cues.LearnedControls.Count==0,"reset clears learned controls and pending animation");
}
static void PickupAndLight(){
 var s=Setup();var m=s.player;var f=s.tutorial.tutorialSpace;var guidance=UnityEngine.Object.FindFirstObjectByType<CaveCrystalGuidance>();guidance.Evaluate(0);Check(guidance.Illumination==0&&guidance.routeLights.All(l=>!l.enabled),"route crystals dormant before powers");
 Check(Mathf.Abs(s.pickupDistance-2)<.01f,"modest 1.65 to 2m spirit pickup range");
 var eye=s.spirit.position+Vector3.back*1.9f;var body=m.GetComponent<CharacterController>();body.enabled=false;m.transform.position+=eye-s.bending.view.transform.position;body.enabled=true;s.bending.view.transform.LookAt(s.spirit.position);Physics.SyncTransforms();Check(s.CanPickUp,"pickup succeeds at new 1.9m reach");
 var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=(eye+s.spirit.position)*.5f;wall.transform.localScale=Vector3.one*.25f;Physics.SyncTransforms();Check(!s.CanPickUp,"pickup remains blocked through a wall");UnityEngine.Object.DestroyImmediate(wall);Physics.SyncTransforms();
 body.enabled=false;m.transform.position+=Vector3.back*.7f;body.enabled=true;s.bending.view.transform.LookAt(s.spirit.position);Physics.SyncTransforms();Check(!s.CanPickUp,"unreasonable pickup distance still rejected");
 Refinement03Validation.RescueBeside(s,Dt);s.SkipCurrentConversation();for(int i=0;i<Mathf.CeilToInt((s.powerSharing.Duration+.3f)/Dt);i++)s.Advance(Dt);
 guidance.Evaluate(.2f);Check(guidance.Illumination>0&&guidance.Illumination<1,"post-transfer crystal illumination fades in");guidance.Evaluate(1);Check(guidance.routeLights.All(l=>l.enabled)&&guidance.Illumination==1,"powered route lights illuminated");
 var points=UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Where(l=>l.enabled&&l.intensity>.001f&&l.type==LightType.Point&&l.transform.position.z< -35).ToArray();Check(points.Length<=7,"cave has at most seven motivated active point lights, got "+points.Length);
 Check(points.All(l=>l.name.Contains("Crystal")||l.name.StartsWith("Pool readability")),"every active cave point light has a visible crystal or spirit-pool source");
 foreach(var ps in UnityEngine.Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Include,FindObjectsSortMode.None))if(ps.transform.position.z< -35&&(ps.name.ToLowerInvariant().Contains("leak")||ps.name.ToLowerInvariant().Contains("trickle")))Check(Mathf.Abs(ps.emission.rateOverTimeMultiplier-4)<.01f&&Mathf.Abs(ps.main.startSizeMultiplier-.04375f)<.001f,"less frequent, larger cosmetic leak: "+ps.name);
 m.ResetPlayer();s.Advance(Dt);guidance.Evaluate(Dt);Check(guidance.Illumination==0&&guidance.routeLights.All(l=>!l.enabled),"reset darkens route without changing geometry");
}
static void Geometry(){
 var s=Setup();var m=s.player;var f=s.tutorial.tutorialSpace;Physics.SyncTransforms();
 Check(Physics.Linecast(f.TransformPoint(new Vector3(12,5,29)),f.TransformPoint(new Vector3(6,5,25)),out var hit)&&hit.collider.name.StartsWith("Southwest chamber seam closure"),"obsolete southwest opening closed by visible solid rock");
 Frozone03Validation.Pose(m,f,new Vector3(12,.7f,29));m.transform.rotation=f.rotation*Quaternion.LookRotation(new Vector3(-6,0,-4));for(int i=0;i<180;i++)m.SimulateMovement(Vector2.up,false,Dt);var p=f.InverseTransformPoint(m.transform.position);Check(new Vector2(p.x-15,p.z-38).magnitude<14.5f&&p.y>-.2f,"player cannot walk through sealed void "+p);
 void Walk(Vector3 at,Vector3 target,bool jump=false){Frozone03Validation.Pose(m,f,at);for(int i=0;i<350;i++){var current=f.InverseTransformPoint(m.transform.position);var d=Vector3.ProjectOnPlane(target-current,Vector3.up);if(d.magnitude<.25f)break;m.transform.rotation=f.rotation*Quaternion.LookRotation(d);m.SimulateMovement(Vector2.up,jump&&i%60==10,Dt);}var end=f.InverseTransformPoint(m.transform.position);Check(Vector2.Distance(new Vector2(end.x,end.z),new Vector2(target.x,target.z))<.5f&&end.y>target.y-.45f,"preserved passage "+at+" -> "+target+" actual="+end);}
 Walk(new Vector3(15,2.72f,23),new Vector3(15,2.65f,29));Walk(new Vector3(8,.7f,31),new Vector3(12.8f,2.65f,27),true);Walk(new Vector3(9,10.35f,46),new Vector3(7,10.65f,49));Walk(new Vector3(7,10.65f,49),new Vector3(7,11.1f,54));
 var root=GameObject.Find("Guided Traversal 02 - Spire chamber");var objects=new[]{root,GameObject.Find("GameFeel01 - Natural mountain and reveal"),GameObject.Find(StageBRefinementsBuilder.RootName)}.SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Where(t=>t.GetComponent<Renderer>()!=null||t.GetComponent<Collider>()!=null).ToArray();var state=objects.ToDictionary(t=>t.GetInstanceID(),t=>t.localToWorldMatrix.ToString()+t.gameObject.activeSelf+":"+(t.GetComponent<Collider>()!=null?t.GetComponent<Collider>().enabled:true));
 Set(s,"PowersShared",true);Set(s.tutorial.traversal,"Ascended",true);var chamber=s.tutorial.traversal.guidedChamber;Frozone03Validation.Pose(m,f,chamber.invitationArea.center);chamber.Evaluate(true);Frozone03Validation.Pose(m,f,chamber.arrivalArea.center);chamber.Evaluate(true);
 Check(chamber.Completed&&objects.All(t=>state[t.GetInstanceID()]==t.localToWorldMatrix.ToString()+t.gameObject.activeSelf+":"+(t.GetComponent<Collider>()!=null?t.GetComponent<Collider>().enabled:true)),"spire completion changes no rock transforms, activation or collision states");
}
}}
