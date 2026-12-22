# Core Mechanics10C — momentum generation and transfer

Historical implementation report. Superseded by [10C Momentum and Follow-through](CORE_MECHANICS_10C_FOLLOW_THROUGH.md), awaiting human approval. Surface LMB now recalls, arrival no longer clears motion, and scaling to zero alone does not restore the old controller.


Implemented; awaiting human playtest approval.10B is human-approved. Water Research01B and subsequent tasks have not begun. No commit/push.

## What changed

The approved controller, camera, reticle, exact destination ray, RMB/F/E/scroll inputs, bottom-right rest, Continuous B, return flow and water quantities remain. No new attack input, cooldown, gesture recognizer, stamina/water-retention system, enemy/terrain feature or audiovisual production.

`WaterMomentum` observes real controlled-water motion after the simulation. `DirectedWaterMovement` consumes recent generated power once and uses it to increase guide convergence speed and the existing physical follower response. There is no direct damage multiplier, enemy-centre correction, guaranteed hit, droplet velocity replacement or teleportation. Existing curved motion/inertia/collisions remain authoritative.

An initial experiment also reduced calm directed speed; that was removed before delivery to preserve10B's approved baseline. Calm shots retain10B's base guidance. Generated momentum adds force above it. Camera movement after clicking does not recharge or redefine the shot's generated power.

## Physical measurement

The observer takes at most96 evenly distributed read-only samples from controlled drops, with a modest leading-body weight. It computes a weighted body velocity, moving water quantity, vector coherence and recent acceleration. It does not choose the fastest droplet or use saved incoming-contact velocity as current energy.

The momentum estimate is moving water quantity × coherent excess bulk speed, with a coherence gate suppressing substantially opposed motion. The existing impact tuning's minimum incoming speed is reused. Recent acceleration and meaningful guide work establish that power comes from current freeform manipulation rather than autonomous directed/return motion. No pattern-specific sweep recognition is used. A brief physical-lag bridge reuses sampling responsiveness so a wheel step can finish accelerating the water after the input frame.

The metric is an offensive momentum estimate in water-unit/speed terms, not a claim of conserved mass in kilograms. Tiny isolated fast samples, opposing internal motion and small blobs cannot masquerade as an energetic full body. Sampling provides a read-only copy; the existing WaterStream solver and contact code are unchanged.

## Aiming grace, consumption and safeguards

Recently generated momentum is preserved for0.3s, then decays exponentially at2.5/s. The buffer takes a recent physical peak; it is not accumulated by adding mouse deltas or summing repeated clicks. A lower ongoing measurement does not refresh the lifetime of a stronger old peak. New credit is bounded by the current instantaneous physical estimate as well as the smoothed reading.

Only a valid LMB destination consumes the available normalized value. An invalid/out-of-range/sky click does not spend it. Retargeting an active movement retains only its already-decaying transfer value and does not reset its decay age. Arrival clears the boost before return; autonomous travel and return cannot refill the aiming buffer. After return, fresh meaningful physical manipulation can generate power immediately; there is no arbitrary attack cooldown.

Guide work must be meaningful relative to the moving body. Tiny jitter cannot farm residual return motion. Acquisition/life changes, release, input/death protection and freezing clear stale power. A single input spike is constrained by actual bulk motion, sampling response, coherence, physical limits and a normalized cap. Holding water cannot retain offensive power indefinitely.

The existing directed base speed remains12m/s. At the default scale, the guide convergence multiplier is1 +1.25 × remaining transfer intensity, bounded by the existing follower speed allowance. The captured intensity also drives the existing fast-follow response while directed; it does not multiply damage. Transfer has a short grace then decay, never refreshed by repeated LMB. Actual water inertia can temporarily differ from guide speed, and actual contacts can still be weak, glancing or misses.

## Tuning and live data

After compilation stop Play and reopen `Assets/Scenes/Valley01.unity`. **Aquarius → Core10C → Select water momentum** selects/repairs the setup. Tune serialized scene values on **Player → WaterMomentum**, not only script defaults; save outside Play Mode for persistence.

| Parameter | Default | Effect |
| --- | ---: | --- |
| Sampling Responsiveness |12|Measurement smoothing; also bounds the short physical-follow lag bridge.|
| Minimum Meaningful Momentum |80|Rejects insignificant bulk motion; lowering makes weak motion qualify earlier.|
| Maximum Effective Momentum |800|Physical estimate reaching full normalized power.|
| Preservation Duration |0.3s|Grace to move from generating momentum to aiming.|
| Decay Rate |2.5/s|Decay after grace, including the finite transferred boost.|
| Directed Power Scaling |1|Strength of physical guidance transfer;0 restores10B transfer behaviour.|

