Historical implementation report. Toggle/LMB controls and automatic directed drive floors described below are superseded by [10D-A continuous grasp](CORE_MECHANICS_10D_A.md). Physical flow-continuity, live-guide return and airborne-contact corrections are retained.

# Core Mechanics10C — Revision05: flow continuity and tracked attacks

Implemented; awaiting human playtest approval. Dynamic extension/recollection is retained. Water Research01B has not begun.

## Findings and continuity corrections

The scripted vertical-flow fixture reproduced indexed mesh jumps larger than the underlying droplet motion. Two relevant discontinuities were confirmed in code: physical lane/wave directions used a segment-by-segment tangent and a world-up cross product that can flip near vertical; the B surface rebuilt its ring frame every frame, and interior ring tangents become poorly conditioned as rank samples compact. The fast-to-slow outliers were traced to interior rings18/19, not a disappearance of the water or lost quantity.

Physical history positions still follow the existing curve. Neighbouring segment tangents now blend continuously, and per-droplet lane frames are transported rather than changing side abruptly. The mesh transports each ring frame across frames, bounding orientation changes when the local tangent is unstable. Rounded-end orientation is also feathered during compactness changes. Ring centres still come from the physical water; there is no global position/camera smoothing or added guide input delay. Fixed768-triangle B topology, volume, profile and materials remain.

Directed follower response and the small calm-strike drive floor now ease across motor transitions rather than switching abruptly. Dynamic extension's12m/s full-speed equilibrium,8/s response,14 catch-up and2.2 recollection response remain unchanged. No general momentum/damage retune.

Measured60Hz fixtures:

| Measurement | Incoming | Revised |
| --- | ---: | ---: |
| Vertical maximum indexed vertex step |0.385m|0.125m|
| Vertical maximum droplet velocity change/frame |0.654m/s|0.345m/s|
| Vertical indexed-mesh outlier frames |7|0|
| Fast-to-slow maximum indexed vertex step |0.660m|0.435m|
| Fast-to-slow indexed-mesh outlier frames |2|0|

The fast-to-slow maximum physical step remained about0.44m and velocity change about2.63m/s/frame: ordinary high-speed physical deceleration was not globally damped away. The diagnostic outlier rule compares indexed mesh movement with simultaneous physical movement; it is not a universal human-perceived jerk metric.

## Live-guide return

The incoming controller already accepted ManipulationTarget, not a literal player-body position. However, the guide used separately integrated yaw/pitch, return ignored ordinary gesture drive, and a five-second safety handoff could abruptly relinquish a distant guide. Fast coasting near a close destination could also overshoot it.

The unlocked manipulation guide now derives orientation directly from the live view, with the approved smoothed depth and distance-dependent bottom-right bias. That same guide is the return destination every step. Near-guide braking is distance-dependent; late safety handoff converges continuously instead of cancelling far away. Relative motion is considered so a moving guide can hand back to ordinary control. Manual gesture drive remains available while returning; it does not refill the offensive cache. Water retains its velocity, bounded steering and remaining finite power. Camera movement code is untouched.

Near1.65m and far10m fixtures verified changing aim/depth, direct view reorientation, correct return destination, near bottom-right/far centred positioning and natural freeform handoff. No player/camera-origin return target is introduced.

## Moving-target tracking

A valid LMB click now retains that specific enemy and updates its upper-chest destination as it moves. Steering and acceleration remain continuous and bounded. Passing a world-space point no longer counts as impact. Existing recipient contact evidence or actual nearby collision evidence starts follow-through, then live-guide return. There is no direct damage call, teleport, unlimited acceleration or automatic power generation.

Tracking ends on physical contact, defeat/inactivation, loss of a clear path, range violation, player release/freezing/reset or the existing bounded deadline. Repeated clicks do not refresh consumed power or the overall deadline. No pathfinding around obstacles is added. A terrain barrier prevented through-wall damage in the focused fixture.

