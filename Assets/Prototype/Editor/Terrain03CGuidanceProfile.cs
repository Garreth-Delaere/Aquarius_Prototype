using System;
using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public sealed class Terrain03CGuidanceProfile : ScriptableObject
 {
  [Serializable] public sealed class Section
  {public string name;public Vector2[] points;public bool highestSurface;public Section(string n,params Vector2[] p){name=n;points=p;}}
  [Header("Baked natural trail; no runtime generation")]
  [Min(.5f)] public float trailWidth=2.3f;
  [Range(.02f,.08f)] public float surfaceLift=.04f;
  [Min(.3f)] public float sampleSpacing=.65f;
  [Range(20,55)] public float maximumPaintSlope=49;
  public Section[] sections;
  [Header("Sparse opaque vegetation, combined into shared meshes")]
  public int seed=230314;
  [Range(30,300)] public int maximumPlantClusters=180;
  [Range(1,5)] public int tuftsPerCluster=3;
  [Min(1)] public float clearTrailHalfWidth=1.65f;
  [Header("Existing crystal style; shadowless local light")]
  [Range(0,8)] public float nightLightIntensity=3;
  [Range(3,12)] public float lightRange=7.5f;
  public Vector2[] lightAnchors;
  public Vector2[] encounterAnchors;
 }
}
