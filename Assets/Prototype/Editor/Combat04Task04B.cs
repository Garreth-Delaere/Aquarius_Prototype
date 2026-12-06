using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04B
    {
        public const string Output="Builds/Combat04Task04B";
        public static void Apply()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            Directory.CreateDirectory(Output);
            var story=Object.FindFirstObjectByType<CavernRescueOnboarding>();
            var encounter=story.player.GetComponent<CombatSurvival>().encounter;
            var changed=new HashSet<string>();
            foreach(var g in encounter.population)
            {
                bool large=g.meleeVariant==FireGhoul.MeleeVariant.Large;
                g.waterBalanceThreshold=large?9:g.meleeVariant==FireGhoul.MeleeVariant.Small?4.5f:6;
                g.waterBalanceDecay=2.4f;g.waterBalanceInterval=.3f;g.minimumBalanceImpulse=1.1f;
                g.shoveFollowupWindow=2.2f;g.knockdownFallTime=.24f;
                g.knockdownDownTime=large?1.35f:1.1f;g.knockdownGetUpTime=large?.95f:.75f;
                g.knockdownGraceTime=.9f;
                changed.Add(GlobalObjectId.GetGlobalObjectIdSlow(g).targetObjectId.ToString());
            }
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            File.WriteAllLines(Output+"/changed.txt",changed);
        }
        public static void ApplyAndValidate(){Apply();Combat04Task04BValidation.Run();}
    }
}
