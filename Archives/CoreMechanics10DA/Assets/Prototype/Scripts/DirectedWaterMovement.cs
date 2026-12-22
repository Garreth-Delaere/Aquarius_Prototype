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
  public int DirectiveCount {get;private set;} public int RecallCount {get;private set;} public int ArrivalCount {get;private set;} public int TimeoutCount {get;private set;} public int FollowThroughCount {get;private set;}
  WaterMomentum momentum;float launchPower,powerAge,decayDebt,retention=1,peakPhysicalSpeed;
  public float CurrentTransferPower=>momentum!=null&&momentum.enabled&&Active?launchPower*retention*Mathf.Exp(-Mathf.Max(.1f,momentum.decayRate)*Mathf.Max(0,Mathf.Max(0,powerAge-momentum.preservationDuration)-decayDebt)):0;
  public float LastLaunchIntensity {get;private set;}
  float PowerScale=>momentum!=null&&momentum.enabled?momentum.directedPowerScaling:0;
  public float MotionStrength(float ordinary)=>Active&&PowerScale>0?Mathf.Max(State==MovementState.Returning?ordinary:0,Mathf.Max(controlStrength,CurrentTransferPower)):ordinary;
  FireGhoul trackedTarget;int targetImpacts;float controlStrength;bool returnGuideReady;Vector3 priorReturnGuide;
  Vector3 guideVelocity,previousVelocity,turnNormal=Vector3.up;float age,phaseAge,blockedAge;FirstPersonMotor motor;int reset;WaterAimReticle reticle;
  void Awake(){if(bending==null)bending=GetComponent<StreamManipulator>();motor=GetComponent<FirstPersonMotor>();reset=motor!=null?motor.ResetVersion:0;}
  void Update(){Validate();}
  public void Validate(){
   if(motor==null)motor=GetComponent<FirstPersonMotor>();int version=motor!=null?motor.ResetVersion:0;
   if(version!=reset){reset=version;Cancel();}
   if(bending==null||bending.water==null||!bending.water.IsHeld||bending.ExternalInputBlocked||bending.CompleteFreezeActive)Cancel();
  }
  void Body(out Vector3 point,out Vector3 velocity){if(!bending.water.LeadingMotion(out point,out velocity,out _)){point=bending.water.ControlledCentre(0);velocity=Vector3.zero;}}
  void Begin(){
   Body(out var point,out guideVelocity);GuidePosition=point;previousVelocity=guideVelocity;peakPhysicalSpeed=guideVelocity.magnitude;
   if(momentum==null)momentum=GetComponent<WaterMomentum>();launchPower=momentum!=null&&momentum.enabled?momentum.Consume():0;LastLaunchIntensity=launchPower;
   powerAge=momentum!=null?momentum.LastConsumedAge:0;decayDebt=momentum!=null?Mathf.Max(0,powerAge-momentum.preservationDuration):0;retention=1;age=phaseAge=blockedAge=0;
   var curve=momentum!=null?Vector3.Cross(momentum.BodyVelocity,momentum.RecentAcceleration):Vector3.zero;turnNormal=curve.sqrMagnitude>.01f?curve.normalized:Vector3.up;
  }
  public bool TryDirect(){
   Validate();
   if(!enabled||bending==null||bending.water==null||!bending.water.IsHeld||bending.water.SelectedCount==0||bending.ExternalInputBlocked||bending.CompleteFreezeActive)return false;
   if(reticle==null)reticle=GetComponent<WaterAimReticle>();if(reticle==null||!reticle.enabled)return false;var look=GetComponent<FirstPersonLook>();if(look!=null&&look.ExternalInputBlocked)return false;
   reticle.SampleAim();if(!reticle.Available||reticle.TargetCandidate==null||Vector3.Distance(bending.view.transform.position,reticle.AimPoint)>Mathf.Max(1,maximumTargetingDistance))return false;if(!Active)Begin();
   if(reticle.TargetCandidate!=null&&Vector3.Distance(bending.view.transform.position,reticle.AimPoint)<=Mathf.Max(1,maximumTargetingDistance)){
    // Track only the selected live chest; damage still requires the existing physical contact sampler.
    trackedTarget=reticle.TargetCandidate;targetImpacts=trackedTarget.LiquidImpactCount;DestinationPoint=reticle.AimPoint;State=MovementState.Directed;phaseAge=blockedAge=0;DirectiveCount++;
   }
   return true;
  }
  float CollisionLoss(float dt){float loss=0;for(int i=0;i<Mathf.Min(12,bending.water.SelectedCount);i++)if(bending.water.TryGetControlledDroplet(i,out var p)&&p.incomingAge<=Mathf.Max(.035f,dt*1.5f)&&p.incomingVelocity.magnitude>1)loss=Mathf.Max(loss,1-Mathf.Clamp01(p.velocity.magnitude/p.incomingVelocity.magnitude));return loss;}
  Vector3 Steer(Vector3 direction,Vector3 desired,float radians){
   if(direction.sqrMagnitude<.0001f)return desired.normalized;if(desired.sqrMagnitude<.0001f)return direction.normalized;direction.Normalize();desired.Normalize();float angle=Vector3.Angle(direction,desired);var axis=Vector3.Cross(direction,desired);
   if(axis.sqrMagnitude<.0001f){axis=Vector3.ProjectOnPlane(turnNormal,direction);if(axis.sqrMagnitude<.0001f)axis=Vector3.ProjectOnPlane(Vector3.up,direction);if(axis.sqrMagnitude<.0001f)axis=Vector3.ProjectOnPlane(bending.view.transform.right,direction);}
   return Quaternion.AngleAxis(Mathf.Min(angle,radians*Mathf.Rad2Deg),axis.normalized)*direction;
  }
  void Return(){trackedTarget=null;State=MovementState.Returning;phaseAge=blockedAge=0;}
  public bool ResolveGuide(Vector3 freeform,float dt,out Vector3 result){
   result=freeform;Validate();if(!Active||dt<=0)return false;float elapsed=dt;dt=Mathf.Min(dt,.1f);age+=elapsed;phaseAge+=elapsed;powerAge+=elapsed;
   ReturnDestination=freeform;var goalVelocity=returnGuideReady?Vector3.ClampMagnitude((freeform-priorReturnGuide)/Mathf.Max(.001f,dt),36):Vector3.zero;priorReturnGuide=freeform;returnGuideReady=true;
   Body(out var head,out var physicalVelocity);float physicalSpeed=physicalVelocity.magnitude;peakPhysicalSpeed=Mathf.Max(peakPhysicalSpeed,physicalSpeed);
   var bend=Vector3.Cross(previousVelocity,physicalVelocity);if(previousVelocity.magnitude>3&&physicalSpeed>3&&bend.sqrMagnitude>.1f&&Vector3.Angle(previousVelocity,physicalVelocity)<120)turnNormal=bend.normalized;previousVelocity=physicalVelocity;
   float loss=CollisionLoss(dt);if(loss>0){retention*=Mathf.Exp(-4*loss*dt);guideVelocity=Vector3.Lerp(guideVelocity,physicalVelocity,1-Mathf.Exp(-8*loss*dt));}blockedAge=loss>.3f&&physicalSpeed<1?blockedAge+elapsed:0;
   if(State==MovementState.Directed&&(reticle==null||!reticle.CanTrack(trackedTarget,head,maximumTargetingDistance)))Return();
   if(State==MovementState.Directed){
    DestinationPoint=WaterAimReticle.TorsoPoint(trackedTarget,reticle.upperChestOffset);
    trackedTarget.Capsule(out var bottom,out var top);var axis=top-bottom;float fraction=axis.sqrMagnitude>0?Mathf.Clamp01(Vector3.Dot(head-bottom,axis)/axis.sqrMagnitude):0;
    bool touched=trackedTarget.LiquidImpactCount!=targetImpacts||(loss>0&&Vector3.Distance(head,bottom+axis*fraction)<trackedTarget.GetComponent<CharacterController>().radius+Mathf.Max(arrivalTolerance,bending.water.dropletRadius*3));
    if(touched){ArrivalCount++;FollowThroughCount++;trackedTarget=null;State=MovementState.FollowThrough;phaseAge=0;}
    else if(age>=Mathf.Max(.1f,movementTimeout)||blockedAge>.18f){TimeoutCount++;Return();}
   }
   if(State==MovementState.FollowThrough&&(phaseAge>=followThroughDuration||blockedAge>.1f))Return();
   controlStrength=Mathf.Lerp(controlStrength,IsDirecting?.25f:0,1-Mathf.Exp(-directedFollowerResponsiveness*dt));
   float power=CurrentTransferPower,home=Vector3.Distance(head,freeform);Vector3 desired;float desiredSpeed;
   if(State==MovementState.Directed){desired=DestinationPoint-head;desiredSpeed=maximumMovementSpeed*(1+1.25f*PowerScale*power);}
   else if(State==MovementState.FollowThrough){desired=physicalSpeed>1?physicalVelocity:guideVelocity;desiredSpeed=Mathf.Max(guideVelocity.magnitude,maximumMovementSpeed*(1+PowerScale*power));}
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
   guideVelocity=heading*Mathf.MoveTowards(guideVelocity.magnitude,desiredSpeed,directedAcceleration*(1+.75f*power)*dt);
   // Bounded moving lead. Collisions still constrain every actual droplet through existing swept tests.
   var lead=head+guideVelocity.normalized*Mathf.Clamp(.35f+guideVelocity.magnitude*.12f,.35f,3.5f);GuidePosition=Vector3.MoveTowards(GuidePosition,lead,Mathf.Max(2,guideVelocity.magnitude)*dt);result=GuidePosition;return true;
  }
  public void Cancel(){trackedTarget=null;controlStrength=0;returnGuideReady=false;State=MovementState.Freeform;DestinationPoint=Vector3.zero;guideVelocity=Vector3.zero;age=phaseAge=blockedAge=powerAge=launchPower=decayDebt=0;retention=1;if(bending!=null&&bending.water!=null)bending.water.SetDirectedFollowResponse(0);}
  void OnDisable(){Cancel();}
 }
}
