using UnityEngine;
using UnityEngine.InputSystem;

namespace Aquarius.Prototype
{
    public sealed class FirstPersonLook : MonoBehaviour
    {
        public Transform cameraPivot;
        [Header("Bending precision control")]
        public WaterStream controlledWater;
        [HideInInspector] public bool reduceLookWhileBending=true; // Serialized compatibility only.
        [Tooltip("Enables Ctrl precision control. Ordinary bending always retains original camera behaviour.")]
        public bool enableBendingFocus=true;
        public bool allowBendingCameraLock=true;
        public float Pitch=>pitch;
        bool ctrlRequested;
        public bool BendingActive=>controlledWater!=null&&controlledWater.IsHeld&&!ExternalInputBlocked&&!ExternalCursorReleased;
        public bool BendingFocusActive=>enableBendingFocus&&BendingActive;
        public bool CameraLocked=>ConsumesCrouch(ctrlRequested);
        public bool ConsumesCrouch(bool ctrl)=>false; // Ctrl remains crouch; no camera-lock modifier.
        public void ClearFocusInput(){ctrlRequested=false;AppliedLookMultiplier=1;smoothedPointerRate=AppliedBendingPointerDelta=Vector2.zero;}
        [HideInInspector] public float bendingLookMultiplier=.6f; // Archived experiment; ordinary look is always unchanged.
        public float AppliedLookMultiplier {get;private set;}=1;
        [Tooltip("Smoothing time constant while grasping water, in seconds. Zero uses direct look.")]
        [Range(0f, .25f)] public float bendingLookSmoothing = .065f;
        public bool SmoothBendingLook => BendingActive && bendingLookSmoothing > 0;
        public Vector2 AppliedBendingPointerDelta { get; private set; }
        Vector2 smoothedPointerRate;
        public Vector2 PointerDegrees(Vector2 raw)=>raw*mouseSensitivity;
        [Range(0.01f, 1f)] public float mouseSensitivity = 0.1f;
        [Range(30f, 89f)] public float pitchLimit = 80f;
        [Header("Soft target lock")]
        [SerializeField] bool enableSoftTargetLock;
        [Tooltip("An assigned encounter enables automatic camera entry during active combat.")]
        [SerializeField] WitheredEncounter automaticLockEncounter;
        [SerializeField, Min(.1f)] float lockTrackingResponsiveness = 5f;
        [SerializeField, Min(1f)] float lockMaximumTrackingSpeed = 85f;
        [SerializeField, Min(1f)] float lockSelectionDistance = 20f;
        [SerializeField, Min(1f)] float lockRetentionDistance = 35f;
        [SerializeField, Min(1f)] float lockRangeRecoveryDistance = 33f;
        [Tooltip("Camera-only horizontal margin outside an authored pursuit area while retreating.")]
        [SerializeField, Min(0f)] float lockRetreatMargin = 12f;
        [SerializeField, Min(0f)] float lockReleaseDuration = .5f;
        [SerializeField, Range(5f, 60f)] float lockSuccessionAngle = 40f;
        [SerializeField, Range(20f, 120f)] float lockBreakawayAngle = 65f;
        [SerializeField, Min(1f)] float lockAngularAcceleration = 360f;
        [SerializeField, Min(0f)] float lockObstructionGrace = .5f;
        [SerializeField, Min(0f)] float lockRangeGrace = .65f;
        [SerializeField, Min(0f)] float lockCombatExitGrace = .75f;
        [Tooltip("Fraction of the enemy-centred viewport half-width or half-height where water starts influencing framing.")]
        [SerializeField, Range(.4f, .95f)] float waterFramingOnset = .72f;
        [Tooltip("Maximum view angle away from the enemy for shared water framing.")]
        [SerializeField, Range(0f, 25f)] float maximumWaterFramingDeviation = 12f;
        const float LockSelectionRadius = .45f;
        const float AimViewportInset = .94f;
        const float TrackingSoftEdge = .87f, TrackingHardEdge = .995f;
        readonly RaycastHit[] lockSelectionHits = new RaycastHit[32];
        FireGhoul lockTarget;
        WaterAimReticle aimReticle;
        Camera lockView;
        StreamManipulator bending;
        Vector2 lockedAimAngles;
        bool independentAim, lockInputReady, lockTogglePressed;
        bool releasingLock, keepCenteredForGrasp;
        bool combatEpisode, automaticLockSuppressed, encounterLock;
        Bounds combatEpisodeArea;
        float releaseStartedAt;
        Vector2 releaseOffset, releaseInitialVelocity, trackingAngularVelocity;
        float obstructedAge, outOfRangeAge, outsideCombatAge;
        bool outsideTrackingRange;
        float cameraYawOffset, cameraPitchOffset;

