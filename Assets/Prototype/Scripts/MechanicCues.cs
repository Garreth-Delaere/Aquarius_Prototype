using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aquarius.Prototype
{
    public static class MechanicCard
    {
        static GUIStyle keyStyle, textStyle;
        static void Styles()
        {
            if (keyStyle != null) return;
            keyStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, wordWrap = false, padding = new RectOffset() };
            textStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, wordWrap = true, padding = new RectOffset() };
        }
        public static Rect ProminentRect(Vector2 screen)
        {
            float scale = Mathf.Clamp(screen.y / 900f, .7f, 1.3f), width = Mathf.Min(640 * scale, screen.x - 32);
            return new Rect((screen.x - width) * .5f, screen.y * .26f, width, 80 * scale);
        }
        public static int FitKeyFont(string key, float width, int desired)
        {
            Styles(); int font = desired; keyStyle.fontSize = font;
            while (font > 10 && keyStyle.CalcSize(new GUIContent(key)).x > width) keyStyle.fontSize = --font;
            return font;
        }
        public static void Draw(string key, string instruction, float age, int keyFontSize = 30)
        {
            float enter = Mathf.SmoothStep(0, 1, Mathf.Clamp01(age / .2f));
            var box = ProminentRect(new Vector2(Screen.width, Screen.height)); box.y += (1 - enter) * 18;
            DrawAt(box, key, instruction, keyFontSize, enter);
        }
        public static void DrawAt(Rect box, string key, string instruction, int desiredFont, float opacity = 1, float keyAreaFraction = 0)
        {
            Styles(); float scale = Mathf.Clamp(Screen.height / 900f, .7f, 1.3f);
            float compact = Mathf.InverseLerp(95 * scale, 26 * scale, box.height), padding = Mathf.Lerp(12 * scale, 5, compact);
            float keyWidth = Mathf.Min(Mathf.Lerp(key.Length > 6 ? 176 * scale : 116 * scale, 78 * scale, compact), box.width * .4f);
            if(keyAreaFraction>0)keyWidth=box.width*Mathf.Clamp(keyAreaFraction,.25f,.5f);
            keyStyle.fontSize = FitKeyFont(key, keyWidth - padding * 2, Mathf.RoundToInt(Mathf.Lerp(desiredFont * scale, 14 * scale, compact)));
            textStyle.fontSize = Mathf.RoundToInt(Mathf.Lerp(desiredFont * .7f * scale, 14 * scale, compact));
            var old = GUI.color; GUI.color = new Color(.025f, .055f, .075f, .9f * opacity); GUI.DrawTexture(box, Texture2D.whiteTexture);
            var keyBox = new Rect(box.x + padding, box.y + padding, keyWidth, Mathf.Max(12, box.height - padding * 2));
            GUI.color = new Color(.01f, .025f, .035f, .75f * opacity); GUI.DrawTexture(keyBox, Texture2D.whiteTexture);
            GUI.color = new Color(.35f, .88f, 1, opacity); GUI.Label(keyBox, key, keyStyle);
            GUI.color = new Color(1, 1, 1, opacity); GUI.Label(new Rect(keyBox.xMax + padding, box.y + padding, box.width - keyWidth - padding * 4, box.height - padding * 2), instruction, textStyle);
            GUI.color = old;
        }
    }

    // Presentation only; existing lesson observers own input and progression.
    [DefaultExecutionOrder(400)]
    public sealed class MechanicCues : MonoBehaviour
    {
        [System.Serializable] public sealed class LearnedControl
        {
            public string key, description;
            public LearnedControl(string key, string description) { this.key = key; this.description = description; }
        }
        public CavernRescueOnboarding story;
        [Tooltip("Maximum initial gourd-card display time. Other contextual cards wait for success or a context change.")]
        [Range(3, 10)] public float duration = 6;
        [Range(24, 44)] public int keyFontSize = 30;
        // Historical editor utilities reference these fields; shove now uses the normal card settings.
        [HideInInspector] public int shoveKeyFontSize = 30;
        [HideInInspector] public float shoveCardScale = 1;
        [Range(32,56)] public int dodgeKeyFontSize = 42;
        [Range(1,1.8f)] public float dodgeCardScale = 1.4f;
        [Range(.2f, 2)] public float minimumReadTime = .65f;
        [Range(.15f, 1)] public float transitionDuration = .4f;
        [Range(12, 20)] public int referenceFontSize = 15;
        [Range(23, 36)] public float referenceRowHeight = 27;
        public IReadOnlyList<LearnedControl> LearnedControls => learned;
        public bool IsTransitioning => transitioning;
        public float TransitionProgress => transitioning ? Mathf.Clamp01(transitionAge / Mathf.Max(.1f, transitionDuration)) : 0;
        public bool ShowingCard => Available && active != null && (!active.StartsWith("gourd") || age < duration || transitioning);
        public string ActiveControl => active;
        bool ReferenceAvailable => story != null && !story.ControlsLocked;
        bool Available => ReferenceAvailable && Cursor.lockState == CursorLockMode.Locked;
        readonly List<LearnedControl> learned = new List<LearnedControl>();
        readonly HashSet<string> shown = new HashSet<string>(), completed = new HashSet<string>();
        string active, key, text; float age, transitionAge; int reset = -1, storedBaseline, lowestStored; bool transitioning, acquiredGourd, observedSuccess;
        GUIStyle rowKey, rowText;
        public bool ControlsOpen {get;private set;}
        public bool DefencesLearned {get;private set;}
        float helpHint=6;
        public void ToggleControls(){ControlsOpen=!ControlsOpen;}
        void Update(){if(ReferenceAvailable&&Keyboard.current!=null&&Keyboard.current.hKey.wasPressedThisFrame&&Application.isFocused)ToggleControls();}
        public void CompleteForTutorialSkip(){
            reset=story.player.ResetVersion;active=null;transitioning=false;age=transitionAge=0;acquiredGourd=true;
            foreach(string id in new[]{"rockShove","jump","sprint","pickup","place","draw","sculpt","momentum","precision","distance","freeze","melt","gourdPickup","gourdDraw","gourdRefill"}){if(id.StartsWith("gourd")&&story.bending.portableWater!=null&&story.bending.portableWater.bankedForNow)continue;shown.Add(id);completed.Add(id);Learn(id);}
            Add("LEFT CTRL",CtrlDescription);helpHint=8;
        }
        public bool HasShownControl(string control) => shown.Contains(control);
        void LateUpdate() { Simulate(Time.unscaledDeltaTime); }
        public void Simulate(float dt)
        {
            if (story == null || story.player == null) return;
            if (reset != story.player.ResetVersion)
            {
                reset = story.player.ResetVersion; learned.Clear(); shown.Clear(); completed.Clear();
                ControlsOpen=false;DefencesLearned=false;helpHint=6;active = null; transitioning = acquiredGourd = observedSuccess = false; age = transitionAge = 0;
            }
            helpHint=Mathf.Max(0,helpHint-dt);
            // Optional movement is recorded only after discovery, never offered as a lesson.
            if(!DefencesLearned&&story.player.GetComponent<PlayerDefence>()?.DodgeCount>0){DefencesLearned=true;Add("SHIFT + A/S/D + SPACE","Sidestep / backstep");}
            if(story.player.IsCrouched)Add("LEFT CTRL",CtrlDescription);
            var storage = story.bending.portableWater;
            if (storage != null && !storage.bankedForNow && storage.GourdAcquired && !acquiredGourd) { acquiredGourd = true; lowestStored = storedBaseline = storage.StoredQuantity; }
            if(storage!=null&&storage.bankedForNow){acquiredGourd=false;for(int i=learned.Count-1;i>=0;i--)if(learned[i].key=="Q")learned.RemoveAt(i);if(active!=null&&active.StartsWith("gourd")){active=null;transitioning=false;}}
            if (active == "gourdDraw" && storage != null) lowestStored = Mathf.Min(lowestStored, storage.StoredQuantity);
            if (story.ControlsLocked) return;
            age += Mathf.Max(0, dt);
            if (transitioning)
            {
                transitionAge += Mathf.Max(0, dt);
                if (TransitionProgress >= 1) { Learn(active); completed.Add(active); active = null; transitioning = false; }
                return;
            }
            if (active != null && (observedSuccess |= Successful(active)))
            {
                if (age >= minimumReadTime) { transitioning = true; transitionAge = 0; }
                return; // Finish the visible success even if its underlying lesson has advanced.
            }
            var encounter=story.player.GetComponent<CombatSurvival>()?.encounter;
            if(TargetControls&&encounter!=null&&encounter.HasBegun&&encounter.ActiveCount>0&&!completed.Contains("targetCombat")){Offer("targetCombat","HOLD RMB","Guide moving water towards an orange Withered.");return;}
            var rock=story.player.GetComponent<PlayerDefence>()?.tutorialRock;
            if(rock!=null&&rock.CanIntroduce){Offer("rockShove",ShoveKey,"Shove the loose rock aside.");return;}
            if (story.CanPickUp) { Offer("pickup", "E", "Pick up the weakened creature."); return; }
            if (story.CanPlaceAtPond) { Offer("place", "E", "Place the creature in the glowing pool."); return; }
            if (story.gourdPickup != null && story.gourdPickup.CanPickUp) { Offer("gourdPickup", "E", "Pick up water gourd."); return; }
            var parkour = story.tutorial != null ? story.tutorial.windingParkour : null;
            if (parkour != null && parkour.ContainsPlayer)
            {
                string prompt = parkour.CurrentPrompt ?? "";
                if (prompt.Contains("WASD")) { Offer("jump", "WASD + SPACE", "Move and jump onto the next rock."); return; }
                if (prompt.Contains("Shift")) { Offer("sprint", "LEFT SHIFT", "Sprint while walking."); return; }
            }
            var e = story.education;
            if (e != null && e.OwnsPresentation)
            {
                // Fast play can satisfy the next lesson while the preceding card is moving.
                // Queue those observed successes rather than silently losing their reference entries.
                if (e.Acquired && !completed.Contains("draw")) { Offer("draw", story.bending.DrawControl, TargetControls?"Hold RMB to grasp and guide water. Release to let go.":"Draw and guide water."); return; }
                if (e.Sculpted && !completed.Contains("sculpt")) { Offer("sculpt", "MOUSE", "Move to stretch and curve your water."); return; }
                if(e.MomentumIntroduced&&!completed.Contains("momentum")){Offer("momentum","MOUSE","Sweep water into the loose objects. Faster gestures hit harder.");return;}
                if (e.DistanceAdjusted && !completed.Contains("distance")) { Offer("distance", DepthKey, DepthInstruction); return; }
                if(e.CurrentLesson==WaterbendingEducation.Lesson.Distance&&!e.DistanceAdjusted){Offer("distance",DepthKey,DepthInstruction);return;}
                if (e.Constructed && !completed.Contains("freeze")) { Offer("freeze", FreezeKey, "Freeze your water."); return; }
                if (e.ManuallyMelted && !completed.Contains("melt")) { Offer("melt", FreezeKey, "Aim at ice to melt it."); return; }
                switch (e.CurrentLesson)
                {
                    case WaterbendingEducation.Lesson.Draw: Offer("draw", story.bending.DrawControl, TargetControls?"Hold RMB to grasp and guide water. Release to let go.":"Draw and guide water."); return;
                    case WaterbendingEducation.Lesson.Sculpt: Offer("sculpt", "MOUSE", "Move to stretch and curve your water."); return;
                    case WaterbendingEducation.Lesson.MomentumPractice: Offer("momentum","MOUSE","Sweep water into the loose objects. Faster gestures hit harder.");return;
                    case WaterbendingEducation.Lesson.Distance: Offer("distance", DepthKey, DepthInstruction); return;
                    case WaterbendingEducation.Lesson.Freeze: Offer("freeze", FreezeKey, "Freeze your water."); return;
                    case WaterbendingEducation.Lesson.Melt: Offer("melt", FreezeKey, "Aim at ice to melt it."); return;
                }
            }
            if(e!=null&&e.Constructed&&e.Sculpted&&story.bending.water.IsHeld&&!completed.Contains("precision")&&!TargetControls&&story.look.allowBendingCameraLock&&story.look.enableBendingFocus&&
                (story.tutorial?.traversal==null||!story.tutorial.traversal.ExitReached)){
                Offer("precision","HOLD CTRL","Lock your view while bending to shape water precisely.");return;
            }
            if (acquiredGourd && !completed.Contains("gourdDraw")) { Offer("gourdDraw", "HOLD Q", "Draw water from your gourd."); return; }
            if (acquiredGourd && !completed.Contains("gourdRefill")) { Offer("gourdRefill", "HOLD E", "Refill the gourd or return held water."); return; }
            active = null;
        }
        void Offer(string id, string label, string description)
        {
            if (completed.Contains(id)) { active = null; return; }
            if (active == id) return;
            active = id; key = label; text = description; age = 0; observedSuccess = false; shown.Add(id);
        }
        bool Successful(string id)
        {
            var e = story.education;
            switch (id)
            {
                case "rockShove": return story.player.GetComponent<PlayerDefence>()?.tutorialRock!=null&&story.player.GetComponent<PlayerDefence>().tutorialRock.Cleared;
                case "targetCombat": return age>=8;
                case "shove": return story.player.GetComponent<PlayerDefence>()!=null&&story.player.GetComponent<PlayerDefence>().ShoveCount>0;
                case "dodge": return story.player.GetComponent<PlayerDefence>()!=null&&story.player.GetComponent<PlayerDefence>().DodgeCount>0;
                case "jump": return story.player.JumpCount > 0;
                case "sprint": return story.player.SprintDistance >= .5f;
                case "pickup": return story.Phase == CavernRescueOnboarding.RescuePhase.CarryingSpirit || story.Phase == CavernRescueOnboarding.RescuePhase.Rejuvenating || story.Phase == CavernRescueOnboarding.RescuePhase.Rescued;
                case "place": return story.Phase == CavernRescueOnboarding.RescuePhase.Rejuvenating || story.Phase == CavernRescueOnboarding.RescuePhase.Rescued;
                case "gourdPickup": return story.bending.portableWater.GourdAcquired;
                case "draw": return e != null && e.Acquired;
                case "sculpt": return e != null && e.Sculpted;
                case "momentum":return e!=null&&e.MomentumIntroduced;
                case "precision":return story.look.CameraLocked||age>=6;
                case "distance": return e != null && e.DistanceAdjusted;
                case "freeze": return e != null && e.Constructed;
                case "melt": return e != null && e.ManuallyMelted;
                case "gourdDraw": return story.bending.portableWater.StoredQuantity < storedBaseline;
                case "gourdRefill": return story.bending.portableWater.StoredQuantity > storedBaseline;
                default: return false;
            }
        }
        string DepthKey=>"SCROLL";
        string DepthInstruction=>"Push water farther away, then bring it closer.";
        bool TargetControls=>story!=null&&story.bending!=null&&story.bending.TargetControlActive;
        string FreezeKey=>story.bending.FreezeControl;
        string ShoveKey=>"E";
        string CtrlDescription=>story!=null&&story.look!=null&&story.look.enableBendingFocus&&story.look.allowBendingCameraLock&&!TargetControls?"Crouch / bending lock":"Crouch";
        void Add(string binding, string description)
        {
            var existing = learned.Find(x => x.key == binding);
            if (existing == null) {if(learned.Count==0)helpHint=7;learned.Add(new LearnedControl(binding, description));} else existing.description = description;
        }
        void Learn(string id)
        {
            switch (id)
            {
                case "targetCombat":Add("RMB","Hold to guide water at orange Withered");Add("MOUSE","Guide water horizontally / vertically");break;
                case "rockShove": Add(ShoveKey,"Shove objects");break;
                case "jump": Add("WASD", "Move"); Add("SPACE", "Jump"); break;
                case "sprint": Add("LEFT SHIFT", "Sprint"); break;
                case "pickup": case "place": case "gourdPickup": Add("E", TargetControls?"Interact / shove":"Interact"); break;
                case "draw": Add("RMB", TargetControls?"Hold to grasp / guide; release to let go":"Guide water");break;
                case "precision": Add("LEFT CTRL",CtrlDescription);break;
                case "momentum":Add("MOUSE","Shape / sweep water");break;
                case "sculpt": Add("MOUSE", "Shape / sweep water"); break;
                case "distance": Add("SCROLL", "Push / pull water"); break;
                case "freeze": Add(FreezeKey, "Freeze water"); break;
                case "melt": Add(FreezeKey, "Freeze / melt ice"); break;
                case "gourdDraw": Add("Q", "Draw stored water"); storedBaseline = lowestStored; break;
                case "gourdRefill": Add("E", "Interact / refill"); break;
            }
        }
        public Rect ReferenceRect(int index)
        {
            float scale = Mathf.Clamp(Screen.height / 900f, .7f, 1.2f); var objective = story.ObjectiveRect;
            return new Rect(objective.x + 4, objective.yMax + 8 + index * (referenceRowHeight * scale + 3), Mathf.Min(258 * scale, Screen.width - 32), referenceRowHeight * scale);
        }
        string ReferenceKey(string id)
        {
            switch (id)
            {
                case "rockShove": return ShoveKey; case "dodge": return "SHIFT + A/S/D + SPACE";case "jump": return "WASD"; case "sprint": return "LEFT SHIFT";
                case "draw": return "RMB";case "precision":return "LEFT CTRL";case "momentum":return "MOUSE"; case "sculpt": return "MOUSE"; case "distance": return DepthKey;
                case "freeze": case "melt": return FreezeKey; case "gourdDraw": return "Q";
                default: return "E";
            }
        }
        public Rect ActiveCardRect(Vector2 screen)
        {
            var box=MechanicCard.ProminentRect(screen);
            if(active=="dodge")
            {
                box.width=Mathf.Min(screen.x-32,box.width*dodgeCardScale);
                box.height=Mathf.Max(box.height*dodgeCardScale,140*Mathf.Clamp(screen.y/900f,.7f,1.3f));
                box.x=(screen.x-box.width)*.5f;
            }
            return box;
        }
        public string ActiveCardKey => active=="dodge" ? "SHIFT + A/S/D\n+ SPACE" : key;
        public int ActiveCardFontSize => active=="dodge" ? dodgeKeyFontSize : keyFontSize;
        void OnGUI()
        {
            if (!ReferenceAvailable) return;
            int depth = GUI.depth; GUI.depth = -99;
            if (rowText == null)
            {
                rowText = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleLeft, padding = new RectOffset(), wordWrap = false };
                rowKey = new GUIStyle(rowText) { fontStyle = FontStyle.Bold };
            }
            float scale = Mathf.Clamp(Screen.height / 900f, .7f, 1.2f);
            rowText.fontSize = rowKey.fontSize = Mathf.RoundToInt(referenceFontSize * Mathf.Min(1, scale)); var old = GUI.color;
            if(ControlsOpen) for (int i = 0; i < learned.Count; i++)
            {
                var box = ReferenceRect(i); GUI.color = new Color(.02f, .04f, .055f, .72f); GUI.DrawTexture(box, Texture2D.whiteTexture);
                var keyBox = new Rect(box.x + 8, box.y, 92 * scale, box.height); rowKey.fontSize = rowText.fontSize;
                while (rowKey.fontSize > 10 && rowKey.CalcSize(new GUIContent(learned[i].key)).x > keyBox.width - 5) rowKey.fontSize--;
                GUI.color = new Color(.4f, .85f, .94f); GUI.Label(keyBox, learned[i].key, rowKey);
                GUI.color = new Color(.82f, .87f, .90f); GUI.Label(new Rect(keyBox.xMax + 5, box.y, box.xMax - keyBox.xMax - 13, box.height), learned[i].description, rowText);
            }
            if(ControlsOpen){var box=ReferenceRect(learned.Count);GUI.color=Color.white;GUI.Label(new Rect(box.x,box.y,420,box.height),"H Close  |  R Restart  |  Backspace Clear water  |  Esc Cursor",rowText);}
            else if(helpHint>0&&learned.Count>0){GUI.color=Color.white;var box=story.ObjectiveRect;GUI.Label(new Rect(box.x,box.yMax+8,300,26),"H — Review learned controls",rowText);}
            GUI.color = old;
            if (ShowingCard)
            {
                if (transitioning)
                {
                    float t = Mathf.SmoothStep(0, 1, TransitionProgress);
                    string binding = ReferenceKey(active);
                    int existing = learned.FindIndex(x => x.key == binding);
                    Rect a = ActiveCardRect(new Vector2(Screen.width, Screen.height)), b = a;
                    var box = new Rect(Mathf.Lerp(a.x, b.x, t), Mathf.Lerp(a.y, b.y, t), Mathf.Lerp(a.width, b.width, t), Mathf.Lerp(a.height, b.height, t));
                    MechanicCard.DrawAt(box, ActiveCardKey, text, ActiveCardFontSize, 1 - t, active=="dodge"?.4f:0);
                }
                else if(active=="dodge")
                {
                    var box=ActiveCardRect(new Vector2(Screen.width,Screen.height));
                    box.y+=(1-Mathf.SmoothStep(0,1,Mathf.Clamp01(age/.2f)))*18;
                    MechanicCard.DrawAt(box,ActiveCardKey,text,ActiveCardFontSize,1,.4f);
                }
                else MechanicCard.Draw(key, text, age, keyFontSize);
            }
            GUI.depth = depth;
        }
    }
}
