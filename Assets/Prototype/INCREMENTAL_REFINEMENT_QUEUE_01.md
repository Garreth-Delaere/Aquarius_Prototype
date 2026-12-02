Current follow-up: **Frozone Movement02**, awaiting human playtest approval. Continuous guided curvature/banking and three onboarding corrections are implemented; retained momentum physics and the environmental queue are unchanged. See FROZONE_MOVEMENT_02.md. Historical records follow.

Current follow-up: **Frozone Movement01**, an experimental movement iteration awaiting human approval. Guided Traversal02 core construction received positive feedback; its chamber/transition issues and the six environmental iterations are banked in BRAINSTORMING_WORKBENCH.md. See FROZONE_MOVEMENT_01.md for settings, evidence, rollback and the known no-jump landing limitation. Historical queue records follow.

**COMPLETE: Tasks01–08 have full human playtest approval. Guided Traversal01 is also human-approved. Guided Traversal02 is implemented and awaiting human playtest; see GUIDED_TRAVERSAL_02.md. Historical implementation records below retain their original context.**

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

**Current status: Task 01 approved; Task07 has full human playtest approval. Task08 physical gourd introduction is implemented and awaiting human playtest approval. No subsequent phase is authorized.**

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

Status: Full human playtest approval.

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

Status: Complete — human playtest approved.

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

Status: Full human playtest approval.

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

Status: Full human playtest approval.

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

Status: Complete — human playtest approved.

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

Task08 placeholder physical gourd introduction only is authorized. Stop for human playtest approval; do not implement crafting, component collection, inventory/quest systems or another phase.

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


## Task 05 implementation record

Task04 received full human approval. Exact winding-cave text changes: initial instruction **“Use WASD and Space to jump onto the next rock.”**; left-turn instruction returns no prompt; sprint instruction **“Left Shift while walking to Sprint.”**. The second movement room no longer falls back to the legacy higher-rock/keep-forward or low-barrier hints. No replacement hints were added in those locations. The legacy course in scenes without WindingParkourGuidance retains its existing presenter; progression evidence is still tracked before the quiet return. Existing retry-slope/cries guidance is unchanged.

Ordinary-water introduction is now exactly **“With a bit of my power, you can guide water.”** The persistent duplicate “Follow the spirit to the water.” prompt was removed. Existing contextual RMB, scroll, progressive LMB, ice support and F controls remain in WaterbendingEducation.

First mandatory crossing: one5s nonblocking **“Try getting across. I'll meet you on the other side.”** The spirit leads to existing destination marker1, then waits. Upon the player's existing spatial bank-arrival evidence, it leads to marker2 and then marker3 for the subsequent crossing/ascent without repeating the line. Upper-platform arrival resumes the existing exit/fountain guidance. Alternate construction heights/lanes remain accepted; no proximity checkpoint or prescribed ice solution was added.

WaterSpiritCompanion reuses its MoveTowards, sphere-cast obstruction check, hovering/facing and visible recovery. Lead mode prioritizes the destination over practice attention and the normal12m follow leash. A short rise above the existing departure marker provides clearance before crossing; no new waypoint objects/pathfinding. Arrival waits rather than returning to hover beside the player. A fall below the course bank suspends lead mode and uses existing following/recovery; regaining the bank reissues the same destination without repeating dialogue. Very large separation or genuine obstruction can still invoke existing bounded visible recovery. Destination positions are reused unchanged from the scene. The first invitation temporarily takes presentation priority over overlapping practice hints, without blocking actions.

Settings: **Player > Waterbending Traversal > Independence Hint Duration** (5s). **Player > Water Spirit Companion > Lead Arrival Radius** (0.45m), **Lead Departure Lift** (1m), existing Travel Speed4.5m/s, Recovery Distance12m and Collision Check Interval0.12s. The extended lead leash uses2.5× the normal recovery distance; ordinary following still uses its original distance. Existing Traversal Companion Point0 is departure, Points1/2/3 are crossing/ascent destinations, Point4 continues toward the reveal. Old delayed solution-hint fields are retained hidden for scene compatibility; position now supplies that guidance.

