# Core Mechanics 10C — Revision 02

Human-approved foundation. [Revision03 — final control refinements](CORE_MECHANICS_10C_REVISION_03.md) adds the upper-chest anchor, gentle acceleration onset, acquisition colour and distance-based resting bias. Revision03 awaits human approval.


Targeting assistance and fluid depth movement implemented; awaiting human approval. Water Research01B has not begun.

## Targeting and projection

LMB requires a valid Withered. A miss, surface click or sky click does nothing: no recall, movement interruption, consumed momentum or retry cooldown. Automatic physical follow-through and curved recollection after a completed attack are retained. No dedicated recall input exists. Existing control prompts now describe the orange-target strike.

The approved translucent sphere is visible on nearby surfaces and at a maximum distance in open space. Existing projection range is changed from100m to20m across all six first-person scenes, initially matching the existing attack range. Direction lag0.045s/cap1.5 degrees, sphere radius0.075m, translucency and material remain unchanged. Projection eases out towards the fallback distance. A newly encountered foreground wall clamps the sphere immediately to avoid placing it through geometry; this safety clamp can override smoothing.

A held-water player aiming near an eligible enemy acquires its existing visual torso anchor. The sphere gravitates towards it and turns orange. The shared selection query supplies that same torso point to LMB. Each click snapshots the point; it does not home or guarantee a physical hit. Ordinary direct body-collider hits remain valid outside the assisted torso cone. A single TorsoPoint helper reuses WitheredPresentation.torso, with a controller-centre fallback; no anatomical targeting system was introduced.

Acquisition/release cone hysteresis and a preference for a substantially better aiming match resist rapid switching. A deliberate aim at another opponent permits switching. Range, line of sight, arrival/defeated/inactive state and existing input/water permissions are checked. Camera/player rotation is never adjusted. Targets behind rock cannot be selected. Before powers or without held water the neutral sphere remains available, independently of attack permission.

Assistance uses bounded nonallocating queries: one nearby overlap buffer of128 colliders, deduplicated enemy candidates and reused64-hit rays. No full-scene enemy search or new water simulation. Saturated queries fail closed; an unobstructed direct-ray target remains a fallback when the overlap buffer fills. Gameplay FPS was not profiled.

## Depth movement

Previously each scroll event immediately changed the depth used by ManipulationTarget. The revision separates RequestedHoldDistance from CurrentHoldDistance. Notches retain the approved sensitivity, rapid-scroll gain and bounds. A velocity-driven depth guide approaches the request with bounded acceleration; reversing a request first brakes the existing velocity rather than resetting it. The bounded integration continues between wheel events and blends with ordinary horizontal/vertical guide motion.

No existing follower spring/drag, cohesion, WaterMomentum sampler, physical collision, impact thresholds or damage curve changed. Existing WaterStream is byte unchanged. Actual water still follows the moving guide physically. Explicit source/acquisition setup seeds depth, and release/reset discard stale depth velocity. Freezing captures actual current geometry. Setting Depth Movement Smoothing to0 before a fresh Play session provides the previous instant-depth comparison.

## Settings

Stop Play Mode, reopen **Assets/Scenes/Valley01.unity** after compilation, and select **Aquarius → Core10C → Select targeting and depth**. Tune serialized components on **Player**, then save outside Play Mode.

| Component / setting | Previous | Revised |
| --- | ---: | ---: |
| WaterAimReticle / Projection Distance |100m; hidden without a hit|20m; visible fallback|
| Target Acquisition Tolerance |Exact collider ray only|3.5 degrees|
| Target Release Tolerance |No latch|5.5 degrees|
| Latching Responsiveness |No latch|12/s|
| StreamManipulator / Depth Movement Smoothing |Instant requested-depth change|0.045s|
| Depth Acceleration Responsiveness |No depth-velocity bound|600m/s² for the guide, not the water body|

