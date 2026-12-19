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
        bool ctrlRequested;
        public bool BendingActive=>controlledWater!=null&&controlledWater.IsHeld&&!ExternalInputBlocked&&!ExternalCursorReleased;
        public bool BendingFocusActive=>enableBendingFocus&&BendingActive;
        public bool CameraLocked=>ConsumesCrouch(ctrlRequested);
        public bool ConsumesCrouch(bool ctrl)=>ctrl&&allowBendingCameraLock&&BendingFocusActive;
        public void ClearFocusInput(){ctrlRequested=false;AppliedLookMultiplier=1;}
        [HideInInspector] public float bendingLookMultiplier=.6f; // Archived experiment; ordinary look is always unchanged.
        public float AppliedLookMultiplier {get;private set;}=1;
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
        public void ApplyLookDelta(Vector2 raw,bool ctrlHeld=false){
            ctrlRequested=ctrlHeld;if(ExternalInputBlocked){ClearFocusInput();return;}
            AppliedLookMultiplier=CameraLocked?0:1;
            Vector2 delta=PointerDegrees(raw)*AppliedLookMultiplier;
            transform.Rotate(0f, delta.x, 0f);
            pitch = Mathf.Clamp(pitch - delta.y, -pitchLimit, pitchLimit);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
        public void ResetPitch() { ClearFocusInput();pitch = 0f; if (cameraPivot != null) cameraPivot.localRotation = Quaternion.identity; }
        void OnGUI()
        {
            if(ExternalInputBlocked)return;
            GUI.Label(new Rect(Screen.width / 2f - 4, Screen.height / 2f - 10, 20, 20), "+");
            if (!showControlsOverlay) return;
            if (controlsStyle == null) controlsStyle = new GUIStyle(GUI.skin.label)
            { wordWrap = true, normal = { textColor = Color.white } };
            controlsStyle.fontSize = controlsFontSize;
            const string controls = "\u2022 WASD \u2014 move\n\u2022 Hold Left Shift \u2014 sprint\n\u2022 Ctrl \u2014 lock view while bending; crouch otherwise\n\u2022 Mouse \u2014 look\n\u2022 Space \u2014 jump\n\u2022 Hold RMB \u2014 draw / guide water\n\u2022 Scroll \u2014 push / pull water\n\u2022 Click LMB \u2014 freeze held water / melt aimed ice\n\u2022 F \u2014 shove\n\u2022 R \u2014 return to start\n\u2022 Esc \u2014 release cursor";
            float width = Mathf.Min(460, Screen.width - 32);
            float height = controlsStyle.CalcHeight(new GUIContent(controls), width);
            GUI.Box(new Rect(8, 8, width + 16, height + 16), GUIContent.none);
            GUI.Label(new Rect(16, 16, width, height), controls, controlsStyle);
        }
    }
}

