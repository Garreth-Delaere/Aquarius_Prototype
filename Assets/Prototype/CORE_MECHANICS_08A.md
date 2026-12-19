# Core Mechanics 08A — accumulated water impact

Human playtested and approved. Continued in [Core08B](CORE_MECHANICS_08B.md). Historical implementation report below.

## Findings and implementation

Previously, averaged incoming speed could immediately satisfy the enemy launch test. The contact-count factor saturated after only four droplets and reduced horizontal transfer, but the launch still supplied the full upward lift. A fast leading tip could therefore produce an airborne reaction before much water arrived. Props instead received a separate, smaller fixed impulse divided by Rigidbody mass; they had no comparable accumulated launch response. Their old per-strike cooldown also blocked further incoming force.

One small **WaterImpactAccumulator** now serves enemies and props through the existing **WaterStream.TryGetLiquidMotion** broad/narrow phase. It counts fresh, meaningfully moving water units, accumulating their directional momentum. Each unit contributes once per contact burst. Stable runtime identity survives list compaction, freezing and melting. No extra per-particle physics queries are introduced.

Per-unit momentum uses speed above the meaningful threshold, capped at the existing maximum-damage speed. This prevents a single extreme velocity outlier from substituting for substantial water quantity. Coherent incoming vectors build force; unresolved force decays rapidly when arrivals stop. Separation/slowing rearms the burst, and a deliberate reversal clears the previous direction's accumulation. Tracking is preallocated and bounded by the water budget.

Initial contact immediately supplies a small recoil, weak-tier localized splash/colour and a light wood cue. Meaningful accumulated mass then qualifies the existing damage/feedback event. Continuing fresh arrivals strengthen displacement and destabilization. Launch requires a larger accumulated momentum and the existing minimum launch speed. A concentrated fast body can qualify on its first sample; there is no new fixed pre-impact delay. Same overlapping particles cannot repeatedly add force or independently score attacks.

Standard damage remains14/27/37 along the existing speed curve: four solid27-damage strikes or three powerful37-damage strikes defeat100 health. Existing physical launch strength, airborne handling, fatal fragmentation and combat cooldown remain. Legacy per-recipient rearm fields are hidden for historical/editor serialization; the active rearm calculation is shared.

## Tactical freezing and environmental response

Slow controlled contact supplies modest recoil without offensive launch/damage, giving the player time to surround and progressively freeze a Withered. Freezing remains damage-free temporary restraint. Frozen recipients discard pending launches rather than storing one for thaw; ordinary liquid follow-up damage and thaw grace remain.

The existing six cave props use the same incoming quantity, speed, direction and accumulation information. Rigidbody mass, recipient resistance and launch/cap settings then produce different responses. Strong stick impacts can leave the ground; off-centre impacts create real Rigidbody torque. Stones receive stronger slides/rolls while retaining greater resistance. Continuing arrivals transfer force immediately instead of waiting for a prop cooldown; feedback remains rate-limited. Velocity is bounded before Unity applies the impulse, preserving meaningful upward lift.

No water is created, spent or duplicated by impacts. Existing sleeping, recovery bounds, reset and distant sampling gates remain. Future recipients can reuse the same sample and momentum value; no destruction framework or unused breakage system was added.

## Lunge audio correction

Confirmed movement-lunge triggers were the preparation **Tension** cue and takeoff **Whoosh** in WitheredLocomotion. The takeoff sound is removed. The short Tension clip retains its breath/noise envelope while removing its fixed resonant/tremolo tone, a likely source of the spring impression. Actual melee anticipation/execution triggers, wood impacts, cries, spatialization and the eight-voice pool remain. This is a localized placeholder correction; identifying exactly which sound the player perceived still requires listening playtests. [Preparation sample](../../Builds/CoreMechanics08A/preparation-no-tone.wav).

## Inspector tuning

Edit serialized values outside Play Mode.

Select **Assets/Prototype/Combat06A/Water impact tuning.asset**:

| Setting | Initial value / purpose |
| --- | --- |
| Minimum Incoming Speed |1m/s; ignores stationary/passive water. Existing minimum damage speed remains2.2m/s. |
| Damage Momentum Threshold |48 water-unit×m/s above the incoming threshold; one damaging attack per deliberate burst. |
| Launch Momentum Threshold |160; launch also requires existing8.5m/s average meaningful speed. |
| Accumulation Decay Rate |12/s without fresh arrivals; quarter-rate while fresh water continues arriving. |
| Incoming Rearm Time / Redirect Angle |0.08s /55degrees. |
| Full Response Quantity |24 unique incoming units for the full quantity response. |
| Initial Recoil Strength |0.12; scales the small initial physical response. |
| Environmental Impact Multiplier |2; nominal full prop impulse9→18 before mass, quantity, resistance and caps. Weak impulse remains0.35. |
| Existing damage/strength thresholds |2.2/6/8.5/10m/s unchanged;10m/s also caps per-unit momentum contribution. |

