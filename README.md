# Aquarius Prototype

Current playtest: [Farhan Task 01](Assets/Prototype/FARHAN_TASK_01.md), awaiting human approval. Stranded water detaches without losing physical units, separated clusters no longer produce stretched ribbon bridges, and jumping/holding into steep walls no longer produces endless landing dust or persistent wall sticking in the reproduced cases. Approved cursor following is unchanged.

Reopen the scene after compilation. Focused integrity, freeze/melt, collision, contact-damage and native jump/wall tests passed. [Development queue](Assets/Prototype/FARHAN_PLAYTEST_QUEUE.md): Tasks 02–10 remain pending. Recovery checkpoint preserved; no commit/push.

Earlier iteration notes follow:

Current playtest: [Return to Basics — Phase A.3](Assets/Prototype/RETURN_TO_BASICS_PHASE_A_3.md), awaiting human approval. The approved A.2 is recoverably preserved. A short final approach reaches the manipulation position before its broad, diminishing circles, without stopping and relaunching. Maximum radius 2.2m, duration 7s and 3.5 turns remain.

Stop Play, compile and reopen the scene. **Aquarius → Return to basics → Select cursor guidance** selects the settings. Scripted actual-water arrival, curvature, interruption and preservation checks passed. Calm following and the tested scroll path are unchanged. Phase B and all other queued work remain paused. No commit/push.

Earlier iteration notes follow:

Current playtest: [Return to Basics — Phase A.2](Assets/Prototype/RETURN_TO_BASICS_PHASE_A_2.md), awaiting human approval. Incoming vertical/diagonal gestures now enter a stable gesture-aligned circle, without a short bend into the horizontal plane. First revolutions are broader: maximum radius 2.2m, duration 7s; 3.5 turns, 0.14s lag and 2m/s threshold unchanged.

Stop Play, compile and reopen the scene. **Aquarius → Return to basics → Select cursor guidance** selects the existing settings. Scripted actual-droplet comparisons, freezing, collision, recollection and quantity checks passed. The inherited brief circular-fixture droplet reversal remains documented. Recovery checkpoints preserved; subsequent work paused. No commit/push.

Earlier iteration notes follow:

Current playtest: [Return to Basics — Phase A.1](Assets/Prototype/RETURN_TO_BASICS_PHASE_A_1.md), awaiting human approval. Phase A is approved. Larger, longer diminishing circles now join directly from incoming movement without a pre-entry stop. Calm following is unchanged.

Stop Play, compile and reopen the scene. **Aquarius → Return to basics → Select cursor guidance** selects the existing settings. Maximum radius 1.1m, duration 4.2s, turns 3.5; lag 0.14s and minimum speed 2m/s unchanged. Focused scripted comparisons and preservation checks passed. Phase B remains pending. Recovery archives preserved; no commit/push.

Earlier approved baseline notes follow:


Current playtest: [Core Mechanics10B — directed water movement](Assets/Prototype/CORE_MECHANICS_10B.md), awaiting human approval. LMB snapshots the current aimed physical surface and guides the existing water body towards it; no camera lock remains. Camera movement stays ordinary, and water physically returns to its approved bottom-right guide after arrival/timeout. RMB releases, F freezes actual in-flight geometry, and another click redirects immediately. Early projected sphere, orange enemy validity, scroll, E, Continuous B and banked storage remain.

After compilation reopen Valley01. **Aquarius → Core10B → Select directed water movement** selects/repairs the setup. Tune **Player → DirectedWaterMovement**: range20m, response8, convergence speed12m/s, arrival0.18m, timeout3s, return response8.42 directed,28 preservation and32 native Play Mode checks pass. These are scripted checks; human targeting/flow/return comfort remains to evaluate. Previous target lock is recoverably archived.10C has not begun; no commit/push.

Earlier approved baseline notes follow:


Current playtest: [Core Mechanics10A Minor Revision](Assets/Prototype/CORE_MECHANICS_10A_MINOR.md), awaiting human approval. The approved projected sphere is available from the opening before powers, with targeting permissions checked separately. It replaces the static crosshair in all six existing playable first-person scenes. Water rests at the previous bottom-right0.9m/-0.55m offset; the aiming ray stays camera-centred and post-lock guide alignment remains fixed. No water dynamics, camera rotation, material/shader or reticle appearance changes.

After compilation reopen Valley01 and play the opening without skipping, then verify resting water and post-lock recovery after powers.21 focused,22 reticle/alignment,42 controller and32 native Play Mode checks passed. [Settings, evidence and recovery](Assets/Prototype/CORE_MECHANICS_10A_MINOR.md).10B has not begun; no commit/push.

Earlier10A implementation notes follow:


Current playtest: [Core Mechanics10A — guidance alignment and projected aim sphere](Assets/Prototype/CORE_MECHANICS_10A.md), awaiting human approval. Post-lock guide divergence is resolved experimentally by a bounded quiet return; active input pauses it. Valley01's old right/down resting bias is disabled. A small translucent3D sphere projects onto the first aimed surface, with slight visual lag and orange valid-enemy indication. Marker-only overlay keeps it visible over held water; LMB uses the current shared surface query. No directed attacks or new water simulation.

