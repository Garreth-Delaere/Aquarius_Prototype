# Terrain 03B — Movement integrity and collision geometry

Implemented 14 December 2026. Automated validation passed; awaiting human playtest approval. Terrain 03C has not begun.

## Confirmed cause

Arranged input against native CharacterController collision reproduced repeated-Space scaling without ledge assistance: an 85-degree face gained 25.707m in ten seconds. The old motor accepted native isGrounded / CollisionFlags.Below as jump permission regardless of the surface normal. It refreshed coyote time from those contacts and also consumed buffered jumps on Below alone. Its broad sphere probe accepted normals down to y=.17 (about80 degrees), and the steep-contact branch explicitly allowed another jump. These were movement permission defects, not evidence that the whole rock collision system needed rebuilding.

Ledge assistance also had no catch-per-jump budget and used only one downward landing sample. These were additional ratcheting / tiny-destination vulnerabilities; they were not required to reproduce the primary exploit.

## Localized correction

- Separate contact information from qualified walkable support. Native Below alone cannot restore jumping, buffered jumping, coyote eligibility or directional dodges.
- Verify actual downward surface normals and a small support footprint across both horizontal directions. Adjacent coplanar colliders can contribute; pin-sized terrain protrusions cannot.
- Check broad ledge-edge support at the rounded capsule's real contact when the centre has not crossed the edge yet. Reject overhead surfaces as foot support.
- Lift the nonalloc sphere probe outside irregular geometry and retain verified solid-ice edge support. Player-created ice is intentionally more permissive than accidental terrain pins; real ice normals must still be walkable.
- Disable native step climbing while airborne. Preserve approved movement speeds, jump height, gravity, buffering, coyote duration and air steering.
- Permit one ledge catch per jump; retain rise/reach, full trajectory/headroom checks, obstruction cancellation and bounded recovery.
- Ground reset/revival clears cached support. Defence keeps its inputs, cooldowns and animations, using the same real grounded permission.

## Collision geometry

No scene or collider assets are changed. Position-welded topology/degeneracy and visual/collision vertex comparisons audit the existing44-triangle valley rock meshes. They already use native mesh cleaning and colocated-vertex welding. Wholesale decimation or convexification would noticeably change their silhouettes and walking boundaries without addressing the reproduced cause. The watershed terrain, cave, three lakes, source network, landmarks and approved MVP checkpoint are preserved.

## Tuning

Select the existing player in Valley01, then **First Person Motor → Ground support integrity**:

| Setting | Initial value | Purpose |
| --- | ---: | --- |
| Terrain support radius | .14m | Small terrain/ledge footprint; two horizontal directions must have coherent support. |
| Ice support radius | .08m | Centre/landing footprint for intentional ice; verified rounded edge contacts remain usable. |
| Slope limit | 55 degrees, unchanged | Ordinary terrain walking limit. Native collision gets only a .1-degree numerical margin at the exact boundary. |
| Guided climb threshold | 65 degrees, unchanged | Existing ordinary ice collision tolerance remains max(terrain limit, threshold+2). Archived guided/sliding experiments are not enabled. |
| Jump height / walk / sprint | 1m / 3 / 5.5m/s, unchanged | No global movement nerf. |
| Jump buffer / coyote | .15s / .12s, unchanged | Existing timing forgiveness on genuine support. |
| Ledge maximum rise / reach | 1.45m / 1m, unchanged | Existing forgiving catches and interrupted-climb safety. |

Existing **Player Ledge Climb → Draw climb debug** remains available for capsule, candidate, trajectory and contact-normal gizmos without additional runtime collision queries.

## Validation and limitations

