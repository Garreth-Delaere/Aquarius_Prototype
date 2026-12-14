using System.Collections.Generic;
using UnityEngine;
namespace Aquarius.Prototype
{
    // Existing lightweight controller, retained under its original serialized script identity.
    // Withered use aggregated liquid impacts and newly committed progressive freezing.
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
        public enum MeleeVariant { Standard, Small, Large }
        [Header("Melee identity — values are authored per pooled actor")]
        public MeleeVariant meleeVariant;
        [Range(.2f,2)] public float knockbackMultiplier = 1;
        [Range(.5f,1.5f)] public float remainsSpread = 1;
        public CombatSurvival survival;
        public WitheredEncounter encounter;
        public WitheredPresentation appearance;
        [Header("Withered attacks and pressure")]
        [Min(.5f)] public float attackRange=1.85f;
        [Min(.1f)] public float attackAnticipation=.65f,attackRecovery=1.15f;
        [Min(1)] public float attackDamage=25;
        [Header("Aggregated liquid damage - no water expenditure")]
        [Min(0)] public float slowLiquidDamage=5,strongLiquidDamage=15;
        [Min(.1f)] public float liquidDamageInterval=.65f;
        [Min(1)] public float detectionRange = 14;
        [Min(0)] public float speed = 1.5f, anticipation = .5f, stoppingDistance = 1.8f;
        public Bounds activationArea = new Bounds(new Vector3(19,3,-3),new Vector3(24,12,22));
        [Header("Liquid displacement: actual averaged velocity")]
        [Range(.02f,.1f)] public float waterSampleInterval = .033f;
        [Min(0)] public float stationarySpeed = .6f;
        [Min(.1f)] public float strongWaterSpeed = 8;
        [Min(0)] public float velocityTransfer = .9f;
        [Min(0)] public float maximumWaterKnockback = 9;
        [Min(0)] public float knockbackDeceleration = 7;
        [Min(0)] public float maximumWaterLift = 3.5f;
        [Range(0,1)] public float verticalTransfer = .4f;
        [Min(0)] public float gravity = 18;
        [Min(0)] public float liquidContactPadding = .12f;
        [Min(1)] public int contactsForFullPush = 4;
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
        public bool IsRecoveringFromFall=>landingRecovery>0||IsKnockedDown;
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
        CharacterController body;
        WaterStream subscribed;
        Vector3 spawn, velocity, desired, modelScale, modelPosition;
        Quaternion rotation;
        float sampleClock, splashClock, contactGap, lastContactSpeed, windup, groundClock, deathAge = 30, flash;
        float damageClock,attackClock,entryClock,entryLength,stuckClock;bool recovering;
        Vector3 entryStart,entryCrest,entryEnd,lastProgress;bool emerging;
        static readonly float[] steerAngles={45,-45,85,-85};
        readonly RaycastHit[] arrivalGround=new RaycastHit[8];
        readonly Color barkColor=new Color(.27f,.225f,.16f);
        int reset;
        int lastFreezeAction = -1;
        bool initialized;
        MaterialPropertyBlock properties;
        void Awake() { Initialize(); }
        void OnEnable() { if (initialized) Subscribe(); }
        void OnDisable() { Unsubscribe(); }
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
                body = GetComponent<CharacterController>(); spawn = transform.position; rotation = transform.rotation;
                modelScale = model.localScale; modelPosition = model.localPosition;
                properties = new MaterialPropertyBlock(); initialized = true; ResetEnemy();
            }
            Subscribe();
        }
        public void ResetEnemy()
        {
            if (!initialized) return;
            body.enabled = false; transform.SetPositionAndRotation(spawn, rotation); body.enabled = true;
            RemainingHealth = health; Active = false; LiquidImpactCount = FreezeHitCount = LastLiquidContacts = 0;
            lastFreezeAction = -1;
            waterBalance=waterBalanceClock=shoveFollowupRemaining=knockdownRemaining=knockdownProtection=0;
            KnockdownCount=0;balanceDirection=transform.forward;
            knockdownGroundFeedbackSent=false;
            model.gameObject.SetActive(true);appearance?.ResetPresentation();landingRecovery=0;PursuitSpeedMultiplier=1;LiquidDamageCount=AttackCount=0;Arriving=false;attackClock=damageClock=stuckClock=0;recovering=false;lastProgress=transform.position;
            sampleClock = splashClock = lastContactSpeed = windup = groundClock = flash = 0; contactGap = 1;
            deathAge = ashLifetime + 1; velocity = desired = LastWaterVelocity = Vector3.zero;
            model.localScale = modelScale; model.localPosition = modelPosition; model.localRotation = Quaternion.identity;
            if (ash != null) ash.gameObject.SetActive(false);
            SetColor(barkColor);
            if (flames != null) { flames.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); flames.gameObject.SetActive(false); }
            reset = player.ResetVersion;
        }
        void Update() { Simulate(Time.deltaTime); }
        public void Simulate(float dt)
        {
            Initialize(); if (!initialized || dt <= 0) return;
            if (reset != player.ResetVersion) ResetEnemy();
            splashClock = Mathf.Max(0,splashClock-dt); flash = Mathf.Max(0,flash-dt);
            if (Defeated) { AnimateDefeat(dt); return; }
            if(Arriving){var from=transform.position;AdvanceArrival(dt);if(encounter!=null&&encounter.fountain!=null)transform.position=from+encounter.fountain.ConstrainEnemyStep(from,transform.position-from,body.radius);return;}
            damageClock=Mathf.Max(0,damageClock-dt);landingRecovery=Mathf.Max(0,landingRecovery-dt);
            AdvanceBalance(dt);
            if(encounter!=null){var camera=encounter.story.bending.view;var v=camera.WorldToViewportPoint(transform.position+Vector3.up);PursuitInView=v.z>0&&v.x>=0&&v.x<=1&&v.y>=0&&v.y<=1;bool close=Vector3.Distance(player.transform.position,transform.position)<=encounter.closeThreatDistance||attackClock>0;float multiplier=PursuitInView||close?1:encounter.offscreenSpeedMultiplier;PursuitSpeedMultiplier=Mathf.Lerp(PursuitSpeedMultiplier,multiplier,1-Mathf.Exp(-encounter.pursuitSpeedResponsiveness*dt));}
            bool safe = activationArea.Contains(player.transform.position) && player.DownwardSpeed < 4 &&
                (player.HasGroundProbe || player.GetComponent<CharacterController>().isGrounded);
            if (!Active && safe && Vector3.Distance(player.transform.position,transform.position) < detectionRange)
            { Active = true; windup = anticipation; }
            sampleClock -= dt;
            if (sampleClock <= 0) { SampleLiquid(Mathf.Max(dt,waterSampleInterval)); sampleClock = waterSampleInterval; }
            windup = Mathf.Max(0,windup-dt); groundClock -= dt;
            AdvanceAttack(dt);
            if (groundClock <= 0)
            {
                groundClock = .12f;
                var goal=player.transform.position;
                var sanctuary=encounter!=null?encounter.atmosphere:null;
                if(sanctuary!=null&&(sanctuary.Contains(player.transform.position)||sanctuary.Contains(transform.position)))goal=sanctuary.DryShore(transform.position);
                var toward = Vector3.ProjectOnPlane(goal-transform.position,Vector3.up);
                desired = Active && windup <= 0 && attackClock<=0 && !IsRecoveringFromFall && toward.magnitude > stoppingDistance && (encounter==null||encounter.Running) ? Steer(toward.normalized)*speed : Vector3.zero;
                if (!Physics.Raycast(transform.position+desired*.3f+Vector3.up*2,Vector3.down,5,~0,QueryTriggerInteraction.Ignore)) desired = Vector3.zero;
            }
            var horizontal = Vector3.MoveTowards(Vector3.ProjectOnPlane(velocity,Vector3.up),Vector3.zero,knockbackDeceleration*dt);
            float vertical = body.isGrounded && velocity.y <= 0 ? -2 : Mathf.Max(-22,velocity.y-gravity*dt);
            velocity = horizontal + Vector3.up*vertical;
            var step=(desired*PursuitSpeedMultiplier+velocity)*dt;
            if(encounter!=null&&encounter.fountain!=null)step=encounter.fountain.ConstrainEnemyStep(transform.position,step,body.radius);
            body.Move(step);
            if(encounter!=null&&!encounter.playableArea.Contains(transform.position)){gameObject.SetActive(false);return;}
            if (desired.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(desired),1-Mathf.Exp(-6*dt));
            float reactionAge=Mathf.Clamp(.25f-flash,0,.25f);
            float reaction=flash>0?Mathf.Sin(Mathf.PI*reactionAge/.25f)*Mathf.Exp(-reactionAge*5):0;
            model.localPosition = modelPosition + Vector3.up*(-reaction*.025f-LandingPose*.55f);
            model.localRotation = Quaternion.Euler(-reaction*11,0,0);
            model.localScale = modelScale*(1+(windup>0?Mathf.Sin(windup*18)*.06f:Mathf.Sin(Time.time*6)*.025f)*(appearance!=null?appearance.bodyPulseScale:.2f));
            ApplyBalancePose();
            SetColor(flash > 0 ? new Color(.65f,.8f,.78f) : barkColor);
            if(encounter!=null&&Active&&!IsKnockedDown){if((transform.position-lastProgress).sqrMagnitude>.8f){lastProgress=transform.position;stuckClock=0;}else stuckClock+=dt;
                // Retire only distant, out-of-view stalled enemies. Re-enter through the authored arrivals.
                if(stuckClock>encounter.stuckRetirementTime&&Vector3.Distance(player.transform.position,transform.position)>20){var camera=survival.story.bending.view;var v=camera.WorldToViewportPoint(transform.position+Vector3.up);if(v.z<0||v.x<-.2f||v.x>1.2f||v.y<-.2f||v.y>1.2f)gameObject.SetActive(false);}}
        }
        void Capsule(out Vector3 bottom,out Vector3 top)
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
            bool contact = water.TryGetLiquidMotion(bottom,top,body.radius+liquidContactPadding,interval,out var point,out var motion,out int count);
            LastLiquidContacts = count; LastWaterVelocity = motion;
            float magnitude = motion.magnitude;
            if (!contact || magnitude <= stationarySpeed)
            { contactGap += interval; lastContactSpeed = magnitude; return; }
            float strength = Mathf.InverseLerp(stationarySpeed,Mathf.Max(stationarySpeed+.1f,strongWaterSpeed),magnitude);
            var transfer = motion.normalized*Mathf.Min(maximumWaterKnockback,(magnitude-stationarySpeed)*velocityTransfer)*Mathf.Clamp01(count/(float)Mathf.Max(1,contactsForFullPush));
            transfer *= knockbackMultiplier;
            transfer.y = Mathf.Clamp(transfer.y*verticalTransfer,-2,maximumWaterLift);
            // Replace toward a bounded target, never sum impulses from individual droplets.
            velocity = new Vector3(transfer.x,Mathf.Max(velocity.y,transfer.y),transfer.z);
            if(!IsKnockedDown)windup = Mathf.Max(windup,.12f);
            if(damageClock<=0){damageClock=liquidDamageInterval;LiquidDamageCount++;RemainingHealth=Mathf.Max(0,RemainingHealth-Mathf.Lerp(slowLiquidDamage,strongLiquidDamage,strength));if(!Defeated)appearance?.PlayDamage(strength<.5f?WitheredSoundscape.Sound.Twig:WitheredSoundscape.Sound.Fracture,Mathf.Lerp(.5f,.9f,strength));flash=.18f;attackClock=0;recovering=false;
                if(Defeated){Defeat(point);return;}}
            RegisterLiquidBalance(transfer);
            if (splashClock <= 0 && (contactGap >= .1f || magnitude-lastContactSpeed > 2))
            {
                LiquidImpactCount++; feedback?.Emit(WaterGameFeel.Impact.WaterPush,point,Mathf.Lerp(.12f,1,strength));
                splashClock = impactCooldown; flash = .18f;
            }
            contactGap = 0; lastContactSpeed = magnitude;
        }
        void OnFreezingFront(IReadOnlyList<WaterStream.Droplet> section,Vector3? previous)
        {
            if (!initialized || Defeated || !isActiveAndEnabled) return;
            if (lastFreezeAction == water.ProgressiveFreezeActionId) return;
            Capsule(out var bottom,out var top);
            float radius = body.radius+water.dropletRadius+freezeContactPadding;
            foreach (var drop in section)
            {
                var from = previous ?? drop.position;
                if (WaterStream.SegmentDistanceSquared(from,drop.position,bottom,top,out var point) <= radius*radius)
                {
                    lastFreezeAction = water.ProgressiveFreezeActionId;
                    appearance?.PlayDamage(WitheredSoundscape.Sound.Freezing,.85f);FreezeHitCount++; RemainingHealth = Mathf.Max(0,RemainingHealth-freezingDamage);
                    if (Defeated) Defeat(point); else { flash = .18f; feedback?.Emit(WaterGameFeel.Impact.FreezeAttack,point); }
                    return;
                }
                previous = drop.position;
            }
        }
        void Defeat(Vector3 contact)
        {
            deathAge = 0; desired = velocity = Vector3.zero; body.enabled = false;
            SetColor(new Color(.45f,1,1.3f));
            if (flames != null) flames.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            if(encounter!=null&&encounter.remains!=null){encounter.remains.Add(this);model.gameObject.SetActive(false);if(ash!=null)ash.gameObject.SetActive(false);}
            else if(ash!=null){ash.position=transform.position+Vector3.up*.03f;ash.gameObject.SetActive(true);}
            appearance?.PlayDamage(WitheredSoundscape.Sound.Lethal,1);
            if(meleeVariant!=MeleeVariant.Standard)encounter?.soundscape?.Debris(contact,meleeVariant==MeleeVariant.Large?1:.45f);
            if(FreezeHitCount>0)feedback?.Emit(WaterGameFeel.Impact.FreezeAttack,contact,.55f);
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
            Initialize();ResetEnemy();body.enabled=false;emerging=false;entryStart=from;entryCrest=crest;entryEnd=end;entryLength=Mathf.Max(.5f,duration);entryClock=0;Arriving=true;landingRecovery=0;transform.position=from;Active=true;
        }
        public void ReceiveShove(Vector3 force,float stagger)
        {
            if(Defeated||Arriving||force.sqrMagnitude<.01f)return;
            Initialize();velocity=Vector3.ClampMagnitude(force*knockbackMultiplier,10);
            desired=Vector3.zero;attackClock=0;recovering=false;Active=true;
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
            desired=Vector3.zero;windup=attackClock=0;recovering=false;stuckClock=0;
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
            if(t>=1){bool fell=!emerging;Arriving=false;Active=true;body.enabled=true;landingRecovery=fell?landingRecoveryDuration:0;windup=fell?landingRecoveryDuration:1.2f;emerging=false;groundClock=0;lastProgress=transform.position;if(fell){appearance?.GroundImpact(entryEnd);appearance?.PlayDamage(WitheredSoundscape.Sound.Fracture,.9f);appearance?.PlayDamage(WitheredSoundscape.Sound.Cry,.85f);}}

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
            if(IsRecoveringFromFall||survival==null||encounter==null||!encounter.Running||survival.IsDead||(encounter.atmosphere!=null&&encounter.atmosphere.Contains(player.transform.position))||(encounter.fountain!=null&&encounter.fountain.Contains(player.transform.position))){attackClock=0;recovering=false;return;}
            var target=player.transform.position+Vector3.up*.9f;var source=transform.position+Vector3.up*1.1f;
            bool near=Vector3.Distance(target,source)<=attackRange;
            if(Active&&near&&!recovering){var facing=Vector3.ProjectOnPlane(target-transform.position,Vector3.up);if(facing.sqrMagnitude>.01f)transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(facing),1-Mathf.Exp(-7*dt));}
            if(attackClock>0){attackClock=Mathf.Max(0,attackClock-dt);if(attackClock<=0){if(!recovering){AttackCount++;if(near){bool blocked=Physics.Linecast(source,target,out var hit,~0,QueryTriggerInteraction.Ignore);if(!blocked||(hit.collider!=null&&hit.collider.transform.IsChildOf(player.transform)))survival.TryDamage(attackDamage,transform.position);}
                        recovering=true;attackClock=attackRecovery;}else recovering=false;}return;}
            if(Active&&near&&windup<=0&&Vector3.ProjectOnPlane(velocity,Vector3.up).sqrMagnitude<2){attackClock=attackAnticipation;desired=Vector3.zero;feedback?.Emit(WaterGameFeel.Impact.WitheredAttack,source,.35f);}
        }
    }
}



