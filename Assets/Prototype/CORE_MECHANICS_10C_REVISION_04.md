# Core Mechanics10C — Revision04: dynamic extension and recollection

Approved dynamic-extension foundation retained. [Revision05 — flow continuity and tracked attacks](CORE_MECHANICS_10C_REVISION_05.md) corrects flow frames, moving-target pursuit, airborne eligibility and live-guide return; awaiting human approval.


Implemented; awaiting human playtest approval. Water Research01B has not begun.

## Confirmed cause

This was physical simulation behaviour. UpdateGuide treated any requested movement above0.08m/s as an active extension state and continually refreshed a stop-grace timer. Active tail travel was only8% of head speed. Gentle movement therefore kept recording more curve than the tail consumed, rather than shortening an older fast-sweep history. Stationary/rapid-return conditions enabled the strong recollection branch. The renderer was displaying the resulting real droplet distribution.

Reproduced with native raw mouse input,160 simulated drops and no stop between stages. After a fast sweep, ten seconds of slow steering retained about14m of guide history and an approximately11m sampled physical span.

## Revised behaviour

Speed-dependent extension now observes the actual simulated leading cluster, independent of raw pointer activity and stored offensive momentum. A smooth speed estimate sets a soft natural length between the existing0.25m resting trail and14m maximum. Slow physical movement targets a short flow, moderate movement a longer stream, and fast movement approaches the existing maximum.

Below that equilibrium, normal head motion stretches the history. Near equilibrium the tail consumes newly recorded travel. Above it, additional catch-up shortens the oldest end along its existing curved history. Existing spring/drag, velocity integration and swept collisions move the real droplets towards those moving lanes. Existing recollection force response blends in continuously while there is excess history. No droplet position/velocity is assigned directly, no water is deleted, and the renderer is not scaled or modified.

The equilibrium is soft: inertia and collisions may temporarily leave the physical body longer or shorter. The old moving/stationary state no longer gates gathering. Stored combat momentum does not indefinitely preserve extension; current physical speed determines the shape. Ownership and control persist at rest. Progressive freezing suspends catch-up while capturing the actual current water shape. Directed attack/return naturally uses the same physical-speed response without any changes to its controller.

## Settings and comparison

Stop Play Mode, reopen **Assets/Scenes/Valley01.unity** after compilation, then choose **Aquarius → Core10C → Select dynamic extension**. Tune **WaterStream** on the selected water object, not Player's targeting/depth components. Save outside Play Mode.

| Setting | Previous | Revised/default use |
| --- | ---: | --- |
| Speed Dependent Extension |No continuous model|Enabled; disable before a fresh Play session for the previous model|
| Full Extension Speed |No speed-to-length equilibrium|12m/s measured leading-water speed reaches full natural extension|
| Extension Response |Binary active/grace behaviour|8/s for speed estimation and excess-history catch-up|
| Recollection Speed |14m/s stationary catch-up|14m/s maximum additional catch-up above current length target|
| Recollection Response |2.2 force response when passive gathering|2.2, blended while excess history is being recollected|
| Compact Trail Length / Maximum Stream Length |0.25m /14m|Unchanged|
| Active Tail Travel Fraction |0.08|Retained as the under-target stretching baseline, no longer an indefinite retention rule|

Keep Deliberate Sculpting enabled. Minimum Extension Speed, Extension Grace and Rapid Return Speed belong to the legacy stationary-gated comparison when Speed Dependent Extension is disabled. The new mode does not use them to decide whether to recollect. Lower Full Extension Speed sustains longer shapes at lower speeds. Extension Response controls adaptation; Recollection Speed/Response control physical catch-up. Existing head, drag, cohesion, scroll, targeting and rest-position settings are unchanged.

Only Valley01's WaterStream record adds the three new settings. Other WaterStream instances use the new script defaults and retain their existing budgets/assets.

## Focused results

**25 new physical-extension checks,107 existing control/physical checks,28 preservation checks and32 native Unity Play Mode checks passed.** Logs: `Builds/CoreMechanics10CRevision04/`.

Primary native-input acceptance sequence:

| Stage | Previous physical span | Revised physical span |
| --- | ---: | ---: |
| Fast sweep |10.27m|10.22m|
| Continued slow steering,1s |11.22m|5.79m|
| Continued slow steering,2s |11.17m|0.53m|
| Continued slow steering,10s |11.15m|0.54m|
| Accelerate again |10.03m|10.40m|

Identical-start sustained slow/moderate/fast inputs produced revised physical spans of approximately0.54/5.38/10.13m. Stationary physical span settled around0.48m with all160 units still held. The largest observed individual-drop step during the fast-to-slow transition was0.412m per60Hz frame, within the existing velocity-driven motion; history changed at most0.280m/frame. No positional reset or quantity loss occurred.

Arranged clear-space trajectories also confirmed physical speed-dependent extension in vertical, depth and combined motion. Their slow/fast spans were approximately0.59/10.95m,0.49/7.87m and0.50/10.07m. Those fixtures use the same follower strength at different trajectory rates, not a cosmetic length measurement. Physical-span measurements deterministically sample80 of the160 ordered simulated drops; continuity checks inspect all160. No renderer dimension is used as the acceptance criterion.

Compact precise and energetic extended shapes both froze with exactly160 units; melting returned160. A long frozen bridge remained traversable by the native player, and an energetic mouse/fractional-scroll ramp had about5.26m span and1.86m rise before freezing. Earlier preservation fixtures assumed a slow1.2m/s motion could build/retain a long path indefinitely; they now use energetic shaping for long bridge/ramp construction, consistent with this requested correction. Slow precise input and compact-shape freezing retain separate checks.

The unchanged prior suite passes targeting, chest anchor, acquisition colours, distance alignment, scroll onset, momentum/anti-spam, actual enemy contacts, solid obstructions, attack follow-through and circular return. Preservation/native checks retain Continuous B, tactical freezing, resource accounting, environmental interaction, tutorial skip, fountain and chapter restart. No unresolved current-suite failure remains.

## Limits and scope

These are scripted native simulation/ray fixtures and actual Unity Play Mode frames with scripted progression/positioning entry points. Human feel and gameplay FPS are not certified. Please assess the fast-to-slow catch-up pace and whether long energetic shapes remain easy to sculpt and freeze intentionally. A compact body still has its existing physical radius and internal motion; it is not a point. Folded/circular paths can have a smaller spatial span than their curved history. Collisions can impede gathering. Very slow shaping now deliberately settles short rather than retaining a past long sweep.

Runtime changes are confined to WaterStream's extension configuration, lifecycle reset and UpdateGuide. Actual integration, collision and rendering code outside that area is unchanged. No targeting, camera, crosshair, damage, audiovisual or unrelated physics changes. Only one Valley01 simulation record was modified; Editor entry/regression fixtures and documentation were updated.

Recoverable incoming project: `.checkpoints/CoreMechanics10CRevision04/before.zip`. The checkbox offers a local previous-behaviour comparison; the checkpoint supports a scoped exact rollback. Delivery audit verifies unrelated original files byte-for-byte and all other scene records unchanged. No commit/push. Stop for human approval; do not begin Water Research01B.