Scripted targets moving laterally at1.2/3.2m/s, reversing direction and following the actual airborne descent routine were physically intercepted. Their tracked destinations moved approximately0.38/1.07/2.23/1.98m before contact. Each fixture registered physical contact and37 damage through the unchanged capped curve, retained160 water units, and did not replenish transfer power.

## Airborne targetability

Reproduced on the existing authored descent/arrival path: Arriving was explicitly rejected by targeting, StartFall disabled the controller collider, and the arrival branch returned before sampling liquid impacts. That combination made living airborne enemies unselectable and immune to the normal liquid path.

Live arrivals/descents now retain their collider and normal contact sampling. Arrival state itself no longer excludes a living target or existing tactical-freezing contact. A sufficiently strong water launch exits the authored arc into the existing physical waterborne response. Underground creatures remain occluded by terrain; defeat/inactivation still removes eligibility. Ground lunge animations were not separately gated by Arriving, and their established behaviour was preserved.

## Tuning

Stop Play Mode and reopen Valley01 after compilation. **Aquarius → Core10C → Select final controls** selects Player; inspect **DirectedWaterMovement** and **WaterAimReticle**. No scene/config values were changed.

Preserved exposed values: attack range20m, deadline3s, base speed16m/s, acceleration80m/s², steering12rad/s, follow-through0.2s, follower response18; chest offset0.55 and acquire/release3.5°/5.5°. Momentum persistence1.5s, decay0.9/s and all damage settings remain unchanged. Arrival Tolerance now serves only as a physical-contact proximity margin, not a stop-at-point rule.

Localized transition rates: motor response/floor blend18/s, return braking within3m of the live guide, ring-orientation limit24rad/s, compactness-weighted end-orientation limit40rad/s. These orientation/braking constants are internal implementation values, not new global smoothing controls. The normal water forces, depth/onset settings, quantities and dynamic-extension controls were retained.

## Validation and limitations

**54 focused continuity/tracking checks passed in the final run.** The iteration also passed25 reused dynamic-extension checks,28 construction/control preservation checks and32 native Unity Play Mode checks. After the last small return-drive/handoff refinement, only the affected focused suite was rerun rather than repeating the general suites. All logs are under `Builds/CoreMechanics10CRevision05/`.

Checks cover physical versus rendered continuity, the reproduced mesh outliers, walking/running/reversing/airborne tracking, orange chest targeting during arrival, real airborne contact, follow-through, one-use power, live near/far return and gesture drive, inactive/defeated/out-of-range targets, timeout, solid terrain, freezing interruption and160-unit accounting. Preserved tests cover fast-to-slow shortening/re-extension, precise compact and energetic long-shape freezing, bridge/ramp traversal, B representation, tutorial skip, fountain and chapter restart. Old fixed-point miss/arrival expectations were not treated as current tracking requirements. No unresolved current-suite failure remains.

These are scripted native simulation/ray fixtures and actual Unity Play Mode frames with scripted progression/positioning, not human freehand gameplay or FPS certification. Moving-target fixtures translate live colliders; the leap case runs the real descent/contact code. Please assess visual continuity, decisive pursuit and steering the return through current aim/depth. Obstacles, range and the deadline can still prevent a hit; no guided strike is guaranteed through geometry. Contact-generated deformation remains physical, and these fixtures cannot exclude every possible visual discontinuity.

## Modified files and recovery

Runtime: DirectedWaterMovement, StreamManipulator (live-view guide orientation), WaterAimReticle (live eligibility/shared visibility), FireGhoul (airborne collider/contact lifecycle), WaterStream (flow frames/motor response) and WaterDropletRenderer (B frame continuity). Editor validation/entry point and documentation updated. All scenes, materials/shaders, camera scripts, WaterMomentum and damage sampler/tuning remain byte unchanged.

Full incoming project: `.checkpoints/CoreMechanics10CRevision05/before.zip`. Delivery audit checks unrelated original files and all scene bytes. Preserve later changes when restoring scoped files. No commit/push. Stop for human playtest approval; do not begin Water Research01B, foam/turbulence, audio production, anatomy or limb destruction.
