using UnityEngine;
namespace Aquarius.Prototype {
 // One intentional cursor path: follow, join a shrinking horizontal circle, then rest.
 // No offensive score, spring energy reservoir, random impulse or physical steering authority.
 [System.Serializable]
 public sealed class WaterCursorMotion {
  [Tooltip("Seconds of cursor lag; lower values follow more closely.")] [Range(.05f,.4f)] public float followLag=.14f;
  [Tooltip("Largest circulation radius in metres, reached by an energetic gesture.")] [Range(0,2)] public float maximumCircleRadius=1.1f;
  [Tooltip("Longest circulation duration in seconds; calm movement settles sooner.")] [Range(.8f,6)] public float maximumCircleDuration=4.2f;
  [Tooltip("Number of shrinking turns in a complete energetic settle.")] [Range(1,5)] public float circleTurns=3.5f;
  [Tooltip("Incoming path speed below which there is no circulation.")] [Min(.1f)] public float minimumCircleSpeed=2;
  public enum MotionState {Follow,ApproachCircle,EnterCircle,Circle}
  public MotionState State {get;private set;}
  public Vector3 Position {get;private set;}public Vector3 Velocity {get;private set;}
  public bool Ready {get;private set;}public bool IsSettling=>State!=MotionState.Follow;
  public int CirculationCount {get;private set;}
  public float CurrentRadius {get;private set;}public float CurrentAngle {get;private set;}
  public float InitialRadius {get;private set;}public float Duration {get;private set;}
  public Vector3 PlaneNormal=>Vector3.up;
  Vector3 lastTarget,axisU,axisV,previousVelocity;
  float seedSpeed,idleAge,clock,lastTurn=1;bool wasMoving,armed,spent;
  const int ArcSamples=192;
  readonly float[] arcLengths=new float[ArcSamples+1];
  Vector3 centreOffset,centreDerivative;
  float effectiveTurns,curveLength,timingPower,incomingSpeed;
  const float JoinFraction=.18f;
  public void Clear(){Ready=false;State=MotionState.Follow;Velocity=Vector3.zero;CurrentRadius=CurrentAngle=0;CirculationCount=0;armed=spent=wasMoving=false;}
  public void Reset(Vector3 position,Vector3 velocity=default){Clear();Ready=true;Position=lastTarget=position;Velocity=previousVelocity=velocity;seedSpeed=idleAge=clock=0;}
  public void Obstructed(Vector3 position,Vector3 velocity){Position=position;Velocity=velocity;State=MotionState.Follow;CurrentRadius=0;armed=false;spent=true;idleAge=0;}
  Vector3 Follow(Vector3 goal,float dt,float maximumSpeed){var v=Velocity;var next=Vector3.SmoothDamp(Position,goal,ref v,Mathf.Max(.03f,followLag),Mathf.Max(.1f,maximumSpeed),dt);Velocity=v;return next;}
  // Existing shrinking-circle geometry, with a C2 centre connector from the incoming tangent.
  // Arc-length timing keeps its speed decreasing instead of braking then launching again.
  void SampleCurve(float parameter,out Vector3 offset,out Vector3 derivative){
   float t=Mathf.Clamp01(parameter),q=1-t,root=Mathf.Sqrt(q);float radius=InitialRadius*q*root,dr=-1.5f*InitialRadius*root;
   float angle=2*Mathf.PI*effectiveTurns*(1-q*root),da=3*Mathf.PI*effectiveTurns*root;
   var radial=axisU*Mathf.Cos(angle)+axisV*Mathf.Sin(angle);var tangent=-axisU*Mathf.Sin(angle)+axisV*Mathf.Cos(angle);
   offset=radial*radius;derivative=radial*dr+tangent*(radius*da);
   if(t<JoinFraction){float w=t/JoinFraction,w2=w*w,w3=w2*w,w4=w3*w,w5=w4*w;
    float a=1-10*w3+15*w4-6*w5,b=w-6*w3+8*w4-3*w5;
    float ad=(-30*w2+60*w3-30*w4)/JoinFraction,bd=1-18*w2+32*w3-15*w4;
    offset+=centreOffset*a+centreDerivative*(JoinFraction*b);derivative+=centreOffset*ad+centreDerivative*bd;
   }
  }
  void BuildArcTable(){curveLength=0;arcLengths[0]=0;SampleCurve(0,out var prior,out _);for(int i=1;i<=ArcSamples;i++){SampleCurve(i/(float)ArcSamples,out var point,out _);curveLength+=Vector3.Distance(prior,point);arcLengths[i]=curveLength;prior=point;}}
  float ArcParameter(float distance){int lo=0,hi=ArcSamples;while(hi-lo>1){int m=(lo+hi)/2;if(arcLengths[m]<distance)lo=m;else hi=m;}float a=arcLengths[lo],b=arcLengths[hi];return Mathf.Lerp(lo,hi,b>a?(distance-a)/(b-a):0)/ArcSamples;}
  bool BeginCirculation(Vector3 target,float maximumSpeed){
   incomingSpeed=Mathf.Min(Velocity.magnitude,maximumSpeed);if(incomingSpeed<=minimumCircleSpeed)return false;
   float amount=Mathf.Clamp01((seedSpeed-minimumCircleSpeed)/Mathf.Max(1,18-minimumCircleSpeed));if(amount<=.001f||maximumCircleRadius<=0)return false;
   var approach=Vector3.ProjectOnPlane(Position-target,Vector3.up);var horizontal=Vector3.ProjectOnPlane(Velocity,Vector3.up);
   if(horizontal.sqrMagnitude<.0001f)horizontal=Vector3.ProjectOnPlane(previousVelocity,Vector3.up);if(horizontal.sqrMagnitude<.0001f)horizontal=approach.sqrMagnitude>.0001f?-approach:Vector3.forward;
   horizontal.Normalize();float cross=Vector3.Cross(approach,horizontal).y;float sign=Mathf.Abs(cross)>.05f?Mathf.Sign(cross):lastTurn;
   axisU=Vector3.Cross(horizontal,Vector3.up)*sign;axisV=Vector3.Cross(Vector3.up,axisU)*sign;
   float tangency=approach.sqrMagnitude>.0001f?Mathf.Abs(Vector3.Dot(approach.normalized,axisU)):0;
   effectiveTurns=circleTurns;
   Duration=Mathf.Lerp(.8f,maximumCircleDuration,Mathf.Sqrt(amount))*Mathf.Lerp(.94f,1,tangency);
   InitialRadius=maximumCircleRadius*amount*Mathf.Lerp(.90f,1,tangency);
   InitialRadius=Mathf.Min(InitialRadius,incomingSpeed*Duration/(3.25f*Mathf.PI*effectiveTurns));
   // A bounded size adjustment keeps the complete curve compatible with the real entry speed.
   for(int attempt=0;attempt<4;attempt++){
    centreOffset=Position-target-axisU*InitialRadius;
    var circleDerivative=axisU*(-1.5f*InitialRadius)+axisV*(3*Mathf.PI*effectiveTurns*InitialRadius);
    float tangentScale=Mathf.Max(.1f,3*Mathf.PI*effectiveTurns*InitialRadius);
    centreDerivative=Velocity.normalized*tangentScale-circleDerivative;BuildArcTable();
    timingPower=curveLength>.0001f?incomingSpeed*Duration/curveLength:0;
    if(timingPower>=2)break;InitialRadius*=Mathf.Clamp(timingPower/2,.25f,.95f);
   }
   if(timingPower<2||curveLength<.001f)return false;
   clock=0;CurrentRadius=InitialRadius;CurrentAngle=0;State=MotionState.EnterCircle;CirculationCount++;return true;
  }
  public Vector3 Step(Vector3 target,float dt,float maximumSpeed,bool moving,bool allowCircle){
   if(!Ready)Reset(target);if(dt<=0)return Position;
   if((target-lastTarget).sqrMagnitude>.25f&&!moving)moving=true;lastTarget=target;
   if(moving){if(!wasMoving){seedSpeed=0;armed=true;spent=false;}idleAge=0;State=MotionState.Follow;CurrentRadius=0;}else idleAge+=dt;
   if(!allowCircle){State=MotionState.Follow;CurrentRadius=0;armed=false;spent=true;}
   if(State==MotionState.Follow){
    Position=Follow(target,dt,maximumSpeed);
    if(moving||armed&&!spent)seedSpeed=Mathf.Max(seedSpeed,Velocity.magnitude);
    float turn=Vector3.Cross(previousVelocity,Velocity).y;if(moving&&Mathf.Abs(turn)>.01f)lastTurn=Mathf.Sign(turn);
    if(!moving&&idleAge>=.045f&&armed&&!spent&&allowCircle){spent=true;BeginCirculation(target,maximumSpeed);}
   }else{
    clock=Mathf.Min(Duration,clock+dt);float u=clock/Duration,q=1-u;
    float travelled=curveLength*(1-Mathf.Pow(q,timingPower));float parameter=ArcParameter(travelled);
    SampleCurve(parameter,out var offset,out var tangent);Position=target+offset;
    float speed=incomingSpeed*Mathf.Pow(q,timingPower-1);Velocity=tangent.sqrMagnitude>.000001f?tangent.normalized*speed:Vector3.zero;
    float remaining=1-parameter;CurrentRadius=InitialRadius*Mathf.Pow(remaining,1.5f);CurrentAngle=2*Mathf.PI*effectiveTurns*(1-Mathf.Pow(remaining,1.5f));
    State=parameter<JoinFraction?MotionState.EnterCircle:MotionState.Circle;
    if(clock>=Duration){Position=target;Velocity=Vector3.zero;CurrentRadius=0;State=MotionState.Follow;armed=false;}
   }
   previousVelocity=Velocity;wasMoving=moving;return Position;
  }
 }
}
