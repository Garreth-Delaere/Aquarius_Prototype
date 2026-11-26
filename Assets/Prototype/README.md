## Iteration 04 - Water ball projectiles (current)

### Playtest adjustment - more forgiving ledge assistance

PlayerLedgeClimb now uses 1.0 m forward reach (was 0.7), 1.45 m maximum top rise above airborne feet (was 1.05), and a 1.3 s recent-jump catch window (was 0.9). It can catch while rising at up to 5 m/s (was 2), with lighter forward intent and angled approaches. Minimum Face Angle is exposed at 40 degrees; a landing still must be walkable under the existing 55-degree controller slope limit. Sloped landings include the capsule's rounded-foot clearance. Sixteen bounded face probes retain thin-ice coverage across the taller height range. Full capsule headroom and swept-path collision safeguards remain.

Inspector location: Player > Player Ledge Climb. Movement/jump settings, water mechanics, projectile settings and level geometry were not changed. The 2.8 m water-room exit remains beyond movement-only reach. The saved-scene validator's conservative reach calculation now treats step offset separately from an airborne catch, and still performs the actual repeated-jump exit-bypass test.

Validated in the isolated project: a 1.4 m ledge from airborne feet, an earlier rising catch, extended forward reach, a 70-degree angled approach and a completed 50-degree sloped landing; plus the existing static/thin-ice/headroom, tutorial traversal/water-exit and underfoot/expiration regressions. Reports: .checkpoints/SourceLimitValidationProject/forgiving-ledge-validation.txt and forgiving-ledge.log. These checks establish functionality, not live FPS or human game-feel. Re-test steep and imperfect player-built ice, especially approaches near ceilings. The backup is .checkpoints/before-forgiving-ledge-*.zip. No commit/push.


Iteration 03 is human-playtest approved. PillarCourse retains its existing movement/tutorial course, underfoot freezing, lifetimes, sources and two disabled Joshua trees. No commit/push, landscape redesign, new water source, combat system or new dependency was introduced.

### Playtest

Open **Aquarius > Iteration 04 > Open Water Ball Practice**, then Play. This opens the existing scene and frames the optional target in Scene view; it does not teleport the player or skip the tutorial. Reload the saved scene after stopping Play mode if it was already open; preserve your own edits when prompted.

1. Complete the normal movement/waterbending tutorial. Shooting is optional and never gates either room or the exit.
2. After freezing an escape path, draw another water mass before climbing it, then carry that water onto the outdoor terrace. A floating grey/blue placeholder target is to the left of the terrace, above the existing descent. No extra terrain or water supply was added.
3. While continuing to hold **RMB**, click **LMB** once per shot. Each full 160-droplet draw supplies four default shots. LMB alone does not acquire water. The remaining water stays bendable. Releasing RMB still drops it normally.
4. Aim at the target: it flashes green for 1.2 s when struck. A short blue expanding/shrinking burst marks an ordinary solid-surface hit. A nearby contextual prompt says **While bending, click LMB to shoot water.** It appears only after leaving the tutorial, while holding water near the target, and retires after a successful shot.
5. Test a shot near a wall, shooting while rapidly aiming, freezing the remaining water, manual melting, and dropping/reclaiming the remainder. Test **Backspace** with outstanding shots/effects. **R** and automatic player respawn clear projectiles/effects while preserving the established water/ice respawn behavior. Existing Esc/H help remains.

### Architecture and water accounting

