# Core Mechanics 10D-B — Natural momentum dissipation

Implemented; awaiting human playtest approval. Hold-RMB grasp and aim-driven combat are retained. No subsequent task has begun.

## Original cause and revised behaviour

There was already a small amount of physical overshoot. However, the guide used non-overshooting SmoothDamp convergence; gesture intensity dropping also lowered the velocity cap and removed leading velocity feed-forward. Recollection then boosted spring/drag across the entire stream, including its leading body. Together these rapidly suppressed sustained motion. In the identical horizontal stop fixture, leading speed fell from26.2m/s to2.1m/s in0.3s.

Only WaterStream's freeform settling has changed. At energetic slowdowns, an analytically integrated damped spring lets the guide carry its existing vector velocity beyond the desired position, then curve towards the live destination. The leading physical droplets retain more of their velocity feed-forward, receive less residual drag and avoid the tail's amplified recollection braking. An inherited speed allowance decays instead of dropping with the mouse gesture. Actual droplet positions still advance through their existing integration and swept collision; none are placed on a rendered orbit.

Curvature comes from the current velocity, earlier trajectory, live guide attraction, physical cohesion and collisions. There are no random impulses, timed circular animations or prescribed directional forces. The energy envelope decays, restoring the original quiet convergence. Calm motion retains the incoming behaviour exactly in the comparison. Existing bounded internal water motion remains; settling is not mathematical immobility.

The raw live guide, depth requests and distance-dependent bottom-right/centred offset are unchanged. Resuming manipulation steers the same physical body. Directed pursuit, post-impact follow-through and assisted return bypass the new settling branch; their code and parameters are untouched. F still freezes actual current geometry without waiting, and release still uses the approved physical release path.

## Tuning and rollback

After compilation stop Play Mode, reopen Valley01 and use **Aquarius → Core10D-B → Select freeform settling**. On the selected WaterStream, find **Freeform Momentum Settling**:

| Setting | Initial value | Effect |
| --- | ---: | --- |
| Natural Freeform Follow Through | Enabled | Disable before Play for the incoming model |
| Freeform Residual Damping |0.55| Energetic guide damping ratio and leading drag fraction; increase for firmer settling |
| Freeform Momentum Decay |1.25/s| Energy-envelope and inherited-speed decay; increase for shorter residual motion |

Existing Follow Responsiveness4.5/s supplies the energetic spring frequency; ordinary calm response is preserved. Full Extension Speed12m/s supplies a smooth energy range from4 to12m/s. Held Drag remains7; at full residual influence the leading drag contribution becomes3.85. Tail recollection, quantity, guide depth and ordinary speed limits are unchanged; existing speed is allowed to decay rather than being clipped when the gesture ends. No maximum speed increase or scroll acceleration retune.

Rollback source and metadata are outside Unity compilation at `Archives/CoreMechanics10DB/Assets/Prototype/Scripts/`. Full incoming checkpoint: `.checkpoints/CoreMechanics10DB/before.zip`.

## Focused results

Unity6000.3.26f1: **23 focused checks plus29 retained10D-A checks passed**. Comparisons use identical native-handler inputs and actual160-drop physical simulation at60Hz in an isolated project. They are scripted checks, not human freehand gameplay, a recording or an FPS benchmark.

| Physical measurement | Incoming | Revised |
| --- | ---: | ---: |
| Horizontal speed0.2s after stop |4.87m/s|12.82m/s|
| Horizontal maximum overshoot along incoming motion |1.19m|3.00m|
| Vertical speed0.2s after stop |3.90m/s|9.16m/s|
| Horizontal head error after10s |0.11m|0.10m|
| Calm motion/settling | Baseline | Identical sampled results |

All calm/horizontal/vertical/combined fixtures eventually retained head speed below1m/s, guide error below0.6m and compact actual span below1.5m over the last two seconds of the10-second observation. No sustained high-energy oscillation occurred. Physical fast→slow→fast spans were10.29m→0.49m→10.35m, with6.41m after the first slow second: recollection remains gradual and does not require stopping.

Additional checks cover reversing/resuming during residual motion, combined angular/depth input, maintaining distance from the player body, swept collision against a large barrier, precise and energetic immediate F freezing, melting and exact160-unit accounting. Retained10D-A checks cover continuous grasp/release, moving/airborne targets, physical impact/follow-through, obstruction, live-guide return and no passive powered attack loops.

Evidence is in `Builds/CoreMechanics10DB/`: CSV trajectories, summaries, validation and retained regression results. Run `Aquarius.Prototype.Editor.CoreMechanics10DB.Baseline` / `.Revised` only in an isolated batch editor: these methods exit the editor on completion.

## Scope and limitations

Runtime modification: **WaterStream.cs only**. Added CoreMechanics10DB Editor checks/selector, updated CoreMechanics10C validation entry, README, roadmap and queue. No scene, camera, manipulation input, scroll, targeting, director, combat damage, water quantity, Continuous B renderer, material or audio changes. Runtime cost adds bounded vector arithmetic and one analytic guide spring; no new collision queries, per-frame allocations or simulation bodies.

The scripted overshoot of roughly3m is an energetic6m-depth fixture, not a target distance for every gesture. Human playtesting must judge whether the coast/curvature feels substantial or drifts too far, whether resumed control is responsive, and whether construction remains precise. Automatic body/target distance scaling, slingshot preparation, AV feedback and all separately queued features remain untouched. Existing scene whitespace from the incoming repository is preserved.

Await human approval. No commit or push.