Stop Play, compile and reopen Valley01. **Aquarius → Core10A → Select guidance and reticle** selects/repairs the setup. Tune **StreamManipulator → Unlock Alignment Delay/Speed** and **WaterAimReticle → Sphere Radius, Visual Lag, Maximum Lag Degrees and colours** on Player.22 focused,42 controller regression and32 native Play Mode checks passed; human comfort/readability remains to evaluate. [Expressive Water Combat roadmap](Assets/Prototype/EXPRESSIVE_WATER_COMBAT_ROADMAP.md):10B and later tasks are pending. Full incoming checkpoint: `.checkpoints/CoreMechanics10A/before.zip`. No commit or push.

Previous controller iteration follows for context:


Controller baseline: [Core Mechanics09B Revision — unified manipulation and responsive depth](Assets/Prototype/CORE_MECHANICS_09B_REVISION.md), implemented and awaiting human approval. Ordinary independent mouse look is restored. Mouse X/Y manually steer water in both freeform and enemy-selected states; scroll pushes/pulls depth. LMB now assists only the camera. RMB toggle, F freeze/melt, E interaction/shove and banked storage remain.

Scroll base0.6→1m/step, rapid same-direction input builds to3× with bounded physical response. Continuous B is the definitive water surface; prior variants and the rejected horizontal/adaptive camera experiment are recoverably archived.42 focused checks and32 native Play Mode checks pass. Scripted inputs are not human freehand or a gameplay FPS benchmark.

Stop Play, compile and reopen Valley01 without saving the old loaded09B scene over the revision. **Aquarius → Waterbending → Select unified controller** selects the current setup. Tune **Player → StreamManipulator** for depth, **TargetDirectedBending** for camera assistance and **WaterStream → WaterAppearanceProfile** for retained B shape/dynamics. Checkpoint: `.checkpoints/CoreMechanics09BRevision/before.zip`. No subsequent phase, commit or push.

Latest local playtest: stronger floating-ice bobbing and stationary floor/wall-connected ice. The gradient attempt was reverted after visible rendering artifacts; the original water renderer is restored. See `Assets/Prototype/READABILITY_AND_CONNECTED_ICE.md`.
Latest local playtest: gentle ice bobbing, a smaller spherical resting cloud, and closer fast-gesture head tracking. See `Assets/Prototype/WATER_FEEL_POLISH.md` for tuning and three separate checks.
Current feel iteration: slow guidance gathers a short water shape; quick gestures leave a stretched, curved stream that can be frozen during motion. See `Assets/Prototype/FOLLOWING_STREAM_TAIL.md` for tuning and the focused playtest.
A first-person Unity prototype exploring water sculpting and freezing as traversal tools.

## Open the project

1. Install **Unity 6000.3.26f1** through Unity Hub.
2. Clone this repository and add its root folder as a project in Unity Hub.
3. Open it and let Unity restore packages and import assets.
4. Open `Assets/Scenes/Valley01.unity` for the current prototype. `PillarCourse.unity` remains the sandbox.
5. Press Play.

The project uses the existing Universal Render Pipeline and Unity Input System. No extra fluid-simulation package is required.

## Controls

- WASD: move; Left Shift: sprint; Left Ctrl: crouch.
- Mouse without water: ordinary look. Space: jump (buffer and coyote grace).
- While controlling water: mouse X/Y guide water horizontally/vertically; ordinary look remains independent. LMB tracks an enemy without changing manipulation.
- Press RMB over source/loose water to acquire it; press again to release.
- Mouse wheel while controlling water: push/pull depth; rapid steps are stronger.
- LMB: select/release a Withered while controlling water; horizontal mouse swipes guide offensive arcs.
- F: complete progressive freezing of held water; otherwise melt targeted ice.
- During dialogue: tap Space for the next line; hold Space for one second to skip the conversation. Hold Enter for one second anywhere in onboarding to skip the entire tutorial.
- E: contextual interaction first, otherwise physical shove in Valley01; no damage or water cost.
- Shift + A/D/S + Space: grounded sidestep/backstep after the defence unlock; forward W (including W+A/D) remains a sprint jump. No invulnerability.
- H: toggle the learned-controls reference in Valley01.
- Gourd pickup/storage/HUD: temporarily banked.
- Q: inactive while the gourd is banked.
- Press RMB again: drop liquid water. Portable storage is currently banked.
- R: reset player; Backspace: clear water/ice; Escape: release cursor.

PillarCourse retains its existing sandbox controls. The revised scheme above applies to the active Valley01 experiment; Ctrl is crouch, with no bending camera lock.

## Current playtest

The earlier thin-particle stream and ice geometry are preserved. The stream tail follows the player's guidance instead of staying anchored to its source. Independent frozen structures, selective melting and released-water reuse remain supported.

See `Assets/Prototype/FOLLOWING_STREAM_TAIL.md` for the focused playtest and `Assets/Prototype/README.md` for earlier milestones. The finite-volume/fire experiment is banked locally and is not part of this version.

## Version control

Commit `Assets` (including `.meta` files), `Packages`, and `ProjectSettings`. Unity regenerates `Library`, `Temp`, and other ignored folders on each computer. Keep assets and their `.meta` files together when moving or renaming them.

Local checkpoint archives and personal editor settings are excluded. After each small, tested change, save a commit with a short description so earlier iterations remain easy to recover.


Earlier combat foundation: [Combat05A — liquid-first combat](Assets/Prototype/COMBAT_05A.md); subsequent approved tuning is documented in Terrain04C.
