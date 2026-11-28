# Falling 02 - Impact and camera feedback without punishment

Status: implemented; awaiting human playtest approval. Falling 01 approval was supplied in the new report. This iteration strengthens walking/falling presentation, corrects one puddle and disables current health/death consequences. Ice melting, landmark objectives and portable water remain unimplemented next priorities. No commit/push.

## Open and play

Reopen **Aquarius > Awakening A > Open Natural Cave** or **Exploration 01 > Open Valley** to load the updated **Assets/Scenes/Valley01.unity**. Sandbox access and Build Settings are unchanged.

The player can now land after severe falls and continue moving without losing health, dying, being stunned or automatically respawning due to severity. Manual R and below-world recovery remain. Safe pond detection remains active and softens the landing response. No health counter, damage text or red damage flash is drawn.

## Previous and updated head bob

**Player > First Person Head Bob** (serialized Valley values):

| Parameter | Before | Now |
| --- | --- | --- |
| Vertical Amplitude | 0.025 m | 0.045 m |
| Lateral Amplitude | 0.011 m | 0.018 m |
| Walking Frequency | 1.8 cycles/s | 2 cycles/s |
| Sprinting Frequency | 2.6 cycles/s | 3.1 cycles/s |
| Blend Speed | 12 /s | unchanged |
| Bending Amplitude Multiplier | 0.25 | unchanged |
| Maximum Camera Offset | not coordinated | 0.18 m combined cap |

Actual horizontal movement still drives bob. Blocking movement against a wall does not generate bob; jumping/climbing suppresses its oscillation. Sprinting uses a faster rhythm. These are scene settings; script defaults were not substituted for existing serialized values.

**Use the Enable Head Bob field to disable only bobbing.** This component is now the sole camera-position writer for all positional effects; disabling the component itself restores the baseline and stops applying the other camera offsets as well.

## One coordinated camera position

FirstPersonHeadBob applies its own bob offset plus PlayerFallPresentation.CameraOffset once, then clamps the total to Maximum Camera Offset. PlayerFallPresentation computes an offset only; it never writes camera position. FirstPersonLook continues owning look rotation. No camera effect rotates aiming, changes FOV, moves the physical capsule, alters movement input or adds a recovery animation.

This avoids two scripts overwriting each other's transforms or accumulating offsets frame after frame. Reset clears both channels. Disabling presentation restores its channel; all effects settle to the original local eye position.

Camera translation necessarily changes the ray origin slightly. Rotation/aim direction remains unchanged; both bob and falling feedback are reduced while holding water. Automated bending tests confirmed that water stays held at full quantity through falling and impact. Actual captured-mouse comfort remains a human check.

## Hard-landing body compression

**Player > Player Fall Presentation > Landing Body Compression**:

| Parameter | Default |
| --- | --- |
| Enable Landing Impact | On |
| Minimum / Maximum Impact Offset | 0.04 / 0.16 m |
| Impact Duration | 0.32 s |
| Impact Attack Fraction | 0.12 (about 38 ms) |
| Safe Water Impact Multiplier | 0.3 |
| Bending Camera Multiplier | 0.25 |

The existing landing observer publishes raw impact speed and normalized severity once per contact transition. A significant landing compresses the camera downwards, quickly reaches its peak, then smoothly recovers. Severity interpolates the minimum/maximum displacement. Normal jumps and low drops do not trigger the extra impact. The designated pond gives the same response at 30% amplitude. An impact replaces the prior pulse rather than adding unbounded motion.

The significance threshold still comes from **Player Fall Damage > Safe Impact Speed = 11 m/s**, and the severity curve retains its original 23 m/s full-severity setting/exponent. Their names are historical; they now also drive feedback with damage disabled.

## Falling instability

**Player > Player Fall Presentation > Falling Camera Translation**:

| Parameter | Default |
| --- | --- |
| Enable Falling Shake | On, independent toggle |
| Shake Start / Full Speed | 10 / 25 m/s downward |
| Shake Amplitude | 0.026 m |
| Shake Frequency | 5.5 |

Smooth coherent noise produces lateral, vertical and small depth translation as speed increases. It does not use random frame-to-frame samples or camera rotation. Ground contact fades the falling component while landing compression takes over. Ordinary jumps stay below its activation threshold. Bending Camera Multiplier reduces falling translation and compression while water is held. The shared 0.18 m camera cap limits combined motion.

