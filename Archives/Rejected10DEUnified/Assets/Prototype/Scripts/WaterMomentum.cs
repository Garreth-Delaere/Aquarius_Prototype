using UnityEngine;
namespace Aquarius.Prototype {
 // Read-only physical observation. No stored offensive resource and no propulsion output.
 [DefaultExecutionOrder(210)] [DisallowMultipleComponent]
 public sealed class WaterMomentum:MonoBehaviour {
  public StreamManipulator bending;public DirectedWaterMovement movement;
  [Header("Read-only physical intensity scaling — no force or damage")]
  [Min(.1f)] public float samplingResponsiveness=12;
  [Min(1)] public float minimumMeaningfulMomentum=80;
  [Min(2)] public float maximumEffectiveMomentum=800;
  [HideInInspector] public float preservationDuration=1.5f,decayRate=.9f,directedPowerScaling=1; // Archived serialization only.
  public float MeasuredMomentum {get;private set;}
  public float PhysicalIntensity=>Mathf.InverseLerp(minimumMeaningfulMomentum,Mathf.Max(minimumMeaningfulMomentum+1,maximumEffectiveMomentum),MeasuredMomentum);
  public float CurrentOffensiveIntensity=>PhysicalIntensity; // Historical presentation API; physical only.
  public float AvailableMomentum=>0;public float AvailableOffensiveIntensity=>0;
  public float LastConsumedAge=>0;public int TransferCount=>0;public float Consume()=>0;
  public Vector3 BodyVelocity {get;private set;}public Vector3 RecentAcceleration {get;private set;}
  public float Coherence {get;private set;}public float MovingQuantity {get;private set;}public int SampledDrops {get;private set;}
  public uint ManualWorkVersion {get;private set;}
  Vector3 priorGuide,manualVelocity;bool guideReady,manualFresh;int acquisition,reset;FirstPersonMotor motor;WaterImpactTuning tuning;
  public void Initialize(){if(bending==null)bending=GetComponent<StreamManipulator>();if(motor==null)motor=GetComponent<FirstPersonMotor>();if(tuning==null&&bending!=null&&bending.water!=null)tuning=WaterImpactTuning.Resolve(bending.water.GetComponent<WaterDropletRenderer>()?.impactTuning);}
  bool Validate(){Initialize();if(!enabled||bending==null||bending.water==null||!bending.water.IsHeld||bending.ExternalInputBlocked||bending.CompleteFreezeActive){ResetMomentum();return false;}int version=motor!=null?motor.ResetVersion:0;if(reset!=version||acquisition!=bending.AcquisitionCount){ResetMomentum();reset=version;acquisition=bending.AcquisitionCount;}return true;}
  public void RecordGuide(Vector3 point,float dt){if(!Validate()||dt<=0)return;manualVelocity=guideReady?(point-priorGuide)/dt:Vector3.zero;priorGuide=point;guideReady=true;manualFresh=manualVelocity.sqrMagnitude>.0625f;}
  void LateUpdate(){Sample(Time.unscaledDeltaTime);}
  public void Sample(float dt){if(!Validate()||dt<=0)return;var w=bending.water;int quantity=w.SelectedCount,stride=Mathf.Max(1,Mathf.CeilToInt(quantity/96f));Vector3 sum=Vector3.zero;float speedSum=0,weight=0,moving=0,excess=0;int samples=0;
   for(int i=0;i<quantity;i+=stride){if(!w.TryGetControlledDroplet(i,out var d))continue;float speed=d.velocity.magnitude,rank=Mathf.Lerp(1.5f,.5f,i/(float)Mathf.Max(1,quantity-1));sum+=d.velocity*rank;speedSum+=speed*rank;weight+=rank;excess+=Mathf.Max(0,speed-tuning.minimumIncomingSpeed);if(speed>tuning.minimumIncomingSpeed)moving++;samples++;}
   var prior=BodyVelocity;BodyVelocity=weight>0?sum/weight:Vector3.zero;RecentAcceleration=(BodyVelocity-prior)/dt;Coherence=speedSum>0?sum.magnitude/speedSum:0;MovingQuantity=samples>0?quantity*moving/samples:0;SampledDrops=samples;
   float physical=samples>0?quantity*excess/samples:0;MeasuredMomentum=Mathf.Lerp(MeasuredMomentum,physical,1-Mathf.Exp(-Mathf.Max(.1f,samplingResponsiveness)*dt));
   // Observes meaningful manual work only to preserve the existing one-strike rearm policy.
   // It never stores, consumes or supplies force; continuous weak cycling is a later iteration.
   if(manualFresh&&samples>0&&excess/samples>.5f&&Vector3.Dot(manualVelocity,BodyVelocity)>0)ManualWorkVersion++;manualFresh=false;
  }
  public void ResetMomentum(){MeasuredMomentum=Coherence=MovingQuantity=0;BodyVelocity=RecentAcceleration=manualVelocity=Vector3.zero;SampledDrops=0;guideReady=manualFresh=false;}
  void OnDisable(){ResetMomentum();}
 }
}
