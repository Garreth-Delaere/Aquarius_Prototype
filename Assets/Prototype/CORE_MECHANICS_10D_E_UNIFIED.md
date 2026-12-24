**Rejected by human playtesting.** Its scoped source implementation has been archived and rolled back. [Return to Basics — Phase A](RETURN_TO_BASICS_PHASE_A.md) is the current playtest. Historical report follows.

# 10D-E — Unified physical momentum, priority 1

Implemented; awaiting human playtest approval. Continuous weak attacks and increased visible volume are approved for subsequent iterations and have not begun.

## What changed

**WaterStream now owns the actual physical velocity and its bounded forces throughout manipulation, pursuit, impact and settling.** History follows the sampled physical head instead of an independently integrated guide. The same head/body integration, cohesive history, collision path and held-speed ceiling remain active across targeting states.

DirectedWaterMovement now selects targets, verifies contact/obstruction and requests steering/follow-through. It does not integrate an attack velocity, consume power, restore captured launch speed or supply a return-speed floor. Target steering rotates existing velocity with a speed-dependent turning-acceleration bound. It does not multiply speed; enemy motion alone supplies no propulsion. Existing physical velocity, player manipulation and collision determine the result.

Ordinary manipulation and recall apply bounded forces towards the live camera/depth/resting destination. Actual movement of that destination can perform work through the same response, including while targeting. Returning from a strike changes the requested goal, not the physical velocity. Broad residual circulation also operates on actual leading velocities; no separate spring-guide orbit remains. The per-step acceleration bound includes steering and cohesion, except legitimate collision impulses.

The gesture/transfer-dependent12–36m/s clamp has been replaced by the existing global36m/s held ceiling. A latch no longer cuts an energetic head to12m/s because its score is low. Legacy direct reversal-velocity edits and the independent follower-response override were removed. All actual droplets still use their existing swept collision and resource accounting.

**WaterMomentum is observation only.** Its physical intensity samples current moving quantity and excess physical speed, with directional coherence exposed separately. There is no stored credit,1.5-second offensive hold or transfer boost. Changing signal scaling was tested not to alter motion or steering. Historical consume/transfer APIs are inert, and old serialized propulsion settings are hidden for compatibility with existing assets/Editor fixtures. A read-only manual-work event preserves the current one-assisted-strike rearm policy; it stores no force or power and is independent of intensity normalization.

## Tuning

Stop Play Mode after compilation, reopen Valley01, then use **Aquarius → Core10E → Select physical movement**. On the selected WaterStream, find **Unified Physical Movement**:

| Setting | Initial value | Meaning |
| --- | ---: | --- |
| Physical Acceleration |80m/s²| Maximum controller velocity change per step, including steering/cohesion |
| Physical Turning Acceleration |55m/s²| Target/residual steering bound; lower gives broader turns |
| Physical Drag |0.85/s| Energetic viscous drag; higher dissipates motion faster |

Existing quiet settling, shape response and live guide settings remain available. The retained Maximum Follow Speed12 × Fast Follow Boost3 sets the global36m/s held ceiling. It no longer switches with attack power. Low-energy motion blends towards quiet damping for precise construction. Camera, mouse sensitivity, scroll onset/acceleration, depth limits and the +0.9/-0.55 close-range resting bias remain unchanged.

Player → WaterMomentum exposes the **read-only physical intensity** and movement diagnostics for later audiovisual work. Its scale/smoothing parameters do not drive forces, steering or damage. No audiovisual production was added.

## Validation and measurements

Unity6000.3.26f1: **38 focused checks passed**, plus a separate **60Hz input /90Hz fluid-substep cadence check**. Native input handlers and actual water/contacts were scripted in an isolated project. These are not human freehand gameplay, desktop-key verification or FPS benchmarks.

| Representative measurement | Before | Unified |
| --- | ---: | ---: |
| Arranged20m/s leading section on latch |12m/s after one frame|19.72m/s|
| Independent guide/history-to-head gap | Up to2.85m | At most0.46m one-step observation gap |
| Stationary horizontal peak |27.02m/s|24.48m/s|
| Stationary vertical / circular / rapid-scroll peaks |16.32 /14.59 /21.15m/s|22.24 /20.89 /21.09m/s|
| Stationary manual depth strike | — |12.36m/s incoming;37 damage through unchanged curve |

Target-steered versus otherwise identical coasting water differed by less than0.1% in the one-step kinetic proxy; both dissipated energy. No score-driven boost was applied. A freeform settling trace returned to about0.16m of the live guide with a0.47m physical span. Individual velocity changes stayed within80m/s² before collisions; the production-cadence check measured0.889m/s per90Hz step and retained all160 units.

Checks cover normalization-independent observation, powerful stationary horizontal/vertical/circular/depth input, actual physical enemy damage, moving/airborne interception, contact follow-through, static-latch loop protection, changing depth/direction during settling, precise and energetic immediate F freezing, post-freeze hold protection, melting, release/reset and solid obstruction. Quantities remained exact. The release fixture verifies positions/velocities; the established loose-water lifetime initialization still occurs on release.

Evidence: `Builds/CoreMechanics10DEUnified/validation.txt`, `metrics.txt`, `settling.csv` and `cadence.txt`. Isolated batch entries: `Aquarius.Prototype.Editor.CoreMechanics10DEUnified.Validate` and `.ValidateCadence`; each exits the editor. Historical stored-credit and exact old-trajectory assertions are superseded, rather than treated as current acceptance criteria.

## Scope, recovery and remaining limitations

Runtime scripts changed: **WaterStream, StreamManipulator, DirectedWaterMovement and WaterMomentum**. Editor: new focused validation/selector and the common CoreMechanics10C entry/read-only Inspector. README, roadmap and queue updated. No scenes, targeting/camera implementation, enemy/damage code, ice geometry, renderer, material, audio,160-unit capacity or input bindings changed.

Removing boosts changes time-to-hit and actual impact strength. One scripted swoop scored about28 damage rather than the earlier boosted37; damage was not increased to compensate. A stationary manual depth strike still reached37 through actual movement. Human playtesting must assess weight, arc width, redirection and target interception under pressure.

Low-energy reliable repetition, pullbacks and sustained weak-strike force are intentionally **not implemented**. Existing one-assisted-episode/fresh-manual-work and contact-separation safeguards remain; nearly stationary latched water can still need player input. The following iteration will address that behaviour after this pass is approved. Perceived water-volume changes also remain pending.

Full incoming recovery: `.checkpoints/CoreMechanics10DEUnified/before.zip`. Previous four runtime scripts and metadata are archived together at `Archives/CoreMechanics10DEUnified/Assets/Prototype/Scripts/`. For rollback restore those four scripts together and the old shared Editor entry, and move the new CoreMechanics10DEUnified Editor helper/meta outside Assets; the helper references the new physical APIs. Unrelated incoming work is preserved. No commit/push or automatic next implementation.
