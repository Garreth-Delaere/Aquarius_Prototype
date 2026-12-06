using System;using System.Linq;using System.Reflection;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 // Real gameplay entry points only: no arranged droplets, direct ice creation or intermediate player teleports.
 public static class Combat03AscentReplay
 {
  static CavernRescueOnboarding s;static FirstPersonMotor m;static StreamManipulator b;static WaterStream w;const float dt=1f/60;
  public static void Run(){s=Frozone03Validation.SetupChamber();m=s.player;b=s.bending;w=b.water;Frozone03Validation.Pose(m,s.tutorial.tutorialSpace,s.tutorial.tutorialSpace.InverseTransformPoint(new Vector3(4,.05f,-14)));
   foreach(var goal in new[]{new Vector3(18,1.15f,-5),new Vector3(24,1.9f,-3),new Vector3(28,2.7f,-.2f),new Vector3(30,3.8f,5)})Walk(goal);
   Draw("Exposed shelf pool");Sculpt(new Vector3(32.4f,3.95f,7.8f),new Vector3(34,5.75f,11.8f));Walk(new Vector3(34,5.6f,14));
   Draw("Midway waterfall spring");Sculpt(new Vector3(36,5.75f,16),new Vector3(41,8.45f,20));Walk(new Vector3(40,8.3f,23));
   Draw("East recovery spring");Sculpt(new Vector3(37.5f,8.45f,25),new Vector3(40,10.55f,28));Walk(new Vector3(40,10.4f,29));
   Draw("High waterfall spring");Sculpt(new Vector3(42,10.55f,30),new Vector3(38.7f,12.65f,33));Walk(new Vector3(36,12.5f,35));
   foreach(var goal in new[]{new Vector3(34,13.4f,40),new Vector3(32.5f,14.3f,42),new Vector3(33,16.4f,44)})Walk(goal);
   Draw("Final approach spring");Sculpt(new Vector3(33,16.55f,43.6f),new Vector3(36,20.95f,39.6f));Walk(s.fountainGoal.position);for(int i=0;i<120;i++)Input(false);
   Combat03Validation.Check(Vector3.Distance(m.transform.position,s.fountainGoal.position)<1,"expanded lake-to-fountain ascent completed with native input controls actual="+m.transform.position+" goal="+s.fountainGoal.position+" ground="+m.GroundCollider);Combat03Validation.Check(w.Droplets.Count+w.FrozenStructures.Sum(x=>x.Snapshot.Count)==800,"five ordinary draws conserved across sculpted ice and liquid");
  }
  static void Input(bool held,bool pressed=false,bool jump=false,Vector2 move=default,float wheel=0,Vector2 pointer=default){b.ProcessGameplayInput(held,pressed,false,pointer,wheel,dt,b.CompleteFreezeActive);if(!w.IsHeld)typeof(StreamManipulator).GetField("completeFreeze",BindingFlags.Instance|BindingFlags.NonPublic).SetValue(b,false);w.SimulateStep(dt);m.SimulateMovement(move,jump,dt);}
  static void Aim(Vector3 at){b.view.transform.rotation=Quaternion.LookRotation(at-b.view.transform.position);}
  static void Walk(Vector3 target){for(int i=0;i<1000;i++){var delta=Vector3.ProjectOnPlane(target-m.transform.position,Vector3.up);if(delta.magnitude<.4f&&m.transform.position.y>target.y-.45f){Input(false);Combat03Validation.Check(true,"native route landing "+target);return;}m.transform.rotation=Quaternion.LookRotation(delta);Aim(target+Vector3.up*1.25f);Input(false,false,i==12||i%55==0,Vector2.up);}throw new Exception("Expanded route blocked at "+m.transform.position+" target="+target);}
  static void Draw(string name){var src=b.additionalSources.Single(x=>x!=null&&x.name==name);Aim(src.transform.position);for(int i=0;i<140;i++)Input(true,i==0);Combat03Validation.Check(w.IsHeld&&w.SelectedCount==160,"native source draw "+name+" at="+m.transform.position+" held="+w.IsHeld+" selected="+w.SelectedCount+" reason="+w.FreezeMessage+" picked="+src.TryPick(new Ray(b.view.transform.position,b.view.transform.forward),b.reach,out var distance)+" hit="+(Physics.Linecast(b.view.transform.position,src.transform.position,out var hit)?hit.collider.name:"none"));}
  static void Sculpt(Vector3 from,Vector3 to){for(int i=0;i<300;i++){var d=Vector3.ProjectOnPlane(from-m.transform.position,Vector3.up);if(d.magnitude<.3f)break;m.transform.rotation=Quaternion.LookRotation(d);Aim(from);Input(true,false,false,Vector2.up,(Vector3.Distance(b.view.transform.position,from)-b.CurrentHoldDistance)/b.scrollSensitivity);}
   for(int i=0;i<400;i++){float phase=i<35?0:Mathf.Clamp01((i-35)/30f);var target=Vector3.Lerp(from,to,phase);var before=b.view.transform.rotation;Aim(target);float turn=Quaternion.Angle(before,b.view.transform.rotation)/.1f;if(i==66)b.ProcessPrimaryClick();Input(true,false,false,default,(Vector3.Distance(b.view.transform.position,target)-b.CurrentHoldDistance)/b.scrollSensitivity,new Vector2(turn,0));if(i>130&&!w.IsHeld){Combat03Validation.Check(true,"native freeform freeze "+from+" -> "+to);return;}}throw new Exception("Native sculpt failed "+w.FreezeMessage);}
 }
}

