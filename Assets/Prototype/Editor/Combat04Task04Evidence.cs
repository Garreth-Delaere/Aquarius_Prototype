using System.IO;
using System.Linq;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04Evidence
    {
        // Same camera and original assets at day/night, with arranged idle actor positions.
        public static void Capture()
        {
            Directory.CreateDirectory(Combat04Task04.Output);
            var story = Frozone03Validation.SetupChamber();
            var encounter = story.player.GetComponent<CombatSurvival>().encounter;
            encounter.Initialize();
            var camera = new GameObject("Temporary melee comparison camera").AddComponent<Camera>();
            camera.fieldOfView = 70;
            camera.farClipPlane = 350;
            camera.transform.position = new Vector3(24, 2.2f, -26);
            camera.transform.LookAt(new Vector3(24, 1.4f, -18));
            int i = 0;
            foreach (var variant in new[] { FireGhoul.MeleeVariant.Small, FireGhoul.MeleeVariant.Standard, FireGhoul.MeleeVariant.Large })
            {
                var enemy = encounter.population.First(g => g.meleeVariant == variant);
                enemy.gameObject.SetActive(true);
                enemy.Initialize();
                enemy.ResetEnemy();
                var capsule = enemy.GetComponent<CharacterController>();
                capsule.enabled = false;
                enemy.transform.SetPositionAndRotation(new Vector3(20.8f + i * 3.2f, .15f, -18), Quaternion.Euler(0,180,0));
                capsule.enabled = true;
                i++;
            }
            foreach (float night in new[] {0f,1f})
            {
                encounter.atmosphere.Apply(night);
                Narrative01Evidence.Capture(camera, Combat04Task04.Output + (night==0?"/mixed-day.png":"/mixed-night.png"));
            }
            File.WriteAllText(Combat04Task04.Output+"/evidence-notes.txt", "Left to right: small, standard, large. Arranged idle camera fixtures using original meshes, materials and approved night lighting. Not human gameplay or an FPS benchmark.\n");
            Object.DestroyImmediate(camera.gameObject);
        }
    }
}
