# Aquarius Prototype

Current iteration: [Core Mechanics08B — environmental destruction and Ctrl response](Assets/Prototype/CORE_MECHANICS_08B.md), implemented and awaiting human playtest approval. Core08A is human-approved. Fast Ctrl-locked gestures use independently tunable guide/head response and immediate inward reversals; ordinary bending and slow construction remain. No damage boost or water-rendering change.

Valley01 has18 responsive outdoor props and5 reusable brittle dead trees, using existing accumulated impacts, wood fragments and placeholder sounds. Trees break into5 bounded visual sections; the environmental pool allows8 sets/2 flying, with18-second expiry. Supported distant outdoor props can sleep without additional ground polling. The6 approved cave props and existing terrain/sources remain.

45 focused native checks and28 actual Play Mode checks pass, including original controls, water accounting, combat/freezing, real ice bridges, tutorial skip, fountain completion and restart. Matched fast target traces show about39% less Ctrl tracking error; ordinary traces match the prior baseline. These are arranged-input checks, not human freehand or gameplay FPS. Water Research01 is banked; Combat07 has not begun. No commit/push.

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
- Mouse: look and guide water; Space: jump (buffer and coyote grace).
- Hold RMB over a source or loose water: draw/pick up and guide it.
- Mouse wheel: adjust bending depth.
- LMB: initiate complete progressive freezing of held water; otherwise melt targeted ice.
- During dialogue: tap Space for the next line; hold Space for one second to skip the conversation. Hold Enter for one second anywhere in onboarding to skip the entire tutorial.
- F: physical shove in Valley01; no damage or water cost. Guided construction remains archived.
- Shift + A/D/S + Space: grounded sidestep/backstep after the defence unlock; forward W (including W+A/D) remains a sprint jump. No invulnerability.
- H: toggle the learned-controls reference in Valley01.
- E: contextual interaction/pickup; hold E away from interaction targets to refill/return water.
- Hold Q: draw/guide water from an acquired gourd.
- Release guiding input: drop liquid water.
- R: reset player; Backspace: clear water/ice; Escape: release cursor.

## Current playtest

The earlier thin-particle stream and ice geometry are preserved. The stream tail follows the player's guidance instead of staying anchored to its source. Independent frozen structures, selective melting and released-water reuse remain supported.

See `Assets/Prototype/FOLLOWING_STREAM_TAIL.md` for the focused playtest and `Assets/Prototype/README.md` for earlier milestones. The finite-volume/fire experiment is banked locally and is not part of this version.

## Version control

Commit `Assets` (including `.meta` files), `Packages`, and `ProjectSettings`. Unity regenerates `Library`, `Temp`, and other ignored folders on each computer. Keep assets and their `.meta` files together when moving or renaming them.

Local checkpoint archives and personal editor settings are excluded. After each small, tested change, save a commit with a short description so earlier iterations remain easy to recover.


Earlier combat foundation: [Combat05A — liquid-first combat](Assets/Prototype/COMBAT_05A.md); subsequent approved tuning is documented in Terrain04C.
