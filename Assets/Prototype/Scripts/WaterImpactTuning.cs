using UnityEngine;
namespace Aquarius.Prototype {
 public enum WaterImpactTier { Weak, Solid, Powerful }
 // One shared threshold source for scored hits and their anticipatory water visuals.
 [CreateAssetMenu(menuName="Aquarius/Water impact tuning")]
 public sealed class WaterImpactTuning : ScriptableObject {
 static WaterImpactTuning fallback;
 public static WaterImpactTuning Resolve(WaterImpactTuning configured){if(configured!=null)return configured;if(fallback==null){fallback=CreateInstance<WaterImpactTuning>();fallback.name="Shared runtime water impact defaults";fallback.hideFlags=HideFlags.HideAndDontSave;}return fallback;}
 [Header("Existing damage curve and launch thresholds (metres/second)")]
 [Min(.1f)] public float minimumDamageSpeed=2.2f,solidSpeed=6,launchSpeed=8.5f,maximumDamageSpeed=10;
 [Header("Accumulated incoming water — quantity times excess speed")]
 [Min(.1f)] public float minimumIncomingSpeed=1;
 [Min(1)] public float damageMomentumThreshold=48,launchMomentumThreshold=160;
 [Min(.1f)] public float accumulationDecayRate=12;
 [Min(.03f)] public float incomingRearmTime=.08f;
 [Range(20,120)] public float incomingRedirectAngle=55;
 [Min(1)] public int fullResponseQuantity=24;
 [Range(0,.5f)] public float initialRecoilStrength=.12f;
 [Min(.1f)] public float environmentalImpactMultiplier=2;
 [Header("Brief localized hit flashes")]
 [ColorUsage(false,true)] public Color weakColor=new Color(.64f,.82f,.83f),solidColor=new Color(1,.52f,.18f),powerfulColor=new Color(.68f,.38f,1);
 [Range(.06f,.25f)] public float flashDuration=.16f;
 public WaterImpactTier Classify(float speed)=>Classify(speed,solidSpeed,launchSpeed);
 public static WaterImpactTier Classify(float speed,float solid,float powerful)=>speed>=powerful?WaterImpactTier.Powerful:speed>=solid?WaterImpactTier.Solid:WaterImpactTier.Weak;
 public Color ColorFor(WaterImpactTier tier)=>tier==WaterImpactTier.Powerful?powerfulColor:tier==WaterImpactTier.Solid?solidColor:weakColor;
 public float Momentum(float speed)=>Mathf.InverseLerp(minimumDamageSpeed,launchSpeed,speed);
 void OnValidate(){solidSpeed=Mathf.Max(minimumDamageSpeed+.1f,solidSpeed);launchSpeed=Mathf.Max(solidSpeed+.1f,launchSpeed);maximumDamageSpeed=Mathf.Max(launchSpeed,maximumDamageSpeed);}
 }
}
