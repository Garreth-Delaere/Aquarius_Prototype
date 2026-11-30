using System;using System.IO;using System.Reflection;using System.Text;using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;using UnityEngine.InputSystem;
namespace Aquarius.Prototype.Editor{
public static class Sensory02Validation{
static FirstPersonMotor motor;static CharacterController body;static FirstPersonHeadBob bob;static PlayerFallPresentation fx;static PlayerSensoryFeedback sensory;static PlayerFallDamage landing;
static void Need(bool ok,string why){if(!ok)throw new Exception(why);}
static void Step(float dt,Vector2 move,bool jump=false,bool sprint=false){motor.SimulateMovement(move,jump,dt,sprint);fx.Simulate(dt,true);bob.Simulate(dt,true);sensory.Simulate(dt,true);}
static void Place(Vector3 p){body.enabled=false;motor.transform.position=p;body.enabled=true;motor.GetComponent<PlayerLedgeClimb>().Cancel();landing.CancelFall();fx.ResetEffects();sensory.ResetFeedback();Physics.SyncTransforms();}
public static void Run(){var report=new StringBuilder();InputActionAsset actions=null;try{
foreach(float dt in new[]{1f/30,1f/60,1f/144}){
EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);motor=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();typeof(FirstPersonMotor).GetMethod("Awake",BindingFlags.NonPublic|BindingFlags.Instance).Invoke(motor,null);actions=(InputActionAsset)typeof(FirstPersonMotor).GetField("actions",BindingFlags.NonPublic|BindingFlags.Instance).GetValue(motor);body=motor.GetComponent<CharacterController>();bob=motor.GetComponent<FirstPersonHeadBob>();fx=motor.GetComponent<PlayerFallPresentation>();sensory=motor.GetComponent<PlayerSensoryFeedback>();landing=motor.GetComponent<PlayerFallDamage>();bob.Initialize();fx.Initialize();sensory.Initialize();
var floor=GameObject.CreatePrimitive(PrimitiveType.Cube);floor.name="Grass test floor";floor.transform.position=new Vector3(3200,-.1f,3200);floor.transform.localScale=new Vector3(150,.2f,150);Place(new Vector3(3200,.1f,3200));for(int i=0;i<30;i++)Step(dt,Vector2.zero);
int n=sensory.FootstepCount;for(int i=0;i<Mathf.RoundToInt(2/dt);i++)Step(dt,Vector2.up);int walk=sensory.FootstepCount-n;Need(walk>=2,"Walking steps missing");n=sensory.FootstepCount;
for(int i=0;i<Mathf.RoundToInt(2/dt);i++)Step(dt,Vector2.up,false,true);int sprint=sensory.FootstepCount-n;Need(sprint>walk,"Sprint cadence not faster");n=sensory.FootstepCount;
for(int i=0;i<Mathf.RoundToInt(.7f/dt);i++)Step(dt,Vector2.zero);Need(sensory.FootstepCount==n,"Stationary steps");
int bursts=sensory.LandingBurstCount;Step(dt,Vector2.zero,true);float jumpWind=0;for(int i=0;i<Mathf.CeilToInt(3/dt)&&!body.isGrounded;i++){Step(dt,Vector2.zero);jumpWind=Mathf.Max(jumpWind,sensory.WindVolume);}Need(jumpWind<.015f&&sensory.LandingBurstCount==bursts,"Ordinary jump produced harsh feedback");
Place(new Vector3(3200,20,3200));n=sensory.FootstepCount;float wind=0,impact=0;bool contact=false;int landings=landing.LandingCount;
for(int i=0;i<Mathf.CeilToInt(4/dt);i++){Step(dt,Vector2.zero);wind=Mathf.Max(wind,sensory.WindVolume);impact=Mathf.Max(impact,fx.ImpactOffset);if(!body.isGrounded)Need(sensory.FootstepCount==n,"Airborne footsteps");if(landing.LandingCount>landings)contact=true;}
Need(contact&&wind>.1f&&impact>.6f,"Severe fall wind/contact weak");Need(sensory.LandingBurstCount==bursts+1,"Landing burst repeated/missing");Need(sensory.WindVolume<.005f,"Wind did not stop");Need(!landing.enableFallDamage&&landing.Health==landing.maximumHealth,"Health changed");
sensory.ResetFeedback();Need(sensory.WindVolume==0,"Reset wind");report.AppendLine($"PASS {1/dt:F0} Hz: walk {walk}/2s, sprint {sprint}/2s; stationary/airborne silent; jump wind {jumpWind:F3}, severe wind {wind:F3}, impact {impact:F3}m, one pooled burst, rapid stop/reset, no damage.");UnityEngine.Object.DestroyImmediate(actions);actions=null;
}
File.WriteAllText(ProgressiveFreeze02Validation.Output+"/sensory-validation.txt",report.ToString());}
catch(Exception e){report.AppendLine("FAIL: "+e);File.WriteAllText(ProgressiveFreeze02Validation.Output+"/sensory-validation.txt",report.ToString());throw;}finally{if(actions!=null)UnityEngine.Object.DestroyImmediate(actions);}}
}}
