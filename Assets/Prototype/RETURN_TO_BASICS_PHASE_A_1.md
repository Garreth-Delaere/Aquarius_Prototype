# Return to Basics — Phase A.1

Phase A is human-approved. Phase A.1 is implemented and awaiting human playtest approval. Phase B has not begun.

## Localized change

WaterCursorMotion remains the single ordinary leading-path authority. Its former approach gate braked nearly to rest before launching the circle connector, creating a second acceleration. Circulation now joins directly from the incoming position and velocity. A bounded centre connector matches that tangent and blends into the same shrinking horizontal circle. Arc-length timing carries the entry speed forward and progressively lowers it to rest; no extra physics or steering forces were added.

Incoming speed, previous turn and approach tangency deterministically vary circulation direction, radius and duration. The circulation plane remains horizontal and stable. Existing calm following and input-resumption behaviour remain. Depth movement still uses the approved smoothing and shares this single settling path.

## Tuning

| Setting | Phase A | Phase A.1 |
| --- | ---: | ---: |
| Maximum Circle Radius | 0.75 m | 1.1 m |
| Maximum Circle Duration | 2.8 s | 4.2 s |
| Circle Turns | 2.2 | 3.5 |
| Follow Lag | 0.14 s | unchanged |
| Minimum Circle Speed | 2 m/s | unchanged |

Internal quiet gate: 0.10 to 0.045 s. Entry centre blend occupies the first 18% of the geometric path. Radius is bounded by the actual incoming speed so entry never launches a slow arrival into an artificially fast circle. One 192-sample length table is built only when settling starts; each settling step performs a binary lookup. No additional collision queries or simulations.

Stop Play, let compilation finish and reopen the scene to use the new defaults. **Aquarius → Return to basics → Select cursor guidance** selects the existing settings on WaterStream → Cursor Motion. No scene assets were edited.

## Focused validation

Identical scripted requested motions compared the incoming Phase A cursor path against Phase A.1, with revised actual water simulated through the existing input handlers. Stationary player, no enemies. These checks are not human freehand testing or a performance benchmark.

24 comparison/resumption checks passed, plus 11 retained freezing, melting, release, collision, extension and quantity assertions. The runner reports 25 passes because the preservation suite is wrapped as one group. Horizontal, vertical, circular, rapid scrolling, calm adjustments and interruption were covered. All scripted settling paths decreased speed after entry, completed 3.5 shrinking turns and stabilized without idle restart. Calm following was identical. Actual freezing and melting retained exactly 160 units.

Representative initial radius/duration: horizontal 0.75 m / 2.8 s → 0.995 m / 3.96 s; vertical 0.474 m / 2.39 s → 0.625 m / 3.29 s; circular 0.402 m / 2.26 s → 0.536 m / 3.11 s.

Rapid scrolling reaches the handoff slowly through existing depth smoothing. Its bounded radius is smaller (0.585 → 0.236 m), while duration increases (2.57 → 3.57 s). This preserves incoming speed instead of adding a renewed acceleration merely to enlarge its loop. Physical droplets and collisions can alter measured particle speeds; the monotonic speed check describes the prescribed cursor path.

Evidence: Builds/ReturnToBasicsPhaseA1/validation.txt, regression.txt, metrics.txt and comparison.csv. Human continuity/comfort approval remains required.

## Preservation and recovery

Only WaterCursorMotion.cs changes runtime behaviour. Combat, StreamManipulator, WaterStream, momentum generation, quantity, camera, rendering, scenes and input controls are byte-preserved from the incoming checkpoint. Editor-only baseline/comparison helpers and the common validation entry were updated.

Full incoming recovery: .checkpoints/ReturnToBasicsPhaseA1/before.zip. Scoped approved source: Archives/ReturnToBasicsPhaseA/Assets/Prototype/Scripts/WaterCursorMotion.cs. Existing rejected archives and checkpoints remain. No commit or push.