## More pronounced speed lines

**Player > Player Fall Presentation > Falling Speed Lines**:

| Parameter | Before | Now |
| --- | --- | --- |
| Maximum Line Opacity | 0.28 | 0.65 |
| Maximum Line Count | 16 | 48 |
| Minimum Line Count | fixed | 14, density rises with speed |
| Start / Full Speed | 8 / 25 m/s | unchanged |
| Centre Clear Fraction | implicit | 0.65 |
| Maximum Line Length | modest fixed blend | 0.28 of radial edge distance |
| Maximum Line Thickness | about 1.5 px at 900p | 3.5 reference px, varied/scaled |
| Turbulence Frequency | none | 4 |
| Fade Speed | 8 /s | unchanged |

Stable irregular angular spacing, smoothly varying lengths/widths/opacity and faster outward motion create increasing turbulence. Individual streaks fade at their cycle boundaries; there is no random flashing or per-frame object creation. The central 65% region remains clear of streak origins. Effects can be disabled independently. No motion blur, extra audio or full-screen damage tint was added.

## Health/death disabled, severity retained

**Player > Player Fall Damage > Enable Fall Damage = Off**, and the script default is also off. The existing health/damage calculation is retained behind that explicit banked toggle for future work, but the current playable scene does not consume health or trigger severity-based respawn. Health/death UI has been removed from the presentation script rather than merely hidden behind a stale serialized field.

LandingCount, LastImpactSpeed, LastLandingSeverity and safe-water classification remain available for camera feedback. Manual reset, out-of-bounds recovery, approved ledge cancellation, jump buffering and underfoot ice support are unchanged; FirstPersonMotor.cs was not edited in this iteration.

The historical Falling 01 validator now temporarily enables damage only for its explicit banked tests and restores the original setting in finally. It does not persist damage being re-enabled in the playable scene.

## Left puddle: confirmed cause and correction

The affected source is **Natural pool 1**, west of the cave exit at X=-20, Z=-25. Measurements found its flat cylinder surface **6.14 cm below terrain at one edge and 33.8 cm above it at another**. It crosses multiple non-coplanar terrain triangles; a simple height adjustment cannot align the full surface.

Only this source was changed. A static 129-vertex / 224-triangle surface is baked to the existing terrain, with a small clearance to avoid intersection at terrain triangle breaks. The thick cylinder side is gone and this thin water surface no longer casts a solid-object shadow. Measured triangle-centroid clearance is **4.4-10.0 mm**. Its parent center Y moves from 0.82396 to 0.78411 m; X/Z placement and original visible footprint remain.

**Valley 01 - Blockout > Water sources - endless and inactive until drawn > Natural pool 1**:

- Water Source > **Use Surface Mesh Picking = On** only for this fitted source.
- Water surface child uses **Assets/Prototype/Valley/Falling02/LeftPuddleSurface.asset**, with identity local position/rotation/scale.
- Existing material, endless draw supply, ownership/quantity, return behavior and source registration are retained. Other sources and terrain are unchanged.

Picking now intersects this actual visible mesh rather than an imaginary flat plane. The mesh's vertices/indices and triangle footprint bounds are cached once. Vertical settled-water return checks cheaply reject most triangles before exact testing; other sources retain their original fast plane path. There are no new runtime terrain rays, colliders or surface rebuilds. Scaled/tilted selection was validated.

The mesh is a static fit to the current terrain. Changing terrain or repositioning/scaling the puddle can require refitting its shape; selection follows transforms, but it does not resample terrain automatically. Builder code is an explicit one-time editor migration and will not overwrite hand edits on opening the level.

Before/after GPU previews are in **Builds/Falling02Preview**: 01-left-puddle-before/after.png and 02-from-exit-before/after.png. They use matching relative framing; the close-view camera follows the source's corrected center height. No live camera-effect comfort claim is made from these stills.

## Validation

At 30/60/144 Hz with native CharacterController moves:

