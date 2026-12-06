using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04A
    {
        public const string Output = "Builds/Combat04Task04A";
        public static void Apply()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            Directory.CreateDirectory(Output);
            var story=UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();
            var encounter=story.player.GetComponent<CombatSurvival>().encounter;
            var changed=new HashSet<string>();
            void Track(UnityEngine.Object target)=>changed.Add(GlobalObjectId.GetGlobalObjectIdSlow(target).targetObjectId.ToString());
            encounter.allowSmallWithered=false;
            Track(encounter);
            foreach(var enemy in encounter.population)
            {
                if(enemy.meleeVariant==FireGhoul.MeleeVariant.Large)
                {
                    enemy.freezingDamage=80;
                    Track(enemy);
                }
                if(enemy.meleeVariant==FireGhoul.MeleeVariant.Standard)
                {
                    enemy.liquidContactPadding=.22f;
                    enemy.freezeContactPadding=.25f;
                    Track(enemy);
                }
            }
            var defence=story.player.GetComponent<PlayerDefence>();
            defence.dodgeCooldown=.66f;
            defence.shoveCooldown=.64f;
            Track(defence);
            var cues=story.player.GetComponent<MechanicCues>();
            cues.shoveKeyFontSize=30;
            cues.shoveCardScale=1;
            cues.dodgeKeyFontSize=42;
            cues.dodgeCardScale=1.4f;
            Track(cues);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.WriteAllLines(Output+"/changed.txt",changed);
        }
        public static void ApplyAndValidate()
        {
            Apply();
            Combat04Task04AValidation.Run();
        }
    }
}
