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
    public static class Refinement03Validation
    {
        public const string Output = "Builds/Refinement03";
        static readonly BindingFlags Hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        static void Need(bool value, string reason) { if (!value) throw new Exception(reason); }

        [MenuItem("Aquarius/Refinement03/Validate Placement and Choices")]
        public static void Menu()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var setup = EditorSceneManager.GetSceneManagerSetup();
            try { Run(); } finally { EditorSceneManager.RestoreSceneManagerSetup(setup); }
        }

        public static void Place(CavernRescueOnboarding s, Vector3 local, Vector3 target)
        {
            var body = s.player.GetComponent<CharacterController>();
            body.enabled = false;
            s.player.transform.SetPositionAndRotation(s.tutorial.tutorialSpace.TransformPoint(local), s.tutorial.tutorialSpace.rotation);
            body.enabled = true;
            s.bending.view.transform.LookAt(target);
            Physics.SyncTransforms();
        }

        public static void RescueBeside(CavernRescueOnboarding s, float dt)
        {
            s.SkipOpening();
            Place(s, new Vector3(-.75f, 1.6f, -10.1f), s.spirit.position);
            for (int i = 0; i < 20; i++) { s.player.SimulateMovement(Vector2.zero, false, dt); s.Advance(dt); }
            Need(s.TryInteract(), "Lower shelf pickup");
            Need(!s.CanPlaceAtPond, "Distant placement accepted");
            Place(s, new Vector3(-2.3f, -1, -10.4f), s.pondRestPoint.position);
            Need(!s.CanPlaceAtPond && !s.TryInteract(), "Unreasonable elevation accepted");
            Place(s, new Vector3(-2.3f, 1.58f, -10.4f), s.pondRestPoint.position);
            for (int i = 0; i < 12; i++) { s.player.SimulateMovement(Vector2.zero, false, dt); s.Advance(dt); }
            s.bending.view.transform.LookAt(s.pondRestPoint.position);
            s.Advance(dt);
            Need(s.player.GetComponent<CharacterController>().bounds.min.y < s.pondRestPoint.parent.position.y - .5f, "Fixture climbed onto pool");
            Need(s.CanPlaceAtPond && s.InteractionPrompt.StartsWith("E - place"), "Beside-pool reach/prompt");
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            try
            {
                wall.transform.position = (s.bending.view.transform.position + s.pondRestPoint.position) * .5f;
                wall.transform.localScale = Vector3.one * .3f;
                Physics.SyncTransforms();
                Need(!s.CanPlaceAtPond && !s.TryInteract(), "Placement through wall");
            }
            finally { UnityEngine.Object.DestroyImmediate(wall); Physics.SyncTransforms(); }
            Need(s.TryInteract(), "E placement beside pool");
            for (int i = 0; i < Mathf.CeilToInt((s.rejuvenationDuration + .1f) / dt); i++) s.Advance(dt);
            Need(s.SpiritPartiallyRejuvenated && s.RescueCount == 1, "Partial rejuvenation");
        }

        public static void Run()
        {
            Directory.CreateDirectory(Output);
            var report = new StringBuilder();
            try
            {
                foreach (float dt in new[] { 1f / 30, 1f / 60, 1f / 144 })
                foreach (int response in new[] { 0, 1 })
                {
                    EditorSceneManager.OpenScene(ValleySceneBuilder.ScenePath);
                    var s = UnityEngine.Object.FindFirstObjectByType<CavernRescueOnboarding>();
                    typeof(FirstPersonMotor).GetMethod("Awake", Hidden).Invoke(s.player, null);
                    var actions = (InputActionAsset)typeof(FirstPersonMotor).GetField("actions", Hidden).GetValue(s.player);
                    try
                    {
                        s.cameraOwner.Initialize(); s.Initialize();
                        RescueBeside(s, dt);
                        for (int i = 0; i < 3; i++) { s.ProcessDialogueInput(false); s.ProcessDialogueInput(true); }
                        Need(s.AwaitingAcceptance && s.CurrentSubtitle == null && s.ControlsLocked && s.look.ExternalInputBlocked, "Choice presentation/state");
                        Need(CavernRescueOnboarding.ResponseOptions.Count == 2 && CavernRescueOnboarding.ResponseOptions[0] == "Yes, of course!" &&
                            CavernRescueOnboarding.ResponseOptions[1] == "I'm not sure... Who are you and what do you need?", "Choice wording");
                        Need(!s.ProcessChoiceInput(0, true) && s.AwaitingAcceptance, "Held arrival click confirmed");
                        s.ProcessChoiceInput(0, false, 0, false);
                        Need(!s.ProcessChoiceInput(0, true) && s.AwaitingAcceptance, "Refocus manufactured click");
                        s.ProcessChoiceInput(0, false);
                        s.ProcessChoiceInput(-120, false); Need(s.SelectedResponseIndex == 1, "Scroll down");
                        s.ProcessChoiceInput(120, false); Need(s.SelectedResponseIndex == 0, "Scroll up");
                        s.ProcessChoiceInput(0, false, 1); Need(s.SelectedResponseIndex == 1, "Arrow down");
                        s.ProcessChoiceInput(0, false, -1); Need(s.SelectedResponseIndex == 0, "Arrow up");
                        if (response == 1) s.ProcessChoiceInput(-120, false);
                        int jumps = s.player.JumpCount;
                        var at = s.player.transform.position;
                        s.player.SimulateMovement(Vector2.up, true, dt, true);
                        s.bending.ProcessGameplayInput(true, true, false, Vector2.zero, 0, dt, true);
                        Need(s.player.JumpCount == jumps && s.player.BufferedJumpRemaining == 0 &&
                            Vector3.ProjectOnPlane(s.player.transform.position - at, Vector3.up).magnitude < .001f && !s.bending.water.IsHeld && !s.TryInteract(), "Gameplay input leaked into menu");
                        Need(s.ProcessChoiceInput(0, true) && s.ChosenResponseIndex == response && s.PlayerOfferedHelp, "LMB confirmation");
                        for (int i = 0; i < 8; i++) { s.ProcessChoiceInput(0, true); s.ProcessDialogueInput(true); }
                        Need(s.ConversationLineIndex == 4, "Held confirm advanced introduction");
                        string[] introduction = {
                            "Water Spirit: I'm a water spirit. I need to reach the Spirit Fountain, atop one of the summits in the valley.",
                            "Water Spirit: I was being chased by a... Well, I'll tell you about that later.",
                            "Water Spirit: We need to get to the fountain as soon as possible.",
                            "Water Spirit: Take a little of my power."
                        };
                        foreach (string line in introduction)
                        {
                            Need(s.CurrentSubtitle == line && !s.PowersShared, "Introduction/power timing");
                            s.ProcessDialogueInput(false); s.ProcessDialogueInput(true);
                        }
                        s.player.SimulateMovement(Vector2.zero, true, dt, false, false, true);
                        Need(s.player.JumpCount == jumps && s.player.BufferedJumpRemaining == 0, "Final Space leaked to jump");
                        for (int i = 0; i < Mathf.CeilToInt(((s.powerSharing != null ? s.powerSharing.Duration : .7f) + .2f) / dt); i++) s.Advance(dt);
                        Need(s.SharedPurposeEstablished && s.PowersShared && s.CompanionActivated && !s.ControlsLocked &&
                            s.ObjectiveText == "Help the water spirit reach the Spirit Fountain.", "Response progression differed");
                        s.player.ResetPlayer(); s.Advance(dt);
                        Need(!s.PlayerOfferedHelp && !s.PowersShared && !s.CompanionActivated && s.ChosenResponseIndex == -1 && s.SelectedResponseIndex == 0 &&
                            Vector3.Distance(s.spirit.position, s.spiritHome.position) < .02f, "Reset retained choice/rescue state");
                        report.AppendLine($"PASS {1 / dt:F0}Hz response{response + 1}: ground beside pool E placement/prompt, wall/distance/elevation rejection, rejuvenation; wheel/arrows/LMB, held/refocus guards, exact introduction; identical objective/transfer/companion, jump/water/interaction blocking and reset. Poses/API input arranged, not human playtesting.");
                    }
                    finally { UnityEngine.Object.DestroyImmediate(actions); }
                }
                NarrativeStageBValidation.Run();
                Narrative02DialogueValidation.Run();
                report.AppendLine("PASS: existing StageB Space acceptance/Enter skip/companion/water introduction/reset and opening/get-up/jump guard checks at30/60/144Hz.");
                File.WriteAllText(Output + "/validation.txt", report.ToString());
            }
            catch (Exception e) { File.WriteAllText(Output + "/validation.txt", report + "FAIL: " + e); throw; }
        }
    }
}
