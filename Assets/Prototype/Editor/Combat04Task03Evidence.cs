using System.IO;
using System.Reflection;
using UnityEngine;

namespace Aquarius.Prototype.Editor
{
    // Arranged camera/gameplay fixtures, not a recording of human input.
    public static class Combat04Task03Evidence
    {
        public static void Capture()
        {
            string output = Combat04Task03.O;
            Directory.CreateDirectory(output);
            var story = Frozone03Validation.SetupChamber();
            var encounter = story.player.GetComponent<CombatSurvival>().encounter;
            encounter.Initialize();
            var camera = new GameObject("Temporary evidence camera").AddComponent<Camera>();
            camera.fieldOfView = 70;
            camera.farClipPlane = 350;
            var rock = story.player.GetComponent<PlayerDefence>().tutorialRock;
            var frame = story.tutorial.tutorialSpace;
            camera.transform.position = frame.TransformPoint(new Vector3(0, 3.35f, -39.5f));
            camera.transform.LookAt(rock.transform.position);
            Narrative01Evidence.Capture(camera, output + "/rock-before.png");
            rock.Simulate(0);
            rock.ReceiveShove(7.5f);
            for (int i = 0; i < 180; i++) rock.Simulate(1f / 60);
            rock.transform.position = rock.At(rock.Travel); // Publish the editor-only Rigidbody pose for rendering.
            Physics.SyncTransforms();
            Narrative01Evidence.Capture(camera, output + "/rock-cleared.png");

            var enemy = encounter.population[0];
            enemy.gameObject.SetActive(true);
            enemy.Initialize();
            var cc = enemy.GetComponent<CharacterController>();
            cc.enabled = false;
            enemy.transform.SetPositionAndRotation(new Vector3(24, .15f, -18), Quaternion.Euler(0, 180, 0));
            cc.enabled = true;
            encounter.atmosphere.Apply(1);
            camera.transform.position = enemy.transform.position + new Vector3(0, 1.65f, -5);
            camera.transform.LookAt(enemy.transform.position + Vector3.up);
            story.bending.view.transform.SetPositionAndRotation(camera.transform.position, camera.transform.rotation);
            enemy.appearance.Animate(.01f);
            typeof(FireGhoul).GetProperty("RemainingHealth").SetValue(enemy, 65f);
            enemy.appearance.Animate(.025f);
            Narrative01Evidence.Capture(camera, output + "/night-health-feedback.png");
            for (int i = 0; i < 4; i++)
            {
                cc.enabled = false;
                enemy.transform.position = new Vector3(24 + (i % 2) * 2, .15f, -18 + (i / 2) * 2);
                cc.enabled = true;
                encounter.remains.Add(enemy);
                encounter.remains.Simulate(1);
            }
            enemy.gameObject.SetActive(false);
            camera.transform.position = new Vector3(24, 5, -23);
            camera.transform.LookAt(new Vector3(25, .15f, -17));
            Narrative01Evidence.Capture(camera, output + "/settled-remains.png");
            File.WriteAllText(output + "/evidence-notes.txt", "Arranged camera fixtures. Rock is moved using its actual shove/inertia; corpse slots use the actual settling/mesh-combination system. Not human gameplay or FPS measurements.\n");
            Object.DestroyImmediate(camera.gameObject);
        }
    }
}



