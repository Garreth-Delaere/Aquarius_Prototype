using UnityEngine;

namespace Aquarius.Prototype
{
    // Definitive Continuous B appearance and physical tuning. The droplet simulation remains authoritative.
    [DisallowMultipleComponent]
    public sealed class WaterAppearanceProfile : MonoBehaviour
    {
        [Header("Physical response — no damage multipliers")]
        [Range(1,2.2f)] public float leadingConcentration = 1.55f;
        [Range(1,2)] public float fastHeadResponse = 1.3f;
        [Range(0,20)] public float reversalBraking = 8;
        [Range(.05f,.65f)] public float stopGrace = .16f;
        [Range(1,2)] public float recollectionMultiplier = 1.2f;
        [Range(0,8)] public float movingTailFollow = 2.5f;
        [Header("Continuous B surface — fixed768 triangles, spatial smoothing only")]
        [Range(.25f,.85f)] public float tailTaper = .48f;
        [Range(0,1)] public float visualSmoothing = .25f;
        [Header("Inexpensive secondary feedback")]
        [Range(0,1)] public float secondaryIntensity = .65f;
        public WaterGameFeel feedback;
        int feedbackFrame = -1;
        Vector3 lastVelocity;
        public void MotionFeedback(Vector3 position, Vector3 velocity, int quantity)
        {
            if(!Application.isPlaying || Time.timeScale<=0 || feedbackFrame==Time.frameCount)return;
            feedbackFrame=Time.frameCount;
            float change=(velocity-lastVelocity).magnitude;
            if(secondaryIntensity>0 && velocity.magnitude>3 && change>2)
                feedback?.LiquidMotion(position,velocity.magnitude,quantity,secondaryIntensity);
            lastVelocity=velocity;
        }
        void OnDisable(){lastVelocity=Vector3.zero;feedbackFrame=-1;}
    }
}
