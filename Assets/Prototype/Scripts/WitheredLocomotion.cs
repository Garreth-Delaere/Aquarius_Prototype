using UnityEngine;
namespace Aquarius.Prototype {
 // Extends the existing controller. No additional attacks, pathfinding or per-frame ground casts.
 public sealed class WitheredLocomotion : MonoBehaviour {
 public FireGhoul enemy;
 [Header("Reversible pursuit personality")]
 public bool expressiveMovement=true,allowDescent=true;
 [Min(1)] public int personalitySeed=1;
 [Range(1,1.4f)] public float pursuitMultiplier=1.16f;
 [Range(0,.35f)] public float speedVariation=.16f;
 [Range(0,12)] public float lateralDegrees=5;
 [Min(.1f)] public float acceleration=8,deceleration=11;
 [Header("Telegraphed movement lunge; existing melee attack still applies")]
 [Min(.15f)] public float lungeAnticipation=.32f,lungeDuration=.36f,lungeRecovery=.35f;
 [Min(2)] public float lungeInterval=6.5f;
 [Range(1,2.5f)] public float lungeMultiplier=1.8f;
 [Header("Validated downward escapes")]
 [Range(3,20)] public float maximumDrop=14;
 [Range(2,7)] public float maximumForwardDrop=5.5f;
 [Min(.2f)] public float descentProbeInterval=.45f;
 [Range(1,8)] public int descentCandidatesPerProbe=4;
 public float StrideMultiplier=>Mathf.Clamp(currentVelocity.magnitude/Mathf.Max(.3f,enemy.speed),.35f,1.8f);
 public int DescentCount {get;private set;}
 public int LungeCount {get;private set;}
 public float AnticipationPose=>lungeStage==1?Mathf.Clamp01(1-phaseClock/Mathf.Max(.15f,lungeAnticipation)):0;
 public float LungePose=>lungeStage==2?Mathf.Sin(Mathf.PI*Mathf.Clamp01(1-phaseClock/Mathf.Max(.1f,lungeDuration))):0;
 public float StumblePose=>expressiveMovement?Mathf.Pow(Mathf.Max(0,Mathf.Sin(age*1.13f+Seed*17)),18):0;
 public float VoicePitch=>Mathf.Lerp(.94f,1.06f,Seed);
 float Seed=>(personalitySeed*0.61803398875f)%1;
 int probeCursor;
 float age,probeClock,lungeClock,phaseClock;int lungeStage;Vector3 currentVelocity;
 CharacterController body;
 readonly RaycastHit[] hits=new RaycastHit[24];readonly Collider[] overlaps=new Collider[24];
 static readonly float[] directions={0,25,-25,50,-50};
 public void ResetMotion(){body=GetComponent<CharacterController>();age=Seed*9;probeClock=0;probeCursor=0;lungeClock=lungeInterval*(.55f+Seed*.5f);lungeStage=0;phaseClock=0;currentVelocity=Vector3.zero;LungeCount=DescentCount=0;}
 public Vector3 Direction(Vector3 forward){if(!expressiveMovement||enemy.Repositioning)return forward;return Quaternion.Euler(0,Mathf.Sin(age*2.7f+Seed*9)*lateralDegrees,0)*forward;}
 public Vector3 Velocity(Vector3 desired,float visibility,float dt){
 age+=dt;probeClock=Mathf.Max(0,probeClock-dt);
 bool eligible=enemy.Active&&!enemy.IsRecoveringFromFall&&!enemy.IsFrozen&&!enemy.AttackAnticipating&&desired.sqrMagnitude>.01f;
 if(!expressiveMovement){currentVelocity=desired*visibility;return currentVelocity;}
 if(!eligible){lungeStage=0;phaseClock=0;currentVelocity=Vector3.zero;return currentVelocity;}
 lungeClock-=dt;phaseClock-=dt;
 if(lungeStage>0&&phaseClock<=0){lungeStage++;if(lungeStage==2){phaseClock=lungeDuration;LungeCount++; /* Movement takeoff is silent; preparation remains. */}else if(lungeStage==3)phaseClock=lungeRecovery;else{lungeStage=0;lungeClock=lungeInterval*(.85f+Seed*.3f);}}
 float distance=Vector3.Distance(enemy.player.transform.position,transform.position);
 if(lungeStage==0&&lungeClock<=0&&distance>2.8f&&distance<7&&!enemy.Repositioning){lungeStage=1;phaseClock=lungeAnticipation;enemy.appearance?.PlayDamage(WitheredSoundscape.Sound.Tension,.3f);}
 float uneven=1+Mathf.Sin(age*3.1f+Seed*11)*speedVariation+Mathf.Sin(age*7.7f)*speedVariation*.3f;
 float burst=lungeStage==1?0:lungeStage==2?lungeMultiplier:lungeStage==3?.6f:1-StumblePose*.33f;
 var target=desired*(pursuitMultiplier*Mathf.Lerp(.94f,1.06f,Seed)*uneven*burst*visibility);
 currentVelocity=Vector3.MoveTowards(currentVelocity,target,(target.sqrMagnitude<currentVelocity.sqrMagnitude?deceleration:acceleration)*dt);return currentVelocity;
 }
 public bool TryDescend(Vector3 goal){
 if(!allowDescent||probeClock>0||enemy.IsFrozen||enemy.IsRecoveringFromFall||enemy.AttackAnticipating||Vector3.ProjectOnPlane(enemy.KnockbackVelocity,Vector3.up).sqrMagnitude>1||!enemy.Active||goal.y>transform.position.y-1.6f)return false;
 probeClock=Mathf.Max(.2f,descentProbeInterval);if(body==null)body=GetComponent<CharacterController>();if(!body.isGrounded)return false;
 var forward=Vector3.ProjectOnPlane(goal-transform.position,Vector3.up).normalized;if(forward.sqrMagnitude<.1f)return false;
 int arcAttempts=0;
 for(int candidate=0;candidate<Mathf.Clamp(descentCandidatesPerProbe,1,8);candidate++){
 int index=probeCursor++%(directions.Length*4);var direction=Quaternion.Euler(0,directions[index/4],0)*forward;float reach=1.8f+(index%4)*1.2f;if(reach>maximumForwardDrop)continue;
 var p=transform.position+direction*reach;int n=Physics.RaycastNonAlloc(p+Vector3.up*.5f,Vector3.down,hits,maximumDrop+1,~0,QueryTriggerInteraction.Ignore);if(n==hits.Length)continue;
 float nearest=float.MaxValue;RaycastHit landing=default;
 for(int i=0;i<n;i++){var h=hits[i];if(Actor(h.collider)||h.distance>=nearest)continue;nearest=h.distance;landing=h;}
 if(nearest==float.MaxValue||landing.normal.y<.72f)continue;float drop=transform.position.y-landing.point.y;
 if(drop<1.6f||drop>maximumDrop||landing.point.y<goal.y-3.5f)continue;
 var end=landing.point+Vector3.up*.06f;var e=enemy.encounter;
 if(e!=null&&(!e.playableArea.Contains(end)||e.atmosphere!=null&&e.atmosphere.Contains(end)||e.fountain!=null&&e.fountain.Contains(end)))continue;
 var crest=transform.position+direction*1.05f+Vector3.up*.35f;
 if(!ClearLanding(end))continue;if(++arcAttempts>2)break;if(!ClearArc(transform.position,crest,end))continue;
 int count=DescentCount;enemy.BeginDescent(transform.position,crest,end,Mathf.Clamp(Mathf.Sqrt(2*drop/Mathf.Max(1,enemy.gravity))+.35f,.7f,1.8f));DescentCount=count+1;return true;
 }return false;
 }
 static bool Actor(Collider c)=>c.GetComponentInParent<FireGhoul>()!=null||c.GetComponentInParent<FirstPersonMotor>()!=null;
 bool ClearLanding(Vector3 feet){var centre=feet+body.center+Vector3.up*.1f;float half=body.height*.5f-body.radius;int n=Physics.OverlapCapsuleNonAlloc(centre-Vector3.up*half,centre+Vector3.up*half,body.radius-.03f,overlaps,~0,QueryTriggerInteraction.Ignore);if(n==overlaps.Length)return false;for(int i=0;i<n;i++)if(!overlaps[i].transform.IsChildOf(transform))return false;return true;}
 bool ClearArc(Vector3 start,Vector3 crest,Vector3 end){var previous=start;float half=body.height*.5f-body.radius;
 for(int k=1;k<=10;k++){float t=k/10f;var next=t<.22f?Vector3.Lerp(start,crest,t/.22f):Vector3.Lerp(crest,end,Mathf.Pow((t-.22f)/.78f,2));var delta=next-previous;var centre=previous+body.center+Vector3.up*.1f;
 int n=Physics.CapsuleCastNonAlloc(centre-Vector3.up*half,centre+Vector3.up*half,body.radius-.04f,delta.normalized,hits,delta.magnitude,~0,QueryTriggerInteraction.Ignore);if(n==hits.Length)return false;
 for(int i=0;i<n;i++)if(!hits[i].transform.IsChildOf(transform))return false;previous=next;
 }return true;}
 }
}
