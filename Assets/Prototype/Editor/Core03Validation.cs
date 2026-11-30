using System;using System.IO;using System.Linq;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
namespace Aquarius.Prototype.Editor{
public static class Core03Validation{
public const string Output="Builds/Core03Preview";
[MenuItem("Aquarius/Core 03/Validate Current Gameplay")]
public static void RunAll(){
if(EditorApplication.isPlayingOrWillChangePlaymode)return;
if(!Application.isBatchMode&&!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
var previous=EditorSceneManager.GetSceneManagerSetup();
try{StageA();StageB();StageC();Core03MovementValidation.Run();}
finally{if(previous.Any(s=>s.isLoaded))EditorSceneManager.RestoreSceneManagerSetup(previous);}}

static void Need(bool ok,string why){if(!ok)throw new Exception(why);}
public static void StageA(){Directory.CreateDirectory(Output);var report=new StringBuilder();try{
foreach(string scene in new[]{ValleySceneBuilder.ScenePath,IsolatedStartingAreaBuilder.ScenePath})foreach(float dt in new[]{1f/30,1f/60,1f/144}){
EditorSceneManager.OpenScene(scene);var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();var input=UnityEngine.Object.FindFirstObjectByType<StreamManipulator>();water.Initialize();water.ResetWater();input.portableWater.Initialize();ProgressiveFreeze01Validation.Arrange(water,ProgressiveFreeze01Validation.Origin,ProgressiveFreeze01Validation.Origin+Vector3.forward*6);
var before=water.Droplets.Select(d=>d.position).ToArray();int reserve=input.portableWater.StoredQuantity;int shots=water.Projectiles.ShotsFired;
input.ProcessGameplayInput(true,false,true,Vector2.zero,0,dt,false);Need(water.SelectedCount==160&&water.FrozenCount==0,"Gameplay F flash-froze held water");
float time=0;int frozen=0;for(int frame=0;frame<300&&water.IsHeld;frame++){
input.ProcessGameplayInput(true,false,false,Vector2.zero,frame==1?1:0,dt,true);time+=dt;
int current=water.FrozenStructures.Sum(i=>i.Snapshot.Count);if(current==frozen)continue;frozen=current;
Need(water.FrozenCount==1,"Standard body created excessive objects");Need(water.FrozenStructures[0].Snapshot.Select(d=>d.position).SequenceEqual(before.Reverse().Take(frozen)),"Actual guide tail not consumed towards tip");
Need(water.Droplets.Select(d=>d.position).SequenceEqual(before.Take(160-frozen)),"Leading liquid moved or wrong suffix consumed");
if(water.IsHeld){int count=water.SelectedCount;input.ProcessGameplayInput(true,false,false,Vector2.zero,0,dt,false);Need(water.SelectedCount==count,"LMB release consumed water");}
}
Need(frozen==160&&time<1.2f&&!water.IsHeld,"Full gradual completion failed");Need(input.portableWater.StoredQuantity==reserve&&water.Projectiles.ShotsFired==shots,"LMB spent reserve or fired projectile");
Need(water.Melt(water.FrozenStructures[0])&&water.Droplets.Count==160,"Manual recovery quantity");water.ResetWater();report.AppendLine($"PASS {scene} {1/dt:F0}Hz: LMB actual tail-to-tip, untouched leading liquid, pause/resume/full completion, F never flash freezes, no shots/reserve spending, exact melt and cleanup.");
}
File.WriteAllText(Output+"/stage-a.txt",report.ToString());}catch(Exception e){report.AppendLine("FAIL: "+e);File.WriteAllText(Output+"/stage-a.txt",report.ToString());throw;}}
public static void StageB(){Directory.CreateDirectory(Output);var report=new StringBuilder();try{
EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var input=UnityEngine.Object.FindFirstObjectByType<StreamManipulator>();var water=input.water;water.Initialize();water.ResetWater();var sensory=input.GetComponent<PlayerSensoryFeedback>();sensory.Initialize();
Need(sensory.maximumWindVolume==.5f,"Wind serialized tuning");Need(input.GetComponent<PlayerFallPresentation>().maximumImpactOffset==.9f,"Impact tuning");Need(input.iceTargetOutlineMaterial!=null&&input.iceTargetOutlineMaterial.shader.isSupported,"Outline shader missing/unsupported");
ProgressiveFreeze01Validation.Arrange(water,ProgressiveFreeze01Validation.Origin,ProgressiveFreeze01Validation.Origin+Vector3.forward*6);
for(int i=0;i<3;i++){input.ProcessGameplayInput(true,false,false,Vector2.zero,0,.1f,true);sensory.Simulate(.1f,true);}
Need(sensory.FreezingVolume>.1f,"No active crackle");var ice=water.FrozenStructures[0];
input.view.transform.position=ice.Surface.Collision.bounds.center+new Vector3(0,2,-3);input.view.transform.LookAt(ice.Surface.Collision.bounds.center);Physics.SyncTransforms();
input.ProcessGameplayInput(true,false,false,Vector2.zero,0,1f/60,false);Need(input.AimedIce==ice&&ice.Surface.IsTargetHighlighted,"Outline does not match actual melt target");
sensory.Simulate(.3f,true);Need(sensory.FreezingVolume<.01f,"Crackle did not fade on interruption");
input.view.transform.rotation=Quaternion.LookRotation(Vector3.up);input.ProcessGameplayInput(true,false,false,Vector2.zero,0,1f/60,false);Need(input.AimedIce==null&&!ice.Surface.IsTargetHighlighted,"Look-away leaves outline");
input.view.transform.LookAt(ice.Surface.Collision.bounds.center);input.ProcessGameplayInput(true,false,true,Vector2.zero,0,1f/60,false);Need(water.FrozenCount==0&&input.AimedIce==null&&water.Droplets.Count==160,"F did not melt exactly highlighted structure while holding liquid");
sensory.ResetFeedback();Need(sensory.FreezingVolume==0&&sensory.WindVolume==0,"Audio reset");water.ResetWater();
report.AppendLine("PASS: serialized stronger wind (.50) and impact (.90m); referenced supported shared outline shader; exact aim target, look-away removal and F melt while holding water; one continuing crackle, interruption fade/reset; exact water recovery.");File.WriteAllText(Output+"/stage-b.txt",report.ToString());}
catch(Exception e){report.AppendLine("FAIL: "+e);File.WriteAllText(Output+"/stage-b.txt",report.ToString());throw;}}

public static void StageC(){Directory.CreateDirectory(Output);var report=new StringBuilder();UnityEngine.InputSystem.InputActionAsset actions=null;try{
foreach(float dt in new[]{1f/30,1f/60,1f/144}){
EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);var motor=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();typeof(FirstPersonMotor).GetMethod("Awake",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).Invoke(motor,null);actions=(UnityEngine.InputSystem.InputActionAsset)typeof(FirstPersonMotor).GetField("actions",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(motor);
var body=motor.GetComponent<CharacterController>();var fx=motor.GetComponent<PlayerFallPresentation>();var bob=motor.GetComponent<FirstPersonHeadBob>();var landing=motor.GetComponent<PlayerFallDamage>();var input=motor.GetComponent<StreamManipulator>();fx.Initialize();bob.Initialize();
var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.transform.position=new Vector3(3300,-.1f,3300);floor.transform.localScale=new Vector3(150,.2f,150);
void Place(float y){motor.ResetPlayer();body.enabled=false;motor.transform.position=new Vector3(3300,y,3300);body.enabled=true;Physics.SyncTransforms();fx.ResetEffects();bob.Simulate(dt,true);}
void Step(Vector2 move,bool jump=false,bool sprint=false){motor.SimulateMovement(move,jump,dt,sprint);fx.Simulate(dt,true);bob.Simulate(dt,true);}
Place(.1f);for(int i=0;i<20;i++)Step(Vector2.zero);var rotation=input.view.transform.rotation;
for(int i=0;i<Mathf.CeilToInt(2/dt);i++)Step(Vector2.up,false,true);Need(bob.FovOffset>6&&bob.FovOffset<=7.01f,"Sprint FOV not movement-scaled");
for(int i=0;i<Mathf.CeilToInt(1/dt);i++)Step(Vector2.zero,false,true);Need(bob.FovOffset<.1f,"Stationary sprint FOV");
Step(Vector2.zero,true);float jumpMax=0;for(int i=0;i<Mathf.CeilToInt(1.5f/dt);i++){Step(Vector2.zero);jumpMax=Mathf.Max(jumpMax,bob.FovOffset);}Need(jumpMax<.2f,"Ordinary jump FOV");
Place(20);float peak=0,contact=-1,previous=0;int count=landing.LandingCount;
for(int i=0;i<Mathf.CeilToInt(4/dt);i++){previous=bob.FovOffset;Step(Vector2.zero);peak=Mathf.Max(peak,bob.FovOffset);if(landing.LandingCount>count&&contact<0){contact=bob.FovOffset;Need(contact<previous&&contact>previous*.1f,"Landing FOV not fast/smooth");}}
Need(peak>9&&peak<=bob.maximumFovIncrease+.01f&&bob.FovOffset<.1f,"Fall FOV cap/return");Need(Quaternion.Angle(rotation,input.view.transform.rotation)<.001f,"FOV changed aim rotation");
var target=input.CenteredManipulationTarget;input.view.fieldOfView+=3;Need(input.CenteredManipulationTarget==target,"FOV shifts camera-forward target");motor.ResetPlayer();bob.Simulate(dt,true);Need(Mathf.Abs(input.view.fieldOfView-bob.NormalFov)<.001f,"FOV reset");
report.AppendLine($"PASS {1/dt:F0}Hz: moving sprint +7deg, stationary sprint neutral, ordinary jump {jumpMax:F3}deg; severe falling peak {peak:F2}deg, smooth fast landing contraction, bounded/reset; aim and centered hold target invariant.");UnityEngine.Object.DestroyImmediate(actions);actions=null;
}
File.WriteAllText(Output+"/stage-c.txt",report.ToString());}catch(Exception e){report.AppendLine("FAIL: "+e);File.WriteAllText(Output+"/stage-c.txt",report.ToString());throw;}finally{if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);}}

}}
