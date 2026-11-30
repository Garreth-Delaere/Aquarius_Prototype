# Aquarius — Incremental Refinement Queue 01

## Development workflow

Ice Construction 01 has received full human playtest approval.

We are changing our implementation workflow to reduce waiting times and accelerate human feedback.

From now on:

- Implement one numbered task at a time.
- Validate the specific change.
- Provide a concise completion report.
- Stop and await human approval.
- Do not automatically proceed to the next task.

Inspect relevant existing scripts and assets before making changes. Avoid unnecessary project-wide refactoring or lengthy validation procedures for isolated changes.

Preserve unrelated work. Do not commit or push.

The following queue records all requested changes. Record it in the existing project development documentation so that pending requirements are not lost between iterations.

**Current status: Task 01 approved; Tasks 02–03 approved, including corrected placement. Task 04 and its W/S/facing corrections are implemented, awaiting human playtest approval. Tasks 05–08 remain pending.**

---

## Task 01 — Opening dialogue reduction

Status: Human playtest approved.

Remove the following dialogue fragments from the opening sequence:

- "How did I wo—"
- "Oh no!" before "I have to see what's going on."

Preserve the remaining opening dialogue, cries for help, black-screen presentation, getting-up sequence and existing dialogue controls.

The protagonist's final line should simply be:

"I have to see what's going on."

Verify that dialogue advancement, skipping and the transition into gameplay remain functional.

Report completion and stop.

---

## Task 02 — Spirit rescue refinement

Status: Human playtest approved, subject to beside-puddle placement correction included in Task 03.

Additional authorized environmental correction: swap the weakened spirit and spirit-water puddle elevations within the existing rescue chamber. The weakened spirit rests on the lower shelf; the narrative puddle sits on the upper refuge rock with the existing ceiling crevice/trickle above it. Carry the spirit uphill and place with **G**. Reuse existing geometry; no chamber redesign.

After the player places the weakened water spirit into the spirit-water puddle, the spirit should:

- Thank the player.
- Explain that the water has partially rejuvenated him.
- Explain that the damage he sustained is too severe to be fully restored by such a small puddle.
- Ask the player for help.

Keep this exchange brief.

Provisional dialogue:

"Thank you... I feel a little stronger."

"But the damage I've suffered is too great. This little puddle won't be enough to heal me completely."

"Could you help me?"

Do not add unnecessary conversational filler.

---

## Task 03 — Dialogue choice menu and spirit introduction

Status: Human playtest approved.

Replace the current "Your response:" text window with a proper dialogue selection menu.

Present two selectable options:

1. Yes, of course!
2. I'm not sure... Who are you and what do you need?

Both responses lead to the same narrative continuation.

The spirit introduces himself, explains that he needs to reach the Spirit Fountain atop one of the summits in the valley, and briefly mentions that he was being pursued.

Provisional continuation:

"I'm a water spirit. I need to reach the Spirit Fountain, atop one of the summits in the valley."

"I was being chased by a... Well, I'll tell you about that later."

"Right now, I need to get to the fountain as soon as possible."

Preserve the mystery surrounding the pursuer.

Requirements:

- Clearly selectable responses.
- Consistent visual formatting.
- No "Your response:" heading.
- No spoken protagonist dialogue.
- No branching quest architecture.
- Both choices establish the same required progression state.
- Preserve dialogue skipping and input protection.

---

## Task 04 — Cinematic power transfer

Status: Implemented; awaiting human playtest approval.

The spirit grants the player a portion of his power to help them reach the fountain.

Make this moment feel genuinely mystical.

The player should feel that they have acquired something imbued with the energy of a true water spirit.

Explore inexpensive combinations of:

- Luminous water particles flowing from the spirit towards the player.
- A gradual buildup of spiritual energy.
- A brief atmospheric sound.
- Subtle lighting or camera effects.
- A satisfying audiovisual culmination as waterbending becomes available.

Reuse existing particles, materials and audio systems wherever practical.

Keep the sequence brief and avoid excessive camera movement or lengthy loss of player control.

This is an important narrative moment, not merely a mechanical unlock.

---

## Task 05 — Companion guidance and player independence

Status: Pending.

Replace the current introductory prompts guiding the player towards water with the following line:

"With a bit of my power, you can guide water."

Retain essential contextual control instructions where necessary.

Refer to screenshot 1.

During mandatory waterbending traversal challenges, the spirit should not simply hover beside the player throughout the construction process.

Instead:

- Briefly task the player with reaching the other side independently.
- Move towards the destination.
- Wait there for the player to catch up.

For example:

