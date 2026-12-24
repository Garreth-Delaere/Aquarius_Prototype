# Core Mechanics 10D-B — Revision 01: curved momentum dissipation

Implemented; awaiting human playtest approval. Scope is freeform settling only.

## Findings and change

The previous guide spring attracted water along the displacement to its destination and damped the remaining motion uniformly. Where incoming velocity and displacement were nearly aligned, that produced little angular momentum: an overshoot followed by retracing the same line. Tangential motion also dissipated too quickly to sustain diminishing arcs.

Energetic settling now preserves tangential motion more strongly than radial motion. A bounded velocity-only turn follows the previous physical turning plane; an almost straight incoming path uses a weaker, stable fallback bias. This redirects existing velocity without increasing its magnitude. Spring attraction, existing displacement and incoming motion determine the path—there is no prescribed circle, radius, orbit phase, random impulse or cosmetic mesh movement.

Damping, norm-preserving turning and the central spring are integrated separately. The spring step conserves its mechanical energy; damping removes energy. A numerical energy bound prevents the inherited guide-travel cap from adding energy. Actual droplets continue through the existing cohesion, drag, velocity integration and swept collision path.

At small residual amplitude, curvature fades and damping increases smoothly. The transition uses the existing resting-body scale: approximately0.11–0.88m of guide-spring amplitude with Resting Radius0.22m. This corrected a late small settling twitch caught by the retained regression. The final movement becomes a quiet bob instead of another energetic arc or an abrupt velocity reset.

Calm adjustments retain incoming behaviour. Moderate motion produces modest overshoot; energetic motion produces substantially larger overshoot and successive shrinking arcs. New input steers the live guide using the existing velocity. Manipulation depth/offset, grasp, F construction and directed combat remain unchanged.

## Settings and recovery

Stop Play Mode after compilation, reopen Valley01, then use **Aquarius → Core10D-B → Select curved settling**. On WaterStream under Freeform Momentum Settling:

- **Curved Freeform Settling:** enabled; disable before Play to compare the previous10D-B return.
- **Freeform Curvature:**3rad/s maximum, reduced by physical-energy influence and turn confidence;0 removes the additional velocity-turn bias while retaining tangential damping.
- Existing **Residual Damping0.55** and **Momentum Decay1.25/s** are unchanged. Increasing damping reduces arc persistence. Calm response and ordinary maximum speeds are unchanged.

During energetic quiet settling, radial damping starts at approximately1.73/s and tangential damping at0.31/s with Follow Responsiveness4.5. Both rise towards critical settling as the remaining amplitude becomes small. No timed orbit or fixed travel distance.

Full incoming checkpoint: `.checkpoints/CoreMechanics10DBRevision01/before.zip`. Previous WaterStream source and metadata: `Archives/CoreMechanics10DBRevision01/Assets/Prototype/Scripts/`, outside Assets compilation. Disabling Natural Freeform Follow Through still restores the older pre10D-B model.

## Physical trajectories and validation

**80 checks passed:**28 new trajectory checks,23 retained freeform/construction checks and29 retained grasp/combat checks. Unity6000.3.26f1 compilation passed. These use scripted physical simulation and native input handlers, not human freehand gameplay or desktop-key verification.

[Open the before/after trajectory replay](../../Builds/CoreMechanics10DBRevision01/trajectories.html). Five cases are recorded: calm, moderate, energetic horizontal, vertical and nearly linear. The replay uses sampled actual leading-body positions; full XYZ positions/velocities, quantity, guide energy and offensive credit are in the adjacent baseline/revised CSV files. The nearly linear case is an explicitly arranged world-space guide fixture.

| Physical result | Before revision | Revised |
| --- | ---: | ---: |
| Moderate overshoot along incoming motion |0.10m|0.72m|
| Energetic overshoot along incoming motion |3.00m|4.76m|
| Energetic median tangential velocity fraction |0.24|0.62|
| Nearly linear median tangential fraction |0.06|0.64|
| Calm trajectory | Incoming | Identical sampled positions |

Energetic physical distance peaks decrease approximately5.55→3.30→1.62→0.68m. Vertical and nearly linear cases also produce at least three diminishing arcs. Tangential fractions are measured from actual positions/velocities during meaningful residual travel, distinguishing arcs from straight-line oscillation.

The stationary guide integration did not increase mechanical energy after the initial input transition. Settling did not replenish offensive credit. Every recorded case retained160 controlled units and stabilized near the live guide. Existing fixed limits remain; this is not a global movement-speed increase. Small exchanges between kinetic and pre-existing spring potential remain normal.

Retained checks cover resuming/reversing during settling, combined angular/depth input, collision without tunnelling, precise and energetic immediate F freezing, melting, fast→slow→fast physical recollection, grasp/release, moving and airborne enemies, contact/follow-through, obstruction, live-guide return and passive-loop protection. Evidence is in `Builds/CoreMechanics10DBRevision01/`. The isolated batch entry is `Aquarius.Prototype.Editor.CoreMechanics10DBRevision01.Compare`; it exits the editor when complete.

## Files and limitations

Runtime change: **WaterStream.cs only**. Added CoreMechanics10DBRevision01 Editor checks/selector and updated the common validation entry, README, roadmap and queue. No scene, camera, scroll, input, targeting, directed-controller, offensive-momentum, damage, renderer, material or audio changes.

The replay is a diagnostic of the leading physical body, not a full-water gameplay recording. Human playtesting must judge whether the arcs feel fluid, whether powerful overshoot is excessive and whether redirection stays comfortable. Existing bounded internal motion remains at rest. No subsequent task, commit or push.
