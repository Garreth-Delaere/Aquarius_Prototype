using UnityEngine;

namespace Aquarius.Prototype
{
    public readonly struct WaterImpact
    {
        // Quantity is measured in the same droplet units as the controlled-water cost.
        public readonly int WaterQuantity;
        public readonly Vector3 Point, Normal, IncomingVelocity;
        public readonly WaterStream Source;
        public readonly bool Absorbed;
        public WaterImpact(int quantity, Vector3 point, Vector3 normal, Vector3 velocity, WaterStream source, bool absorbed)
        { WaterQuantity = quantity; Point = point; Normal = normal; IncomingVelocity = velocity; Source = source; Absorbed = absorbed; }
    }
    // A single optional receiver on the impacted object's parent chain; no enemy-specific dependency.
    public abstract class WaterImpactReceiver : MonoBehaviour
    {
        public abstract void ReceiveWaterImpact(WaterImpact impact);
    }
}
