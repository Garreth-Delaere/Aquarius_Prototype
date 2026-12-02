# Guided Traversal 02 — awaiting human playtest approval

Guided Traversal 01 and Refinement Queue 01 Tasks 01–08 are human-approved. This iteration adds construction readability/feedback and one mandatory onboarding chamber. No further valley development is authorized until this iteration is approved. No commit or push.

## What changed

- **Construction lead:** inspected the approved 1.6m value; now 2.65m in Valley01 and PillarCourse. The initial continuity guard accommodates this lead. Movement, steering formula, slope limit18°, step threshold0.55m, section price12, support/collision builder and global capacity remain unchanged. Actual-motor flat/up/down/turn checks pass. The greater lead is still subject to human steering/readability approval.
- **Feedback:** a single bounded decorative particle system sends water from the player's near-hand view towards the actual successful construction front. Motes converge, shrink and lighten using the existing particle material; a cyan gathering marker distinguishes the live front. Existing crackling audio now also reacts to successful guided commits. Release, failure, depleted funds and blocked input stop new effects; remaining motes expire. No resource units, fluid solver, Rigidbody, collision query or usable water is created by feedback.
- **Chamber:** new hierarchy **Guided Traversal 02 - Spire chamber**, after the approved ascent and before the original cave exit. Roughly12m across, tall faceted walls/roof and a broad6.8m central spire obstruct the direct diagonal route. A ~7.1m quarter-turn ascent rises from entrance2.65m to exit4.5m in tutorial coordinates. A lower1.65m recovery floor and separate west retry slope allow another attempt. The return corridor reconnects before the unchanged gourd ledge and valley reveal. The old ascent-to-mouth shortcut is visibly sealed with stone; no invisible progression wall prohibits creative alternatives. A continuous lightweight backing mesh closes sightlines between reused irregular wall rocks.
- **Water:** three registered, accessible finite puddles, each allowing three normal160-unit draws. Each has a cloned ceiling trickle. No gourd grant, infinite new supply, change to draw size or global capacity. Scripted curved crossings used120–144 units from one held draw, leaving16–40 units; failed attempts have nine new-source draws available in total, plus surviving reusable water under existing rules.
- **Spirit:** the requested one-time instruction uses the existing dialogue interface and Space/Enter controls. The spirit waits for acknowledgement/skip, flies around the spire via one authored departure marker, then waits above the elevated destination. Arrival completes the encounter and restores ordinary exit progression. No demonstration path or repeated hint. Reset clears encounter state.
- **Sandbox:** the same decorative construction feedback and lead apply in PillarCourse; no cave/narrative gate is added there.

## Settings

Select **Player > Stream Manipulator > Guided traversal - hold F**:

| Setting | Default | Effect |
| --- | --- | --- |
| Guided Look Ahead |2.65m|Distance of new ice ahead of feet; larger values expose more front but widen tight turns.|
| Guided Step |0.55m, unchanged|Movement between paid commits.|
| Guided Slope Limit |18°, unchanged|Allowed inclination.|
| Guided Water Per Section |12, unchanged|Held-first, then acquired reserve funding.|

Select **Player > Guided Construction Feedback**:

| Setting | Default | Effect |
| --- | --- | --- |
| Maximum Motes |24|Particle cap; restart Play Mode after changing this allocation.|
| Motes Per Second |32|Flow density.|
| Flow Lifetime |0.45s|Travel/dissipation time.|
| Mote Size |0.065|Decorative particle size.|
| Front Linger |0.28s|Activity window after a successful section.|
| Water Material / Ice Material / Mote Mesh |Reused assets|Particle/front appearance.|

**Player > Player Sensory Feedback > Freezing Volume / Freezing Fade** tune the reused sound. **Guided Traversal 02 - Spire chamber > Guided Traversal Chamber** exposes invitation/arrival bounds and companion markers. Child Transforms position the takeoff, spire, destination, recovery and return route. Each **Finite chamber puddle - three draws > Water Source** exposes Limit Draws and Draw Limit. Editing room geometry also requires moving corresponding invitation/arrival/companion markers; it is authored scene geometry, not a runtime generator.

## Validation and evidence

[Focused results](../../Builds/Guided02/check.txt), [regressions](../../Builds/Guided02/regression.txt), [scene preservation audit](../../Builds/Guided02/preservation-audit.json), [recording notes](../../Builds/Guided02/movie.txt), [first-person recording](../../Builds/Guided02/chamber-guided.mp4).

Unity6000.3.26f1 compiles the changes. Scripted checks exercise the actual CharacterController/motor and ice collider pipeline: straight/ascent/descent/turn, held-only curved ascent, finite source draw, no pre-pickup storage, front visibility, stationary suppression, release/restart, held-first/mixed/rejected accounting, zero-funded failure, click-to-complete freezing and targeted LMB melt. Chamber checks cover entrance/headroom, safe retry slope, direct-route obstruction, exact dialogue, Enter skip, actual companion flight/wait, reunion, continuous walking through every return-corridor junction to the original mouth, exit progression and reset.

Existing shared-E/gourd/narrative/storage, close-sculpting/companion, ice continuity/inclination/lifecycle and cinematic/dialogue/rescue suites pass, including their30/60/144Hz fixtures. Two older fixtures were updated for the intentional new encounter: source registration now respects authored finite supplies; storage-only/old exit checks arrange completion of the separately tested new room. An initial old-exit storage failure was a fixture assumption, not accepted as a gameplay regression. No unresolved baseline failure was observed in the focused suites.

The8s recording uses arranged narrative/start state, one real finite-source draw, scripted W/F/camera inputs and the actual movement/collision path. It includes a curved ascent, release/pause, level construction/depletion and lookback, with captured freezing audio. It is **scripted feasibility evidence, not human freehand usability testing**. Decorative effects peak at15 live motes in this clip and reach zero after release; the cap is24. No extra gameplay water is used. Newly forming ice remains near the bottom of the view during steep upward aiming; the visible water flow helps communicate that front. Human judgement of lead distance, steering precision, visibility, sound and resource forgiveness remains outstanding.

## Performance and scope

One24-mote system plus one reusable marker per player; three additional16-particle leaks; reused rock/material assets, static colliders and three shadowless fill lights. No additional continuous physics searches or simulation of visual water. Ice mesh/collider commit cadence and accounting remain the approved implementation. No target-hardware FPS guarantee or before/after GPU benchmark is claimed; profile sustained ice creation separately from this bounded feedback pass.

Modified scenes: **Valley01**, **PillarCourse**. Runtime changes: **StreamManipulator**, **WaterStream**, **PlayerSensoryFeedback**, **CavernRescueOnboarding**, **WaterbendingTraversal**; new **GuidedConstructionFeedback**, **GuidedTraversalChamber**. New authored assets in **Guided02** contain the entrance/return apertures, connector floors and wall backing. Editor: **Guided02Environment**, **Guided02Check**; existing **StageDApplicationValidation**, **PortableWater01Validation** fixtures updated for the new route. Main scene merge preserves all unrelated serialized records byte-for-byte; see audit. Previous scripts/scenes are backed up under **.checkpoints/Guided02**.

## Human test

Reload Valley01. Complete the approved rescue and freeform water crossings, enter the new chamber, acknowledge the spirit's instruction, draw held water from the entrance puddle, then use W/F/mouse to ascend around the spire. Check front visibility and feel. Release/restart F, intentionally run out, fall to the recovery floor, use a lower finite puddle and retry the west slope. Reach the destination, follow the return corridor, collect the existing gourd and exit normally. Test LMB freeze/melt and sandbox F as well. Stop for human playtest approval before further work.