Modified runtime: WindingParkourGuidance.cs, EnvironmentalOnboarding.cs (quiet second-room presenter only when the winding cave is present), CavernRescueOnboarding.cs (water-intro wording/duplicate prompt only), WaterSpiritCompanion.cs (small lead/wait mode), WaterbendingTraversal.cs (destination/invitation/recovery orchestration) and WaterbendingEducation.cs (presentation priority only). Added focused Editor Refinement05Validation.cs. No scene/material/mesh changes, extra runtime objects, gameplay water generation or water simulation tuning. SpiritPowerSharing.cs remains byte-identical to approved Task04. Validation passed at30/60/144 simulated Hz: all specified prompt corrections, concise intro, actual sphere-cast companion travel/wait at all3 destinations, no follow snap/lesson-focus override, fall recovery/retry without repeated invitation, alternate landing positions/heights, reunion/reset and no companion-generated water/ice. Existing Stage B dialogue/choice/skip/power/ordinary-water/reset, physical parkour and real progressive-ice crossings/ascent/recovery checks passed. Initial player poses and ice fixtures were arranged; this is not human freehand playtesting.

[Validation report](../../Builds/Refinement05/validation.txt) · [Preservation audit](../../Builds/Refinement05/preservation-audit.json). Optional Editor check: **Aquarius > Refinement05 > Validate Independence and Guidance** (save first).

Human test: replay the parkour to confirm quiet locations; complete the water introduction; stop and sculpt at each mandatory crossing while watching the spirit fly ahead and wait. Reach each bank by your own route, deliberately fail a jump, retry and use R. Check visibility and readability from unusual ice constructions. The companion retains simple swept movement and safe recovery, not general pathfinding: complicated new obstructions can still cause it to recover/retry near the player. No built-player FPS or human readability claim is made. Scene, approved cinematic and water simulation preservation were checked byte for byte. No commit/push; stop before Task06.


## Task 06 implementation record

Corrections: freeze explanation is exactly **“You can freeze it with LMB.”** The “another low shape” instruction is now “another shape”; related legacy freeze-help wording is concise too. Progressive freezing itself is unchanged.