- **WaterStream** remains authoritative for droplets and selected indices. Shooting extracts a fixed number of *selected* droplet units using stable compaction, keeping unrelated loose water and remaining held indices intact. The origin is the centroid of the paid leading droplets, not a camera muzzle. A full draw's emission allowance is not reset by shooting: early shots during acquisition may allow the original remaining draw to finish, but cannot create more than that batch's water.
- **StreamManipulator** samples LMB's press edge only while RMB was already holding water. New acquisition does not fire in the same press. F takes priority over LMB; release, source selection, scroll, freeze and targeted melt remain unchanged. Failed/blocked/cap-limited shots do not deduct water.
- **WaterProjectileSystem** is an optional Unity component on the existing water object, initialized by WaterStream for older stream scenes too. One update loop owns small ball/burst records. Their visuals have MeshRenderer/MeshFilter only: no per-ball Rigidbody, collider, particle fluid simulation or per-ball behaviour update. One shared 32-triangle droplet mesh matches existing water; a second shared 16-triangle burst mesh is created once. Both reuse the existing liquid material, with shadows disabled. Reset retains those two small reusable meshes; owner destruction disposes them.
- **WaterImpactReceiver** provides a single overridable ReceiveWaterImpact method on the struck collider's parent chain. The immutable **WaterImpact** payload includes integer WaterQuantity (droplet units), world point, normal, incoming velocity, source stream and absorbed flag. This has no dependency on fires, enemies or elementals. **WaterPracticeTarget** is the sole temporary implementation and uses a MaterialPropertyBlock for its green flash, without cloning a material.
- **EnvironmentalOnboarding** adds the optional target reference and one contextual instruction; the permanent panel stays disabled. WaterProjectileSceneBuilder/Validation are editor-only tools.

Water cost is an absolute droplet count: **40 = 25% of today's standard 160-droplet draw**. It is not 25% of the shrinking remainder. If you change dropletsPerDraw, adjust waterCost separately if you want the same ratio. In-flight balls retain only their delivered quantity, not 40 separately simulated droplets or a large snapshot. The total controlled + in-flight quantity is conserved by shooting. Impact or flight expiry consumes the projectile's quantity. No splash is added to WaterStream's liquid list.

### Inspector parameters

Select **Drawn water - persistent droplets > Water Projectile System**:

| Parameter | Initial value |
| --- | --- |
| Water Cost | 40 controlled droplets |
| Speed | 22 m/s |
| Radius | 0.18 m (0.36 m diameter) |
| Gravity | 0 m/s squared for a direct initial shot |
| Lifetime | 4 s |
| Aim Distance | 80 m, for selecting the world-space aiming point |
| Maximum Active Projectiles | 16 |
| Splash Lifetime | 0.3 s |
| Splash Radius | 0.55 m |
| Maximum Active Splashes | 12, replacing the oldest burst if full |
| Splash On Absorbing Surfaces | off |

Flight speed/radius/gravity/lifetime and delivered quantity are captured per shot. With nonzero gravity, the ball follows a ballistic arc; there is no automatic gravity compensation or moving-target prediction. Aim Distance picks the camera's target point; it is not a travel-distance clamp. Flight lifetime limits misses. Disabling the component clears its actors and prevents further shots.

The camera ray picks the nearest solid aiming point (or its maximum-distance point), then the velocity is calculated from the actual water origin to that point to account for parallax. The entire ball volume must be clear at spawn; there is no forward teleport/muzzle offset through nearby walls. Flight uses sphere sweeps in up-to-0.02 s segments and an overlap check for solids newly formed around it, including ice. Owner colliders are excluded. Trigger-only objects are ignored. Dense query-buffer overflow fails closed. Absorbing source footprints use the existing WaterSource plane/footprint and acceptReturnedWater rule, including colliderless puddles; absorbed hits omit the burst by default.

Impact handling is isolated in WaterProjectileSystem.ResolveImpact. It removes the ball, optionally makes one finite visual burst, and delivers one WaterImpact to a receiver. Water is consumed regardless of recipient; adding a future return-water policy can be localized here. Expiration produces no liquid/splash. Reset removes actors immediately from tracking and hides visuals; Unity completes Destroy at the frame boundary. Player reset is detected through the existing motor's ResetVersion. Target flash resets with the projectile system. No enemies, damage, health, fire or elemental behavior was added.

### Validation and performance evidence

**Aquarius > Iteration 04 > Validate Water Balls** tests the saved scene and restores the previous saved scene afterward. Save your edits first. It writes projectile04-validation.txt in the project directory and does not save its temporary test operations. It includes a repeated-fire CPU/resource test.

