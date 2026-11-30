> Current Stage B supersedes the experimental traction and skip input below: normal ice traction, Space continue / Enter skip. See [current report](NARRATIVE_STAGE_B.md).

# Stage A corrections and ice traction

Status: implemented; human approval pending. Stage A remains unapproved. Stage B has not begun. Unity6000.3.26f1 / existing URP and Input System retained. No commit or push.

## Confirmed geometry findings
The return channels cut into the takeoff banks extended farther back than the small catch floors beneath the gaps. For example, the timing channel extends to z=-58.1 while its old catch floor starts at-57. Side strips outside the narrow ramp therefore had no floor; leaving the ramp could fall out of the level. The sprint return channel had the same pattern. No screenshot was actually attached to this request, so this is a confirmed authored-geometry defect matching the description, not an assertion that the exact pictured player pose was reproduced.
Checkpoint comparison reproduced missing support at x4.4/z-57.6 and x4.4/z-48.6; both now hit bedrock at y=-1.2. Added a visible static bedrock foundation at local y=-1.2, spanning z[-69,-29.5] and x[-6.6,6.6]. Its mesh and collider match. Existing banks and challenge edges remain. The two small catch-floor objects are disabled because the continuous foundation replaces them; this also avoids coplanar surface flicker. The foundation covers channel edges, wall/floor joins and the join to the original cave. Recovery ramps remain the intended short return route; R stays a fallback.
The solid-looking wall was confirmed as the old decorative exterior envelope's rear cap at local z=-35. It had no collider and now intersected the expanded cave. Cloned that mesh and removed only five rear-cap triangles. Original asset, exterior sides/front and outdoor scene layout are retained. Three faceted/tapered physical stone pieces frame a visible passage after the existing higher ledge. Their render mesh and MeshCollider match; the opening and staggered shoulders partially frame the next chamber. Five existing visual-only approach outcrops also gained matching mesh colliders.

## Space dialogue and jump protection
Space now advances one opening beat per fresh press. Holding it cannot skip lines. The unfinished player line and spirit interruption remain; contextual hints stay nonblocking. The on-screen continuation prompt says Space. F10 is still development-only skip.
The final acknowledged line arms FirstPersonMotor.RequireJumpRelease and clears its jump buffer. The motor observes the actual held state: until Space is released, it discards jump presses and clears the buffer. Releasing during the get-up clears the latch; the next fresh press works normally once controls return. This reusable guard also protects development skips and disabling a blocked narrative component. No change to the normal .15s jump buffer or jump/climb tuning. Future blocking conversations should use the same guard on exit rather than rebinding gameplay jump.

## Ice rule and tuning
Standing/sprinting on solid player-created ice now uses the existing glide state. Input accelerates and turns gradually, existing momentum is retained, releasing input glides/decelerates and supported slopes still influence movement. Flat ice at rest creates no forward impulse. Crouching restores ordinary crouch speed and strong braking via the existing traction-recovery path. Standing up resumes glide once physical headroom permits. Jumping and airborne exit preserve the existing slide behavior; ordinary ground regains traction. IsSliding now also denotes the active standing ice movement mode at rest; the tutorial only records a glide once actual speed exceeds .5m/s.

Select Player > First Person Motor in Valley01 or PillarCourse:
| Parameter | Before | Current |
|---|---:|---:|
| Slippery posture | crouching | standing |
| Ice Drive Acceleration | not applicable |4m/s² |
| Ice Slide Deceleration |.65m/s² |1.8m/s² |
| Slide Exit Deceleration (crouch braking) |18m/s² |18m/s² |
| Crouching Speed |1.5m/s |1.5m/s |
| Slide Steering |1.2rad/s |1.2rad/s |
| Slide Entry Retention |.95 |.95 |
| Maximum Slide Speed |12m/s |12m/s |
| Slide Slope Influence |1 |1 |
| Slide Air Steering |2 |2 |
The old minimumSlideEntrySpeed field is retained for serialized compatibility but no longer gates standing ice traction. Ice Drive Acceleration controls weight under input; Ice Slide Deceleration controls coasting; Slide Exit Deceleration controls braking when crouching or returning to ordinary ground. At sprint speed, coasting is deliberately longer than crouch braking; human tuning is still required.
Native retesting exposed frame-sensitive acceleration when intended glide velocity was overwritten by tiny measured capsule displacements. Unobstructed movement now retains integrated velocity; side collisions still trim it to measured motion, preventing stored speed against walls. This avoids rounding-driven stalls at small frame steps. The native stationary check measures <1cm horizontal displacement over its settling window instead of a noisy single-frame derived speed; fixed-rate checks still assert near-zero speed.