Select **Core07 - safe water momentum practice** through **Aquarius → Core07 → Open momentum practice**. Each **Water Responsive Prop** exposes **Impact Resistance**, **Launch Lift**, impulse settings and maximum speed; **Rigidbody** retains mass/damping.

| Prop | Mass | Resistance | Speed cap | Lift setting |
| --- | --- | --- | --- | --- |
| Stick |0.45kg |0.6 |13m/s |2.5 |
| Log |1.8kg |1 |11m/s |1.7 |
| Stone |6kg |1.5 |9m/s |1.8 |

Existing **Fire Ghoul** velocity transfer, maximum knockback, launch lift and knockback multiplier still tune enemy interpretation. Enemy accumulation resistance also reflects that existing multiplier. Active receivers reference the same tuning asset; banked recipients with no asset use one shared runtime default.

## Validation and performance

54 focused native checks pass: leading-tip recoil/feedback without damage or launch, no repeated accumulation from overlapping particles, fresh bulk building to a launch, rapid dissipation, stationary-water safety, compaction-stable identity and no outlier-speed shortcut. Concentrated fast bulk launches on its first sample, confirming no timer delay.

Standard four-solid/three-powerful durability passes at30/60/144Hz. Deliberate reversals rearm; sustained contact is one strike. Slow surrounding water permits damage-free tactical freezing, restraint and normal melt/thaw release. Prop tests confirm mass/quantity distinctions, bounded speed, actual torque/tumbling and unchanged water quantities. Existing original camera/Ctrl, exact freeze/melt, slow/fast real ice bridges, rapid recollection and bounded fatal fragmentation pass.

Native Rigidbody fixture results: weak stick0.230m/s horizontally; two fast tips0.061m/s without airborne launch; substantial strong stick12.454m/s with lift; same strong water against6kg3.000m/s. These are arranged impulses, not human freehand gestures.

23 actual Play Mode checks pass on the delivered scene: Ctrl manipulation, hitstop restoration, complete tutorial skip/learned controls, staged encounters, deliberate fountain interaction, rejuvenation/name reveal, chapter completion and restart. Distant props remain sleeping without liquid polling; restart recreates exactly six. Input entry methods and positions are supplied programmatically; these are not physical-key or usability tests.

Warm shared160-unit sampling measured0.0332ms/call and zero managed allocations across2000 calls. It adds one bounded preallocated identity set per recipient and4 bytes of identity per physical water unit. This excludes GPU/frame pacing and is not gameplay FPS. Historical immediate-launch/fixed-prop-impulse assumptions are superseded by the new focused tests. No remaining focused failures.

Detailed validation, physical responses, CPU/allocation results and the native Play Mode trace are in `Builds/CoreMechanics08A/`. These are arranged-input/position fixtures, not a human freehand recording.

## Scope, recovery and limitations

Runtime files changed: WaterImpactTuning, WaterStream (identity/sampler callback only), FireGhoul, WaterResponsiveProp, WitheredLocomotion and WitheredSoundscape. One plain shared helper/payload file, WaterImpactAccumulator, is added. The existing tuning asset and six prop component records are updated. Editor validation/authoring helpers, README and the queue are also updated.

Original camera/Ctrl behaviour, water ribbon renderer/materials, water movement/recollection, ice geometry, terrain, sources, models and chapter architecture are preserved. No new rendering technique, ability, enemy variant, destructible tree or valley distribution.

Recoverable pre-change baseline: `.checkpoints/CoreMechanics08A/before.zip`. It contains the previous scripts, tuning asset and scene. Restore only those scoped files in an isolated copy for exact A/B; do not overwrite unrelated later work. No large legacy impact implementation remains active alongside the shared calculation. Lower/higher momentum thresholds and decay make the experiment directly tunable.

This is a momentum heuristic over existing physical water units, not a fluid solver or energy-conservation simulation. Contact still uses the existing swept capsule/simple-prop approximations. The cosmetic ribbon and physical liquid/frozen geometry can differ; reported sharp edges and liquid/ice discrepancies are banked for dedicated water research, unchanged here. Human playtesting must assess transfer timing, recoil, restraint opportunities, prop satisfaction and the remaining audio impression. Warm microbenchmarks do not establish gameplay FPS.

Unrelated changes and checkpoints preserved. No commit/push. Stop and await human approval before Core08B.
