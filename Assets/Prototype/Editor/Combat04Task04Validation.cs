using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    public static class Combat04Task04Validation
    {
        const float Dt = 1f / 60;
        static int failures;
        static string Output => Combat04Task04.Output;
        static void Check(bool success, string message)
        {
            File.AppendAllText(Output + "/validation.txt", (success ? "PASS " : "FAIL ") + message + "\n");
            if (!success) throw new Exception(message);
        }
        static void Group(string name, Action action)
        {
            try { action(); }
            catch (Exception ex) { failures++; File.AppendAllText(Output + "/validation.txt", "GROUP FAILURE " + name + ": " + ex + "\n"); }
        }
        static CavernRescueOnboarding Arena() => (CavernRescueOnboarding)typeof(Combat04Task03Validation)
            .GetMethod("Arena", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
        static void Set(object target, string property, object value) => target.GetType().GetProperty(property).SetValue(target, value);
        static WitheredEncounter Encounter(CavernRescueOnboarding story) => story.player.GetComponent<CombatSurvival>().encounter;
        static FireGhoul Place(CavernRescueOnboarding story, FireGhoul.MeleeVariant variant, Vector3 feet)
        {
            var enemy = Encounter(story).population.First(g => g.meleeVariant == variant);
            enemy.gameObject.SetActive(true);
            enemy.Initialize();
            enemy.ResetEnemy();
            var capsule = enemy.GetComponent<CharacterController>();
            capsule.enabled = false;
            enemy.transform.SetPositionAndRotation(feet, Quaternion.Euler(0, 180, 0));
            capsule.enabled = true;
            enemy.activationArea = Encounter(story).playableArea;
            Physics.SyncTransforms();
            return enemy;
        }
        static readonly FireGhoul.MeleeVariant[] Variants = { FireGhoul.MeleeVariant.Small, FireGhoul.MeleeVariant.Standard, FireGhoul.MeleeVariant.Large };

        public static void Run()
        {
            Directory.CreateDirectory(Output);
            File.WriteAllText(Output + "/validation.txt", "Task04 scripted native collision/gameplay checks with arranged inputs; not human freehand, listening or FPS benchmarking.\n");
            failures = 0;
            Group("corrections", Corrections);
            Group("identities and silhouettes", Identities);
            Group("liquid response", Liquid);
            Group("physical shove", Shove);
            Group("attack rhythm", Attacks);
            Group("progressive freeze", Freeze);
            Group("mixed pool fairness", Mixed);
            Group("bounded remains", Remains);
            Group("weighted spatial audio", Audio);
            Group("approved Task03 regression", () => { Combat04Task03Validation.Run(); Check(true, "approved Task03 suite including native freeform ascent passes"); });
            if (File.Exists(Combat04Task03.O + "/validation.txt")) File.Copy(Combat04Task03.O + "/validation.txt", Output + "/task03-regression.txt", true);
            if (failures != 0) throw new Exception(failures + " Task04 groups failed");
        }

        static void Corrections()
        {
            var story = Arena();
            var defence = story.player.GetComponent<PlayerDefence>();
            Check(Mathf.Approximately(defence.dodgeCooldown, .88f), "cooldown 1.2 -> 0.88 seconds (26.7% reduction)");
            Check(defence.TryDodge(Vector2.left), "first dodge is available");
            for(int i=0;i<52;i++) { story.player.SimulateMovement(Vector2.zero,false,Dt); defence.Simulate(Dt); }
            Check(!defence.TryDodge(Vector2.right), "dodge cannot repeat before reduced cooldown");
            story.player.SimulateMovement(Vector2.zero,false,.025f); defence.Simulate(.025f);
            Check(defence.TryDodge(Vector2.right), "dodge reopens at reduced cooldown");
            var cues = story.player.GetComponent<MechanicCues>();
            typeof(MechanicCues).GetField("active", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(cues, "rockShove");
            foreach (var size in new[] { new Vector2(1280,720), new Vector2(1920,1080), new Vector2(800,600) })
            {
                var previous = MechanicCard.ProminentRect(size);
                var revised = cues.ActiveCardRect(size);
                Check(revised.height > previous.height * 1.15f && revised.width <= size.x - 31 && cues.shoveKeyFontSize == 42,
                    "shove uses larger prominent card and 42-point desired key font at " + size);
            }
        }

        static void Identities()
        {
            var story = Arena();
            var encounter = Encounter(story);
            Check(encounter.population.Length == 12 && encounter.maximumActive == 12, "live pool/cap unchanged at twelve");
            Check(encounter.population.Count(g => g.meleeVariant == FireGhoul.MeleeVariant.Small) == 4 &&
                encounter.population.Count(g => g.meleeVariant == FireGhoul.MeleeVariant.Standard) == 6 &&
                encounter.population.Count(g => g.meleeVariant == FireGhoul.MeleeVariant.Large) == 2, "interleaved 4 small / 6 standard / 2 large");
            float previousHeight = 0, previousWidth = 0;
            foreach (var variant in Variants)
            {
                var enemy = Place(story, variant, story.player.transform.position + Vector3.forward * 6);
                var bounds = enemy.model.GetComponentsInChildren<Renderer>().First().bounds;
                foreach (var renderer in enemy.model.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
                var capsule = enemy.GetComponent<CharacterController>();
                Check(bounds.size.y > previousHeight && bounds.size.x > previousWidth, variant + " has distinct increasing height/breadth");
                if(variant==FireGhoul.MeleeVariant.Standard)
                    File.AppendAllText(Output+"/validation.txt","BASELINE standard keeps existing capsule height "+capsule.height+" and visual height "+bounds.size.y+"; its head extends above the collision capsule.\n");
                else Check(bounds.max.y < enemy.transform.position.y + capsule.height + .2f, variant + " collision and silhouette height agree");
                Check(enemy.appearance.healthBar.position.y > bounds.max.y, variant + " compact health bar clears silhouette");
                Check(enemy.model.GetComponentsInChildren<Renderer>().Where(r => r.name.StartsWith("Glaring eyes")).All(r =>
                    r.sharedMaterial.name == "Glaring red eyes"), variant + " preserves original red-eye material");
                Check(enemy.GetComponentsInChildren<Light>().Length == 0, variant + " adds no personal lights");
                previousHeight = bounds.size.y;
                previousWidth = bounds.size.x;
                enemy.gameObject.SetActive(false);
            }
        }

        static void Liquid()
        {
            float previousPush = float.MaxValue;
            foreach (var variant in Variants)
            {
                var story = Arena();
                var enemy = Place(story, variant, story.player.transform.position + Vector3.forward * 4);
                var water = story.bending.water;
                water.ResetWater();
                water.AddControlledWater(32, enemy.transform.position + Vector3.up * .9f);
                var drops = (List<WaterStream.Droplet>)water.Droplets;
                for (int i = 0; i < drops.Count; i++) { var d = drops[i]; d.velocity = Vector3.right * 12; d.incomingVelocity = Vector3.zero; drops[i] = d; }
                enemy.Simulate(Dt);
                float push = enemy.KnockbackVelocity.x;
                Check(push > 0 && push < previousPush, variant + " liquid knockback responds to weight: " + push);
                Check(Mathf.Approximately(enemy.RemainingHealth, enemy.health - 15) && water.SelectedCount == 32, variant + " liquid damage/accounting unchanged");
                int hits = enemy.LiquidDamageCount;
                for (int i = 0; i < 10; i++) enemy.Simulate(Dt);
                Check(enemy.LiquidDamageCount == hits, variant + " no per-droplet damage stacking");
                previousPush = push;
            }
        }

        static void Shove()
        {
            float previousPush = float.MaxValue;
            foreach (var variant in Variants)
            {
                var story = Arena();
                var enemy = Place(story, variant, story.player.transform.position + Vector3.forward * 1.35f);
                var defence = story.player.GetComponent<PlayerDefence>();
                Check(defence.TryShove(), variant + " shove begins");
                defence.Simulate(.04f);
                Check(defence.ShoveContacts == 0, variant + " waits for arm contact");
                defence.Simulate(.04f);
                float push = enemy.KnockbackVelocity.magnitude;
                Check(defence.ShoveContacts == 1 && push > 0 && push < previousPush, variant + " weighted shove remains effective: " + push);
                Check(enemy.RemainingHealth == enemy.health, variant + " shove remains damage-free");
                previousPush = push;
            }
        }

        static void Attacks()
        {
            foreach (var variant in Variants)
            {
                var story = Arena();
                var enemy = Place(story, variant, story.player.transform.position + Vector3.forward * 1.35f);
                enemy.speed = 0;
                var survival = story.player.GetComponent<CombatSurvival>();
                for (int i = 0; i < 120 && !enemy.AttackAnticipating; i++) enemy.Simulate(Dt);
                Check(enemy.AttackAnticipating && enemy.AttackCount == 0, variant + " attack has a readable tell");
                int steps = 0;
                while (enemy.AttackCount == 0 && steps++ < 120) enemy.Simulate(Dt);
                Check(Mathf.Abs(steps * Dt - enemy.attackAnticipation) < .04f, variant + " attack contact follows configured anticipation");
                Check(Mathf.Approximately(survival.Health,100-enemy.attackDamage), variant + " attack deals configured damage once");
                int attacks = enemy.AttackCount;
                for (int i = 0; i < Mathf.FloorToInt(enemy.attackRecovery * .9f / Dt); i++) enemy.Simulate(Dt);
                Check(enemy.AttackCount == attacks, variant + " pronounced/configured recovery preserved");
            }
        }

        static void Freeze()
        {
            var story = Arena();
            var enemies = new List<FireGhoul>();
            for (int i = 0; i < Variants.Length; i++) enemies.Add(Place(story, Variants[i], story.player.transform.position + Vector3.forward * (3+i*3)));
            var water = story.bending.water;
            ProgressiveFreeze01Validation.Arrange(water, story.player.transform.position + new Vector3(0,.95f,1), story.player.transform.position + new Vector3(0,.95f,11));
            story.bending.ProcessPrimaryClick();
            Check(enemies.All(g => !g.Defeated), "freezing press alone does not hit enemies");
            for (int i = 0; i < 180 && water.IsHeld; i++) water.AdvanceProgressiveFreeze(true, Dt);
            Check(enemies.All(g => g.Defeated && g.FreezeHitCount == 1), "one well-placed advancing freeze decisively defeats all three identities");
            Check(Encounter(story).remains.Count == 3, "all identities leave independent remains");
            Check(water.FrozenStructures.Sum(ice => ice.Snapshot.Count) == 160, "mixed freezing preserves all water");
            foreach (var ice in water.FrozenStructures.ToArray()) water.Melt(ice);
            Check(water.Droplets.Count == 160, "mixed combat melting returns exact quantities");
        }

        static void Mixed()
        {
            var story = Frozone03Validation.SetupChamber();
            var encounter = Encounter(story);
            encounter.Initialize();
            Set(story,"PowersShared",true);
            Set(encounter,"Running",true);
            var seen = new HashSet<FireGhoul.MeleeVariant>();
            for (int i = 0; i < 15; i++)
            {
                Check(encounter.TryArrival(), "recycled mixed arrival " + i);
                var arriving = encounter.population.First(g => g.Arriving && g.gameObject.activeSelf);
                seen.Add(arriving.meleeVariant);
                arriving.gameObject.SetActive(false);
            }
            Check(seen.Count == 3, "rotating pool selection includes all variants despite rapid recycling");
            Check(encounter.offscreenSpeedMultiplier == .6f && encounter.remains.maximumCorpses == 24 && encounter.soundscape.maximumVoices == 8,
                "offscreen, corpse and audio limits unchanged");
        }

        static void Remains()
        {
            UnityEngine.Random.InitState(2404);
            var story = Arena();
            var encounter = Encounter(story);
            float previousArea = 0;
            foreach (var variant in Variants)
            {
                var enemy = Place(story,variant,story.player.transform.position+Vector3.forward*5);
                encounter.remains.Add(enemy);
                encounter.remains.Simulate(1);
                var root = encounter.remains.transform.Find("Pooled recognizable Withered remains " + (encounter.remains.Count-1));
                var renderers = root.GetComponentsInChildren<Renderer>().Where(r => r.enabled).ToArray();
                // Triangle area is invariant to the randomized rest pose/yaw; a world AABB is not.
                float area=0;
                foreach(var renderer in renderers)
                {
                    var mesh=renderer.GetComponent<MeshFilter>().sharedMesh;
                    var vertices=mesh.vertices;
                    var triangles=mesh.triangles;
                    for(int i=0;i<triangles.Length;i+=3)
                    {
                        var a=renderer.transform.TransformPoint(vertices[triangles[i]]);
                        var b=renderer.transform.TransformPoint(vertices[triangles[i+1]]);
                        var c=renderer.transform.TransformPoint(vertices[triangles[i+2]]);
                        area+=Vector3.Cross(b-a,c-a).magnitude*.5f;
                    }
                }
                Check(area > previousArea, variant + " remains retain proportionately larger geometry: " + area);
                previousArea = area;
                enemy.gameObject.SetActive(false);
            }
            for(int i=0;i<30;i++)
            {
                var enemy=Place(story,Variants[i%3],story.player.transform.position+Vector3.forward*5);
                encounter.remains.Add(enemy);
                encounter.remains.Simulate(1);
            }
            var roots=encounter.remains.GetComponentsInChildren<Transform>().Where(t=>t.name.StartsWith("Pooled recognizable")).ToArray();
            Check(encounter.remains.Count==24&&roots.Length==24&&roots.All(r=>r.GetComponentsInChildren<Renderer>().Count(x=>x.enabled)<=2),
                "mixed corpses reuse 24 slots and at most two settled material draws each");
            Check(roots.All(r=>r.GetComponentsInChildren<Collider>().Length==0&&r.GetComponentsInChildren<Rigidbody>().Length==0),"no mixed-corpse physics/ragdolls");
        }

        static void Audio()
        {
            foreach(var variant in Variants)
            {
                var story=Arena();
                var enemy=Place(story,variant,story.player.transform.position+Vector3.forward*8);
                var bank=Encounter(story).soundscape;
                bank.ResetSounds();
                enemy.appearance.PlayDamage(WitheredSoundscape.Sound.Fracture,.7f);
                var voice=bank.GetComponentsInChildren<AudioSource>().First(v=>v.clip!=null&&v.clip.name.Contains("Fracture"));
                Check(Mathf.Abs(voice.pitch-enemy.appearance.soundPitch)<.13f,variant+" damage sound uses weighted pitch "+voice.pitch);
                Check(voice.spatialBlend==1,variant+" keeps spatial damage feedback");
                if(variant!=FireGhoul.MeleeVariant.Large)continue;
                bank.ResetSounds();
                for(int i=0;i<210;i++)
                {
                    enemy.Simulate(Dt);
                    enemy.appearance.Animate(Dt);
                    bank.Simulate(Dt);
                }
                Check(bank.GetComponentsInChildren<AudioSource>().Any(v=>v.clip!=null&&v.clip.name.Contains("Stone")&&v.pitch<.85f),
                    "large native pursuit triggers lower-pitched distance-based heavy footsteps");
                int before=bank.PlayedCount;
                for(int i=0;i<100;i++)enemy.appearance.Animate(Dt);
                Check(bank.PlayedCount-before<=1,"standing animation cannot spam heavy footsteps");
            }
        }
    }
}

