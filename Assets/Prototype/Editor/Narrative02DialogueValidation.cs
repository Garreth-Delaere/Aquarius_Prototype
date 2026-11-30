using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aquarius.Prototype.Editor
{
    public static class Narrative02DialogueValidation
    {
        public const string Output = "Builds/Narrative02DialoguePreview";
        static void Need(bool value, string reason) { if (!value) throw new Exception(reason); }

        [MenuItem("Aquarius/Narrative 02/Validate Manual Opening Dialogue")]
        public static void FromMenu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var setup = EditorSceneManager.GetSceneManagerSetup();
            try { Run(); } finally { EditorSceneManager.RestoreSceneManagerSetup(setup); }
        }

        public static void Run()
        {
            Directory.CreateDirectory(Output);
            var report = new StringBuilder();
            InputActionAsset actions = null;
            try
            {
                foreach (float dt in new[] { 1f / 30, 1f / 60, 1f / 144 })
                {
                    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
                    var story = UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();
                    var motor = story.player;
                    const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
                    typeof(FirstPersonMotor).GetMethod("Awake", flags).Invoke(motor, null);
                    actions = (InputActionAsset)typeof(FirstPersonMotor).GetField("actions", flags).GetValue(motor);
                    story.cameraOwner.Initialize();
                    Need(story.Initialize(), "Story references");
                    story.Advance(dt);
                    Need(story.OpeningLineIndex == 0 && story.BlackOpacity > .99f, "Black opening");
                    story.ProcessDialogueInput(true); // key already held on load must not advance
                    Need(story.OpeningLineIndex == 0, "Held Space on load advanced");
                    for (int beat = 0; beat < 5; beat++)
                    {
                        for (int i = 0; i < Mathf.CeilToInt(12 / dt); i++) story.Advance(dt);
                        Need(story.OpeningLineIndex == beat && story.ControlsLocked, "Timed dialogue advancement");
                        var at = motor.transform.position;
                        int jumps = motor.JumpCount;
                        motor.SimulateMovement(Vector2.up, true, dt, true);
                        Need(Vector3.ProjectOnPlane(motor.transform.position - at, Vector3.up).magnitude < .001f && motor.JumpCount == jumps, "Opening movement leaked");
                        story.bending.ProcessGameplayInput(true, true, false, Vector2.zero, 0, dt, true, true);
                        Need(!story.bending.water.IsHeld, "Opening water input leaked");
                        story.ProcessDialogueInput(false);
                        story.ProcessDialogueInput(true);
                        Need(story.OpeningLineIndex == beat + 1, "One press did not advance exactly one beat");
                        for (int i = 0; i < 30; i++) story.ProcessDialogueInput(true);
                        Need(story.OpeningLineIndex == beat + 1, "Held input skipped multiple beats");
                        if (beat == 1) Need(story.CurrentSubtitle == "Player: Wait, where am I?", "Opening question changed");
                        if (beat == 2) Need(story.CurrentSubtitle.Contains("Please!") && story.ScheduledCryCount == 2, "Interruption cry missing");
                        if (beat == 3) Need(story.CurrentSubtitle == "Player: I have to see what's going on.", "Final opening line changed");
                    }
                    Need(story.ControlsLocked, "Final acknowledgement restored input before get-up");
                    for (int i = 0; i < Mathf.CeilToInt((story.GetUpDuration + .1f) / dt); i++) story.Advance(dt);
                    Need(story.AwakeningCompleted && !motor.ExternalInputBlocked && !story.look.ExternalInputBlocked && (story.bending.ExternalInputBlocked==(story.education!=null&&!story.education.WaterbendingAvailable)) && story.BlackOpacity == 0 && story.cameraOwner.NarrativeCameraOffset == Vector3.zero, "Get-up did not restore controls");
                    Need(!story.TryContinueOpening() && story.ScheduledCryCount == 2, "Dialogue repeats after completion");
                    int beforeJump=motor.JumpCount;
                    for(int i=0;i<5;i++)motor.SimulateMovement(Vector2.zero,true,dt,false,false,true);
                    Need(motor.JumpCount==beforeJump&&motor.BufferedJumpRemaining==0,"Final Space leaked into jump/buffer");
                    motor.SimulateMovement(Vector2.zero,false,dt,false,false,false);
                    motor.SimulateMovement(Vector2.zero,true,dt,false,false,true);
                    Need(motor.JumpCount==beforeJump+1,"Fresh Space after release did not jump");
                    story.RestartRescue(true);
                    story.ProcessDialogueInput(false);
                    story.ProcessDialogueInput(false, false);
                    story.ProcessDialogueInput(true, true);
                    Need(story.OpeningLineIndex == 0, "Refocus manufactured a continuation");
                    story.ProcessDialogueInput(false); story.ProcessDialogueInput(true);
                    Need(story.OpeningLineIndex == 1, "Deliberate input after refocus lost");
                    story.SkipOpening();
                    Need(!story.ControlsLocked && story.AwakeningCompleted, "Development skip failed");
                    motor.ResetPlayer(); story.Advance(dt);
                    Need(story.AwakeningCompleted && !story.ControlsLocked, "Default R replay changed");
                    story.replayOpeningOnReset = true; motor.ResetPlayer(); story.Advance(dt);
                    Need(story.ControlsLocked && story.OpeningLineIndex == 0, "Optional opening replay failed");
                    typeof(CavernRescueOnboarding).GetMethod("OnDisable", flags).Invoke(story, null);
                    Need(!motor.ExternalInputBlocked && !story.bending.ExternalInputBlocked, "Disable stranded control");
                    report.AppendLine($"PASS {1 / dt:F0}Hz: five Space beats and final-press jump/buffer isolation, 12-second waits, held/load/refocus edge guards, interruption/two cries, input lock, final get-up, control restoration, skip/reset/replay/disable. Arranged API input, not human playtesting.");
                    UnityEngine.Object.DestroyImmediate(actions); actions = null;
                }
                report.AppendLine("Stage A dialogue slice only; scene geometry, spawn and parkour are unchanged. Full rescue, core and native route results are separate reports.");
                File.WriteAllText(Output + "/validation.txt", report.ToString());
            }
            catch (Exception e) { File.WriteAllText(Output + "/validation.txt", report + "FAIL: " + e); throw; }
            finally { if (actions != null) UnityEngine.Object.DestroyImmediate(actions); }
        }
    }
}