"Try getting across on your own. I'll meet you on the other side."

The spirit's position should naturally communicate the destination.

Do not construct a path for the player or prescribe an exact solution.

Preserve companion recovery behaviour and support unexpected traversal solutions.

---

## Task 06 — Close-proximity water sculpting

Status: Pending.

Refer to screenshot 2.

When manipulating water at close proximity, the water remains too compact and blob-like.

Human playtesting indicates that this encourages inexperienced players to freeze small blobs instead of constructing useful pathways.

We want the water to snake more naturally during close-range manipulation.

Investigate the relationship between:

- Guide distance.
- Gesture speed.
- Head and tail separation.
- Water resistance.
- Guide history.
- Existing cohesion and stretching parameters.

Prefer a localized tuning improvement over a simulation redesign.

Desired behaviour:

- Close-range gestures produce more elongated, flowing water shapes.
- The water responds visibly to directional changes.
- Creating useful ice pathways becomes more intuitive for inexperienced players.
- Deliberately creating compact shapes remains possible.

Preserve the newly approved continuous ice geometry, inclination and progressive freezing.

Do not introduce slippery ice or surfing.

Compare close-range freehand sculpting before and after the adjustment.

---

## Task 07 — Unified interaction input

Status: Pending.

E should become the primary environmental interaction button.

Replace G with E for:

- Picking up the weakened water spirit.
- Carrying and placing the spirit into the rejuvenation pond.

Update all relevant contextual instructions.

Inspect existing E-based gourd refill and water-return behaviour.

Use contextual interaction handling to prevent a single E press from accidentally performing multiple actions.

Preserve existing gourd functionality.

Do not introduce a general-purpose interaction framework unless genuinely necessary.

---

## Task 08 — Physical gourd introduction

Status: Pending.

Refer to screenshot 3.

Introduce a physical placeholder water gourd near the cavern exit.

Rather than automatically receiving portable water storage upon leaving the tutorial, the player should discover the gourd and pick it up by pressing E.

Requirements:

- Visible placeholder gourd.
- Clear contextual interaction prompt.
- E-based pickup.
- Portable water storage becomes available upon acquisition.
- Gourd HUD appears after acquisition.
- Existing Q and E water-storage functionality remains available.
- No duplicate acquisition.
- Predictable reset behaviour.

Place the gourd somewhere readable and naturally encountered along the intended exit route.

Avoid introducing a lengthy explanation or interrupting the valley reveal.

This is a placeholder introduction. The future three-component gourd acquisition quest remains banked.

---

## Current authorization

Task 04 and the W/S selection / conversation-facing corrections only are authorized. Stop for human playtest approval; do not begin Task 05.

For the completion report, provide:

- Change made.
- Validation performed.
- Any unexpected issue.
- Next pending task.

Keep the report short.

Stop and await human playtest approval.

## Task 01 implementation record

Removed “How did I wo—” from the opening question and “Oh no!” from the final opening line. The final line is “I have to see what's going on.” Five dialogue beats, two cries, black screen, get-up and input handling remain unchanged. Runtime change: CavernRescueOnboarding.cs, text and explanatory comment only. Updated existing Narrative02DialogueValidation.cs wording assertions. No scene/asset or tuning changes; there are no new Inspector settings. Validation: targeted opening checks passed at 30/60/144 simulated Hz: exact revised lines, five Space beats, held/refocus guards, two cries, black-screen/input lock, get-up/control restoration, final-press jump isolation, reset/replay and Enter skip protection. Automated API checks; Task 01 subsequently received human playtest approval. No unexpected issues. [Validation report](../../Builds/Refinement01/task01-validation.txt). Tasks 02–08 are recorded above and have not been implemented or authorized. Stop for human approval.


## Task 02 implementation record

Moved the existing spirit home/visual to the lower shelf and the existing narrative pool to the upper refuge rock. Moved the existing ceiling crevice and 16-particle trickle above that pool; adjusted droplet lifetime to reach its surface. No new geometry, colliders, lights, gameplay water resources or interaction system. G and existing placement/pickup distances remain unchanged. The three requested rescue lines precede the existing single acceptance and power-sharing continuation; the acceptance marker now follows the response index instead of a fixed line number. Task03 menu remains pending.

