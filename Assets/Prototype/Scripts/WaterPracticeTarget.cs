using UnityEngine;

namespace Aquarius.Prototype
{
    // Temporary, stationary feedback target. Future recipients can use the same base receiver.
    public sealed class WaterPracticeTarget : WaterImpactReceiver
    {
        public Renderer face;
        public WaterProjectileSystem projectiles;
        [Min(.1f)] public float flashDuration = 1.2f;
        public Color hitColor = new Color(.2f, 1f, .35f, 1f);
        public int HitCount { get; private set; }
        public int WaterReceived { get; private set; }
        float flashTime;
        int resetVersion;
        MaterialPropertyBlock properties;
        static readonly int BaseColor = Shader.PropertyToID("_BaseColor"), ColorId = Shader.PropertyToID("_Color");
        void Start()
        {
            if (face == null) face = GetComponent<Renderer>();
            resetVersion = projectiles != null ? projectiles.ResetVersion : 0;
        }
        public override void ReceiveWaterImpact(WaterImpact impact)
        {
            HitCount++; WaterReceived += impact.WaterQuantity; flashTime = flashDuration;
            if (face == null) face = GetComponent<Renderer>();
            if (face == null) return;
            if (properties == null) properties = new MaterialPropertyBlock();
            properties.SetColor(BaseColor, hitColor); properties.SetColor(ColorId, hitColor); face.SetPropertyBlock(properties);
        }
        void Update()
        {
            if (projectiles != null && projectiles.ResetVersion != resetVersion)
            { resetVersion = projectiles.ResetVersion; HitCount = WaterReceived = 0; flashTime = 0; if (face != null) face.SetPropertyBlock(null); }
            if (flashTime <= 0) return;
            flashTime -= Time.deltaTime;
            if (flashTime <= 0 && face != null) face.SetPropertyBlock(null);
        }
    }
}
