using UnityEngine;
namespace Aquarius.Prototype
{
    // One non-colliding spirit, guided by authored points. Driven by the narrative owner.
    public sealed class WaterSpiritCompanion : MonoBehaviour
    {
        public Transform spirit;
        public FirstPersonMotor player;
        public Camera view;
        public Transform[] guidePoints;
        [Min(.2f)] public float travelSpeed=4.5f;
        [Min(.5f)] public float advanceRadius=3.5f;
        public Vector3 followOffset=new Vector3(.9f,-.15f,2.2f);
        [Min(4)] public float recoveryDistance=12;
        [Min(.1f)] public float obstructionRecoveryDelay=2;
        [Min(.05f)] public float collisionCheckInterval=.12f;
        [Range(0,.2f)] public float hoverAmplitude=.045f;
        [Min(0)] public float hoverSpeed=2.7f;
        [Header("Traversal lead and wait")]
        [Range(.2f,1f)] public float leadArrivalRadius=.45f;
        [Range(.3f,1.5f)] public float leadDepartureLift=1f;
        public Transform LeadDestination { get; private set; }
        public bool IsLeading=>LeadDestination!=null;
        public bool WaitingAtDestination { get; private set; }
        Transform leadDeparture;bool reachingDeparture;
        public void LeadTo(Transform destination,Transform departure)
        {
            if(destination==null){CancelLead();return;}
            if(LeadDestination==destination)return;
            LeadDestination=destination;leadDeparture=departure;reachingDeparture=departure!=null;
            WaitingAtDestination=false;IsGuiding=false;attentionPoint=null;queryClock=blockedClock=0;
        }
        public void CancelLead()
        {LeadDestination=null;leadDeparture=null;reachingDeparture=WaitingAtDestination=false;queryClock=0;}
        public bool IsActive { get; private set; }
        public bool IsGuiding { get; private set; }
        public int GuideIndex { get; private set; }
        public int RecoveryCount { get; private set; }
        public int CollisionQueries { get; private set; }
        readonly RaycastHit[] hits=new RaycastHit[16];
        readonly Collider[] overlaps=new Collider[16];
        Vector3 basePosition,safeTarget;
        Transform attentionPoint;
        public Transform FacingTarget {get;set;}
        public void FocusOn(Transform point){if(IsLeading||attentionPoint==point)return;attentionPoint=point;queryClock=0;}
        public void ClearFocus(){attentionPoint=null;}
        float clock,queryClock,blockedClock;

        public void BeginGuidance()
        {
            if(spirit==null||player==null||view==null)return;
            IsActive=IsGuiding=true;GuideIndex=0;clock=queryClock=blockedClock=0;
            basePosition=safeTarget=spirit.position;
        }
        public void FollowPlayer(){IsGuiding=false;queryClock=0;}
        public void ResetCompanion()
        {
            CancelLead();attentionPoint=null;FacingTarget=null;IsActive=IsGuiding=false;GuideIndex=RecoveryCount=CollisionQueries=0;
            clock=queryClock=blockedClock=0;
        }
        public void Advance(float dt,bool holdPosition)
        {
            if(!IsActive||!isActiveAndEnabled||spirit==null||player==null||view==null||dt<=0)return;
            clock+=dt;
            if(!holdPosition)
            {
                Vector3 follow=view.transform.TransformPoint(followOffset);
                follow.y=Mathf.Max(follow.y,player.transform.position.y+1.1f);
                Vector3 desired=attentionPoint!=null&&Vector3.Distance(player.transform.position,attentionPoint.position)<recoveryDistance?attentionPoint.position:follow;
                if(IsLeading)
                {
                    Vector3 departure=leadDeparture!=null?leadDeparture.position+Vector3.up*leadDepartureLift:basePosition;
                    if(reachingDeparture&&Vector3.Distance(basePosition,departure)<=leadArrivalRadius)reachingDeparture=false;
                    desired=reachingDeparture?departure:LeadDestination.position;
                }
                else if(IsGuiding&&guidePoints!=null&&guidePoints.Length>0)
                {
                    while(GuideIndex<guidePoints.Length-1&&guidePoints[GuideIndex]!=null&&
                          Vector3.Distance(player.transform.position,guidePoints[GuideIndex].position)<advanceRadius)GuideIndex++;
                    var point=guidePoints[Mathf.Clamp(GuideIndex,0,guidePoints.Length-1)];
                    if(point!=null&&Vector3.Distance(player.transform.position,point.position)<recoveryDistance)desired=point.position;
                }
                queryClock-=dt;
                if(queryClock<=0)
                {
                    queryClock=Mathf.Max(.05f,collisionCheckInterval);
                    // Crossing destinations can legitimately be farther away than the normal follow leash.
                    bool separated=Vector3.Distance(basePosition,player.transform.position)>(IsLeading?recoveryDistance*2.5f:recoveryDistance);
                    if((separated||blockedClock>=obstructionRecoveryDelay)&&TryRecovery(ref follow))
                    {basePosition=safeTarget=follow;RecoveryCount++;blockedClock=0;}
                    safeTarget=SafeTravelTarget(basePosition,desired);
                    if(Vector3.Distance(safeTarget,basePosition)<.06f&&Vector3.Distance(desired,basePosition)>.4f)blockedClock+=queryClock;
                    else blockedClock=0;
                }
                basePosition=Vector3.MoveTowards(basePosition,safeTarget,Mathf.Max(.2f,travelSpeed)*dt);
            }
            WaitingAtDestination=IsLeading&&!reachingDeparture&&Vector3.Distance(basePosition,LeadDestination.position)<=leadArrivalRadius;
            spirit.position=basePosition+Vector3.up*(Mathf.Sin(clock*hoverSpeed)*hoverAmplitude);
            Vector3 toward=(FacingTarget!=null?FacingTarget.position:player.transform.position)-spirit.position;toward.y=0;
            if(toward.sqrMagnitude>.01f)spirit.rotation=Quaternion.Slerp(spirit.rotation,Quaternion.LookRotation(-toward),1-Mathf.Exp(-5*dt));
        }
        bool Own(Collider collider)=>collider!=null&&collider.transform.IsChildOf(player.transform);
        Vector3 SafeTravelTarget(Vector3 from,Vector3 desired)
        {
            Vector3 delta=desired-from;float length=delta.magnitude;if(length<.001f)return desired;
            CollisionQueries++;int count=Physics.SphereCastNonAlloc(from,.27f,delta/length,hits,length,~0,QueryTriggerInteraction.Ignore);
            if(count==hits.Length)return from;
            float nearest=length;
            for(int i=0;i<count;i++)if(hits[i].collider!=null&&!Own(hits[i].collider))nearest=Mathf.Min(nearest,Mathf.Max(0,hits[i].distance-.08f));
            return from+delta/length*nearest;
        }
        bool TryRecovery(ref Vector3 candidate)
        {
            Vector3 from=view.transform.position;
            candidate=SafeTravelTarget(from,candidate);
            CollisionQueries++;int count=Physics.OverlapSphereNonAlloc(candidate,.3f,overlaps,~0,QueryTriggerInteraction.Ignore);
            if(count==overlaps.Length)return false;
            for(int i=0;i<count;i++)if(overlaps[i]!=null&&!Own(overlaps[i]))return false;
            // A recovery must be visible and separated from the camera, never inside a wall.
            if(Vector3.Distance(from,candidate)<.6f)return false;
            safeTarget=candidate;
            return true;
        }
    }
}
