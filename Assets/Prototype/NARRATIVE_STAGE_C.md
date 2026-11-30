# Narrative Onboarding 02 — Stage C: Learning the Art of Waterbending

Implemented; awaiting human playtest approval. Stage B is approved subject to these presentation refinements. No Stage D mandatory challenges, surfing or ice geometry redesign. No commit or push.

## Start and controls
Reload Assets/Scenes/Valley01.unity. Preserve the opening: black screen while reading, existing protagonist confusion, Space continues and Enter skips into getting up. The cavern appears during getting up. After the opening, the protagonist has no spoken lines. The revised spirit-only shared-purpose conversation acknowledges the rescue, fear, incomplete recovery, fountain goal and the player's willingness to help through action/acknowledgement. The ordinary-water conversation has four coherent spirit lines.
Finish or skip the ordinary-water introduction to unlock waterbending in Valley01. Enter skips important conversations and completes their milestones; it does not complete the practical lessons. The sandbox has no lesson component or narrative gate. Normal ice traction and the disabled experimental slide toggle are preserved.

## Dialogue and interface
AdventureDialoguePresentation reuses IMGUI with a translucent near-black fill (alpha .83), comfortable responsive padding, left-aligned wrapped body text and a smaller blue speaker label. There are no portraits, gradients, decorative borders or new UI dependencies. Important conversation controls occupy a separate compact panel near the right edge, vertically centered: [SPACE] Continue / [ENTER] Skip. Controls appear only while awaiting dialogue acknowledgement. They do not appear for ordinary lesson hints or during getting up.
Bottom panels and centered controls scale to the display. Layout bounds were checked at640x360,1280x720,1920x1080,2560x1080 and800x1000. Actual1920x1080 Game View captures were inspected; initial control wrapping/clipping was found and corrected with a wider panel, capped smaller font and no automatic wrapping in the controls label. Very small windows below640x360 were not validated. Existing objective stays at the top; teaching replaces the old simultaneous water hints after narrative unlock. Genuine water-construction failure messages retain a brief feedback window.
Space/Enter edge guards and final-press jump/buffer protection remain. Lesson panels contain no buttons and never start blocking conversations, consume gesture input or freeze the player.

## Practical lesson progression
WaterbendingEducation observes actual state; it never creates water, moves droplets, constructs platforms or changes simulation forces.

| Discovery | Evidence used |
|---|---|
| Draw water | Actual held selected droplets plus successful acquisition counter; empty RMB presses do not count |
| Sculpt | At least2.5s of held experience, .5m actual controlled-water centroid displacement, and either .35m player movement or12deg view change |
| Adjust depth | At least .5m accumulated effective hold-distance change on scroll updates; scrolling at a clamp does not count |
| Construct ice | Successful freeze counter plus a real solid structure owned by the player's water system; partial tail sections count |
| Stand on ice | Existing ground query reports owned solid ice support for .2s; proximity does not count |
| Melt | Actual successful F operation and positive recoverable volume restored |
| Reclaim | Actual pickup or magnetic gathering of water carrying manual-melt provenance; drawing fresh source water is not substituted |
| Temporary ice | Short non-blocking explanation, using observed natural melting when available; no wait for complete expiry |
| Complete | All practical discoveries retained plus the temporary explanation exposure; free experimentation continues |

Hints introduce one action at a time. The spirit speaks briefly at each stage; after8s only the action reminder remains, with a short spoken reminder roughly every24s if still needed. The temporary-ice explanation defaults to4.5s; the player keeps moving/manipulating during it. Free-practice encouragement goes quiet after8s. Existing gradual melting and crackling remain untouched.
Freezing guidance retains tail-to-tip LMB, release-to-pause and control of remaining liquid. No flash-freeze or projectile input. Stand on a low self-made shape in the clear practice area; nothing is built automatically. Melting guidance explicitly allows stepping onto safe ground first. The surviving volume, not the original frozen total, is recovered.

## Curiosity and recovery
All gameplay observations run from water unlock, regardless of which hint is currently displayed. An early meaningful swipe is retained even if water settles before the experience window ends. Early freeze/support/melt/pickup milestones persist and later lessons skip already learned actions. The automated fixture deliberately freezes early and confirms that after sculpt/depth it goes straight to support, without demanding another freeze.
Released water can be picked up again. If ice expires before support/melting, hints request another small shape rather than waiting on a destroyed object. If melted water returns cosmetically into a basin before pickup, reclaim guidance suggests making/melting a shape on clear ground; it does not create replacement water or award false recovery credit. Both ordinary sources remain endless under existing budgets.
R and below-world reset clear lesson milestones and rebase observer counters, restore narrative gating and the spirit's original rescue state. Portable storage is neither refilled nor spent by teaching/reset. Scene restart begins fresh. Backspace clearing water preserves already learned actions until R, so curiosity is not erased unnecessarily. Existing gameplay quantities and reset rules remain.

## Companion and continuation
The existing non-colliding companion focuses on authored source, practice and continuation markers as lessons change. It remains free to recover/follow if the player takes an unexpected route. Attention changes do not reset its sweep timer every frame; ordinary sweeps stay throttled at .12s. The spirit does not prescribe an exact shape or require waiting for its arrival.
Reused the existing spacious practice chamber, two ordinary water sources and flat ground between them. Three invisible attention markers and one low28-triangle edge stone frame the existing way onward. The added stone has matching static collision.110 editor-only floor probes and three clear standing-capsule locations check practice/continuation support. The older ice-required exit remains for mechanical testing; no new mandatory horizontal/vertical challenge or reveal redesign was introduced.

