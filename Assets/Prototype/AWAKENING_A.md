# Awakening A - Natural cave and optional head bob

Status: implementation complete, awaiting human playtest approval. Authorized scope: natural cave redesign and first-pass walking/sprinting head bob. The original sandbox and outdoor valley are preserved. No commit or push.

## Open and play

Let scripts import, then reopen **Aquarius > Awakening A > Open Natural Cave** (the saved **Assets/Scenes/Valley01.unity**). **Aquarius > Exploration 01 > Open Valley** opens the same scene. Reopening is necessary if the Editor still has the earlier scene version loaded. The sandbox remains **Aquarius > Open Pillar Course**, with no head-bob component added there.

Start from the unchanged spawn. Walk/sprint into the widened chamber, jump the low fallen stone, climb the raised stone shelf, then walk around either side of the chamber-mouth outcrop. Acquire water from the natural pool, experiment with depth/sculpting/freezing/melting, and build your own way up the 2.8 m exit. The elevated terrace still overlooks the unchanged valley and landing pond.

## Cave changes

The rectangular walls, flat corridor roofs, wooden-looking training obstacles and grass practice floor are replaced with a faceted low-poly rock shell, varying ceiling heights, earthy stone/dirt floor, bevelled fallen stone and broad rock shelves. The same jump/climb heights are retained: 0.6 m low stone, 1.55 m raised shelf, 0.75 m entry shelf and 2.8 m ice-required exit. The central traversal remains forgiving; the cave is a greybox, not finished cave art.

There are widened observation nooks on both sides of the early movement space, and a large rock at the water-chamber mouth with two walk-around approaches. It interrupts the direct sightline to the exit without creating a maze. The pool and surrounding floor remain unobstructed for water practice. The water room remains broad enough for alternate ice constructions. No lower chamber, scripted collapse, narrow prescribed ice route, companion or narrative gate was added.

The existing tutorial presenter, positional prompts, source identity, player spawn/reset and tutorial lifetime references are reused. Only its movement/water room bounds widen to cover the expanded spaces. There are no new progression triggers. The player can still independently discover and use the existing abilities. The experimental elemental/awakening narrative remains a premise, not implemented lore or dialogue.

Three shadowless point lights support readability inside the cave. Existing materials and the shared 44-triangle rock mesh are reused; eleven small baked meshes provide the shell, floor, shelves and exit. New geometry uses static MeshColliders and has no runtime generation or per-frame collision queries. The buried original southern cliff joins retain their boundary collision; their renderers are hidden under the existing terrain.

## Head bob and exact settings

Select **Player > First Person Head Bob** in Valley01:

| Inspector field | Default | Effect |
| --- | --- | --- |
| Enable Head Bob | On | Toggle for A/B playtesting; off smoothly settles to neutral |
| Vertical Amplitude | 0.018 m | Up/down translation; lower for comfort |
| Lateral Amplitude | 0.008 m | Sideways sway; set zero to remove lateral motion |
| Walking Frequency | 1.8 cycles/s | Vertical walking rhythm |
| Sprinting Frequency | 2.6 cycles/s | Faster rhythm at sprint speed |
| Blend Speed | 12 /s | Higher values follow/settle faster |
| Minimum Movement Speed | 0.1 m/s | Ignore tiny actual movement |
| Bending Amplitude Multiplier | 0.25 | Reduce translation while holding water; zero removes bob during bending |
| Camera Transform | Existing first-person camera | Assigned existing camera; no replacement camera or hierarchy |

The component observes actual horizontal displacement and the existing CharacterController grounded state. Holding movement against a wall does not generate bob. It smoothly settles when idle, airborne, climbing, cursor-released or unfocused. Sprint frequency blends according to actual speed. Camera rotation is never changed, and the capsule/motor/input are untouched. Reset immediately restores the baseline eye position on the next presentation step; disabling the component restores it immediately.

Bob translates the real camera, so the ray origin/visible water guide can shift slightly (at most about 5 mm with default held-water attenuation); it does not rotate aiming. Zero Bending Amplitude Multiplier is available if any residual movement affects feel. Baseline camera position is cached at initialization; author eye height outside Play Mode. Comfort and actual captured-device aiming need human validation.

## Geometry and tutorial settings

Select **Awakening A - Natural cave** in the Hierarchy:

- **Natural movement landmarks:** individual fallen stone, climb shelf and entry shelf Transforms; heights remain deliberately matched to approved movement. Changing them changes traversal difficulty.
- **Water chamber - natural ice-required exit:** central 2.8 m stone, side cliffs, lintel and reveal terrace Transforms. Keep enough capsule headroom above the exit, and preserve the water-required height.
- **Optional alcove outcrops:** individual Transforms, including the two-way chamber-mouth rock. MeshColliders follow their meshes/transforms.
- **Readability fill lights:** Light intensity/color/range. All three have shadows disabled.
- **Cavern walls and varied ceiling / Natural stone floor:** baked meshes. Structural shape changes require mesh editing or the editor builder; there are no Unity Terrain brush or live generation sliders.

The pool remains **Onboarding 01 - Isolated starting area > Starting puddle - endless water**. Water Source settings govern supply; its surface child's Scale X/Z changes the visible/selectable size. The tutorial presenter remains on **Onboarding 02 - Movement and transition**. Player movement/climbing tuning and water feel/lifetime parameters remain in their existing components.

