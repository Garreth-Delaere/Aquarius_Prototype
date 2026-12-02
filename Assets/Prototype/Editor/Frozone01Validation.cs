using System;using System.IO;using System.Reflection;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public static class Frozone01Validation
 {
  static readonly BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
  public static string Output="Builds/Frozone01";
  static void Require(bool ok,string s){File.AppendAllText(Output+"/validation.txt",(ok?"PASS ":"FAIL ")+s+"\n");if(!ok)throw new Exception(s);}
  public static Vector3 Velocity(FirstPersonMotor m)=>(Vector3)typeof(FirstPersonMotor).GetField("horizontalVelocity",Private).GetValue(m);
  public static void SetF(StreamManipulator b,bool on){typeof(StreamManipulator).GetProperty("IsGuidedInputHeld").SetValue(b,on);typeof(StreamManipulator).GetProperty("GuidedFrontAvailable").SetValue(b,on);}
  [MenuItem("Aquarius/Frozone01/Validate experiment (save first)")]
  public static void Menu(){if(EditorApplication.isPlayingOrWillChangePlaymode||!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var previous=EditorSceneManager.GetSceneManagerSetup();try{Run();}finally{EditorSceneManager.RestoreSceneManagerSetup(previous);}}
  public static void Run()
  {
   Directory.CreateDirectory(Output);File.WriteAllText(Output+"/validation.txt","Scripted actual-motor ice fixtures, not human freehand. Static slopes isolate traction from ongoing construction; additional live growth cases exercise both together.\n");File.WriteAllText(Output+"/comparison.csv","angle,experiment,F,Hz,distance,speed,maxSpeed,backward\n");
   foreach(float dt in new[]{1f/30,1f/60,1f/144})
   {
    foreach(float slope in new[]{12f,28f,42f,-20f}){Case(slope,false,true,dt);Case(slope,true,true,dt);}
    Case(-20,true,false,dt);
   }
   Live();FastCurve();
  }
  public static CavernRescueOnboarding Setup(float angle,bool experiment,float dt)
  {
   EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var s=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();var m=s.player;var b=s.bending;var w=b.water;
   typeof(FirstPersonMotor).GetMethod("Awake",Private).Invoke(m,null);s.cameraOwner.Initialize();s.Initialize();s.SkipOpening();m.enableIceSliding=false;m.enableFrozoneMovement=experiment;m.ExternalInputBlocked=false;b.ExternalInputBlocked=false;
   w.Initialize();w.ResetWater();var template=w.GetComponent<WaterIceSurface>();template.maximumRingsPerRun=512;template.hoverAmplitude=0;
   float tangent=Mathf.Tan(angle*Mathf.Deg2Rad);var origin=new Vector3(5000,30,5000);var from=origin+new Vector3(0,-20*tangent,-20);var to=origin+new Vector3(0,40*tangent,40);
   w.AddControlledWater(240,from);if(!w.TryGuidedSection(from,to,240,null,out var reason))throw new Exception("Fixture ice: "+reason);w.EndGuidedConstruction();
   var c=m.GetComponent<CharacterController>();c.enabled=false;m.transform.SetPositionAndRotation(origin+Vector3.up*.2f,Quaternion.identity);c.enabled=true;b.view.transform.localRotation=Quaternion.Euler(-angle,0,0);Physics.SyncTransforms();
   for(int i=0;i<Mathf.CeilToInt(.2f/dt);i++)m.SimulateMovement(Vector2.zero,false,dt);
   return s;
  }
  static void Case(float angle,bool experiment,bool held,float dt)
  {
   var s=Setup(angle,experiment,dt);var m=s.player;var b=s.bending;SetF(b,held);float start=m.transform.position.z,max=0;bool backwards=false,entered=false;
   for(int i=0;i<Mathf.CeilToInt(2.4f/dt);i++){m.SimulateMovement(Vector2.up,false,dt);max=Mathf.Max(max,m.HorizontalSpeed);backwards|=Velocity(m).z<-.15f;entered|=m.IsFrozoneSliding;}
   float distance=m.transform.position.z-start;File.AppendAllText(Output+"/comparison.csv",FormattableString.Invariant($"{angle},{experiment},{held},{1/dt:F0},{distance:F3},{Velocity(m).z:F3},{max:F3},{backwards}\n"));
   Require(max<=m.guidedMaximumSpeed+.1f,"bounded speed "+angle+" degrees "+1/dt+"Hz");
   if(experiment&&held)
   {
    Require(entered,"F mode enters on real frozen geometry "+angle);
    if(angle==12)Require(distance>5&&!backwards,"gentle ascent remains traversable");
    if(angle==42)Require(backwards,"steep ascent loses traction and moves backwards under forward input");
    if(angle<0)
    {
     Require(max>m.walkingSpeed+2,"downhill gravity accumulates momentum");
     float before=m.HorizontalSpeed;b.StopGuided();m.SimulateMovement(Vector2.up,false,dt);Require(Mathf.Abs(m.HorizontalSpeed-before)<=m.guidedExitDeceleration*dt+.15f&&!m.IsFrozoneSliding,"F release decelerates without instant speed snap");
     for(int i=0;i<Mathf.CeilToInt(.7f/dt);i++)m.SimulateMovement(Vector2.up,false,dt);Require(!m.RecoveringGuidedTraction&&Mathf.Abs(m.HorizontalSpeed-m.walkingSpeed)<.1f,"ordinary traction restored");
     SetF(b,true);for(int i=0;i<Mathf.CeilToInt(.5f/dt);i++)m.SimulateMovement(Vector2.up,false,dt);int jumps=m.JumpCount;m.SimulateMovement(Vector2.up,true,dt,false,false,true);Require(m.JumpCount==jumps+1&&!m.IsFrozoneSliding,"jump leaves guided traction state");
     m.ResetPlayer();Require(!m.IsFrozoneSliding&&!m.RecoveringGuidedTraction&&m.HorizontalSpeed==0&&!b.IsGuidedInputHeld,"reset clears momentum and guided state");
    }
   }
   else Require(!entered&&Mathf.Abs(m.HorizontalSpeed-m.walkingSpeed)<.15f,"ordinary/freeform ice retains normal traction");
  }
  static void FastCurve()
  {
   var s=Setup(0,true,1f/60);var m=s.player;var b=s.bending;var w=b.water;w.ResetWater();
   var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=new Vector3(5000,29.45f,4999);floor.transform.localScale=new Vector3(5,1,3);Physics.SyncTransforms();
   var p=b.portableWater;p.requireGourdPickup=false;p.gateWithTutorial=false;p.Initialize();w.AddControlledWater(160,new Vector3(5000,32,5002));float peak=0;
   for(int i=0;i<130;i++){m.transform.rotation=Quaternion.Euler(0,i*.3f,0);b.view.transform.localRotation=Quaternion.Euler(12,0,0);b.TickGuidedConstruction(1f/60);m.SimulateMovement(Vector2.up,false,1f/60);peak=Mathf.Max(peak,m.HorizontalSpeed);}
   File.AppendAllText(Output+"/validation.txt",$"Fast curved descent: final={m.transform.position}, peak={peak}\n");
   Require(peak>4&&m.transform.position.y>26&&m.transform.position.z>5005,"faster curved descent remains supported and steerable");
  }
  static void Live()
  {
   var s=Setup(0,true,1f/60);var m=s.player;var b=s.bending;var w=b.water;w.ResetWater();var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=new Vector3(5000,29.45f,4999);floor.transform.localScale=new Vector3(5,1,3);Physics.SyncTransforms();
   var p=b.portableWater;p.requireGourdPickup=false;p.gateWithTutorial=false;p.Initialize();w.AddControlledWater(160,new Vector3(5000,32,5002));int initial=160+p.StoredQuantity;int versions=b.GuidedCommitVersion;
   for(int i=0;i<240;i++){b.view.transform.localRotation=Quaternion.Euler(-Mathf.Lerp(12,42,Mathf.Clamp01((i-60)/80f)),0,0);b.TickGuidedConstruction(1f/60);m.SimulateMovement(Vector2.up,false,1f/60);}
   int total=p.StoredQuantity+w.SelectedCount;foreach(var ice in w.FrozenStructures)total+=ice.Snapshot.Count;
   File.AppendAllText(Output+"/validation.txt",$"Live gentle-to-steep growth final={m.transform.position}, velocity={Velocity(m)}, state={m.IsFrozoneSliding}, status={b.GuidedStatus}, commits={b.GuidedCommitVersion-versions}\n");
   Require(total==initial,"live held plus reserve quantity conserved");Require(b.GuidedCommitVersion>versions,"live free-inclination geometry successfully constructed");
   Vector3 feet=m.transform.position;float targetAngle=Mathf.Atan2((b.GuidedFront-feet).y,Vector3.ProjectOnPlane(b.GuidedFront-feet,Vector3.up).magnitude)*Mathf.Rad2Deg;
   File.AppendAllText(Output+"/validation.txt","Last live target angle relative current feet="+targetAngle+"\n");
   Require(Velocity(m).z<-.1f,"live progressively steeper ascent slides backwards");
   Require(targetAngle>30,"actual construction front exceeds the old18-degree cap");
   b.StopGuided();m.SimulateMovement(Vector2.up,false,1f/60);Require(!m.IsFrozoneSliding,"live F release exits mode");
   // At the approved gentle pitch, actual growth still supports a steerable curve.
   s=Setup(0,true,1f/60);m=s.player;b=s.bending;w=b.water;w.ResetWater();floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=new Vector3(5000,29.45f,4999);floor.transform.localScale=new Vector3(5,1,3);Physics.SyncTransforms();
   p=b.portableWater;p.requireGourdPickup=false;p.gateWithTutorial=false;p.Initialize();w.AddControlledWater(160,new Vector3(5000,32,5002));
   for(int i=0;i<150;i++){m.transform.rotation=Quaternion.Euler(0,i*.25f,0);b.view.transform.localRotation=Quaternion.Euler(-10,0,0);b.TickGuidedConstruction(1f/60);m.SimulateMovement(Vector2.up,false,1f/60);}
   Require(m.transform.position.z>5005&&m.transform.position.y>30,"live curved ascent remains supported");
   // Verify steep target geometry and near-vertical safety without any camera constraint.
   b.StopGuided();b.view.transform.localRotation=Quaternion.Euler(-45,0,0);for(int i=0;i<7;i++)b.TickGuidedConstruction(1f/60);
   float requested=b.view.transform.eulerAngles.x;Require(Mathf.Abs(Mathf.DeltaAngle(requested,-45))<.01f,"construction does not restrict camera aiming");
   b.StopGuided();w.ResetWater();w.AddControlledWater(12,m.transform.position+Vector3.up*2);b.view.transform.localRotation=Quaternion.identity;for(int i=0;i<7;i++)b.TickGuidedConstruction(1f/60);w.Release();p.ProcessStorageInput(false,false,1f/60);
   // Depletion is also checked with unavailable reserve so a rejected commit cannot keep traction active.
   p.requireGourdPickup=true;m.transform.position+=Vector3.forward;for(int i=0;i<7;i++)b.TickGuidedConstruction(1f/60);
   m.SimulateMovement(Vector2.zero,false,1f/60);Require(!b.GuidedFrontAvailable&&!m.IsFrozoneSliding,"water exhaustion ends guided traction and front effects");
  }
 }
}
