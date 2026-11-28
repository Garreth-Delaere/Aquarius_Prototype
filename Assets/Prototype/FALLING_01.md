# Falling 01 - Landing damage, safe water, feedback and cave exterior

Status: implementation complete; awaiting human playtest approval. Authorized scope: slightly stronger head bob, falling damage, designated safe pond landings, falling-speed lines and isolated cave exterior correction. No commit/push. No floating island, waterfall, companion, collapsing path, gourd or quest was implemented.

## Open and test

Reopen **Aquarius > Awakening A > Open Natural Cave** or **Exploration 01 > Open Valley** to load the updated **Assets/Scenes/Valley01.unity**, then Play. The sandbox remains **Aquarius > Open Pillar Course**. Damage/presentation components are enabled on the Valley player only; existing sandbox scene data is unchanged. Build Settings is unchanged.

Normal jumps, low drops and approved climbing remain safe. Higher dry landings reduce prototype health. More severe impacts cause more damage. At zero health, the existing player reset returns to the cached tutorial spawn and refills health. R also restores health. There is no passive regeneration or persistent health HUD; a brief hard-landing message shows damage and remaining health, with a subtle red border flash. Safe pond landings prevent new damage but do not heal prior injuries. Water, ice and source quantities follow their existing reset/lifetime behavior; death adds no resource refund or duplication.

## Landing implementation

FirstPersonMotor now optionally calls PlayerFallDamage around its existing movement step. It records downward velocity before the short grounding probe can slow the final approach, retains the peak for the current fall, and consumes it only on actual CollisionFlags.Below. A previously consumed impact is not recorded again while standing. Wall contact alone does not cause damage.

Existing active-climb handling cancels fall history; interrupted climbs restore their ordinary downward movement and start collecting the subsequent fall anew. Reset/respawn and existing underfoot ice-support recovery clear pending fall history. This preserves existing motion and does not add an emergency platform or ice cushioning mechanic. Normal gravity, jump buffering, slope/ledge reach, collision paths, water control and capsule dimensions are unchanged.

The observer reuses native controller contact callbacks. Only a potentially damaging landing with no native contact record can use one short fallback ray to identify its support (also useful in editor-driven validation). There are no new continuous ground probes. Fatal reset happens before a buffered landing jump can bypass the consequence.

### Player > Player Fall Damage

| Setting | Default | Meaning |
| --- | --- | --- |
| Enable Fall Damage | On | Independent damage toggle |
| Maximum Health | 100 | Prototype health; restored on reset/death |
| Safe Impact Speed | 11 m/s | No damage at/below this downward speed |
| Lethal Impact Speed | 23 m/s | A full-health player loses all health at/above this speed |
| Severity Exponent | 1.3 | Shapes intermediate damage growth |
| Minimum Safe Water Depth | 1.2 m | Required authored depth classification |
| Safe Water Landings | Landing pond only | Explicit eligible water surfaces |

At unchanged gravity 18 m/s², ideal dry-drop equivalents are roughly 3.4 m for damage onset and 14.7 m for full-health fatal impact. These are explanatory approximations, not height-based damage rules; collision, initial velocity and steps affect actual landing speed. Ordinary 1 m jumps and automated 2 m drops caused no damage. Health persists across nonfatal falls; no combat/health progression system was added.

## Safe pond: explicit prototype classification

The pond has **SafeWaterLanding**, linked to its existing WaterSource and the actual valley terrain bed collider. Protection requires all of:

- Enabled source/protection and enough authored effective depth.
- Central foot position inside the existing visible ellipse, including source/surface scaling.
- Contact with the designated bed collider near the water surface.

Ice, rocks or other colliders above the pond do not inherit protection. Ordinary puddles remain water supplies and are not automatically safe landing surfaces.

Find settings under **Valley 01 - Blockout > Water sources - endless and inactive until drawn > Landing pond - future safe landing surface > Safe Water Landing**:

| Field | Default | Purpose |
| --- | --- | --- |
| Source | Existing pond WaterSource | Uses its current visible/selectable footprint |
| Bed Collider | Valley terrain collider | Rejects landing on ice/rocks over water |
| Effective Depth | 3 m | Authored safe-water classification |
| Bed Contact Tolerance | 0.2 m | Permitted surface-to-bed-contact separation for this shallow greybox |

