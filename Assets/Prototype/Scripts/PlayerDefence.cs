using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Aquarius.Prototype
{
    [DefaultExecutionOrder(-20)]
    public sealed class PlayerDefence : MonoBehaviour
    {
        public FirstPersonMotor player;
        public CombatSurvival survival;
        public Transform arms;
        public ShoveableRock tutorialRock;
        [Min(.1f)] public float shoveReach=1.9f,shoveSpeed=7.5f,shoveStagger=.65f,shoveCooldown=.64f;
        [Range(20,85)] public float shoveHalfAngle=55;
        [Header("Fast contact, slower recovery")]
        [Min(.02f)] public float shoveContactTime=.075f;
        [Min(.05f)] public float shoveRetractionTime=.27f;
        [Min(.1f)] public float dodgeDistance=2,dodgeDuration=.2f,dodgeCooldown=.66f;
        public int ShoveCount {get;private set;}
        public int ShoveContacts {get;private set;}
        public int DodgeCount {get;private set;}
        public bool IsDodging=>dodgeAge<dodgeDuration;
        public bool ShoveContactPending=>!contactApplied&&swingAge<10;
        public Vector3 CameraOffset {get;private set;}
        public bool CanShove=>survival!=null&&!survival.story.ControlsLocked&&!survival.IsDead&&!player.ExternalInputBlocked;
        public bool Available=>CanShove&&survival.story.PowersShared;
        readonly Collider[] hits=new Collider[64];
        readonly HashSet<FireGhoul> touched=new HashSet<FireGhoul>();
        readonly HashSet<ShoveableRock> touchedRocks=new HashSet<ShoveableRock>();
        public Key ShoveKey=>GetComponent<StreamManipulator>()!=null&&GetComponent<StreamManipulator>().TargetControlActive?Key.E:Key.F;
        float shoveClock,dodgeClock,dodgeAge=100,swingAge=100;
        bool contactApplied=true;
        Vector3 dodgeDirection;int reset;
        void Awake(){if(player==null)player=GetComponent<FirstPersonMotor>();if(survival==null)survival=GetComponent<CombatSurvival>();reset=player.ResetVersion;}
        void Update(){Simulate(Time.deltaTime);if(Application.isFocused&&Cursor.lockState==CursorLockMode.Locked&&Keyboard.current!=null&&Keyboard.current[ShoveKey].wasPressedThisFrame)ProcessShovePress();}
        // E belongs to an environmental action first. The same edge cannot also shove.
        public bool ProcessShovePress(){
            if(ShoveKey==Key.E&&survival!=null&&survival.story!=null){var story=survival.story;if(story.ProcessInteractionInput(true)||story.InteractionPressConsumed||story.HasInteractionTarget||story.ControlsLocked)return false;}
            return TryShove();
        }
        public void Simulate(float dt)
        {
            if(player==null)return;dt=Mathf.Max(0,dt);
            if(reset!=player.ResetVersion){reset=player.ResetVersion;shoveClock=dodgeClock=0;ShoveCount=DodgeCount=ShoveContacts=0;CancelDodge();swingAge=100;contactApplied=true;}
            shoveClock=Mathf.Max(0,shoveClock-dt);dodgeClock=Mathf.Max(0,dodgeClock-dt);swingAge+=dt;
            if(!Available)CancelDodge();
            if(!CanShove){contactApplied=true;swingAge=100;}
            if(!contactApplied&&swingAge>=shoveContactTime){contactApplied=true;ApplyShoveContact();}
            float reach=swingAge<=shoveContactTime?Mathf.SmoothStep(0,1,swingAge/Mathf.Max(.02f,shoveContactTime)):
                1-Mathf.SmoothStep(0,1,(swingAge-shoveContactTime)/Mathf.Max(.05f,shoveRetractionTime));
            CameraOffset=Vector3.back*(reach*.018f)+(IsDodging?transform.InverseTransformDirection(dodgeDirection)*Mathf.Sin(Mathf.Clamp01(dodgeAge/dodgeDuration)*Mathf.PI)*.035f:Vector3.zero);
            if(arms!=null){arms.gameObject.SetActive(swingAge<shoveContactTime+shoveRetractionTime);arms.localPosition=new Vector3(0,-.55f+reach*.22f,.3f+reach*.36f);}
        }
        public bool TryShove(){if(!CanShove||shoveClock>0||player.IsClimbing)return false;shoveClock=shoveCooldown;ShoveCount++;swingAge=0;contactApplied=false;Simulate(0);return true;}
        void ApplyShoveContact()
        {
            int contacts=ShoveContacts;touched.Clear();touchedRocks.Clear();
            var origin=transform.position+Vector3.up*.9f;int count=Physics.OverlapSphereNonAlloc(origin,shoveReach,hits,~0,QueryTriggerInteraction.Ignore);
            for(int i=0;i<count;i++){
                var g=hits[i].GetComponentInParent<FireGhoul>();var rock=hits[i].GetComponentInParent<ShoveableRock>();
                if(g==null&&rock==null)continue;if(g!=null&&(g.Defeated||g.Arriving||!touched.Add(g)))continue;if(rock!=null&&!touchedRocks.Add(rock))continue;
                var target=hits[i].bounds.ClosestPoint(origin);var delta=Vector3.ProjectOnPlane((g!=null?g.transform.position:rock.transform.position)-transform.position,Vector3.up);
                if(delta.sqrMagnitude<.01f||Vector3.Dot(transform.forward,delta.normalized)<Mathf.Cos(shoveHalfAngle*Mathf.Deg2Rad))continue;
                if(Physics.Linecast(origin,target,out var obstruction,~0,QueryTriggerInteraction.Ignore)&&!obstruction.collider.transform.IsChildOf((g!=null?g.transform:rock.transform)))continue;
                if(g!=null)g.ReceiveShove(delta.normalized*shoveSpeed,shoveStagger);else rock.ReceiveShove(shoveSpeed);
                ShoveContacts++;
            }
            GetComponent<WaterGameFeel>()?.Emit(WaterGameFeel.Impact.Shove,origin,ShoveContacts>contacts?.6f:.15f);
        }
        // Forward wins diagonals: Shift+W+A/D+Space stays a normal sprint jump.
        // A failed/cooling-down lateral dodge consumes this press, never turning into a jump.
        public bool ConsumeDodgeJump(Vector2 input,bool shift)
        {if(!Available||!shift||input.y>.1f||input.sqrMagnitude<.1f)return false;TryDodge(input);return true;}
        public bool TryDodge(Vector2 input)
        {
            if(input.y>.1f||!Available||dodgeClock>0||IsDodging||player.IsClimbing||!player.IsGroundedForPresentation)return false;
            input.y=Mathf.Min(0,input.y);if(input.sqrMagnitude<.1f)return false;
            dodgeDirection=transform.TransformDirection(new Vector3(input.normalized.x,0,input.normalized.y));dodgeAge=0;dodgeClock=dodgeCooldown;DodgeCount++;
            GetComponent<WaterGameFeel>()?.Emit(WaterGameFeel.Impact.Dodge,transform.position,.3f);return true;
        }
        public bool DodgeVelocityForStep(float dt,out Vector3 velocity)
        {
            velocity=Vector3.zero;if(!IsDodging||dt<=0)return false;if(!Available){CancelDodge();return false;}
            float a=Mathf.Clamp01(dodgeAge/dodgeDuration);dodgeAge=Mathf.Min(dodgeDuration,dodgeAge+dt);float b=Mathf.Clamp01(dodgeAge/dodgeDuration);
            velocity=dodgeDirection*(Mathf.SmoothStep(0,1,b)-Mathf.SmoothStep(0,1,a))*dodgeDistance/dt;return true;
        }
        public void CancelDodge(){dodgeAge=dodgeDuration;CameraOffset=Vector3.zero;}
    }
}