Existing DirectedWaterMovement range20m, response8, base convergence12m/s, arrival0.18m, timeout3s and return8 remain. Freeform water forces, rest/extension/recollection and all impact/damage thresholds are unchanged.

Public read-only data: **CurrentOffensiveIntensity** (smoothed0–1 for future feedback), **AvailableOffensiveIntensity**, **AvailableMomentum**, **MeasuredMomentum**, **PhysicalIntensity**, **BodyVelocity**, **RecentAcceleration**, **MovingQuantity** and **Coherence**. The Inspector displays live read-only values. Current intensity follows available generation and physically supported remaining transfer with smoothing; it is never fed back into power generation. Normalized available power is consumed, not the water itself.

No numerical gameplay HUD or foam/turbulence/spray/rushing-audio implementation was added. Existing hit feedback continues to react to existing physical impact tiers. The public data is ready for the later feedback iterations.

## Focused validation

**43 momentum checks,42 directed-movement checks,28 preservation checks and32 native Unity Play Mode checks passed.**

Real scripted manipulation produced approximately calm0, slow0.04, horizontal0.95, vertical0.93 and rapid-scroll0.50 available intensity. A0.2s aiming pause retained the recent horizontal value while its live physical reading fell from about0.95 to0.65, demonstrating the need for the short aiming grace. Holding still dissipated the cache.

In an aligned real-water environmental fixture, calm versus sweep contact speed was approximately **6.7 →17.1m/s**, with actual leading-water peak about8.4 →18m/s. Both produced a contact through the existing prop sampler and retained160 water units. A glancing curved approach can deliver less force despite high generated power; precision/contact coherence still matter.

Against a standard enemy fixture, a calm directive dealt approximately **16 damage without launch**, while an energetic one dealt **37 damage with a directional launch**. Each registered one damage event, and the enemy survived. The existing standard damage curve remains unchanged: solid27–37-damage strikes correspond to roughly3–4 hits against100 health; weak hits can require more. No special-case damage values were used.

Checks also cover single outliers, opposed synthetic motion, small versus large moving quantities, immediate/delayed aiming, one-use consumption, renewed generation, click spam, tiny jitter, residual return-motion farming, a single huge input spike, release/reset/freezing/melting and quantities. A fixed synthetic physical-state sampler test covered10/30/60/144Hz; this is not a full-game FPS guarantee. The warmed sampler allocated zero managed bytes and used no physics queries, with at most96 sampled drops.

The directed/construction suites retained exact current-ray selection, body inertia, actual enemy/environment contacts and obstruction, camera freedom, interruptions, bottom-right return, long bridge traversal, ascending freeze/melt, durability/tactical freezing and Continuous B. Native Play Mode retained contextual E, environmental tree interaction, tutorial skip, fountain and chapter restart.

Logs and raw measurements: `Builds/CoreMechanics10C/`. Synthetic velocity fixtures test the sampler's filtering only; the reported gesture/contact comparisons use the existing physical water simulation and scripted native inputs. No physical-keyboard/freehand gameplay recording or gameplay FPS claim is made. No unresolved current-suite failure remains.

## Human feedback needed

1. Compare a calm click, slow manipulation and a large sweep followed by LMB. Is the difference intuitive and satisfying without changing the approved control feel?
2. Generate power, pause briefly to aim, then click. Is0.3s enough grace? Does it decay too quickly or linger too long?
3. Compare horizontal, vertical and scroll-generated strikes against enemies and loose objects. Does powered redirection remain fluid/precise, or overshoot and graze too often?
4. Chain attacks, release, freeze mid-flight and construct a ramp afterwards. Does return/recollection still feel responsive?

Moving targets, small collision volumes, changing direction and glancing contacts can dissipate or miss. The buffer cannot guarantee a powerful hit; all force must arrive physically. Credit is not regenerated during automatic travel/return, so a new boosted directive needs renewed freeform manipulation or the still-decaying original transfer. Visual/audio energy communication remains limited to the approved existing feedback until01B is separately approved.

## Modified systems and recovery

New WaterMomentum runtime observer and Editor selector/live inspector/validation. DirectedWaterMovement adds finite one-use transfer and physical scaling; StreamManipulator records normal guide work and passes captured directed response; WaterStream adds only a read-only controlled-drop-copy accessor. Valley01 adds one observer component/ref. README, roadmap and refinement queue updated. No renderer, material/shader, camera, reticle, enemy, damage/impact, terrain, tree or water-source implementation was modified.

For a mechanical A/B comparison, set Directed Power Scaling to0 or disable WaterMomentum before a fresh Play session; approved10B guidance is retained. Telemetry can remain available at scale0. `.checkpoints/CoreMechanics10C/before.zip` preserves the full exact incoming project for scoped rollback in an isolated copy with Unity stopped. Preserve unrelated later edits. Stop for human approval; do not begin Water Research01B.
