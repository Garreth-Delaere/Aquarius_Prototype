using UnityEngine;
namespace Aquarius.Prototype {
 // A bounded authored Rigidbody prop. Shared swept liquid sampling, no overlap/raycast polling.
 [RequireComponent(typeof(Rigidbody))]
 public sealed class WaterResponsiveProp : MonoBehaviour {
 public WaterStream water;public WaterImpactTuning impactTuning;public CavernRescueOnboarding story;
 public WitheredSoundscape sounds;public WaterGameFeel feedback;
 [Min(.03f)] public float sampleInterval=.06f;
 [Min(.1f)] public float activationDistance=18;
 [Min(0)] public float weakImpulse=.35f,strongImpulse=9;
 [HideInInspector] public float minimumSpeed=.65f,rearmTime=.08f,redirectAngle=55;
 [Min(.05f)] public float strikeInterval=.18f;
 [Min(.5f)] public float maximumSpeed=9;
 [Min(.1f)] public float impactResistance=1;
 [Min(0)] public float launchLift=1.7f;
 public float AccumulatedMomentum=>incoming!=null?incoming.AccumulatedMomentum:0;
 WaterImpactAccumulator incoming;
 [Header("Optional distant rest — nearby and airborne props stay dynamic")]
 public bool sleepWhenDistant=false;
 [Min(.2f)] public float distantSleepDelay=1.5f;
 [Min(.05f)] public float distantRestSpeed=1;
 float supportGrace,distantRestAge;
 public bool wooden;
 public Bounds recoveryBounds;
 public int ImpactCount {get;private set;}
 public float LastImpactSpeed {get;private set;}
 public WaterImpactTier LastTier {get;private set;}
 public int SampleCount {get;private set;}
 Rigidbody body;Collider shape;Vector3 start;Quaternion startRotation;
 float clock,cooldown,soundClock;int reset;bool initialized;
 void Awake(){Initialize();}
 public void Initialize(){if(initialized)return;body=GetComponent<Rigidbody>();shape=GetComponent<Collider>();start=transform.position;startRotation=transform.rotation;reset=story!=null?story.player.ResetVersion:0;clock=Mathf.Abs(start.x*.17f+start.z*.31f)%sampleInterval;body.maxAngularVelocity=8;if(water!=null)incoming=new WaterImpactAccumulator(water.dropletBudget);initialized=true;}
 void FixedUpdate(){Sample(Time.fixedDeltaTime);}
 public void ResetProp(){Initialize();body.position=start;body.rotation=startRotation;body.linearVelocity=body.angularVelocity=Vector3.zero;body.Sleep();ImpactCount=SampleCount=0;LastImpactSpeed=0;incoming?.Reset();clock=cooldown=soundClock=0;supportGrace=distantRestAge=0;}
 public void Sample(float dt){
 Initialize();if(dt<=0||water==null||shape==null)return;
 if(story!=null&&reset!=story.player.ResetVersion){reset=story.player.ResetVersion;ResetProp();}
 supportGrace=Mathf.Max(0,supportGrace-dt);
 bool distant=story!=null&&Vector3.SqrMagnitude(story.player.transform.position-transform.position)>activationDistance*activationDistance;
 if(sleepWhenDistant&&distant&&!body.IsSleeping()&&supportGrace>0&&body.linearVelocity.sqrMagnitude<distantRestSpeed*distantRestSpeed){distantRestAge+=dt;if(distantRestAge>=distantSleepDelay){body.linearVelocity=body.angularVelocity=Vector3.zero;body.Sleep();distantRestAge=0;}}else distantRestAge=0;
 cooldown=Mathf.Max(0,cooldown-dt);soundClock=Mathf.Max(0,soundClock-dt);
 if(recoveryBounds.size.sqrMagnitude>0&&!recoveryBounds.Contains(body.position)){ResetProp();return;}
 if(story!=null&&(!story.PowersShared||story.ControlsLocked||Vector3.SqrMagnitude(story.player.transform.position-transform.position)>activationDistance*activationDistance)){incoming?.Reset();return;}
 if(water.Droplets.Count==0){incoming?.Reset();return;}
 clock+=dt;if(clock<sampleInterval)return;float interval=Mathf.Min(.08f,clock);clock=0;SampleCount++;
 Vector3 a,b;float radius;
 if(shape is CapsuleCollider capsule){var c=WaterContactCapsule.From(capsule);a=c.Bottom;b=c.Top;radius=c.Radius;}
 else {var bounds=shape.bounds;a=b=bounds.center;radius=bounds.extents.magnitude*.65f;}
 var config=WaterImpactTuning.Resolve(impactTuning);
 if(incoming==null)incoming=new WaterImpactAccumulator(water.dropletBudget);
 var hit=incoming.Sample(water,a,b,radius,interval,config,impactResistance);
 if(hit.IncomingCount==0)return;
 float strength=config.Momentum(hit.Speed);
 float quantity=Mathf.Clamp01(hit.IncomingCount/(float)Mathf.Max(1,config.fullResponseQuantity));
 var impulse=hit.Velocity.normalized*Mathf.Lerp(weakImpulse,strongImpulse*config.environmentalImpactMultiplier,strength)*hit.Response*quantity;
 if(incoming.LaunchReady){impulse.y=Mathf.Max(impulse.y,body.mass*launchLift/Mathf.Sqrt(Mathf.Max(.25f,body.mass)));incoming.CommitLaunch();}
 // Unity applies queued force at the next physics step; cap the pending target velocity first.
 var next=body.linearVelocity+impulse/Mathf.Max(.01f,body.mass);
 // Retain meaningful lift when bounding a strong horizontal throw.
 next.y=Mathf.Clamp(next.y,-maximumSpeed,maximumSpeed);
 var horizontal=Vector3.ClampMagnitude(Vector3.ProjectOnPlane(next,Vector3.up),Mathf.Sqrt(Mathf.Max(0,maximumSpeed*maximumSpeed-next.y*next.y)));
 next=horizontal+Vector3.up*next.y;
 impulse=(next-body.linearVelocity)*body.mass;body.WakeUp();body.AddForceAtPosition(impulse,hit.Point,ForceMode.Impulse);
 LastImpactSpeed=hit.Speed;LastTier=config.Classify(hit.Speed);
 if(hit.FirstContact)ImpactCount++;
 if(cooldown<=0||hit.FirstContact){feedback?.Emit(WaterGameFeel.Impact.WaterPush,hit.Point,Mathf.Lerp(.12f,.65f,strength*hit.Response));cooldown=strikeInterval;}

 }
 void RememberSupport(Collision collision){for(int i=0;i<collision.contactCount;i++)if(collision.GetContact(i).normal.y>.55f){supportGrace=.25f;break;}}
 void OnCollisionStay(Collision collision){RememberSupport(collision);}
 void OnCollisionEnter(Collision collision){RememberSupport(collision);if(sounds==null||soundClock>0||collision.relativeVelocity.sqrMagnitude<1)return;soundClock=.2f;sounds.Play(wooden?WitheredSoundscape.Sound.Fracture:WitheredSoundscape.Sound.Stone,transform.position,Mathf.Clamp(collision.relativeVelocity.magnitude*.06f,.08f,.3f));}
 }
}
