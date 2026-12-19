using UnityEngine;
namespace Aquarius.Prototype.Editor {
 public sealed class Terrain04CRouteProfile : ScriptableObject {
 [System.Serializable] public sealed class Patch {public string name;public Vector3[] points;public Patch(string name,params Vector3[] points){this.name=name;this.points=points;}}
 [Min(.5f)] public float width=2.2f;
 [Range(.02f,.08f)] public float surfaceLift=.045f;
 public Patch[] patches;
 public Vector3[] crystalAnchors;
 public float[] crystalHeights;
 [Range(3,8)] public float lightRange=5.5f;
 }
}
