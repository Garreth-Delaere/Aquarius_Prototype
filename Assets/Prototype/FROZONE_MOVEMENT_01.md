# Frozone Movement01 — experimental, awaiting human playtest

Guided Traversal02 core construction received positive human feedback. This iteration changes only guided inclination and movement while actively constructing. All level feedback and the six pending iterations are recorded in [the development backlog](BRAINSTORMING_WORKBENCH.md#frozone-movement01--feedback-and-pending-queue). No chamber/source/transition/valley redesign was implemented. No commit or push.

## Implementation

**Free inclination:** StreamManipulator retains the approved2.65m horizontal lead on gentle grades. As aiming becomes steep, total slanted reach is bounded at3.5m rather than clamping the angle at18°. Ice targets follow the available camera look direction upwards/downwards. The camera controller and its existing look range are unchanged. Existing segment continuity, underfoot/body clearance, collision and funding checks can reject unsafe geometry without spending water. A near-vertical target cannot force ice through the player.

**F-only traction:** FirstPersonMotor uses the existing ground probe and frozen-ice owner. The experiment activates only while F construction has a valid funded front and the player is supported by solid ice. Ordinary terrain, ordinary/freeform ice walking, and unavailable/exhausted construction retain the approved movement rules. The banked global Enable Ice Sliding experiment remains disabled.

The new branch reuses the banked sliding concept of gravity projected along a slope. Input supplies bounded acceleration and strong lateral steering; it does not automatically propel the player. Drive traction fades smoothly with ascent grade. Sustained steep ascents lose momentum and slide backwards; downhill gravity accumulates speed up to a horizontal cap. Coasting drag controls resistance. There is no minimum-speed launch or jump/gravity boost.

The committed ice centreline supplies the longitudinal grade. This read-only helper in WaterIceSurface prevents banked side bevels being mistaken for a steep ascent; real mesh collision and support are retained. The nearest-segment search touches only the supporting structure and issues no additional physics query. A short grade blend avoids abrupt force changes between sections. This is a controllable CharacterController approximation, not a full rigid-body friction simulation.

F release, insufficient water, lost support and blocked input exit the mode. Horizontal momentum blends back to ordinary movement rather than snapping to walking speed. Jumps use current guided momentum with the existing jump impulse/buffering/air steering; climbing and resets clear the guided state. Existing water/ice geometry generation, quantities, held-first/gourd funding, particles, crackle, LMB freezing and targeted melting are retained.

## Inspector settings

Select **Player > First Person Motor > Frozone01 experiment - active guided construction only**:

| Setting | Default | Tuning purpose |
| --- | --- | --- |
| Enable Frozone Movement |On|Toggle this movement experiment.|
| Guided Traction Acceleration |14|More drive/grip on gentle ascents.|
| Guided Steep Acceleration |1.5|Remaining uphill drive on steep grades.|
| Guided Traction Falloff Start / End |10° /48°|Smooth traction-loss curve, not construction angle limits. Raising these allows stronger ascents.|
| Guided Slope Influence |1.15|Gravity influence along the ice grade.|
| Guided Normal Response |0.12s|Blend time for changes in path grade.|
| Guided Coast Drag |0.8|Resistance to coasting.|
| Guided Steering Acceleration |18|Lateral steering response during turns.|
| Guided Maximum Speed |9m/s|Horizontal speed cap.|
| Guided Exit Deceleration |18|Return to ordinary traction on release/depletion; lower for longer coasting.|

**Player > Stream Manipulator > Guided traversal - hold F**: **Free Guided Inclination** enabled; **Guided Maximum Reach**3.5m bounds slanted distance. Guided Look Ahead2.65m, Step0.55m, Water Per Section12 and global capacities remain unchanged. The old **Guided Slope Limit**18° is used only when free inclination is disabled.

Edit the Player Inspector outside Play Mode to retain tuning; release F before switching models for a fair comparison.

**Rollback:** turn off **Enable Frozone Movement** and **Free Guided Inclination**. This restores the previous movement model and18° construction limit without removing other approved changes. A pre-iteration backup of scripts/scenes is under **.checkpoints/Frozone01**. The centreline lookup has no ordinary-movement effect when the experiment is disabled.

## Validation and evidence

[30/60/144Hz comparison](../../Builds/Frozone01/comparison.csv), [focused checks](../../Builds/Frozone01/validation.txt), [regression results](../../Builds/Frozone01/regression.txt), [10s recording](../../Builds/Frozone01/frozone-experiment.mp4), [recording notes](../../Builds/Frozone01/movie.txt), [scene preservation audit](../../Builds/Frozone01/preservation-audit.json).

Unity6000.3.26f1 compiles the change. Static frozen-slope fixtures compare identical input with the experiment disabled/enabled at30,60 and144 simulated updates per second. They exercise12°,28°,42° ascents and a20° descent, reverse sliding under forward input, speed limits, release smoothing, restored ordinary traction, jumping and reset. Ordinary ice with F inactive retains3m/s walking in these checks. Live construction checks exercise a gradual12°→42° aim change, actual targets above the old18° limit, backward motion, a curved ascent, a faster curved descent, depletion and exact held-plus-reserve quantity conservation. Existing movement, banked sliding, crouch, landing/expiry, freeform ice/lifecycle, shared E, gourd and narrative checks are included in the regression report.

The recording uses the actual motor, CharacterController, frozen colliders, funded F construction, visual feedback and freezing audio on **arranged slope fixtures and supplies**. An inset shows a recording-only orange capsule proxy. It demonstrates gentle ascent, failed36° ascent/backward sliding, downhill acceleration and F release. It is **scripted feasibility evidence, not human freehand gameplay or usability approval**. No fixture, extra camera, water grant or proxy is saved into the game scenes.

## Limitations and playtest

- The original tight spire chamber's exact no-jump replay no longer clears its final landing reliably under the new traction. This is an observed experimental regression, not a pre-existing baseline failure. A second actual-motor replay succeeds by releasing F and using the existing jump at the landing, then walking through the preserved exit route. This is a different control sequence; it does not erase the original failed no-jump comparison. The old mode passes the original no-jump route. The chamber redesign is queued separately; its geometry has not been changed to accommodate this experiment.
- Rapid pitch changes, sharp folds or overlapping ice can still produce kinks or collision rejection. The water/ice meshing architecture was preserved. A blocked ascent remains controllable with release, steering or jumping.
- Grade sampling intentionally favours the committed path over tiny bevels/cross-bank faces. This keeps steering readable, with approximate friction on complex self-intersections or strongly melted shapes.
- Releasing F restores ordinary traction; players can deliberately use normal walking/freeform ice afterwards. This experiment does not impose a universal ice penalty.
- Faster movement can spend the available water sooner in time. Accounting remains per successful12-unit section, with no free water or global capacity changes. Effects stop when a section cannot be funded.
- The change adds simple movement arithmetic and one bounded supporting-path lookup, with no new fluid solver, physics casts, particles or terrain systems.

Start in PillarCourse/sandbox or an open valley area: hold water, use W/F and a gentle upward aim, then progressively steepen the path. Build some elevation before testing a descent so the path has space below it. Try turns at different speeds, Space, releasing/reholding F, and running out of water. At the narrow chamber landing, release F before jumping so construction does not continue over the exit. Release F and compare ordinary freeform ice walking. Toggle both experiment controls off for the previous model. Human approval is required before any queued environmental work.

Modified runtime: **FirstPersonMotor.cs**, **StreamManipulator.cs**, **WaterIceSurface.cs** (read-only grade lookup). Editor validation: **Frozone01Validation.cs**, explicit legacy comparisons in **Guided01Check.cs**, optional comparison/replay controls in **Guided02Check.cs**. Documentation/backlog updated. Existing scene bytes remain unchanged for this iteration; unrelated work is preserved.