The other five scenes receive the same reticle configuration; Valley01 additionally serializes the two depth settings. Attack range20m remains unchanged. Assistance is also bounded by projection range if that is configured shorter. Scroll sensitivity1, rapid multiplier3, depth limits, bottom-right offsets+0.9/-0.55m, momentum persistence1.5s, decay0.9/s and directed strike/follow-through tuning are retained.

## Validation and measurements

**78 focused checks,3 matched depth-comparison checks,28 preservation checks and32 native Unity Play Mode checks passed.** Logs are in `Builds/CoreMechanics10CRevision02/`. No unresolved current-suite failure remains. Older LMB-recall expectations are recoverably archived. The implementation and validation ran in the isolated project before delivery.

Checks cover inert misses/retries during a sweep or strike, surface/sky projection, neutral projection without powers, all six scenes, smooth torso attraction/release, neighbouring-target stability and deliberate switching, direct body hits, defeated/inactive targets, range and wall obstruction, unchanged camera rotations, forward/backward smoothing and reversal, combined sweeps, exact requested travel,30/60/144Hz consistency, power generation/anti-spam, actual enemy contacts, follow-through and return continuity. Preserved freeform construction, tactical freezing,160-unit freeze/melt accounting, Continuous B, environmental destruction, contextual E, tutorial skip, fountain and chapter restart also passed.

A matched fixed-camera test uses160 real simulated water units and three notches at0/0.1/0.2s. Previous mode disables only the new depth smoothing:

| Measurement | Previous instant depth | Revised depth |
| --- | ---: | ---: |
| First guide displacement |1.00m|0.125m|
| Peak leading-body speed |17.68m/s|15.17m/s|
| Leading body reaches8m depth |0.583s|0.683s|
| Final requested/actual depth |9/9m|9/9m|

The first0.09s/180m/s² preset reduced peak speed too much and was rejected. Final0.045s/600 tuning retains about86% of previous peak speed with about0.10s additional physical reach latency, while avoiding the full one-metre guide jump. These are native scripted physical fixtures, not a human freehand/FPS claim. Synthetic fixtures in the reused sampler checks test filtering only. Native Play Mode uses actual frames/physics with scripted narrative/positioning entry points.

Calm versus energetic directed attacks remain visibly different in the physical fixtures: leading peaks about10.7/32.6m/s and actual enemy contacts about10.6/29.5m/s. Both enemy contacts reached the existing capped37-damage tier once and the enemy survived; no direct damage increase was used. A solid barrier still blocked water and dissipated energy.

## Limits and playtest feedback

Please assess which opponent the orange sphere chooses when enemies crowd together, how readily it releases, and whether the wheel feels weighty without sluggishness. The final depth preset still trades about14% of peak speed for continuity in the matched fixture; tune these two settings if human feedback favours a different balance. Strong missed attacks retain their substantial open-space follow-through arcs. Moving targets may evade the snapshotted strike. Incoming-wall projection has a safety clamp, and heavy collider saturation can temporarily remove assistance. Human targeting comfort, weight and fluidity remain unapproved.

## Scope and recovery

Runtime changes: WaterAimReticle, DirectedWaterMovement's valid-click gate, StreamManipulator depth/request integration, plus existing LMB text in MechanicCues, FirstPersonLook and WitheredEncounter. Camera movement code is unchanged. Scene edits are limited to reticle records in six scenes and the depth settings on Valley01's player. Editor entry/regression checks and documentation updated. The superseded follow-through validation is archived outside Assets at `Archives/CoreMechanics10CRevision02/`; the new suite retains the applicable physical checks.

Full incoming project checkpoint: `.checkpoints/CoreMechanics10CRevision02/before.zip`. Delivery audits restrict scene changes to the stated tuning records and preserve unrelated original files byte-for-byte. No commit/push. No visual momentum production, audio production, tutorial restructuring, anatomical destruction or Water Research01B. Stop for human playtest approval.
