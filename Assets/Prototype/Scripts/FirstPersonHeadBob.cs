using UnityEngine;

namespace Aquarius.Prototype
{
    // Presentation only: no capsule movement, look rotation, input changes or collision queries.
    [DefaultExecutionOrder(480)]
    [RequireComponent(typeof(FirstPersonMotor))]
    public sealed class FirstPersonHeadBob : MonoBehaviour
    {
        public Transform cameraTransform;
        public Vector3 NarrativeCameraOffset { get; set; }
        public Vector3 CombatCameraOffset { get; set; }
        public bool enableHeadBob = true;
        [Header("Amplitude in metres")]
        [Min(0)] public float verticalAmplitude = .018f;
        [Min(0)] public float lateralAmplitude = .008f;
        [Header("Cycles per second")]
        [Min(.1f)] public float walkingFrequency = 1.8f;
        [Min(.1f)] public float sprintingFrequency = 2.6f;
        [Min(1f)] public float sprintAmplitudeMultiplier = 1.3f;
        [Header("Blending")]
        [Min(.1f)] public float blendSpeed = 12;
        [Min(0)] public float minimumMovementSpeed = .1f;
        [Range(0,1)] public float bendingAmplitudeMultiplier = .25f;
        [Tooltip("Presentation-only grace over short downhill contact gaps; jumps cancel it immediately.")]
        [Range(0,.25f)] public float slopeContactGrace=.16f;
        [Header("Shared camera translation limit")]
        [Min(.01f)] public float maximumCameraOffset = .18f;
        [Header("Coordinated field of view")]
        public bool enableSprintFov=true,enableFallingFov=true;
        [Range(0,15)] public float sprintFovIncrease=7;
        [Range(0,25)] public float fallingFovIncrease=16;
        [Range(0,30)] public float maximumFovIncrease=20;
        [Min(0)] public float fallingFovStartSpeed=8,fallingFovFullSpeed=25;
        [Min(.1f)] public float fovBlendSpeed=7,landingFovReturnSpeed=26;
        [Min(0)] public float landingFovPriorityDuration=.16f;
        public float NormalFov { get; private set; }
        public float FovOffset { get; private set; }
        [Header("Ctrl precision FOV — shares this camera writer")]
        [Range(0,15)] public float bendingFovIncrease=10;
        [Min(.1f)] public float bendingFovBlendSpeed=8;
        FirstPersonLook focusLook;
        WaterGameFeel waterImpact;PlayerDefence defence;
        Camera viewCamera;PlayerFallDamage landing;int lastLanding;float landingPriority;
        [Header("Crouch eye height (independent of impact)")]
        [Min(.1f)] public float crouchCameraBlendSpeed=12;
        [Min(.05f)] public float minimumCameraHeight=.22f;
        float crouchCameraOffset;
        public Vector3 CurrentOffset { get; private set; }
        public Vector3 CombinedOffset { get; private set; }

        FirstPersonMotor motor;
        CharacterController capsule;
        PlayerLedgeClimb climb;
        StreamManipulator bending;
        PlayerFallPresentation fallPresentation;
        Vector3 basePosition, lastPosition;
        float phase;
        float contactGrace;int lastJumpCount;
        public int StepCount { get; private set; }
        int resetVersion;
        bool initialized;

