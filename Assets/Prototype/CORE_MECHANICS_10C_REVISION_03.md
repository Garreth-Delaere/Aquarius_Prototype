# Core Mechanics10C — Revision03: final control refinements

Historical control-refinement report. [Revision04 — dynamic extension and recollection](CORE_MECHANICS_10C_REVISION_04.md) corrects physical retention of long shapes during slow movement; awaiting human approval. Prior control refinements remain preserved.


Implemented; awaiting human playtest approval. Revision02 targeting and movement remain the approved foundations. Water Research01B has not begun.

## Four changes

**Upper-chest aim.** The shared target helper now uses the existing torso transform plus0.55 units along its local up direction. On the standard model this raises the0.85m pivot towards an approximately1.4m chest position before animation/scale. The sphere and actual LMB destination use the same point. Acquire3.5°, release5.5°, latching12/s, camera independence, obstruction and fixed strike snapshot remain unchanged. No anatomical selection was introduced.

**Gentle scroll onset.** Depth acceleration now builds from rest using a0.10s smooth ramp, then reaches the existing600m/s² guide limit. It starts moving immediately, without a dead period. Small adjustments shorten the onset; requests at or below0.1m use the existing precise response, and requests of0.75m or more use the full ramp. Further notches or reversals while moving do not restart it. Velocity remains continuous and the existing reversal/deceleration solver is retained. Scroll sensitivity, burst gain, depth smoothing, maximum speeds and physical follower forces are unchanged.

**Acquisition colour.** Neutral remains the ordinary colour, genuinely acquirable water is light blue, and a valid Withered is orange. Preview and actual pickup share the same loose-water/source query; WaterSource.CanBeginDraw is the pure guard used by actual source drawing too. Source reach, obstruction, enabled state, stock, creation budget and existing input/ability gates are respected. Recovering existing loose water still works at a full creation budget. While holding water, RMB means release, so water acquisition is not advertised. Preview does not draw water or consume stock. No new icons/text/HUD or sphere/material changes beyond the requested colour.

**Distance-dependent rest.** Full+0.9m/-0.55m is retained through3m smoothed depth. A smooth fade reduces the bias between3m and the existing10m maximum; at6.5m the unobstructed bias is approximately+0.45m/-0.275m, and at10m it is exactly zero. The fade uses actual CurrentHoldDistance, never RequestedHoldDistance. Existing offset blending, downward-view suppression and obstacle clearance remain. The active directed trajectory is independent; its eventual freeform return goal follows the current rest guide.

## Settings

Stop Play Mode, reopen **Assets/Scenes/Valley01.unity** after compilation, and select **Aquarius → Core10C → Select final controls**. Edit serialized settings on **Player** and save outside Play Mode.

| Component / setting | Previous | Revised |
| --- | ---: | ---: |
| WaterAimReticle / Upper Chest Offset |0, torso pivot|0.55 torso-local units|
| WaterAimReticle / Water Color |No acquisition colour|RGBA(0.25,0.78,1,0.32)|
| StreamManipulator / Depth Acceleration Onset |Immediate acceleration limit|0.10s for substantial requests|
| StreamManipulator / Full Rest Offset Distance |Full bias at every depth|3m, fading to zero at Maximum Manipulation Distance|

Existing Depth Movement Smoothing0.045s, Depth Acceleration Responsiveness600m/s², sensitivity1, rapid multiplier3, maximum depth10m, momentum persistence1.5s/decay0.9/s and all attack/follow-through tuning are unchanged. Set onset to0 before a fresh Play session for the previous acceleration-onset comparison. Rest-offset fade end reuses Maximum Manipulation Distance; lower Full Rest Offset Distance starts centring earlier. Existing near offsets remain individually configurable.

## Validation

**107 focused checks,3 matched onset comparisons,28 preservation checks and32 native Unity Play Mode checks passed.** Applicable checks were reused from Revision02, with29 focused additions for these refinements. Logs: `Builds/CoreMechanics10CRevision03/`. No unresolved current-suite failure remains.

The matched test uses160 real simulated water units, identical camera/input and three notches at0/0.1/0.2s. Both modes use the new distance fade so the comparison isolates acceleration onset:

| Measurement | Previous onset0 | Revised onset0.10s |
| --- | ---: | ---: |
| First guide displacement |0.125m|0.00473m|
| Peak leading-body speed |15.22m/s|15.04m/s|
| Peak generated intensity |0.777|0.772|
| Leading body reaches8m depth |0.683s|0.700s|

This reduces the initial guide step about26-fold while retaining about99% of physical peak speed and adding about one60Hz frame to the measured reach. Backward onset matched the gentle forward start. A small0.25m request advanced about0.069m on its first frame and settled precisely, preserving small-adjustment responsiveness.

Tests also confirm shared upper-chest selection/strike, unchanged tolerances, smooth target release and switching, physical obstructions, true source and loose-water acquisition through RMB, neutral when blocked/empty/out-of-range/disabled/powers locked/budget full, nonconsuming preview, orange priority, exact close/max offset, continuous reversible near/far transitions, downward and obstacle safeguards, unchanged active attack trajectory, powerful scroll/sweep motion, anti-spam, actual enemy contact, follow-through and circular return. Preservation/native checks retain precise ascending ice construction, exact160-unit freeze/melt accounting, Continuous B, tactical freezing, environmental interaction, tutorial skip, fountain and chapter restart.

These are scripted native simulation/ray fixtures and actual Unity Play Mode frames with scripted progression/positioning entry points. They do not establish human comfort or gameplay FPS. Synthetic reused tests evaluate sampler filtering only. Human feedback is still required on the chest height, initial resistance, blue readability and distance-based centring.

## Limitations and recovery

The chest anchor follows existing torso animation and scale; it is not an anatomical hit system. A moving target may still evade the fixed strike point. Colours indicate the current aiming ray's eligibility; changing aim/state before RMB can change the outcome. The existing sphere's foreground collision clamp and bounded-query safeguards remain. Tiny precise requests deliberately use less onset resistance than large pushes. Actual physical collisions may dissipate momentum, and strong missed attacks retain their existing wide arcs. No new visual momentum effects or audio production.

Runtime changes: WaterAimReticle, StreamManipulator and the factored WaterSource eligibility guard. Only new reticle chest/colour settings in six first-person scenes, plus Valley01 player onset/fade settings, were serialized. WaterStream, WaterMomentum, DirectedWaterMovement, camera movement, enemy/damage implementation, water renderer/materials and all unrelated scene records are unchanged. Editor entry/testing and documentation updated. Revision02's validation helper is archived outside Assets at `Archives/CoreMechanics10CRevision03/` and its applicable checks continue in the new suite.

Full incoming checkpoint: `.checkpoints/CoreMechanics10CRevision03/before.zip`. Delivery audits restrict scene changes to these tuning records and verify unrelated original files byte-for-byte. Preserve later work when restoring scoped files. No commit/push. Stop for human approval; the next authorized task after approval is Water Research01B — Visual Momentum Feedback.