## Tuning
Select Player > Waterbending Education:
- Manipulation Experience Time2.5, Water Travel Required .5, Body Travel Required .35, Look Change Required12.
- Depth Change Required .5, Ice Support Time .2.
- Spoken Hint Duration8, Reminder Interval24, Temporary Explanation Time4.5, Font Size24, Show Hints.
- Source Attention / Practice Attention / Continuation Attention marker references.
Select Player > Cavern Rescue Onboarding for subtitle font, opening fade/get-up timing and dialogue visibility. The Education reference provides Valley-only water gating. Disable the education component before Play for a mechanical comparison; default is enabled in Valley01.
Find markers and the low edge stone through Aquarius > Narrative Stage C > Open Waterbending Practice. Existing Player > Water Spirit Companion movement, hover and recovery settings remain. No changes to water resistance, scroll limits, ice lifetime, movement feel or ordinary traction parameters.
Aquarius > Narrative Stage C > Validate Waterbending Education runs the focused fixture with scene-save protection and restores the prior scene setup.

## Modified content
New runtime: AdventureDialoguePresentation.cs and WaterbendingEducation.cs.
Modified runtime: CavernRescueOnboarding.cs (silent post-opening dialogue, shared presentation, water unlock/presentation ownership); WaterSpiritCompanion.cs (attention-point hook with existing sweep cadence); WaterStream.cs (internal manual-recovery provenance and cumulative observation counters only).
The provenance flag/counters follow actual melt/pickup/magnet operations. They do not alter creation, remaining-volume calculation, collision, motion, magnet reach or fluid simulation. No GPU buffer layout depends on this struct. FirstPersonMotor and StreamManipulator input/physics code are unchanged in this iteration.
Editor: NarrativeStageCBuilder, StageCPresentationValidation and NarrativeStageCValidation added. Stage B dialogue fixture uses authored line count; older rescue/dialogue fixtures now distinguish restored player control from the intentionally locked pre-lesson water ability. Existing geometry and mechanics assertions remain.
Scene: Valley01 only; original records changed for Player component attachment, narrative Education reference and scene root attachment.14 new records. Other scenes including PillarCourse and ProjectSettings preserved. All existing water/ice meshes, materials and outdoor terrain retained. No new source, light, audio, inventory or package.

## Verification and performance
Builds/NarrativeStageC contains presentation-validation.txt, education-validation.txt, regression-summary.txt, native-playmode.txt, performance.txt, ui-evidence.txt and preservation audit.
Outcome fixtures pass at30/60/144Hz: narrative availability, empty-click rejection, actual acquisition and sculpt movement, clamp rejection/effective scroll distance, early progressive construction, actual ground support, targeted F with exact remaining-volume accounting, recovered pickup, temporary explanation, completion/reset and sandbox separation. Full relevant regressions cover approved water, parkour, rescue, jump buffering, reserve, ice lifetime, valley sources/exit, Broken Mesa and comparable climb safety.
Native testing has two distinct parts: the saved-spawn approach/parkour/rescue and revised Stage B flow uses scripted controller/API input without route teleports; education is an arranged native fixture using actual controller, input and physics outcomes with scripted water/body poses and simulation steps. It is not human freehand mastery or an unassisted tutorial walkthrough. Individual lesson Game View captures stage presentation states deliberately; they are actual IMGUI renders, not proof that the depicted milestone was performed in that screenshot.
Historical Recorded Rock15 candidate unavailable remains a separately documented baseline fixture failure. Existing sandbox broken-reference import warnings predate this work. New and old outcomes are not conflated.
Cost: one28-triangle static stone/collider, no added lights/audio/fluid simulation. The observer sums up to160 held droplets and scans existing structures; no new runtime physics query. It reuses the player's ground support and input counters. Cached GUI content and hint strings reduce repeated stable-text work, but IMGUI is not claimed allocation-free. Actual FPS/GC/GPU cost needs target-machine measurement.

## Captures
- [Opening with preserved protagonist](../../Builds/NarrativeStageC/ui/opening-player.png)
- [Silent-protagonist shared-purpose conversation](../../Builds/NarrativeStageC/ui/shared-purpose.png)
- [Drawing](../../Builds/NarrativeStageC/ui/draw.png), [sculpting](../../Builds/NarrativeStageC/ui/sculpt.png), [distance](../../Builds/NarrativeStageC/ui/distance.png)
- [Progressive freezing](../../Builds/NarrativeStageC/ui/freeze.png), [support](../../Builds/NarrativeStageC/ui/support.png)
- [Melting](../../Builds/NarrativeStageC/ui/melt.png), [reclaiming](../../Builds/NarrativeStageC/ui/reclaim.png), [temporary ice](../../Builds/NarrativeStageC/ui/temporary.png)
- [Free practice](../../Builds/NarrativeStageC/ui/free-practice.png)
These are staged Game View views; some show the cursor-resume hint because the isolated capture is paused. No continuous human gameplay video is claimed.

## Human playtest
Play the full route, compare the silent dialogue and read the new controls at your usual resolution. Complete drawing, gesture/movement, scroll, freeze, step-on, safe-ground F and loose-water RMB actions without external coaching. Try early partial/full freezing, stopping mid-freeze, release/re-pickup, missed support, natural expiry, magnetic reclaim and R at each step. Keep bending while hints appear: no movement/gesture should be blocked. Try the independent sandbox and existing outdoor reserve/ice traversal. Report readability, lesson false positives/false negatives, companion positioning, comfort and FPS.
Stage D, ice continuity/inclination/surfing, final fountain/site art, combat and gourd quest remain banked. Stop for human approval.