        void Awake() { Initialize(); }
        public void Initialize()
        {
            if (initialized) return;
            focusLook=GetComponent<FirstPersonLook>();defence=GetComponent<PlayerDefence>();motor = GetComponent<FirstPersonMotor>(); capsule = GetComponent<CharacterController>();
            climb = GetComponent<PlayerLedgeClimb>(); bending = GetComponent<StreamManipulator>();
            fallPresentation = GetComponent<PlayerFallPresentation>();
            if (cameraTransform == null && bending != null && bending.view != null) cameraTransform = bending.view.transform;
            if (cameraTransform == null || !cameraTransform.IsChildOf(transform)) return;
            viewCamera=cameraTransform.GetComponent<Camera>();waterImpact=GetComponent<WaterGameFeel>();NormalFov=viewCamera!=null?viewCamera.fieldOfView:60;
            landing=GetComponent<PlayerFallDamage>();lastLanding=landing!=null?landing.LandingCount:0;
            basePosition = cameraTransform.localPosition; lastPosition = transform.position;
            resetVersion = motor.ResetVersion;lastJumpCount=motor.JumpCount;initialized = true;
        }
        void LateUpdate() { Simulate(Time.deltaTime, Cursor.lockState == CursorLockMode.Locked && Application.isFocused); }
        // Deterministic presentation step, also used by the editor validation.
        public void Simulate(float dt, bool captured)
        {
            Initialize(); if (!initialized || dt <= 0) return;
            Vector3 displacement = transform.position - lastPosition; lastPosition = transform.position;
            if (resetVersion != motor.ResetVersion || displacement.sqrMagnitude > 16)
            {
                resetVersion = motor.ResetVersion; Restore(); return;
            }
            float speed = Vector3.ProjectOnPlane(displacement, Vector3.up).magnitude / dt;
            if(lastJumpCount!=motor.JumpCount||motor.IsClimbing||motor.DownwardSpeed>8)contactGrace=0;
            else if(motor.IsGroundedForPresentation)contactGrace=slopeContactGrace;
            else contactGrace=Mathf.Max(0,contactGrace-dt);
            lastJumpCount=motor.JumpCount;
            bool moving = enableHeadBob && captured && (motor.IsGroundedForPresentation||contactGrace>0) &&
                (climb == null || !climb.IsClimbing) && speed > minimumMovementSpeed;
            Vector3 target = Vector3.zero;
            if (moving)
            {
                float sprintBlend = Mathf.InverseLerp(motor.walkingSpeed, Mathf.Max(motor.walkingSpeed+.1f,motor.sprintSpeed), speed);
                float next=phase+dt*Mathf.Lerp(walkingFrequency,sprintingFrequency,sprintBlend)*Mathf.PI*2;
                StepCount+=Mathf.FloorToInt(next/(Mathf.PI*2))-Mathf.FloorToInt(phase/(Mathf.PI*2));
                phase=Mathf.Repeat(next,Mathf.PI*4);
                float weight = Mathf.Clamp01(speed / Mathf.Max(.1f,motor.walkingSpeed));
                weight *= Mathf.Lerp(1f,Mathf.Max(1f,sprintAmplitudeMultiplier),sprintBlend);
                if (bending != null && bending.water != null && bending.water.IsHeld) weight *= bendingAmplitudeMultiplier;
                target = new Vector3(Mathf.Sin(phase*.5f)*lateralAmplitude,Mathf.Sin(phase)*verticalAmplitude,0)*weight;
            }
            else if (CurrentOffset.sqrMagnitude < .00000001f) phase = 0;
            CurrentOffset = Vector3.Lerp(CurrentOffset,target,1-Mathf.Exp(-Mathf.Max(.1f,blendSpeed)*dt));
            // Sole camera-position writer. Other presentation scripts submit offsets, never move the camera.
            Vector3 fallOffset=fallPresentation!=null && fallPresentation.isActiveAndEnabled?fallPresentation.CameraOffset:Vector3.zero;
            CombinedOffset=Vector3.ClampMagnitude(CurrentOffset+fallOffset+(defence!=null?defence.CameraOffset:Vector3.zero)+(waterImpact!=null?waterImpact.CameraOffset:Vector3.zero),Mathf.Max(.01f,maximumCameraOffset));
            crouchCameraOffset=Mathf.Lerp(crouchCameraOffset,motor.CameraCrouchOffset,1-Mathf.Exp(-Mathf.Max(.1f,crouchCameraBlendSpeed)*dt));
            Vector3 eye=basePosition+Vector3.up*crouchCameraOffset+CombinedOffset+NarrativeCameraOffset+CombatCameraOffset;
            // Physical crouching can lower the head faster than the visual blend. Keep the
            // eye inside that cleared capsule while blending, rather than peeking through a roof.
            if(motor.IsCrouched||crouchCameraOffset<-.01f)eye.y=Mathf.Min(eye.y,capsule.center.y+capsule.height*.5f-.1f);
            eye.y=Mathf.Max(minimumCameraHeight,eye.y);cameraTransform.localPosition=eye;
            UpdateFov(dt,captured,speed);
        }
        void UpdateFov(float dt,bool captured,float speed)
        {
            if(viewCamera==null)return;
            landingPriority=Mathf.Max(0,landingPriority-dt);
            if(landing!=null&&lastLanding!=landing.LandingCount)
            {
                lastLanding=landing.LandingCount;
                if(landing.LastImpactSpeed>landing.safeImpactSpeed)landingPriority=landingFovPriorityDuration;
            }
            bool grounded=motor.IsGroundedForPresentation||contactGrace>0;
            float sprint=captured&&enableSprintFov&&motor.SprintRequested&&grounded&&!motor.IsClimbing?
                sprintFovIncrease*Mathf.InverseLerp(motor.walkingSpeed,Mathf.Max(motor.walkingSpeed+.1f,motor.sprintSpeed),speed):0;
            bool fallAllowed=fallPresentation==null||!fallPresentation.keepOrdinaryJumpsCalm||fallPresentation.ShakeStrength>.001f;
            float falling=captured&&enableFallingFov&&!grounded&&!motor.IsClimbing&&fallAllowed?
                fallingFovIncrease*Mathf.InverseLerp(fallingFovStartSpeed,Mathf.Max(fallingFovStartSpeed+.1f,fallingFovFullSpeed),motor.DownwardSpeed):0;
            float focus=captured&&focusLook!=null&&focusLook.CameraLocked?bendingFovIncrease:0;
            float target=Mathf.Clamp(Mathf.Max(focus,landingPriority>0?0:Mathf.Max(sprint,falling)),0,maximumFovIncrease);
            FovOffset=Mathf.Lerp(FovOffset,target,1-Mathf.Exp(-dt*Mathf.Max(.1f,focus>0?bendingFovBlendSpeed:landingPriority>0?landingFovReturnSpeed:fovBlendSpeed)));
            viewCamera.fieldOfView=Mathf.Clamp(NormalFov+FovOffset,30,110);
        }
        void Restore()
        {
            crouchCameraOffset=0;FovOffset=landingPriority=0;if(viewCamera!=null)viewCamera.fieldOfView=NormalFov;
            phase = contactGrace = 0;lastJumpCount=motor!=null?motor.JumpCount:0; CurrentOffset = CombinedOffset = Vector3.zero;
            if (initialized && cameraTransform != null) cameraTransform.localPosition = basePosition;
        }
        void OnDisable() { Restore(); if (initialized) lastPosition=transform.position; }
    }
}
