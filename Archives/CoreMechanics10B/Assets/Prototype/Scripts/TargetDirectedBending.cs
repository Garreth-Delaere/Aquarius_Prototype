using UnityEngine;

namespace Aquarius.Prototype
{
    // Camera assistance only. Never sets a water target or changes water dynamics.
    [DefaultExecutionOrder(-10)]
    [DisallowMultipleComponent]
    public sealed class TargetDirectedBending : MonoBehaviour
    {
        public StreamManipulator bending;
        public FirstPersonLook look;
        [Header("Selection and bounded camera tracking")]
        [Range(.05f,1)] public float selectionTolerance=.45f;
        [Min(3)] public float engagementDistance=20;
        [Min(0)] public float releaseDistanceBuffer=3;
        [Min(.1f)] public float obstructionGrace=2;
        [Min(.1f)] public float cameraResponsiveness=5;
        [Range(20,180)] public float maximumCameraSpeed=85;
        public FireGhoul Target {get;private set;}
        public bool IsLocked=>enabled&&Target!=null;
        public Vector3 AimPoint=>targetCollider!=null?targetCollider.bounds.center:Target!=null?Target.transform.position+Vector3.up*1.1f:Vector3.zero;
        readonly RaycastHit[] selectionHits=new RaycastHit[64],obstructionHits=new RaycastHit[64];
        Collider targetCollider;FirstPersonMotor motor;int reset,lastValidatedFrame=-1;
        float obstructionAge;
        GUIStyle markerStyle;
        void Awake(){if(bending==null)bending=GetComponent<StreamManipulator>();if(look==null)look=GetComponent<FirstPersonLook>();motor=GetComponent<FirstPersonMotor>();reset=motor!=null?motor.ResetVersion:0;}
        void Update(){Validate(Time.unscaledDeltaTime);}
        public void Validate(float dt){
            // Native Update, look/input and guide share one bounded visibility check per frame.
            if(Application.isPlaying&&lastValidatedFrame==Time.frameCount)return;
            if(Application.isPlaying)lastValidatedFrame=Time.frameCount;
            if(motor==null)motor=GetComponent<FirstPersonMotor>();
            if(motor!=null&&reset!=motor.ResetVersion){reset=motor.ResetVersion;Clear();}
            if(!IsLocked){Target=null;targetCollider=null;return;}
            if(bending==null||bending.water==null||!bending.water.IsHeld||bending.ExternalInputBlocked||!Target.gameObject.activeInHierarchy||Target.Defeated||Vector3.Distance(bending.view.transform.position,AimPoint)>engagementDistance+releaseDistanceBuffer){Clear();return;}
            obstructionAge=ClearLine(AimPoint,Target.transform)?0:obstructionAge+Mathf.Max(0,dt);
            if(obstructionAge>obstructionGrace)Clear();
        }
        public bool ToggleTarget(){
            if(IsLocked){Clear();return false;}
            if(!enabled||bending==null||bending.ExternalInputBlocked||!bending.water.IsHeld)return false;
            var reticle=GetComponent<WaterAimReticle>();if(reticle!=null&&reticle.enabled){reticle.SampleAim();var candidate=reticle.TargetCandidate;if(candidate==null)return false;bending.EnsureManipulationOrientation();Target=candidate;targetCollider=reticle.AimCollider;obstructionAge=0;return true;}
            var ray=new Ray(bending.view.transform.position,bending.view.transform.forward);int count=Physics.SphereCastNonAlloc(ray,selectionTolerance,selectionHits,engagementDistance,~0,QueryTriggerInteraction.Ignore);float best=float.MaxValue;FireGhoul selected=null;Collider shape=null;
            for(int i=0;i<count;i++){var h=selectionHits[i];var g=h.collider.GetComponentInParent<FireGhoul>();if(g==null||g.Defeated||g.Arriving||!g.gameObject.activeInHierarchy||h.distance>=best)continue;
                if(!ClearLine(h.collider.bounds.center,g.transform))continue;best=h.distance;selected=g;shape=h.collider;
            }
            if(selected==null)return false;bending.EnsureManipulationOrientation();Target=selected;targetCollider=shape;obstructionAge=0;return true;
        }
        bool ClearLine(Vector3 point,Transform target){
            var from=bending.view.transform.position;var delta=point-from;if(delta.sqrMagnitude<.001f)return true;
            int n=Physics.RaycastNonAlloc(from,delta.normalized,obstructionHits,delta.magnitude,~0,QueryTriggerInteraction.Ignore);
            if(n==obstructionHits.Length)return false;
            for(int i=0;i<n;i++){var t=obstructionHits[i].collider.transform;if(t.IsChildOf(transform)||t.IsChildOf(bending.water.transform)||t.IsChildOf(target))continue;return false;}return true;
        }
        public void Clear(){if(Target!=null&&bending!=null)bending.RequestGuideAlignment();Target=null;targetCollider=null;obstructionAge=0;look?.ClearFocusInput();}
        void OnDisable(){Clear();}
        public void TrackCamera(float dt){if(IsLocked)look.TrackTargetPoint(AimPoint,dt,cameraResponsiveness,maximumCameraSpeed);}
        void OnGUI(){
            if(!IsLocked||bending.ExternalInputBlocked)return;var p=bending.view.WorldToScreenPoint(AimPoint);if(p.z<=0)return;float x=p.x,y=Screen.height-p.y;var previous=GUI.color;GUI.color=new Color(.3f,.9f,1,.9f);
            GUI.DrawTexture(new Rect(x-19,y-17,8,2),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x+11,y-17,8,2),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x-19,y+15,8,2),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(x+11,y+15,8,2),Texture2D.whiteTexture);
            if(markerStyle==null)markerStyle=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=13};GUI.Label(new Rect(x-35,y-38,70,20),"LOCK",markerStyle);GUI.color=previous;
        }
    }
}
