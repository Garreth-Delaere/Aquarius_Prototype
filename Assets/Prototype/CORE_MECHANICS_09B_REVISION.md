# Core Mechanics09B Revision — unified manipulation and depth response

Implemented; awaiting human playtest approval. The horizontal-plane/adaptive-pitch experiment was rejected. No subsequent phase, commit or push.

## Start and controls

Stop Play Mode, let Unity compile and reopen `Assets/Scenes/Valley01.unity` **without saving the previously loaded09B scene over it**. The saved scene already has the revision. **Aquarius → Waterbending → Select unified controller** selects/repairs the established RMB/LMB/F/E controller. The rejected09B and water-comparison menus have been removed.

| Input | Freeform | Enemy selected |
| --- | --- | --- |
| Mouse X/Y | Guide water laterally/vertically and rotate camera normally | Identical water manipulation; camera tracks enemy |
| Scroll | Push/pull depth | Identical push/pull depth |
| RMB | Toggle acquisition/release | Same; release clears selection |
| LMB | Deliberately select an enemy | Immediately release selection |
| F | Complete progressive freeze, or melt aimed ice | Same; freezing clears selection |
| E | Environmental interaction first, otherwise shove | Same |

Gourd acquisition, controls and HUD remain banked. Ctrl remains crouch; no camera-lock modifier or hold-RMB control was restored in Valley01.

## Implementation

`StreamManipulator` owns one persistent virtual yaw/pitch orientation, using ordinary mouse sensitivity. It is seeded for a new acquisition and reset for a new player life. Both selected and unselected manipulation integrate the same raw mouse inputs; target camera motion never rotates this orientation. Selecting/releasing a target changes no water guide, dynamics, resource or attack state. After disengaging, the camera resumes manual look from its current tracked orientation while the water preserves its existing direction. No stored mouse input is replayed.

`FirstPersonLook` restores independent pitch/yaw. `TargetDirectedBending` retains only deliberate selection, restrained marker, bounded camera tracking and invalid-target/range/obstruction safeguards. Gesture recognition, cubic attacks, enemy destination corrections, acceleration, automatic preparation/recollection and scoped combat concentration/extension restrictions have been deleted. `WaterStream` has no target-specific physics override. Target assist can be disabled without reverting RMB/F/E bindings.

F captures the physical guide and holds it during progressive freezing while ordinary look resumes. Existing collision, accumulated damage, durability, tactical freezing, trees and environmental objects remain authoritative. There is no direct damage or guaranteed hit.

## Scroll changes and tuning

Select **Player → StreamManipulator**:

| Setting | Previous | Revision |
| --- | ---: | ---: |
| Scroll Sensitivity |0.6m/normalized step|1m/step|
| Rapid Scroll Multiplier |none|up to3×|
| Rapid Scroll Window |none|0.18s|
| Scroll Motion Strength |no wheel contribution|1 maximum|

Slow isolated and fractional steps use base sensitivity. Consecutive same-direction steps within the window build gain, provided their step rate is high enough; a slow fractional wheel stream receives no burst gain. Three ordinary rapid notches request1+2+3=6m versus1.8m previously. A direction reversal clears the burst and immediately changes requested direction. Extremely large reported wheel deltas are capped at4 steps per frame, then existing depth bounds apply. Platform-specific Windows wheel normalization is preserved.

Depth remains bounded by **Minimum/Maximum Manipulation Distance** and **Close Depth Safety**: currently1.65–10m effective range. Full construction extension remains14m. Ordinary mouse sensitivity is on **FirstPersonLook → Mouse Sensitivity** (0.1°/pixel). Camera assist tuning remains **TargetDirectedBending → Camera Responsiveness / Maximum Camera Speed**, currently5 /85° per second, with the existing lower pitch cap.

A rapid depth gesture now contributes to the same physical motion-strength input as a mouse gesture. The existing follower therefore increases response from4.5 towards18.225 and guide speed allowance from12 towards36m/s at full strength, followed by droplet spring/drag, reversal braking and swept collision. The measured actual head velocity is lower. These are existing bounds, not new target-dependent boosts. No global spring/drag, head-responsiveness, damage or maximum-extension values were changed.

## Definitive Continuous B

`WaterAppearanceProfile` replaces the comparison component while preserving its GUID and all approved B serialized tuning. `WaterDropletRenderer` now has one held-water surface branch: Continuous B, using the exact existing B surface generator, material,768-triangle mesh and full B volume. Loose/grounded simulation droplets and bounded cosmetic spray remain.

