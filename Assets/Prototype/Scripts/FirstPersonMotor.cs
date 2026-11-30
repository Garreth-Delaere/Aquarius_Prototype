using UnityEngine;
using UnityEngine.InputSystem;

namespace Aquarius.Prototype
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonMotor : MonoBehaviour
    {
        public InputActionAsset inputActions;
        [Min(0.1f)] public float walkingSpeed = 3f;
        [Min(0.1f)] public float sprintSpeed = 5.5f;
        [Min(0f)] public float jumpHeight = 1f;
        [Min(0f)] public float jumpBufferDuration = .15f;
        [Min(0.1f)] public float gravity = 18f;
        [Range(0f, 80f)] public float slopeLimit = 55f;
        [Min(0f)] public float stepHeight = 0.2f;
        [Min(0f)] public float airAcceleration = 18f;
        [Min(0f)] public float slideSpeed = 3f;
        public float resetBelowY = -8f;

        [Header("Crouching - hold Left Ctrl")]
        [Min(.75f)] public float crouchingHeight=1.05f;
        [Min(.1f)] public float crouchingSpeed=1.5f;
        [Min(.1f)] public float crouchTransitionSpeed=5;
        [Header("Banked experimental ice sliding - disabled for gameplay")]
        public bool enableIceSliding=false;
        [Min(.1f)] public float iceDriveAcceleration=4f;
        [Min(0)] public float iceSlideDeceleration=1.8f;
        [Range(0,1)] public float slideEntryRetention=.95f;
        [Min(0)] public float slideSteering=1.2f;
        [Min(0)] public float minimumSlideEntrySpeed=2;
        [Min(.1f)] public float maximumSlideSpeed=12;
        [Min(0)] public float slideSlopeInfluence=1;
        [Min(.1f)] public float slideExitDeceleration=18;
        [Min(0)] public float slideAirSteering=2;
        public bool IsCrouched { get; private set; }
        public bool IsSliding { get; private set; }
        public bool StandingBlocked { get; private set; }
        public float CameraCrouchOffset=>shapeInitialized?controller.height-standingHeight:0;
        public Collider GroundCollider { get; private set; }
        public FrozenWaterStructure GroundIce=>GroundCollider!=null?GroundCollider.GetComponentInParent<FrozenWaterStructure>():null;
        float standingHeight;Vector3 standingCenter,actualHorizontalVelocity;
        bool shapeInitialized,slideAirborne,tractionRecovery,groundedLastMove;
        bool jumpNeedsRelease;
        public bool JumpNeedsRelease=>jumpNeedsRelease;
        public void RequireJumpRelease(){jumpNeedsRelease=true;jumpBufferRemaining=0;}
        readonly Collider[] standOverlaps=new Collider[24];
        CharacterController controller;
        InputActionAsset actions;
        InputAction move, jump, sprint;
        Vector3 horizontalVelocity, spawnPosition;
        Quaternion spawnRotation;
        float verticalVelocity;
        float jumpBufferRemaining;
        public float BufferedJumpRemaining => jumpBufferRemaining;
        float timeSinceJump = 100f;
        PlayerLedgeClimb ledge;
        PlayerFallDamage fallDamage;
        public bool ExternalInputBlocked { get; set; }
        public bool SprintRequested { get; private set; }
        public float HorizontalSpeed=>horizontalVelocity.magnitude;
        public float DownwardSpeed => Mathf.Max(0,-verticalVelocity);
        public bool IsClimbing => ledge != null && ledge.IsClimbing;
        public int JumpCount { get; private set; }
        public int ResetVersion { get; private set; }
        public float SprintDistance { get; private set; }
        public Vector3 LastGroundNormal { get; private set; } = Vector3.up;
        public bool HasGroundProbe { get; private set; }
        readonly RaycastHit[] groundHits = new RaycastHit[12];

        void Awake()
        {
            controller = GetComponent<CharacterController>();
            InitializeShape();
            ledge = GetComponent<PlayerLedgeClimb>();
            fallDamage = GetComponent<PlayerFallDamage>();
            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
            if (inputActions == null) { Debug.LogError("Assign the input actions asset.", this); enabled = false; return; }
            actions = Instantiate(inputActions);
            move = actions.FindAction("Player/Move", true);
            jump = actions.FindAction("Player/Jump", true);
            sprint = actions.FindAction("Player/Sprint", false);
        }
        void OnEnable() { move?.Enable(); jump?.Enable(); sprint?.Enable(); }
        void OnDisable() { jumpBufferRemaining = 0; move?.Disable(); jump?.Disable(); sprint?.Disable(); }
        void OnDestroy() { if (actions != null) Destroy(actions); }

        void Update()
        {
            bool captured = Cursor.lockState == CursorLockMode.Locked;
            if (!captured) jumpBufferRemaining = 0;
            Vector2 input = captured ? move.ReadValue<Vector2>() : Vector2.zero;
            SimulateMovement(input, captured && jump.WasPressedThisFrame(), Time.deltaTime, captured && sprint != null && sprint.IsPressed(),captured&&Keyboard.current!=null&&Keyboard.current.leftCtrlKey.isPressed,jump.IsPressed());
            if (transform.position.y < resetBelowY || (captured && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)) ResetPlayer();
        }

        // Separate input sampling from movement so traversal can also be checked in the editor.
        public void SimulateMovement(Vector2 input, bool jumpPressed, float dt, bool sprintHeld = false,bool crouchHeld=false,bool jumpHeld=false)
        {
            if (dt <= 0) return;
            if(jumpNeedsRelease)
            {
                if(!jumpHeld&&!jumpPressed)jumpNeedsRelease=false;
                jumpPressed=false;jumpBufferRemaining=0;
            }
            if(ExternalInputBlocked){input=Vector2.zero;jumpPressed=sprintHeld=crouchHeld=false;jumpBufferRemaining=0;}
            SprintRequested=sprintHeld;
            if (controller == null) controller = GetComponent<CharacterController>();
            InitializeShape();
            if(!enableIceSliding){IsSliding=false;slideAirborne=false;tractionRecovery=false;}
            UpdateCrouch(crouchHeld,dt);SprintRequested=sprintHeld&&!IsCrouched;
            ledge?.TickCooldown(dt);
            timeSinceJump += dt;
            jumpBufferRemaining = Mathf.Max(0, jumpBufferRemaining - dt);
            if (ledge != null && ledge.IsClimbing)
            {
                IsSliding=false;slideAirborne=false;fallDamage?.CancelFall();
                jumpBufferRemaining = 0; // Jump presses during a climb must not bounce off its landing.
                bool advancing = ledge.Advance(dt);
                horizontalVelocity = Vector3.zero;
                if (advancing) { verticalVelocity = 0; return; }
                // A failed climb releases control in this very frame, rather than hovering or retrying.
                verticalVelocity = -2f;
                jumpPressed = false; // Preserve the rule that a press made during a climb is not queued.
            }
            fallDamage?.BeginStep(verticalVelocity);
            if (jumpPressed) jumpBufferRemaining = Mathf.Max(0, jumpBufferDuration);
            bool jumpRequested = jumpPressed || jumpBufferRemaining > 0;
            controller.slopeLimit = slopeLimit;
            controller.stepOffset = Mathf.Min(stepHeight,Mathf.Max(0,controller.height-controller.radius*2-.01f));
            input = Vector2.ClampMagnitude(input, 1f);
            float speed = IsCrouched?crouchingSpeed:SprintRequested ? Mathf.Max(walkingSpeed, sprintSpeed) : walkingSpeed;
            Vector3 desired = (transform.right * input.x + transform.forward * input.y) * speed;
            bool supported = FindGround(out Vector3 normal) && verticalVelocity <= 0f;
            bool steep = supported && Vector3.Angle(normal, Vector3.up) > slopeLimit + 0.5f;
            bool grounded = controller.isGrounded || supported;
            bool wasSliding=IsSliding;
            // CharacterController.isGrounded describes the previous Move. At an ice edge
            // use the current probe so one stale grounded frame cannot erase slide momentum.
            if(wasSliding&&!supported)grounded=false;
            var supportIce=GroundIce;bool onIce=supported&&supportIce!=null&&supportIce.IsSolid;
            bool canSlide=enableIceSliding&&!IsCrouched&&grounded&&(wasSliding||controller.isGrounded||groundedLastMove)&&verticalVelocity<=0&&onIce;
            IsSliding=canSlide;
            if(IsSliding&&!wasSliding)horizontalVelocity=Vector3.ClampMagnitude(actualHorizontalVelocity*slideEntryRetention,maximumSlideSpeed);
            if(wasSliding&&!IsSliding){if(!supported||(!controller.isGrounded&&!groundedLastMove))slideAirborne=true;else tractionRecovery=true;}
            if(supported&&grounded&&(controller.isGrounded||groundedLastMove)&&slideAirborne&&!IsSliding){slideAirborne=false;tractionRecovery=true;}
            if(slideAirborne&&!controller.isGrounded&&!groundedLastMove)grounded=false;
            if (grounded && verticalVelocity <= 0f)
            {
                if(IsSliding)
                {
                    Vector3 downhill=Vector3.ProjectOnPlane(Vector3.down*gravity,normal);downhill.y=0;
                    horizontalVelocity+=downhill*Mathf.Max(0,slideSlopeInfluence)*dt;
                    if(input.sqrMagnitude>.001f)
                    {
                        if(horizontalVelocity.sqrMagnitude>.001f)
                            horizontalVelocity=Vector3.RotateTowards(horizontalVelocity,desired.normalized*horizontalVelocity.magnitude,Mathf.Max(0,slideSteering)*dt,0);
                        horizontalVelocity=Vector3.MoveTowards(horizontalVelocity,desired,Mathf.Max(.1f,iceDriveAcceleration)*dt);
                    }
                    else horizontalVelocity=Vector3.MoveTowards(horizontalVelocity,Vector3.zero,Mathf.Max(0,iceSlideDeceleration)*dt);
                    horizontalVelocity=Vector3.ClampMagnitude(horizontalVelocity,Mathf.Max(.1f,maximumSlideSpeed));
                }
                else if(tractionRecovery)
                {horizontalVelocity=Vector3.MoveTowards(horizontalVelocity,desired,Mathf.Max(.1f,slideExitDeceleration)*dt);if((horizontalVelocity-desired).sqrMagnitude<.0025f)tractionRecovery=false;}
                else horizontalVelocity = desired;
                verticalVelocity = -2f;
                if(IsSliding)verticalVelocity=Mathf.Min(-2,-(normal.x*horizontalVelocity.x+normal.z*horizontalVelocity.z)/Mathf.Max(.1f,normal.y)-.5f);
                if (steep&&!IsSliding)
                {
                    Vector3 downhill = Vector3.ProjectOnPlane(Vector3.down, normal).normalized;
                    Vector3 flatDownhill = new Vector3(downhill.x, 0f, downhill.z).normalized;
                    float uphill = Vector3.Dot(horizontalVelocity, flatDownhill);
                    if (uphill < 0f) horizontalVelocity -= flatDownhill * uphill;
                    horizontalVelocity += flatDownhill * slideSpeed;
                    verticalVelocity += downhill.y * slideSpeed;
                }
                // Supported steep slopes can also be jumped from. Suppress the sliding
                // impulse on takeoff so steering can pull the player away from the snag.
                if (jumpRequested) StartJump(IsSliding?horizontalVelocity:desired);
            }
            else horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, desired, (slideAirborne?slideAirSteering:airAcceleration) * dt);
            verticalVelocity = Mathf.Max(verticalVelocity - gravity * dt, -35f);
            if(IsSliding)fallDamage?.CancelFall();else fallDamage?.TrackDescent(verticalVelocity);
            Vector3 beforeMove = transform.position;
            CollisionFlags flags = controller.Move((horizontalVelocity + Vector3.up * verticalVelocity) * dt);
            groundedLastMove=(flags&CollisionFlags.Below)!=0;
            actualHorizontalVelocity=Vector3.ProjectOnPlane(transform.position-beforeMove,Vector3.up)/dt;
            // Retain integrated momentum on unobstructed moves: tiny frame displacements
            // can round to zero, especially far from the world origin. A side hit
            // still trims velocity to actual motion so walls cannot accumulate speed.
            if((IsSliding||slideAirborne)&&(flags&CollisionFlags.Sides)!=0)horizontalVelocity=actualHorizontalVelocity;
            if (fallDamage != null && fallDamage.CompleteStep(flags,controller)) { ResetPlayer(); return; }
            if (SprintRequested && grounded) SprintDistance += Vector3.ProjectOnPlane(transform.position - beforeMove, Vector3.up).magnitude;
            if (!grounded && ledge != null && ledge.TryBegin(input, verticalVelocity, timeSinceJump)) jumpBufferRemaining = 0;
            if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f) verticalVelocity = 0f;
            // Consume on the landing frame; the upward movement begins on the next simulation step.
            if ((flags & CollisionFlags.Below) != 0 && verticalVelocity <= 0 && jumpBufferRemaining > 0 &&
                (ledge == null || !ledge.IsClimbing)) StartJump(IsSliding||slideAirborne?horizontalVelocity:desired);
        }
        void StartJump(Vector3 desired)
        {
            if(IsSliding){slideAirborne=true;IsSliding=false;}
            jumpBufferRemaining = 0; timeSinceJump = 0; JumpCount++;
            verticalVelocity = Mathf.Sqrt(2f * gravity * jumpHeight);
            horizontalVelocity = desired;
        }
        bool FindGround(out Vector3 normal)
        {
            // Probe only just below the capsule; ignore the player's own collider.
            Vector3 bottom = transform.TransformPoint(controller.center) - Vector3.up * (controller.height * 0.5f - controller.radius);
            int count = Physics.SphereCastNonAlloc(bottom + Vector3.up * 0.05f, controller.radius * 0.85f,
                Vector3.down, groundHits, 0.05f + controller.radius * 0.15f + 0.08f, ~0, QueryTriggerInteraction.Ignore);
            normal = Vector3.up;GroundCollider=null;
            float nearest = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                if (groundHits[i].collider == controller || groundHits[i].normal.y < 0.17f || groundHits[i].distance >= nearest) continue;
                nearest = groundHits[i].distance;GroundCollider=groundHits[i].collider;
                normal = groundHits[i].normal;
            }
            LastGroundNormal = normal; HasGroundProbe = !float.IsPositiveInfinity(nearest);
            return HasGroundProbe;
        }

        void InitializeShape()
        {
            if(shapeInitialized||controller==null)return;
            standingHeight=controller.height;standingCenter=controller.center;shapeInitialized=true;
        }
        void UpdateCrouch(bool held,float dt)
        {
            float minimum=Mathf.Min(standingHeight,Mathf.Max(controller.radius*2+.05f,crouchingHeight));
            StandingBlocked=!held&&controller.height<standingHeight-.001f&&!CanStand();
            float target=held||StandingBlocked?minimum:standingHeight;
            float height=Mathf.MoveTowards(controller.height,target,Mathf.Max(.1f,crouchTransitionSpeed)*dt);
            // Preserve the original local foot plane through both resize directions.
            var centre=standingCenter;centre.y+= (height-standingHeight)*.5f;
            if(Mathf.Abs(controller.height-height)>.00001f){controller.height=height;controller.center=centre;}
            IsCrouched=held||height<standingHeight-.01f;
        }
        bool CanStand()
        {
            float radius=Mathf.Max(.01f,controller.radius-.015f);
            Vector3 centre=transform.TransformPoint(standingCenter);
            float half=Mathf.Max(0,standingHeight*.5f-controller.radius);
            int count=Physics.OverlapCapsuleNonAlloc(centre+Vector3.up*half,centre-Vector3.up*half,radius,standOverlaps,~0,QueryTriggerInteraction.Ignore);
            if(count==standOverlaps.Length)return false;
            for(int i=0;i<count;i++)if(standOverlaps[i]!=null&&!standOverlaps[i].transform.IsChildOf(transform))return false;
            return true;
        }
        public void OnNewIceSupport()
        {
            fallDamage?.CancelFall();
            ledge?.Cancel();
            if (verticalVelocity < 0) verticalVelocity = 0;
        }
        public void ResetPlayer()
        {
            fallDamage?.ResetForRespawn();
            ledge?.Cancel(); jumpBufferRemaining = 0; timeSinceJump = 100f; ResetVersion++;
            controller.enabled = false;
            transform.SetPositionAndRotation(spawnPosition, spawnRotation);
            horizontalVelocity = actualHorizontalVelocity = Vector3.zero;
            IsCrouched=IsSliding=StandingBlocked=slideAirborne=tractionRecovery=SprintRequested=groundedLastMove=false;
            if(shapeInitialized){controller.height=standingHeight;controller.center=standingCenter;}
            verticalVelocity = 0f;
            controller.enabled = true;
            GetComponent<FirstPersonLook>()?.ResetPitch();
        }
    }
}



