using UnityEngine;
namespace Aquarius.Prototype.Editor
{
 public sealed class Terrain03RouteProfile:ScriptableObject
 {
  public Vector2 gullyCentre=new Vector2(-6,59);
  [Min(1)] public float gullyDepth=5.5f,gullyHalfWidth=3.4f,bankBlend=2.2f,gullyHalfLength=13;
  [Min(1)] public float westRecoveryFade=16,eastFade=4;
 }
}
