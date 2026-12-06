# Combat04 Task02 — nightfall, environmental guidance and full tutorial skip

Task01 received human playtest approval. Task02 only is implemented; stop for human approval before Task03. No commits or pushes.

## What changed

- Valley departure now ends in recognizable night: fading sun/sky exposure, a static 220-star field and crescent moon. The original daytime sky material is cloned, not replaced. One inexpensive celestial mesh/material renders behind the world; no star particle simulation or new reflection pass.
- Eight water landmarks have three-shard crystal clusters. They exist as subdued stone by day and brighten smoothly during nightfall. Only three local lights, all without shadows, illuminate nearby gathering surfaces. Existing Withered body materials receive subtle night fill through shared runtime copies; red eyes and attack animations are unchanged.
- During the existing dusk transition, the unnamed water spirit says “Oh no... I was afraid this was going to happen...” and then “Push them back with water. They're very weak against freezing.” These nonblocking subtitles precede emergence; retries use the approved shorter transition without repeating the first warning.
- Hold Enter or numpad Enter for one second anywhere in the cavern, including the opening. A subtle upper-right prompt displays hold progress. Releasing early or losing focus clears progress; refocus requires release. A completed hold reaches the safe cave-mouth point, looking into the valley, with zero residual movement/fall/climb state. Powers, quest, onboarding owners and learned H controls complete; the existing gourd is acquired and its reserve becomes usable. Existing reserve quantity is retained if already owned, so repeated input cannot refill or duplicate water. The standard fresh reserve is 160 units. Archived Frozone remains archived.
- Skipping clears conversation, carrying/rejuvenation and cinematic activity, releases manipulated water, cancels storage input, hides the physical gourd pickup and restarts the existing peaceful arrival state. The spirit resumes normal nearby follow behaviour. No tutorial geometry is disabled. Returning through the cavern cannot reopen completed lessons. R resets tutorial completion through the existing run identity; reserve persistence follows the approved storage reset policy. Scene restart starts a fresh tutorial and reserve. Holding Space to skip one dialogue remains unchanged. A short Enter press no longer performs the old partial introduction skip.

## Inspector settings

In **Valley01**:

- **Player > Cavern Rescue Onboarding**: Tutorial Skip Hold Time (1 second), Tutorial Skip Exit. The destination object is **Combat04 Task02 - night guidance and tutorial skip / Tutorial skip - safe cave-mouth start**, tutorial-local(7,11.34,55.1). Prefer tuning the point in the scene and verifying capsule/landing clearance.
- **ValleyAtmosphere** on the existing Combat03 root: Dusk Sun Intensity **0.14** (previously0.55), Dusk Ambient **(0.20,0.27,0.38)**, Night Sky Exposure **0.055**. Existing WitheredEncounter Dusk Duration remains12 seconds; retry2 seconds; emergence/grace remain unchanged.
- **ValleyNightGuidance** on the new Task02 root: Water Light Intensity **0.9**, Body Emission **0.16**, Dormant/Glowing Crystal colors. Individual light Range is7m; no shadows. Crystal clusters are named by their source beneath that root. The serialized celestial mesh uses a deterministic seed and one material.
- Warning and advice are issued at15% and45% of the existing dusk duration. Their text uses the existing companion subtitle presenter and does not lock movement.

## Modified systems/assets

Eight existing runtime scripts: CavernRescueOnboarding, EnvironmentalOnboarding, WaterbendingEducation, WaterbendingTraversal, GuidedTraversalChamber, MechanicCues, WitheredEncounter and ValleyAtmosphere. Their additions complete existing lesson state, process the Enter hold, present warnings or apply night lighting. New runtime script: ValleyNightGuidance. New shader: **Assets/Prototype/Shaders/ValleyCelestials.shader**. Authoring/verification: Combat04Task02 and Combat04Task02Validation in the Editor folder. New shared mesh/materials are in **Assets/Prototype/Combat04Task02**. Only Valley01 is authored; PillarCourse is preserved. Approved water/ice simulation, movement, combat numbers and input bindings are unchanged.

## Human test

