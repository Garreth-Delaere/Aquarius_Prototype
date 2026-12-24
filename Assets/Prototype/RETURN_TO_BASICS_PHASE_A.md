# Return to Basics — Phase A

Implemented; awaiting human playtest approval. Ordinary water manipulation only. The enemy loop, water-volume refinement and other queued features have not begun.

## Recovery

The rejected10DEUnified source was archived, and its incoming checkpoint `.checkpoints/CoreMechanics10DEUnified/before.zip` supplied the previous four movement scripts and shared Editor entry. Only that rejected implementation's source scope was recovered; scenes, assets and unrelated incoming work were preserved. Its Editor validation helper was archived outside Assets because it references APIs removed by rollback.

Inspection of the recovered foundation confirmed the old spring-guide integration, tangential/radial dissipation and per-particle leading response were still layered together. Phase A replaces ordinary leading guidance with one deliberate cursor path. The recovered enemy-directed controller remains the temporary Phase B baseline; it is not the new ordinary movement authority. **Following, circulation and scrolling do not consume or require stored offensive momentum**, verified with the legacy momentum component disabled.

Rejected source/report: `Archives/Rejected10DEUnified/`. Full snapshot immediately before this rollback: `.checkpoints/ReturnToBasicsPhaseA/before.zip`. These preserve the rejected implementation and the user's incoming project state.

## Simple architecture

**WaterCursorMotion owns the ordinary leading path.** A lagged, critically damped cursor follow provides acceleration/deceleration and curved redirection. There is no physical-energy reservoir, separate scroll dissipation, spring-orbit simulation or corrective steering layer in this ordinary path.

When cursor/depth/player movement quiets, recent incoming path speed determines the initial circulation radius and duration. The path approaches a nearby circle entry, joins it smoothly, then follows a shrinking circular spiral. Both radius and angular speed ease to zero; it ends exactly at the live desired destination and does not restart while idle. Calm movements below the speed threshold simply settle through ordinary following.

The circulation plane is horizontal to avoid deliberate vertical bobbing. Plane and direction stay fixed for that settle. Direction follows incoming movement/turning where available. New input switches back to the same follow path using its current position and velocity. Scrolling still changes the existing smoothed manipulation depth; it enters the same settling path after arrival.

The leading droplets are driven along this path through the existing swept-collision movement. They do not run a second leading spring or independent inertial orbit. The trailing water retains its physical history/follower behaviour, so dynamic extension/recollection and actual freezing remain. Collision can interrupt circulation and rebase its path to the blocked physical body; it never moves particles through geometry to finish a circle.

## Settings

Stop Play Mode after compilation, reopen the scene, then use **Aquarius → Return to basics → Select cursor guidance**. On WaterStream, expand **Phase A — simple cursor guidance → Cursor Motion**:

| Setting | Initial value | Effect |
| --- | ---: | --- |
| Follow Lag |0.14s| Lower follows more closely; higher adds delay |
| Maximum Circle Radius |0.75m| Upper radius for energetic incoming motion |
| Maximum Circle Duration |2.8s| Upper settling duration; lower-energy gestures finish sooner |
| Circle Turns |2.2| Number of diminishing turns |
| Minimum Circle Speed |2m/s| Calm movement below this does not circulate |

Radius/duration scale from incoming cursor-path speed, reaching full influence around18m/s. The existing follow-speed ceiling also bounds extreme tuning combinations. The circle entry uses a short smooth connector, not an instantaneous tangent change. No separate scroll knobs were added or scroll acceleration settings changed. Close bottom-right and distant centred guide alignment remain.

## Focused validation

**35 checks passed**, plus a **60Hz input /90Hz fluid-substep check**. These are scripted standing-still tests without enemies, using native input handlers and actual water simulation—not human freehand gameplay, desktop-key verification or FPS measurements.

- Calm adjustment:0 circulation events. Rapid horizontal, vertical and scroll motion:1 shrinking settle each, with no idle restart.
- Planned circle radius decreased continuously in a fixed horizontal plane and ended at the target. Actual water followed through collision-aware droplets, not just a rendered orbit.
- Live mouse/depth input resumed following without a position reset. Scrolling used the same circle path and retained the requested depth.
- Actual fast→slow→fast spans were approximately8.72→0.64→8.73m. Slow motion recollected without requiring a complete stop.
- Precise water and circulating water froze progressively with160 units; melting returned160. Post-freeze hold protection, RMB release and environmental collision passed.
- Normalized offensive-momentum observation enabled/disabled produced identical ordinary physical trajectories.
- At90Hz fluid cadence, one settle completed,160 units remained controlled and final path error was0.

Evidence: `Builds/ReturnToBasicsPhaseA/validation.txt`, `metrics.txt`, `trajectories.csv` and `cadence.txt`. The trace distinguishes the intended path from actual leading-body positions. Batch entries `Aquarius.Prototype.Editor.ReturnToBasicsPhaseA.Validate` / `.ValidateCadence` are for the isolated project and exit the editor.

## Files and limits

Recovered/modified runtime: WaterStream and StreamManipulator. DirectedWaterMovement and WaterMomentum were restored to the incoming foundation; their next-phase combat behaviour was not redesigned. New runtime helper: WaterCursorMotion. Editor: new Phase A selector/checks, shared validation entry restored/rerouted, rejected helper retired to archive. README, roadmap, queue and rejection status updated.

No scene, renderer, volume/quantity, combat damage, enemy population, camera, ice geometry, audio or input-binding changes. Legacy combat internals are temporarily recovered rather than promoted into Phase A requirements; Phase B remains separate.

Minor local water-shape motion remains: observed leading vertical spans during circulation were about0.11m horizontal /0.24m vertical-sweep /0.19m scroll, while the planned circle has no vertical oscillation. The physical body is a flowing volume, so its leading centroid need not coincide exactly with the mathematical path. Full circles are shortened safely by obstructions. Human approval must judge lag, circle size/duration, scrolling and resumption comfort in the sandbox or peaceful lake without enemies.

No commit/push. Stop here for human playtest approval.
