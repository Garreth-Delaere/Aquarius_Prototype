using UnityEngine;

namespace Aquarius.Prototype
{
    // Optional09B input guide, not another simulation. Release/disable restores09A.
    [DisallowMultipleComponent]
    public sealed class HorizontalWaterControl : MonoBehaviour
    {
        public StreamManipulator bending;
        [Header("Horizontal guide — metres per mouse pixel")]
        [Range(.001f,.03f)] public float horizontalSensitivity=.006f;
        [Range(.002f,.04f)] public float forwardSensitivity=.012f;
        [Min(1)] public float forwardAcceleration=35;
        [Min(1)] public float maximumForwardSpeed=12;
        [Header("World Y — offsets from player height")]
        [Min(.05f)] public float verticalScrollSensitivity=.9f;
        public float minimumHeight=-4,maximumHeight=15;
        [Header("Adaptive pitch — guide within a comfortable screen region")]
        [Range(.1f,.4f)] public float comfortableHalfHeight=.22f;
        [Range(.2f,6)] public float trackingDeadZone=2;
        [Min(.1f)] public float verticalTrackingResponsiveness=3;
        [Range(2,60)] public float maximumPitchSpeed=20;
        [Range(20,80)] public float maximumAutomaticPitch=60;
        [Min(.5f)] public float minimumTrackingDistance=1.4f;
        public bool Active=>enabled&&bending!=null&&bending.TargetControlActive&&bending.water!=null&&bending.water.IsHeld&&!bending.CompleteFreezeActive&&!bending.ExternalInputBlocked;
        public float Depth {get;private set;}
        public float ForwardVelocity=>depthVelocity;
        public float ForwardDrive {get;private set;}
        public float MotionStrength {get;private set;}
        public int HeightAdjustments {get;private set;}
        public Vector3 GuidePosition {get{EnsureGuide();return guidePosition;}}
        float wantedDepth,depthVelocity,lateral,height;
        bool ready,pitchTracking;int acquisition,reset;
        Vector3 guidePosition;
        FirstPersonMotor motor;TargetDirectedBending combat;
        void Awake(){if(bending==null)bending=GetComponent<StreamManipulator>();motor=GetComponent<FirstPersonMotor>();combat=GetComponent<TargetDirectedBending>();}
        void Update(){if(bending==null||bending.water==null||!bending.water.IsHeld)ResetGuide();}
        public void CaptureFreezeGuide(){EnsureGuide();if(ready)guidePosition=bending.water.SmoothedTarget;}
        public void ResetGuide(){ready=pitchTracking=false;depthVelocity=ForwardDrive=MotionStrength=0;}
        void OnDisable(){ResetGuide();}
        Vector3 Forward{
            get{var f=Vector3.ProjectOnPlane(bending.view.transform.forward,Vector3.up);if(f.sqrMagnitude<.0001f)f=Vector3.ProjectOnPlane(transform.forward,Vector3.up);return f.normalized;}
        }
        void EnsureGuide(){
            if(bending==null)bending=GetComponent<StreamManipulator>();if(bending==null||bending.water==null||!bending.water.IsHeld)return;
            if(motor==null)motor=GetComponent<FirstPersonMotor>();int version=motor!=null?motor.ResetVersion:0;
            if(ready&&acquisition==bending.AcquisitionCount&&reset==version)return;
            var origin=bending.view.transform.position;var point=bending.water.SmoothedTarget;var forward=Forward;var right=Vector3.Cross(Vector3.up,forward);
            Depth=Mathf.Clamp(Vector3.Dot(point-origin,forward),bending.MinimumHoldDistance,Mathf.Max(bending.MinimumHoldDistance,bending.maximumManipulationDistance));wantedDepth=Depth;
            lateral=Vector3.Dot(point-origin,right);height=point.y;guidePosition=point;depthVelocity=ForwardDrive=MotionStrength=0;pitchTracking=false;ready=true;acquisition=bending.AcquisitionCount;reset=version;
        }
        public void Process(Vector2 raw,float wheel,float dt){
            if(!Active||dt<=0)return;EnsureGuide();dt=Mathf.Min(.1f,dt);
            float dx=Mathf.Clamp(raw.x,-2500*dt,2500*dt),dy=Mathf.Clamp(raw.y,-2500*dt,2500*dt);
            // Do not make a deliberate reversal unwind a long queued depth request.
            // Brake guide velocity; positions and the fluid's own inertia are untouched.
            if(Mathf.Abs(dy)/Mathf.Max(.001f,dt)>80&&dy*(wantedDepth-Depth)<0){wantedDepth=Depth;depthVelocity*=Mathf.Exp(-2*Mathf.Sqrt(forwardAcceleration)*dt);}
            wantedDepth=Mathf.Clamp(wantedDepth+dy*forwardSensitivity,bending.MinimumHoldDistance,Mathf.Max(bending.MinimumHoldDistance,bending.maximumManipulationDistance));
            float damping=2*Mathf.Sqrt(Mathf.Max(1,forwardAcceleration)),remaining=dt;
            while(remaining>.000001f){float step=Mathf.Min(1f/120,remaining);depthVelocity=Mathf.Clamp(depthVelocity+((wantedDepth-Depth)*forwardAcceleration-depthVelocity*damping)*step,-maximumForwardSpeed,maximumForwardSpeed);Depth=Mathf.Clamp(Depth+depthVelocity*step,bending.MinimumHoldDistance,Mathf.Max(bending.MinimumHoldDistance,bending.maximumManipulationDistance));remaining-=step;}
            bending.SetHoldDistance(Depth);
            lateral=Mathf.Clamp(lateral+dx*horizontalSensitivity,-Depth*.75f,Depth*.75f);
            if(Mathf.Abs(wheel)>.001f){height=Mathf.Clamp(height+wheel*verticalScrollSensitivity,transform.position.y+minimumHeight,transform.position.y+Mathf.Max(minimumHeight,maximumHeight));HeightAdjustments++;}
            var forward=Forward;guidePosition=bending.view.transform.position+forward*Depth+Vector3.Cross(Vector3.up,forward)*lateral;guidePosition.y=height;
            ForwardDrive=Mathf.Clamp(dy/Mathf.Max(.001f,dt)/1500,-1,1);
            MotionStrength=Mathf.Clamp01(Mathf.Max(new Vector2(dx,dy).magnitude/Mathf.Max(.001f,dt)/bending.fastSwipePixelsPerSecond,Mathf.Abs(depthVelocity)/Mathf.Max(1,maximumForwardSpeed)));
        }
        public float PitchStep(float currentPitch,float dt){
            if(!Active||dt<=0)return 0;if(combat==null)combat=GetComponent<TargetDirectedBending>();if(combat!=null&&combat.IsLocked)return 0;EnsureGuide();
            var delta=guidePosition-bending.view.transform.position;float flat=Vector3.ProjectOnPlane(delta,Vector3.up).magnitude;if(flat<minimumTrackingDistance){pitchTracking=false;return 0;}
            float desired=-Mathf.Atan2(delta.y,flat)*Mathf.Rad2Deg,error=Mathf.DeltaAngle(currentPitch,desired);
            float window=Mathf.Atan(Mathf.Tan(bending.view.fieldOfView*Mathf.Deg2Rad*.5f)*(2*comfortableHalfHeight))*Mathf.Rad2Deg;
            if(!pitchTracking){if(Mathf.Abs(error)<=window+trackingDeadZone)return 0;pitchTracking=true;}
            if(Mathf.Abs(error)<=window+trackingDeadZone*.3f){pitchTracking=false;return 0;}
            float correction=error-Mathf.Sign(error)*window;
            if(Mathf.Abs(correction)<trackingDeadZone*.3f){pitchTracking=false;return 0;}
            if((currentPitch>=maximumAutomaticPitch&&correction>0)||(currentPitch<=-maximumAutomaticPitch&&correction<0))return 0;
            float target=Mathf.Clamp(currentPitch+correction,-maximumAutomaticPitch,maximumAutomaticPitch);
            return Mathf.Clamp((target-currentPitch)*(1-Mathf.Exp(-verticalTrackingResponsiveness*Mathf.Min(dt,.1f))),-maximumPitchSpeed*Mathf.Min(dt,.1f),maximumPitchSpeed*Mathf.Min(dt,.1f));
        }
    }
}