Passed: actual bending input-handler RMB acquisition; LMB-only rejection; acquisition/shoot and F/shoot priority; discrete presses; four shots from 160 units; correct world-space emission origin; remaining control; insufficient remainder; no extra emission allowance; target parallax hits and 40-unit payload; visible target flash; thin nearby wall blocking a **200 m/s** shot; embedded spawn rejection without water charge; owner exclusion; a solid appearing around an in-flight ball; basin absorption with no liquid refund; configurable gravity; projectile/burst lifetimes and active caps; disabled-component rejection; full reset; and the saved outdoor target and optional prompt.

The existing Iteration 03 liquid/ice/underfoot/scene validator and complete Iteration 02 tutorial regression also passed. All 18 sources, underfoot support/rejection, movement, climbing, ice expiry, manual reclaim, ice-built tutorial exit, outdoor descent and reset remain operational. Scene patching changed only the water object's component list and tutorial target reference/settings, added the grouped target/launcher records, and appended one scene root. Every other pre-existing scene record was preserved byte-for-byte, including the inactive legacy labels and trees.

An **actual Play Mode** probe passed frame-driven flight, target receipt, natural burst/flash expiry, projectile TTL, full-reset cleanup, player-respawn cleanup, deferred temporary-object destruction, and destruction of the two shared meshes when the owner component is destroyed. URP GPU previews of the practice target, ball in flight and impact were inspected: correct water appearance, visible green response/blue burst, no shader-error pixels. These probes use the same input-processing methods but do not replace human testing of actual captured mouse presses.

Measured repeated-firing workload: **200 shots across 50 complete draws**, up to four balls per batch. Recorded Editor runs were approximately **0.05-0.06 ms per shot creation** and **0.007-0.009 ms per sampled projectile-manager 1/60 s step**. After impacts and expiry there were **zero outstanding balls/bursts**, no temporary child mesh objects, and the native mesh count was stable after the two-mesh warmup. Queries reuse buffers and indexed source scans; there is no per-flight-step source enumerator allocation. At default caps visual geometry is at most 512 ball triangles plus 192 burst triangles, apart from the existing liquid and level. The target adds two primitive cubes. These are CPU/component/resource measurements, **not live FPS or whole-frame GPU measurements**; existing expensive dense-ice anchoring remains unchanged.

Reports/logs and the runtime probe are under .checkpoints/SourceLimitValidationProject (projectile04-validation.txt, projectile04-playmode.txt, projectile04-render.txt). Pre-change checkpoint: .checkpoints/before-projectiles04-*.zip. Preview images: Builds/Projectile04Preview.

### Known limits / approval gate

This is a low-poly ball and brief flat burst, with a floating placeholder target. No sound, aiming assistance, trajectory preview, projectile-water reclamation, physical splash droplets, Rigidbody impulse or moving-target prediction is included. Large balls/centroids close to complex terrain can conservatively refuse a shot; guide water clear of the obstruction. Very small remainders below the configured cost remain usable for bending/freezing but cannot fire. Existing absorbing sources consume shots; normal terrain consumes them on impact too.

Human playtesting remains for click responsiveness, head-origin readability during fast bending, shot speed/size/cost, burst visibility, optional-target discoverability, and same-machine live FPS. Shooting must remain optional and the complete tutorial should be replayed once by a person. No next iteration begins before approval.

## Previous iteration 03 - Water lifecycle and freezing freedom

Iteration 02 was human-playtest approved. The same PillarCourse scene, RMB bending, onboarding, movement, ledge climbing, outdoor sources and two disabled Joshua trees remain. No commit/push or new dependencies. Open **Aquarius > Iteration 02 > Open Environmental Onboarding** for playtesting. Reload the saved scene after stopping Play mode to receive the new scene settings/legacy-label cleanup; preserve any of your own unsaved edits.

### Behavior and Inspector tuning

On the existing **Drawn water - persistent droplets / WaterStream** component:

