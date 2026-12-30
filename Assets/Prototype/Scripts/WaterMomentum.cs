using UnityEngine;
namespace Aquarius.Prototype {
 // Observes real controlled drops. A consumable aiming grace, never a water/damage resource.
 [DefaultExecutionOrder(210)] [DisallowMultipleComponent]
 public sealed class WaterMomentum:MonoBehaviour {
  public StreamManipulator bending;public DirectedWaterMovement movement;
  [Header("Physical sampling — water units times coherent excess speed")]
  [Min(.1f)] public float samplingResponsiveness=12;
  [Min(1)] public float minimumMeaningfulMomentum=80;
  [Tooltip("Minimum earned physical momentum for held-water damage. Zero preserves ungated contact scoring.")]
  [Min(0)] public float minimumHeldOffensiveMomentum;
  internal bool UsesHeldOffenseGate => minimumHeldOffensiveMomentum > 0f;
  internal bool AllowsHeldOffense => !UsesHeldOffenseGate || AvailableMomentum >= minimumHeldOffensiveMomentum;
  [Min(2)] public float maximumEffectiveMomentum=800;
  [Range(0,3)] public float preservationDuration=1.5f;
  [Min(.1f)] public float decayRate=.9f;
  [Range(0,2)] public float directedPowerScaling=1;
  public float MeasuredMomentum {get;private set;}
  public float PhysicalIntensity=>Normalize(MeasuredMomentum);
  public float AvailableMomentum=>Ready?credit:0;
  public float AvailableOffensiveIntensity=>Normalize(AvailableMomentum);
  public float CurrentOffensiveIntensity {get;private set;}
  public Vector3 BodyVelocity {get;private set;}public Vector3 RecentAcceleration {get;private set;}
  public float Coherence {get;private set;} public float MovingQuantity {get;private set;}
  public int SampledDrops {get;private set;}public int TransferCount {get;private set;}
  public uint ManualWorkVersion {get;private set;}
  float credit,creditAge=100,workAge=100;Vector3 priorGuide,workVelocity;bool guideReady;int acquisition,reset;FirstPersonMotor motor;CharacterController playerBody;WaterImpactTuning tuning;
  bool Ready=>enabled&&bending!=null&&bending.water!=null&&bending.water.IsHeld&&!bending.ExternalInputBlocked&&!bending.CompleteFreezeActive;
  void Awake(){Initialize();}
  public void Initialize(){if(bending==null)bending=GetComponent<StreamManipulator>();if(movement==null)movement=GetComponent<DirectedWaterMovement>();if(motor==null)motor=GetComponent<FirstPersonMotor>();if(playerBody==null)playerBody=GetComponent<CharacterController>();if(tuning==null&&bending!=null&&bending.water!=null){var display=bending.water.GetComponent<WaterDropletRenderer>();tuning=WaterImpactTuning.Resolve(display!=null?display.impactTuning:null);}}
  bool Validate(){Initialize();int version=motor!=null?motor.ResetVersion:0;
   if(!Ready){ResetMomentum();return false;}
   if(reset!=version||acquisition!=bending.AcquisitionCount){ResetMomentum();reset=version;acquisition=bending.AcquisitionCount;}return true;
  }
  public void RecordGuide(Vector3 point,float dt,bool playerRelative=false,bool deliberate=true){
   if(!Validate()||dt<=0)return;
   if(!guideReady){priorGuide=point;guideReady=true;return;}
   var velocity=(point-priorGuide)/Mathf.Max(.001f,dt);priorGuide=point;
   // Player translation still moves the water visually, but does not count as deliberate offensive work.
   if(!playerRelative&&motor!=null)velocity-=motor.LocomotionVelocity;
   if(deliberate&&velocity.sqrMagnitude>.0625f){workVelocity=velocity;workAge=0;}
  }
  // Camera mode changes can re-express the same guide in a new basis.
  internal void RebaseGuideSample() => guideReady = false;
  void LateUpdate(){Sample(Time.unscaledDeltaTime);}
  public void Sample(float dt){
   if(!Validate()||dt<=0)return;float elapsed=Mathf.Max(0,dt);
   float oldAge=creditAge;creditAge+=elapsed;workAge+=elapsed;
   float decayTime=Mathf.Max(0,creditAge-preservationDuration)-Mathf.Max(0,oldAge-preservationDuration);
   credit*=Mathf.Exp(-Mathf.Max(.1f,decayRate)*decayTime);
   var water=bending.water;int quantity=water.SelectedCount,stride=Mathf.Max(1,Mathf.CeilToInt(quantity/96f));
   Vector3 carryVelocity = Vector3.zero;
   if (UsesHeldOffenseGate)
   {
    if (motor != null) carryVelocity = motor.LocomotionVelocity;
    if (playerBody != null) carryVelocity.y = playerBody.velocity.y;
   }
   Vector3 sum=Vector3.zero;float weight=0,speedSum=0,moving=0;int samples=0;float cap=12*Mathf.Max(1,water.fastFollowBoost);
   for(int slot=0;slot<quantity;slot+=stride){if(!water.TryGetControlledDroplet(slot,out var drop))continue;var velocity=Vector3.ClampMagnitude(drop.velocity,cap);if(UsesHeldOffenseGate)velocity=WaterStream.DiscountHeldLocomotion(velocity,carryVelocity);float speed=velocity.magnitude;float w=Mathf.Lerp(1.5f,.5f,slot/(float)Mathf.Max(1,quantity-1));sum+=velocity*w;speedSum+=speed*w;weight+=w;if(speed>tuning.minimumIncomingSpeed)moving++;samples++;}
   var previous=BodyVelocity;BodyVelocity=weight>0?sum/weight:Vector3.zero;RecentAcceleration=(BodyVelocity-previous)/Mathf.Max(.001f,elapsed);
   SampledDrops=samples;Coherence=speedSum>0?Mathf.Clamp01(sum.magnitude/speedSum):0;MovingQuantity=samples>0?quantity*moving/samples:0;
   float physical=Mathf.Clamp(MovingQuantity*Mathf.Max(0,BodyVelocity.magnitude-tuning.minimumIncomingSpeed)*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.25f,.75f,Coherence)),0,Mathf.Max(minimumMeaningfulMomentum+1,maximumEffectiveMomentum));
   MeasuredMomentum=Mathf.Lerp(MeasuredMomentum,physical,1-Mathf.Exp(-Mathf.Max(.1f,samplingResponsiveness)*elapsed));
   bool active=movement!=null&&movement.Active;
   {
    // Eligibility is physical guide work, not gesture recognition. It bridges only the follower's short lag.
    bool freshWork=workAge<=elapsed*1.1f;
    bool continuingWork=(freshWork||workAge<=1/Mathf.Max(.1f,samplingResponsiveness))&&Vector3.Dot(workVelocity,BodyVelocity)>0&&workVelocity.magnitude>=Mathf.Max(.25f,BodyVelocity.magnitude*.5f);
    bool accelerating=Vector3.Dot(RecentAcceleration,BodyVelocity)>.1f;
    // Credit is bounded by the deliberate guide work that created it. This prevents
    // a tiny correction or a scroll follower from being promoted into a full-power strike.
    float workFraction=Mathf.Clamp01(Mathf.InverseLerp(1.5f,8f,workVelocity.magnitude));
    float generated=Mathf.Min(MeasuredMomentum,physical)*workFraction;
    if(continuingWork&&(freshWork||accelerating)&&generated>=minimumMeaningfulMomentum&&generated>=credit){credit=generated;creditAge=0;ManualWorkVersion++;}
   }
   // Once the body has settled, a previous swing cannot authorize a later
   // sprint impact. Keep the existing short sampling lag through genuine coast.
   if (UsesHeldOffenseGate) credit = Mathf.Min(credit, Mathf.Max(physical, MeasuredMomentum));
   float feedback=active?Mathf.Max(AvailableOffensiveIntensity,Mathf.Min(PhysicalIntensity,movement.CurrentTransferPower)):AvailableOffensiveIntensity;CurrentOffensiveIntensity=Mathf.Lerp(CurrentOffensiveIntensity,feedback,1-Mathf.Exp(-Mathf.Max(.1f,samplingResponsiveness)*elapsed));
  }
  float Normalize(float value)=>Mathf.Clamp01(Mathf.InverseLerp(minimumMeaningfulMomentum,Mathf.Max(minimumMeaningfulMomentum+1,maximumEffectiveMomentum),value));
  public float LastConsumedAge {get;private set;}
  public float Consume(){if(!Validate())return 0;float value=AvailableOffensiveIntensity;LastConsumedAge=creditAge;credit=0;creditAge=100;workAge=100;guideReady=false;if(value>0)TransferCount++;return value;}
  public void ResetMomentum(){credit=MeasuredMomentum=Coherence=MovingQuantity=CurrentOffensiveIntensity=0;BodyVelocity=RecentAcceleration=workVelocity=Vector3.zero;creditAge=workAge=100;guideReady=false;SampledDrops=0;}
  void OnDisable(){ResetMomentum();}
 }
}