1. Start Valley01; hold Enter during the opening. Try a short hold and focus loss first. Confirm the progress line, new mouth position, view direction, main quest and H reference.
2. Repeat from spirit carrying, rejuvenation, conversation, power transfer, water manipulation and progressive freezing. Confirm no old dialogue/interaction/lesson can resume; Space still skips individual conversations. Test R and scene restart separately.
3. Draw with Q and return/refill with E. Jump normally from the mouth into the lake. Arrival must remain peaceful; walk clear of the sanctuary to trigger darkness, warning, combat advice, emergence and then pursuit.
4. Compare daytime/darkened views and nearby Withered silhouettes/attack tells. Follow crystals to water. Tune lighting on the target display if needed; scripted images cannot establish human combat readability or FPS.

**387 focused checks passed**, including nine skip-state fixtures at30/60/144Hz (27 combinations), native sprint jumps into the lake, reset/focus/early-release/duplicate protection, full objective and H registry completion, cinematic and in-progress freeze cleanup, actual Q extraction/E return accounting, Space opening-dialogue skip, warning/advice/emergence order and day/night presentation. The existing Task01 collision/exit/18-landing suite passed separately (177 checks). The final merged scene was verified in the isolated Unity project; all completed runs exited successfully with zero compiler errors or warnings.

Preservation audit: 2,406 unrelated scene records untouched; only narrative, atmosphere and scene-root list records changed, plus130 records belonging to the new presentation root. All39 unrelated runtime scripts, the sandbox scene, terrain/lake, movement/ice/storage implementations and combat statistics/input bindings are preserved. One new runtime presentation component, three shadow-free local lights,24 shared-mesh crystal shards and one884-vertex/442-triangle celestial mesh. Lighting updates occur through the existing dusk transition and cache their last state; no continuous new collision queries, water simulation or star particle system. This is a structural performance assessment, not an FPS benchmark. Restart Play mode after changing lighting presets to replay their transition.

[Focused results](../../Builds/Combat04Task02/validation.txt) · [Task01 regression](../../Builds/Combat04Task02/task01-regression.txt) · [Preservation audit](../../Builds/Combat04Task02/preservation-audit.json).

![Matching daytime/nighttime valley views](../../Builds/Combat04Task02/day-night.jpg)

![Matching daytime/nighttime enemy fixture](../../Builds/Combat04Task02/enemy-readability.jpg)

Validation uses deterministic intermediate states and actual motor/input entry methods. The old quick-Enter introduction-skip expectation is superseded by this authorized full-tutorial hold; the new tests exercise the new binding. No other baseline failure was encountered in the focused suites. Screenshots use arranged viewpoints and an idle enemy fixture, not a human gameplay recording. Crystal artwork and night lighting are a first readability pass; no measured FPS guarantee. Tasks03–05, the cliff-to-lake waterfall and Fountain resolution remain pending.


## Final human-playtest corrections

Status: implemented, awaiting human approval before Task03. Full tutorial skip was human-validated: the earlier report was a misunderstanding of the one-second hold, not a confirmed code defect. **CavernRescueOnboarding.cs is byte-identical to the validated version.** No Enter binding, skip timing, destination, acquisition or encounter initialization changes.

The fountain line is now **“There it is! We need to get to that glowing fountain!”** It waits until the fountain's upper glow is inside the camera viewport with a clear collision line of sight. The pending reveal checks at most four times per second, stops after the one-shot line and does not rotate the camera. Its seven-second display pauses when presentation is unavailable; an old freeze status no longer hides it. Returning from a full tutorial skip does not restart this onboarding remark. The existing fountain water and distant crown use a brighter local cyan material; the crown's decorative LineRenderer silhouette is scaled1.35×. No collision, terrain, global light or gameplay object is added or moved.

The Withered's original brown base colours remain intact. The cool blue-grey nighttime body fill is replaced by **Body Fill Tint=(0.65,0.45,0.25)** with existing **Body Emission=0.16**, keeping a warm readable brown at night. This is a material fill correction, not a global lighting change. Glowing red eyes, model variations, combat statistics and damage/impact property-block tints are retained. The temporary Task02LiveInputCheck editor diagnostic and any corresponding metadata were removed; a checkpoint copy is retained outside Assets.

Settings: **Combat04 Task02 root > ValleyNightGuidance > Body Fill Tint / Body Emission**. Fountain material: **Assets/Prototype/Combat04Task02Final/Fountain luminous cyan.mat**, shared only by its water surface and decorative crown. Crown object: **Fountain flowing crown - distant silhouette**, Transform Scale1.35. Reveal wording/view gating is in **WaterbendingTraversal.cs**. Sky, crystals, shadow-free lights and combat advice are unchanged.

