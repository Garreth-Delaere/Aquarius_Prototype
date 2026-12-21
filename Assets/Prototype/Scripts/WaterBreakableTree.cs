using UnityEngine;
namespace Aquarius.Prototype {
 // Authored sections detach through the existing wood-fragment pool. No mesh fracture or ragdoll.
 public sealed class WaterBreakableTree : MonoBehaviour {
 public WaterStream water;public CavernRescueOnboarding story;public WaterImpactTuning impactTuning;
 public WitheredRemains fragments;public WitheredSoundscape sounds;
 public Transform crown;public Transform[] pieces;public CapsuleCollider[] contacts;
 [Min(1)] public float breakMomentumThreshold=220;
 [Min(.1f)] public float resistance=1.1f,minimumBreakSpeed=6;
 [Min(.03f)] public float sampleInterval=.06f;
 [Min(5)] public float activationDistance=24;
 [Range(1,12)] public float recoilDegrees=7;
 [Min(1)] public float fragmentLifetime=18;
 public bool Broken {get;private set;}
 public int BreakCount {get;private set;}
 public float LastMomentum {get;private set;}
 WaterImpactAccumulator incoming;WaterContactCapsule[] shapes;Quaternion rest;Vector3 deflection;float clock,soundClock;int reset;bool initialized;
 public bool Initialize(){if(initialized&&incoming!=null&&shapes!=null)return true;if(water==null||fragments==null||crown==null||pieces==null||pieces.Length!=5||contacts==null||contacts.Length!=5)return false;incoming=new WaterImpactAccumulator(water.dropletBudget);shapes=new WaterContactCapsule[contacts.Length];if(!initialized)rest=crown.localRotation;reset=story!=null?story.player.ResetVersion:0;clock=Mathf.Abs(transform.position.x*.17f+transform.position.z*.23f)%sampleInterval;initialized=true;return true;}
 void Awake(){Initialize();}
 void FixedUpdate(){Simulate(Time.fixedDeltaTime);}
 public void ResetTree(){if(!Initialize())return;Broken=false;BreakCount=0;LastMomentum=0;clock=soundClock=0;deflection=Vector3.zero;incoming.Reset();crown.localRotation=rest;foreach(var p in pieces)p.gameObject.SetActive(true);foreach(var c in contacts)c.enabled=true;fragments.Clear();}
 public void Simulate(float dt){
 if(!Initialize()||dt<=0)return;if(story!=null&&reset!=story.player.ResetVersion){reset=story.player.ResetVersion;ResetTree();}
 if(Broken)return;soundClock=Mathf.Max(0,soundClock-dt);if(deflection.sqrMagnitude>.000001f){deflection=Vector3.Lerp(deflection,Vector3.zero,1-Mathf.Exp(-10*dt));if(deflection.sqrMagnitude<.000001f)deflection=Vector3.zero;crown.localRotation=rest*Quaternion.Euler(deflection);}
 if(story!=null&&(!story.PowersShared||story.ControlsLocked||Vector3.SqrMagnitude(story.player.transform.position-transform.position)>activationDistance*activationDistance)){incoming.Reset();return;}
 if(water.Droplets.Count==0){incoming.Reset();return;}clock+=dt;if(clock<sampleInterval)return;float interval=Mathf.Min(clock,.08f);clock=0;
 for(int i=0;i<contacts.Length;i++)shapes[i]=WaterContactCapsule.From(contacts[i]);var tuning=WaterImpactTuning.Resolve(impactTuning);var hit=incoming.Sample(water,Vector3.zero,Vector3.zero,0,interval,tuning,resistance,shapes);LastMomentum=hit.Momentum;
 if(hit.IncomingCount==0)return;var direction=transform.InverseTransformDirection(hit.Velocity.normalized);float strength=tuning.Momentum(hit.Speed);float angle=Mathf.Lerp(.35f,recoilDegrees,strength)*hit.Response;deflection=Vector3.ClampMagnitude(deflection+new Vector3(direction.z,0,-direction.x)*angle,recoilDegrees);
 if(hit.Momentum>=breakMomentumThreshold*resistance&&hit.Speed>=minimumBreakSpeed){
 fragments.AddWood(pieces,hit.Velocity,fragmentLifetime);foreach(var p in pieces)p.gameObject.SetActive(false);foreach(var c in contacts)c.enabled=false;Broken=true;BreakCount++;
 sounds?.Play(WitheredSoundscape.Sound.Lethal,transform.position+Vector3.up,.8f);sounds?.Play(WitheredSoundscape.Sound.Fracture,transform.position+Vector3.up,.8f);sounds?.Debris(transform.position+Vector3.up,1);return;
 }
 if(soundClock<=0){sounds?.Play(WitheredSoundscape.Sound.Twig,hit.Point,Mathf.Lerp(.08f,.3f,strength));soundClock=.35f;}
 }
 }
}
