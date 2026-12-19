using UnityEngine;
using UnityEngine.InputSystem;

namespace Aquarius.Prototype
{
    [DefaultExecutionOrder(100)]
    public sealed class StreamManipulator : MonoBehaviour
    {
        public WaterSource source;
        public WaterSource[] additionalSources = new WaterSource[0];
        public WaterStream water;
        public Camera view;
        public PortableWaterStorage portableWater;
        [Header("Progressive freezing")]
        [HideInInspector] public Key partialFreezeKey=Key.C; // Historical data only; no native key binding.
        public bool showProgressiveFreezeHint=true;
        bool externalInputBlocked;
        public bool ExternalInputBlocked { get => externalInputBlocked || (portableWater!=null&&portableWater.GetComponent<CombatSurvival>()!=null&&portableWater.GetComponent<CombatSurvival>().IsDead); set => externalInputBlocked=value; }
        public Material iceTargetOutlineMaterial;
        public bool IsFreezingInputHeld { get; private set; }
        void UpdateIceHighlight(FrozenWaterStructure target)
        {
            if(AimedIce!=target&&AimedIce!=null)AimedIce.Surface.SetTargetHighlight(false,null);
            AimedIce=target;
            if(AimedIce!=null)AimedIce.Surface.SetTargetHighlight(true,iceTargetOutlineMaterial);
        }

