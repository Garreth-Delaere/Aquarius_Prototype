using System;using System.IO;using System.Linq;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor {
public static class RefocusStageBValidation {
public static void Check(bool yes,string message){Directory.CreateDirectory(RefocusStageBBuilder.Output);File.AppendAllText(RefocusStageBBuilder.Output+"/validation.txt",(yes?"PASS ":"FAIL ")+message+"\n");if(!yes)throw new Exception(message);}
 public static void Run(){File.WriteAllText(RefocusStageBBuilder.Output+"/validation.txt","Scripted ordinary-control replay; no prearranged water or ice. Human usability not established.\n");Dialogue();Cave();var replay=new ValleyControlReplay();replay.Initialize();while(!replay.Done)replay.Step();Recovery();CoreRefocus01Validation.Chamber();Check(true,"spire ascent still feasible with unchanged freeform mechanics");GameFeel01Validation.StageC();Check(true,"approved jump buffer/coyote, melt feedback, droplets and companion regressions");GameFeel01Validation.StageA();Check(true,"original cave mouth, lake leap/landing and walk-out regressions");}
 static void Recovery(){var s=Frozone03Validation.SetupChamber();var m=s.player;var c=m.GetComponent<CharacterController>();Frozone03Validation.Pose(m,s.tutorial.tutorialSpace,s.tutorial.tutorialSpace.InverseTransformPoint(new Vector3(36.8f,7.33f,15)));int reset=m.ResetVersion;
 // Deliberately leave a high ledge and walk around its southern foot to a replenishing source.
 foreach(var goal in new[]{new Vector3(28,0,9),new Vector3(26,0,-8),new Vector3(18,1.15f,-5)}){for(int i=0;i<650;i++){var delta=Vector3.ProjectOnPlane(goal-m.transform.position,Vector3.up);if(delta.magnitude<.45f)break;m.transform.rotation=Quaternion.LookRotation(delta);m.SimulateMovement(Vector2.up,i%70==12,1f/60);}Check(Vector2.Distance(new Vector2(m.transform.position.x,m.transform.position.z),new Vector2(goal.x,goal.z))<.7f,"failed-jump walk-out "+goal+" actual="+m.transform.position);}
 Check(reset==m.ResetVersion,"recovery without start respawn");var src=UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None).Single(x=>x.name=="Contested spring");s.bending.view.transform.LookAt(src.transform.position);s.bending.ProcessGameplayInput(true,true,false,Vector2.zero,0,1f/60,false);for(int i=0;i<150;i++){s.bending.ProcessGameplayInput(true,false,false,Vector2.zero,0,1f/60,false);s.bending.water.SimulateStep(1f/60);}Check(s.bending.water.SelectedCount==160,"recovery source supplies another ordinary draw");}
static void Dialogue(){foreach(float dt in new[]{1f/30,1f/60,1f/144}){var s=Frozone03Validation.SetupChamber();s.enabled=true;Refinement03Validation.RescueBeside(s,dt);Check(s.ConversationLineCount==7&&!s.AwaitingAcceptance,"restored seven-line conversation without choice");for(int i=0;i<7;i++){Check(!s.AwaitingAcceptance,"no response at beat "+i);Check(s.SpiritIdentityKnown==(i>3),"speaker identity at beat "+i);s.ProcessDialogueInput(false);s.ProcessDialogueInput(true);}Check(s.powerSharing.IsActive,"original power transfer begins");for(int i=0;i<Mathf.CeilToInt((s.powerSharing.Duration+.3f)/dt);i++)s.Advance(dt);Check(s.PowersShared&&!s.ControlsLocked,"power transfer unlock "+1/dt+"Hz");s.player.ResetPlayer();s.Advance(dt);Check(!s.SpiritIdentityKnown&&!s.PowersShared,"narrative reset");}}
static void Cave(){var s=Frozone03Validation.SetupChamber();var added=GameObject.Find(RefocusStageBBuilder.RootName);var source=added.GetComponentsInChildren<WaterSource>().Single(x=>x.name=="Spire midway resting puddle");Check(!source.limitDraws&&source.DrawsRemaining==int.MaxValue,"midway spire source replenishes");var ray=new Ray(source.transform.position+Vector3.up*1.5f,Vector3.down);Check(source.TryPick(ray,6,out _),"midway source selectable");var repairs=AssetDatabase.FindAssets("t:Mesh",new[]{RefocusStageBBuilder.Folder}).Select(x=>AssetDatabase.LoadAssetAtPath<Mesh>(AssetDatabase.GUIDToAssetPath(x))).Where(x=>AssetDatabase.GetAssetPath(x).Contains("CaveRepair")).ToArray();Check(repairs.Length>8,"architectural cave shells received solid skins");int tested=0;Physics.SyncTransforms();foreach(var mf in UnityEngine.Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None)){if(mf.sharedMesh==null||!AssetDatabase.GetAssetPath(mf.sharedMesh).Contains("CaveRepair"))continue;var m=mf.sharedMesh;var v=m.vertices;var ix=m.triangles;var col=mf.GetComponent<MeshCollider>();Check(col!=null&&col.sharedMesh==m,"visual/collision match "+mf.name);for(int i=0;i<Mathf.Min(ix.Length/2,120);i+=3){var a=mf.transform.TransformPoint(v[ix[i]]);var b=mf.transform.TransformPoint(v[ix[i+1]]);var c=mf.transform.TransformPoint(v[ix[i+2]]);var n=Vector3.Cross(b-a,c-a).normalized;if(n.sqrMagnitude<.5f)continue;var p=(a+b+c)/3;bool front=col.Raycast(new Ray(p+n*.1f,-n),out _,1);bool back=col.Raycast(new Ray(p-n*.65f,n),out _,1.2f);Check(front&&back,"two-sided solid collision "+mf.name);tested++;break;}}Check(tested>8,"sampled repairs stop rays from both sides");}
}
// Test-only controls: WASD/jump/sprint, RMB, mouse aim/depth and LMB are replayed through
// the same gameplay entry points. Never writes droplet positions or constructs ice directly.
public sealed class ValleyControlReplay {
 public CavernRescueOnboarding Story {get;private set;}public bool Done {get;private set;}public string Action {get;private set;}
 FirstPersonMotor m;StreamManipulator b;WaterStream w;int task,tick,frame,sculptClock;Vector3 from,to,previousAim;bool first=true;int reset;float wheel;
 const float dt=1f/60;
 readonly Vector3[] walks={new Vector3(18,1.15f,-5),new Vector3(24,1.9f,-3),new Vector3(28,2.7f,-.2f),new Vector3(30,3.8f,5),new Vector3(37,7.3f,15),new Vector3(32,10.5f,26),new Vector3(31,11.4f,30),new Vector3(29.5f,12.3f,31),new Vector3(29,13.4f,34),new Vector3(29,16.8f,22)};
 public void Initialize(bool alreadyLoaded=false){Story=alreadyLoaded?UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>():Frozone03Validation.SetupChamber();m=Story.player;b=Story.bending;w=b.water;if(alreadyLoaded){Story.Initialize();Story.SkipOpening();w.Initialize();w.ResetWater();Story.enabled=false;}Story.player.enabled=false;Story.look.enabled=false;Story.bending.enabled=false;Story.cameraOwner.enabled=false;Story.tutorial.enabled=false;Story.education.enabled=false;Story.tutorial.traversal.enabled=false;Story.tutorial.traversal.guidedChamber.enabled=false;Story.companion.enabled=false;
 b.ExternalInputBlocked=false;m.ExternalInputBlocked=false;if(alreadyLoaded)w.enabled=false;Frozone03Validation.Pose(m,Story.tutorial.tutorialSpace,Story.tutorial.tutorialSpace.InverseTransformPoint(new Vector3(4,.05f,-14)));reset=m.ResetVersion;
 }
 void Log(string text)=>File.AppendAllText(RefocusStageBBuilder.Output+"/control-replay.txt",frame+" "+text+"\n");
 void Next(){Log(Action+" complete at "+m.transform.position+" frozen="+w.FrozenCount+" units="+w.Droplets.Count);task++;tick=0;first=true;}
 public void Step(){if(Done)return;frame++;tick++;if(frame>24000)throw new Exception("Control replay timeout: "+Action+" "+m.transform.position);if(m.ResetVersion!=reset)throw new Exception("Unexpected respawn");
 // First ordinary parkour, followed by three freeform sculpting obstacles.
 if(task<4){Walk(walks[task],task>0);return;}
 switch(task){
 case 4:Draw("Exposed shelf pool");break;
 case 5:Sculpt(new Vector3(32.4f,3.95f,7.8f),new Vector3(34.5f,7.45f,12));break;
 case 6:Walk(walks[4],true);break;
 case 7:Draw("East recovery spring");break;
 case 8:Sculpt(new Vector3(35.3f,7.45f,18),new Vector3(33.9f,10.65f,23.5f));break;
 case 9:Walk(walks[5],true);break;
 case 10:Walk(walks[6],true);break;
 case 11:Walk(walks[7],true);break;
 case 12:Walk(walks[8],true);break;
 case 13:Draw("Final approach spring");break;
 case 14:Sculpt(new Vector3(29,13.55f,31.2f),new Vector3(29,16.95f,24.8f));break;
 case 15:Walk(walks[9],true);break;
 default:Action="Rest at Spirit Fountain";Input(false);if(tick<90)break;RefocusStageBValidation.Check(Vector3.Distance(m.transform.position,Story.fountainGoal.position)<3,"lake-to-Fountain ordinary-control replay complete");RefocusStageBValidation.Check(w.FrozenStructures.Sum(x=>x.Snapshot.Count)+w.Droplets.Count==480,"three ordinary draws conserved across frozen and liquid water");Done=true;Log("COMPLETE");break;
 }
 }
 void Aim(Vector3 target){var d=target-b.view.transform.position;if(d.sqrMagnitude<.01f)return;var rot=Quaternion.LookRotation(d);float turn=Quaternion.Angle(b.view.transform.rotation,rot);b.view.transform.rotation=rot;previousAim=new Vector3(turn/.1f,0,0);}
 void Input(bool held,bool pressed=false,bool jump=false,Vector2 move=default,bool sprint=false){b.ProcessGameplayInput(held,pressed,false,new Vector2(previousAim.x,0),wheel,dt,b.CompleteFreezeActive);if(!w.IsHeld)typeof(StreamManipulator).GetField("completeFreeze",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(b,false); // Native LateUpdate clears this completed input latch too.
 wheel=0;previousAim=Vector3.zero;w.SimulateStep(dt);m.SimulateMovement(move,jump,dt,sprint);}
 void Walk(Vector3 target,bool jump){Action="W/Space to "+target;var delta=Vector3.ProjectOnPlane(target-m.transform.position,Vector3.up);if(delta.magnitude<.45f&&m.transform.position.y>target.y-.45f){Input(false);Next();return;}m.transform.rotation=Quaternion.LookRotation(delta);Aim(target+Vector3.up*1.25f);Input(false,false,jump&&(tick==12||tick%55==0),Vector2.up,false);if(tick%120==0)Log(Action+" actual="+m.transform.position);if(tick>900)throw new Exception(Action+" blocked at "+m.transform.position);}
 void Draw(string name){Action="RMB draw "+name;var src=UnityEngine.Object.FindObjectsByType<WaterSource>(FindObjectsSortMode.None).Single(s=>s.name==name);Aim(src.transform.position);Input(true,tick==1);if(tick>130){RefocusStageBValidation.Check(w.IsHeld&&w.SelectedCount>120,"ordinary RMB collection "+name);Next();}}
 void Sculpt(Vector3 a,Vector3 end){Action="Mouse/scroll sculpt and LMB freeze";
 if(first){first=false;from=a;to=end;sculptClock=0;}
 var approach=Vector3.ProjectOnPlane(from-m.transform.position,Vector3.up);
 if(sculptClock==0&&approach.magnitude>.3f){m.transform.rotation=Quaternion.LookRotation(approach);Aim(from);wheel=(Vector3.Distance(b.view.transform.position,from)-b.CurrentHoldDistance)/b.scrollSensitivity;Input(true,false,false,Vector2.up);return;}
 sculptClock++;
 // Bring the water to the near lip, then sweep/depth-extend quickly to the far lip.
 float phase=sculptClock<=35?0:Mathf.Clamp01((sculptClock-35)/30f);Vector3 aim=Vector3.Lerp(from,to,phase);
 Aim(aim);float requested=Vector3.Distance(b.view.transform.position,aim);wheel=(requested-b.CurrentHoldDistance)/b.scrollSensitivity;
 if(sculptClock==66)b.ProcessPrimaryClick();Input(true);
 if((sculptClock>=140&&!w.IsHeld)||sculptClock==400){RefocusStageBValidation.Check(w.FrozenCount>0&&!w.IsHeld,"input-only progressive ice formed selected="+w.SelectedCount+" reason="+w.FreezeMessage+" partial="+w.PartialFreezeMessage);var box=w.FrozenStructures.Last().Surface.Collision.bounds;Log("bridge "+box+" from="+from+" to="+to);Next();}
 }
}
}