        public bool IndependentAimActive => independentAim;
        public FireGhoul ActiveLockTarget => independentAim && !releasingLock ? lockTarget : null;
        public bool UsesCenteredWaterGuide => independentAim || (keepCenteredForGrasp && BendingActive);

        public Quaternion AimRotation(Transform view)
        {
            return independentAim && view == cameraPivot ? Rotation(lockedAimAngles) : view.rotation;
        }

        static Quaternion Rotation(Vector2 angles) => Quaternion.Euler(angles.y, angles.x, 0f);

        Vector2 Angles(Vector3 direction)
        {
            float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            float elevation = -Mathf.Atan2(direction.y, new Vector2(direction.x, direction.z).magnitude) * Mathf.Rad2Deg;
            return new Vector2(yaw, Mathf.Clamp(elevation, -pitchLimit, pitchLimit));
        }
        [Header("Controls overlay")]
        [Range(16, 32)] public int controlsFontSize = 22;
        public bool showControlsOverlay = false;
        GUIStyle controlsStyle;
        bool externalInputBlocked;
        public bool ExternalCursorReleased {get;set;}
        CombatSurvival survival;
        public bool ExternalInputBlocked
        {
            get { if(survival==null)survival=GetComponent<CombatSurvival>();return externalInputBlocked||(survival!=null&&survival.IsDead); }
            set { externalInputBlocked=value; }
        }
        float pitch;
        bool skipDelta;