Missing crossing line findings: the old start area covered only part of the actual first launch bank (z−1.5…5.5 versus the bank's−6.5…7.5), while also allowing a trigger at x6, several metres before the takeoff edge. A5s nonblocking timer started immediately, including while not visibly presented, and the companion could depart in the same frame. These are confirmed code conditions that could explain the missed line; the exact human playtest was not reproduced.

The existing first-bank trigger now spans the bank's full width, with no geometry changes. Invitation begins near the edge (normally x≥11.5), only with captured/focused presentation and no blocking conversation. The spirit stays while **“I'll wait for you on the other side.”** is displayed, then departs. The timer pauses while unfocused/cursor released or dialogue-blocked. The invitation remains nonblocking for movement/water and happens once per reset; later crossings and retries do not repeat it. No new acknowledgement button or dialogue framework.

Close-range cause: mouse rotation traces fewer world metres near the camera, but tail catch-up still reached5.25m/s. The guide consequently collapsed toward its0.25m resting length even during substantial close swipes. The0.4m history spacing also provided coarse sampling of tight turns. Head damping, spring/drag, cohesion and internal motion were not the source of the revised behaviour and remain unchanged.

Localized adjustment: StreamManipulator supplies its actual guide distance to WaterStream.SetTarget. Within2m, moving-tail catch-up is multiplied by0.2 and history spacing is0.14m. A smooth fade ends at3m; at3m and beyond the original calculations remain active. The motion blend fades out as head speed falls below0.6m/s and reaches zero by0.15m/s, so stationary gathering retains its existing3.75m/s rate,0.25m guide length,0.22m resting radius and ongoing fluid motion. Maximum trail14m and100 guide points are unchanged. No new fluid solver, physics queries, particle budget, mesh generation method or dependencies.

Inspector: select **Water > Water Stream > Close-range sculpting**. **Close Range Sculpting** toggle restores old behaviour for A/B; **Close Range Full Distance**2m; **Close Range Fade Distance**3m; **Close Range Tail Multiplier**0.2 (higher catches up faster); **Close Range History Spacing**0.14m (higher is coarser/cheaper, up to original0.4m). Existing tail/gathering/response/wobble parameters remain available. Reload the saved Valley01 scene before comparing, then reset/redraw water. Non-native utilities using the old two-argument SetTarget retain original behaviour by default; native mouse/depth/gourd guidance supplies depth.

Invitation settings remain **Player > Waterbending Traversal > Independence Hint Duration**5s, new **First Invitation Inset**2.5m from the start area's far edge, and the existing **Start Area** bounds. Control instructions remain in WaterbendingEducation; literal strings are in its ActionText and WaterbendingTraversal.CurrentHint.

Comparison uses the actual pre-change WaterStream and StreamManipulator from the checkpoint, followed by revised code with identical source quantity, deterministic time, camera yaw, pointer deltas, body movement and guide distance. Five distances and four gesture sequences are measured, including slow, fast, reversing and body-assisted strokes. Positions are not edited. Liquid-path length is measured between averaged groups of five ordered droplets, not inferred from triangle counts or claimed as guaranteed traversable deck length. Both recordings are scripted in-engine fixtures, not human freehand play.

Matched comparison results: at2m, the matched fast sweep's liquid path increased0.694→3.412m; reversing motion0.773→7.078m. Slow1.25m gestures remained compact (~0.52→0.51m); after stopping, all tested cases returned to~0.25m guide length. At3m,4m and7m all four sequences match original particle positions byte for byte. All20 revised cases retain160 units. Both native recordings completed, using identical2m camera/body/pointer sequences; peak ordered liquid length was0.814→3.788m in that separate replay, and each ended with160 units. No FPS improvement is claimed; finer retained history uses more of the existing bounded sampling budget.

Modified runtime: WaterStream.cs (depth-conditioned catch-up/history only), StreamManipulator.cs (passes depth, concise hint), WaterbendingEducation.cs / EnvironmentalOnboarding.cs (text), WaterbendingTraversal.cs / CavernRescueOnboarding.cs (pre-departure invitation). Valley01 changes only first-bank trigger bounds and explicit new WaterStream tuning values. No rock/terrain transforms, ice-generation code, traction, power transfer or resource systems changed. Added focused Editor Refinement06Comparison.cs / Refinement06Validation.cs; Task05 invitation expectations updated. Final checks passed at30/60/144 simulated Hz for invitation timing, full-width bank lane, presentation pause, no pre-line departure, nonblocking controls and reset. Actual2m guidance froze into one solid structure through progressive pause/resume with an immutable prefix and matching collision; targeted melt restored160 units. Existing Task05 companion/parkour/traversal, continuous inclined ice/collision, manual/natural melting and accounting checks passed. Final delivered scripts and scene match the isolated validated copies.

[Before recording](../../Builds/Refinement06/before-close-sculpting.mp4) · [After recording](../../Builds/Refinement06/after-close-sculpting.mp4) —8.3s each, silent in-engine scripted input replay,960×540. [Before still](../../Builds/Refinement06/before-gesture.png) · [After still](../../Builds/Refinement06/after-gesture.png) · [Comparison data](../../Builds/Refinement06/comparison-summary.json) · [Validation](../../Builds/Refinement06/validation.txt) · [Preservation audit](../../Builds/Refinement06/preservation-audit.json).

Human test: reload Valley01, approach the first bank near either side edge and confirm the exact wait line precedes departure; try Esc/refocus while the line is shown. Draw at1.25–2m and compare slow swipes, fast sweeps, reversals and body movement. Hold still to compact, freeze a curve, pause/resume, walk it, melt/reshape, then compare3m+ manipulation. Toggle Close Range Sculpting off for old behaviour. Existing safe-freeze checks still reject geometry intersecting the player. Tight reversals can overlap, very long strokes still hit the14m/100-point budget, and stronger retained history can place some trail outside the view. No head-follow, collision-safety, traction, surf or flash-freeze changes were made. Novice intuitiveness and real gameplay FPS still need human assessment. No commit/push; stop before Task07.


## Task 07 implementation record

Task06 received full human playtest approval. Spirit pickup/placement now use **E**, including the saved Valley01 interaction binding (Key.E=19); prompts derive from that binding. G no longer drives native rescue interaction. The approved beside-puddle tolerance/distance/visibility checks are untouched.

Lightweight contextual priority uses the existing narrative owner and storage component. CavernRescueOnboarding samples the environmental key early in Update; StreamManipulator samples storage later in LateUpdate. A valid spirit target takes priority. A successful environmental E press stays consumed until release, preventing the same hold from placing a just-picked-up spirit or starting refill/return. Entering a target while already holding storage E does not auto-interact; release and press again. Dialogue/focus/reset require a fresh released edge and cannot leak held E into storage when control returns.

PortableWaterStorage filters its native RefillKeyHeld while the same key belongs to a valid narrative interaction or consumed hold. Its direct ProcessStorageInput entry also guards shared refill input and dialogue, so alternate callers cannot double-consume the key. Away from targets, hold-E refill and return rates/accounting are unchanged. The gourd HUD's E hint changes contextually to interact, release E, dialogue active or refill/return. This reuses the existing player components; no interaction framework, new input map or per-frame scene search.

Settings: **Player > Cavern Rescue Onboarding > Interaction Key** E; **Portable Water Storage > Refill Key** E / Draw Key Q. These remain the existing Inspector bindings; no new tuning parameters. Pickup Distance / Pond Placement Distance / Vertical Reach remain as approved. E is the standard for future environmental interactions, but Task08's physical gourd is not created.

Modified runtime: CavernRescueOnboarding.cs and PortableWaterStorage.cs. Valley01 changes only interactionKey G→E; geometry, puddle/spirit placement, water tuning and cinematic settings are unchanged. StreamManipulator.cs and WaterStream.cs remain byte-identical to approved Task06. Existing validation messages/prompt checks now use E; storage-only fixtures explicitly disable narrative, while new Refinement07Validation tests both systems enabled with reserve gating overridden to expose conflicts that the normal tutorial keeps separated. Targeted checks passed at30/60/144 simulated Hz: E pickup and beside-puddle E placement/prompts, forced simultaneous reserve availability, same-press/held/refocus/reset protection, no double return/refill, dialogue Q/E protection, rejuvenation/skip/power/companion/reset, native gameplay-entry Q draw and held-E environmental refill/controlled-water return with exact quantities. Existing narrative/choice/Space/Enter/placement and storage-only Valley/sandbox/accounting suites passed. Tests use arranged poses and input API calls, not physical human key presses.

[Validation report](../../Builds/Refinement07/validation.txt) · [Preservation audit](../../Builds/Refinement07/preservation-audit.json). Optional Editor menu: **Aquarius > Refinement07 > Validate Shared E Interaction** (save first). Scene audit confirms only the binding changed; approved close-range WaterStream and StreamManipulator are byte-identical to Task06.

Human test: replay rescue with E; hold after pickup, approach the puddle and verify placement requires release/new press. Test placement beside the puddle, then dialogue/skip/reset while E is held. Outside the tutorial, hold E to refill from a source and return controlled water; confirm the contextual HUD/action prompts. No unexpected functional failures remain; physical input comfort/readability still needs human approval. No commit/push; stop before Task08.


## Task 08 implementation record

Task07 received full human approval. A recognizable two-lobed warm-brown gourd with dark stopper and water-blue band sits on the existing stone ledge immediately before the cavern mouth, in the location indicated by the earlier exit screenshot. Hierarchy root **Water gourd - collect with E**; tutorial-local position approximately(6.2,3.16,13.8), world(6.2,13.16,−34.2). Height0.715m. Three small meshes total360 triangles, one new material and two reused materials; no collider, Rigidbody, light, particle system or objective marker. It does not obstruct the walking route.

Valley01 storage now requires intentional acquisition, independent of automatic tutorial exit. The contextual prompt is **“E — Pick up water gourd.”** Looking toward it within2.4m with clear line of sight allows collection through the approved narrative E owner; spirit interactions keep priority. Pickup hides the prop and unlocks the existing160-unit reserve and HUD without granting or topping up any water. Duplicate acquisition is rejected. A missed prop stays available from either side after leaving the cave; no exit-state despawn or time gate.

A held acquisition E stays consumed under Task07 rules; an additional release guard prevents a pre-held Q or E from immediately operating newly unlocked storage. Release both, then normal hold-Q draw and hold-E refill/return work unchanged. Capacity, starting quantity, rates, water/ice mechanics and gourd input bindings are unchanged. The HUD is absent before acquisition. Brief nonblocking instructions show after pickup: **“Hold Q to draw water from the gourd.” / “Hold E to refill the gourd or return held water.”** They pause while the fountain/reveal hint or a blocking conversation owns presentation; no new spirit dialogue or camera restriction.

Reset policy: **R retains an acquired gourd and remaining reserve**, with the world prop still hidden, because water/ice also survive R. This prevents a new filled pickup duplicating surviving water. A missed gourd remains on its ledge after R. Scene reload/restart restores the visible pickup, fresh world and locked starting160-unit reserve. Narrative learning/power gates still apply after a tutorial reset; retaining ownership does not bypass the existing bending unlock. Sandbox storage is immediately available with no pickup or tutorial gate, for unrestricted mechanical testing.

Inspector settings: select **Water gourd - collect with E > Water Gourd Pickup** for Pickup Distance2.4m and Local Interaction Point(0,0.35,0); its existing Storage / View references identify the owner. Move the root Transform to reposition the whole prop. **Player > Portable Water Storage**: Require Gourd Pickup enabled in Valley01, disabled in PillarCourse; Pickup Instruction Duration8s; existing Maximum Capacity/Starting Quantity160, Q/E bindings and storage rates. Gate With Tutorial remains a legacy option when physical pickup is disabled; it is disabled in the sandbox. **Player > Cavern Rescue Onboarding > Gourd Pickup** holds the specific target reference; no generic interaction framework.

Modified runtime: new WaterGourdPickup.cs; PortableWaterStorage.cs for ownership gate/HUD/control-release guard; CavernRescueOnboarding.cs for the specific target/prompt through its existing E-priority path. Valley01 adds one prop hierarchy and storage/reference values; PillarCourse changes storage gating only. New GourdIntroduction08 meshes/material and reproducible setup; focused Refinement08Validation. Existing stage-D expectation now confirms that leaving without the prop does not auto-unlock storage. Storage-only/shared-key fixtures explicitly bypass physical acquisition when testing those subsystems in isolation. No crafting, components, full inventory, final gourd quest or subsequent phase.

Validation: initial30/60/144Hz tests passed for no pre-pickup storage/HUD or exit bypass, prompt/range/LOS, collection from both approach directions, duplicate prevention, acquisition E/Q release protection, native Q/E draw/return/refill with exact quantities, R retention without water grants, fresh scene restart and immediate sandbox storage. Existing shared-E/narrative/storage suites and physical mandatory water crossings/ascent/exit passed. Poses/input are arranged/scripted; this is not human playtesting. Final checks were rerun successfully on the exact preservation-merged saved scenes. Delivered scripts, both scenes and gourd assets match those validated copies; approved WaterStream/StreamManipulator are byte-identical to Task07. No unexpected functional failures remain. Human visibility/readability and pickup comfort still require playtest approval.

[Gourd placement screenshot](../../Builds/Refinement08/gourd-placement.png) · [Validation](../../Builds/Refinement08/validation.txt) · [Placement measurements](../../Builds/Refinement08/placement.txt) · [Preservation audit](../../Builds/Refinement08/preservation-audit.json).

Human test: reload Valley01; verify HUD/Q/E reserve actions stay unavailable before pickup even after overlooking it and exiting. Return to the gourd, look at it and press E. Keep E/Q held through pickup to check release protection, then test drawing/return/refill. Spend water and press R: ownership and remaining quantity should remain, with no respawn/top-up. Reload the scene for a fresh acquisition. Check prop visibility and brief controls without disrupting the valley reveal. This first iteration deliberately uses a static non-colliding prop and no held model/final artwork.

No commit/push. Stop and await human playtest approval before further work. The future three-component gourd quest remains banked.
