using UnityEngine;
using UnityEngine.InputSystem;

namespace Aquarius.Prototype
{
    [DefaultExecutionOrder(100)]
    public sealed class CombatLabSession : MonoBehaviour
    {
        [SerializeField] WitheredEncounter encounter;
        [SerializeField] Transform singleEntrance, crowdEntrance;
        [SerializeField, Min(.5f)] float replacementDelay = 3f;

        sealed class Arena
        {
            public readonly FireGhoul[] actors;
            readonly Pose[] spawnPoses;
            float delay;

            public Arena(FireGhoul[] actors)
            {
                this.actors = actors;
                spawnPoses = new Pose[actors.Length];
                for (int i = 0; i < actors.Length; i++)
                    spawnPoses[i] = new Pose(actors[i].transform.position, actors[i].transform.rotation);
            }

            public void Advance(float dt, float replacementDelay)
            {
                foreach (var actor in actors)
                    if (actor.gameObject.activeSelf && !actor.Defeated) return;
                delay += dt;
                if (delay < replacementDelay) return;
                Spawn();
            }

            public void Spawn()
            {
                delay = 0;
                for (int i = 0; i < actors.Length; i++)
                {
                    var actor = actors[i];
                    var pose = spawnPoses[i];
                    actor.gameObject.SetActive(true);
                    actor.PlaceWaiting(pose.position, pose.rotation);
                }
            }
        }

        public void Configure(WitheredEncounter owner, Transform single, Transform crowd)
        {
            encounter = owner;
            singleEntrance = single;
            crowdEntrance = crowd;
        }

        FirstPersonMotor player;
        StreamManipulator bending;
        Arena singleArena, crowdArena;
        int resetVersion, revivalCount;

        void Start()
        {
            player = encounter.story.player;
            bending = encounter.story.bending;
            resetVersion = player.ResetVersion;
            revivalCount = encounter.survival.RevivalCount;
            var population = encounter.population;
            singleArena = new Arena(new[] { population[0] });
            crowdArena = new Arena(new[] { population[1], population[2], population[3] });
            singleArena.Spawn();
            crowdArena.Spawn();
        }

        void Update()
        {
            var survival = encounter.survival;
            if (survival.IsDead) return;
            if (resetVersion != player.ResetVersion || revivalCount != survival.RevivalCount)
            {
                resetVersion = player.ResetVersion;
                revivalCount = survival.RevivalCount;
                ResetWater();
                singleArena.Spawn();
                crowdArena.Spawn();
            }

            singleArena.Advance(Time.deltaTime, replacementDelay);
            crowdArena.Advance(Time.deltaTime, replacementDelay);

            if (!Application.isFocused || Cursor.lockState != CursorLockMode.Locked || Keyboard.current == null) return;
            if (Keyboard.current.f1Key.wasPressedThisFrame) Travel(singleEntrance);
            else if (Keyboard.current.f2Key.wasPressedThisFrame) Travel(crowdEntrance);
            else if (Keyboard.current.f3Key.wasPressedThisFrame) Travel(survival.revivalPoint);
        }

        void Travel(Transform entrance)
        {
            ResetWater();
            player.ReviveAt(entrance);
        }

        void ResetWater()
        {
            bending.StopGuided();
            bending.water.ResetWater();
            bending.ResetSourceDraws();
            bending.ResetHeldWaterOffset();
        }

        void OnGUI()
        {
            GUI.Box(new Rect(22, 24, 386, 58), "Combat Lab");
            GUI.Label(new Rect(38, 50, 365, 25), "F1  Single    F2  Crowd    F3  Prep    R  Reset session");
        }
    }
}