Reference droplets, old ribbon, A and C comparison code/menu/validators are archived under `Archives/CoreMechanics09BRevision/`. The full incoming project is recoverable from `.checkpoints/CoreMechanics09BRevision/before.zip`. The former C setting used0.67 surface-volume fraction; definitive B uses1, matching the original B implementation. No new rendering technique was introduced.

Tune **WaterStream → WaterAppearanceProfile** for leading concentration1.55, fast head response1.3, reversal braking8, stop grace0.16s, recollection multiplier1.2, moving-tail follow2.5, tail taper0.48, visual smoothing0.25 and secondary intensity0.65. Existing WaterStream shape/follow/recollection settings remain. Historical renderer data fields required by earlier authoring helpers are hidden; they no longer select alternate rendering techniques.

## Focused validation

The incoming43-check09B baseline and its78-check09A preservation suite passed before the revision. **42 revised focused checks passed**, followed by **32 native Unity Play Mode checks** of contextual E, banked storage, environmental tree break/quantity, staged encounters, fountain interaction/rejuvenation/name reveal/completion, chapter restart, tutorial skip and bounded props. Logs and measurements: `Builds/CoreMechanics09BRevision/`.

Identical X/Y/wheel traces yielded matching world guidance with/without lock. Idle selection caused no automatic attack; selection preserved immediate guide and physical head position/velocity. Both manual axes, immediate disengagement, bounded tracking, obstruction, invalid targets, dialogue/death protection, RMB acquisition/release and F freeze/melt passed.

In the same settled native fixture, the previous0.6m/no-motion-strength response reached4.84m/s leading-water speed; the revision reached17.68m/s. Rapid forward input caused one genuine accumulated enemy contact through the existing sampling system, without synthetic water velocities or direct damage. Strong movement is not a guaranteed launch: delivered bulk, direction, obstructions and contact duration still matter.

Scripted mouse/scroll input produced approximately7.51m of ascending physical water with1.91m vertical extent, then progressive freezing and melting preserved all160 units. Native motor traversal was separately verified on an existing long sculpted ice bridge. This is scripted geometry/feasibility validation, not a human freehand ascent. Accumulated impacts, standard durability, directional launches and damage-free tactical freezing also passed their focused preservation checks.

The initial revised-run failures were test-fixture assumptions: reapplying look after positioning a melt aim, measuring a Z-directed ramp along X, and comparing an unsettled initial offset against a later settled one. Fixtures were corrected rather than changing the approved water simulation to meet them. Obsolete9A gesture/variant comparison tests are archived because they assert explicitly removed features; they are not current baseline failures.

## Human evaluation and limits

Please compare freeform/selected horizontal and vertical sweeps, short/rapid wheel gestures, withdrawal/reversals, manual curved strikes, elevated inspection, footholds and long ramps. Evaluate fatigue, consistency, camera comfort and actual contact satisfaction. Try lock/unlock while the water is away from the screen centre, and repeated acquisition/reset.

The virtual guide can intentionally move away from a tracked enemy and outside the camera view. On disengagement it is preserved rather than recentered; camera and guide may therefore point in different directions and mouse steering continues from that direction. Releasing/reacquiring reanchors the guide to the current view. This avoids teleportation and aim assistance but needs usability evaluation. Height is again controlled by manual pitch, so distant vertical adjustments have the ordinary angular sensitivity tradeoff. Actual water inertia/collision can keep the physical body behind the intended guide.

No gameplay FPS or physical-keyboard/freehand claim is made. Final human comfort, precise ramp traversal and wheel-device feel remain to be tested.

## Modified systems and recovery

Valley01: remove HorizontalWaterControl component; update serialized depth tuning; remove obsolete target fields/variant selector. The scene migration preserves every unrelated record. Runtime: StreamManipulator, FirstPersonLook, TargetDirectedBending, WaterStream, WaterDropletRenderer, renamed WaterAppearanceProfile, MechanicCues, WaterbendingEducation and WitheredEncounter. New Editor selection/validation helpers replace obsolete activation/comparison tools. README, historical status notes and development queue updated.

For exact rollback, restore scoped files from `before.zip` in an isolated copy with Unity stopped, including deleted scripts/metas and the scene. The checkpoint includes the rejected09B implementation and every comparison representation. Do not copy the full baseline over unrelated future edits. Await human approval before further development.
