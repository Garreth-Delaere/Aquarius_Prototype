using UnityEngine;
namespace Aquarius.Prototype {
 // One intentional cursor path: follow, join a shrinking horizontal circle, then rest.
 // No offensive score, spring energy reservoir, random impulse or physical steering authority.
 [System.Serializable]
 public sealed class PhaseABaselineCursorMotion {
  [Tooltip("Seconds of cursor lag; lower values follow more closely.")] [Range(.05f,.4f)] public float followLag=.14f;
  [Tooltip("Largest circulation radius in metres, reached by an energetic gesture.")] [Range(0,1.5f)] public float maximumCircleRadius=.75f;
  [Tooltip("Longest circulation duration in seconds; calm movement settles sooner.")] [Range(.8f,5)] public float maximumCircleDuration=2.8f;
  [Tooltip("Number of shrinking turns in a complete energetic settle.")] [Range(1,3)] public float circleTurns=2.2f;
  [Tooltip("Incoming path speed below which there is no circulation.")] [Min(.1f)] public float minimumCircleSpeed=2;
  public enum MotionState {Follow,ApproachCircle,EnterCircle,Circle}
  public MotionState State {get;private set;}
  public Vector3 Position {get;private set;}public Vector3 Velocity {get;private set;}
  public bool Ready {get;private set;}public bool IsSettling=>State!=MotionState.Follow;
  public int CirculationCount {get;private set;}
  public float CurrentRadius {get;private set;}public float CurrentAngle {get;private set;}
  public float InitialRadius {get;private set;}public float Duration {get;private set;}
  public Vector3 PlaneNormal=>Vector3.up;
  Vector3 lastTarget,axisU,axisV,entryPosition,entryVelocity,previousVelocity;
  float seedSpeed,idleAge,clock,lastTurn=1;bool wasMoving,armed,spent;
  float JoinDuration=>Mathf.Min(.22f,Duration*.08f);
  public void Clear(){Ready=false;State=MotionState.Follow;Velocity=Vector3.zero;CurrentRadius=CurrentAngle=0;CirculationCount=0;armed=spent=wasMoving=false;}
  public void Reset(Vector3 position,Vector3 velocity=default){Clear();Ready=true;Position=lastTarget=position;Velocity=previousVelocity=velocity;seedSpeed=idleAge=clock=0;}
  public void Obstructed(Vector3 position,Vector3 velocity){Position=position;Velocity=velocity;State=MotionState.Follow;CurrentRadius=0;armed=false;spent=true;idleAge=0;}
  Vector3 Follow(Vector3 goal,float dt,float maximumSpeed){var v=Velocity;var next=Vector3.SmoothDamp(Position,goal,ref v,Mathf.Max(.03f,followLag),Mathf.Max(.1f,maximumSpeed),dt);Velocity=v;return next;}
  void SampleCircle(float time,out Vector3 offset,out Vector3 velocity){float t=Mathf.Clamp01(time/Mathf.Max(.1f,Duration)),q=1-t;float radius=InitialRadius*Mathf.Pow(q,1.5f),dr=-1.5f*InitialRadius/Duration*Mathf.Sqrt(q);float angle=2*Mathf.PI*circleTurns*(1-Mathf.Pow(q,1.5f)),da=3*Mathf.PI*circleTurns/Duration*Mathf.Sqrt(q);var radial=axisU*Mathf.Cos(angle)+axisV*Mathf.Sin(angle);var tangent=-axisU*Mathf.Sin(angle)+axisV*Mathf.Cos(angle);offset=radial*radius;velocity=radial*dr+tangent*(radius*da);CurrentRadius=radius;CurrentAngle=angle;}
  public Vector3 Step(Vector3 target,float dt,float maximumSpeed,bool moving,bool allowCircle){
   if(!Ready)Reset(target);if(dt<=0)return Position;
   if((target-lastTarget).sqrMagnitude>.25f&&!moving)moving=true;lastTarget=target;
   if(moving){if(!wasMoving){seedSpeed=0;armed=true;spent=false;}idleAge=0;State=MotionState.Follow;CurrentRadius=0;}else idleAge+=dt;
   if(!allowCircle){State=MotionState.Follow;CurrentRadius=0;armed=false;spent=true;}
   if(State==MotionState.Follow){
    Position=Follow(target,dt,maximumSpeed);
    if(moving||armed&&!spent)seedSpeed=Mathf.Max(seedSpeed,Velocity.magnitude);
    float turn=Vector3.Cross(previousVelocity,Velocity).y;if(moving&&Mathf.Abs(turn)>.01f)lastTurn=Mathf.Sign(turn);
    if(!moving&&idleAge>=.10f&&armed&&!spent&&allowCircle){
     spent=true;float amount=Mathf.Clamp01((seedSpeed-minimumCircleSpeed)/Mathf.Max(1,18-minimumCircleSpeed));
     if(amount>.001f&&maximumCircleRadius>0){InitialRadius=maximumCircleRadius*amount;Duration=Mathf.Lerp(.8f,maximumCircleDuration,Mathf.Sqrt(amount));var radial=Vector3.ProjectOnPlane(Position-target,Vector3.up);if(radial.sqrMagnitude<.0001f)radial=-Vector3.ProjectOnPlane(Velocity,Vector3.up);if(radial.sqrMagnitude<.0001f)radial=Vector3.forward;axisU=radial.normalized;var tangent=Vector3.Cross(Vector3.up,axisU);float sign=Vector3.Dot(Velocity,tangent);axisV=tangent*(Mathf.Abs(sign)>.1f?Mathf.Sign(sign):lastTurn);InitialRadius=Mathf.Min(InitialRadius,maximumSpeed*Duration/(3*Mathf.PI*circleTurns)*.85f);State=MotionState.ApproachCircle;clock=0;CirculationCount++;}
    }
   }else if(State==MotionState.ApproachCircle){
    var entry=target+axisU*InitialRadius;Position=Follow(entry,dt,maximumSpeed);SampleCircle(0,out _,out var initialVelocity);
    if(Vector3.Distance(Position,entry)<.08f&&Velocity.magnitude<Mathf.Max(1,initialVelocity.magnitude*.75f)){entryPosition=Position-target;entryVelocity=Velocity;clock=0;State=MotionState.EnterCircle;}
   }else if(State==MotionState.EnterCircle){
    clock=Mathf.Min(JoinDuration,clock+dt);SampleCircle(JoinDuration,out var end,out var endVelocity);float t=clock/JoinDuration,t2=t*t,t3=t2*t;
    Position=target+(2*t3-3*t2+1)*entryPosition+(t3-2*t2+t)*JoinDuration*entryVelocity+(-2*t3+3*t2)*end+(t3-t2)*JoinDuration*endVelocity;
    Velocity=((6*t2-6*t)*entryPosition+(3*t2-4*t+1)*JoinDuration*entryVelocity+(-6*t2+6*t)*end+(3*t2-2*t)*JoinDuration*endVelocity)/JoinDuration;
    if(clock>=JoinDuration){clock=JoinDuration;State=MotionState.Circle;}
   }else{
    clock=Mathf.Min(Duration,clock+dt);SampleCircle(clock,out var offset,out var velocity);Position=target+offset;Velocity=velocity;
    if(clock>=Duration){Position=target;Velocity=Vector3.zero;CurrentRadius=0;State=MotionState.Follow;armed=false;}
   }
   previousVelocity=Velocity;wasMoving=moving;return Position;
  }
 }
}
