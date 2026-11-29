using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class PortableWater01Builder
    {
        public const string Output="Builds/PortableWater01Preview";
        public static void Build()
        {
            Directory.CreateDirectory(Output);var report=new StringBuilder();
            foreach(string path in new[]{ValleySceneBuilder.ScenePath,IsolatedStartingAreaBuilder.ScenePath})
            {
                var scene=EditorSceneManager.OpenScene(path);
                var player=UnityEngine.Object.FindFirstObjectByType<FirstPersonMotor>();var controls=player.GetComponent<StreamManipulator>();
                if(player.GetComponent<PortableWaterStorage>()!=null)throw new InvalidOperationException("Portable water already installed in "+path+"; refusing to overwrite tuning.");
                var storage=player.gameObject.AddComponent<PortableWaterStorage>();storage.player=player;storage.manipulator=controls;
                storage.tutorial=UnityEngine.Object.FindFirstObjectByType<EnvironmentalOnboarding>();storage.maximumCapacity=controls.water.dropletsPerDraw;
                storage.startingQuantity=storage.maximumCapacity;storage.gateWithTutorial=storage.tutorial!=null;controls.portableWater=storage;
                report.AppendLine(path+": capacity/start "+storage.maximumCapacity+" units; Q draws/guides, E refills/returns; tutorial gate="+storage.gateWithTutorial+". No environment or source edits.");
                var bob=player.GetComponent<FirstPersonHeadBob>();
                if(bob!=null){report.AppendLine($"Bob vertical {bob.verticalAmplitude} -> 0.07, horizontal {bob.lateralAmplitude} -> 0.04; existing coordinated rhythm/sprint/bending attenuation retained.");bob.verticalAmplitude=.07f;bob.lateralAmplitude=.04f;}
                var fall=player.GetComponent<PlayerFallPresentation>();
                if(fall!=null)
                {
                    report.AppendLine($"Shake start/full {fall.shakeStartSpeed}/{fall.shakeFullSpeed} -> 3.5/14 m/s; amplitude {fall.shakeAmplitude} -> 0.2 m; frequency {fall.shakeFrequency} -> 9.5. Ordinary jumps protected until falling below takeoff; landing feedback unchanged; health/death off.");
                    fall.shakeStartSpeed=3.5f;fall.shakeFullSpeed=14;fall.shakeAmplitude=.2f;fall.shakeFrequency=9.5f;fall.keepOrdinaryJumpsCalm=true;
                }
                var damage=player.GetComponent<PlayerFallDamage>();if(damage!=null)damage.enableFallDamage=false;
                EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();File.WriteAllText(Output+"/build.txt",report.ToString());
        }
    }
}
