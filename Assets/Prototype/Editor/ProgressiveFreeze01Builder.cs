using System;
using System.IO;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace Aquarius.Prototype.Editor
{
    public static class ProgressiveFreeze01Builder
    {
        public const string Output="Builds/ProgressiveFreeze01Preview";
        public static void Build()
        {
            var report=new StringBuilder();Directory.CreateDirectory(Output);
            foreach(var path in new[]{ValleySceneBuilder.ScenePath,IsolatedStartingAreaBuilder.ScenePath})
            {
                var scene=EditorSceneManager.OpenScene(path);var water=UnityEngine.Object.FindFirstObjectByType<WaterStream>();
                water.enableProgressiveFreezing=true;water.partialFreezeQuantity=40;water.minimumPartialFreezeQuantity=20;water.minimumLiquidRemainder=20;water.partialFreezeInterval=.25f;water.maximumPartialStructures=8;
                var player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();var fx=player.GetComponent<PlayerFallPresentation>();
                if(fx!=null)
                {
                    report.AppendLine($"{path}: shake amplitude {fx.shakeAmplitude} -> .45, frequency {fx.shakeFrequency} -> 11.5; threshold/full {fx.shakeStartSpeed}/{fx.shakeFullSpeed} unchanged. Impact {fx.minimumImpactOffset}..{fx.maximumImpactOffset} -> .10.. .32 m, duration {fx.impactDuration} -> .32 s. Contact hold .035 s, damping 4, one recovery oscillation; held-impact weight .25 -> .55.");
                    fx.shakeAmplitude=.45f;fx.shakeFrequency=11.5f;fx.minimumImpactOffset=.1f;fx.maximumImpactOffset=.32f;fx.impactDuration=.32f;fx.impactContactHold=.035f;fx.impactRecoveryDamping=4;fx.impactRecoveryOscillations=1;fx.bendingImpactMultiplier=.55f;
                    player.GetComponent<FirstPersonHeadBob>().maximumCameraOffset=.38f;
                }
                var damage=player.GetComponent<PlayerFallDamage>();if(damage!=null)damage.enableFallDamage=false;
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            report.AppendLine("C discrete tail freeze; default 40 units, minimum 20, leave 20 liquid, .25 s cooldown, eight active partial structures. F full freeze remains unrestricted. No new art/audio/environment assets.");
            File.WriteAllText(Output+"/build.txt",report.ToString());
        }
    }
}