        GUIStyle progressiveStyle;
        [Min(1)] public float reach = 6f;
        [Min(100)] public float fastSwipePixelsPerSecond = 1500f;
        [Header("Sculpting depth")]
        [Min(0.01f)] public float scrollSensitivity = 0.6f;
        [Min(0.25f)] public float minimumManipulationDistance = 1f;
        [Min(0.25f)] public float maximumManipulationDistance = 10f;
        public float CurrentHoldDistance => holdDistance;
        [Header("Camera-relative bending area — one guide in both focus states")]
        [Range(.3f,.95f)] public float manipulationAreaFraction=.8f;
        [Range(.2f,2)] public float gestureResponsiveness=1;
        [Range(1,2)] public float precisionFastGestureGain=1.45f;
        [Range(.05f,.5f)] public float precisionSoftEdge=.2f;
        [Min(18)] public float precisionGestureRiseSpeed=36;
        [HideInInspector] public float horizontalGuideLead=180,verticalGuideLead=80; // Retired angular experiment.
        FirstPersonLook look;FirstPersonHeadBob focusCamera;WaterDropletRenderer waterDisplay;
        Vector2 focusPoint;bool focusPointReady;
        public Vector2 FocusPoint=>focusPoint;
        public Vector3 GuideDirection=>view.transform.forward;
        bool FocusActive{get{if(look==null)look=GetComponent<FirstPersonLook>();return look!=null&&look.CameraLocked;}}
        public Vector2 ManipulationHalfArea {
            get{if(focusCamera==null)focusCamera=GetComponent<FirstPersonHeadBob>();if(waterDisplay==null)waterDisplay=water.GetComponent<WaterDropletRenderer>();
                float fov=focusCamera!=null&&focusCamera.NormalFov>0?focusCamera.NormalFov:view.fieldOfView;
                float height=holdDistance*Mathf.Tan(fov*Mathf.Deg2Rad*.5f);
                float reserve=waterDisplay!=null?waterDisplay.LeadingVisualRadius:.2f;
                return new Vector2(Mathf.Max(.08f,height*view.aspect-reserve-.06f),Mathf.Max(.08f,height-reserve-.06f))*manipulationAreaFraction;
            }
        }
        // Each outward step slows continuously near the edge; reverse input is immediately effective.
        static float SoftStep(float position,float delta,float limit,float edgeFraction){
            position=Mathf.Clamp(position,-limit,limit);float edge=Mathf.Max(.001f,limit*edgeFraction);
            // Direct motion across the centre; ease only through the outer edge zone.
            if(delta>=0){float travel=Mathf.Min(delta,Mathf.Max(0,limit-edge-position));position+=travel;delta-=travel;return limit-(limit-position)*Mathf.Exp(-delta/edge);}
            else {float travel=Mathf.Min(-delta,Mathf.Max(0,position+limit-edge));position-=travel;delta+=travel;return -limit+(position+limit)*Mathf.Exp(delta/edge);}
        }
        void UpdateGestureGuide(Vector2 raw,float dt){
            if(look==null)look=GetComponent<FirstPersonLook>();
            if(look==null||!look.enableBendingFocus){focusPointReady=false;focusPoint=Vector2.zero;return;}
            if(FocusActive){
                // Enter at the existing ordinary guide; switching Ctrl never recentres the water.
                if(!focusPointReady){focusPoint=useHeldWaterOffset?safeHeldOffset:Vector2.zero;focusPointReady=true;}
                var delta=look.PointerDegrees(raw)*(Mathf.Deg2Rad*holdDistance*gestureResponsiveness*Mathf.Lerp(1,precisionFastGestureGain,Mathf.SmoothStep(0,1,swipe)));var area=ManipulationHalfArea;
                focusPoint=new Vector2(SoftStep(focusPoint.x,delta.x,area.x,precisionSoftEdge),SoftStep(focusPoint.y,delta.y,area.y,precisionSoftEdge));
            }else if(focusPointReady){
                // Return only the residual precision offset, using the existing neutral-position blend.
                var neutral=useHeldWaterOffset?safeHeldOffset:Vector2.zero;
                focusPoint=Vector2.Lerp(focusPoint,neutral,1-Mathf.Exp(-heldOffsetBlendSpeed*Mathf.Max(0,dt)));
                if((focusPoint-neutral).sqrMagnitude<.000004f)focusPointReady=false;
            }
        }
        public Vector3 CenteredManipulationTarget=>view.transform.position+view.transform.forward*holdDistance;
        public Vector3 ManipulationTarget=>CenteredManipulationTarget+(focusPointReady?view.transform.right*focusPoint.x+view.transform.up*focusPoint.y:useHeldWaterOffset?view.transform.right*safeHeldOffset.x+view.transform.up*safeHeldOffset.y:Vector3.zero);
        [Header("World-space neutral water position")]
        public bool useHeldWaterOffset = false;
        public float heldWaterHorizontalOffset = .9f;
        public float heldWaterVerticalOffset = -.55f;
        [Min(.1f)] public float heldOffsetBlendSpeed = 10f;
        [Min(.05f)] public float offsetObstacleRadius = .3f;
        [Range(0f, 89f)] public float offsetDownFadeStart = 35f;
        [Range(0f, 89f)] public float offsetDownFadeEnd = 65f;
        public Vector2 AppliedHeldOffset => useHeldWaterOffset ? safeHeldOffset : Vector2.zero;
        Vector2 blendedHeldOffset, safeHeldOffset;
        readonly Collider[] offsetOverlaps = new Collider[24];
        readonly RaycastHit[] offsetHits = new RaycastHit[24];
        [Header("Contextual onboarding")]
        public bool showLegacyFeedback = true;
        [Header("Close depth safety (independent of water resistance)")]
        public bool useCloseDepthSafety = false;
        [Min(0.25f)] public float closeDepthSafetyDistance = 1.65f;
        public FrozenWaterStructure AimedIce { get; private set; }
        public bool AimedWater { get; private set; }
        public int AcquisitionCount { get; private set; }
        public int ScrollCount { get; private set; }
        public int FreezeCount { get; private set; }
        public int MeltCount { get; private set; }
        public float PointerGestureStrength=>swipe; // Shared processed pointer input, independent of camera lock.
        float holdDistance, swipe;
        bool wasCaptured;
        string hint = "Aim at a water source or fallen water";
        RaycastHit[] hits = new RaycastHit[32];
        void LateUpdate()
        {
            if (water == null || view == null || Mouse.current == null) return;
            if(ExternalInputBlocked){completeFreeze=false;StopGuided();IsFreezingInputHeld=false;UpdateIceHighlight(null);water.Release();portableWater?.CancelInput();return;}
            bool captured = Application.isFocused && Cursor.lockState == CursorLockMode.Locked;
            if (!captured) { completeFreeze=false;StopGuided();IsFreezingInputHeld=false;UpdateIceHighlight(null);water.Release(); portableWater?.CancelInput(); ResetHeldWaterOffset(); wasCaptured = false; return; }
            if (!wasCaptured) { wasCaptured = true; return; }
            if (Keyboard.current != null && Keyboard.current.backspaceKey.wasPressedThisFrame) { completeFreeze=false;StopGuided();IsFreezingInputHeld=false;UpdateIceHighlight(null);water.ResetWater(); ResetSourceDraws(); ResetHeldWaterOffset(); return; }
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) { completeFreeze=false;StopGuided(); IsFreezingInputHeld=false;UpdateIceHighlight(null);water.Release(); ResetHeldWaterOffset(); return; }
            bool fHeld=enableGuidedConstruction&&Keyboard.current!=null&&Keyboard.current.fKey.isPressed;
            IsGuidedInputHeld=fHeld&&!completeFreeze;
            if(fHeld&&!completeFreeze){IsFreezingInputHeld=false;TickGuidedConstruction(Time.unscaledDeltaTime);return;}
            if(guidedActive){guidedActive=false;water.EndGuidedConstruction();}
            bool click=Mouse.current.leftButton.wasPressedThisFrame;
            if(click){ProcessPrimaryClick();if(!completeFreeze)return;}
            if(completeFreeze&&!water.IsHeld)completeFreeze=false;
            ProcessGameplayInput(Mouse.current.rightButton.isPressed||completeFreeze,Mouse.current.rightButton.wasPressedThisFrame,
                false,
                Mouse.current.delta.ReadValue(),Mouse.current.scroll.ReadValue().y,Time.unscaledDeltaTime,
                completeFreeze,!completeFreeze&&portableWater!=null&&portableWater.DrawKeyHeld,!completeFreeze&&portableWater!=null&&portableWater.RefillKeyHeld);
        }
        public bool CompleteFreezeActive=>completeFreeze&&water!=null&&water.IsHeld;
        public void ProcessPrimaryClick()
        {
            if(ExternalInputBlocked||water==null)return;
            if(!water.IsHeld)completeFreeze=false;
            if(water.IsHeld){completeFreeze=true;return;}
            if(completeFreeze)return;
            var aimed=FindIce(new Ray(view.transform.position,view.transform.forward));
            if(aimed!=null)MeltWithFeedback(aimed);
        }
        bool MeltWithFeedback(FrozenWaterStructure target)
        {
            var at=target.Surface.Collision.bounds.center;
            if(!water.Melt(target))return false;
            MeltCount++;UpdateIceHighlight(null);GetComponent<WaterGameFeel>()?.Emit(WaterGameFeel.Impact.Melt,at);return true;
        }
        bool completeFreeze,guidedActive;
        Vector3 guidedEnd,lastGuidedPlayer;
        float guidedClock;
        [Header("Archived guided traversal - disabled in active gameplay")]
        [HideInInspector] public bool enableGuidedConstruction=false;
        [Range(.8f,3.2f)] public float guidedLookAhead=2.65f;
        [Range(.25f,.9f)] public float guidedStep=.55f;
        [Tooltip("Experimental free aiming. Disable alongside the motor Frozone toggle to restore Guided Traversal02.")]
        public bool freeGuidedInclination=true;
        [Tooltip("Maximum slanted reach for steep aiming; bounds segment size without clamping its angle.")]
        [Range(2.65f,5)] public float guidedMaximumReach=3.5f;
        [Tooltip("Legacy cap, used only when Free Guided Inclination is disabled.")]
        [Range(5,25)] public float guidedSlopeLimit=18; // Legacy inclination when free aiming is disabled.
        [Tooltip("Use distance-based charging. Disable for the historical per-section comparison.")]
        public bool guidedDistanceCost=true;
        [Range(.5f,12)] public float guidedWaterPerMetre=4;
        [Range(6,30)] public int guidedWaterPerSection=12;
        public string GuidedStatus {get;private set;}
        public bool IsGuidedInputHeld {get;private set;}
        public int GuidedCommitVersion {get;private set;}
        public Vector3 GuidedFront {get;private set;}
        public bool GuidedFrontAvailable {get;private set;}
        public void TickGuidedConstruction(float dt)
        {
            if(!enableGuidedConstruction||ExternalInputBlocked||dt<=0){StopGuided();return;}
            IsGuidedInputHeld=true;
            var player=GetComponent<FirstPersonMotor>();var capsule=GetComponent<CharacterController>();
            if(player==null||capsule==null)return;
            Vector3 feet=new Vector3(transform.position.x,capsule.bounds.min.y,transform.position.z);
            Vector3 forward=Vector3.ProjectOnPlane(view.transform.forward,Vector3.up).normalized;
            if(forward.sqrMagnitude<.0001f)forward=Vector3.ProjectOnPlane(transform.forward,Vector3.up).normalized;
            guidedClock+=dt;if(guidedClock<.08f)return;guidedClock=0;
            if(guidedActive&&Vector3.Distance(feet,lastGuidedPlayer)<guidedStep)return;
            float slope=Mathf.Clamp(view.transform.forward.y/Mathf.Max(.2f,Vector3.ProjectOnPlane(view.transform.forward,Vector3.up).magnitude),-Mathf.Tan(guidedSlopeLimit*Mathf.Deg2Rad),Mathf.Tan(guidedSlopeLimit*Mathf.Deg2Rad));
            float deckOffset=water.GetComponent<WaterIceSurface>().thickness*.3f+.025f;
            // Retain the approved horizontal lead on gentle grades, then bound total ray length near vertical.
            // Direction follows the look ray throughout; this is a distance budget, not an angle cap.
            float flatAim=Vector3.ProjectOnPlane(view.transform.forward,Vector3.up).magnitude;
            float rayDistance=Mathf.Min(Mathf.Max(guidedLookAhead,guidedMaximumReach),guidedLookAhead/Mathf.Max(.001f,flatAim));
            Vector3 end=freeGuidedInclination?feet+view.transform.forward.normalized*rayDistance-Vector3.up*deckOffset:
                feet+forward*guidedLookAhead+Vector3.up*(slope*guidedLookAhead-deckOffset);
            Vector3 start=guidedActive?guidedEnd:feet-forward*.35f-Vector3.up*.18f;
            if(Vector3.Distance(start,end)>Mathf.Max(3f,(freeGuidedInclination?Mathf.Max(guidedLookAhead,guidedMaximumReach):guidedLookAhead)+1)){StopGuided();return;}
            if(water.TryGuidedSection(start,end,guidedWaterPerSection,portableWater,out string reason,view.transform.forward,guidedDistanceCost?guidedWaterPerMetre:0))
            {guidedActive=true;guidedEnd=water.GuidedGeometryFront;lastGuidedPlayer=feet;GuidedFront=guidedEnd;GuidedFrontAvailable=true;GuidedCommitVersion++;GuidedStatus="Guided path - hold F";}
            else
            {
                GuidedFrontAvailable=water.GuidedReuseWaiting;
                if(GuidedFrontAvailable){guidedActive=true;guidedEnd=water.GuidedGeometryFront;GuidedFront=guidedEnd;lastGuidedPlayer=feet;}
                GuidedStatus=reason;
            }
        }
        public void StopGuided(){IsGuidedInputHeld=false;GuidedFrontAvailable=false;guidedActive=false;guidedClock=0;water.EndGuidedConstruction();}
        // Shared sculpting step; native LMB/F arbitration is handled above. Explicit melt flag remains for editor compatibility.
        public void ProcessGameplayInput(bool bendHeld,bool bendPressed,bool meltPressed,Vector2 pointerDelta,float wheel,float dt,
            bool freezeHeld,bool portableDrawHeld=false,bool portableRefillHeld=false)
        {if(ExternalInputBlocked){IsFreezingInputHeld=false;water.Release();portableWater?.CancelInput();return;}IsFreezingInputHeld=freezeHeld&&!meltPressed&&!portableRefillHeld;ProcessBendingInput(bendHeld,bendPressed,meltPressed,pointerDelta,wheel,dt,false,portableDrawHeld,portableRefillHeld,false,freezeHeld,false);}
        // Compatibility entry for historical editor fixtures and banked utilities, never sampled by native input.
        // Keep input sampling separate so the real acquisition/freeze path can be validated deterministically.
        public void ProcessBendingInput(bool bendHeld, bool bendPressed, bool freezePressed, Vector2 pointerDelta, float wheel, float dt, bool shootPressed = false,
            bool portableDrawHeld=false,bool portableRefillHeld=false,bool partialFreezePressed=false,bool? continuousFreezeHeld=null,bool legacyUtilities=true)
        {
            portableWater?.SynchronizeReset();
            bool portableEnabled=portableWater!=null&&portableWater.Available;
            bool guideHeld=bendHeld||(portableEnabled&&(portableDrawHeld||(portableRefillHeld&&water.IsHeld)));
            bool heldAtStart = water.IsHeld;if(!heldAtStart){focusPointReady=false;focusPoint=Vector2.zero;}
            Ray ray = new Ray(view.transform.position, view.transform.forward);
            FrozenWaterStructure aimedIce = FindIce(ray);
            UpdateIceHighlight(aimedIce); AimedWater = false;
            if (!guideHeld) { focusPointReady=false;focusPoint=Vector2.zero;water.Release(); ResetHeldWaterOffset(); }
            if (freezePressed)
            {
                if (legacyUtilities&&water.IsHeld) { if (water.FreezeHeld()) FreezeCount++; }
                else if (aimedIce != null) { MeltWithFeedback(aimedIce); }
                else if(legacyUtilities)water.FreezeHeld(); // Whole-freeze utility is not bound in gameplay.
                return;
            }
            // Legacy discrete entry retained only for existing deterministic editor fixtures.
            if(legacyUtilities&&continuousFreezeHeld==null&&partialFreezePressed)
            {if(water.FreezeTail())FreezeCount++;return;}
            if(!continuousFreezeHeld.GetValueOrDefault())water.StopProgressiveFreezing();
            if(portableWater!=null)
            {
                portableWater.ProcessStorageInput(portableDrawHeld,portableRefillHeld,dt);
                if(portableRefillHeld&&portableEnabled)
                {
                    if(water.IsHeld){UpdateHeldWaterOffset(dt);water.SetTarget(ManipulationTarget,0,holdDistance);}
                    return; // Returning/refilling never also draws or shoots on this frame.
                }
            }
            if (!water.IsHeld)
            {
                bool foundWater = water.TryPick(ray, reach, out int index, out float waterDistance) && !Obstructed(ray, waterDistance);
                float sourceDistance = reach;
                bool foundSource = TryFindSource(ray, out WaterSource aimedSource, out sourceDistance);
                AimedWater = foundWater || foundSource;
                bool pickup = foundWater && (!foundSource || waterDistance <= sourceDistance);
                hint = pickup ? "Hold RMB to bend fallen water" : aimedIce != null ? "Click LMB to melt the aimed ice" : foundSource ? (aimedSource.DrawsRemaining > 0 ? (aimedSource.infiniteSupply ? "Hold RMB to draw water | Infinite supply" : "Hold RMB to draw water | Draws left: " + aimedSource.DrawsRemaining) : "Basin empty - reuse loose water or find another supply") : "Aim at water to bend, or ice to melt";
                if (bendPressed)
                {
                    swipe = 0;
                    if (pickup) { SetHoldDistance(waterDistance); water.BeginPickup(index); }
                    else if (foundSource) { SetHoldDistance(sourceDistance); aimedSource.TryBeginDraw(water, ray.GetPoint(sourceDistance)); }
                    if (water.IsHeld) { AcquisitionCount++; ResetHeldWaterOffset(); }
                }
            }
            if (water.IsHeld)
            {
                float speed = pointerDelta.magnitude / Mathf.Max(dt, 0.001f);
                swipe = Mathf.Lerp(swipe, Mathf.Clamp01(speed / fastSwipePixelsPerSecond), 1f - Mathf.Exp(-(FocusActive?precisionGestureRiseSpeed:18f) * dt));
                // Input System 1.20 defaults to normalized wheel steps. Honour legacy Windows settings too.
                if (InputSystem.settings.scrollDeltaBehavior == InputSettings.ScrollDeltaBehavior.KeepPlatformSpecificInputRange &&
                    (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)) wheel /= 120f;
                ApplyScrollDepth(wheel);
                if(!FocusActive)UpdateHeldWaterOffset(dt);
                if(heldAtStart)UpdateGestureGuide(pointerDelta,dt);
                water.SetPrecisionControl(FocusActive);
                water.SetTarget(ManipulationTarget, swipe,holdDistance);
                hint = "You can freeze it with LMB. Aim at ice + LMB to melt.";
                // F has priority above; acquisition and shooting never consume the same press.
                if (legacyUtilities && shootPressed && guideHeld && heldAtStart && !bendPressed && water.Projectiles != null)
                    water.Projectiles.TryShoot(new Ray(view.transform.position, view.transform.forward));
            }
            if(continuousFreezeHeld.GetValueOrDefault())
            {
                if(water.AdvanceProgressiveFreeze(true,dt)>0)FreezeCount++;

            }
        }
        public bool PreparePortableDraw(float distance,out Vector3 origin)
        {
            if(!water.IsHeld)
            {
                SetHoldDistance(distance);ResetHeldWaterOffset();UpdateHeldWaterOffset(1f/60);
                origin=ManipulationTarget;
                Vector3 delta=origin-view.transform.position;
                return !OffsetBlockedAt(origin,Mathf.Max(.1f,water.dropletRadius*1.6f))&&
                    !Obstructed(new Ray(view.transform.position,delta.normalized),delta.magnitude);
            }
            origin=ManipulationTarget;return true;
        }
        public void ResetHeldWaterOffset() { blendedHeldOffset = safeHeldOffset = Vector2.zero; }
        public void UpdateHeldWaterOffset(float dt)
        {
            if (FocusActive || !useHeldWaterOffset || water == null || view == null) { ResetHeldWaterOffset(); return; }
            float downAngle = -Mathf.Asin(Mathf.Clamp(view.transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg;
            float weight = 1f - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(offsetDownFadeStart,
                Mathf.Max(offsetDownFadeStart + .1f, offsetDownFadeEnd), downAngle));
            Vector2 wanted = new Vector2(heldWaterHorizontalOffset, heldWaterVerticalOffset) * weight;
            blendedHeldOffset = Vector2.Lerp(blendedHeldOffset, wanted, 1f - Mathf.Exp(-Mathf.Max(.1f, heldOffsetBlendSpeed) * Mathf.Max(0, dt)));
            safeHeldOffset = blendedHeldOffset;
            Vector3 offset = view.transform.right * safeHeldOffset.x + view.transform.up * safeHeldOffset.y;
            float length = offset.magnitude;
            if (length < .001f) return;
            Vector3 centre = CenteredManipulationTarget; float radius = Mathf.Max(.05f, offsetObstacleRadius);
            // The core solver still resolves every droplet against geometry. This only stops the new bias
            // from requesting a resting position through nearby walls/floors. Never move a particle here.
            if (OffsetBlockedAt(centre, radius)) { safeHeldOffset = Vector2.zero; return; }
            int count = Physics.SphereCastNonAlloc(centre, radius, offset / length, offsetHits, length,
                water.environmentMask, QueryTriggerInteraction.Ignore);
            if (count == offsetHits.Length) { safeHeldOffset = Vector2.zero; return; }
            float available = length;
            for (int i = 0; i < count; i++) if (OffsetObstacle(offsetHits[i].collider))
                available = Mathf.Min(available, Mathf.Max(0, offsetHits[i].distance - .02f));
            safeHeldOffset *= available / length;
            Vector3 candidate = centre + offset * (available / length);
            if (OffsetBlockedAt(candidate, radius * .98f)) safeHeldOffset = Vector2.zero;
        }
        bool OffsetObstacle(Collider hit) => hit != null && !hit.transform.IsChildOf(transform) &&
            !hit.transform.IsChildOf(water.transform) && (water.ignoredPlayer == null || !hit.transform.IsChildOf(water.ignoredPlayer));
        bool OffsetBlockedAt(Vector3 point, float radius)
        {
            int count = Physics.OverlapSphereNonAlloc(point, radius, offsetOverlaps, water.environmentMask, QueryTriggerInteraction.Ignore);
            if (count == offsetOverlaps.Length) return true;
            for (int i = 0; i < count; i++) if (OffsetObstacle(offsetOverlaps[i])) return true;
            return false;
        }
        public void ResetSourceDraws()
        {
            if (source != null) source.ResetDraws();
            if (additionalSources != null)
                foreach (var supply in additionalSources) if (supply != null) supply.ResetDraws();
        }
        public void SetHoldDistance(float distance)
        {
            float minimum = Mathf.Max(0.25f, minimumManipulationDistance);
            if (useCloseDepthSafety) minimum = Mathf.Min(Mathf.Max(minimum, closeDepthSafetyDistance), Mathf.Max(minimum, maximumManipulationDistance));
            holdDistance = Mathf.Clamp(distance, minimum, Mathf.Max(minimum, maximumManipulationDistance));
        }
        public void ApplyScrollDepth(float wheelSteps)
        {
            if (water != null && water.IsHeld) { SetHoldDistance(holdDistance + wheelSteps * scrollSensitivity); if (Mathf.Abs(wheelSteps) > 0.001f) ScrollCount++; }
        }
        public bool TryFindSource(Ray ray, out WaterSource found, out float distance)
        {
            found = null; distance = reach;
            if (source != null && source.isActiveAndEnabled && source.TryPick(ray, reach, out float first) && first < distance && !Obstructed(ray, first))
            { found = source; distance = first; }
            if (additionalSources != null)
                foreach (var candidate in additionalSources)
                    if (candidate != null && candidate.isActiveAndEnabled && candidate.TryPick(ray, reach, out float hit) && hit < distance && !Obstructed(ray, hit))
                    { found = candidate; distance = hit; }
            return found != null;
        }
        FrozenWaterStructure FindIce(Ray ray)
        {
            int count = Cast(ray, reach);
            float nearest = reach; FrozenWaterStructure target = null;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].transform.IsChildOf(transform) || hits[i].distance >= nearest) continue;
                nearest = hits[i].distance;
                var structure = hits[i].collider.GetComponentInParent<FrozenWaterStructure>();
                target = structure != null && structure.Owner == water ? structure : null;
            }
            return target;
        }
        int Cast(Ray ray, float distance)
        {
            while (true)
            {
                int count = Physics.RaycastNonAlloc(ray, hits, distance, water.environmentMask, QueryTriggerInteraction.Ignore);
                if (count < hits.Length) return count;
                System.Array.Resize(ref hits, hits.Length * 2);
            }
        }
        bool Obstructed(Ray ray, float distance)
        {
            int count = Cast(ray, distance);
            for (int i = 0; i < count; i++) if (!hits[i].transform.IsChildOf(transform)) return true;
            return false;
        }
        void OnDisable() { completeFreeze=false;if(water!=null)StopGuided();IsFreezingInputHeld=false;UpdateIceHighlight(null);if (water != null) water.Release(); portableWater?.CancelInput(); ResetHeldWaterOffset(); }
        GUIStyle feedbackStyle;
        void OnGUI()
        {
            if(IsGuidedInputHeld)
            {
                if(progressiveStyle==null)progressiveStyle=new GUIStyle(GUI.skin.label){fontSize=18,wordWrap=true};
                var statusBox=new Rect(Screen.width-344,Screen.height*.5f-28,328,56);
                GUI.Box(statusBox,GUIContent.none);GUI.Label(new Rect(statusBox.x+8,statusBox.y+6,312,44),GuidedStatus??"Guided construction",progressiveStyle);
            }
            if (water == null || !showLegacyFeedback) return;
            if (feedbackStyle == null) feedbackStyle = new GUIStyle(GUI.skin.label)
            { fontSize = 20, wordWrap = true, normal = { textColor = Color.white } };
            string feedback = water.Projectiles != null && !string.IsNullOrEmpty(water.Projectiles.Feedback) ? water.Projectiles.Feedback :
                !string.IsNullOrEmpty(water.FreezeMessage) ? water.FreezeMessage :
                water.BudgetFull ? "Water limit reached — freeze or reuse existing water" : hint;
            float width = Mathf.Min(660, Screen.width - 32);
            float height = feedbackStyle.CalcHeight(new GUIContent(feedback), width);
            GUI.Box(new Rect(8, Screen.height - height - 24, width + 16, height + 16), GUIContent.none);
            GUI.Label(new Rect(16, Screen.height - height - 16, width, height), feedback, feedbackStyle);
        }
    }
}

