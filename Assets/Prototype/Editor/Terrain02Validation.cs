using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEditor.SceneManagement;
namespace Aquarius.Prototype.Editor
{
 public static class Terrain02Validation
 {
  static string Output=>Terrain02.Output;static int failures;const float Dt=1f/60;
  static void Check(bool yes,string message){File.AppendAllText(Output+"/validation.txt",(yes?"PASS ":"FAIL ")+message+"\n");if(!yes)throw new Exception(message);}
  static void Group(string name,Action a){try{a();}catch(Exception e){failures++;File.AppendAllText(Output+"/validation.txt","GROUP FAILURE "+name+": "+e+"\n");}}
  static CavernRescueOnboarding Setup(){var s=Frozone03Validation.SetupChamber();s.enabled=true;s.fountainChapter.Initialize();s.player.GetComponent<CombatSurvival>().Initialize();s.player.GetComponent<CombatSurvival>().encounter.Initialize();s.SkipFullTutorial();return s;}
  static void E(CavernRescueOnboarding s){s.ProcessInteractionInput(false);Check(s.ProcessInteractionInput(true),"deliberate contextual E accepted");}
  public static void Run()
  {
   Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Terrain02: native physics and arranged inputs/poses; not human freehand or an FPS benchmark.\n");failures=0;
   Group("undisclosed directional movement",OptionalMovement);Group("restored companion waiting",Waiting);Group("landmarks and sightlines",Geography);
   Group("approved terrain/chapter/combat",()=>{Terrain01CorrectionsValidation.Run();Check(true,"approved terrain, fountain, combat, retry and prior regression chain pass");});
   if(failures>0)throw new Exception(failures+" Terrain02 groups failed");
  }
  static void OptionalMovement()
  {
   var s=(CavernRescueOnboarding)typeof(Combat04Task03Validation).GetMethod("Arena",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);var cues=s.player.GetComponent<MechanicCues>();
   for(int i=0;i<60;i++)cues.Simulate(Dt);Check(!cues.HasShownControl("dodge")&&!cues.DefencesLearned,"pursuit does not offer a directional-jump lesson or preteach it in H");
   int jumps=s.player.JumpCount;s.player.SimulateMovement(Vector2.left,true,Dt,true);Check(s.player.GetComponent<PlayerDefence>().DodgeCount==1&&s.player.JumpCount==jumps,"unannounced Shift+A+Space remains functional without a learning prerequisite");
   cues.Simulate(Dt);Check(cues.DefencesLearned&&!cues.HasShownControl("dodge"),"H records independently discovered movement without offering a contextual lesson");
   Check(s.player.GetComponent<PlayerDefence>().dodgeCooldown==.66f&&s.player.GetComponent<PlayerDefence>().shoveCooldown==.64f,"approved cooldowns preserved");
   typeof(Combat04Task03Validation).GetMethod("Dodge",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,null);Check(true,"all directional combinations, regular jumping and collision/input protection pass");
  }
  static void Waiting()
  {
   var s=Setup();var c=s.fountainChapter;SpiritFountain01Validation.Pose(s,s.fountainGoal.position+new Vector3(0,.02f,-2.8f),c.waterContact.position);
   for(int i=0;i<130;i++)SpiritFountain01Validation.Tick(s);s.bending.view.transform.LookAt(s.spirit.position);E(s);
   for(int i=0;i<20;i++)SpiritFountain01Validation.Tick(s);s.bending.view.transform.LookAt(c.waterContact.position);E(s);
   for(int i=0;i<500;i++)SpiritFountain01Validation.Tick(s);
   Check(c.Stage==SpiritFountainChapter.ChapterStage.RestoredWaiting&&!c.NameRevealed&&c.CurrentLine==null&&!s.ControlsLocked&&!s.look.ExternalInputBlocked,"full rejuvenation releases movement/look and waits without dialogue/name reveal");
   var before=s.player.transform.position;for(int i=0;i<20;i++)s.player.SimulateMovement(Vector2.left,false,Dt);Check(Vector3.Distance(before,s.player.transform.position)>.4f,"native walking remains available during the restored waiting state");
   for(int i=0;i<600;i++)c.Advance(1,true);Check(c.Stage==SpiritFountainChapter.ChapterStage.RestoredWaiting&&Vector3.Distance(s.spirit.position,c.RestoredWaitingPosition)<.1f,"ten-minute wait remains beside the fountain without automatic conclusion");
   var away=s.fountainGoal.position+new Vector3(0,.02f,-12);SpiritFountain01Validation.Pose(s,away,c.RestoredWaitingPosition);c.Advance(Dt,true);
   c.ProcessDialogueInput(false,true,Dt);c.ProcessDialogueInput(true,true,2);Check(!c.CanConclude&&!c.HasInteractionTarget&&!c.TryInteract()&&c.Stage==SpiritFountainChapter.ChapterStage.RestoredWaiting,"walking away or pressing Space cannot start conclusion");
   var returnPoint=s.fountainGoal.position+new Vector3(-2.2f,.02f,-3.3f);SpiritFountain01Validation.Pose(s,returnPoint,s.spirit.position);c.Advance(Dt,true);
   Check(c.CanConclude&&c.Prompt.Contains("Talk")&&s.BlocksSharedStorageKey,"returning exposes E conversation target with storage priority");
   var wall=GameObject.CreatePrimitive(PrimitiveType.Cube);wall.transform.position=Vector3.Lerp(s.bending.view.transform.position,s.spirit.position,.5f);wall.transform.localScale=Vector3.one*.5f;Physics.SyncTransforms();Check(!c.CanConclude,"conversation cannot start through a wall");UnityEngine.Object.DestroyImmediate(wall);Physics.SyncTransforms();
   int water=s.bending.portableWater.StoredQuantity;E(s);Check(c.Stage==SpiritFountainChapter.ChapterStage.Gratitude&&!s.ProcessInteractionInput(true)&&s.bending.portableWater.StoredQuantity==water,"one E starts existing dialogue exactly once without spending/refilling reserve");
   c.ResetChapter();Check(c.Stage==SpiritFountainChapter.ChapterStage.Travelling&&!c.NameRevealed,"reset clears waiting and conclusion state");
  }
  public static void GeometryOnly(){Geography();Terrain02.Evidence();}
  static void Geography()
  {
   var s=Setup();var target=s.fountainGoal.position+Vector3.up*4.5f;var lines=new System.Collections.Generic.List<string>();
   foreach(var view in Terrain02.Views(s))
   {
    var hit=Physics.Linecast(view.position,view.target,out var obstruction,~0,QueryTriggerInteraction.Ignore);bool visible=!hit;
    lines.Add(view.name+" eye="+view.position+" target="+target+" visible="+visible+" obstruction="+(hit?obstruction.collider.name:"none"));
   }
   File.WriteAllLines(Output+"/sightlines.txt",lines);
   foreach(var view in Terrain02.Views(s)){bool visible=!Physics.Linecast(view.position,view.target,~0,QueryTriggerInteraction.Ignore);Check(visible==view.visible,(view.visible?"fountain reveal/rediscovery at ":"temporary fountain occlusion at ")+view.name);}
   var e=s.player.GetComponent<CombatSurvival>().encounter;var a=e.atmosphere;
   foreach(var night in new[]{0f,1f}){a.Apply(night);Check(s.fountainChapter.sanctuaryLight.enabled&&s.fountainChapter.sanctuaryLight.intensity>0,"fountain remains luminous at dusk="+night);}
   Check(!a.Contains(new Vector3(0,7,29))&&!a.Contains(new Vector3(26,21,76))&&a.Contains(new Vector3(7,.05f,-26)),"original landing lake remains the only lake sanctuary");
   Check(GameObject.Find("Tall leaning spire").GetComponent<Renderer>().bounds.max.y>s.fountainGoal.position.y+10&&s.fountainGoal.position==new Vector3(45,50.35f,107),"approved fountain position and second-highest-spire context retained");
   var root=GameObject.Find(Terrain02.RootName);var filters=root.GetComponentsInChildren<MeshFilter>();Check(filters.Length==3&&root.GetComponentsInChildren<Light>().Length==0&&root.GetComponentsInChildren<Rigidbody>().Length==0,"three reused static rock meshes; no new lights, rigidbodies or navigation systems");
   var arch=GameObject.Find("Landmark 3 - Stone gate - placeholder").transform;var end=arch.position+arch.forward*6;var start=arch.position-arch.forward*6;start=Terrain02.Top(start.x,start.z,arch)+Vector3.up*.03f;
   SpiritFountain01Validation.Pose(s,start,end);s.player.ExternalInputBlocked=false;
   File.WriteAllText(Output+"/arch-walk.txt","from="+start+" target="+end+"\n");
   for(int i=0;i<360;i++){if(i%20==0)File.AppendAllText(Output+"/arch-walk.txt",i+" "+s.player.transform.position+" normal="+s.player.LastGroundNormal+" climbing="+s.player.IsClimbing+"\n");var d=Vector3.ProjectOnPlane(end-s.player.transform.position,Vector3.up);if(d.magnitude<.35f)break;s.player.transform.rotation=Quaternion.LookRotation(d);s.player.SimulateMovement(Vector2.up,false,Dt);}
   if(Vector3.ProjectOnPlane(s.player.transform.position-end,Vector3.up).magnitude>=.6f)foreach(var hit in Physics.CapsuleCastAll(s.player.transform.position+Vector3.up*.45f,s.player.transform.position+Vector3.up*1.35f,.35f,arch.forward,1.5f,~0,QueryTriggerInteraction.Ignore))File.AppendAllText(Output+"/arch-walk.txt","BLOCKER "+hit.collider.name+" "+hit.point+" normal="+hit.normal+"\n");
   Check(Vector3.ProjectOnPlane(s.player.transform.position-end,Vector3.up).magnitude<.6f,"native walking passes through the middle-lake arch without a forced jump or checkpoint");
   var original=UnityEditor.AssetDatabase.LoadAssetAtPath<Mesh>(Terrain01Corrections.Folder+"/Three lake valley ground.asset");var current=GameObject.Find("Expanded continuous valley - terrain 01").GetComponent<MeshFilter>().sharedMesh;
   var ov=original.vertices;var cv=current.vertices;int edits=0;bool outside=false;
   for(int i=0;i<ov.Length;i++){if(ov[i].x!=cv[i].x||ov[i].z!=cv[i].z)outside=true;if(Mathf.Abs(ov[i].y-cv[i].y)>.0001f){edits++;if(Vector2.Distance(new Vector2(ov[i].x,ov[i].z),new Vector2(20,41))>9)outside=true;}}
   Check(!outside&&edits>0&&edits<200&&current.triangles.Length==original.triangles.Length&&current.bounds==original.bounds,"only a small arch-bank patch changes; footprint, outer topography and triangle count retained");
   File.WriteAllText(Output+"/performance.txt","New static landmark meshes="+filters.Length+" triangles="+filters.Sum(f=>f.sharedMesh.triangles.Length/3)+". Existing three-piece gate and one shoreline rock reused/repositioned. Existing crystals relocated; no new light, water simulation or per-frame navigation query. A128-vertex local shoulder bake preserves the terrain triangle count; there is no runtime terrain generation. Not an FPS benchmark.\n");
  }
 }
}
