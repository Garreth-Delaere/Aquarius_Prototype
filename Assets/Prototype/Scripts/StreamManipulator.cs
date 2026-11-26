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
        [Min(1)] public float reach = 6f;
        [Min(100)] public float fastSwipePixelsPerSecond = 1500f;
        [Header("Sculpting depth")]
        [Min(0.01f)] public float scrollSensitivity = 0.6f;
        [Min(0.25f)] public float minimumManipulationDistance = 1f;
        [Min(0.25f)] public float maximumManipulationDistance = 10f;
        public float CurrentHoldDistance => holdDistance;
        public Vector3 ManipulationTarget => view.transform.position + view.transform.forward * holdDistance;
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
        float holdDistance, swipe;
        bool wasCaptured;
        string hint = "Aim at a water source or fallen water";
        RaycastHit[] hits = new RaycastHit[32];
        void LateUpdate()
        {
            if (water == null || view == null || Mouse.current == null) return;
            bool captured = Application.isFocused && Cursor.lockState == CursorLockMode.Locked;
            if (!captured) { water.Release(); wasCaptured = false; return; }
            if (!wasCaptured) { wasCaptured = true; return; }
            if (Keyboard.current != null && Keyboard.current.backspaceKey.wasPressedThisFrame) { water.ResetWater(); ResetSourceDraws(); return; }
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) { water.Release(); return; }
            ProcessBendingInput(Mouse.current.rightButton.isPressed, Mouse.current.rightButton.wasPressedThisFrame,
                Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame,
                Mouse.current.delta.ReadValue(), Mouse.current.scroll.ReadValue().y, Time.unscaledDeltaTime, Mouse.current.leftButton.wasPressedThisFrame);
        }
        // Keep input sampling separate so the real acquisition/freeze path can be validated deterministically.
        public void ProcessBendingInput(bool bendHeld, bool bendPressed, bool freezePressed, Vector2 pointerDelta, float wheel, float dt, bool shootPressed = false)
        {
            bool heldAtStart = water.IsHeld;
            Ray ray = new Ray(view.transform.position, view.transform.forward);
            FrozenWaterStructure aimedIce = FindIce(ray);
            AimedIce = aimedIce; AimedWater = false;
            if (!bendHeld) water.Release();
            if (freezePressed)
            {
                if (water.IsHeld) { if (water.FreezeHeld()) FreezeCount++; }
                else if (aimedIce != null) { if (water.Melt(aimedIce)) MeltCount++; }
                else water.FreezeHeld(); // Explain the required target; never melt an arbitrary structure.
                return;
            }
            if (!water.IsHeld)
            {
                bool foundWater = water.TryPick(ray, reach, out int index, out float waterDistance) && !Obstructed(ray, waterDistance);
                float sourceDistance = reach;
                bool foundSource = TryFindSource(ray, out WaterSource aimedSource, out sourceDistance);
                AimedWater = foundWater || foundSource;
                bool pickup = foundWater && (!foundSource || waterDistance <= sourceDistance);
                hint = pickup ? "Hold RMB to bend fallen water" : aimedIce != null ? "F melts the aimed ice structure" : foundSource ? (aimedSource.DrawsRemaining > 0 ? (aimedSource.infiniteSupply ? "Hold RMB to draw water | Infinite supply" : "Hold RMB to draw water | Draws left: " + aimedSource.DrawsRemaining) : "Basin empty - reuse loose water or find another supply") : "Aim at water to bend, or ice to melt";
                if (bendPressed)
                {
                    swipe = 0;
                    if (pickup) { SetHoldDistance(waterDistance); water.BeginPickup(index); }
                    else if (foundSource) { SetHoldDistance(sourceDistance); aimedSource.TryBeginDraw(water, ray.GetPoint(sourceDistance)); }
                    if (water.IsHeld) AcquisitionCount++;
                }
            }
            if (water.IsHeld)
            {
                float speed = pointerDelta.magnitude / Mathf.Max(dt, 0.001f);
                swipe = Mathf.Lerp(swipe, Mathf.Clamp01(speed / fastSwipePixelsPerSecond), 1f - Mathf.Exp(-18f * dt));
                // Input System 1.20 defaults to normalized wheel steps. Honour legacy Windows settings too.
                if (InputSystem.settings.scrollDeltaBehavior == InputSettings.ScrollDeltaBehavior.KeepPlatformSpecificInputRange &&
                    (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)) wheel /= 120f;
                ApplyScrollDepth(wheel);
                water.SetTarget(ManipulationTarget, swipe);
                hint = "BENDING - F commits this mass; earlier ice stays solid";
                // F has priority above; acquisition and shooting never consume the same press.
                if (shootPressed && bendHeld && heldAtStart && !bendPressed && water.Projectiles != null)
                    water.Projectiles.TryShoot(new Ray(view.transform.position, view.transform.forward));
            }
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
        void OnDisable() { if (water != null) water.Release(); }
        GUIStyle feedbackStyle;
        void OnGUI()
        {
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
