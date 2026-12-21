using UnityEngine;

namespace Aquarius.Prototype
{
    // Development comparison only. All three experiments use the same resource units and dynamics.
    [DisallowMultipleComponent]
    public sealed class WaterResearchComparison : MonoBehaviour
    {
        public enum Variant { CurrentRibbonReference, OriginalDropletReference, A_Droplets, B_Continuous, C_Hybrid }
        [Tooltip("Switch live in the Inspector. References retain approved08B physics; A/B/C share the experimental physics below.")]
        public Variant variant = Variant.CurrentRibbonReference;
        public bool Experimental => enabled && variant >= Variant.A_Droplets;
        public bool Original => enabled && variant == Variant.OriginalDropletReference;
        [Header("Shared A/B/C physical dynamics — no damage multipliers")]
        [Range(1,2.2f)] public float leadingConcentration = 1.55f;
        [Range(1,2)] public float fastHeadResponse = 1.3f;
        [Range(0,20)] public float reversalBraking = 8;
        [Range(.05f,.65f)] public float stopGrace = .16f;
        [Range(1,2)] public float recollectionMultiplier = 1.2f;
        [Range(0,8)] public float movingTailFollow = 2.5f;
        [Header("B/C surface — fixed768 triangles, spatial smoothing only")]
        [Range(.25f,.85f)] public float tailTaper = .48f;
        [Range(0,1)] public float visualSmoothing = .25f;
        [Header("Shared inexpensive feedback")]
        [Range(0,1)] public float secondaryIntensity = .65f;
        public WaterGameFeel feedback;
        int feedbackFrame = -1;
        Vector3 lastVelocity;
        public void MotionFeedback(Vector3 position, Vector3 velocity, int quantity)
        {
            if(!Experimental || !Application.isPlaying || Time.timeScale<=0 || feedbackFrame==Time.frameCount)return;
            feedbackFrame=Time.frameCount;
            float change=(velocity-lastVelocity).magnitude;
            if(secondaryIntensity>0 && velocity.magnitude>3 && change>2)
                feedback?.LiquidMotion(position,velocity.magnitude,quantity,secondaryIntensity);
            lastVelocity=velocity;
        }
        void OnDisable(){lastVelocity=Vector3.zero;feedbackFrame=-1;}
    }
}