NaturalCaveBuilder is an explicit editor-only one-time migration and refuses to rebuild an existing authored cave. Opening the saved scene never regenerates hand edits. Both original onboarding group identities remain for references, although their former geometry children have been replaced. The saved Player Transform is authoritative for spawn/reset, not the marker alone.

## Validation

In the isolated Unity 6000.3.26f1 project:

- Existing valley checks pass: safe sheltered spawn, walking/sprinting/jumping, rock shelf catch, water-room entry, all eleven full 160-droplet source draws, movement-only exit rejection, generated-ice exit, prompt completion, actual terrace-to-pond drop, pond walk-out, cliff attempts, R and below-world reset.
- New head-bob checks pass at 30/60/144 Hz: bounded visible walking motion, idle settling, disabled A/B baseline, unchanged aim rotation and identical capsule travel. Jump/fall, blocked input, sprint, cursor release, held-water attenuation and reset checks pass.
- Both observation nooks are reachable and escapable. Both routes around the chamber-mouth rock pass. Five exit approaches reject movement-only bypasses and permit retreat. An actual new stone ledge catch completes with bob suppressed.
- Actual Play Mode lifecycle checks pass: Unity dispatches OnDisable and restores the camera immediately; automatic LateUpdate handles respawn reset. The batch Play Mode window was unfocused, so automatic walking presentation was correctly suppressed there. Visible motion was tested using explicit focused presentation steps; real focused Editor walking/sprint feel remains unverified until human playtesting.
- Existing original-scene jump-buffer, water offset, lifecycle, projectile, tutorial and real-rock climbing safety regressions pass. No old gameplay code was changed for this stage.
- Five GPU URP captures were inspected: spawn cavern, observation nook, movement shelf, water chamber and preserved valley reveal; no shader-error pixels. No polished art claim is made.
- **195 protected outdoor serialized objects/components are byte-identical**, including terrain, landmarks, scattered rocks, outdoor sources and markers. All existing gameplay scripts, sandbox scene and Build Settings are byte-identical to the pre-stage checkpoint. Only Valley01 gains the new head-bob component and cave migration.

Reusable checks: **Aquarius > Awakening A > Validate Cave And Head Bob**, **Capture Cave Previews**, plus the existing **Exploration 01 > Validate Valley Blockout**. Save scene edits before invoking editor validation; interactive tools restore the previous scene setup afterward. Detailed reports are under **Builds/AwakeningAPreview**.

## Performance

Active Valley01 geometry is **9,340 triangles**, up from 8,816 (+524, about 6%). It has **41 active colliders including the player**, down from 52. Three shadowless point lights are added. There are no additional fluid particles, physics queries or runtime cave scripts. The head-bob component performs simple vector/float math and existing state reads, with no physics calls or per-frame managed allocations introduced. An idle Editor microbenchmark measured about **0.000213 ms per presentation step**; this is not a live frame-rate measurement.

Matched cave-spawn offscreen render-request CPU timings (same URP settings, 1440x900/FOV75, ABBA order, 30 warmups/80 samples, RTX 5070 Laptop):

| Pass | Median | p95 |
| --- | --- | --- |
| Previous cave A1 | 0.968 ms | 2.974 ms |
| Natural cave B1 | 1.031 ms | 1.212 ms |
| Natural cave B2 | 1.012 ms | 1.213 ms |
| Previous cave A2 | 1.168 ms | 1.373 ms |

These are CPU submission timings including editor/driver costs and possible GPU waits, not GPU frame times or live FPS. They show similar submission cost under this fixture, with variability; they do not establish acceptable real gameplay FPS. Compare the new and checkpoint versions at identical resolution/quality and matching water/ice counts during human playtesting. Existing accumulated-ice costs remain unchanged.

## Human approval checkpoint

1. Reopen Valley01 and play from spawn. Check that the cave feels less fabricated, progression is readable and both observation nooks feel optional.
2. Jump and climb the natural stones; walk around either side of the chamber-mouth rock. Try odd corners and retreat after failed catches.
3. Draw/guide/scroll, release/reclaim, freeze, walk on ice and melt. Construct your own exit, including imperfect shapes and ice expiring during a climb.
4. Assess head-bob comfort while walking/sprinting, stopping, jumping/climbing and bending. Compare Enable Head Bob on/off; try Bending Amplitude Multiplier=0 if needed.
5. Verify the full valley reveal, pond drop/walk-out and resets; compare live FPS at matching settings.

No further stage will start before approval. Falling damage, safe water landings and falling-speed feedback remain the user's high-priority next proposal. Ambient awakening effects, faerie, collapsing bridge, gourd and landmark challenges remain separate approved iterations. The current pond is shallow geometry and has no damage-protection logic because damage is not yet implemented.

## Files

Added FirstPersonHeadBob.cs (+ meta), editor-only NaturalCaveBuilder.cs and NaturalCaveValidation.cs (+ metas), Assets/Prototype/Valley/AwakeningCave with eleven mesh assets (+ metas), and this report (+ meta). Modified Valley01.unity, README and the brainstorming backlog. Review images/reports are under ignored Builds/AwakeningAPreview. Pre-stage checkpoint: **.checkpoints/before-awakeningA-20261128-152859**. No commit/push.
