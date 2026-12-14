using System;
using UnityEngine;
namespace Aquarius.Prototype.Editor
{
    [Serializable] public sealed class GreyboxWatercourse
    {
        public string name;public float width=2;public Vector3[] points;
        public GreyboxWatercourse(string name,float width,params Vector3[] points){this.name=name;this.width=width;this.points=points;}
    }
    // Editor-only watershed definition. Baked meshes, existing sources and shaders ship in builds.
    public sealed class Terrain01WaterProfile : ScriptableObject
    {
        public float minimumX=-70,maximumX=84,minimumZ=-58,maximumZ=158;
        public Vector3 middleLake=new Vector3(0,7,29),upperLake=new Vector3(26,21,76);
        public Vector2 middleSize=new Vector2(26,20),upperSize=new Vector2(28,22);
        public float basinDepth=.65f,channelDepth=.7f;
        public GreyboxWatercourse[] rivers;
    }
}
