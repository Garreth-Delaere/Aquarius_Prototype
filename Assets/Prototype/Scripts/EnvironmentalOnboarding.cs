using UnityEngine;
using UnityEngine.InputSystem;

namespace Aquarius.Prototype
{
    // One positional tutorial presenter. Geometry, not this component, gates progress.
    [DefaultExecutionOrder(300)]
    public sealed class EnvironmentalOnboarding : MonoBehaviour
    {
        public FirstPersonMotor player;
        public StreamManipulator bending;
        public Transform tutorialSpace;
        public WaterbendingTraversal traversal;
        public WindingParkourGuidance windingParkour;
        public WaterSource puddle;
        [Header("Room boundaries (local to tutorial space)")]
        public Bounds movementRoom = new Bounds(new Vector3(0, 2, -19.5f), new Vector3(9, 7, 27));
        public Bounds waterRoom = new Bounds(new Vector3(0, 2, 0), new Vector3(15, 8, 15));
        public float sprintPromptStartZ = -25f;
        public float jumpPromptStartZ = -21f;
        public float ledgePromptStartZ = -14f;
        public float jumpClearedZ = -17.5f;
        public float ledgeClearedZ = -11.8f;
        public float freezePromptStartZ = 0.5f;
        public float outsideStartZ = 9f;
        public float outsideMinimumY = 3.3f;
        [Range(18, 36)] public int fontSize = 24;
        public float feedbackDuration = 4f;
        [Header("Optional extended cavern approach")]
        public bool expandedParkour;
        public float timingJumpPromptZ=-59;
        public float sprintJumpPromptZ=-51;
        public float ascentPromptZ=-42;
        [Header("Optional outdoor projectile practice")]
        public WaterPracticeTarget projectilePracticeTarget;
        [Min(1)] public float projectilePromptRadius = 10f;
        public bool showIceSlideHint=true;
        public bool ExternalPresentationSuppressed { get; set; }
        int initialShots;
        public bool Finished { get; private set; }
        public int ProgressResetVersion => resetVersion;
        public string CurrentPrompt { get; private set; }
        bool moved, looked, sprinted, jumped, climbed, drawn, scrolled, frozen, melted, slid;
        Vector3 lastPosition;
        Quaternion firstRotation;
        float moveDistance, initialSprint, messageUntil;
        int initialJump, initialClimb, initialDraw, initialScroll, initialFreeze, initialMelt, resetVersion = -1;
        string lastFeedback;
        PlayerLedgeClimb ledge;
        GUIStyle style;
        void Start() { if(resetVersion!=player.ResetVersion)ResetLessons(); }
        public void CompleteForTutorialSkip(){ResetLessons();Finished=true;CurrentPrompt=null;}
        public void ResetLessons()
        {
            if (player == null || bending == null) return;
            ledge = player.GetComponent<PlayerLedgeClimb>();
            lastPosition = player.transform.position; firstRotation = player.transform.rotation; moveDistance = 0;
            initialSprint = player.SprintDistance; initialJump = player.JumpCount; initialClimb = ledge != null ? ledge.ClimbCount : 0;
            initialDraw = bending.AcquisitionCount; initialScroll = bending.ScrollCount; initialFreeze = bending.FreezeCount; initialMelt = bending.MeltCount;
            resetVersion = player.ResetVersion; Finished = false;
            initialShots = bending.water.Projectiles != null ? bending.water.Projectiles.ShotsFired : 0;
            moved = looked = sprinted = jumped = climbed = drawn = scrolled = frozen = melted = slid = false;
            lastFeedback = null; messageUntil = 0;
        }
        void LateUpdate() { Evaluate(); }
        public void Evaluate()
        {
            CurrentPrompt = null;
            if (player == null || bending == null || tutorialSpace == null) return;
            if (resetVersion != player.ResetVersion) ResetLessons();
            Vector3 at = tutorialSpace.InverseTransformPoint(player.transform.position);
            if(traversal!=null){if(traversal.ExitReached)Finished=true;}else if (at.z > outsideStartZ && at.y >= outsideMinimumY) Finished = true;
            slid|=player.IsSliding&&player.HorizontalSpeed>.5f;
            if (Finished)
            {
                if (ShowWaterFeedback()) return;
                if(player.enableIceSliding&&showIceSlideHint&&!slid&&player.GroundIce!=null)CurrentPrompt="Hold Left Ctrl for steady footing and braking on ice";
                return;
            }
            moveDistance += Vector3.ProjectOnPlane(player.transform.position - lastPosition, Vector3.up).magnitude;
            lastPosition = player.transform.position;
            moved |= moveDistance > 2.5f; looked |= Quaternion.Angle(firstRotation, player.transform.rotation) > 12f ||
                (bending.view != null && Quaternion.Angle(bending.view.transform.localRotation, Quaternion.identity) > 12f);
            sprinted |= player.SprintDistance - initialSprint > 2.5f; jumped |= player.JumpCount > initialJump && at.z > jumpClearedZ;
            climbed |= ledge != null && ledge.ClimbCount > initialClimb && at.z > ledgeClearedZ;
            drawn |= bending.AcquisitionCount > initialDraw; scrolled |= bending.ScrollCount > initialScroll;
            frozen |= bending.FreezeCount > initialFreeze; melted |= bending.MeltCount > initialMelt;
            if(windingParkour!=null&&windingParkour.ContainsPlayer){CurrentPrompt=windingParkour.CurrentPrompt;return;}
            if (movementRoom.Contains(at))
            {
                // The winding cave has already taught movement. Its second room stays quiet;
                // retain the legacy course prompts only in scenes without that onboarding.
                if(windingParkour!=null)return;
                if(expandedParkour&&at.z< -30)
                {
                    if(at.y< -.35f)CurrentPrompt="Follow the low side ramp back to the takeoff rock";
                    else if(at.z>=ascentPromptZ)CurrentPrompt="Jump toward the higher rock; keep moving forward to climb";
                    else if(at.z>=sprintJumpPromptZ)CurrentPrompt="Build speed with Left Shift, then Space near the edge";
                    else if(at.z>=timingJumpPromptZ)CurrentPrompt="Keep moving and press Space near the edge to jump across";
                    else if(!moved)CurrentPrompt="WASD - follow the distant cries";
                    else if(!looked)CurrentPrompt="Mouse - look around";
                    return;
                }
                if (at.z >= ledgePromptStartZ) { if (!climbed) CurrentPrompt = "Jump toward the ledge and keep moving forward to climb"; }
                else if (at.z >= jumpPromptStartZ) { if (!jumped) CurrentPrompt = "Space - jump over the low barrier"; }
                else if (at.z >= sprintPromptStartZ) { if (!sprinted) CurrentPrompt = "Hold Left Shift - sprint along the open stretch"; }
                else if (!moved) CurrentPrompt = "WASD - move toward the opening";
                else if (!looked) CurrentPrompt = "Mouse - look around";
                return;
            }
            if (!waterRoom.Contains(at)) return;
            // A failed construction has brief feedback; never retain the old all-controls HUD.
            if (ShowWaterFeedback()) return;
            if (bending.water.BudgetFull && !bending.water.IsHeld) { CurrentPrompt = "Reuse loose water or melt an earlier ice structure"; return; }
            if (!bending.water.IsHeld && bending.AimedIce != null && !melted) { CurrentPrompt = "Click LMB - melt the ice you are aiming at"; return; }
            if (bending.water.IsHeld)
            {
                if (at.z >= freezePromptStartZ && !frozen) CurrentPrompt = "You can freeze it with LMB.";
                else if (!scrolled) CurrentPrompt = "Scroll - push / pull water along your view";
            }
            else if ((!drawn && Vector3.Distance(player.transform.position, puddle.transform.position) < 6f) || bending.AimedWater)
                CurrentPrompt = drawn ? "Hold RMB - draw or pick up water" : "Hold RMB - draw and guide water";
        }
        bool ShowWaterFeedback()
        {
            string feedback = bending.water.FreezeMessage;
            if (feedback != lastFeedback) { lastFeedback = feedback; messageUntil = Time.unscaledTime + feedbackDuration; }
            if (string.IsNullOrEmpty(feedback) || Time.unscaledTime >= messageUntil) return false;
            CurrentPrompt = feedback; return true;
        }
        void OnGUI()
        {
            if(ExternalPresentationSuppressed)return;
            var cues=player!=null?player.GetComponent<MechanicCues>():null;
            if(cues!=null&&Cursor.lockState==CursorLockMode.Locked&&CurrentPrompt!=null&&
                (CurrentPrompt.Contains("WASD")||CurrentPrompt.Contains("Shift")))return;
            if (style == null) style = new GUIStyle(GUI.skin.label) { wordWrap = true, alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.white } };
            style.fontSize = fontSize;
            bool help = cues==null&&Keyboard.current != null && Keyboard.current.hKey.isPressed;
            string text = help ? "R - return to tutorial start\nBackspace - clear water / ice for a fresh attempt\nEsc - release cursor\nClick - capture cursor" :
                Cursor.lockState != CursorLockMode.Locked ? "Click to resume | H — controls" : CurrentPrompt;
            if (string.IsNullOrEmpty(text)) return;
            float width = Mathf.Min(700, Screen.width - 48);
            float height = style.CalcHeight(new GUIContent(text), width);
            Rect box = new Rect((Screen.width - width) * 0.5f - 12, Screen.height * 0.78f, width + 24, height + 20);
            GUI.Box(box, GUIContent.none);
            GUI.Label(new Rect(box.x + 12, box.y + 10, width, height), text, style);
        }
    }
}
