using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04
    {
        public const string Output = "Builds/Combat04Task04";
        public const string Marker = "Combat04 Task04 - mixed melee identities";

        public static void Apply()
        {
            var scene = EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
            if (GameObject.Find(Marker) != null) throw new Exception("Task04 already authored.");
            Directory.CreateDirectory(Output);
            var changed = new HashSet<string>();
            void Track(UnityEngine.Object target) => changed.Add(GlobalObjectId.GetGlobalObjectIdSlow(target).targetObjectId.ToString());
            var story = UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();
            var encounter = story.player.GetComponent<CombatSurvival>().encounter;
            var defence = story.player.GetComponent<PlayerDefence>();
            defence.dodgeCooldown = .88f;
            Track(defence);
            var cues = story.player.GetComponent<MechanicCues>();
            cues.shoveKeyFontSize = 42;
            cues.shoveCardScale = 1.2f;
            Track(cues);

            // Fixed inexpensive pool: interleave identities instead of spawning separate enemy systems.
            int[] smallSlots = { 1, 4, 6, 10 };
            int[] largeSlots = { 3, 8 };
            for (int i = 0; i < encounter.population.Length; i++)
            {
                var enemy = encounter.population[i];
                bool small = Array.IndexOf(smallSlots, i) >= 0;
                bool large = Array.IndexOf(largeSlots, i) >= 0;
                enemy.meleeVariant = small ? FireGhoul.MeleeVariant.Small : large ? FireGhoul.MeleeVariant.Large : FireGhoul.MeleeVariant.Standard;
                enemy.name = "Withered " + (i + 1) + " - " + enemy.meleeVariant;
                Track(enemy.gameObject);
                var appearance = enemy.appearance;
                var capsule = enemy.GetComponent<CharacterController>();
                if (small || large)
                {
                    enemy.health = small ? 45 : 160;
                    // A well-placed advancing freeze remains decisive, even against a heavy target.
                    enemy.freezingDamage = enemy.health;
                    enemy.speed = small ? 3.05f : 1.55f;
                    enemy.knockbackMultiplier = small ? 1.4f : .55f;
                    enemy.remainsSpread = small ? .72f : 1.3f;
                    enemy.attackAnticipation = small ? .4f : 1.05f;
                    enemy.attackRecovery = small ? .85f : 1.65f;
                    enemy.attackDamage = small ? 15 : 35;
                    enemy.attackRange = small ? 1.55f : 2.2f;
                    enemy.stoppingDistance = small ? 1.05f : 1.6f;
                    enemy.model.localScale = Vector3.Scale(enemy.model.localScale,
                        small ? new Vector3(.72f, .72f, .72f) : new Vector3(1.6f, 1.3f, 1.35f));
                    capsule.height = small ? 1.45f : 2.7f;
                    capsule.radius = small ? .24f : .48f;
                    capsule.center = Vector3.up * capsule.height * .5f;
                    appearance.healthBar.localPosition = Vector3.up * (small ? 1.68f : 3.0f);
                    appearance.soundPitch = small ? 1.16f : .72f;
                    appearance.impactWeight = small ? .85f : 1.2f;
                    appearance.strideRate = small ? 1.3f : .72f;
                    appearance.footstepVolume = large ? .5f : 0;
                    appearance.footstepDistance = 1.15f;
                    if (large)
                    {
                        appearance.torso.localScale = Vector3.Scale(appearance.torso.localScale, new Vector3(1.15f, 1, 1.1f));
                        Track(appearance.torso);
                    }
                    Track(enemy.model);
                    Track(capsule);
                    Track(appearance.healthBar);
                }
                Track(enemy);
                Track(appearance);
            }
            new GameObject(Marker);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            File.WriteAllLines(Output + "/changed.txt", changed);
            File.WriteAllText(Output + "/authoring.txt", "12 existing actors: 6 standard, 4 small, 2 large. Original material/mesh assets reused. No new lights, AI systems or ranged attacks.\n");
        }

        public static void ApplyAndValidate()
        {
            Apply();
            Combat04Task04Validation.Run();
        }
    }
}
