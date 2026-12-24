# Return to Basics — Phase A.2

Implemented; awaiting human playtest approval. The approved cursor-following foundation remains. No subsequent phase has begun.

## Localized change

Only WaterCursorMotion changes runtime behaviour. Phase A.1 matched the incoming tangent but used a short centre correction to bend the trajectory into a horizontal plane. The correction's changing curvature produced a hook even with continuous scalar speed.

The short connector is removed. The initial rounded revolution is tangent to the full 3D incoming velocity; its stable circulation plane includes the approach direction, with previous gesture turning as a fallback for nearly straight arrivals. Vertical and diagonal gestures therefore retain an appropriate plane instead of being bent into a horizontal circle.

The radius and centre offset ease towards the live guide over the whole settle, using the same smooth envelope. The envelope begins with zero first and second derivatives, avoiding a sudden centre correction at entry. This does not claim exact curvature matching to every possible incoming gesture. Existing arc-length timing carries the same incoming speed into the curve and reduces speed progressively. There is no new force, spring, momentum reservoir or steering authority.

## Revised tuning

| Setting | Phase A.1 | Phase A.2 |
| --- | ---: | ---: |
| Maximum Circle Radius | 1.1 m | 2.2 m |
| Maximum Circle Duration | 4.2 s | 7.0 s |
| Circle Turns | 3.5 | unchanged |
| Follow Lag | 0.14 s | unchanged |
| Minimum Circle Speed | 2 m/s | unchanged |

The whole-trajectory radius envelope keeps the first two turns broader before gradually shrinking into the final subtle settle. Actual radius and duration remain speed dependent. Arc-length budgeting bounds radius to the available incoming speed and duration; a larger circle does not launch the water faster. The 0.045-second quiet gate is unchanged. Renewed input uses the existing follow path with current position and velocity.

After compilation, stop Play Mode and reopen the scene for new defaults. Use **Aquarius → Return to basics → Select cursor guidance**, then WaterStream → Cursor Motion. No scene assets or serialized overrides were changed.

## Focused validation

Identical native input-handler sequences ran in isolated Unity against the actual Phase A.1 source and the revised source. The player stood still, without enemies. Physical leading-droplet positions and a fixed first-12-droplet centroid were recorded every frame, alongside the guide path. The earlier LeadingMotion sample can change membership, so it was replaced in the test recorder with fixed physical identities. No production sampling code changed.

Compilation passed. 20 behaviour/resumption checks, 16 physical trajectory comparisons and 11 retained preservation assertions passed. The Unity runner shows 21 passes because the 11 preservation assertions are wrapped as one group. Every energetic prescribed path kept its incoming speed at entry, decreased speed throughout settling and stabilized; calm following introduced no circle. Precise and circulating freezing, exact 160-unit melting, release, collision and dynamic fast/slow recollection passed.

| Scripted gesture | Leading-droplet first revolution diameter, A.1 → A.2 | Second revolution diameter | Maximum entry heading change per 60 Hz frame |
| --- | ---: | ---: | ---: |
| Horizontal | 2.22 → 4.27 m | 1.53 → 3.21 m | 65° → 12° |
| Vertical | 1.19 → 2.83 m | 0.67 → 2.01 m | 89° → 16° |
| Diagonal | 1.36 → 2.91 m | 0.74 → 2.16 m | 77° → 14° |
| Scroll | 0.59 → 1.36 m | 0.24 → 0.85 m | 24° → 20° |

Heading/curvature statistics use actual leading-droplet displacement in the first second around entry, excluding samples below 1 m/s. Diameters are maximum pairwise physical displacement within each angular revolution, not rendered width. These are scripted feasibility/comparison results, not human freehand comfort claims or combat-force measurements.

See Builds/ReturnToBasicsPhaseA2/physical-trajectories.png, before/after-trajectories.csv, comparison.json, comparison-validation.txt, after-validation.txt and regression.txt. The plot projects actual leading-droplet motion into the incoming gesture plane, using the same scale for both versions within each panel.

## Limitations

The circular-gesture fixture retains an inherited two-frame physical leading-droplet reversal around handoff (about 176° peak in both versions), despite the planned path's smooth tangent. This is separate from the removed horizontal entry connector. Existing guide-history/lane geometry remains unchanged; no mesh/lane repair was added. Small final physical ripples remain visible even after the prescribed path becomes tiny. Environmental collisions can interrupt a broad circle, as intended. Human evaluation of larger vertical circles, longer duration and interruption comfort is still required.

## Preservation and recovery

Full incoming checkpoint: .checkpoints/ReturnToBasicsPhaseA2/before.zip. Exact scoped Phase A.1 source and metadata: Archives/ReturnToBasicsPhaseA1/Assets/Prototype/Scripts/. Earlier archives remain.

WaterStream, StreamManipulator, dynamic extension, depth acceleration, collision integration, inputs, quantities, combat, camera, rendering, scenes and companion systems are byte-preserved from the incoming checkpoint. Added one Editor comparison recorder and updated the common validation entry. No continuous combat, mesh repairs, target retention or other queued work. No commit/push.
