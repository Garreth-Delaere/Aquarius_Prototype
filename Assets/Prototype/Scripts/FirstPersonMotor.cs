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
        [Range(0,.25f)] public float coyoteTime=.12f;
        float coyoteRemaining;bool coyoteEligible;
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
        [Header("Frozone01 experiment - active guided construction only")]
        public bool enableFrozoneMovement=false;
        [Min(.1f)] public float guidedTractionAcceleration=14;
        [Min(0)] public float guidedSteepAcceleration=1.5f;
        [HideInInspector] public float guidedTractionFalloffStart=10; // Historical tuning, replaced by climb threshold.
        [HideInInspector] public float guidedTractionFalloffEnd=48;
        [Range(20,75)] public float guidedClimbThreshold=65;
        [Range(2,20)] public float guidedSlipTransition=8;
        [Min(0)] public float guidedSlopeInfluence=1.15f;
        [Tooltip("Blends changes in committed path grade; persistent steep grades still lose traction.")]
        [Range(.01f,.3f)] public float guidedNormalResponse=.12f;
        [Min(0)] public float guidedCoastDrag=.8f;
        [Min(0)] public float guidedSteeringAcceleration=18;
        [Min(.1f)] public float guidedMaximumSpeed=9;
        [Min(.1f)] public float guidedExitDeceleration=18;
        public bool IsFrozoneSliding {get;private set;}
        public bool RecoveringGuidedTraction=>guidedRecovery;
        StreamManipulator guidedBending;bool guidedRecovery;Vector3 guidedSurfaceNormal=Vector3.up;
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
        FirstPersonLook focusLook;
        PlayerLedgeClimb ledge;
        PlayerFallDamage fallDamage;
        bool externalInputBlocked;
        CombatSurvival combat;
        PlayerDefence defence;
        Vector3 combatImpulse;
        public bool ExternalInputBlocked { get => externalInputBlocked || (combat != null && combat.IsDead); set => externalInputBlocked=value; }
        public bool SprintRequested { get; private set; }
        public float HorizontalSpeed=>horizontalVelocity.magnitude;
        // Measured capsule translation used by systems that must distinguish locomotion from deliberate gestures.
        public Vector3 LocomotionVelocity=>actualHorizontalVelocity;
        public float DownwardSpeed => Mathf.Max(0,-verticalVelocity);
        public bool IsClimbing => ledge != null && ledge.IsClimbing;
        public int JumpCount { get; private set; }
        public int ResetVersion { get; private set; }
        public float SprintDistance { get; private set; }
        public Vector3 LastGroundNormal { get; private set; } = Vector3.up;
        public bool HasGroundProbe { get; private set; }
        // Capsule Below flags and rounded cast normals are contacts, not permission to jump.
        public bool HasWalkableGround { get; private set; }
        [Header("Ground support integrity")]
        [Tooltip("Radius of the small support footprint; rejects accidental pin-sized terrain footholds.")]
        [Range(.04f,.2f)] public float terrainSupportRadius=.14f;
        [Range(.02f,.14f)] public float iceSupportRadius=.08f;
        readonly RaycastHit[] supportHits = new RaycastHit[12];
        // The motor's vertical velocity distinguishes a jump from capsule motion up a slope.
        public bool IsGroundedForPresentation=>controller!=null&&controller.enabled&&
            HasWalkableGround&&verticalVelocity<=0&&!IsClimbing;
        readonly RaycastHit[] groundHits = new RaycastHit[12];

        void Awake()
        {
            controller = GetComponent<CharacterController>();focusLook=GetComponent<FirstPersonLook>();
            combat = GetComponent<CombatSurvival>();defence=GetComponent<PlayerDefence>();
            guidedBending=GetComponent<StreamManipulator>();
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
        void OnDisable() { IsFrozoneSliding=guidedRecovery=false;jumpBufferRemaining = 0; move?.Disable(); jump?.Disable(); sprint?.Disable(); }
        void OnDestroy() { if (actions != null) Destroy(actions); }

        void Update()
        {
            bool captured = Cursor.lockState == CursorLockMode.Locked;
            if (!captured) jumpBufferRemaining = 0;
            Vector2 input = captured ? move.ReadValue<Vector2>() : Vector2.zero;
            bool ctrl=captured&&Keyboard.current!=null&&Keyboard.current.leftCtrlKey.isPressed;
            bool crouch=ctrl&&(focusLook==null||!focusLook.ConsumesCrouch(ctrl));
            SimulateMovement(input, captured && jump.WasPressedThisFrame(), Time.deltaTime, captured && sprint != null && sprint.IsPressed(),crouch,jump.IsPressed());
            if ((combat==null||!combat.IsDead)&&(transform.position.y < resetBelowY || (captured && Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame))) ResetPlayer();
        }

        // Separate input sampling from movement so traversal can also be checked in the editor.
        public void SimulateMovement(Vector2 input, bool jumpPressed, float dt, bool sprintHeld = false,bool crouchHeld=false,bool jumpHeld=false)
        {
            if(jumpPressed&&defence!=null&&!ExternalInputBlocked&&!jumpNeedsRelease&&defence.ConsumeDodgeJump(input,sprintHeld)){jumpPressed=false;jumpBufferRemaining=0;}
            if(defence!=null&&defence.IsDodging){jumpPressed=false;jumpBufferRemaining=0;}
            if (dt <= 0)
            {
                // Keep a press made during brief hitstop; dialogue and climb input guards still own it.
                if(jumpPressed&&!ExternalInputBlocked&&!jumpNeedsRelease&&!IsClimbing)jumpBufferRemaining=Mathf.Max(jumpBufferRemaining,jumpBufferDuration);
                return;
            }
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
                IsSliding=IsFrozoneSliding=guidedRecovery=false;slideAirborne=false;fallDamage?.CancelFall();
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
            bool grounded = HasWalkableGround && verticalVelocity <= 0f;
            bool coyoteAvailable=coyoteEligible&&coyoteRemaining>0; // Input is sampled at the beginning of this step.
            if(grounded&&verticalVelocity<=0){coyoteRemaining=coyoteTime;coyoteEligible=true;}else coyoteRemaining=Mathf.Max(0,coyoteRemaining-dt);
            bool wasSliding=IsSliding;
            // CharacterController.isGrounded describes the previous Move. At an ice edge
            // use the current probe so one stale grounded frame cannot erase slide momentum.
            if(wasSliding&&!supported)grounded=false;
            var supportIce=GroundIce;bool onIce=supported&&supportIce!=null&&supportIce.IsSolid;
            // Ice gets enough collision tolerance for the movement model to decide when grip fails.
            // Ordinary terrain keeps its existing capsule slope limit.
            float ordinaryLimit=onIce?Mathf.Max(slopeLimit,guidedClimbThreshold+2):slopeLimit;
            controller.slopeLimit=ordinaryLimit+.1f; // Native float tolerance at the configured walkable boundary.
            steep=supported&&Vector3.Angle(normal,Vector3.up)>ordinaryLimit+.5f;
            bool wasGuided=IsFrozoneSliding;
            IsFrozoneSliding=enableFrozoneMovement&&!ExternalInputBlocked&&!IsCrouched&&onIce&&grounded&&
                guidedBending!=null&&guidedBending.IsGuidedInputHeld&&guidedBending.GuidedFrontAvailable;
            if(IsFrozoneSliding)
            {
                controller.slopeLimit=Mathf.Clamp(guidedClimbThreshold+guidedSlipTransition+10,ordinaryLimit,89);
                Vector3 gradeNormal=normal;
                if(supportIce.Surface.TryGetPathNormal(controller.bounds.center-Vector3.up*(controller.height*.5f),out var pathNormal))gradeNormal=pathNormal;
                guidedSurfaceNormal=wasGuided?Vector3.Slerp(guidedSurfaceNormal,gradeNormal,
                    1-Mathf.Exp(-dt/Mathf.Max(.01f,guidedNormalResponse))).normalized:gradeNormal;
            }
            if(wasGuided&&!IsFrozoneSliding)guidedRecovery=true;
            if(ExternalInputBlocked){IsFrozoneSliding=guidedRecovery=false;}
            bool canSlide=!IsFrozoneSliding&&enableIceSliding&&!IsCrouched&&grounded&&(wasSliding||controller.isGrounded||groundedLastMove)&&verticalVelocity<=0&&onIce;
            IsSliding=canSlide;
            if(IsSliding&&!wasSliding)horizontalVelocity=Vector3.ClampMagnitude(actualHorizontalVelocity*slideEntryRetention,maximumSlideSpeed);
            if(wasSliding&&!IsSliding){if(!supported||(!controller.isGrounded&&!groundedLastMove))slideAirborne=true;else tractionRecovery=true;}
            if(supported&&grounded&&(controller.isGrounded||groundedLastMove)&&slideAirborne&&!IsSliding){slideAirborne=false;tractionRecovery=true;}
            if(slideAirborne&&!controller.isGrounded&&!groundedLastMove)grounded=false;
            if (grounded && verticalVelocity <= 0f)
            {
                if(IsFrozoneSliding)
                    AdvanceGuidedTraction(desired,input,guidedSurfaceNormal,dt);
                else if(guidedRecovery)
                {
                    horizontalVelocity=Vector3.MoveTowards(horizontalVelocity,desired,Mathf.Max(.1f,guidedExitDeceleration)*dt);
                    if((horizontalVelocity-desired).sqrMagnitude<.0025f)guidedRecovery=false;
                }
                else if(IsSliding)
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
                if(IsSliding||IsFrozoneSliding)
                {
                    var adhesionNormal=IsFrozoneSliding?guidedSurfaceNormal:normal;
                    verticalVelocity=Mathf.Min(-2,-(adhesionNormal.x*horizontalVelocity.x+adhesionNormal.z*horizontalVelocity.z)/Mathf.Max(.1f,adhesionNormal.y)-.5f);
                }
                if (steep&&!IsSliding&&!IsFrozoneSliding)
                {
                    Vector3 downhill = Vector3.ProjectOnPlane(Vector3.down, normal).normalized;
                    Vector3 flatDownhill = new Vector3(downhill.x, 0f, downhill.z).normalized;
                    float uphill = Vector3.Dot(horizontalVelocity, flatDownhill);
                    if (uphill < 0f) horizontalVelocity -= flatDownhill * uphill;
                    horizontalVelocity += flatDownhill * slideSpeed;
                    verticalVelocity += downhill.y * slideSpeed;
                }
                    if (jumpRequested) StartJump(IsSliding||IsFrozoneSliding||guidedRecovery?horizontalVelocity:desired);
            }
            else
            {
                float acceleration=slideAirborne?slideAirSteering:guidedRecovery?Mathf.Min(airAcceleration,guidedExitDeceleration):airAcceleration;
                horizontalVelocity=Vector3.MoveTowards(horizontalVelocity,desired,Mathf.Max(0,acceleration)*dt);
                if(jumpRequested&&coyoteAvailable)StartJump(desired);
                if(guidedRecovery&&(horizontalVelocity-desired).sqrMagnitude<.0025f)guidedRecovery=false;
            }
            // Native step climbing must not lift an airborne capsule up incidental wall seams.
            if (!grounded || verticalVelocity > 0) controller.stepOffset = 0;
            verticalVelocity = Mathf.Max(verticalVelocity - gravity * dt, -35f);
            if(IsSliding)fallDamage?.CancelFall();else fallDamage?.TrackDescent(verticalVelocity);
            Vector3 beforeMove = transform.position;
            Vector3 planar=horizontalVelocity;if(defence!=null&&defence.DodgeVelocityForStep(dt,out var dodgeVelocity))planar=dodgeVelocity;
            // Forward pressure against a steep face must not balance gravity and pin
            // a falling capsule. Reuse the current support probe; preserve lateral steering.
            if(!grounded&&verticalVelocity<0&&HasGroundProbe&&Vector3.Angle(normal,Vector3.up)>ordinaryLimit+.5f){
                var wallNormal=Vector3.ProjectOnPlane(normal,Vector3.up).normalized;
                planar-=wallNormal*Mathf.Min(0,Vector3.Dot(planar,wallNormal));
                planar+=Vector3.ProjectOnPlane(Vector3.down,normal).normalized*slideSpeed;
            }
            CollisionFlags flags = controller.Move((planar + Vector3.up * verticalVelocity + combatImpulse) * dt);
            combatImpulse=Vector3.MoveTowards(combatImpulse,Vector3.zero,12*dt);
            groundedLastMove=(flags&CollisionFlags.Below)!=0;
            actualHorizontalVelocity=Vector3.ProjectOnPlane(transform.position-beforeMove,Vector3.up)/dt;
            // Retain integrated momentum on unobstructed moves: tiny frame displacements
            // can round to zero, especially far from the world origin. A side hit
            // still trims velocity to actual motion so walls cannot accumulate speed.
            if((flags&CollisionFlags.Sides)!=0)
            {
                // Bound stored momentum on impact without adopting a sideways capsule depenetration as steering.
                if(IsFrozoneSliding||guidedRecovery)horizontalVelocity=Vector3.ClampMagnitude(horizontalVelocity,actualHorizontalVelocity.magnitude);
                else if(IsSliding||slideAirborne)horizontalVelocity=actualHorizontalVelocity;
            }
            if ((combat==null||!combat.IsDead)&&fallDamage != null && fallDamage.CompleteStep(flags,controller)) { ResetPlayer(); return; }
            if (SprintRequested && grounded) SprintDistance += Vector3.ProjectOnPlane(transform.position - beforeMove, Vector3.up).magnitude;
            if (!grounded && ledge != null && ledge.TryBegin(input, verticalVelocity, timeSinceJump)) jumpBufferRemaining = 0;
            if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f) verticalVelocity = 0f;
            // Consume on the landing frame; the upward movement begins on the next simulation step.
            if ((flags & CollisionFlags.Below) != 0 && verticalVelocity <= 0 && jumpBufferRemaining > 0 &&
                (ledge == null || !ledge.IsClimbing) && FindGround(out _) && HasWalkableGround) StartJump(IsSliding||slideAirborne||IsFrozoneSliding||guidedRecovery?horizontalVelocity:desired);
        }
        void AdvanceGuidedTraction(Vector3 desired,Vector2 input,Vector3 normal,float dt)
        {
            // Reuse banked sliding's projected gravity; ordinary movement never enters this branch.
            Vector3 downhill=Vector3.ProjectOnPlane(Vector3.down*gravity,normal);downhill.y=0;
            horizontalVelocity=Vector3.MoveTowards(horizontalVelocity,Vector3.zero,Mathf.Max(0,guidedCoastDrag)*dt);
            horizontalVelocity+=downhill*Mathf.Max(0,guidedSlopeInfluence)*dt;
            if(input.sqrMagnitude>.001f)
            {
                Vector3 direction=desired.normalized;
                // Grade along the input direction separates ascent from banking in a curve.
                float angle=Mathf.Atan2(Mathf.Abs(Vector3.Dot(normal,direction)),Mathf.Max(.17f,normal.y))*Mathf.Rad2Deg;
                float slip=Mathf.SmoothStep(0,1,Mathf.InverseLerp(guidedClimbThreshold,
                    guidedClimbThreshold+Mathf.Max(1,guidedSlipTransition),angle));
                float drive=Mathf.Lerp(guidedTractionAcceleration,guidedSteepAcceleration,slip);
                float along=Vector3.Dot(horizontalVelocity,direction);
                if(along<desired.magnitude)horizontalVelocity+=direction*Mathf.Min(desired.magnitude-along,Mathf.Max(0,drive)*dt);
                // Carve laterally without rotating backward downhill momentum into an uphill boost.
                Vector3 lateral=horizontalVelocity-direction*Vector3.Dot(horizontalVelocity,direction);
                horizontalVelocity-=Vector3.ClampMagnitude(lateral,Mathf.Max(0,guidedSteeringAcceleration)*dt);
            }
            horizontalVelocity=Vector3.ClampMagnitude(horizontalVelocity,Mathf.Max(.1f,guidedMaximumSpeed));
        }
        void StartJump(Vector3 desired)
        {
            if(IsFrozoneSliding){IsFrozoneSliding=false;guidedRecovery=true;}
            if(IsSliding){slideAirborne=true;IsSliding=false;}
            HasWalkableGround=false;
            defence?.CancelDodge();coyoteRemaining=0;coyoteEligible=false;
            jumpBufferRemaining = 0; timeSinceJump = 0; JumpCount++;
            verticalVelocity = Mathf.Sqrt(2f * gravity * jumpHeight);
            horizontalVelocity = desired;
        }
        bool FindGround(out Vector3 normal)
        {
            // Probe only just below the capsule; ignore the player's own collider.
            Vector3 bottom = transform.TransformPoint(controller.center) - Vector3.up * (controller.height * 0.5f - controller.radius);
            // Start outside the rounded support, including steep/irregular freeform ice.
            // A shrunken, overlapping cast can miss a genuine capsule-edge contact.
            float probeLift=controller.radius;
            int count = Physics.SphereCastNonAlloc(bottom + Vector3.up * (0.05f+probeLift), controller.radius * 0.98f,
                Vector3.down, groundHits, 0.05f + probeLift + controller.radius * 0.15f + (probeLift>0?.14f:.08f), ~0, QueryTriggerInteraction.Ignore);
            normal = Vector3.up;GroundCollider=null;
            float nearest = float.PositiveInfinity;RaycastHit nearestContact=default;
            for (int i = 0; i < count; i++)
            {
                if (groundHits[i].collider == controller || groundHits[i].normal.y < 0.17f || groundHits[i].distance >= nearest) continue;
                // Extra six centimetres only applies to ice contact, never to ordinary terrain.
                if(probeLift>0&&groundHits[i].distance>0.05f+probeLift+controller.radius*.15f+.08f&&groundHits[i].collider.GetComponentInParent<FrozenWaterStructure>()==null)continue;
                nearest = groundHits[i].distance;nearestContact=groundHits[i];GroundCollider=groundHits[i].collider;
                normal = groundHits[i].normal;
            }
            HasGroundProbe = !float.IsPositiveInfinity(nearest);
            HasWalkableGround = TryWalkableSupport(out RaycastHit support);
            // A rounded foot may rest at a broad ledge edge before its centre crosses it.
            // Verify a real footprint at that contact, never an interpolated edge normal.
            if(!HasWalkableGround&&nearestContact.collider!=null&&
                nearestContact.collider.GetComponentInParent<FrozenWaterStructure>()==null)
            {
                Vector3 contact=Vector3.MoveTowards(nearestContact.point,nearestContact.collider.bounds.center,.015f);
                Vector3 feet=transform.TransformPoint(controller.center)-Vector3.up*(controller.height*.5f);
                if(Vector3.ProjectOnPlane(contact-feet,Vector3.up).sqrMagnitude<=controller.radius*controller.radius*1.1f)
                    HasWalkableGround=HasLandingSupport(new Vector3(contact.x,feet.y,contact.z),out support);
            }
            // Deliberately made ice can support the rounded capsule at an edge even when
            // its centre is outside the ribbon. Keep that freedom, verifying the actual
            // ice triangle rather than trusting a blended sphere-cast normal.
            if(!HasWalkableGround)for(int i=0;i<count;i++)
            {
                var hit=groundHits[i];if(hit.collider==null)continue;
                var ice=hit.collider.GetComponentInParent<FrozenWaterStructure>();
                if(ice==null||!ice.IsSolid)continue;
                Vector3 inside=Vector3.MoveTowards(hit.point,hit.collider.bounds.center,.015f);
                if(hit.collider.Raycast(new Ray(inside+Vector3.up*.25f,Vector3.down),out var actual,.5f)&&
                    Vector3.Angle(actual.normal,Vector3.up)<=Mathf.Max(slopeLimit,guidedClimbThreshold+2)+.5f)
                {support=actual;HasWalkableGround=true;break;}
            }
            if (HasWalkableGround) { normal=support.normal;GroundCollider=support.collider;HasGroundProbe=true; }
            LastGroundNormal = normal;
            return HasGroundProbe;
        }

        bool TryWalkableSupport(out RaycastHit support)
        {
            Vector3 feet=transform.TransformPoint(controller.center)-Vector3.up*(controller.height*.5f);
            return HasLandingSupport(feet,out support);
        }
        internal bool HasLandingSupport(Vector3 feet,out RaycastHit support)
        {
            support=default;
            // Actual downward rays avoid interpolated SphereCast edge normals. The centre
            // plus two neighbouring samples must describe a real, coherent walking surface.
            if (!SupportRay(feet, out support)) return false;
            var ice=support.collider.GetComponentInParent<FrozenWaterStructure>();
            float limit=ice!=null&&ice.IsSolid?Mathf.Max(slopeLimit,guidedClimbThreshold+2):slopeLimit;
            if (Vector3.Angle(support.normal,Vector3.up)>limit+.5f) return false;
            float gap=feet.y-support.point.y;
            float clearance=controller.radius*(1f/Mathf.Max(.17f,support.normal.y)-1f);
            if (gap < -controller.skinWidth-.02f || gap>clearance+controller.skinWidth+.12f) return false;
            float radius=Mathf.Min(controller.radius*.6f,ice!=null?iceSupportRadius:terrainSupportRadius);
            int coherent=0;bool lateral=false,longitudinal=false;
            for(int i=0;i<4;i++)
            {
                Vector3 offset=(i<2?transform.right:transform.forward)*(i%2==0?radius:-radius);
                if (!SupportRay(feet+offset,out var neighbour)) continue;
                if(Vector3.Angle(neighbour.normal,Vector3.up)>limit+.5f)continue;
                float expected=support.point.y-Vector3.Dot(support.normal,offset)/support.normal.y;
                if(Mathf.Abs(neighbour.point.y-expected)<=.1f){coherent++;if(i<2)lateral=true;else longitudinal=true;}
            }
            return coherent>=2&&lateral&&longitudinal;
        }
        bool SupportRay(Vector3 feet,out RaycastHit support)
        {
            support=default;float best=float.PositiveInfinity;
            float lift=controller.radius+.08f;
            float maxGap=controller.radius*(1f/Mathf.Max(.17f,Mathf.Cos(Mathf.Max(slopeLimit,guidedClimbThreshold+2)*Mathf.Deg2Rad))-1f)+.1f;
            int count=Physics.RaycastNonAlloc(feet+Vector3.up*lift,Vector3.down,supportHits,lift+maxGap,~0,QueryTriggerInteraction.Ignore);
            if(count==supportHits.Length)return false;
            for(int i=0;i<count;i++)if(!supportHits[i].transform.IsChildOf(transform)&&
                supportHits[i].point.y<=feet.y+controller.skinWidth+.02f&&supportHits[i].distance<best)
            {best=supportHits[i].distance;support=supportHits[i];}
            return best<float.PositiveInfinity;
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
            HasGroundProbe=HasWalkableGround=false;GroundCollider=null;
            coyoteRemaining=0;coyoteEligible=false;
            IsFrozoneSliding=guidedRecovery=false;guidedBending?.StopGuided();
            fallDamage?.ResetForRespawn();
            ledge?.Cancel(); jumpBufferRemaining = 0; timeSinceJump = 100f; ResetVersion++;
            controller.enabled = false;
            transform.SetPositionAndRotation(spawnPosition, spawnRotation);
            horizontalVelocity = actualHorizontalVelocity = Vector3.zero;
            combatImpulse=Vector3.zero;
            IsCrouched=IsSliding=StandingBlocked=slideAirborne=tractionRecovery=SprintRequested=groundedLastMove=false;
            if(shapeInitialized){controller.height=standingHeight;controller.center=standingCenter;}
            verticalVelocity = 0f;
            controller.enabled = true;
            GetComponent<FirstPersonLook>()?.ResetPitch();
        }
        // Combat revival deliberately does not increment ResetVersion: narrative and acquisition survive.
        public void ReviveAt(Transform point)
        {
            if(controller==null)controller=GetComponent<CharacterController>();
            ledge?.Cancel();defence?.CancelDodge();guidedBending?.StopGuided();fallDamage?.ResetForRespawn();
            controller.enabled=false;transform.SetPositionAndRotation(point.position,point.rotation);
            horizontalVelocity=actualHorizontalVelocity=combatImpulse=Vector3.zero;verticalVelocity=0;
            IsCrouched=IsSliding=IsFrozoneSliding=guidedRecovery=slideAirborne=tractionRecovery=SprintRequested=groundedLastMove=false;
            if(shapeInitialized){controller.height=standingHeight;controller.center=standingCenter;}
            jumpBufferRemaining=coyoteRemaining=0;coyoteEligible=false;timeSinceJump=100;
            HasGroundProbe=HasWalkableGround=false;GroundCollider=null;
            controller.enabled=true;RequireJumpRelease();GetComponent<FirstPersonLook>()?.ResetPitch();
        }
        public void ReceiveCombatImpulse(Vector3 impulse)
        {
            ledge?.Cancel();combatImpulse=Vector3.ClampMagnitude(Vector3.ProjectOnPlane(impulse,Vector3.up),4);
        }
    }
}