        void Start() { Capture(); }
        void Capture() { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; skipDelta = true; }
        void Release() { BeginLockRelease(); ClearFocusInput();Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        void OnDisable() { Release(); ResetCombatCamera(); }
        void OnApplicationFocus(bool focus) { if (!focus) Release(); }
        void Update()
        {
            AppliedBendingPointerDelta = Vector2.zero;
            lockInputReady = false;
            if (controlledWater == null || !controlledWater.IsHeld) keepCenteredForGrasp = false;
            if(ExternalCursorReleased){Release();return;}
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) { Release(); return; }
            if (Mouse.current == null) return;
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame) Capture();
                return;
            }
            if(ExternalInputBlocked){BeginLockRelease();ClearFocusInput();skipDelta=true;return;}
            if (skipDelta) { skipDelta = false; return; }
            // Pointer delta is already accumulated per frame; do not multiply by deltaTime.
            Vector2 raw = Mouse.current.delta.ReadValue();
            ApplyLookDelta(raw,Keyboard.current!=null&&(Keyboard.current.leftCtrlKey.isPressed||Keyboard.current.rightCtrlKey.isPressed));
            lockTogglePressed = Mouse.current.leftButton.wasPressedThisFrame;
            lockInputReady = true;
        }

        void LateUpdate()
        {
            if (releasingLock)
            {
                if (lockInputReady && lockTogglePressed) SuppressAutomaticForEpisode();
                AdvanceLockRelease();
            }
            else if (enableSoftTargetLock && lockInputReady && !ExternalInputBlocked && !ExternalCursorReleased &&
                Cursor.lockState == CursorLockMode.Locked && Application.isFocused)
                UpdateTargetLock(lockTogglePressed, Time.unscaledDeltaTime);
        }

        public void ApplyLookDelta(Vector2 raw,bool ctrlHeld=false,float dt=-1){
            ctrlRequested=ctrlHeld;if(ExternalInputBlocked){ClearFocusInput();return;}
            AppliedLookMultiplier=CameraLocked?0:1;
            float elapsed = dt < 0 ? Time.unscaledDeltaTime : dt;
            Vector2 pointer = raw;
            if (SmoothBendingLook && elapsed > 0)
            {
                var rate = raw / elapsed;
                float fraction = 1f - Mathf.Exp(-elapsed / bendingLookSmoothing);
                pointer = raw + (smoothedPointerRate - rate) * (bendingLookSmoothing * fraction);
                smoothedPointerRate = Vector2.Lerp(smoothedPointerRate, rate, fraction);
            }
            else smoothedPointerRate = Vector2.zero;
            Vector2 delta=PointerDegrees(pointer)*AppliedLookMultiplier;
            if (independentAim)
            {
                ApplyIndependentAim(delta);
                return;
            }
            transform.Rotate(0f, delta.x, 0f);
            float previousPitch = pitch;
            pitch = Mathf.Clamp(pitch - delta.y, -pitchLimit, pitchLimit);
            if (Mathf.Abs(previousPitch - delta.y - pitch) > .0001f)
            {
                smoothedPointerRate.y = 0;
            }
            AppliedBendingPointerDelta = new Vector2(delta.x, previousPitch - pitch) / Mathf.Max(.0001f, mouseSensitivity);
            ApplyCameraPose();
        }

        void ApplyIndependentAim(Vector2 delta)
        {
            if (delta.sqrMagnitude < .00000001f) return;
            Vector2 previous = lockedAimAngles;
            if (releasingLock)
            {
                // Manual deltas move both aim and camera while their existing
                // separation eases away. The blend itself owns no aim input.
                lockedAimAngles = new Vector2(Mathf.Repeat(previous.x + delta.x, 360f),
                    Mathf.Clamp(previous.y - delta.y, -pitchLimit, pitchLimit));
                AppliedBendingPointerDelta = new Vector2(delta.x, previous.y - lockedAimAngles.y) /
                    Mathf.Max(.0001f, mouseSensitivity);
                return;
            }
            var requested = Rotation(new Vector2(previous.x + delta.x,
                Mathf.Clamp(previous.y - delta.y, -pitchLimit, pitchLimit))) * Vector3.forward;
            Quaternion cameraRotation = cameraPivot.rotation;
            Vector3 local = Quaternion.Inverse(cameraRotation) * requested;
            Vector2 limits = ViewSlopes();
            float forward = Mathf.Max(.001f, local.z);
            local.x = Mathf.Clamp(local.x / forward, -limits.x, limits.x);
            local.y = Mathf.Clamp(local.y / forward, -limits.y, limits.y);
            local.z = 1f;
            lockedAimAngles = Angles(cameraRotation * local);
            AppliedBendingPointerDelta = new Vector2(Mathf.DeltaAngle(previous.x, lockedAimAngles.x),
                previous.y - lockedAimAngles.y) / Mathf.Max(.0001f, mouseSensitivity);
        }

        void UpdateTargetLock(bool toggle, float dt)
        {
            bool localCombat = RefreshCombatEpisode(out bool combatFocusAllowed);
            if (independentAim && lockTarget == null)
            {
                SuppressAutomaticForEpisode();
                BeginLockRelease();
                return;
            }
            if (toggle)
            {
                if (independentAim)
                {
                    if (!combatEpisode && localCombat && IsLocalThreat(lockTarget)) BeginCombatEpisode(lockTarget);
                    SuppressAutomaticForEpisode();
                    BeginLockRelease();
                    return;
                }
                var selected = SelectVisibleWithered();
                if (selected == null && localCombat) selected = SelectNearbyWithered(automaticLockEncounter.population, true, false);
                if (selected == null) return;
                bool selectedInCombat = localCombat && IsLocalThreat(selected);
                if (selectedInCombat && !combatEpisode) BeginCombatEpisode(selected);
                automaticLockSuppressed = false;
                StartTargetLock(selected, selectedInCombat);
            }
            else if (!independentAim && combatEpisode && !automaticLockSuppressed && localCombat)
            {
                var selected = SelectNearbyWithered(automaticLockEncounter.population, true, true);
                if (selected != null) StartTargetLock(selected, true);
            }
            if (!independentAim) return;

            if (localCombat && combatEpisode && IsLocalThreat(lockTarget)) encounterLock = true;
            // Only a confirmed defeat inherits the lock. Manual unlock takes
            // priority above, and all other invalidation uses the normal release.
            if (lockTarget.Defeated)
            {
                lockTarget = encounterLock
                    ? SelectNearbyWithered(automaticLockEncounter.population, true, false)
                    : SelectNearbyWithered(FindObjectsByType<FireGhoul>(FindObjectsSortMode.None), false, false);
                if (lockTarget == null)
                {
                    BeginLockRelease();
                    return;
                }
                ResetLockTolerance();
            }

            if (!lockTarget.isActiveAndEnabled || aimReticle == null)
            {
                // Prevent a lock/release loop at an occluder or range boundary.
                SuppressAutomaticForEpisode();
                BeginLockRelease();
                return;
            }

            bool outsideCombat = encounterLock && !CanRetainCombatFocus(lockTarget, combatFocusAllowed);
            outsideCombatAge = outsideCombat ? outsideCombatAge + dt : 0f;
            if (outsideCombat && outsideCombatAge >= lockCombatExitGrace)
            {
                BeginLockRelease();
                return;
            }

            Vector3 targetPoint = WaterAimReticle.TorsoPoint(lockTarget);
            Vector3 targetDirection = targetPoint - cameraPivot.position;
            if (IsLaunchBreakaway(lockTarget, targetDirection))
            {
                SuppressAutomaticForEpisode();
                BeginLockRelease();
                return;
            }

            // Use wider retention than acquisition, with a separate recovery
            // distance to prevent repeated changes at the range boundary.
            float trackingRange = Mathf.Max(lockSelectionDistance, lockRetentionDistance);
            float recoveryRange = Mathf.Clamp(lockRangeRecoveryDistance, lockSelectionDistance, trackingRange);
            float rangeBoundary = outsideTrackingRange ? recoveryRange : trackingRange;
            outsideTrackingRange = targetDirection.sqrMagnitude > rangeBoundary * rangeBoundary;
            outOfRangeAge = outsideTrackingRange ? outOfRangeAge + dt : 0f;
            bool visible = aimReticle.CanSeeLockAnchor(targetPoint, lockTarget.transform);
            obstructedAge = visible ? 0f : obstructedAge + dt;
            if ((outsideTrackingRange && outOfRangeAge >= lockRangeGrace) ||
                (!visible && obstructedAge >= lockObstructionGrace))
            {
                SuppressAutomaticForEpisode();
                BeginLockRelease();
                return;
            }

            TrackLockCamera(targetDirection, visible, Mathf.Min(dt, .05f));
        }

        bool IsLaunchBreakaway(FireGhoul target, Vector3 direction)
        {
            if (!target.IsWaterborne) return false;
            Vector3 bearing = Vector3.ProjectOnPlane(direction, Vector3.up);
            Vector3 forward = Vector3.ProjectOnPlane(cameraPivot.forward, Vector3.up);
            if (bearing.sqrMagnitude < .0001f || forward.sqrMagnitude < .0001f) return false;
            float azimuth = Vector3.SignedAngle(forward, bearing, Vector3.up);
            if (Mathf.Abs(azimuth) <= lockBreakawayAngle) return false;
            float outwardSpeed = Vector3.Dot(target.KnockbackVelocity,
                Vector3.Cross(Vector3.up, bearing.normalized)) * Mathf.Sign(azimuth);
            return Mathf.Abs(azimuth) >= 90f || outwardSpeed > .25f;
        }

        void TrackLockCamera(Vector3 targetDirection, bool visible, float dt)
        {
            if (dt <= 0f) return;
            Vector2 target = Angles(targetDirection);
            Vector2 current = Angles(cameraPivot.forward);
            Vector2 limits = ViewSlopes(1f);
            if (visible && maximumWaterFramingDeviation > 0f && TryGetWaterAttentionPoint(out var waterPoint))
                target += WaterFramingOffset(target, waterPoint - cameraPivot.position, limits);
            var error = new Vector2(Mathf.DeltaAngle(current.x, target.x), target.y - current.y);
            float brakingSpeed = Mathf.Sqrt(2f * lockAngularAcceleration * error.magnitude);
            Vector2 desiredVelocity = visible
                ? Vector2.ClampMagnitude(error * lockTrackingResponsiveness, Mathf.Min(lockMaximumTrackingSpeed, brakingSpeed))
                : Vector2.zero;
            Vector3 aimWorld = Rotation(lockedAimAngles) * Vector3.forward;
            float currentUse = ViewportUsage(current, aimWorld, limits);
            float projectedUse = ViewportUsage(current + desiredVelocity * .12f, aimWorld, limits);
            if (projectedUse > currentUse + .001f)
            {
                float edge = Mathf.InverseLerp(TrackingSoftEdge, TrackingHardEdge, projectedUse);
                desiredVelocity *= 1f - Mathf.SmoothStep(0f, 1f, edge);
            }

            Vector2 previousVelocity = trackingAngularVelocity;
            trackingAngularVelocity = Vector2.MoveTowards(previousVelocity, desiredVelocity, lockAngularAcceleration * dt);
            Vector2 step = (previousVelocity + trackingAngularVelocity) * (.5f * dt);
            // The softer limit above normally brakes before this guard. Allow
            // inward recovery if an FOV change has already put aim past the edge.
            float allowedUse = Mathf.Max(TrackingHardEdge, Mathf.Min(currentUse, 2f));
            if (ViewportUsage(current + step, aimWorld, limits) > allowedUse)
            {
                float lower = 0f, upper = 1f;
                for (int i = 0; i < 6; i++)
                {
                    float fraction = (lower + upper) * .5f;
                    if (ViewportUsage(current + step * fraction, aimWorld, limits) <= allowedUse) lower = fraction;
                    else upper = fraction;
                }
                step *= lower;
                trackingAngularVelocity *= lower;
            }

            Vector2 next = current + step;
            cameraYawOffset = Mathf.DeltaAngle(transform.eulerAngles.y, next.x);
            cameraPitchOffset = next.y - pitch;
            ApplyCameraPose();
        }

        bool TryGetWaterAttentionPoint(out Vector3 point)
        {
            point = default;
            if (!BendingActive || controlledWater.SelectedCount < 4 ||
                (bending != null && bending.CompleteFreezeActive)) return false;

            if (!controlledWater.LeadingMotion(out var head, out _, out _))
                head = controlledWater.ControlledCentre(0f);
            // These are cluster averages. Bound the contribution of the body
            // samples so a thin trailing section cannot pull the view away.
            Vector3 nearBody = controlledWater.ControlledCentre(.18f);
            Vector3 midBody = controlledWater.ControlledCentre(.36f);
            point = head + Vector3.ClampMagnitude(nearBody - head, 2f) * .35f +
                Vector3.ClampMagnitude(midBody - head, 2f) * .2f;
            return (point - cameraPivot.position).sqrMagnitude > .025f;
        }

        Vector2 WaterFramingOffset(Vector2 enemyView, Vector3 waterDirection, Vector2 limits)
        {
            // Measure against the centred view so camera movement cannot change its own trigger.
            Vector3 local = Quaternion.Inverse(Rotation(enemyView)) * waterDirection;
            if (local.z <= .001f) return Vector2.zero;
            var slopes = new Vector2(local.x, local.y) / local.z;
            float usage = Mathf.Max(Mathf.Abs(slopes.x) / limits.x, Mathf.Abs(slopes.y) / limits.y);
            if (usage <= waterFramingOnset) return Vector2.zero;

            var waterAngles = Angles(waterDirection);
            var separation = new Vector2(Mathf.DeltaAngle(enemyView.x, waterAngles.x), waterAngles.y - enemyView.y);
            float narrowHalfAngle = Mathf.Atan(Mathf.Min(limits.x, limits.y)) * Mathf.Rad2Deg;
            Vector2 offset = Vector2.ClampMagnitude(separation, Mathf.Min(maximumWaterFramingDeviation, narrowHalfAngle * .55f));
            float reachAtLimit = ViewportUsage(enemyView + offset, waterDirection, limits);
            // Fade assistance when even the full adjustment cannot bring water near the frame.
            float reachable = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(1f, 1.3f, reachAtLimit));
            float need = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(waterFramingOnset, 1f, usage));
            return offset * (need * reachable);
        }

        void StartTargetLock(FireGhoul target, bool partOfEncounter)
        {
            if (partOfEncounter && !combatEpisodeArea.Equals(target.activationArea)) BeginCombatEpisode(target);
            lockTarget = target;
            if (bending == null) bending = GetComponent<StreamManipulator>();
            Vector3 ray = bending != null ? bending.SeedIndependentAim() : cameraPivot.forward;
            lockedAimAngles = Angles(ray);
            independentAim = true;
            encounterLock = partOfEncounter;
            trackingAngularVelocity = Vector2.zero;
            ResetLockTolerance();
        }

        void ResetLockTolerance()
        {
            obstructedAge = outOfRangeAge = outsideCombatAge = 0f;
            outsideTrackingRange = false;
        }

        bool CanRetainCombatFocus(FireGhoul target, bool combatFocusAllowed)
        {
            if (!combatFocusAllowed || !IsEncounterThreat(target)) return false;
            if (IsLocalThreat(target)) return true;
            // Once a distinct authored engagement takes over, don't keep
            // following a previous region's enemy into the new encounter.
            return combatEpisode && target.activationArea.Equals(combatEpisodeArea) &&
                CameraRetreatArea(target.activationArea).Contains(transform.position);
        }

        Bounds CameraRetreatArea(Bounds area)
        {
            // A smaller vertical margin allows retreat across uneven terrain
            // without treating the whole valley above an encounter as combat.
            area.Expand(new Vector3(2f * lockRetreatMargin, 8f, 2f * lockRetreatMargin));
            return area;
        }

        bool RefreshCombatEpisode(out bool combatFocusAllowed)
        {
            combatFocusAllowed = false;
            var encounter = automaticLockEncounter;
            if (encounter == null || !encounter.isActiveAndEnabled || !encounter.Running)
            {
                combatEpisode = automaticLockSuppressed = false;
                return false;
            }
            if ((encounter.atmosphere != null && encounter.atmosphere.Contains(transform.position)) ||
                (encounter.fountain != null && encounter.fountain.Contains(transform.position))) return false;
            combatFocusAllowed = true;

            var retainedArea = CameraRetreatArea(combatEpisodeArea);
            if (combatEpisode && !retainedArea.Contains(transform.position))
                combatEpisode = automaticLockSuppressed = false;

            bool localCombat = false;
            bool originalThreatPresent = false;
            FireGhoul nearestEngaging = null, newRegionEngaging = null;
            float nearestSquared = float.PositiveInfinity, newRegionSquared = float.PositiveInfinity;
            var journey = encounter.journey;
            int currentRegion = journey != null && journey.isActiveAndEnabled ? journey.CurrentRegion : -1;
            var regions = journey != null ? journey.regions : null;
            foreach (var enemy in encounter.population ?? System.Array.Empty<FireGhoul>())
            {
                if (!IsEncounterThreat(enemy)) continue;
                bool original = enemy.activationArea.Equals(combatEpisodeArea);
                originalThreatPresent |= original;
                if (!enemy.activationArea.Contains(transform.position)) continue;
                localCombat = true;
                if (!IsActivelyEngaging(enemy)) continue;
                float distanceSquared = (enemy.transform.position - transform.position).sqrMagnitude;
                if (distanceSquared < nearestSquared)
                {
                    nearestSquared = distanceSquared;
                    nearestEngaging = enemy;
                }
                if (!original && regions != null && currentRegion >= 0 && currentRegion < regions.Length &&
                    enemy.activationArea.Equals(regions[currentRegion].pursuitArea) && distanceSquared < newRegionSquared)
                {
                    newRegionSquared = distanceSquared;
                    newRegionEngaging = enemy;
                }
            }

            if (!combatEpisode && nearestEngaging != null) BeginCombatEpisode(nearestEngaging);
            else if (combatEpisode && newRegionEngaging != null &&
                (!originalThreatPresent || !combatEpisodeArea.Contains(transform.position))) BeginCombatEpisode(newRegionEngaging);
            return localCombat;
        }

        void BeginCombatEpisode(FireGhoul enemy)
        {
            combatEpisode = true;
            combatEpisodeArea = enemy.activationArea;
            automaticLockSuppressed = false;
        }

        void SuppressAutomaticForEpisode()
        {
            if (combatEpisode) automaticLockSuppressed = true;
        }

        bool IsEncounterThreat(FireGhoul enemy) =>
            WaterAimReticle.LiveTarget(enemy) && enemy.isActiveAndEnabled && enemy.Active && !enemy.Arriving &&
            enemy.encounter == automaticLockEncounter;

        bool IsLocalThreat(FireGhoul enemy) =>
            IsEncounterThreat(enemy) && enemy.activationArea.Contains(transform.position);

        static bool IsActivelyEngaging(FireGhoul enemy) =>
            !enemy.IsFrozen && !enemy.IsKnockedDown && !enemy.IsRecoveringFromFall &&
            (enemy.HasLocomotion || enemy.AttackAnticipating || enemy.AttackRecovering);

        FireGhoul SelectNearbyWithered(FireGhoul[] candidates, bool localOnly, bool requireEngagement)
        {
            if (candidates == null || !PrepareLockView()) return null;
            Vector3 origin = cameraPivot.position;
            float closestSquared = lockSelectionDistance * lockSelectionDistance;
            float minimumDot = Mathf.Cos(lockSuccessionAngle * Mathf.Deg2Rad);
            FireGhoul closest = null;
            foreach (var enemy in candidates)
            {
                if (!WaterAimReticle.LiveTarget(enemy) || !enemy.isActiveAndEnabled || enemy.Arriving) continue;
                if (localOnly && !IsLocalThreat(enemy)) continue;
                if (requireEngagement && !IsActivelyEngaging(enemy)) continue;
                Vector3 point = WaterAimReticle.TorsoPoint(enemy);
                Vector3 direction = point - origin;
                float distanceSquared = direction.sqrMagnitude;
                if (distanceSquared > closestSquared ||
                    Vector3.Dot(cameraPivot.forward, direction.normalized) < minimumDot) continue;
                Vector3 viewport = lockView.WorldToViewportPoint(point);
                if (viewport.z <= lockView.nearClipPlane || viewport.x < 0f || viewport.x > 1f ||
                    viewport.y < 0f || viewport.y > 1f ||
                    !aimReticle.CanTrack(enemy, origin, lockSelectionDistance)) continue;
                closestSquared = distanceSquared;
                closest = enemy;
            }
            return closest;
        }

        Vector2 ViewSlopes(float inset = AimViewportInset)
        {
            float vertical = Mathf.Tan(lockView.fieldOfView * .5f * Mathf.Deg2Rad) * inset;
            return new Vector2(vertical * lockView.aspect, vertical);
        }

        static float ViewportUsage(Vector2 viewAngles, Vector3 aimWorld, Vector2 limits)
        {
            Vector3 local = Quaternion.Inverse(Rotation(viewAngles)) * aimWorld;
            if (local.z <= 0f) return float.PositiveInfinity;
            return Mathf.Max(Mathf.Abs(local.x) / (limits.x * local.z), Mathf.Abs(local.y) / (limits.y * local.z));
        }

        FireGhoul SelectVisibleWithered()
        {
            if (!PrepareLockView()) return null;
            int count = Physics.SphereCastNonAlloc(cameraPivot.position, LockSelectionRadius, cameraPivot.forward,
                lockSelectionHits, lockSelectionDistance, ~0, QueryTriggerInteraction.Ignore);
            if (count == lockSelectionHits.Length) return null;
            FireGhoul closest = null;
            float distance = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                var hit = lockSelectionHits[i];
                if (hit.distance >= distance) continue;
                var enemy = hit.collider.GetComponentInParent<FireGhoul>();
                if (!WaterAimReticle.LiveTarget(enemy) || !enemy.isActiveAndEnabled || enemy.Arriving ||
                    !aimReticle.CanTrack(enemy, cameraPivot.position, lockSelectionDistance)) continue;
                distance = hit.distance;
                closest = enemy;
            }
            return closest;
        }

        bool PrepareLockView()
        {
            if (cameraPivot == null) return false;
            if (lockView == null) lockView = cameraPivot.GetComponent<Camera>();
            if (aimReticle == null) aimReticle = GetComponent<WaterAimReticle>();
            return lockView != null && aimReticle != null;
        }

        void BeginLockRelease()
        {
            lockTarget = null;
            encounterLock = false;
            if (!independentAim || releasingLock) return;
            var displayed = Angles(cameraPivot.forward);
            releaseOffset = new Vector2(Mathf.DeltaAngle(lockedAimAngles.x, displayed.x), displayed.y - lockedAimAngles.y);
            releaseInitialVelocity = trackingAngularVelocity;
            releaseStartedAt = Time.unscaledTime;
            releasingLock = true;
            if (lockReleaseDuration <= 0f) FinishLockRelease();
        }

        void AdvanceLockRelease()
        {
            float progress = Mathf.Clamp01((Time.unscaledTime - releaseStartedAt) / Mathf.Max(.001f, lockReleaseDuration));
            // Preserve incoming tracking speed at the first endpoint and
            // converge to zero automatic angular velocity at the last.
            float eased = progress * progress * progress * (10f + progress * (-15f + 6f * progress));
            float remaining = 1f - progress;
            float carry = progress * remaining * remaining * remaining * (1f + 3f * progress);
            var displayed = lockedAimAngles + releaseOffset * (1f - eased) +
                releaseInitialVelocity * (lockReleaseDuration * carry);
            cameraYawOffset = Mathf.DeltaAngle(transform.eulerAngles.y, displayed.x);
            cameraPitchOffset = displayed.y - pitch;
            ApplyCameraPose();
            if (progress >= 1f) FinishLockRelease();
        }

        void FinishLockRelease()
        {
            releasingLock = false;
            trackingAngularVelocity = Vector2.zero;
            keepCenteredForGrasp = controlledWater != null && controlledWater.IsHeld;
            independentAim = false;
            transform.Rotate(0f, Mathf.DeltaAngle(transform.eulerAngles.y, lockedAimAngles.x), 0f);
            pitch = lockedAimAngles.y;
            cameraYawOffset = cameraPitchOffset = 0f;
            if (cameraPivot != null) ApplyCameraPose();
            bending?.RebaseAimMomentumSample();
        }

        void ApplyCameraPose()
        {
            cameraPivot.localRotation = Quaternion.Euler(
                Mathf.Clamp(pitch + cameraPitchOffset, -pitchLimit, pitchLimit), cameraYawOffset, 0f);
        }

        void ResetCombatCamera()
        {
            lockTarget = null;
            combatEpisode = automaticLockSuppressed = encounterLock = false;
            cameraYawOffset = cameraPitchOffset = 0f;
            independentAim = releasingLock = keepCenteredForGrasp = false;
            trackingAngularVelocity = Vector2.zero;
            ResetLockTolerance();
            if (cameraPivot != null) ApplyCameraPose();
        }

        public void ResetPitch() { ClearFocusInput();pitch = 0f; ResetCombatCamera(); }
        void OnGUI()
        {
            if(ExternalInputBlocked)return;
            if (!showControlsOverlay) return;
            if (controlsStyle == null) controlsStyle = new GUIStyle(GUI.skin.label)
            { wordWrap = true, normal = { textColor = Color.white } };
            controlsStyle.fontSize = controlsFontSize;
            var director = GetComponent<DirectedWaterMovement>();
            string attackControl = director != null && director.isActiveAndEnabled ? "\n• LMB — direct water at a targeted Withered" : "";
            if (enableSoftTargetLock) attackControl = "\n• LMB — lock / unlock aimed Withered";
            string controls="• WASD — move\n• Shift — sprint\n• Space — jump\n• Hold RMB — grasp and guide water; release to let go\n• Mouse — guide water horizontally / vertically\n• Scroll — push / pull water"+attackControl+"\n• F — freeze / melt ice\n• E — interact / shove\n• R — return to start\n• Esc — release cursor";
            float width = Mathf.Min(460, Screen.width - 32);
            float height = controlsStyle.CalcHeight(new GUIContent(controls), width);
            GUI.Box(new Rect(8, 8, width + 16, height + 16), GUIContent.none);
            GUI.Label(new Rect(16, 16, width, height), controls, controlsStyle);
        }
    }
}

