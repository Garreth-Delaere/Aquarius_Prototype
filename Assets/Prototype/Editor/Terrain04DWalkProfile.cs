using System;
using UnityEngine;
namespace Aquarius.Prototype.Editor {
 // Authoring-only profile: rerunning the bake is explicit, never a runtime terrain operation.
 public sealed class Terrain04DWalkProfile : ScriptableObject {
 [Serializable] public sealed class Corridor {
 public string name; public Vector3[] points;
 public float halfWidth=2.4f,feather=3,maximumHeightChange=3.5f;
 public Corridor(string n,params Vector3[] p){name=n;points=p;}
 }
 public Corridor[] corridors;
 public float trailWidth=2.6f;
 public float sampleSpacing=.45f;
 public float surfaceLift=.045f;
 }
}