| Setting | Initial value | Meaning |
| --- | --- | --- |
| Expire Loose Water | on | Independent switch. Held water is immune. |
| Loose Water Lifetime | 15 s | Countdown begins on release; pickup/magnetic gathering refreshes it. |
| Loose Water Fade Duration | 3 s | Shrinks loose rendered droplets during the final part of their lifetime. Zero disables the shrink. |
| Expire Frozen Water | on | Independent switch for automatic ice expiration. |
| Frozen Water Lifetime | 30 s | Captured separately for each newly frozen structure. |
| Ice Warning Duration | 5 s | Final-seconds pulsing warm color. The ice remains opaque, fully shaped and fully collidable until expiration. |
| Reclaim Automatically Expired Ice | off | Default automatically destroys ice and its saved liquid snapshot. Enable only to experiment with refunding the snapshot on automatic expiry. Manual F melting always refunds water. |
| Use Tutorial Lifetimes | on | Region override; it uses the existing practice shelf transform and authored Room 2 bounds. |
| Tutorial Loose Water Lifetime | 30 s | More time to reclaim dropped water in Room 2. |
| Tutorial Frozen Water Lifetime | 60 s | More time to traverse the first construction in Room 2. |

Changing the global 15/30 s values does not change the tutorial overrides. Loose-water lifetimes are captured when released, ice lifetimes when created, using their position at that time; leaving the region does not reset a clock. Existing structures keep their captured deadline when you change the duration. Disabling an expiration switch pauses that category's clocks; enabling it resumes them. While water remains held it can be sculpted indefinitely. The regional override is part of the same simulation, with no separate tutorial solver. Room 2 is deliberately more forgiving, but novice timing still needs human evaluation.

Expired droplets are removed from the actual list with one stable compaction, remapping any held selection. Particle buffers and value-type list capacity are retained for reuse; there are no per-droplet GameObjects or a pre-existing object pool to return them to. Cosmetic basin return/absorption still works and can remove water sooner, without changing source stock. All 18 existing source rules/budgets remain intact. The main particle renderer and the disabled metaball experiment both respect the lifetime shrink.

Each ice structure uses its own age and captured lifetime. An inexpensive MaterialPropertyBlock changes its color during the final five seconds; no per-frame mesh rebuild, collider cooking, geometry shrink, alpha fade or shared-material cloning is involved. At expiry the owner removes the registry entry, disables collision/rendering immediately, clears the snapshot/contact cache, and destroys the structure and its runtime mesh. In Play Mode Unity completes native destruction at the frame boundary. Manual F melting retains full water reclamation, with a fresh loose-water lifetime. Other loose water resting on removed support wakes and falls normally.

### Freezing beneath the player

The old rejection was in **WaterIceSurface.Build**: an enlarged capsule query rejected any new ice overlapping the player, with the message 'Step clear of the water before freezing it.' This also rejected ordinary supporting ice under the feet.

The existing WaterIceSurface template now exposes **Allow Underfoot Freezing**, **Maximum Underfoot Lift** (0.35 m, with a hard safety cap of 0.5 m), and **Underfoot Clearance** (0.035 m). Settings are copied to each new structure. Turn Allow Underfoot Freezing off to restore the old blanket player-overlap guard.

The IcePlayerSupport creation-time helper looks for a walkable top close under the feet. It verifies a clear final capsule and an upward swept path against the environment, then uses CharacterController.Move for the small upward step. Only the newly formed overlapping ice is excluded during that movement; floors, walls and ceilings retain collision. Body-height ice, excess lift, crowded query buffers and insufficient headroom remain rejected. A failed freeze keeps the held water and does not move the player. The motor cancels any ledge catch and clears downward velocity after accepting support; it preserves horizontal motion and never adds an upward launch impulse. General movement/jump/ledge parameters were not retuned.

### Scene/UI cleanup and recovery

Three legacy TextMesh objects (one START and two WATER labels) are inactive in PillarCourse. They contained only transform/text/render components; the contextual EnvironmentalOnboarding system is retained. The DESTINATION landmark is unchanged. Both decorative Joshua trees remain inactive. Only five existing scene records changed: the three label activation flags, WaterStream settings, and the WaterIceSurface template settings; unrelated records were preserved byte-for-byte.

**R** continues to return the player to the tutorial start and release the held water; existing ice remains on its countdown. **Backspace** remains the full water/ice/source reset and releases all temporary structures immediately. **Esc** releases the cursor; hold **H** for recovery help. Automatic respawn behavior is preserved. Falls from expired ice use ordinary gravity/ground collision; there is no new fall-damage or rescue system.