**Effective Depth is metadata, not measured physical depth.** The approved pond geometry remains shallow/walkable; there is no swimming or new pond fluid simulation. This deliberately preserves the approved descent and walk-out. A future genuinely deep pond needs corresponding bed/contact settings or surface-entry behavior; this component does not solve swimming. Other sources require deliberate designation and registration on Player Fall Damage before protecting landings.

## Falling-speed and damage presentation

### Player > Player Fall Presentation

| Setting | Default |
| --- | --- |
| Show Speed Lines | On |
| Speed Lines Start / Full Speed | 8 / 25 m/s downward |
| Maximum Line Opacity | 0.28 |
| Line Count | 16 |
| Fade Speed | 8 /s |
| Line Color | Pale cyan |
| Show Damage Feedback | On |
| Damage Feedback Duration | 3 s |
| Feedback Font Size | 22 |
| Damage Flash Opacity | 0.22 |

Small streaks move near screen edges; their strength increases with downward speed and fades after landing, climbing or cursor release. The central aiming area stays clear. Reset clears speed feedback. Damage text/flash reflect actual damage events; a fatal event reports the return to start. No motion blur, camera shake, FOV change, audio or new inputs were added. Both presentation options can be disabled independently of damage.

The batch editor was unfocused. Falling intensity and native health behavior were validated with explicit captured presentation steps; actual focused overlay readability/comfort remains a human Game view check. Batch ScreenCapture did not produce usable UI images, so no screenshot is presented as visual verification of the speed-line/damage overlay.

## Slightly stronger head bob

Select **Player > First Person Head Bob**. Serialized Valley values are now **Vertical Amplitude 0.025 m** and **Lateral Amplitude 0.011 m**, previously 0.018/0.008 m. Frequencies, blend speed, toggle and **Bending Amplitude Multiplier 0.25** are unchanged. These are scene values, not changes to script defaults. All existing head-bob behavior, pose restoration and aim-rotation preservation remain intact; original FirstPersonHeadBob.cs is unchanged.

## Cave exterior investigation and fix

Ground-level captures reproduced exposed structural undersides and a visibly suspended interior pool. The approved cavern consisted of inward-facing thin surfaces and an upward-facing floor without an enclosing exterior mass. Backface culling and missing foundation geometry exposed what should have been contained inside rock. The report's reference images were not attached; the exact supplied viewpoint cannot be confirmed.

Added **Falling 01 - Cave exterior rock envelope** with a low-poly outward-facing shell, front facade fitted around the approved opening, a solid terrace foundation and three shared low-poly rock outcrops. The interior meshes, colliders, lights, water source and both chamber approaches are preserved. Exterior renderers do not cast shadows, preserving the approved interior lighting. Preview-only URP light metadata was removed before delivery to avoid unrelated serialized changes.

The large decorative shell/front/crown have no colliders. Accessible foundations use two simple boxes, a 12-triangle terrace collider and two existing 44-triangle outcrop meshes. The exterior is a visual containment correction, not a newly designed climbable exterior route; deliberately approaching decorative upper surfaces through ice is outside validated traversal coverage. A coherent floating island/rim observation experience remains a separate iteration.

Under the exterior root, edit individual Transforms/materials as usual. Meshes are saved under **Assets/Prototype/Valley/CaveExterior**. Shell/facade structural changes require mesh/editor-builder edits; the editor-only migration refuses to overwrite an existing exterior root.

Matched screenshots at **Builds/Falling01Preview**:

- 01-east-ground-before.png / 01-east-ground-after.png
- 02-west-ground-before.png / 02-west-ground-after.png
- 03-pond-ground-before.png / 03-pond-ground-after.png

These are real GPU URP captures from identical camera poses. The fix is inexpensive greybox rock, not final art.

## Validation results

Automated native capsule steps at 30/60/144 Hz passed:

- 2 m safe drop; damaging 5 m and more severe 10 m drops; fatal 20 m drop; pre-probe impact speed preserved; no repeated damage after landing.
- Ordinary jumps, damage-off toggle, R/reset and existing underfoot-ice support clear stale fall state.
- Pond centre and inside shoreline protect; outside shoreline, shallow effective depth and disabled protection do not. Scaled visible pond footprint updates protection. Safe water does not heal existing injury.
- Generated ice and rock over the pond cause solid landing damage; wall-side contacts during falling do not count as landings.
- Generated ice disappearing mid-catch cancels climbing, discards pre-catch fall speed and permits retreat without stale damage.
- Existing cave/valley checks pass: safe spawn, natural stones, both observation nooks/chamber approaches, all eleven source draws, water-required exit with generated ice, preserved reveal, actual terrace-to-pond drop, pond exit and resets.
- Original real-rock climbing safety, jump buffering, water positioning, lifetimes, underfoot freeze, projectiles and sandbox tutorial regressions pass.

