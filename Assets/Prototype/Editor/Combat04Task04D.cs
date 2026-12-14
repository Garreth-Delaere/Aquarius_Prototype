using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04D
    {
        public const string Output="Builds/Combat04Task04D";
        public static void Apply()
        {
            var scene=EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);Directory.CreateDirectory(Output);
            var s=Object.FindFirstObjectByType<CavernRescueOnboarding>();var hp=s.player.GetComponent<CombatSurvival>();var e=hp.encounter;
            e.lakeDepartureDelay=.3f;e.progressionDistanceForNight=18;e.progressionHeightForNight=5;
            e.maximumDuskProgressPerSecond=.4f;e.firstWarningDuration=2;e.secondWarningDuration=2.6f;e.combatAdviceDuration=4;e.warningPreviewBeforeEmergence=.35f;
            hp.faintFadeOutDuration=1.1f;hp.blackoutHoldDuration=.15f;hp.awakeningDuration=s.GetUpDuration;
            hp.faintTimeScale=.15f;hp.faintAudioLevel=.06f;
            var ids=new List<string>{GlobalObjectId.GetGlobalObjectIdSlow(e).targetObjectId.ToString(),GlobalObjectId.GetGlobalObjectIdSlow(hp).targetObjectId.ToString()};
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);File.WriteAllLines(Output+"/changed.txt",ids);
            File.WriteAllText(Output+"/retry-location.txt",hp.revivalPoint.position+" facing "+hp.revivalPoint.forward+"\n");
        }
        public static void ApplyAndValidate(){Apply();Combat04Task04DValidation.Run();}
    }
}
