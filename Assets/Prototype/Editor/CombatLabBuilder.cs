using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Aquarius.Prototype
{
    static class CombatLabBuilder
    {
        const string ProductionPath = "Assets/Scenes/Valley01.unity";
        const string LabPath = "Assets/Scenes/CombatLab01.unity";
        const string StagingPath = "Assets/Scenes/CombatLab01.Build.unity";

        [MenuItem("Aquarius/Build Combat Lab from Valley01")]
        public static void Build()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetSceneByPath(LabPath).isLoaded)
                throw new InvalidOperationException("Close CombatLab01 and exit Play Mode before rebuilding it.");
            if (File.Exists(StagingPath))
                throw new InvalidOperationException("Combat Lab staging path is already occupied.");

            var previousScene = SceneManager.GetActiveScene();
            Scene scene = default;
            try
            {
                File.Copy(ProductionPath, StagingPath);
                AssetDatabase.ImportAsset(StagingPath, ImportAssetOptions.ForceSynchronousImport);
                scene = EditorSceneManager.OpenScene(StagingPath, OpenSceneMode.Additive);
                SceneManager.SetActiveScene(scene);
                Compose(scene);
                if (!EditorSceneManager.SaveScene(scene, LabPath, true))
                    throw new InvalidOperationException("CombatLab01 could not be saved.");
            }
            finally
            {
                if (previousScene.IsValid() && previousScene.isLoaded) SceneManager.SetActiveScene(previousScene);
                if (scene.IsValid() && scene.isLoaded) EditorSceneManager.CloseScene(scene, true);
                AssetDatabase.DeleteAsset(StagingPath);
            }
        }

        static void Compose(Scene scene)
        {
            var story = InScene<CavernRescueOnboarding>(scene).Single();
            var survival = story.GetComponent<CombatSurvival>();
            var encounter = survival.encounter;
            var player = survival.player;
            var bending = story.bending;
            var water = bending.water;
            var actors = encounter.population.Where(enemy => enemy != null &&
                enemy.meleeVariant == FireGhoul.MeleeVariant.Standard).Take(4).ToArray();
            if (actors.Length != 4) throw new InvalidOperationException("Combat Lab needs four standard Withered.");

            var keep = new HashSet<GameObject>();
            KeepRoot(player.gameObject, keep);
            KeepRoot(water.gameObject, keep);
            KeepRoot(encounter.gameObject, keep);
            KeepRoot(encounter.remains.gameObject, keep);
            KeepRoot(encounter.soundscape.gameObject, keep);
            foreach (var actor in actors) KeepRoot(actor.gameObject, keep);
            StripChildren(encounter.transform, keep);
            StripChildren(encounter.remains.transform, keep);

            Remove<WindingParkourGuidance>(player);
            Remove<WaterbendingTraversal>(player);
            Remove<WaterbendingEducation>(player);
            Remove<SpiritPowerSharing>(player);
            Remove<WaterSpiritCompanion>(player);
            Remove<MechanicCues>(player);
            Remove<GuidedConstructionFeedback>(player);
            foreach (var root in scene.GetRootGameObjects())
                if (!keep.Contains(root)) Object.DestroyImmediate(root);

            var geometry = new GameObject("Combat Lab geometry").transform;
            Material floor = Material("CourseDeck");
            Material wall = Material("CourseRock");
            Material basin = Material("CourseWater");
            Vector3 single = Vector3.left * 55f, crowd = Vector3.right * 55f;
            Room(geometry, "Preparation", Vector3.zero, 18f, floor, wall);
            Room(geometry, "Single arena", single, 40f, floor, wall);
            Room(geometry, "Crowd arena", crowd, 44f, floor, wall);

            var supplies = new List<WaterSource>();
            supplies.Add(Pool(geometry, new Vector3(0, .04f, 4), basin));
            foreach (var centre in new[] { single, crowd })
            {
                supplies.Add(Pool(geometry, centre + new Vector3(-5, .04f, -9), basin));
                supplies.Add(Pool(geometry, centre + new Vector3(5, .04f, -9), basin));
                supplies.Add(Pool(geometry, centre + new Vector3(-10, .04f, 5), basin));
                supplies.Add(Pool(geometry, centre + new Vector3(10, .04f, 5), basin));
            }
            bending.source = supplies[0];
            bending.additionalSources = supplies.Skip(1).ToArray();

            story.combatPractice = true;
            story.spirit = null;
            story.tutorial = null;
            story.education = null;
            story.companion = null;
            story.fountainChapter = null;
            var prep = Marker(geometry, "Safe preparation / retry", new Vector3(0, .05f, -4));
            survival.revivalPoint = prep;
            player.transform.SetPositionAndRotation(prep.position, prep.rotation);
            var singleEntry = Marker(geometry, "Single entrance", single + new Vector3(0, .05f, -12));
            var crowdEntry = Marker(geometry, "Crowd entrance", crowd + new Vector3(0, .05f, -12));

            encounter.population = actors;
            encounter.maximumActive = actors.Length;
            encounter.emergencePoints = Array.Empty<Transform>();
            encounter.entryStarts = encounter.entryCrests = encounter.entryLandings = Array.Empty<Transform>();
            encounter.journey = null;
            encounter.fountain = null;
            encounter.atmosphere = null;
            encounter.remains.maximumCorpses = 12;

            Place(actors[0], single, new Vector3(0, .03f, -2), 39f);
            Place(actors[1], crowd, new Vector3(-5, .03f, -2), 43f);
            Place(actors[2], crowd, new Vector3(0, .03f, -3), 43f);
            Place(actors[3], crowd, new Vector3(5, .03f, -2), 43f);

            var light = new GameObject("Practice daylight").AddComponent<Light>();
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(49, -32, 0);
            light.shadows = LightShadows.Soft;
            light.intensity = 1.15f;
            RenderSettings.sun = light;
            RenderSettings.fog = false;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(.53f, .57f, .63f);

            new GameObject("Combat Lab session").AddComponent<CombatLabSession>().Configure(encounter, singleEntry, crowdEntry);
            Debug.Log($"CombatLab01 built with {actors.Length} standard Withered and {supplies.Count} infinite sources.");
        }

        static IEnumerable<T> InScene<T>(Scene scene) where T : Component =>
            scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true));

        static void KeepRoot(GameObject obj, HashSet<GameObject> keep)
        {
            obj.transform.SetParent(null, true);
            keep.Add(obj);
        }

        static void StripChildren(Transform holder, HashSet<GameObject> keep)
        {
            foreach (var child in holder.Cast<Transform>().ToArray())
                if (!keep.Contains(child.gameObject)) Object.DestroyImmediate(child.gameObject);
        }

        static void Remove<T>(FirstPersonMotor player) where T : Component
        {
            var component = player.GetComponent<T>();
            if (component != null) Object.DestroyImmediate(component);
        }

        static Material Material(string name) =>
            AssetDatabase.LoadAssetAtPath<Material>($"Assets/Prototype/Materials/{name}.mat") ??
            throw new InvalidOperationException($"Missing Combat Lab material {name}.");

        static Transform Marker(Transform parent, string name, Vector3 position)
        {
            var marker = new GameObject(name).transform;
            marker.SetParent(parent, false);
            marker.position = position;
            return marker;
        }

        static GameObject Box(Transform parent, string name, Vector3 position, Vector3 size, Material material)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent, false);
            obj.transform.position = position;
            obj.transform.localScale = size;
            obj.GetComponent<MeshRenderer>().sharedMaterial = material;
            return obj;
        }

        static void Room(Transform geometry, string name, Vector3 centre, float width, Material floor, Material wall)
        {
            var room = Marker(geometry, name, centre);
            Box(room, "Floor", centre + Vector3.down * .5f, new Vector3(width, 1, width), floor);
            for (int side = -1; side <= 1; side += 2)
            {
                Box(room, "End wall", centre + new Vector3(0, 3.5f, side * width * .5f), new Vector3(width + 1, 7, 1), wall);
                Box(room, "Side wall", centre + new Vector3(side * width * .5f, 3.5f, 0), new Vector3(1, 7, width), wall);
            }
        }

        static WaterSource Pool(Transform geometry, Vector3 position, Material material)
        {
            var surface = Box(geometry, "Infinite water supply", position, new Vector3(4, .08f, 3), material);
            Object.DestroyImmediate(surface.GetComponent<Collider>());
            var source = Marker(geometry, "Water pickup", position + Vector3.up * .04f).gameObject.AddComponent<WaterSource>();
            source.surfaceSize = new Vector2(4, 3);
            source.waterSurfaceRenderer = surface.GetComponent<Renderer>();
            return source;
        }

        static void Place(FireGhoul actor, Vector3 centre, Vector3 offset, float width)
        {
            actor.transform.SetPositionAndRotation(centre + offset, Quaternion.Euler(0, 180, 0));
            actor.activationArea = new Bounds(centre + Vector3.up * 2f, new Vector3(width, 8, width));
            actor.gameObject.SetActive(false);
        }
    }
}
