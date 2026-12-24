# Return to Basics — Phase A.3

Phase A.2 is human-approved and preserved. Phase A.3 is implemented as an optional localized refinement, awaiting human playtest approval. Phase B and all other queued work remain paused.

## Recovery before changes

The complete incoming Assets, Packages, ProjectSettings and README were saved before experimentation: `.checkpoints/ReturnToBasicsPhaseA3/human-approved-phase-a2.zip`. Exact approved WaterCursorMotion source and metadata are also in `Archives/ReturnToBasicsPhaseA2/Assets/Prototype/Scripts/`, with an approval note. Existing checkpoints and archives remain intact.

## Localized approach segment

Phase A.2 started its shrinking circle as soon as the quiet gate elapsed, while the leading path was still approximately 1–1.6m short of the desired manipulation position in representative sweeps. Merely extending critically damped following would spend that incoming speed before circulation.

WaterCursorMotion now includes one short final-approach segment within its existing trajectory. It reaches the live world-space manipulation position before the first revolution; the projected reticle surface is not used as an arrival point. The segment matches the incoming tangent at its beginning, then matches the circle's position, tangent and geometric curvature at arrival. It joins the same arc-length table and decreasing speed timing. No waiting for near-zero speed, speed restart, second movement authority, force, spring or momentum reservoir was added.

The approved circle sampler, envelope, gesture plane, circulation side, broad radii and 3.5 diminishing turns remain. At arrival the initial circle centre sits one radius to the side of the destination; its centre offset eases towards that destination through the existing envelope. This lets the water pass through the intended position and continue beyond it before curling back. Approaches already within 0.25m retain A.2 directly. Renewed input and physical obstruction interrupt through the existing paths.

## Tuning

Approved settings are unchanged: maximum radius **2.2m**, maximum circle duration **7s**, **3.5 turns**, follow lag **0.14s**, minimum circulation speed **2m/s**, quiet gate **0.045s**.

Internal approach values: skip the segment within **0.25m**; blend the arrival tangent **65%** towards the destination within the gesture plane; allow up to **0.4s** additional path time, based on remaining distance divided by incoming speed. The representative energetic approaches took approximately **0.117s**; actual total duration grew by roughly 0.11s, leaving circulation duration effectively unchanged. No new Inspector settings were added.

The existing 192-sample table now includes the approach. There are no additional physics queries or particle simulations. This is not a measured gameplay performance benchmark.

## Focused validation

34 behaviour/arrival/interruption checks, 33 comparison assertions and 11 retained preservation assertions passed; Unity compilation passed. The Unity runner reports 35 checks because the 11 preservation assertions are wrapped as one group. Test inputs use native handlers and actual water simulation with a stationary player, without enemies. They are scripted checks, not human freehand approval.

The approved A.2 trajectory recordings are reused as the reference; fixture, physical simulation, input and scene sources were verified unchanged. A.3 recorded the physical leading droplet, the same fixed first-12-droplet centroid and the planned path every frame.

| Gesture | Actual leading-droplet distance before circulation, A.2 → A.3 | Speed carried through approach | First / second physical loop diameter, A.2 → A.3 |
| --- | ---: | ---: | --- |
| Horizontal | 1.64 → 0.20m | 14.87 → 14.06m/s | 4.27 / 3.21 → 4.30 / 3.08m |
| Upward | 1.09 → 0.28m | 9.77 → 9.25m/s | 2.83 / 2.01 → 2.85 / 1.95m |
| Diagonal | 1.06 → 0.26m | 9.71 → 9.21m/s | 2.91 / 2.16 → 2.90 / 2.11m |

The corresponding fixed-centroid arrival distances were approximately 0.06–0.07m. The outer leading droplet includes the retained physical lane offset. The path itself passed within 0.05–0.07m at the first sampled circle frame; the exact geometric join is at the manipulation position.

Actual heading changes around the circle join stayed comparable to A.2: horizontal 12.0° → 12.8°, upward 15.6° → 15.0°, diagonal 13.8° → 14.3° maximum per 60Hz frame above 1m/s. Initial planned radii remained within 0.02m of A.2 and both physical revolutions retained at least 90% of their approved breadth. These are local comparison statistics, not a guarantee of matching every gesture's instantaneous incoming curvature.

Rapid scrolling was already within arrival tolerance and followed the exact A.2 path. Calm precise guidance was also identical. Both approach and circulation interrupted smoothly on renewed input. Freezing during the approach captured all 160 units without waiting for arrival. Existing precise/circulating freeze, melt, RMB release, collision, dynamic extension/recollection and exact quantity assertions passed.

Evidence: `Builds/ReturnToBasicsPhaseA3/physical-trajectories.png`, before/after-trajectories.csv, comparison.json, comparison-validation.txt, after-validation.txt and regression.txt. Diameters measure maximum pairwise actual leading-droplet displacement within each angular revolution, not rendered water width. Plot uses the same scale for A.2 and A.3 in each panel.

## Limits and preservation

Human evaluation is still required: particularly whether the small extra approach feels satisfying and whether the approved circles remain recognizable. Existing small physical lane ripples remain; no mesh/lane repair was attempted. Collisions can interrupt the approach or circle, preserving support and obstruction handling. Extremely unusual approach directions are not exhaustively tested; the scoped approved source and full checkpoint make reverting this optional experiment straightforward.

Only WaterCursorMotion.cs changes runtime behaviour. WaterStream, StreamManipulator, depth smoothing, dynamic extension, physical collision code, camera, inputs, quantities, rendering, combat, companions and scene assets are byte-preserved from the approved checkpoint. One Editor-only test recorder and the common validation entry were added/updated. No commit/push or subsequent queued feature.
