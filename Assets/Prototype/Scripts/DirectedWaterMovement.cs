using UnityEngine;
namespace Aquarius.Prototype {
 // A moving strike guide; the existing swept water simulation remains authoritative for all contacts.
 [DefaultExecutionOrder(-10)] [DisallowMultipleComponent]
 public sealed class DirectedWaterMovement:MonoBehaviour {
  public StreamManipulator bending;
  [Min(1)] public float maximumTargetingDistance=20;
  [Tooltip("Maximum heading change in radians/second; preserves velocity through redirects.")] [Min(.1f)] public float guidanceResponsiveness=12;
  [Min(.1f)] public float maximumMovementSpeed=16;
  [Min(.05f)] public float arrivalTolerance=.18f; // Physical-contact margin, never a stop-at-destination condition.
  [Min(.1f)] public float movementTimeout=3;
  [Min(.1f)] public float returnResponsiveness=12;
  [Min(1)] public float directedAcceleration=80;
  [Header("Weak continuous attack")]
  [Tooltip("Grace before a briefly lost soft latch is released.")][Range(.02f,.35f)] public float targetReleaseGrace=.16f;
  [Tooltip("Speed used to begin a physically moving weak strike from rest.")][Min(.1f)] public float restAttackSpeed=2.3f;
  [Tooltip("Acceleration that builds the weak strike while the latch is held.")][Min(1)] public float restAttackAcceleration=6.5f;
  [Range(.05f,.6f)] public float followThroughDuration=.2f;
  [Min(1)] public float directedFollowerResponsiveness=18;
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
  bool assistAttempted,manualGuideReady,attackRequested;uint spentWork;int ownership=-1;
  Vector3 lastManualGuide;float carriedSpeed;FireGhoul lastImpact;
  public int DirectiveCount {get;private set;} public int RecallCount {get;private set;} public int ArrivalCount {get;private set;} public int TimeoutCount {get;private set;} public int FollowThroughCount {get;private set;}
  WaterMomentum momentum;float launchPower,powerAge,decayDebt,retention=1,peakPhysicalSpeed;
  public float CurrentTransferPower=>momentum!=null&&momentum.enabled&&Active?launchPower*retention*Mathf.Exp(-Mathf.Max(.1f,momentum.decayRate)*Mathf.Max(0,Mathf.Max(0,powerAge-momentum.preservationDuration)-decayDebt)):0;
  public float LastLaunchIntensity {get;private set;}
  float PowerScale=>momentum!=null&&momentum.enabled?momentum.directedPowerScaling:0;
  public float MotionStrength(float ordinary)=>Active&&PowerScale>0?Mathf.Max(ordinary,Mathf.Max(controlStrength,CurrentTransferPower)):ordinary;
  FireGhoul trackedTarget;int targetImpacts;float controlStrength;bool returnGuideReady;Vector3 priorReturnGuide;
  Vector3 guideVelocity,previousVelocity,turnNormal=Vector3.up;float age,phaseAge,blockedAge,targetLostAge;FirstPersonMotor motor;int reset;WaterAimReticle reticle;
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
  void Begin(){
   Body(out var point,out guideVelocity);
   if(momentum==null)momentum=GetComponent<WaterMomentum>();
   // Preserve the measured physical lead velocity at the handoff. The ordinary
   // follower can report a briefly damped head on the click frame; use the
   // momentum sampler only as a read of the same already-moving water, never as
   // an added impulse.
   if(momentum!=null&&momentum.enabled&&momentum.BodyVelocity.sqrMagnitude>guideVelocity.sqrMagnitude)
    guideVelocity=Vector3.Lerp(guideVelocity,momentum.BodyVelocity,.65f);
   GuidePosition=point;previousVelocity=guideVelocity;peakPhysicalSpeed=carriedSpeed=guideVelocity.magnitude;
   launchPower=momentum!=null&&momentum.enabled?momentum.Consume():0;LastLaunchIntensity=launchPower;
   spentWork=momentum!=null?momentum.ManualWorkVersion:0;powerAge=momentum!=null?momentum.LastConsumedAge:0;decayDebt=momentum!=null?Mathf.Max(0,powerAge-momentum.preservationDuration):0;retention=1;age=phaseAge=blockedAge=0;
   var curve=momentum!=null?Vector3.Cross(momentum.BodyVelocity,momentum.RecentAcceleration):Vector3.zero;turnNormal=curve.sqrMagnitude>.01f?curve.normalized:Vector3.up;
  }
  // Archived click entry retained only so historical Editor fixtures compile. No native offensive button.
  public bool TryDirect(){
   Validate();if(!enabled||bending==null||bending.water==null||!bending.water.IsHeld)return false;
   if(reticle==null)reticle=GetComponent<WaterAimReticle>();reticle?.SampleAim();
   var target=reticle!=null?reticle.TargetCandidate:null;
   if(target==null||!reticle.CanTrack(target,bending.water.ControlledCentre(0),maximumTargetingDistance))return false;
   if(momentum==null)momentum=GetComponent<WaterMomentum>();
   if(momentum==null||momentum.AvailableOffensiveIntensity<=.02f)return false;
   attackRequested=true;return true;
  }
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
    if(target==null){targetLostAge+=dt;if(targetLostAge<targetReleaseGrace)return;Return();}
    else targetLostAge=0;
    if(target!=trackedTarget){trackedTarget=target;targetImpacts=target.LiquidImpactCount;DestinationPoint=reticle.AimPoint;}
    // Only newly earned, real guide work can replenish a moving grasp. Target motion alone records no work.
    if(momentum!=null&&momentum.ManualWorkVersion>spentWork&&momentum.AvailableOffensiveIntensity>CurrentTransferPower){launchPower=momentum.Consume();powerAge=momentum.LastConsumedAge;decayDebt=Mathf.Max(0,powerAge-momentum.preservationDuration);spentWork=momentum.ManualWorkVersion;retention=1;}
    return;
   }
   if(target==null)return;
   if(!attackRequested)return;
   bool fresh=momentum!=null&&momentum.ManualWorkVersion>spentWork&&momentum.AvailableOffensiveIntensity>0;
   // A previous strike may re-arm from rest once the water has genuinely separated.
   // New manual work is still accepted immediately, but stationary overlap cannot loop damage.
   if(assistAttempted&&!Separated()&&!fresh)return;
   if(!reticle.CanTrack(target,bending.water.ControlledCentre(0),maximumTargetingDistance))return;
   if(!Active)Begin();else{launchPower=momentum!=null?momentum.Consume():0;powerAge=momentum!=null?momentum.LastConsumedAge:0;decayDebt=momentum!=null?Mathf.Max(0,powerAge-momentum.preservationDuration):0;spentWork=momentum!=null?momentum.ManualWorkVersion:0;age=0;}
   attackRequested=false;assistAttempted=true;trackedTarget=target;targetImpacts=target.LiquidImpactCount;DestinationPoint=reticle.AimPoint;State=MovementState.Directed;phaseAge=blockedAge=targetLostAge=0;DirectiveCount++;
  }
  float CollisionLoss(float dt){float loss=0;for(int i=0;i<Mathf.Min(12,bending.water.SelectedCount);i++)if(bending.water.TryGetControlledDroplet(i,out var p)&&p.incomingAge<=Mathf.Max(.035f,dt*1.5f)&&p.incomingVelocity.magnitude>1)loss=Mathf.Max(loss,1-Mathf.Clamp01(p.velocity.magnitude/p.incomingVelocity.magnitude));return loss;}
  Vector3 Steer(Vector3 direction,Vector3 desired,float radians){
   if(direction.sqrMagnitude<.0001f)return desired.normalized;if(desired.sqrMagnitude<.0001f)return direction.normalized;direction.Normalize();desired.Normalize();float angle=Vector3.Angle(direction,desired);var axis=Vector3.Cross(direction,desired);
   if(axis.sqrMagnitude<.0001f){axis=Vector3.ProjectOnPlane(turnNormal,direction);if(axis.sqrMagnitude<.0001f)axis=Vector3.ProjectOnPlane(Vector3.up,direction);if(axis.sqrMagnitude<.0001f)axis=Vector3.ProjectOnPlane(bending.view.transform.right,direction);}
   return Quaternion.AngleAxis(Mathf.Min(angle,radians*Mathf.Rad2Deg),axis.normalized)*direction;
  }
  void Return(){if(State==MovementState.Directed&&momentum!=null)spentWork=momentum.ManualWorkVersion;trackedTarget=null;State=MovementState.Returning;phaseAge=blockedAge=0;}
  public bool ResolveGuide(Vector3 freeform,float dt,out Vector3 result){
   result=freeform;Validate();if(!Active||dt<=0)return false;float elapsed=dt;dt=Mathf.Min(dt,.1f);age+=elapsed;phaseAge+=elapsed;powerAge+=elapsed;
   ReturnDestination=freeform;var goalVelocity=returnGuideReady?Vector3.ClampMagnitude((freeform-priorReturnGuide)/Mathf.Max(.001f,dt),36):Vector3.zero;priorReturnGuide=freeform;returnGuideReady=true;
   Body(out var head,out var physicalVelocity);float physicalSpeed=physicalVelocity.magnitude;peakPhysicalSpeed=Mathf.Max(peakPhysicalSpeed,physicalSpeed);
   var bend=Vector3.Cross(previousVelocity,physicalVelocity);if(previousVelocity.magnitude>3&&physicalSpeed>3&&bend.sqrMagnitude>.1f&&Vector3.Angle(previousVelocity,physicalVelocity)<120)turnNormal=bend.normalized;previousVelocity=physicalVelocity;
   float loss=CollisionLoss(dt);if(loss>0){retention*=Mathf.Exp(-4*loss*dt);guideVelocity=Vector3.Lerp(guideVelocity,physicalVelocity,1-Mathf.Exp(-8*loss*dt));}blockedAge=loss>.3f&&physicalSpeed<1?blockedAge+elapsed:0;
   if(State==MovementState.Directed&&HasTrackedContact(dt))FollowContact();
   if(State==MovementState.Directed&&(reticle==null||!reticle.CanTrack(trackedTarget,head,maximumTargetingDistance))){targetLostAge+=elapsed;if(targetLostAge>=targetReleaseGrace)Return();}
   else if(State==MovementState.Directed)targetLostAge=0;
   if(State==MovementState.Directed){
    DestinationPoint=WaterAimReticle.TorsoPoint(trackedTarget,reticle.upperChestOffset);
    if(age>=Mathf.Max(.1f,movementTimeout)||blockedAge>.18f){TimeoutCount++;Return();}
   }
   if(State==MovementState.FollowThrough&&(phaseAge>=followThroughDuration||blockedAge>.1f))Return();
   controlStrength=Mathf.Lerp(controlStrength,0,1-Mathf.Exp(-directedFollowerResponsiveness*dt));
   float power=CurrentTransferPower,home=Vector3.Distance(head,freeform);Vector3 desired;float desiredSpeed;
   if(State==MovementState.Directed){desired=DestinationPoint-head;desiredSpeed=Mathf.Max(ManualGuideSpeed,carriedSpeed*retention);}
   else if(State==MovementState.FollowThrough){desired=physicalSpeed>1?physicalVelocity:guideVelocity;desiredSpeed=Mathf.Max(physicalSpeed,guideVelocity.magnitude)*Mathf.Exp(-(momentum!=null?momentum.decayRate:1)*dt);}
   else{
    // Physical energy lost to collisions cannot be recovered by recall or repeated clicks.
    retention=Mathf.Min(retention,Mathf.Clamp01((physicalSpeed+2)/(peakPhysicalSpeed+2)));
    desired=freeform-head;float coast=guideVelocity.magnitude*Mathf.Exp(-(momentum!=null?momentum.decayRate:1)*dt);desiredSpeed=Mathf.Max(coast*Mathf.Clamp01(home/3),Mathf.Min(maximumMovementSpeed,home*returnResponsiveness*.35f));
    // Only the quiet final settling uses convergence; the impact point never does.
    if((power<.15f&&home<1.2f&&((guideVelocity-goalVelocity).magnitude<3||(physicalVelocity-goalVelocity).magnitude<3))||(phaseAge>Mathf.Max(3,movementTimeout+2)&&power<.1f)){
     GuidePosition=Vector3.SmoothDamp(GuidePosition,freeform,ref guideVelocity,1/Mathf.Max(.1f,returnResponsiveness),phaseAge>Mathf.Max(3,movementTimeout+2)?bending.water.maximumFollowSpeed*Mathf.Max(1,bending.water.fastFollowBoost):maximumMovementSpeed,dt);
     if((GuidePosition-freeform).sqrMagnitude<.0009f&&home<.5f&&(physicalVelocity-goalVelocity).magnitude<2.5f){Cancel();return false;}result=GuidePosition;return true;
    }

   }
   desiredSpeed=Mathf.Min(desiredSpeed,bending.water.maximumFollowSpeed*Mathf.Max(1,bending.water.fastFollowBoost));
   var heading=Steer(guideVelocity,desired,Mathf.Max(.1f,IsDirecting?guidanceResponsiveness:returnResponsiveness)*dt);
   float acceleration=directedAcceleration;
   guideVelocity=heading*Mathf.MoveTowards(guideVelocity.magnitude,desiredSpeed,acceleration*dt);
   // Bounded moving lead. Collisions still constrain every actual droplet through existing swept tests.
   var lead=head+guideVelocity.normalized*Mathf.Clamp(.35f+guideVelocity.magnitude*.12f,.35f,3.5f);GuidePosition=Vector3.MoveTowards(GuidePosition,lead,Mathf.Max(2,guideVelocity.magnitude)*dt);result=GuidePosition;return true;
  }
  public void Cancel(){trackedTarget=null;controlStrength=0;returnGuideReady=false;State=MovementState.Freeform;DestinationPoint=Vector3.zero;guideVelocity=Vector3.zero;age=phaseAge=blockedAge=powerAge=launchPower=decayDebt=0;retention=1;if(bending!=null&&bending.water!=null)bending.water.SetDirectedFollowResponse(0);}
  void OnDisable(){attackRequested=false;Cancel();}
 }
}