Settings: **Player > Cavern Rescue Onboarding** retains Pickup Distance, Pond Placement Distance, Carry Response, Placement Duration and Rejuvenation Duration. Scene **Narrative 01 - Awakening and rescue** contains **Spirit resting marker - reset destination**, **Weakened water spirit - rescue only**, **Spirit-water pool - narrative only, not a WaterSource**, **Ceiling crevice - placeholder opening**, and **Cheap spirit-water trickle - no gameplay droplets**. Reposition the marker and visible spirit together for edit-mode previews; R restores the marker position. Pool children include the placement marker and shadowless light. If adjusting the drip height, retune Particle System > Main > Start Lifetime to end at the pool surface. Dialogue remains in CavernRescueOnboarding.cs > PurposeLines.

Validation: passed at 30/60/144 simulated Hz: G pickup on lower shelf, actual motor uphill carry from one arranged starting pose (no teleport during carry), upper-puddle placement and partial rejuvenation exactly once, exact new dialogue, acceptance/transfer/objective/companion continuation, held Space protection, Enter skipping and reset. Trickle trajectory ends at the pool surface; particle cap16/rate8 preserved. Initial poses and API input are scripted, not human playtesting. Existing Stage B progression checks passed. No unexpected gameplay issues found.

[Revised rescue chamber screenshot](../../Builds/Refinement02/rescue-chamber.png) · [Validation](../../Builds/Refinement02/validation.txt) · [Placement measurements](../../Builds/Refinement02/placement.txt)

Modified implementation: CavernRescueOnboarding.cs and six existing records in Valley01.unity (five local positions and particle lifetime); no new or deleted scene objects. Existing opening and unrelated work preserved. Stop for human playtest approval; no Task03 implementation, commit or push.


## Task 03 implementation record

Task 02 approved subject to interaction correction. The old feet-to-rest-marker height limit rejected the lower shelf beside the elevated pool (about1.2m versus0.9m). Placement now measures the vertical gap from the capsule, with0.5m additional reach. Horizontal reach uses the existing1.4m distance plus capsule radius; camera reach remains bounded2.5–3.5m (normally2.9m). Facing and clear line-of-sight checks remain; G is still required, and the ready prompt uses the same detection. No layout or interaction-key changes.

The response beat now draws two selectable rows in the shared dialogue styling, with a cyan highlighted row/edge/arrow. No “Your response:” heading or spoken protagonist line. **Scroll** (or Up/Down) selects; **LMB** or **Space** confirms. Cursor stays captured; camera look is paused only while choosing. Held clicks on entry/refocus cannot confirm; a held confirmation does not advance more lines. Space continues subsequent spirit dialogue and Enter skips through existing completion events. Both options share one continuation and establish the same objective/power/companion state; no branching system.

Following either choice, the spirit introduces himself and the Spirit Fountain, hints at the pursuer without identifying it, and urges reaching the fountain. Existing “Take a little of my power.” and the existing transfer follow. Task04 cinematic redesign remains pending.

Settings: **Player > Cavern Rescue Onboarding > Pond Placement Distance** (existing1.4m), **Pond Placement Vertical Reach** (new0.5m beyond the capsule); **Subtitle Font Size** controls the shared dialogue/menu. Exact lines/options are in CavernRescueOnboarding.cs > PurposeLines / responseOptions. Layout/style are in AdventureDialoguePresentation.cs > DrawChoices. No scene, mesh, material, water simulation, movement or power-effect assets changed.

Validation: targeted checks passed at30/60/144 simulated Hz for lower-shelf pickup, placement from beside (feet remain below puddle), prompt, wall/long-distance/extreme-elevation rejection, rejuvenation, both responses, wheel/arrows/LMB, held/refocus protection, introduction, identical progression, Space/Enter, movement/jump/water/interaction blocking and reset. Existing Stage B and opening dialogue checks also passed. Initial poses and input are scripted, not human playtesting. Native play-mode captures of both highlighted responses and introduction were inspected at1920×1080; the final control labels fit the existing panel. Other resolutions and hands-on mouse feel remain for human playtesting. No unexpected gameplay issues found.

[Choice1](../../Builds/Refinement03/choice-1.png) · [Choice2](../../Builds/Refinement03/choice-2.png) · [Introduction](../../Builds/Refinement03/introduction.png) · [Targeted validation](../../Builds/Refinement03/validation.txt) · [Preservation audit](../../Builds/Refinement03/preservation-audit.json)

Modified implementation: CavernRescueOnboarding.cs; AdventureDialoguePresentation.cs; existing NarrativeStageBValidation.cs and StageCPresentationValidation.cs expectations; new focused Refinement03Validation.cs (Editor menu Aquarius > Refinement03 > Validate Placement and Choices; save first). Development queue/index updated. No commit/push. Stop for approval before Task04.


## Task 04 implementation record

