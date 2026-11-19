using UnityEngine;

namespace Aquarius.Prototype
{
    // Small greybox-specific objective/reset helper. Constructions survive failed attempts.
    public sealed class PillarCourse : MonoBehaviour
    {
        public FirstPersonMotor player;
        public WaterStream water;
        public Transform destination;
        public Vector3 destinationSize = new Vector3(3.8f, 2.4f, 3.8f);
        [Tooltip("Legacy river hazard. Leave disabled for walkable grass terrain.")]
        public bool enableRiverReset = false;
        public float riverResetHeight = 0.45f;
        public bool ReachedDestination { get; private set; }
        public int Falls { get; private set; }
        void Update() { CheckProgress(); }
        public void CheckProgress()
        {
            if (player == null) return;
            if (enableRiverReset && player.transform.position.y < riverResetHeight)
            {
                if (water != null) water.Release();
                player.ResetPlayer(); Falls++;
                return;
            }
            if (destination != null && new Bounds(destination.position + Vector3.up * 0.9f, destinationSize).Contains(player.transform.position))
                ReachedDestination = true;
        }
        void OnGUI()
        {
            if (ReachedDestination)
                GUI.Box(new Rect(Screen.width - 310, 12, 298, 40), "DESTINATION REACHED");
        }
    }
}
