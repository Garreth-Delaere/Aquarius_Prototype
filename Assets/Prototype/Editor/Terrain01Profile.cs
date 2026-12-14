using UnityEngine;
namespace Aquarius.Prototype.Editor
{
    // Editor-only bake data. No terrain generation or simulation in the player build.
    public sealed class Terrain01Profile : ScriptableObject
    {
        [Header("World metres; regenerate ground with Aquarius/Terrain 01/Rebake ground")]
        public float minimumX=-90,maximumX=110,minimumZ=-58,maximumZ=186,seamZ=-8;
        public float gridSpacing=2,upperValleyHeight=30,rimHeight=35,ravineDepth=10;
        [HideInInspector] public Mesh approvedGround;
        [HideInInspector] public Vector3 approvedPosition,approvedScale;
        [HideInInspector] public Quaternion approvedRotation;
    }
}
