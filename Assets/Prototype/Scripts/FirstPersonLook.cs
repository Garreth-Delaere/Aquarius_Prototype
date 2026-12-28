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
        void Release() { ClearFocusInput();Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        void OnDisable() { Release(); }
        void OnApplicationFocus(bool focus) { if (!focus) Release(); }
        void Update()
        {
            AppliedBendingPointerDelta = Vector2.zero;
            if(ExternalCursorReleased){Release();return;}
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) { Release(); return; }
            if (Mouse.current == null) return;
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (Mouse.current.leftButton.wasPressedThisFrame || Mouse.current.rightButton.wasPressedThisFrame) Capture();
                return;
            }
            if(ExternalInputBlocked){ClearFocusInput();skipDelta=true;return;}
            if (skipDelta) { skipDelta = false; return; }
            // Pointer delta is already accumulated per frame; do not multiply by deltaTime.
            ApplyLookDelta(Mouse.current.delta.ReadValue(),Keyboard.current!=null&&(Keyboard.current.leftCtrlKey.isPressed||Keyboard.current.rightCtrlKey.isPressed));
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
            transform.Rotate(0f, delta.x, 0f);
            float previousPitch = pitch;
            pitch = Mathf.Clamp(pitch - delta.y, -pitchLimit, pitchLimit);
            if (Mathf.Abs(previousPitch - delta.y - pitch) > .0001f)
            {
                smoothedPointerRate.y = 0;
            }
            AppliedBendingPointerDelta = new Vector2(delta.x, previousPitch - pitch) / Mathf.Max(.0001f, mouseSensitivity);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
        public void ResetPitch() { ClearFocusInput();pitch = 0f; if (cameraPivot != null) cameraPivot.localRotation = Quaternion.identity; }
        void OnGUI()
        {
            if(ExternalInputBlocked)return;
            if (!showControlsOverlay) return;
            if (controlsStyle == null) controlsStyle = new GUIStyle(GUI.skin.label)
            { wordWrap = true, normal = { textColor = Color.white } };
            controlsStyle.fontSize = controlsFontSize;
            var director = GetComponent<DirectedWaterMovement>();
            string attackControl = director != null && director.isActiveAndEnabled ? "\n• LMB — direct water at a targeted Withered" : "";
            string controls="• WASD — move\n• Shift — sprint\n• Space — jump\n• Hold RMB — grasp and guide water; release to let go\n• Mouse — guide water horizontally / vertically\n• Scroll — push / pull water"+attackControl+"\n• F — freeze / melt ice\n• E — interact / shove\n• R — return to start\n• Esc — release cursor";
            float width = Mathf.Min(460, Screen.width - 32);
            float height = controlsStyle.CalcHeight(new GUIContent(controls), width);
            GUI.Box(new Rect(8, 8, width + 16, height + 16), GUIContent.none);
            GUI.Label(new Rect(16, 16, width, height), controls, controlsStyle);
        }
    }
}

