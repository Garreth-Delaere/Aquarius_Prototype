using UnityEngine;
namespace Aquarius.Prototype {
 // A short-lived destination guide for the existing simulated body. No enemy tracking or damage API.
 [DefaultExecutionOrder(-10)] [DisallowMultipleComponent]
 public sealed class DirectedWaterMovement:MonoBehaviour {
  public StreamManipulator bending;
  [Min(1)] public float maximumTargetingDistance=20;
  [Min(.1f)] public float guidanceResponsiveness=8;
  [Min(.1f)] public float maximumMovementSpeed=12;
  [Min(.05f)] public float arrivalTolerance=.18f;
  [Min(.1f)] public float movementTimeout=3;
  [Min(.1f)] public float returnResponsiveness=8;
  public enum MovementState {Freeform,Directed,Returning}
  public MovementState State {get;private set;}
  public bool Active=>enabled&&State!=MovementState.Freeform;
  public bool IsDirecting=>enabled&&State==MovementState.Directed;
  public Vector3 DestinationPoint {get;private set;}
  public Vector3 GuidePosition {get;private set;}
  public int DirectiveCount {get;private set;} public int ArrivalCount {get;private set;} public int TimeoutCount {get;private set;}
  Vector3 guideVelocity;float age;FirstPersonMotor motor;int reset;WaterAimReticle reticle;
  void Awake(){if(bending==null)bending=GetComponent<StreamManipulator>();motor=GetComponent<FirstPersonMotor>();reset=motor!=null?motor.ResetVersion:0;}
  void Update(){Validate();}
  public void Validate(){
   if(motor==null)motor=GetComponent<FirstPersonMotor>();int version=motor!=null?motor.ResetVersion:0;
   if(version!=reset){reset=version;Cancel();}
   if(bending==null||bending.water==null||!bending.water.IsHeld||bending.ExternalInputBlocked||bending.CompleteFreezeActive)Cancel();
  }
  void CaptureBody(){if(!bending.water.LeadingMotion(out var point,out var velocity,out _)){point=bending.water.ControlledCentre(0);velocity=Vector3.zero;}GuidePosition=point;guideVelocity=velocity;}
  public bool TryDirect(){
   Validate();
   if(!enabled||bending==null||bending.water==null||!bending.water.IsHeld||bending.water.SelectedCount==0||bending.ExternalInputBlocked||bending.CompleteFreezeActive)return false;
   if(reticle==null)reticle=GetComponent<WaterAimReticle>();if(reticle==null||!reticle.enabled)return false;var look=GetComponent<FirstPersonLook>();if(look!=null&&look.ExternalInputBlocked)return false;
   reticle.SampleAim();if(!reticle.Available||!reticle.HasSurface||reticle.AimCollider==null||Vector3.Distance(bending.view.transform.position,reticle.AimPoint)>Mathf.Max(1,maximumTargetingDistance))return false;
   // Snapshot the hit point, not the actor centre or the visually lagged marker. Moving targets can evade it.
   DestinationPoint=reticle.AimPoint;CaptureBody();age=0;State=MovementState.Directed;DirectiveCount++;return true;
  }
  public bool ResolveGuide(Vector3 freeform,float dt,out Vector3 result){
   result=freeform;Validate();if(!Active||dt<=0)return false;float elapsed=dt;dt=Mathf.Min(dt,.1f);
   if(IsDirecting){
    age+=elapsed;bool arrived=Vector3.Distance(bending.water.ControlledCentre(0),DestinationPoint)<=arrivalTolerance;
    if(arrived||age>=Mathf.Max(.1f,movementTimeout)){if(arrived)ArrivalCount++;else TimeoutCount++;CaptureBody();State=MovementState.Returning;}
   }
   Vector3 goal=IsDirecting?DestinationPoint:freeform;float response=IsDirecting?guidanceResponsiveness:returnResponsiveness;
   GuidePosition=Vector3.SmoothDamp(GuidePosition,goal,ref guideVelocity,1/Mathf.Max(.1f,response),Mathf.Max(.1f,maximumMovementSpeed),dt);
   if(State==MovementState.Returning&&(GuidePosition-freeform).sqrMagnitude<.0009f){Cancel();result=freeform;return false;}
   result=GuidePosition;return true;
  }
  public void Cancel(){State=MovementState.Freeform;DestinationPoint=Vector3.zero;guideVelocity=Vector3.zero;age=0;}
  void OnDisable(){Cancel();}
 }
}
