using UnityEngine;
namespace Aquarius.Prototype {
 // One intentional cursor path: follow, join a shrinking gesture-aligned circle, then rest.
 // No offensive score, spring energy reservoir, random impulse or physical steering authority.
 [System.Serializable]
 public sealed class WaterCursorMotion {
  [Tooltip("Seconds of cursor lag; lower values follow more closely.")] [Range(.05f,.4f)] public float followLag=.14f;
  [Tooltip("Largest circulation radius in metres, reached by an energetic gesture.")] [Range(0,3)] public float maximumCircleRadius=2.2f;
  [Tooltip("Longest circulation duration in seconds; calm movement settles sooner.")] [Range(.8f,9)] public float maximumCircleDuration=7f;
  [Tooltip("Number of shrinking turns in a complete energetic settle.")] [Range(1,5)] public float circleTurns=3.5f;
  [Tooltip("Incoming path speed below which there is no circulation.")] [Min(.1f)] public float minimumCircleSpeed=2;
  public enum MotionState {Follow,ApproachCircle,EnterCircle,Circle}
  public MotionState State {get;private set;}
  public Vector3 Position {get;private set;}public Vector3 Velocity {get;private set;}
  public bool Ready {get;private set;}public bool IsSettling=>State!=MotionState.Follow;
  public int CirculationCount {get;private set;}
  public float CurrentRadius {get;private set;}public float CurrentAngle {get;private set;}
  public float InitialRadius {get;private set;}public float Duration {get;private set;}
  public Vector3 PlaneNormal=>planeNormal;
  Vector3 lastTarget,axisU,axisV,previousVelocity,planeNormal=Vector3.up,turnNormal=Vector3.up;
  float seedSpeed,idleAge,clock;bool wasMoving,armed,spent;
  const int ArcSamples=192;
  readonly float[] arcLengths=new float[ArcSamples+1];
  Vector3 centreOffset,approachStart,approachTangent,arrivalTangent,arrivalCurvature;
  float approachFraction;
  float effectiveTurns,curveLength,timingPower,incomingSpeed;
  const float JoinFraction=1f/3.5f;
  public void Clear(){Ready=false;State=MotionState.Follow;Velocity=Vector3.zero;CurrentRadius=CurrentAngle=0;CirculationCount=0;armed=spent=wasMoving=false;}
  public void Reset(Vector3 position,Vector3 velocity=default){Clear();Ready=true;Position=lastTarget=position;Velocity=previousVelocity=velocity;seedSpeed=idleAge=clock=0;turnNormal=planeNormal=Vector3.up;}
  public void Obstructed(Vector3 position,Vector3 velocity){Position=position;Velocity=velocity;State=MotionState.Follow;CurrentRadius=0;armed=false;spent=true;idleAge=0;}
  Vector3 Follow(Vector3 goal,float dt,float maximumSpeed){var v=Velocity;var next=Vector3.SmoothDamp(Position,goal,ref v,Mathf.Max(.03f,followLag),Mathf.Max(.1f,maximumSpeed),dt);Velocity=v;return next;}
  // The initial circle is tangent to the full 3D incoming velocity. Its centre and
  // radius recede over the whole settle, with zero initial derivative/curvature
  // correction: no short connector has to bend the gesture into another plane.
  float Envelope(float t)=>1-t*t*t*(10+t*(-15+6*t));
  void SampleCircle(float parameter,out Vector3 offset,out Vector3 derivative){
   float t=Mathf.Clamp01(parameter),q=1-t,e=Envelope(t),de=-30*t*t*q*q;
   float angle=2*Mathf.PI*effectiveTurns*t,da=2*Mathf.PI*effectiveTurns;
   var radial=axisU*Mathf.Cos(angle)+axisV*Mathf.Sin(angle);var tangent=-axisU*Mathf.Sin(angle)+axisV*Mathf.Cos(angle);
   offset=(centreOffset+radial*InitialRadius)*e;
   derivative=(centreOffset+radial*InitialRadius)*de+tangent*(InitialRadius*e*da);
  }
  // One short arrival segment in the same path. Match position, tangent and
  // geometric curvature at the circle join rather than waiting for Follow to stop.
  void SampleCurve(float parameter,out Vector3 offset,out Vector3 derivative){
   if(approachFraction>0&&parameter<approachFraction){
    float t=parameter/approachFraction,t2=t*t,t3=t2*t,t4=t3*t,t5=t4*t;
    offset=approachStart*(1-10*t3+15*t4-6*t5)
      +approachTangent*(t-6*t3+8*t4-3*t5)+arrivalTangent*(-4*t3+7*t4-3*t5)
      +arrivalCurvature*(.5f*(t3-2*t4+t5));
    derivative=(approachStart*(-30*t2+60*t3-30*t4)
      +approachTangent*(1-18*t2+32*t3-15*t4)+arrivalTangent*(-12*t2+28*t3-15*t4)
      +arrivalCurvature*(.5f*(3*t2-8*t3+5*t4)))/approachFraction;
   }else{SampleCircle((parameter-approachFraction)/(1-approachFraction),out offset,out derivative);derivative/=1-approachFraction;}
  }
  void BuildArcTable(){curveLength=0;arcLengths[0]=0;SampleCurve(0,out var prior,out _);for(int i=1;i<=ArcSamples;i++){SampleCurve(i/(float)ArcSamples,out var point,out _);curveLength+=Vector3.Distance(prior,point);arcLengths[i]=curveLength;prior=point;}}
  float ArcParameter(float distance){int lo=0,hi=ArcSamples;while(hi-lo>1){int m=(lo+hi)/2;if(arcLengths[m]<distance)lo=m;else hi=m;}float a=arcLengths[lo],b=arcLengths[hi];return Mathf.Lerp(lo,hi,b>a?(distance-a)/(b-a):0)/ArcSamples;}
  bool BeginCirculation(Vector3 target,float maximumSpeed){
   incomingSpeed=Mathf.Min(Velocity.magnitude,maximumSpeed);if(incomingSpeed<=minimumCircleSpeed)return false;
   float amount=Mathf.Clamp01((seedSpeed-minimumCircleSpeed)/Mathf.Max(1,18-minimumCircleSpeed));if(amount<=.001f||maximumCircleRadius<=0)return false;
   var direction=Velocity.normalized;var approach=Position-target;
   // Preserve the gesture's circulation side and accommodate vertical/diagonal
   // arrivals. Once chosen, the plane remains fixed for the entire settle.
   var radial=Vector3.ProjectOnPlane(approach,direction);
   if(radial.sqrMagnitude<.01f)radial=Vector3.Cross(direction,turnNormal);
   if(radial.sqrMagnitude<.0001f)radial=Vector3.Cross(direction,Vector3.forward);
   if(radial.sqrMagnitude<.0001f)radial=Vector3.Cross(direction,Vector3.right);
   axisU=radial.normalized;axisV=direction;planeNormal=Vector3.Cross(axisU,axisV).normalized;
   float tangency=approach.sqrMagnitude>.0001f?Mathf.Abs(Vector3.Dot(approach.normalized,axisU)):0;
   effectiveTurns=circleTurns;
   approachStart=approach;
   float distance=approach.magnitude;
   if(distance>.25f){
    // Reorient within the approved gesture plane towards the nearby manipulation
    // position. The circle starts at arrival, with its centre offset to its side.
    axisV=Vector3.Slerp(direction,-approach.normalized,.65f).normalized;
    axisU=Vector3.Cross(axisV,planeNormal).normalized;
   }
   Duration=Mathf.Lerp(.8f,maximumCircleDuration,Mathf.Sqrt(amount))*Mathf.Lerp(.94f,1,tangency);
   Duration+=distance>.25f?Mathf.Min(.4f,distance/incomingSpeed):0;
   InitialRadius=maximumCircleRadius*amount*Mathf.Lerp(.90f,1,tangency);
   InitialRadius=Mathf.Min(InitialRadius,incomingSpeed*Duration/(2.5f*Mathf.PI*effectiveTurns));
   for(int attempt=0;attempt<5;attempt++){
    centreOffset=distance>.25f?-axisU*InitialRadius:approach-axisU*InitialRadius;
    approachFraction=distance>.25f?distance/(distance+InitialRadius*2*Mathf.PI*effectiveTurns):0;
    if(approachFraction>0){
     float scale=approachFraction/(1-approachFraction),circleTangent=InitialRadius*2*Mathf.PI*effectiveTurns;
     approachTangent=direction*(circleTangent*scale);arrivalTangent=axisV*(circleTangent*scale);
     arrivalCurvature=-axisU*(InitialRadius*Mathf.Pow(2*Mathf.PI*effectiveTurns*scale,2));
    }
    BuildArcTable();
    timingPower=curveLength>.0001f?incomingSpeed*Duration/curveLength:0;
    if(timingPower>=2)break;InitialRadius*=Mathf.Clamp(timingPower/2,.25f,.95f);
   }
   if(timingPower<2||curveLength<.001f)return false;
   clock=0;CurrentRadius=InitialRadius;CurrentAngle=0;State=approachFraction>0?MotionState.ApproachCircle:MotionState.EnterCircle;CirculationCount++;return true;
  }
  public Vector3 Step(Vector3 target,float dt,float maximumSpeed,bool moving,bool allowCircle){
   if(!Ready)Reset(target);if(dt<=0)return Position;
   if((target-lastTarget).sqrMagnitude>.25f&&!moving)moving=true;lastTarget=target;
   if(moving){if(!wasMoving){seedSpeed=0;armed=true;spent=false;}idleAge=0;State=MotionState.Follow;CurrentRadius=0;}else idleAge+=dt;
   if(!allowCircle){State=MotionState.Follow;CurrentRadius=0;armed=false;spent=true;}
   if(State==MotionState.Follow){
    Position=Follow(target,dt,maximumSpeed);
    if(moving||armed&&!spent)seedSpeed=Mathf.Max(seedSpeed,Velocity.magnitude);
    var turn=Vector3.Cross(previousVelocity,Velocity);if(moving&&turn.sqrMagnitude>.0001f)turnNormal=Vector3.Slerp(turnNormal,turn.normalized,.25f).normalized;
    if(!moving&&idleAge>=.045f&&armed&&!spent&&allowCircle){spent=true;BeginCirculation(target,maximumSpeed);}
   }else{
    clock=Mathf.Min(Duration,clock+dt);float u=clock/Duration,q=1-u;
    float travelled=curveLength*(1-Mathf.Pow(q,timingPower));float parameter=ArcParameter(travelled);
    SampleCurve(parameter,out var offset,out var tangent);Position=target+offset;
    float speed=incomingSpeed*Mathf.Pow(q,timingPower-1);Velocity=tangent.sqrMagnitude>.000001f?tangent.normalized*speed:Vector3.zero;
    float circleParameter=Mathf.Clamp01((parameter-approachFraction)/(1-approachFraction));
    CurrentRadius=parameter<approachFraction?0:InitialRadius*Envelope(circleParameter);CurrentAngle=2*Mathf.PI*effectiveTurns*circleParameter;
    State=parameter<approachFraction?MotionState.ApproachCircle:circleParameter<JoinFraction?MotionState.EnterCircle:MotionState.Circle;
    if(clock>=Duration){Position=target;Velocity=Vector3.zero;CurrentRadius=0;State=MotionState.Follow;armed=false;}
   }
   previousVelocity=Velocity;wasMoving=moving;return Position;
  }
 }
}