### Validation and reproducible measurements

**Aquarius > Iteration 03 > Validate Water Lifecycle** runs deterministic liquid/ice/underfoot/scene checks and the complete Iteration 02 regression on saved scenes. Save your edits first. Test operations are not saved; the previous saved scene is restored. Reports are written to the project directory as lifecycle-*-validation.txt and onboarding02-validation.txt.

Passed independently, then again against the final saved scene: held-water immunity, 15 s release expiry and final shrink, recollection, disabled-expiry behavior, held-index remapping, ordinary freezing, basin returns; separate ice clocks, opaque warning with identical supporting mesh, automatic cleanup without liquid, manual reclaim, optional automatic reclaim, full reset; underfoot freezing while standing/moving/falling, bounded lift and preserved horizontal motion, walking/jumping on new ice, low-headroom and body-intersection rejection without movement, old-guard toggle, falling from expired ice, and ledge cancellation when support expires. Scene checks confirm the three old labels are inactive, tutorial overrides applied and contextual prompts retained. The full tutorial still passes the movement/ice-built exit/outdoor descent/reset checks.

An isolated **actual Play Mode** probe with shortened test clocks also passed frame-driven liquid/ice expiry, warning state, no automatic liquid refund, snapshot clearing, deferred mesh/collider destruction and full reset cleanup across frame boundaries. GPU URP renders of normal/warning ice and the cleaned water room were inspected: the warm warning is visible, the mesh and collider remain identical, and no shader-error pixels appeared.

Measured in the same isolated Unity 6000.3.26f1 project, using the same synthetic geometry and static scene, before and after. Each ice case uses 160 droplets per path, deliberately close/overlapping, and 100 sampled 0.02 s hover steps. These are Editor CPU microbenchmarks, **not live frame time/FPS**. Expiration is advanced deterministically after measuring surviving structures. Differences while structures are alive include timing noise; the anchoring algorithm has not been optimized.

| Initially live ice | Anchoring/hover ms per sampled step, before | After, while all still live | After advancing past lifetime: live ice/meshes |
| --- | --- | --- | --- |
| 1 | 0.0006 | 0.0003 | 0 / 0 |
| 5 | 0.0058 | 0.0058 | 0 / 0 |
| 10 | 4.66 | 3.93 | 0 / 0 |
| 20 | 24.64 | 22.35 | 0 / 0 |

Before the change all four cases retained their original 1/5/10/20 structures after waiting. After expiry all cases have no hover/anchoring work from those structures (measured loop below 0.001 ms). For 20 structures measured runtime mesh memory falls from **1,013,280 bytes to zero** after expiry; this measurement excludes managed buffers and the physics engine's internal allocations. Separate Physics.Simulate calls while structures were alive measured roughly **0.03-0.04 ms** per step in both runs; the expensive contact queries are counted in the anchoring/hover measurement, not that engine-step number.

Matched liquid workload: 20 draws, each guided for 2 s, then released, followed by a 2 s settling wait. Before: **3,200** active droplets. After: **1,120**, because earlier releases had expired. Average subsequent liquid simulation step was **4.55 ms before / 1.51 ms after**; particle upload was **0.56 / 0.21 ms**. After a further 16.7 s wait: **3,200 before / 0 after**; after-cleanup simulation cost was below 0.001 ms. Counts intentionally differ because this compares the same workload with and without expiration. It is not a claim that individual droplets became cheaper. Full process memory, rendering frame time and live FPS were not profiled.

Baseline/after JSON, logs and runtime-probe results are in .checkpoints/SourceLimitValidationProject (lifecycle-before.json, lifecycle-after.json, lifecycle-playmode-validation.txt). Screenshots are under Builds/Lifecycle03Preview. The pre-change checkpoint is .checkpoints/before-lifecycle03-*.zip. No commits or pushes.

### Focused human playtest and remaining limits

