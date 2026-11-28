using UnityEngine;

namespace Aquarius.Prototype
{
    // Presentation only: no capsule movement, look rotation, input changes or collision queries.
    [DefaultExecutionOrder(400)]
    [RequireComponent(typeof(FirstPersonMotor))]
    public sealed class FirstPersonHeadBob : MonoBehaviour
    {
        public Transform cameraTransform;
        public bool enableHeadBob = true;
        [Header("Amplitude in metres")]
        [Min(0)] public float verticalAmplitude = .018f;
        [Min(0)] public float lateralAmplitude = .008f;
        [Header("Cycles per second")]
        [Min(.1f)] public float walkingFrequency = 1.8f;
        [Min(.1f)] public float sprintingFrequency = 2.6f;
        [Header("Blending")]
        [Min(.1f)] public float blendSpeed = 12;
        [Min(0)] public float minimumMovementSpeed = .1f;
        [Range(0,1)] public float bendingAmplitudeMultiplier = .25f;
        public Vector3 CurrentOffset { get; private set; }

        FirstPersonMotor motor;
        CharacterController capsule;
        PlayerLedgeClimb climb;
        StreamManipulator bending;
        Vector3 basePosition, lastPosition;
        float phase;
        int resetVersion;
        bool initialized;

        void Awake() { Initialize(); }
        public void Initialize()
        {
            if (initialized) return;
            motor = GetComponent<FirstPersonMotor>(); capsule = GetComponent<CharacterController>();
            climb = GetComponent<PlayerLedgeClimb>(); bending = GetComponent<StreamManipulator>();
            if (cameraTransform == null && bending != null && bending.view != null) cameraTransform = bending.view.transform;
            if (cameraTransform == null || !cameraTransform.IsChildOf(transform)) return;
            basePosition = cameraTransform.localPosition; lastPosition = transform.position;
            resetVersion = motor.ResetVersion; initialized = true;
        }
        void LateUpdate() { Simulate(Time.deltaTime, Cursor.lockState == CursorLockMode.Locked && Application.isFocused); }
        // Deterministic presentation step, also used by the editor validation.
        public void Simulate(float dt, bool captured)
        {
            Initialize(); if (!initialized || dt <= 0) return;
            Vector3 displacement = transform.position - lastPosition; lastPosition = transform.position;
            if (resetVersion != motor.ResetVersion || displacement.sqrMagnitude > 16)
            {
                resetVersion = motor.ResetVersion; Restore(); return;
            }
            float speed = Vector3.ProjectOnPlane(displacement, Vector3.up).magnitude / dt;
            bool moving = enableHeadBob && captured && capsule.enabled && capsule.isGrounded &&
                (climb == null || !climb.IsClimbing) && displacement.y / dt < .5f && speed > minimumMovementSpeed;
            Vector3 target = Vector3.zero;
            if (moving)
            {
                float sprintBlend = Mathf.InverseLerp(motor.walkingSpeed, Mathf.Max(motor.walkingSpeed+.1f,motor.sprintSpeed), speed);
                phase = Mathf.Repeat(phase + dt * Mathf.Lerp(walkingFrequency,sprintingFrequency,sprintBlend) * Mathf.PI * 2, Mathf.PI * 4);
                float weight = Mathf.Clamp01(speed / Mathf.Max(.1f,motor.walkingSpeed));
                if (bending != null && bending.water != null && bending.water.IsHeld) weight *= bendingAmplitudeMultiplier;
                target = new Vector3(Mathf.Sin(phase*.5f)*lateralAmplitude,Mathf.Sin(phase)*verticalAmplitude,0)*weight;
            }
            else if (CurrentOffset.sqrMagnitude < .00000001f) phase = 0;
            CurrentOffset = Vector3.Lerp(CurrentOffset,target,1-Mathf.Exp(-Mathf.Max(.1f,blendSpeed)*dt));
            cameraTransform.localPosition = basePosition + CurrentOffset;
        }
        void Restore()
        {
            phase = 0; CurrentOffset = Vector3.zero;
            if (initialized && cameraTransform != null) cameraTransform.localPosition = basePosition;
        }
        void OnDisable() { Restore(); if (initialized) lastPosition=transform.position; }
    }
}
