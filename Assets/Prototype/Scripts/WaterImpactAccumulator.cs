using System.Collections.Generic;
using UnityEngine;
namespace Aquarius.Prototype {
 // Shared recipient-local bookkeeping around the existing swept-liquid sampler. No physics queries.
 public struct WaterContactCapsule {
 public Vector3 Bottom,Top;public float Radius;
 public static WaterContactCapsule From(CapsuleCollider c){var t=c.transform;var scale=t.lossyScale;var axis=c.direction==0?t.right:c.direction==1?t.up:t.forward;float along=Mathf.Abs(c.direction==0?scale.x:c.direction==1?scale.y:scale.z);float across=c.direction==0?Mathf.Max(Mathf.Abs(scale.y),Mathf.Abs(scale.z)):c.direction==1?Mathf.Max(Mathf.Abs(scale.x),Mathf.Abs(scale.z)):Mathf.Max(Mathf.Abs(scale.x),Mathf.Abs(scale.y));float radius=c.radius*across;var centre=t.TransformPoint(c.center);float half=Mathf.Max(0,c.height*along*.5f-radius);return new WaterContactCapsule{Bottom=centre-axis*half,Top=centre+axis*half,Radius=radius};}
 }
 public struct WaterImpactFrame {
 public bool Contact,FirstContact;
 public int IncomingCount,ContactCount;
 public Vector3 Point,Velocity;
 public float Momentum,Response,Speed;
 }
 public sealed class WaterImpactAccumulator {
 readonly HashSet<uint> seen;readonly int capacity;
 Vector3 momentum,freshVelocity,lastDirection;float quiet;int incoming,meaningful;bool damageCommitted,launchCommitted,decideDirection;
 WaterImpactTuning tuning;WaterImpactFrame frame;float resistance;
 public WaterImpactAccumulator(int capacity){this.capacity=Mathf.Clamp(capacity,64,8192);seen=new HashSet<uint>(this.capacity);}
 public float AccumulatedMomentum=>momentum.magnitude;
 public bool DamageCommitted=>damageCommitted;
 public bool DamageReady=>!damageCommitted&&AccumulatedMomentum>=tuning.damageMomentumThreshold*resistance;
 public bool LaunchReady=>!launchCommitted&&AccumulatedMomentum>=tuning.launchMomentumThreshold*resistance&&frame.Speed>=tuning.launchSpeed;
 public void CommitDamage(){damageCommitted=true;}
 public void CommitLaunch(){launchCommitted=true;}
 public void Reset(){seen.Clear();momentum=lastDirection=Vector3.zero;quiet=0;damageCommitted=launchCommitted=false;}
 public WaterImpactFrame Sample(WaterStream water,Vector3 bottom,Vector3 top,float radius,float dt,WaterImpactTuning tuning,float resistance=1,WaterContactCapsule[] compound=null,Vector3 heldLocomotion=default){
 this.tuning=tuning;this.resistance=Mathf.Max(.1f,resistance);incoming=meaningful=0;freshVelocity=Vector3.zero;decideDirection=true;frame=default;
 frame.Contact=water.TryGetLiquidMotion(bottom,top,radius,dt,out frame.Point,out _,out frame.ContactCount,this,compound,heldLocomotion);
 // Continuing arrivals retain force briefly; once incoming water stops, it dissipates rapidly.
 float decay=Mathf.Exp(-tuning.accumulationDecayRate*Mathf.Max(0,dt)*(incoming>0?.25f:1));momentum*=decay;
 momentum+=sampleMomentum;sampleMomentum=Vector3.zero;
 frame.IncomingCount=incoming;frame.Velocity=meaningful>0?freshVelocity/meaningful:Vector3.zero;frame.Speed=frame.Velocity.magnitude;
 if(meaningful==0){quiet+=dt;if(quiet>=tuning.incomingRearmTime){Reset();}}else quiet=0;
 frame.Momentum=AccumulatedMomentum;
 float progress=Mathf.Clamp01(frame.Momentum/(tuning.launchMomentumThreshold*this.resistance));
 frame.Response=Mathf.Lerp(tuning.initialRecoilStrength,1,progress)*Mathf.Clamp01(seen.Count/(float)Mathf.Max(1,tuning.fullResponseQuantity));
 return frame;
 }
 Vector3 sampleMomentum;
 // Called only for physical contacts already accepted by WaterStream's broad/narrow phase.
 public void Contact(uint id,Vector3 velocity){
 float speed=velocity.magnitude;if(speed<tuning.minimumIncomingSpeed)return;
 var direction=velocity/speed;
 if(decideDirection){
 decideDirection=false;
 if(lastDirection.sqrMagnitude>.5f&&speed>=tuning.minimumDamageSpeed&&Vector3.Dot(lastDirection,direction)<Mathf.Cos(tuning.incomingRedirectAngle*Mathf.Deg2Rad))Reset();
 frame.FirstContact=seen.Count==0;lastDirection=direction;
 }
 meaningful++;freshVelocity+=velocity;
 if(seen.Count>=capacity||!seen.Add(id))return;
 incoming++;sampleMomentum+=direction*Mathf.Max(0,Mathf.Min(speed,tuning.maximumDamageSpeed)-tuning.minimumIncomingSpeed);
 }
 }
}
