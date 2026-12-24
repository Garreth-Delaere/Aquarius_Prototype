using UnityEngine;
namespace Aquarius.Prototype {
 // Target/contact requests only. WaterStream owns physical velocity and all steering forces.
 [DefaultExecutionOrder(-10)] [DisallowMultipleComponent]
 public sealed class DirectedWaterMovement:MonoBehaviour {
  public StreamManipulator bending;
  [Min(1)] public float maximumTargetingDistance=20;
  [Tooltip("Maximum heading change in radians/second; preserves velocity through redirects.")] [HideInInspector] [Min(.1f)] public float guidanceResponsiveness=12;
  [HideInInspector] [Min(.1f)] public float maximumMovementSpeed=16;
  [Min(.05f)] public float arrivalTolerance=.18f; // Physical-contact margin, never a stop-at-destination condition.
  [Min(.1f)] public float movementTimeout=3;
  [HideInInspector] [Min(.1f)] public float returnResponsiveness=12;
  [HideInInspector] [Min(1)] public float directedAcceleration=80;
  [Range(.05f,.6f)] public float followThroughDuration=.2f;
  [HideInInspector] [Min(1)] public float directedFollowerResponsiveness=18;
  public enum MovementState {Freeform,Directed,FollowThrough,Returning}
  public MovementState State {get;private set;}
  public bool Active=>enabled&&State!=MovementState.Freeform;
  public bool IsDirecting=>enabled&&(State==MovementState.Directed||State==MovementState.FollowThrough);
  public Vector3 DestinationPoint {get;private set;} public Vector3 GuidePosition {get;private set;}
  public Vector3 GuideVelocity=>guideVelocity;
  public Vector3 ReturnDestination {get;private set;}
  public FireGhoul TrackedTarget=>trackedTarget;
  public bool RearmRequiresWork=>assistAttempted;
  public float ManualGuideSpeed {get;private set;}
  bool assistAttempted,manualGuideReady;uint spentWork;int ownership=-1;
  Vector3 lastManualGuide;FireGhoul lastImpact;
  public int DirectiveCount {get;private set;} public int RecallCount {get;private set;} public int ArrivalCount {get;private set;} public int TimeoutCount {get;private set;} public int FollowThroughCount {get;private set;}
  WaterMomentum momentum;FireGhoul trackedTarget;int targetImpacts;
  Vector3 guideVelocity;float age,phaseAge,blockedAge;FirstPersonMotor motor;int reset;WaterAimReticle reticle;
  public float CurrentTransferPower=>0;public float LastLaunchIntensity=>0;
  public float MotionStrength(float ordinary)=>ordinary;
  void Awake(){if(bending==null)bending=GetComponent<StreamManipulator>();motor=GetComponent<FirstPersonMotor>();reset=motor!=null?motor.ResetVersion:0;}
  void Update(){Validate();}
  public void Validate(){
   if(motor==null)motor=GetComponent<FirstPersonMotor>();int version=motor!=null?motor.ResetVersion:0;
   if(version!=reset){reset=version;Cancel();assistAttempted=false;lastImpact=null;manualGuideReady=false;}
   if(bending==null||bending.water==null||!bending.water.IsHeld){Cancel();assistAttempted=false;lastImpact=null;manualGuideReady=false;return;}
   if(ownership!=bending.AcquisitionCount){ownership=bending.AcquisitionCount;assistAttempted=false;lastImpact=null;manualGuideReady=false;}
   if(bending.ExternalInputBlocked||bending.CompleteFreezeActive)Cancel();
  }
  void Body(out Vector3 point,out Vector3 velocity){if(!bending.water.LeadingMotion(out point,out velocity,out _)){point=bending.water.ControlledCentre(0);velocity=Vector3.zero;}}
  void Begin(){Body(out var point,out guideVelocity);GuidePosition=point;if(momentum==null)momentum=GetComponent<WaterMomentum>();spentWork=momentum!=null?momentum.ManualWorkVersion:0;age=phaseAge=blockedAge=0;}
  // Archived click entry retained only so historical Editor fixtures compile. No native offensive button.
  public bool TryDirect()=>false;
  bool Separated(){
   if(!WaterAimReticle.LiveTarget(lastImpact))return true;lastImpact.Capsule(out var bottom,out var top);var axis=top-bottom;float squared=axis.sqrMagnitude;
   float radius=lastImpact.GetComponent<CharacterController>().radius+bending.water.dropletRadius*2+.1f;
   for(int i=0;i<bending.water.SelectedCount;i++)if(bending.water.TryGetControlledDroplet(i,out var p)){float t=squared>0?Mathf.Clamp01(Vector3.Dot(p.position-bottom,axis)/squared):0;if((p.position-(bottom+axis*t)).sqrMagnitude<radius*radius)return false;}return true;
  }
  bool HasTrackedContact(float dt){
   if(trackedTarget==null)return false;if(trackedTarget.LiquidImpactCount!=targetImpacts)return true;
   if(CollisionLoss(dt)<=0)return false;Body(out var head,out _);trackedTarget.Capsule(out var bottom,out var top);var axis=top-bottom;float t=axis.sqrMagnitude>0?Mathf.Clamp01(Vector3.Dot(head-bottom,axis)/axis.sqrMagnitude):0;
   return Vector3.Distance(head,bottom+axis*t)<trackedTarget.GetComponent<CharacterController>().radius+Mathf.Max(arrivalTolerance,bending.water.dropletRadius*3);
  }
  void FollowContact(){lastImpact=trackedTarget;spentWork=momentum!=null?momentum.ManualWorkVersion:0;ArrivalCount++;FollowThroughCount++;trackedTarget=null;State=MovementState.FollowThrough;phaseAge=0;}
  public void UpdateAimGuidance(Vector3 freeform,float dt){
   Validate();if(!enabled||bending==null||bending.water==null||!bending.water.IsHeld||bending.water.SelectedCount==0||bending.ExternalInputBlocked||bending.CompleteFreezeActive)return;
   var manualGuide=bending.CenteredManipulationTarget;ManualGuideSpeed=manualGuideReady?Mathf.Min(36,Vector3.Distance(manualGuide,lastManualGuide)/Mathf.Max(.001f,dt)):0;lastManualGuide=manualGuide;manualGuideReady=true;
   if(momentum==null)momentum=GetComponent<WaterMomentum>();if(reticle==null)reticle=GetComponent<WaterAimReticle>();if(reticle==null||!reticle.enabled)return;
   reticle.SampleAim();var target=reticle.TargetCandidate;
   if(State==MovementState.Directed&&HasTrackedContact(dt)){FollowContact();return;}
   if(State==MovementState.FollowThrough)return;
   if(State==MovementState.Directed){
    if(target==null){Return();return;}
    if(target!=trackedTarget){trackedTarget=target;targetImpacts=target.LiquidImpactCount;DestinationPoint=reticle.AimPoint;}
    return;
   }
   if(target==null)return;
   bool fresh=momentum!=null&&momentum.ManualWorkVersion>spentWork;
   if(assistAttempted&&(!fresh||!Separated()))return;
   if(!reticle.CanTrack(target,bending.water.ControlledCentre(0),maximumTargetingDistance))return;
   if(!Active)Begin();else{spentWork=momentum!=null?momentum.ManualWorkVersion:0;age=0;}

   assistAttempted=true;trackedTarget=target;targetImpacts=target.LiquidImpactCount;DestinationPoint=reticle.AimPoint;State=MovementState.Directed;phaseAge=blockedAge=0;DirectiveCount++;
  }
  float CollisionLoss(float dt){float loss=0;for(int i=0;i<Mathf.Min(12,bending.water.SelectedCount);i++)if(bending.water.TryGetControlledDroplet(i,out var p)&&p.incomingAge<=Mathf.Max(.035f,dt*1.5f)&&p.incomingVelocity.magnitude>1)loss=Mathf.Max(loss,1-Mathf.Clamp01(p.velocity.magnitude/p.incomingVelocity.magnitude));return loss;}
  void Return(){if(State==MovementState.Directed&&momentum!=null)spentWork=momentum.ManualWorkVersion;trackedTarget=null;State=MovementState.Returning;phaseAge=blockedAge=0;}
  public bool ResolveGuide(Vector3 freeform,float dt,out Vector3 result){
   result=freeform;Validate();if(!Active||dt<=0)return false;age+=dt;phaseAge+=dt;ReturnDestination=freeform;
   Body(out var head,out guideVelocity);GuidePosition=head;
   float loss=CollisionLoss(dt);blockedAge=loss>.3f&&guideVelocity.magnitude<1?blockedAge+dt:0;
   if(State==MovementState.Directed&&HasTrackedContact(dt))FollowContact();
   if(State==MovementState.Directed&&(reticle==null||!reticle.CanTrack(trackedTarget,head,maximumTargetingDistance)))Return();
   if(State==MovementState.Directed){DestinationPoint=WaterAimReticle.TorsoPoint(trackedTarget,reticle.upperChestOffset);if(age>=movementTimeout||blockedAge>.18f){TimeoutCount++;Return();}}
   if(State==MovementState.FollowThrough&&phaseAge>=followThroughDuration)Return();
   bending.water.SetPhysicalGuidance(State==MovementState.Directed,State==MovementState.FollowThrough,DestinationPoint);
   if(State==MovementState.Returning&&Vector3.Distance(head,freeform)<.5f&&guideVelocity.magnitude<1)Cancel();
   return Active;
  }
  public void Cancel(){trackedTarget=null;State=MovementState.Freeform;DestinationPoint=Vector3.zero;age=phaseAge=blockedAge=0;if(bending!=null&&bending.water!=null)bending.water.SetPhysicalGuidance(false,false,Vector3.zero);}
  void OnDisable(){Cancel();}
 }
}