1. Complete onboarding with RMB and construct the first escape route; evaluate whether 60 s of frozen support and 30 s to reclaim releases are forgiving enough.
2. Outdoors, drop water and wait: it remains reclaimable, shrinks during the final 3 s, then disappears at about 15 s. Hold/recollect it to check immunity and refresh. Also drop water back on a basin to verify the earlier cosmetic return.
3. Freeze two paths several seconds apart. Each should warn with a warm pulsing color for its own last 5 s, then disappear at about 30 s outdoors (60 s in Room 2). Check that manual F melting before expiry still returns water. Observe normal falling if support expires beneath you.
4. Bend a low patch around your feet and press F while standing, moving and falling. Check small support formation, normal jump/ledge controls, and rejection beneath a low ceiling or with water through the torso. Please assess the feel of the brief upward step on irregular ice/rock edges.
5. Compare live FPS under the same view/resolution at 1/5/10/20 active paths and after expiration. **Dense surviving ice is still expensive**, particularly the existing recursive anchoring/contact probes. Expiry limits persistence; it does not remove the cost of many simultaneous young structures. A cap or anchoring optimization would require a subsequent approved iteration.

No projectiles, elemental interactions, additional sources, rock replacements, water sense, inventory or rescue objective were introduced. Await human playtest approval before starting the next iteration.

## Previous iteration 02 - Environmental onboarding

Open **Aquarius > Iteration 02 > Open Environmental Onboarding**, then Play. Stop Play mode and reload PillarCourse before testing if it was already open with unsaved scene changes; preserve your own edits when Unity asks. The scene remains the existing build entry. The two Joshua trees remain inactive. No commit or push was made for this iteration.

### Layout and playtest route

1. Spawn in the new sheltered movement lane. Walk and look around; a single bottom-center prompt introduces the relevant action. The open stretch suggests sprinting. Space clears the 0.6 m barrier. Jump toward the final 1.55 m ledge while holding forward to catch and climb it. Step down through the doorway into Room 2. No input-completion flags block traversal.
2. The original 14 x 12 m practice shelf and endless puddle are Room 2. Aim at the puddle and hold **RMB** to draw/guide water; release to drop it. Loose water can be picked up again. Scroll pushes/pulls along eyesight. Approach the far end while bending for the F-freeze prompt; aim at existing ice for the F-melt prompt. Completed instructions disappear during this attempt.
3. The exit ledge is now **2.8 m** above the practice floor, above the ordinary jump-plus-climb reach. Sculpt and freeze any useful construction to climb out. There is no required ice shape or hidden construction check. A terrace frames the existing outdoor rocks/course; a simple railed descent reaches the original grass. Tutorial instructions stop after reaching the terrace. Brief action-error feedback still works outdoors.
4. **R** restores the movement-room spawn and tutorial lesson state; it preserves water/ice as before. **Backspace** clears water/ice and resets source stock for a fresh attempt (existing functionality). **Esc** releases the cursor. Hold **H** for this small recovery overlay; the cursor-release overlay also advertises H. No permanent all-controls panel remains.

### Changes and tuning

- FirstPersonLook: optional legacy all-controls panel, disabled in this scene; crosshair retained. Either mouse button can recapture the cursor.
- StreamManipulator: RMB acquisition/release, matching hints, a testable input handler, and small success counters/aim state for prompts. Optional close-depth safety raises the near hold-distance floor to 1.65 m in this scene to reduce holding water inside/against the player. Toggle **Use Close Depth Safety** for A/B testing and tune **Close Depth Safety Distance** independently. It is off by default for other scenes. Original min/max depth and scroll sensitivity remain available. WaterStream spring/drag, momentum, shaping and head responsiveness were not changed.
- FirstPersonMotor: delegates optional ledge assistance to PlayerLedgeClimb and reports jump/sprint/reset observations. Existing movement/jump parameters are retained. PlayerLedgeClimb exposes Assistance Enabled, Forward Reach (0.7 m), Minimum Rise (0.1 m), Maximum Rise (1.05 m above current airborne feet), Landing Inset, Surface Clearance, Climb Speed (6 m/s), Jump Catch Window (0.9 s), and Ledge Mask. It requires a recent jump, forward intent, a near-vertical face and walkable top. Full capsule clearance and swept vertical/forward routes are checked before and during the climb; crowded query buffers fail closed. Six bounded face probes also cover thin ice. Melting/removing support cancels climbing.
- EnvironmentalOnboarding: a separate positional presenter on the new grouped layout. Exposes room bounds, prompt Z thresholds, exit height/threshold, font size and error-feedback duration. It observes actions but never gates movement or bends water. Costs one positional/state evaluation per frame; no scene-wide searches or physics queries in its frame loop.
- EnvironmentalOnboardingBuilder/Validation: editor-only layout/open and deterministic checks. The builder is idempotent and does not rebuild an existing Iteration 02 group. ChannelTestSceneBuilder's generated instruction sign now says RMB because it uses the same stream input.

