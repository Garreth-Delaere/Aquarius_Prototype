using UnityEngine;

namespace Aquarius.Prototype
{
    // Explicit authored landing protection, not a new water simulation or trigger volume.
    public sealed class SafeWaterLanding : MonoBehaviour
    {
        public WaterSource source;
        public Collider bedCollider;
        [Tooltip("Authored effective water depth for this prototype. The greybox pond bed remains shallow/walkable.")]
        [Min(0)] public float effectiveDepth = 3;
        [Tooltip("Maximum surface-to-contact separation for this shallow greybox landing bed.")]
        [Min(.01f)] public float bedContactTolerance = .2f;
        public bool Protects(Collider landedOn, Vector3 feet, float requiredDepth)
        {
            if (!isActiveAndEnabled || source == null || !source.isActiveAndEnabled || bedCollider == null ||
                landedOn != bedCollider || effectiveDepth < requiredDepth) return false;
            // Existing source picking follows the actual visible ellipse, including scaled/moved surfaces.
            float tolerance = Mathf.Max(.01f, bedContactTolerance);
            if (!source.TryPick(new Ray(feet + Vector3.up*tolerance,Vector3.down),tolerance*2,out float distance)) return false;
            float surfaceAboveFeet = tolerance-distance;
            return surfaceAboveFeet >= -.03f && surfaceAboveFeet <= tolerance;
        }
    }
}
