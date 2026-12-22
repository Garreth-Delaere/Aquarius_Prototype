# Core Mechanics 10D-A — Continuous grasp and aim-driven combat

Implemented; awaiting human playtest approval. 10D-B and Water Research 01B have not begun.

## Controls and behaviour

Hold **RMB** over eligible environmental/loose water to acquire it; keep holding to guide and fight. Release relinquishes ownership through the existing physical release path, preserving droplets and velocity. Holding into an eligible source also acquires; no toggle, retention timer or stamina. **LMB has no water attack action**; dialogue confirmation and cursor capture retain their existing uses.

The approved soft spherical reticle is unchanged. An orange living target guides held water towards its continuously updated upper chest. Neither aiming nor target movement earns offensive power. Actual unassisted camera/depth/player guide movement, aligned with coherent physical water movement, remains necessary to generate power. Automatic resting-offset easing is excluded from that measurement. Meaningful new manipulation can now earn power while the water is assisted or returning; automatic trajectories cannot refill it.

The old calm directed drive floor has been removed. Assistance carries existing physical speed, current manual guide movement and finite earned momentum. Contact takes priority over a simultaneously lost aim latch. Follow-through takes its direction from actual velocity and collisions, with no prescribed vertical/sideways motion. The existing return continues towards the **live camera orientation, smoothed depth and distance-dependent resting offset**, never the player-body origin. Close resting bias remains +0.9m/-0.55m; distant water centres as previously approved.

After an attempt, another assisted strike requires fresh meaningful physical work. After impact, it must also finish follow-through and physically clear the previous enemy before rearming. Holding a fixed aim cannot repeatedly refresh power or the pursuit deadline. Freeform water contact still uses the existing collision/damage system; no direct damage calls or balancing changes.

**F** still commits complete progressive freezing of the actual controlled shape, or melts targeted existing ice. Releasing RMB after freezing leaves ice intact. A committed freeze also continues if RMB is released mid-sequence, preserving the approved single-press commitment. Keeping RMB down after completion does not automatically draw another body: release and grasp again. Idle ice highlighting and acquisition hints continue when RMB is up.

Existing contextual/H/onboarding instructions reflect hold-RMB and F. E remains interaction/shove; its old F fallback in non-directed StreamManipulator test scenes was removed to prevent a simultaneous shove/freeze. Gourd banking remains intact. No scene changes were needed.

## Settings

Stop Play Mode after compilation, reopen Valley01, then use **Aquarius → Core10D-A → Select grasp and aim controls**. Settings are on Player:

| Setting | Previous | Current |
| --- | --- | --- |
| Native ownership | RMB toggle | Hold RMB |
| Directed initiation | LMB | Valid soft aim latch while grasping |
| Calm directed speed floor | 16m/s | None; carried speed/current manual guide work |
| Automatic directed gesture floor | 0.25 | 0 |
| Follow-through minimum drive | At least 16m/s | Current physical/guide speed, decaying naturally |
| Maximum earned directed drive | 36m/s | 36m/s; existing physical cap applies |
| WaterMomentum preservation / decay | 1.5s / 0.9 per second | Unchanged |
| DirectedWaterMovement acceleration / steering | 80m/s² / 12rad/s | Unchanged |
| Range / pursuit deadline / follow-through | 20m / 3s / 0.2s | Unchanged |
| Follower response | 18 per second | Unchanged |

Reticle acquisition/release tolerances, chest offset, physical impact thresholds, water quantities, ordinary extension/recollection, depth acceleration, freeform dissipation, camera and Continuous B rendering remain unchanged. No new tuning fields or audiovisual assets.

## Focused validation

Unity 6000.3.26f1 compiled and ran **29 passing checks, zero failed groups** in an isolated copy. Evidence: `Builds/CoreMechanics10DA/validation.txt` and `traces.txt`. Repeat with `Aquarius.Prototype.Editor.CoreMechanics10DA.Validate` in an isolated batch editor; the method exits the editor when done.

Checks cover held Input System mouse states, release/reacquisition, inert LMB attack entry, freeform/depth manipulation, F progressive freezing/melting, post-freeze hold protection, weak/energetic guidance, fresh-work rearming, moving and airborne physical interceptions, contact/follow-through, an intervening solid barrier, live changing camera/depth return and release cancellation. All scenarios retain exactly160 water units through their relevant liquid/ice states.

At60Hz,20 seconds of stationary aim produced one weak assist and zero damage. An identical setup preceded by an energetic sweep produced one physical damage event (37 on the unchanged damage curve), with peak leading speed about29m/s versus5.7m/s. Fresh physical manipulation then rearmed without a button press or timer. These are scripted feasibility checks, not a balance promise.

The Input System mouse-state checks dispatch the production input handler directly. They do not prove physical desktop input or focus/cursor gates. F edges were checked through the production handler rather than an Edit Mode keyboard-edge fixture, whose same-frame `wasPressedThisFrame` did not advance like a real Play Mode frame. Human freehand control, directional strike feel, group pressure and construction comfort remain to playtest; no FPS or recording claim.

A repository-wide whitespace check reports an existing trailing space in Valley01.unity; the scene is byte-identical to the incoming checkpoint and was preserved.

## Files, preservation and recovery

Runtime: StreamManipulator, DirectedWaterMovement and WaterMomentum; control text in FirstPersonLook, MechanicCues, WaterbendingEducation, EnvironmentalOnboarding, WitheredEncounter and WaterStream; PlayerDefence's legacy binding conflict. Editor: CoreMechanics10DA focused checks/selector and CoreMechanics10C validation entry. README, roadmap and queue updated. Scenes, models, materials, audio, damage code and renderer assets unchanged.

Recoverable incoming checkpoint: `.checkpoints/CoreMechanics10DA/before.zip`. Previous toggle/click controller, director and momentum source plus metadata: `Archives/CoreMechanics10DA/Assets/Prototype/Scripts/`, outside Unity's Assets compilation. Historical `TryDirect` remains inert only so old Editor fixtures compile; obsolete toggle assertions are not current validation.

Await human approval. Suggested playtest: grasp continuously, sweep hard into an orange target, change camera/depth during return, try a weak stationary aim, then sculpt and F-freeze a precise shape. Report whether aiming feels continuous, whether release is predictable, and whether rearming feels natural. No commit or push.