- Native repeated-Space cases at30/60/144Hz on65/78/85-degree faces, with assistance enabled and disabled: pass. At60Hz, the85-degree peak changes from25.707m to1.035m over ten seconds (one jump, no mantle); retreat returns to ordinary ground.
- Four approaches to each of three real valley mesh copies (attached buttress shoulder, short spire, west ridge), using their original scale/rotation: pass; no height ratchet and retreat remains controllable.
- Flat walk/sprint cover9m/16.5m over3s; ascending30/45/55-degree and descending30/45-degree movement, stable support after stopping: pass. Parameters are unchanged.
- Tiny isolated support / pin mantles rejected; broad ledges, coplanar seams beside walls and real walk-off coyote jumps: pass.
- Existing buffered-jump30/60/144Hz, ice landing, reset, interrupted climb, concave corner,50-degree/narrow ledge and expiring/intersecting ice cases: pass.
- Sixty44-triangle valley rock colliders: closed positional topology, zero degenerate triangles, zero visual/collider vertex deviation. No collider replacement needed.
- Updated legitimate gully/buttress/ascent/descent water routes, water-source access/accounting, cave sequence, fountain ascent/ending, combat/dodge/knockdown/nightfall/retry regression chain: pass. Final full batch run exits0.
- Player-only movement samples are roughly.01–.03ms per step in the native/editor fixture. Extra queries are short, nonalloc and bounded; no queries are added per enemy. This is not a rendered FPS comparison.
- Actual Unity Play Mode: intentional fountain E, complete rejuvenation, Umi reveal, chapter completion, scene restart and tutorial skip after restart pass. Native frame/physics progression with programmatic interaction/positioning, not physical keyboard or human freehand. [Play Mode results](../../Builds/Terrain03B/playmode-smoke.txt).

Raw artifacts: [movement validation](../../Builds/Terrain03B/validation.txt), [before](../../Builds/Terrain03B/before.txt), [after](../../Builds/Terrain03B/final-ramps.txt), [real rock contacts](../../Builds/Terrain03B/rock-contacts.txt), [mesh audit](../../Builds/Terrain03B/mesh-audit.txt), [preservation](../../Builds/Terrain03B/preservation.txt).

One old buttress regression shape ran through the steep rock face: the native trace showed a roughly60-degree rock surface above the ice surface. The old test passed by re-jumping from rock contact. Its arranged water shape now has a .9m upward curve over the same unchanged rock, using the same paid water and existing maximum length. The descending-rim fixture also now begins ice beneath the player (.25m lead / -.15m lift), rather than assuming jump eligibility on the unwalkable rim; the measured initial support is false, with normal.y=.54. Both revised shapes traverse successfully without restoring wall-jump permission. This is a test-fixture correction, not a new game mechanic or scene route. The original failing trace is retained in .checkpoints/Terrain03B/embedded-ice-fixture.txt.

Tests use native Unity physics and arranged inputs/shapes. They are not human freehand playtesting or rendered FPS measurements. Historical Rock15 exact-pose validation remains unavailable on the already-approved baseline; comparable irregular/concave/obstructed-climb tests are used and documented separately. Existing inactive-enemy Move warnings from old fainting fixtures must be distinguished from new failures.

## Modified files

Runtime: `Scripts/FirstPersonMotor.cs`, `Scripts/PlayerLedgeClimb.cs`, `Scripts/PlayerDefence.cs`. Editor: new `Editor/Terrain03BValidation.cs`; only the two arranged water-shape fixtures and tracing in `Editor/Terrain03Validation.cs` change. This report, root README and development queue are updated. No scene, material, terrain, water simulation, enemy or population assets change.

## Human playtest

1. Walk/sprint up and down ordinary terrain; check jumps, buffering, coyote time and Shift+A/D/S+Space dodges.
2. Repeatedly press Space into steep valley rocks and seams. Confirm no upward ratchet and that retreat/strafe remains controllable.
3. Jump onto real broad and narrow ledges. Confirm natural catches and no repeated catch up a wall from the same jump.
4. Sculpt ice footholds, ramps and curved paths; traverse their edges, melt/reclaim and retry. Test the original cave sequence and final fountain ascent.

Preservation checkpoint: .checkpoints/Terrain03B/before.zip. Approved MVP remains .checkpoints/Terrain01/before.zip. No commit/push. Stop for human approval before Terrain03C.