Task03 human approved. W/S joins arrows and scroll for response navigation; LMB/Space confirmation remains. Native input uses key-down edges, so holding W/S does not skip options repeatedly. Existing movement/jump locks prevent navigation keys from moving the player. Menu help now includes W/S.

The spirit's face is its negative Z axis. During conversations and transfer, it smoothly turns toward the camera's horizontal position (exponential response5/s), rather than resetting to world yaw each frame. The companion script and its normal travel/attention behaviour are unchanged.

Power transfer: existing three motes gather/orbit around the spirit, flow toward the player, trigger acquisition at78% of a4s sequence (3.12s), then shrink/dissipate until4s. A pooled emitter reuses the existing mote material/mesh, with48 maximum live particles and24 emissions/s; particles shrink over their0.55s lifetime. One shadowless3m point light follows the energy. Quiet harmonic buildup, a soft acquisition chord and a low-opacity cyan pulse coincide with the event. No camera displacement/FOV change, post-processing dependency, colliders, gameplay water or simulation changes.

Buildup and acquisition audio follow the existing cached AudioClip/AudioSource pattern. Two small synthesized placeholder clips are generated once on first use, reused across resets and disposed on destruction; optional authored audio overrides are exposed. The effect creates one pooled child containing one particle system, one light and two AudioSources, and reuses the three authored motes. No per-particle GameObjects or new meshes/materials. There are no added physics queries.

Waterbending/normal movement resume at the acquisition beat; the last0.88s fade is nonblocking. The companion starts its existing guidance when the effect finishes. Both responses and Enter skipping use the same event; skip does not bypass acquisition. Begin is guarded against repeated triggers; reset clears state/particles/audio/light/motes and reuses resources. Unfocused transfer time pauses. Sandbox has no narrative component or gate. A missing/disabled effect retains the existing short fallback so progression can complete.

Settings: **Player > Spirit Power Sharing** — Duration4s; Acquisition Fraction0.78; Gathering Radius0.45m; Arc Height0.3m; Mote Size0.55 (multiplier of authored scale); HDR Energy Color; Particles Per Second24 (cap36/s; system cap48); Light Intensity1.1; Screen Glow0.09; Buildup Volume0.14; Acquisition Volume0.3; optional Buildup Clip / Acquisition Clip. Changes to clips are best compared after restarting Play mode. **Subtitle Font Size** still controls the menu. No camera-shake setting was added. Story facing response is currently a small fixed5/s smoothing factor in CavernRescueOnboarding.cs, matching the companion's existing response.

Modified runtime: SpiritPowerSharing.cs, CavernRescueOnboarding.cs, AdventureDialoguePresentation.cs (W/S help). Valley01 changes only the existing Spirit Power Sharing Duration0.7→4; all geometry/transforms remain unchanged. Existing StageB/StageC/StageD/Task03 validation waits now use authored duration instead of assuming0.7s; new focused Refinement04Validation.cs checks transfer/corrections. Development queue/index updated. Validation passed at30/60/144 simulated Hz for both choices and Enter skipping: smooth facing, navigation/movement protection, acquisition timing, no early water access, focus pause, one trigger/unlock, control restoration, dissipation, companion continuation, reset and pooled-resource reuse. Task03 placement/menu/introduction/Space/Enter and opening regressions passed; sandbox has no narrative gate. Native play-mode injected device events verified S=down and W=up. Editor-only synthetic keyboard events did not exercise the play-mode state buffer; that check was moved to native play mode rather than treated as a runtime failure.

[5.2-second in-engine recording with audio](../../Builds/Refinement04/power-transfer.mp4) · [Validation](../../Builds/Refinement04/validation.txt) · [Recording details](../../Builds/Refinement04/recording.txt) · [Native keyboard](../../Builds/Refinement04/native-keyboard.txt) · [Preservation audit](../../Builds/Refinement04/preservation-audit.json)

The recording is scripted/arranged in-engine at30Hz,960×540, with actual Unity mixed stereo audio; it is not a human walkthrough. It observed25 live particles at peak against the48 cap, one acquisition and no active effect at the end. Captures were visually reviewed; the initial motes were reduced to preserve visibility of the spirit. No built-player FPS measurement or human judgment of sound/feel is claimed. Please test W/S with held keys, turn/move viewpoint during conversations, try both choices and Enter, and reset during buildup/acquisition/fade. Adjust volumes/timing/size in the Inspector before approving.

Final delivered runtime/editor scripts and saved scene match the isolated validated copies. Only one existing scene value changed (Duration); no chamber records were reformatted or replaced. No commit/push; stop for approval before Task05.