Modified runtime: WaterbendingTraversal.cs, ValleyNightGuidance.cs. New Editor authoring/check utility: Combat04Task02Final.cs. Valley01 has only four localized record changes (night fill, two fountain renderers, decorative crown scale), with zero added/deleted scene objects. All46 other runtime sources, PillarCourse, approved skip, water/ice/movement and combat systems are preserved.

**14 focused checks passed against the delivered scene**, including occluded/look-away reveal suppression, exact new wording in normal forward view at the mouth, clear fountain sight line, presentation pause/expiry/reset, no reveal restart after full skip, brown fill/base-palette preservation, damage tint, all red-eye variations and unchanged crystal/light limits. Day/night mouth and enemy screenshots were rendered and reviewed. Final compilation had zero errors/warnings. These use authored camera positions, real collision visibility queries and material/feedback state fixtures, not a fresh human keyboard or full playthrough test. Freehand visual recognition and target-display nighttime contrast still need human approval.

[Focused results](../../Builds/Combat04Task02Final/validation.txt) · [Preservation audit](../../Builds/Combat04Task02Final/preservation-audit.json) · [Fountain from cave mouth](../../Builds/Combat04Task02Final/fountain-day.png) · [Restored brown at night](../../Builds/Combat04Task02Final/withered-night.png).

Human test: reopen Valley01 after recompilation; finish the cave normally and confirm the fountain is visible when the new line appears. Look away/turn back and verify the cue waits and speaks once. Check Withered colour, eyes and hit feedback at night. The previously approved Enter hold remains unchanged. Stop before Task03; no commit or push.


## Original Withered identity restoration — latest Task02 correction

Status: implemented, awaiting human playtest approval. The user's final correction retains **glowing red eyes**; the earlier brown-eyes request was superseded and was not implemented.

Reference: **Combat02Builder's original Dry bark recipe**, the existing **Assets/Prototype/Combat02/Dry bark.mat** and hollow-detail material, plus the early Combat03 **Glaring red eyes.mat**. Bark base colour=(0.27,0.225,0.16), smoothness0.05, emission0. These assets and all Combat02/Combat03 meshes/materials are byte-unchanged. Existing anatomy, cosmetic variations, animations, damage feedback, eye shader/material and combat values remain intact.

The recent runtime body emission/recolouring is disabled: **ValleyNightGuidance > Body Emission=0**. At that setting the component no longer clones, recolours or enables emission on enemy materials. Bodies use their original shared assets in daylight and night. Previous warm/cool-fill instructions above are historical and superseded by this restoration.

Night readability now uses two localized neutral point lights near the lake shore and first gathering spring, each with range18m and no shadows. They fade with the existing night transition; daytime, sun, sky, original three water/crystal lights and24 crystal shards are unchanged. **Environment Fill Intensity=16** is configurable under **Combat04 Task02 root > ValleyNightGuidance**. The two child objects are named **Original bark fill - lake shore** and **Original bark fill - first gathering spring**; positions/ranges can be tuned in the scene. Keep Body Emission0 when evaluating original material response. Restart Play mode after preset changes to replay the transition.

One existing runtime script changed: ValleyNightGuidance.cs. Valley01 adds two light objects and their references; no enemies, particles, colliders, water simulation, audio, input or progression changes. The tutorial skip and fountain cue are unchanged. New Editor utility: Combat04OriginalIdentity.cs. The sandbox is preserved. No commit/push.

**10 focused checks passed** with zero compiler errors/warnings. Verification checks the original recipe and actual material references, zero runtime material override, original brown runtime tint, all red-eye materials, damage-tint preservation, bounded shadow-free lighting, original water/crystal counts, enemy pool/stats and daylight reset. Captures use arranged idle poses at two gathering areas, not a human gameplay test. Night contrast under motion and on the target display still needs human approval; no measured FPS guarantee. Two added point lights have a rendering cost, but introduce no shadows or continuous collision queries.

[Focused results](../../Builds/Combat04OriginalIdentity/validation.txt) · [Preservation audit](../../Builds/Combat04OriginalIdentity/preservation-audit.json) · [Night shore](../../Builds/Combat04OriginalIdentity/pose-0-night.png) · [Night gathering area](../../Builds/Combat04OriginalIdentity/pose-1-night.png).

Task03's shove-rock introduction and other requested refinements are recorded in the existing queue, not implemented. Stop for human approval before starting Task03.