The scene adds one grouped movement room and outdoor descent, opens the previous shelter's rear wall, moves the existing Player/spawn marker, raises the exit, and attaches the optional climb/prompt components. Existing materials (CourseRock, M_Ground, CourseDeck) and primitive colliders are reused. All 18 sources and unrelated outdoor objects/settings are preserved. No new textures, models, packages, fluid solver, combat, projectiles, fire, inventory, elementals or destination objectives were added.

### Validation and limits

**Aquarius > Iteration 02 > Validate Environmental Onboarding** validates a freshly loaded saved scene and restores the previous saved scene afterward. Save your own changes first. This supersedes the Iteration 01 layout-specific validator, whose original spawn/wall assumptions no longer apply. Validation performs temporary movements and water operations without saving them.

Passed in an isolated Unity 6000.3.26f1 copy of the actual saved scene: spawn support; walk/sprint/jump; Room 1 ledge and entrance traversal; valid static and generated non-convex ice ledges; ceiling/idle/stale-jump rejection; RMB input-handler drawing/release, camera-depth scrolling, freeze, targeted melt and loose pickup; contextual movement/scroll/freeze/melt prompts; close-depth toggle; movement-only exit rejection; a generated **160-droplet** ice ramp reaching the outdoor terrace; walking the descent onto original grass; prompt completion and R recovery. The synthetic ramp is a collision/traversal test, not an installed solution or a simulation of novice sculpting. Four GPU URP previews were inspected for spawn, water room, overview and outdoor landmark framing, with no shader-error pixels.

Performance evidence: active saved-scene mesh triangles are **1,185,696**, versus **1,185,540** after disabling the trees (net +156). Prompt evaluation averaged about **0.0004 ms** per call in an Editor CPU microbenchmark. Ledge checks run only while attempting a recent-jump catch or climbing. These are not live frame-rate measurements; no claim is made that the earlier FPS problem is solved. Original repeated ice-contact checking and high-detail outdoor rocks remain unchanged.

Still requires human Editor/build playtesting: captured real mouse/RMB input, prompt pacing and text readability at different resolutions, novice freeform ice solutions, close-water tactile feel, irregular/moving ice edges, and a same-machine live FPS comparison. This is a greybox layout with open roofs, simple box walls and the pre-existing outdoor world labels; no visual overhaul or complete reveal sequence. Checkpoints before implementation and before the scene patch are under .checkpoints/before-onboarding02-*. Preview images are under Builds/Onboarding02Preview. Await playtest feedback/approval before further development.

## Previous entry: Iteration 01 isolated starting area

PillarCourse now starts on a sheltered 14 x 12 m raised rock shelf. An endless oval puddle is visible and selectable from the spawn, with clear floor for experimenting. The surrounding shelter and higher front ledge isolate the space and provide geometry for a later exit lesson. The original course and all 17 earlier water supplies remain in place; the new puddle brings the total to 18.

Use Aquarius > Iteration 01 > Open Starting Area to open the scene, select the grouped area and frame it in Scene view. The editor-only builder adds the group only when missing; it does not overwrite later layout edits. The actual placed Player transform remains authoritative for spawn/reset. The Spawn marker records the authored pose; moving the marker alone does not move the Player. The Future onboarding expansion anchor and exit ledge are layout placeholders, with no new triggers, prompts or progression scripts.