The contextual ice hint now recommends Ctrl for steady footing and braking. No ice geometry inclination correction, flash freezing or projectiles were added.

## Files and settings
Runtime changes: FirstPersonMotor.cs (jump-release gate and reversed ice traction); CavernRescueOnboarding.cs (Space, final-acknowledgement guard); EnvironmentalOnboarding.cs (ice traction hint/state).
Scene changes: Valley01 foundation/passage/colliders and ice deceleration. PillarCourse has only the same ice deceleration value changed; its layout is preserved. Original scene records are retained except these specific edits.
Assets: Narrative02Parkour/Continuous_visible_bedrock_foundation.asset, PassageStone.asset and ExteriorEnvelope_OpenedForPassage.asset. Original exterior mesh asset is preserved.
Editor: StageACorrectionsBuilder.cs and StageACorrectionsValidation.cs. Existing Core03MovementValidation and Narrative02DialogueValidation expectations now reflect the requested rule/input. Test-only native drivers remain in the ignored validation project.
Find geometry under Stage A corrections - foundation and stone passage. The two obsolete catch floors and five outcrops are under Narrative 02 - Extended cavern approach. Edit visible mesh and collider together. Opening timing, cry and carrying settings remain Player > Cavern Rescue Onboarding. Existing movement speed, capsule/headroom, jump/climb, camera, water/accounting and outdoor objective settings are unchanged.

## Validation and performance
Reports and paired screenshots: Builds/StageACorrections. Relevant suite covers foundation/passages, parkour/recovery, Space edges and final jump-buffer isolation, rescue/reset, ice traction, core water, jump buffer, portable reserve, ice lifetime, valley/source/exit, landmark and comparable climb safety. Geometry coverage:1309 editor-only downward probes over x[-4,4]/z[-68,-30], plus54 arranged channel drops at30/60/144Hz. Floor probes are a verification aid, not an exhaustive proof against all edge cases. Human test of the exact reported location remains important.
Ice tests run30/60/144Hz and cover standing glide, crouch braking/precision, stationary no drift, normal terrain, safe stand-up, jump/air exit, anchored/floating support, expiry and supported downhill acceleration. Historical Rock15 fixture failure remains separately documented. Existing PillarCourse broken-reference import warnings predate this correction and were not repaired here.
All listed regression checks pass. The native route completes in18.88seconds with scripted input; the separate native floating-ice fixture also passes. Native results are in native-playmode.txt: scripted controller/input fixtures, not human freehand traversal or proof of comfort. See regression-summary.txt for actual pass/fail results.
New correction root has96 triangles (foundation12 + three28-triangle rocks), four static mesh colliders; five existing outcrops gain colliders and two old catch floors are disabled (net+7 active colliders). Five decorative rear-cap triangles removed. No added lights, particles, audio sources, dependencies or continuous physics queries. Three stone renderers use the existing shadow/material setup; this also needs target-machine profiling. Existing ground queries are reused for ice traction. Additional static colliders can affect broadphase cost; actual FPS still requires target-machine measurement.

## Human playtest
1. In Valley01, pause on each Space dialogue line. Hold Space, then keep it held through the final get-up: no jump. Release and press again: normal jump. Also release during getting-up and verify the first new press after completion works.
2. Deliberately step off both recovery ramps at their upper side edges. Confirm rock support, walk back up and retry each jump.
3. Climb the transition ledge; go through the visible opening. Bump into its shoulders and the formerly decorative outcrops. No solid-looking surface should be traversable there.
4. Finish spirit pickup, placement and partial recovery; test R before and after rescue. Portable reserve must not refill.
5. Create ice in Valley01 and the sandbox. Sprint onto it, release movement, turn, crouch to brake, reposition and stand. Repeat on narrow/anchored/floating ice; jump and melt support. Try RMB/LMB/F while crouching or gliding.
6. Judge stopping distance and steering comfort. Report FPS changes and remaining geometry holes with location.
Stop here for human approval before Stage B.

## Before and after captures
- [Recovery channel before](../../Builds/StageACorrections/before/recovery-channel.png) / [after](../../Builds/StageACorrections/after/recovery-channel.png).
- [Transition before](../../Builds/StageACorrections/before/04-high-ledge.png) / [after](../../Builds/StageACorrections/after/04-high-ledge.png).
These are matched offscreen scene cameras. They are not human gameplay recordings.