Real Play Mode additionally passed: dry landing at **16.39 m/s caused 35 damage once**; pond contact at **22.48 m/s preserved health**; fatal impact returned to the cached tutorial spawn with full health; actual held Space across repeated landings produced one jump, no repeat. The runtime harness controls movement/presentation for reproducibility; human captured-device feel still requires approval.

Preservation check: **301 original cave/outdoor records** compared; only the pond GameObject gains its explicit protection component. All approved interior meshes, colliders, lights and transforms remain byte-identical, as do the terrain, landmark/source transforms, sandbox scene and Build Settings. All old runtime scripts except the intentionally hooked motor are unchanged. Water quantity/ownership logic is untouched.

Reusable menu: **Aquarius > Falling 01 > Validate Landing Safety**. It uses saved Valley01 and temporary test geometry, writes a report, and restores the prior scene setup when run interactively. Existing cave/valley/safety validators remain available. Save edits before validation.

## Performance findings

Valley geometry: **9,631 triangles**, previously 9,340 (+291, about 3.1%); **46 active colliders including the player**, previously 41. Only three small mesh assets are added; outcrops reuse the existing 44-triangle mesh. No new fluid simulation, continuously emitted particles, postprocessing or expensive decorative assets were enabled.

Controlled matched exterior render-request CPU timings (same process/URP, 1440x900/FOV70, ABBA order, 30 warmups/80 samples, RTX 5070 Laptop):

| Pass | Median | p95 |
| --- | --- | --- |
| Before A1 | 1.044 ms | 1.299 ms |
| After B1 | 1.077 ms | 1.333 ms |
| After B2 | 1.133 ms | 1.561 ms |
| Before A2 | 1.120 ms | 1.651 ms |

Warmed observer + presentation math air-step measured **0.000155 ms/call**, with **0 managed bytes across 100,000 steps**. This excludes capsule movement, landing-only protection/fallback and GUI drawing. Strings/style are prepared on damage/first GUI use rather than during every normal math step. Speed-line rendering uses up to 16 small textured quads, plus brief damage feedback.

These are controlled editor CPU measurements, not GPU frame time or live FPS. Submission can include GPU waits and timing variance. Human same-machine comparison at matching resolution/quality and water/ice counts is still required, including overlay on/off. Existing accumulated-ice costs remain unchanged.

## Human playtest approval checklist

1. Reopen Valley01, complete both cave approaches/tutorial and compare head bob on/off. Assess bending precision and comfort.
2. Drop from low heights, then progressively higher dry rocks/ice. Check severity, readable damage, one event per landing and full-health fatal reset.
3. Drop from the cave terrace into the pond. Test its centre, shoreline and nearby dry grass. Landing on ice/rocks above water should still be a solid impact.
4. Try jumping, buffered landings, steep catches, underfoot freeze and ice expiration mid-climb. Check retreat and normal gravity after failures.
5. Tune speed-line opacity/thresholds or disable the effect. Check central visibility, screen-edge motion and damage text at your resolution.
6. Inspect the exterior from both pond shores and below the cave, then check the approved interior/reveal. Decorative upper exterior surfaces are not a newly validated traversal area.
7. Compare live FPS with overlays on/off and matched water/ice counts. Test R and below-world recovery.

Stop for feedback/approval before the next implementation. The latest floating-island, waterfall, any-order three-component container quest and ambient wildlife concepts are banked only.

## Files and checkpoint

Modified: **FirstPersonMotor.cs**, **Valley01.unity**, README and brainstorming backlog. Added: **PlayerFallDamage.cs**, **SafeWaterLanding.cs**, **PlayerFallPresentation.cs**, editor-only **FallingIterationBuilder.cs**, **FallingValidation.cs**, this report and associated metas; **CaveExterior** folder with ExteriorEnvelope, FrontFacade and TerraceFoundation mesh assets/metas. Reports/comparison captures are under ignored Builds/Falling01Preview. Checkpoint: **.checkpoints/before-falling01-20261128-161323**. No commit/push.