The existing controller caches its placed pose in Awake, so R resets to this shelf. Inputs, water response, rendering choice, source behavior, ice mechanics and the existing build-scene list are unchanged. No new meshes, materials or textures were imported; primitives use existing CourseRock, M_Ground and CourseWater materials. The new puddle uses the existing WaterSource/StreamManipulator registration.

Validation: safe capsule clearance/support, initial puddle visibility and actual draw selection (about 4.84 m), retained sources, walking/jumping/sprinting/reset, drawing/manipulating/freezing/solid ice/melting/pickup passed in the isolated Unity scene. The working scene patch preserves every pre-existing serialized block except player pose, source registration and scene roots. The archived pre-change scene is under .checkpoints/before-isolated-start-*.

Iteration boundary: this is a greybox starting space, not a complete onboarding sequence. No RMB/control/prompt changes, water smoothing changes, projectiles, ledge assistance, fire, elementals or inventory were added. The future full exit route and human readability/fun still need playtesting. The grass outside remains safe; no new ground-respawn hazard was introduced.

# Current prototype

Latest local playtest: stronger floating-ice bobbing and stationary floor/wall-connected ice. The gradient attempt was reverted after visible rendering artifacts; the original water renderer is restored. See READABILITY_AND_CONNECTED_ICE.md.
Latest local playtest: gentle ice bobbing, a smaller spherical resting cloud, and closer fast-gesture head tracking. See WATER_FEEL_POLISH.md for tuning and three separate checks.
Current feel iteration: timed tail catch-up keeps slow guidance compact; quick gestures leave a stretched curved wake that can be frozen. See FOLLOWING_STREAM_TAIL.md.
Current playtest: **Aquarius > Open Pillar Course**. The earlier thin stream/ice behavior is restored, with one adjustment: a free following tail instead of a source anchor. See FOLLOWING_STREAM_TAIL.md. The finite-water/fire experiment is banked outside Assets; wait for feedback before expanding this step.

Latest control update: scroll while bending to push/pull water along camera forward. Held water now has coherent physical waves and catch-up resistance. See WATER_TACTILE_CONTROLS.md for Inspector settings, independent tests, and validation results.

For the new representative level, use **Aquarius > Open Pillar Course**. See PILLAR_COURSE.md for the level and BRAINSTORMING_WORKBENCH.md for the planned SCAMPER process. The existing sandboxes below remain available.

Use **Aquarius > Open Freeze Traversal Test** for the latest draw/drop/re-bend and independent ice construction. See INDEPENDENT_ICE.md for current freeze/melt controls and test steps. See SANDBOX_POLISH.md for smoother ice, rounded droplets, and the current 1 m jump. Earlier scenes remain available for comparison.

# Movement milestone

In Unity, let scripts import, then choose Aquarius > Open Movement Test and press Play.
If the menu has not appeared, use Assets > Refresh and check the Console.
The editor builder creates Assets/Scenes/MovementTest.unity on its first successful import.
It preserves the currently open scene and does not change build settings.

Controls: WASD, mouse, Space (1 m prototype jump), R (reset), Escape (release cursor), click (resume).
Select Player to tune FirstPersonMotor and FirstPersonLook in the Inspector.
Changes made during Play Mode are temporary unless copied back after stopping.

Acceptance checks:
- Walk forward and diagonally: diagonal speed should not be faster.
- Walk into the back/left walls: no passing through them or camera clipping.
- Walk over the 0.10 m step; test the small jump on the 0.22 m block.
- The 1 m ledge should remain inaccessible from the floor.
- Ascend and descend the green 20-degree ramp without hopping or losing ground contact.
- The red 50-degree ramp should reject uphill movement and slide the player down.
- Holding Space must not repeatedly jump; pressing in midair must not double jump.
- Walk off the open floor edges: falling below -8 m resets the player.
- Escape releases the cursor and stops new movement input; click resumes without a sudden look jump.
- Check the Console for exceptions while repeating these tests.

Validation: the three scripts compile together against Unity 6000.3.26f1 and the project's Input System assembly. Interactive Play Mode testing is still required.

No water deformation, freezing, bridge course, or fall-damage system is included in this milestone.







