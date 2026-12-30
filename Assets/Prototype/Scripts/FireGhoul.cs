using System.Collections.Generic;
using UnityEngine;
namespace Aquarius.Prototype
{
    // Existing lightweight controller, retained under its original serialized script identity.
    // Withered use aggregated liquid impacts; offensive freezing is an opt-in experiment.
    [RequireComponent(typeof(CharacterController))]
    public sealed class FireGhoul : MonoBehaviour
    {
        public FirstPersonMotor player;
        public WaterStream water;
        public WaterGameFeel feedback;
        public Transform model;
        public ParticleSystem flames;
        public Renderer bodyRenderer;
        public Transform ash;
        [Min(1)] public int health = 100;
        [Tooltip("Configurable health multiplier for the current population balance pass.")][Min(.1f)] public float healthMultiplier=1.5f;
        public enum MeleeVariant { Standard, Small, Large }
        [Header("Melee identity — values are authored per pooled actor")]
        public MeleeVariant meleeVariant;
        [Range(.2f,2)] public float knockbackMultiplier = 1;
        [Range(.5f,1.5f)] public float remainsSpread = 1;
        public CombatSurvival survival;
        public WitheredEncounter encounter;
        public WitheredPresentation appearance;
        public WitheredLocomotion locomotion;
        [Tooltip("Shared scored-hit and anticipatory visual thresholds. Legacy values below remain fallbacks for banked scenes.")] public WaterImpactTuning impactTuning;
        float MinimumImpactSpeed=>impactTuning!=null?impactTuning.minimumDamageSpeed:minimumDamageSpeed;
        float SolidImpactSpeed=>impactTuning!=null?impactTuning.solidSpeed:strongWaterSpeed;
        float LaunchImpactSpeed=>impactTuning!=null?impactTuning.launchSpeed:launchSpeedThreshold;
        float MaximumDamageSpeed=>impactTuning!=null?impactTuning.maximumDamageSpeed:powerfulWaterSpeed;
        public WaterImpactTier LastImpactTier {get;private set;}
        public WaterImpactTier ClassifyImpact(float magnitude)=>WaterImpactTuning.Classify(magnitude,SolidImpactSpeed,LaunchImpactSpeed);
        public float DamageForSpeed(float magnitude){
            if(magnitude<MinimumImpactSpeed)return 0;
            if(magnitude<=SolidImpactSpeed)return Mathf.Lerp(slowLiquidDamage,strongLiquidDamage,Mathf.InverseLerp(MinimumImpactSpeed,SolidImpactSpeed,magnitude));
            return Mathf.Lerp(strongLiquidDamage,powerfulLiquidDamage,Mathf.InverseLerp(SolidImpactSpeed,MaximumDamageSpeed,magnitude));
        }
        [Header("Withered attacks and pressure")]
        [Min(.5f)] public float attackRange=1.85f;
        [Min(.1f)] public float attackAnticipation=.65f,attackRecovery=1.15f;
        [Min(1)] public float attackDamage=25;
        [Min(.05f)] public float attackExecutionDuration=.12f;
        float attackExecutionRemaining;
        public bool AttackRecovering=>recovering;
        public float AttackRecoveryPose=>recovering?Mathf.Clamp01(attackClock/Mathf.Max(.1f,attackRecovery)):0;
        public float AttackExecutionPose=>Mathf.Clamp01(attackExecutionRemaining/Mathf.Max(.05f,attackExecutionDuration));
        [Header("Aggregated liquid damage - no water expenditure")]
        [Min(0)] public float slowLiquidDamage=14,strongLiquidDamage=27;
        [Tooltip("Damage multiplier for low-intensity contacts below the solid impact threshold.")][Range(.1f,1f)] public float weakLiquidDamageMultiplier=.35f;
        [Min(.1f)] public float liquidDamageInterval=.12f;
        [Header("Liquid contact forgiveness")]
        [Tooltip("Extra contact reach for fast near misses, in metres. Zero disables glancing hits.")]
        [SerializeField, Range(0f, .3f)] float liquidGlanceTolerance = .14f;
        [SerializeField, Min(0f)] float liquidGlanceMinimumSpeed = 6f;
        [SerializeField, Range(0f, 1f)] float liquidGlanceStrength = .35f;
        [HideInInspector,Min(.1f)] public float minimumDamageSpeed=2.2f;
        [Range(30,150)] [HideInInspector] public float redirectAttackAngle=55;
        [Min(.03f)] [HideInInspector] public float impactRearmTime=.08f;
        [Min(.12f)] [HideInInspector] public float sameDirectionRepeatInterval=.35f;
        WaterImpactAccumulator incomingImpact;
        WaterMomentum playerMomentum;
        public float AccumulatedWaterMomentum=>incomingImpact!=null?incomingImpact.AccumulatedMomentum:0;
        [Min(1)] public float detectionRange = 14;
        [Min(0)] public float speed = 1.5f, anticipation = .5f, stoppingDistance = 1.8f;
        public Bounds activationArea = new Bounds(new Vector3(19,3,-3),new Vector3(24,12,22));
        [Header("Local pursuit recovery")]
        public bool enableStuckRecovery=true;
        [Min(.3f)] public float blockedBeforeReposition=.9f;
        [Min(.7f)] public float localRepositionDistance=2.5f;
        [Min(.5f)] public float recoveryRetryInterval=1.3f;
        [Min(8)] public float trappedCollapseAfter=20;
        [Min(2)] public int attemptsBeforeCollapse=4;
        [Min(1)] public float elevatedTargetTolerance=3.5f;
        public bool Repositioning=>recoveryStage>0;
        public bool WaitingForReachableTarget {get;private set;}
        public int RecoveryAttempts {get;private set;}
        public int RecoveryCollapseCount {get;private set;}
        public float ImmobilizedSeconds=>immobileAge;
        float recoveryTime,recoveryRetry,immobileAge;
        int recoveryStage;
        Vector3 repositionGoal,navigationGoal;
        bool pursuitRequested;
        readonly RaycastHit[] recoveryHits=new RaycastHit[16];
        readonly Collider[] recoveryOverlaps=new Collider[16];
        [Header("Liquid displacement: actual averaged velocity")]
        [Range(.02f,.1f)] public float waterSampleInterval = .033f;
        [Min(0)] public float stationarySpeed = .6f;
        [HideInInspector,Min(.1f)] public float strongWaterSpeed = 6;
        [Min(0)] public float velocityTransfer = 1.4f;
        [Min(0)] public float maximumWaterKnockback = 14;
        [Min(0)] public float knockbackDeceleration = 5.5f;
        [Min(0)] public float maximumWaterLift = 3.5f;
        [Range(0,1)] public float verticalTransfer = .4f;
        [Min(0)] public float gravity = 18;
        [Min(0)] public float liquidContactPadding = .12f;
        [Min(1)] [HideInInspector] public int contactsForFullPush = 4;
        [Min(.05f)] public float impactCooldown = .22f;
        [Header("Balance and temporary knockdown")]
        [Min(1)] public float waterBalanceThreshold = 6;
        [Min(0)] public float waterBalanceDecay = 2.4f;
        [Min(.1f)] public float waterBalanceInterval = .3f;
        [Min(0)] public float minimumBalanceImpulse = 1.1f;
        [Min(.7f)] public float shoveFollowupWindow = 2.2f;
        [Min(.1f)] public float knockdownFallTime = .24f;
        [Min(.2f)] public float knockdownDownTime = 1.1f;
        [Min(.2f)] public float knockdownGetUpTime = .75f;
        [Min(.1f)] public float knockdownGraceTime = .9f;
        [Header("Progressive freezing contact")]
        public bool enableFreezingDamage=false;
        public bool enableTacticalFreezing=true;
        [Min(.5f)] public float freezeDuration=6;
        [Min(.25f)] public float thawGraceDuration=3;
        [Min(.1f)] public float hardImpactSpeed=4;
        [Header("Powerful liquid launches")]
        [HideInInspector,Min(1)] public float launchSpeedThreshold=8.5f;
        [HideInInspector,Min(1)] public float powerfulWaterSpeed=10;
        [Min(0)] public float powerfulLiquidDamage=37;
        [Range(1,7)] public float launchLift=5.8f;
        [Min(0)] public float airborneDrag=1.5f;
        public bool IsWaterborne {get;private set;}
        public int WaterLaunchCount {get;private set;}
        public int WaterLandingCount {get;private set;}
        public bool HasLocomotion=>desired.sqrMagnitude>.01f;
        float launchAge;
        Vector3 launchDirection;
        public bool IsFrozen=>freezeRemaining>0;
        public float FreezeRemaining=>freezeRemaining;
        public float ThawGraceRemaining=>thawGraceRemaining;
        public int TacticalFreezeCount {get;private set;}
        public int HardImpactCount {get;private set;}
        float freezeRemaining,thawGraceRemaining;
        FrozenWaterStructure restraintIce;
        [Min(.1f)] public float freezingDamage = 100;
        [Min(0)] public float freezeContactPadding = .15f;
        [Min(.1f)] public float ashLifetime = 25;
        // Serialized historical experiment fields; retained for archived editor utilities only.
        [HideInInspector] public float contactCooldown = .24f, waterContactRadius = 1, knockbackSpeed = 5.5f;
        [HideInInspector] public int waterPerHit = 4;
        public float RemainingHealth { get; private set; }
        public int WaterSpent => 0;
        public bool Active { get; private set; }
        public bool Defeated => initialized && RemainingHealth <= 0;
        public int LiquidImpactCount { get; private set; }
        public int FreezeHitCount { get; private set; }
        public int LiquidDamageCount { get; private set; }
        public int AttackCount {get;private set;}
        public bool Arriving {get;private set;}
        public bool IsEmerging=>emerging;
        public bool IsRecoveringFromFall=>landingRecovery>0||IsKnockedDown||IsWaterborne;
        public bool IsKnockedDown=>!Defeated&&knockdownRemaining>0;
        public bool Destabilized=>!IsKnockedDown&&shoveFollowupRemaining>0;
        public int KnockdownCount {get;private set;}
        public float WaterBalance=>waterBalance;
        public float KnockdownRemaining=>knockdownRemaining;
        public float KnockdownProtectionRemaining=>knockdownProtection;
        public Vector3 KnockdownDirection=>balanceDirection;
        float KnockdownDuration=>knockdownFallTime+knockdownDownTime+knockdownGetUpTime;
        public float KnockdownPose
        {
            get
            {
                if(!IsKnockedDown)return 0;
                float age=KnockdownDuration-knockdownRemaining;
                if(age<knockdownFallTime){float t=Mathf.Clamp01(age/Mathf.Max(.1f,knockdownFallTime));return t*t;}
                if(age<knockdownFallTime+knockdownDownTime)return 1;
                return 1-Mathf.SmoothStep(0,1,(age-knockdownFallTime-knockdownDownTime)/Mathf.Max(.2f,knockdownGetUpTime));
            }
        }
        public float LandingPose=>Mathf.Clamp01(landingRecovery/Mathf.Max(.1f,landingRecoveryDuration));
        [Min(.2f)] public float landingRecoveryDuration=.95f;
        public float PursuitSpeedMultiplier {get;private set;}=1;
        public bool PursuitInView {get;private set;}=true;
        float landingRecovery;
        float waterBalance,waterBalanceClock,shoveFollowupRemaining,knockdownRemaining,knockdownProtection;
        Vector3 balanceDirection;
        bool knockdownGroundFeedbackSent;
        public bool AttackAnticipating=>attackClock>0&&!recovering;
        public float AttackPose=>AttackAnticipating?Mathf.Clamp01(1-attackClock/Mathf.Max(.1f,attackAnticipation)):recovering?Mathf.Clamp01(attackClock/Mathf.Max(.1f,attackRecovery)):0;
        public float DefeatAge=>deathAge;
        public Vector3 KnockbackVelocity => velocity;
        public Vector3 LastWaterVelocity { get; private set; }
        public int LastLiquidContacts { get; private set; }
        CharacterController body,playerBody;
        WaterStream subscribed;
        Vector3 spawn, velocity, desired, modelScale, modelPosition;
        Quaternion rotation;
        float sampleClock, splashClock, windup, groundClock, deathAge = 30, flash;
        float damageClock,attackClock,entryClock,entryLength,stuckClock;bool recovering;
        Vector3 entryStart,entryCrest,entryEnd;bool emerging;
        static readonly float[] steerAngles={45,-45,85,-85};
        readonly RaycastHit[] arrivalGround=new RaycastHit[8];
        readonly Color barkColor=new Color(.27f,.225f,.16f);
        int reset;
        int lastFreezeAction = -1;
        bool initialized;
        MaterialPropertyBlock properties;
        void Awake() { Initialize(); }
        void OnEnable() { if (initialized) Subscribe(); }
        void OnDisable() { Unsubscribe();ClearRestraint(false); }
        void OnDestroy() { Unsubscribe(); }
        void Subscribe()
        {
            if (subscribed == water) return;
            Unsubscribe(); subscribed = water;
            if (subscribed != null) subscribed.FreezingAdvanced += OnFreezingFront;
        }
        void Unsubscribe() { if (subscribed != null) subscribed.FreezingAdvanced -= OnFreezingFront; subscribed = null; }
        public void Initialize()
        {
            if (!initialized)
            {
                if (model == null || player == null || water == null) return;
                body = GetComponent<CharacterController>(); playerBody=player.GetComponent<CharacterController>(); if(locomotion==null)locomotion=GetComponent<WitheredLocomotion>(); spawn = transform.position; rotation = transform.rotation;
                modelScale = model.localScale; modelPosition = model.localPosition;
                properties = new MaterialPropertyBlock();if(water!=null)incomingImpact=new WaterImpactAccumulator(water.dropletBudget); initialized = true; ResetEnemy();
            }
            Subscribe();
        }
        public void ResetEnemy()
        {
            if (!initialized) return;
            body.enabled = false; transform.SetPositionAndRotation(spawn, rotation); body.enabled = true;
            attackExecutionRemaining=0;locomotion?.ResetMotion();LastImpactTier=WaterImpactTier.Weak;
            RemainingHealth = health*Mathf.Max(.1f,healthMultiplier); Active = false; LiquidImpactCount = FreezeHitCount = LastLiquidContacts = 0;
            ClearRestraint(false);thawGraceRemaining=0;TacticalFreezeCount=HardImpactCount=0;IsWaterborne=false;WaterLaunchCount=WaterLandingCount=0;launchAge=0;
            incomingImpact?.Reset();lastFreezeAction = -1;
            waterBalance=waterBalanceClock=shoveFollowupRemaining=knockdownRemaining=knockdownProtection=0;
            KnockdownCount=0;balanceDirection=transform.forward;
            knockdownGroundFeedbackSent=false;
            model.gameObject.SetActive(true);appearance?.ResetPresentation();landingRecovery=0;PursuitSpeedMultiplier=1;LiquidDamageCount=AttackCount=0;Arriving=false;attackClock=damageClock=stuckClock=0;recovering=false;
            sampleClock = splashClock = windup = groundClock = flash = 0;
            deathAge = ashLifetime + 1; velocity = desired = LastWaterVelocity = Vector3.zero;
            model.localScale = modelScale; model.localPosition = modelPosition; model.localRotation = Quaternion.identity;
            if (ash != null) ash.gameObject.SetActive(false);
            SetColor(barkColor);
            if (flames != null) { flames.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); flames.gameObject.SetActive(false); }
            ResetNavigation();RecoveryAttempts=RecoveryCollapseCount=0;
            reset = player.ResetVersion;
        }
        void Update() { Simulate(Time.deltaTime); }
        public void Simulate(float dt)
        {
            Initialize(); if (!initialized || dt <= 0) return;
            if (reset != player.ResetVersion) ResetEnemy();
            attackExecutionRemaining=Mathf.Max(0,attackExecutionRemaining-dt);
            splashClock = Mathf.Max(0,splashClock-dt); flash = Mathf.Max(0,flash-dt);
            if (Defeated) { AnimateDefeat(dt); return; }
            thawGraceRemaining=Mathf.Max(0,thawGraceRemaining-dt);
            if(IsFrozen){
                freezeRemaining=Mathf.Max(0,freezeRemaining-dt);
                if(freezeRemaining<=0||restraintIce==null||!restraintIce.IsSolid||!HasRestraintIce()||restraintIce.RecoverableWaterCount<=0)ClearRestraint(true);
                else {damageClock=Mathf.Max(0,damageClock-dt);sampleClock-=dt;if(sampleClock<=0){SampleLiquid(Mathf.Max(dt,waterSampleInterval));sampleClock=waterSampleInterval;}return;}
            }
            if(Arriving){var from=transform.position;AdvanceArrival(dt);if(encounter!=null&&encounter.fountain!=null)transform.position=from+encounter.fountain.ConstrainEnemyStep(from,transform.position-from,body.radius);damageClock=Mathf.Max(0,damageClock-dt);sampleClock-=dt;if(sampleClock<=0){SampleLiquid(Mathf.Max(dt,waterSampleInterval));sampleClock=waterSampleInterval;}return;}
            damageClock=Mathf.Max(0,damageClock-dt);landingRecovery=Mathf.Max(0,landingRecovery-dt);
            AdvanceBalance(dt);
            if(encounter!=null){var camera=encounter.story.bending.view;var v=camera.WorldToViewportPoint(transform.position+Vector3.up);PursuitInView=v.z>0&&v.x>=0&&v.x<=1&&v.y>=0&&v.y<=1;bool close=Vector3.Distance(player.transform.position,transform.position)<=encounter.closeThreatDistance||attackClock>0;float multiplier=PursuitInView||close?1:encounter.offscreenSpeedMultiplier;PursuitSpeedMultiplier=Mathf.Lerp(PursuitSpeedMultiplier,multiplier,1-Mathf.Exp(-encounter.pursuitSpeedResponsiveness*dt));}
            bool insideArea = activationArea.Contains(player.transform.position);
            if (!insideArea && encounter!=null && encounter.story.combatPractice && Active)
            {
                Active=false;
                desired=Vector3.zero;
                attackClock=attackExecutionRemaining=0;
                recovering=false;
                groundClock=0;
            }
            bool safe = insideArea && player.DownwardSpeed < 4 &&
                (player.HasGroundProbe || playerBody.isGrounded);
            if (!Active && safe && Vector3.Distance(player.transform.position,transform.position) < detectionRange)
            { Active = true; windup = anticipation; }
            sampleClock -= dt;
            if (sampleClock <= 0) { SampleLiquid(Mathf.Max(dt,waterSampleInterval)); sampleClock = waterSampleInterval; }
            if(Defeated)return;
            windup = Mathf.Max(0,windup-dt); groundClock -= dt;
            AdvanceAttack(dt);
            if (groundClock <= 0)
            {
                groundClock = .12f;
                var goal=player.transform.position;
                var sanctuary=encounter!=null?encounter.atmosphere:null;
                if(encounter!=null&&encounter.journey!=null&&encounter.journey.isActiveAndEnabled)goal=encounter.journey.PursuitTarget(this,goal);
                if(sanctuary!=null&&(sanctuary.Contains(player.transform.position)||sanctuary.Contains(transform.position)))goal=sanctuary.DryShore(transform.position);
                navigationGoal=goal;
                var toward = Vector3.ProjectOnPlane(goal-transform.position,Vector3.up);
                pursuitRequested=Active&&windup<=0&&attackClock<=0&&!IsRecoveringFromFall&&toward.magnitude>stoppingDistance&&(encounter==null||encounter.Running);
                WaitingForReachableTarget=Active&&Mathf.Abs(goal.y-transform.position.y)>elevatedTargetTolerance;
                if(pursuitRequested&&locomotion!=null&&locomotion.TryDescend(goal)){desired=Vector3.zero;return;}
                var steerTarget=recoveryStage>0?Vector3.ProjectOnPlane(repositionGoal-transform.position,Vector3.up):toward;
                desired=pursuitRequested&&steerTarget.sqrMagnitude>.01f?(recoveryStage>0?steerTarget.normalized:Steer(locomotion!=null?locomotion.Direction(toward.normalized):toward.normalized))*speed:Vector3.zero;
                if (!Physics.Raycast(transform.position+desired*.3f+Vector3.up*2,Vector3.down,5,~0,QueryTriggerInteraction.Ignore)) desired = Vector3.zero;
            }
            var horizontal = Vector3.MoveTowards(Vector3.ProjectOnPlane(velocity,Vector3.up),Vector3.zero,(IsWaterborne?airborneDrag:knockbackDeceleration)*dt);
            float vertical = body.isGrounded && velocity.y <= 0 ? -2 : Mathf.Max(-22,velocity.y-gravity*dt);
            velocity = horizontal + Vector3.up*vertical;
            var walking=locomotion!=null?locomotion.Velocity(desired,PursuitSpeedMultiplier,dt):desired*PursuitSpeedMultiplier;
            var step=(walking+velocity)*dt;
            if(encounter!=null&&encounter.fountain!=null)step=encounter.fountain.ConstrainEnemyStep(transform.position,step,body.radius);
            var beforeMove=transform.position;
            var moveFlags=body.Move(step);
            if(IsWaterborne){
                launchAge+=dt;
                if((moveFlags&CollisionFlags.Above)!=0&&velocity.y>0)velocity.y=0;
                if(launchAge>.08f&&velocity.y<=0&&((moveFlags&CollisionFlags.Below)!=0||body.isGrounded)){
                    IsWaterborne=false;WaterLandingCount++;velocity=Vector3.ProjectOnPlane(velocity,Vector3.up)*.35f-Vector3.up*2;
                    landingRecovery=landingRecoveryDuration;windup=landingRecoveryDuration;groundClock=0;
                    appearance?.GroundImpact(transform.position);appearance?.PlayDamage(WitheredSoundscape.Sound.Fracture,.9f);appearance?.PlayDamage(WitheredSoundscape.Sound.Cry,.6f);
                }
            }
            AdvanceNavigation(dt,beforeMove);
            if(Defeated)return;
            if(encounter!=null&&!encounter.playableArea.Contains(transform.position)){gameObject.SetActive(false);return;}
            if (desired.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(desired),1-Mathf.Exp(-6*dt));
            float reactionAge=Mathf.Clamp(.25f-flash,0,.25f);
            float reaction=flash>0?Mathf.Sin(Mathf.PI*reactionAge/.25f)*Mathf.Exp(-reactionAge*5):0;
            model.localPosition = modelPosition + Vector3.up*(-reaction*.025f-LandingPose*.55f-(appearance!=null?appearance.AttackLowering:0));
            model.localRotation = Quaternion.Euler(-reaction*11,0,0);
            model.localScale = modelScale*(1+(windup>0?Mathf.Sin(windup*18)*.06f:Mathf.Sin(Time.time*6)*.025f)*(appearance!=null?appearance.bodyPulseScale:.2f));
            ApplyBalancePose();
            if(IsWaterborne){var local=transform.InverseTransformDirection(launchDirection);var axis=Vector3.Cross(Vector3.up,local);if(axis.sqrMagnitude<.01f)axis=Vector3.right;model.localRotation=Quaternion.AngleAxis(Mathf.Min(115,launchAge*185),axis.normalized);model.localScale=modelScale;}
            SetColor(flash > 0 ? (impactTuning!=null?impactTuning.ColorFor(LastImpactTier):new Color(.65f,.8f,.78f)) : barkColor);
            // Retain aggro on unreachable targets; local recovery replaces silent offscreen retirement.
        }
        void ResetNavigation()
        {
            recoveryStage=0;recoveryTime=recoveryRetry=immobileAge=stuckClock=0;
            pursuitRequested=WaitingForReachableTarget=false;navigationGoal=transform.position;
            
        }
        void AdvanceNavigation(float dt,Vector3 beforeMove)
        {
            if(!enableStuckRecovery||!Active||Arriving||IsRecoveringFromFall||windup>0||attackClock>0||
                (encounter!=null&&!encounter.Running)||survival!=null&&survival.IsDead)
            {ResetNavigation();return;}
            recoveryRetry=Mathf.Max(0,recoveryRetry-dt);
            bool moved=Vector3.ProjectOnPlane(transform.position-beforeMove,Vector3.up).magnitude>.12f*dt;
            // Actual motion resets the trap timer. Elevation, attacks and water/shove recoil do not count as traps.
            if(!pursuitRequested||WaitingForReachableTarget||moved||Vector3.ProjectOnPlane(velocity,Vector3.up).sqrMagnitude>.04f)immobileAge=0;
            else immobileAge+=dt;
            if(recoveryStage>0)
            {
                recoveryTime-=dt;
                if(Vector3.ProjectOnPlane(repositionGoal-transform.position,Vector3.up).magnitude<.3f)
                {
                    if(recoveryStage==1&&TryDogleg()){recoveryStage=2;groundClock=0;return;}
                    recoveryStage=0;stuckClock=0;groundClock=0;
                }
                else if(recoveryTime<=0){recoveryStage=0;stuckClock=0;recoveryRetry=recoveryRetryInterval;groundClock=0;}
            }
            else if(pursuitRequested)
            {
                if(moved)stuckClock=0;else stuckClock+=dt;
                if(stuckClock>=blockedBeforeReposition&&recoveryRetry<=0)
                {
                    RecoveryAttempts++;stuckClock=0;recoveryRetry=recoveryRetryInterval;
                    if(TryReposition()){recoveryStage=1;groundClock=0;}
                }
            }
            else stuckClock=0;
            
            if(immobileAge>=trappedCollapseAfter&&RecoveryAttempts>=attemptsBeforeCollapse&&!WaitingForReachableTarget)
            {
                RecoveryCollapseCount++;RemainingHealth=0;appearance?.GroundImpact(transform.position);
                Defeat(transform.position);ResetNavigation();
            }
        }
        bool TryReposition()
        {
            var forward=Vector3.ProjectOnPlane(navigationGoal-transform.position,Vector3.up).normalized;
            if(forward.sqrMagnitude<.01f)forward=transform.forward;
            float sign=((GetInstanceID()+RecoveryAttempts)&1)==0?1:-1;
            foreach(float angle in recoveryAngles)
                if(LocalStep(Quaternion.Euler(0,angle*sign,0)*forward,localRepositionDistance,out repositionGoal))
                {RecoveryTimeBudget();return true;}
            return false;
        }
        static readonly float[] recoveryAngles={110,-110,150,-150,180,75,-75,40,-40};
        bool TryDogleg()
        {
            var forward=Vector3.ProjectOnPlane(navigationGoal-transform.position,Vector3.up).normalized;
            var side=Vector3.Cross(Vector3.up,forward);float sign=((GetInstanceID()+RecoveryAttempts)&1)==0?1:-1;
            if(LocalStep(side*sign,localRepositionDistance,out repositionGoal)||LocalStep(-side*sign,localRepositionDistance,out repositionGoal))
            {RecoveryTimeBudget();return true;}
            return false;
        }
        void RecoveryTimeBudget()
        {recoveryTime=Mathf.Clamp(Vector3.Distance(transform.position,repositionGoal)/Mathf.Max(.3f,speed*PursuitSpeedMultiplier)+.8f,1,7);}
        bool LocalStep(Vector3 direction,float distance,out Vector3 target)
        {
            target=transform.position+direction*distance;
            int count=Physics.RaycastNonAlloc(target+Vector3.up*2.5f,Vector3.down,recoveryHits,5,~0,QueryTriggerInteraction.Ignore);
            if(count==recoveryHits.Length)return false;float best=float.MaxValue;RaycastHit floor=default;
            for(int i=0;i<count;i++)
            {
                var h=recoveryHits[i];if(h.transform.IsChildOf(transform)||h.collider.GetComponentInParent<FireGhoul>()!=null||h.collider.GetComponentInParent<FirstPersonMotor>()!=null||h.distance>=best)continue;
                best=h.distance;floor=h;
            }
            if(best==float.MaxValue||Vector3.Angle(floor.normal,Vector3.up)>body.slopeLimit+.5f||floor.point.y<transform.position.y-1.2f)return false;
            target=floor.point;
            if(encounter!=null&&(!encounter.playableArea.Contains(target)||(encounter.atmosphere!=null&&encounter.atmosphere.Contains(target))||(encounter.fountain!=null&&encounter.fountain.Contains(target))))return false;
            float radius=Mathf.Max(.1f,body.radius-.025f),half=Mathf.Max(0,body.height*.5f-body.radius);
            float lift=body.radius*(1/Mathf.Max(.3f,floor.normal.y)-1)+.07f;
            Vector3 end=target+body.center+Vector3.up*lift;
            int overlaps=Physics.OverlapCapsuleNonAlloc(end-Vector3.up*half,end+Vector3.up*half,radius,recoveryOverlaps,~0,QueryTriggerInteraction.Ignore);
            if(overlaps==recoveryOverlaps.Length)return false;
            for(int i=0;i<overlaps;i++)if(!recoveryOverlaps[i].transform.IsChildOf(transform))return false;
            Vector3 start=transform.TransformPoint(body.center)+Vector3.up*.07f,delta=end-start;
            int hits=Physics.CapsuleCastNonAlloc(start-Vector3.up*half,start+Vector3.up*half,radius,delta.normalized,recoveryHits,delta.magnitude,~0,QueryTriggerInteraction.Ignore);
            if(hits==recoveryHits.Length)return false;
            for(int i=0;i<hits;i++)if(!recoveryHits[i].transform.IsChildOf(transform))return false;
            return true;
        }
        internal void Capsule(out Vector3 bottom,out Vector3 top)
        {
            Vector3 centre = transform.TransformPoint(body.center);
            bottom = centre-Vector3.up*(body.height*.5f-body.radius);
            top = centre+Vector3.up*(body.height*.5f-body.radius);
            // The visual body falls, but the approved locomotion capsule stays upright. Water tests
            // follow the prone body so streams and freezing can still reach it at ground level.
            if(IsKnockedDown)
            {
                var rotation=Quaternion.FromToRotation(Vector3.up,balanceDirection);
                rotation=Quaternion.Slerp(Quaternion.identity,rotation,KnockdownPose);
                var anchor=transform.position+Vector3.up*(body.radius*1.6f*KnockdownPose);
                bottom=anchor+rotation*(Vector3.up*body.radius);
                top=anchor+rotation*(Vector3.up*(body.height-body.radius));
            }
        }
        void SampleLiquid(float interval)
        {
            Capsule(out var bottom,out var top);
            var config=WaterImpactTuning.Resolve(impactTuning);
            if(incomingImpact==null)incomingImpact=new WaterImpactAccumulator(water.dropletBudget);
            if(playerMomentum==null&&player!=null)playerMomentum=player.GetComponent<WaterMomentum>();
            Vector3 heldLocomotion = player != null ? player.LocomotionVelocity : Vector3.zero;
            if (playerBody != null) heldLocomotion.y = playerBody.velocity.y;
            var hit=incomingImpact.Sample(water,bottom,top,body.radius+liquidContactPadding,interval,config,1/Mathf.Max(.2f,knockbackMultiplier),
                heldLocomotion:heldLocomotion,useActualSweep:true,glanceReceiver:transform,
                glanceTolerance:liquidGlanceStrength > 0f ? liquidGlanceTolerance : 0f,
                glanceMinimumSpeed:liquidGlanceMinimumSpeed,
                allowHeldOffense:playerMomentum==null||playerMomentum.AllowsHeldOffense);
            if(IsFrozen)incomingImpact.CommitLaunch(); // Restraint cannot store a pending launch for thaw.
            LastLiquidContacts=hit.ContactCount;LastWaterVelocity=hit.Velocity;
            float magnitude=hit.Speed;
            if(!hit.Contact||magnitude<=stationarySpeed)return;
            var point=hit.Point;var motion=hit.Velocity;
            float strength=config.Momentum(magnitude);
            var fullTransfer=motion.normalized*Mathf.Min(maximumWaterKnockback,(magnitude-stationarySpeed)*velocityTransfer)*knockbackMultiplier;
            fullTransfer.y=Mathf.Clamp(fullTransfer.y*verticalTransfer,-2,maximumWaterLift);
            if (hit.Glancing) fullTransfer *= liquidGlanceStrength;
            var transfer=fullTransfer*hit.Response;
            bool strike=damageClock<=0&&magnitude>=MinimumImpactSpeed&&incomingImpact.DamageReady;
            bool launch=!IsFrozen&&incomingImpact.LaunchReady&&(strike||incomingImpact.DamageCommitted);
            if(!IsFrozen&&hit.IncomingCount>0&&(!IsWaterborne||strike)&&
               (strike||transfer.sqrMagnitude>Vector3.ProjectOnPlane(velocity,Vector3.up).sqrMagnitude))
                velocity=new Vector3(transfer.x,Mathf.Max(velocity.y,transfer.y),transfer.z);
            if(!IsKnockedDown&&!IsFrozen&&hit.IncomingCount>0)windup=Mathf.Max(windup,.12f);
            if(hit.FirstContact&&hit.IncomingCount>0){
                LastImpactTier=WaterImpactTier.Weak;flash=config.flashDuration;
                if(!strike){feedback?.WaterStrike(point,motion,WaterImpactTier.Weak,config);appearance?.PlayDamage(WitheredSoundscape.Sound.Twig,.2f);}
                LiquidImpactCount++;
            }
            if(strike){
                incomingImpact.CommitDamage();damageClock=liquidDamageInterval;LiquidDamageCount++;
                LastImpactTier=ClassifyImpact(magnitude);float damage=DamageForSpeed(magnitude);
                if (hit.Glancing) damage *= liquidGlanceStrength;
                if(magnitude<Mathf.Lerp(MinimumImpactSpeed,SolidImpactSpeed,.25f))damage*=Mathf.Clamp01(weakLiquidDamageMultiplier);
                RemainingHealth=Mathf.Max(0,RemainingHealth-damage);
                if(!Defeated)appearance?.PlayDamage(LastImpactTier==WaterImpactTier.Weak?WitheredSoundscape.Sound.Twig:WitheredSoundscape.Sound.Fracture,LastImpactTier==WaterImpactTier.Weak?.4f:LastImpactTier==WaterImpactTier.Solid?.7f:1);
                feedback?.WaterStrike(point,motion,LastImpactTier,config);
                flash=config.flashDuration;attackClock=attackExecutionRemaining=0;recovering=false;
                if(!hit.Glancing&&magnitude>=hardImpactSpeed){HardImpactCount++;feedback?.HardWaterImpact(point,motion,strength);encounter?.soundscape?.Debris(point,strength);}
                if(Defeated){DefeatFromImpact(point,motion);return;}
            }
            if(launch&&motion.y>-magnitude*.65f){incomingImpact.CommitLaunch();LaunchFromWater(fullTransfer,motion);}
            else if(!IsFrozen&&hit.IncomingCount>0)RegisterLiquidBalance(transfer);
            if(hit.IncomingCount>0&&splashClock<=0&&!hit.FirstContact&&!strike){feedback?.Emit(WaterGameFeel.Impact.WaterPush,point,Mathf.Lerp(.12f,.65f,strength*hit.Response));splashClock=impactCooldown;}
        }
        void LaunchFromWater(Vector3 transfer,Vector3 motion){
            Arriving=emerging=false;body.enabled=true;IsWaterborne=true;WaterLaunchCount++;launchAge=0;
            launchDirection=Vector3.ProjectOnPlane(motion,Vector3.up).normalized;if(launchDirection.sqrMagnitude<.01f)launchDirection=transform.forward;
            velocity=new Vector3(transfer.x,Mathf.Clamp(Mathf.Max(transfer.y,launchLift*Mathf.Sqrt(Mathf.Clamp(knockbackMultiplier,.2f,2))),1,7),transfer.z);
            knockdownRemaining=0;knockdownProtection=0;desired=Vector3.zero;attackClock=attackExecutionRemaining=0;recovering=false;windup=0;ResetNavigation();
        }
        public void PlaceWaiting(Vector3 feet,Quaternion facing){Initialize();ResetEnemy();body.enabled=false;transform.SetPositionAndRotation(feet,facing);body.enabled=true;Active=false;windup=anticipation;}
        void OnFreezingFront(IReadOnlyList<WaterStream.Droplet> section,Vector3? previous)
        {
            if ((!enableFreezingDamage&&!enableTacticalFreezing) || !initialized || Defeated || !isActiveAndEnabled) return;
            if (lastFreezeAction == water.ProgressiveFreezeActionId) return;
            Capsule(out var bottom,out var top);
            float radius = body.radius+water.dropletRadius+freezeContactPadding;
            foreach (var drop in section)
            {
                var from = previous ?? drop.position;
                if (WaterStream.SegmentDistanceSquared(from,drop.position,bottom,top,out var point) <= radius*radius)
                {
                    lastFreezeAction = water.ProgressiveFreezeActionId;
                    if(enableTacticalFreezing){
                        if(IsFrozen||thawGraceRemaining>0)return;
                        restraintIce=water.LastProgressiveStructure;if(restraintIce==null||!restraintIce.IsSolid)return;
                        freezeRemaining=Mathf.Max(.5f,freezeDuration);TacticalFreezeCount++;
                        desired=velocity=Vector3.zero;attackClock=attackExecutionRemaining=0;recovering=false;ResetNavigation();
                        appearance?.SetFrozen(true);appearance?.PlayDamage(WitheredSoundscape.Sound.Freezing,.7f);return;
                    }
                    appearance?.PlayDamage(WitheredSoundscape.Sound.Freezing,.85f);FreezeHitCount++; RemainingHealth = Mathf.Max(0,RemainingHealth-freezingDamage);
                    if (Defeated) Defeat(point); else { flash = .18f; feedback?.Emit(WaterGameFeel.Impact.FreezeAttack,point); }
                    return;
                }
                previous = drop.position;
            }
        }
        bool HasRestraintIce(){foreach(var ice in water.FrozenStructures)if(ice==restraintIce)return true;return false;}
        void ClearRestraint(bool grace){freezeRemaining=0;restraintIce=null;appearance?.SetFrozen(false);if(grace){thawGraceRemaining=Mathf.Max(.25f,thawGraceDuration);desired=velocity=Vector3.zero;attackClock=attackExecutionRemaining=0;recovering=false;windup=0;groundClock=0;}}
        void Defeat(Vector3 contact)=>DefeatFromImpact(contact,Vector3.zero);
        void DefeatFromImpact(Vector3 contact,Vector3 fatalMotion)
        {
            ClearRestraint(false);IsWaterborne=false;deathAge = 0; desired = velocity = Vector3.zero; body.enabled = false;
            SetColor(new Color(.45f,1,1.3f));
            if (flames != null) flames.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            if(encounter!=null&&encounter.remains!=null){encounter.remains.Add(this,fatalMotion);model.gameObject.SetActive(false);if(ash!=null)ash.gameObject.SetActive(false);}
            else if(ash!=null){ash.position=transform.position+Vector3.up*.03f;ash.gameObject.SetActive(true);}
            appearance?.PlayDamage(WitheredSoundscape.Sound.Lethal,1);
            if(meleeVariant!=MeleeVariant.Standard)encounter?.soundscape?.Debris(contact,meleeVariant==MeleeVariant.Large?1:.45f);
            if(enableFreezingDamage&&FreezeHitCount>0)feedback?.Emit(WaterGameFeel.Impact.FreezeAttack,contact,.55f);
            else if(encounter==null||encounter.soundscape==null)feedback?.Emit(WaterGameFeel.Impact.WitheredBreak,contact);
        }
        void AnimateDefeat(float dt)
        {
            deathAge += dt;if(encounter!=null&&encounter.remains!=null)return; float t = Mathf.Clamp01(deathAge/.55f);
            model.localPosition = modelPosition+Vector3.up*(Mathf.Sin(t*Mathf.PI)*.22f);
            model.localRotation = Quaternion.Euler(-t*35,deathAge*230,t*85);
            model.localScale = modelScale*(1-t);
            if (ash != null) ash.gameObject.SetActive(deathAge<ashLifetime);
        }
        void SetColor(Color color)
        { if(appearance!=null){appearance.Tint(color);return;}if (bodyRenderer == null) return; bodyRenderer.GetPropertyBlock(properties); properties.SetColor("_BaseColor",color); bodyRenderer.SetPropertyBlock(properties); }
        public void BeginArrival(Vector3 from,Vector3 crest,Vector3 end,float duration)
        {
            Initialize();ResetEnemy();StartFall(from,crest,end,duration);
        }
        // A live creature descending must keep its health, water-strike history and encounter owner.
        public void BeginDescent(Vector3 from,Vector3 crest,Vector3 end,float duration){Initialize();StartFall(from,crest,end,duration);}
        void StartFall(Vector3 from,Vector3 crest,Vector3 end,float duration){
            body.enabled=true;emerging=false;entryStart=from;entryCrest=crest;entryEnd=end;entryLength=Mathf.Max(.5f,duration);entryClock=0;Arriving=true;landingRecovery=0;transform.position=from;Active=true;
            desired=velocity=Vector3.zero;attackClock=attackExecutionRemaining=0;recovering=false;ResetNavigation();
        }
        public void ReceiveShove(Vector3 force,float stagger)
        {
            if(Defeated||Arriving||IsFrozen||force.sqrMagnitude<.01f)return;
            Initialize();velocity=Vector3.ClampMagnitude(force*knockbackMultiplier,10);
            desired=Vector3.zero;attackClock=attackExecutionRemaining=0;recovering=false;Active=true;
            // Further impacts still push, but never restart the fall/get-up clock.
            if(IsKnockedDown){appearance?.PlayDamage(WitheredSoundscape.Sound.Rattle,.25f);return;}
            windup=Mathf.Max(windup,stagger);flash=.25f;
            if(landingRecovery<=0&&knockdownProtection<=0)
            {
                if(shoveFollowupRemaining>0){BeginKnockdown(force);return;}
                shoveFollowupRemaining=shoveFollowupWindow;
                SetBalanceDirection(force);
                appearance?.PlayDamage(WitheredSoundscape.Sound.Twig,.75f);
            }
            else appearance?.PlayDamage(WitheredSoundscape.Sound.Fracture,.65f);
        }
        void SetBalanceDirection(Vector3 force)
        {
            var flat=Vector3.ProjectOnPlane(force,Vector3.up);
            balanceDirection=flat.sqrMagnitude>.001f?flat.normalized:transform.forward;
        }
        void RegisterLiquidBalance(Vector3 force)
        {
            if(IsRecoveringFromFall||knockdownProtection>0||waterBalanceClock>0||force.magnitude<minimumBalanceImpulse)return;
            waterBalanceClock=waterBalanceInterval;
            waterBalance+=force.magnitude;
            if(waterBalance>=waterBalanceThreshold)BeginKnockdown(force);
        }
        void BeginKnockdown(Vector3 force)
        {
            if(IsRecoveringFromFall||knockdownProtection>0||Defeated)return;
            SetBalanceDirection(force);
            knockdownRemaining=KnockdownDuration;KnockdownCount++;
            knockdownGroundFeedbackSent=false;
            waterBalance=shoveFollowupRemaining=0;
            desired=Vector3.zero;windup=attackClock=attackExecutionRemaining=0;recovering=false;stuckClock=0;
            appearance?.PlayDamage(WitheredSoundscape.Sound.Fracture,1);
            appearance?.PlayDamage(WitheredSoundscape.Sound.Cry,.85f);
        }
        void AdvanceBalance(float dt)
        {
            waterBalance=Mathf.MoveTowards(waterBalance,0,waterBalanceDecay*dt);
            waterBalanceClock=Mathf.Max(0,waterBalanceClock-dt);
            shoveFollowupRemaining=Mathf.Max(0,shoveFollowupRemaining-dt);
            knockdownProtection=Mathf.Max(0,knockdownProtection-dt);
            if(!IsKnockedDown)return;
            knockdownRemaining=Mathf.Max(0,knockdownRemaining-dt);
            if(!knockdownGroundFeedbackSent&&KnockdownDuration-knockdownRemaining>=knockdownFallTime&&body.isGrounded)
            {
                knockdownGroundFeedbackSent=true;
                appearance?.GroundImpact(transform.position+balanceDirection*body.height*.45f);
            }
            if(knockdownRemaining<=0)
            {
                knockdownProtection=knockdownGraceTime;
                groundClock=0;waterBalance=0;shoveFollowupRemaining=0;windup=0;
            }
        }
        void ApplyBalancePose()
        {
            if(IsKnockedDown)
            {
                var local=transform.InverseTransformDirection(balanceDirection);
                model.localRotation=Quaternion.Slerp(Quaternion.identity,Quaternion.FromToRotation(Vector3.up,local),KnockdownPose);
                model.localPosition=modelPosition+Vector3.up*(body.radius*1.6f*KnockdownPose);
                model.localScale=modelScale;
            }
            else if(Destabilized)
            {
                var local=transform.InverseTransformDirection(balanceDirection);
                var lean=Quaternion.FromToRotation(Vector3.up,local);
                model.localRotation=Quaternion.Slerp(Quaternion.identity,lean,.09f*Mathf.Clamp01(shoveFollowupRemaining/.3f))*model.localRotation;
            }
        }
        public void BeginEmergence(Vector3 point,float duration){BeginArrival(point-Vector3.up*2.2f,point,point,duration);emerging=true;Active=false;feedback?.Emit(WaterGameFeel.Impact.Soil,point,.4f);}
        void AdvanceArrival(float dt)
        {
            var previousPosition=transform.position;entryClock+=dt;float t=Mathf.Clamp01(entryClock/entryLength);
            transform.position=emerging?Vector3.Lerp(entryStart,entryEnd,Mathf.SmoothStep(0,1,t)):t<.22f?Vector3.Lerp(entryStart,entryCrest,t/.22f):Vector3.Lerp(entryCrest,entryEnd,Mathf.Pow((t-.22f)/.78f,2));
            if(!emerging&&t>.22f&&transform.position.y<previousPosition.y){
                var origin=new Vector3(transform.position.x,previousPosition.y+.2f,transform.position.z);float drop=previousPosition.y-transform.position.y+.3f;
                int count=Physics.RaycastNonAlloc(origin,Vector3.down,arrivalGround,drop,~0,QueryTriggerInteraction.Ignore);float best=float.MaxValue;
                for(int i=0;i<count;i++){var h=arrivalGround[i];if(h.collider.GetComponentInParent<FireGhoul>()!=null||h.collider.transform.IsChildOf(player.transform)||h.normal.y<.55f||h.point.y>previousPosition.y+.05f||h.distance>=best)continue;best=h.distance;entryEnd=h.point;t=1;entryClock=entryLength;}
                if(t>=1)transform.position=entryEnd;
            }
            var toward=entryEnd-entryStart;toward.y=0;if(toward.sqrMagnitude>.01f)transform.rotation=Quaternion.LookRotation(toward);
            if(!emerging)model.localRotation=Quaternion.Euler(-25*Mathf.Sin(t*Mathf.PI),0,15*Mathf.Sin(t*Mathf.PI));
            if(t>=1){bool fell=!emerging;Arriving=false;Active=true;body.enabled=true;landingRecovery=fell?landingRecoveryDuration:0;windup=fell?landingRecoveryDuration:1.2f;emerging=false;groundClock=0;if(fell){appearance?.GroundImpact(entryEnd);appearance?.PlayDamage(WitheredSoundscape.Sound.Fracture,.9f);appearance?.PlayDamage(WitheredSoundscape.Sound.Cry,.85f);}}

        }
        Vector3 Steer(Vector3 forward)
        {
            var origin=transform.position+Vector3.up*.7f;
            if(!Physics.SphereCast(origin,meleeVariant==MeleeVariant.Standard?.27f:Mathf.Max(.2f,body.radius-.05f),forward,out _,.85f,~0,QueryTriggerInteraction.Ignore))return forward;
            foreach(float angle in steerAngles){var side=Quaternion.Euler(0,angle,0)*forward;if(!Physics.SphereCast(origin,meleeVariant==MeleeVariant.Standard?.27f:Mathf.Max(.2f,body.radius-.05f),side,out _,1,~0,QueryTriggerInteraction.Ignore)&&Physics.Raycast(transform.position+side+Vector3.up*2,Vector3.down,4,~0,QueryTriggerInteraction.Ignore))return side;}
            return Vector3.zero;
        }
        void AdvanceAttack(float dt)
        {
            if(IsRecoveringFromFall||survival==null||encounter==null||!encounter.Running||survival.IsDead||(encounter.atmosphere!=null&&encounter.atmosphere.Contains(player.transform.position))||(encounter.fountain!=null&&encounter.fountain.Contains(player.transform.position))){attackClock=attackExecutionRemaining=0;recovering=false;return;}
            var target=player.transform.position+Vector3.up*.9f;var source=transform.position+Vector3.up*1.1f;
            bool near=Vector3.Distance(target,source)<=attackRange;
            if(Active&&near&&!recovering){var facing=Vector3.ProjectOnPlane(target-transform.position,Vector3.up);if(facing.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(facing),1-Mathf.Exp(-7*dt));}
            if(attackClock>0){attackClock=Mathf.Max(0,attackClock-dt);if(attackClock<=0){if(!recovering){attackExecutionRemaining=attackExecutionDuration;appearance?.PlayDamage(WitheredSoundscape.Sound.Whoosh,.3f);AttackCount++;if(near){bool blocked=Physics.Linecast(source,target,out var hit,~0,QueryTriggerInteraction.Ignore);if(!blocked||(hit.collider!=null&&hit.collider.transform.IsChildOf(player.transform)))survival.TryDamage(attackDamage,transform.position);}
                        recovering=true;attackClock=attackRecovery;}else recovering=false;}return;}
            if(Active&&near&&windup<=0&&Vector3.ProjectOnPlane(velocity,Vector3.up).sqrMagnitude<2){attackClock=attackAnticipation;desired=Vector3.zero;appearance?.PlayDamage(WitheredSoundscape.Sound.Tension,.4f);}
        }
    }
}



