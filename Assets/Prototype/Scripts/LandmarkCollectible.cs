using UnityEngine;

namespace Aquarius.Prototype
{
    // One reusable destination reward. No inventory, global manager or permanent progression.
    public sealed class LandmarkCollectible : MonoBehaviour
    {
        public FirstPersonMotor player;
        public Transform collectibleVisual;
        public Transform completionVisual;
        public AudioSource collectionAudio;
        public string completionText = "Mesa summit reached";
        [Min(.2f)] public float collectionRadius = 1.2f;
        [Min(0)] public float bobAmplitude = .13f;
        [Min(0)] public float bobFrequency = .6f;
        public float rotationSpeed = 45f;
        [Min(.1f)] public float celebrationDuration = .7f;
        public bool showCompletionIndicator = true;
        [Range(16,36)] public int completionFontSize = 22;
        public LayerMask obstructionMask = ~0;
        public bool Collected { get; private set; }
        public int CollectionCount { get; private set; }

        CharacterController capsule;
        Vector3 visualRest, completionScale;
        Quaternion visualRotation;
        float clock, celebrationAge;
        int resetVersion;
        bool initialized;
        GUIStyle completionStyle;

        public void Initialize()
        {
            if (initialized || player == null || collectibleVisual == null) return;
            capsule = player.GetComponent<CharacterController>();
            visualRest = collectibleVisual.localPosition;
            visualRotation = collectibleVisual.localRotation;
            if (completionVisual != null) completionScale = completionVisual.localScale;
            resetVersion = player.ResetVersion;
            initialized = true;
            ResetObjective();
        }

        void Start() { Initialize(); }
        void Update() { Simulate(Time.deltaTime); }

        public void Simulate(float dt)
        {
            Initialize();
            if (!initialized) return;
            if (resetVersion != player.ResetVersion) ResetObjective();
            clock += Mathf.Max(0,dt);
            if (!Collected)
            {
                collectibleVisual.localPosition = visualRest + Vector3.up *
                    (Mathf.Sin(clock * bobFrequency * Mathf.PI * 2) * bobAmplitude);
                collectibleVisual.localRotation = visualRotation * Quaternion.Euler(0,clock * rotationSpeed,0);
                TryCollect();
            }
            else if (completionVisual != null && completionVisual.gameObject.activeSelf)
            {
                celebrationAge += Mathf.Max(0,dt);
                float fraction = Mathf.Clamp01(celebrationAge / Mathf.Max(.1f,celebrationDuration));
                completionVisual.localScale = completionScale * Mathf.Lerp(1,2.4f,fraction);
                if (fraction >= 1) completionVisual.gameObject.SetActive(false);
            }
        }

        public bool TryCollect()
        {
            Initialize();
            if (!initialized || Collected || !isActiveAndEnabled || capsule == null || !capsule.enabled) return false;
            Vector3 centre = player.transform.TransformPoint(capsule.center);
            Vector3 destination = transform.position;
            if ((centre-destination).sqrMagnitude > collectionRadius * collectionRadius) return false;
            // Only query on close approaches; a player beneath a solid summit cannot collect through it.
            if (Physics.Linecast(centre,destination,obstructionMask,QueryTriggerInteraction.Ignore)) return false;
            Collected = true;
            CollectionCount++;
            collectibleVisual.gameObject.SetActive(false);
            if (completionVisual != null)
            {
                celebrationAge = 0;
                completionVisual.localScale = completionScale;
                completionVisual.gameObject.SetActive(true);
            }
            if (collectionAudio != null && collectionAudio.clip != null) collectionAudio.Play();
            return true;
        }

        public void ResetObjective()
        {
            if (!initialized) return;
            resetVersion = player.ResetVersion;
            Collected = false; CollectionCount = 0;
            clock = celebrationAge = 0;
            collectibleVisual.gameObject.SetActive(true);
            collectibleVisual.localPosition = visualRest;
            collectibleVisual.localRotation = visualRotation;
            if (completionVisual != null)
            {
                completionVisual.localScale = completionScale;
                completionVisual.gameObject.SetActive(false);
            }
            if (collectionAudio != null) collectionAudio.Stop();
        }

        void OnGUI()
        {
            if (!Collected || !showCompletionIndicator) return;
            if (completionStyle == null) completionStyle = new GUIStyle(GUI.skin.box)
            {
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true
            };
            completionStyle.fontSize = completionFontSize;
            GUI.Box(new Rect(Screen.width-310,14,296,52),completionText,completionStyle);
        }
    }
}
