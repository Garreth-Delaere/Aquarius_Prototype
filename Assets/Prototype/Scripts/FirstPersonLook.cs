using UnityEngine;
using UnityEngine.InputSystem;

namespace Aquarius.Prototype
{
    public sealed class FirstPersonLook : MonoBehaviour
    {
        public Transform cameraPivot;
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
        void Release() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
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
            if(ExternalInputBlocked){skipDelta=true;return;}
            if (skipDelta) { skipDelta = false; return; }
            // Pointer delta is already accumulated per frame; do not multiply by deltaTime.
            Vector2 delta = Mouse.current.delta.ReadValue() * mouseSensitivity;
            transform.Rotate(0f, delta.x, 0f);
            pitch = Mathf.Clamp(pitch - delta.y, -pitchLimit, pitchLimit);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
        public void ResetPitch() { pitch = 0f; if (cameraPivot != null) cameraPivot.localRotation = Quaternion.identity; }
        void OnGUI()
        {
            if(ExternalInputBlocked)return;
            GUI.Label(new Rect(Screen.width / 2f - 4, Screen.height / 2f - 10, 20, 20), "+");
            if (!showControlsOverlay) return;
            if (controlsStyle == null) controlsStyle = new GUIStyle(GUI.skin.label)
            { wordWrap = true, normal = { textColor = Color.white } };
            controlsStyle.fontSize = controlsFontSize;
            const string controls = "\u2022 WASD \u2014 move\n\u2022 Hold Left Shift \u2014 sprint\n\u2022 Hold Left Ctrl \u2014 crouch / slide on ice\n\u2022 Mouse \u2014 look\n\u2022 Space \u2014 jump\n\u2022 Hold RMB \u2014 draw / guide water\n\u2022 Scroll \u2014 push / pull water\n\u2022 Click LMB \u2014 freeze held water / melt aimed ice\n\u2022 Hold F \u2014 guided ice path\n\u2022 R \u2014 return to start\n\u2022 Esc \u2014 release cursor";
            float width = Mathf.Min(460, Screen.width - 32);
            float height = controlsStyle.CalcHeight(new GUIContent(controls), width);
            GUI.Box(new Rect(8, 8, width + 16, height + 16), GUIContent.none);
            GUI.Label(new Rect(16, 16, width, height), controls, controlsStyle);
        }
    }
}