- Small drops/ordinary jumps add no shake or impact. Moderate and severe drops scale visibly; severe pulse peaks range **0.1555-0.1599 m**. Lines and shake rise with speed; all camera channels return to neutral.
- Repeated severe falls preserve health, damage/death counters and reset version. Pond responses are softer; outside shoreline contact receives solid-impact feedback.
- Rotation/aim direction is unchanged, total offset stays bounded, and shake/impact/line toggles work independently.
- Water remains held at full 160-droplet quantity through significant falling/landing, with attenuated translation.
- Actual anchored and hovering generated ice, an irregular outdoor rock, a catch interrupted by disappearing ice, retreat, reset while falling and original below-world recovery pass.
- Every corrected-puddle triangle centroid is selectable on its actual visible surface; terrain clearance, scaled/tilted picking and cosmetic returned-water recognition pass.
- Existing cave/valley checks pass: both alcoves/chamber approaches, movement/climbing, eleven source acquisitions, water-required exit using generated ice, reveal, pond descent/walk-out and reset. Existing ledge, water, projectile, lifetime and jump-buffer regressions pass.
- Banked damage tests still pass with their temporary opt-in and restore the playable setting afterward.

Real Play Mode checks passed **three dry impacts at about 28.5 m/s and a pond impact at 28.8 m/s**, with health remaining 100 and no death/reset. Movement continued immediately after landing. The automatic camera writer applied the submitted offsets without rotating look; pond translation was smaller. The batch window was unfocused, so captured presentation was explicitly stepped; these observations do not replace focused Game view testing of the full animation/overlay.

Reusable menu: **Aquarius > Falling 02 > Validate Refinement**. Reports are under **Builds/Falling02Preview**. Save edits before editor validation; the interactive validator restores the prior scene setup.

## Performance

Static Valley triangles: **9,775**, up from 9,631 (+144, about 1.5%); colliders remain **46 including the player**. No additional runtime particles, materials, game objects or meshes are created per frame. Puddle terrain sampling occurs once in the editor.

Editor microbenchmarks after warm-up:

- Active falling presentation math: approximately **0.000326 ms/step**, 0 managed bytes across 100,000 measured steps.
- Corrected-source vertical mesh picking: approximately **0.003036 ms/pick**, 0 managed bytes across 10,000 warmed picks. Cached footprint rejection reduced this from about 0.0169 ms before that optimization. Oblique aiming uses the exact triangle path, on this source only.

These exclude GUI rendering, physical movement, and the cost of a full active scene. The denser overlay can draw up to 48 small textured quads, so compare actual Game view performance with effects on/off at matching resolution/quality and water/ice counts. No acceptable-live-FPS claim is made from these CPU measurements.

## Preservation and files

Only nine existing scene records change: three player component settings, five affected-puddle records and root registration for an empty editor migration marker. Approved cave geometry/lights, terrain, landmark transforms, other source data, original sandbox scene and Build Settings are preserved. Default-only mesh-picking serialization on untouched sources was omitted to keep their records identical; their default remains false.

Modified runtime scripts: **FirstPersonHeadBob.cs**, **PlayerFallPresentation.cs**, **PlayerFallDamage.cs**, **WaterSource.cs**. Modified editor script: **FallingValidation.cs** (restore its damage opt-in). Added editor-only **Falling02Builder.cs**, **Falling02Validation.cs**, the one puddle mesh/folder and metas, this report/meta. Updated README/backlog. No commits/pushes performed.

Checkpoint: **.checkpoints/before-falling02-20261128-214327**.

## Human approval checklist

1. Reopen Valley01. Compare walking/sprinting bob and reduced movement while bending. Use Enable Head Bob and the independent shake/impact toggles for comfort comparisons.
2. Jump normally, then take progressively larger dry falls. Look for a clear body-compression tick, a quick recovery and immediate movement, with no health UI/death.
3. Try repeated severe falls, pond center/edges, irregular rocks, anchored/floating ice and disappearing ice during a catch. Verify safe pond feedback feels softer.
4. Manipulate water during falling and on landing. Check centre-screen visibility and whether the increased motion interferes with precise guidance.
5. Inspect and draw from the puddle left of the cave exit. Check all edges, release/reclaim/return and normal source behavior.
6. Reset during a fall and test out-of-bounds recovery. Compare live FPS/comfort with the stronger effects on/off.

Stop for approval before the next implementation. The explicit next priorities are **1) gradual readable physical/visual ice melting, 2) meaningful landmark objectives, 3) portable water available for early testing without the final acquisition quest**. Environmental decoration/narrative and other banked systems are deferred behind those priorities.
