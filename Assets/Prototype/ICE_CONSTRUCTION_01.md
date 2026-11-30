# Ice Construction 01 — Continuity & Shape

Implemented in Unity 6000.3.26f1; awaiting human playtest approval. No commit or push. The preceding onboarding iteration is approved; this document supersedes older pending-status entries.

## Changes and cause

Progressive freezing used very short, independently smoothed patches, with a 0.8 m connection tolerance. This produced redundant cross-sections and abrupt joins; averaging longitudinal droplet spacing into platform width also exaggerated bulges. Existing geometry could already form longitudinal ramps, but its cross-section frame stayed world-up.

The new construction uses a bounded tail context (normally 20 droplets), joins only within the same structure, and raises the connection tolerance to **1.6 m**, clamped to 2.5 m. Actual neighboring droplet gaps determine connectivity. New cross-sections blend into the frozen endpoint over 0.65 m; already-frozen vertices remain unchanged. Ordering metadata prevents a curled path from accidentally reusing old context. Large gaps and separately drawn structures remain separate. Within one drawing session, disconnected pieces can still belong to the same targetable structure, as before.

Deck frames follow the three-dimensional path tangent. Smoothed signed curvature determines a bounded bank: mirroring a turn reverses its bank; straight paths stay neutral. This changes the walking surface itself, including its matching collision. It introduces no new input, roll control, slippery traction or surfing physics. Very short isolated blobs retain the existing compact fallback.

RMB guidance, LMB tail-to-tip freezing and pause/resume, liquid control, targeted F melting, gradual natural melting and quantity accounting are preserved. Liquid forces, movement, camera feel, freezing cadence and audio were not changed.

## Onboarding corrections

The user located the missing screenshot issues at the exit throat and the recovery slopes throughout the caves. Six short stone collars cover recovery-ledge joins; lower and upper lips cover the throat aperture overcut. One shared visible mesh, eight local BoxColliders and one small precise underfloor MeshCollider avoid a cavern-sized collision bounds. Bedrock below the unchanged walking surface closes the remaining floor-to-wall daylight sliver. The original slope tops, intended opening and route remain intact. These are focused seam repairs, not a cavern redesign; inspect them in person because the original screenshots were unavailable.

The hint is now exactly **“Follow the spirit to the water.”** A few dialogue lines were shortened without changing progression.

## Modified assets

- `Assets/Prototype/Scripts/WaterIceSurface.cs`: continuity, decimation, path frames/banking, candidate transaction and render/collision agreement.
- `Assets/Prototype/Scripts/FrozenWaterStructure.cs`: bounded construction context and one reusable scratch candidate per structure; cleanup.
- `Assets/Prototype/Scripts/WaterStream.cs`: uses the clamped connection tolerance for both freeze paths.
- `Assets/Prototype/Scripts/CavernRescueOnboarding.cs`: wording only for this iteration.
- `Assets/Scenes/Valley01.unity`: template tuning and seam-repair root.
- `Assets/Scenes/PillarCourse.unity`: template tuning only; sandbox retained.
- `Assets/Prototype/IceConstruction01/RockSeamLips.asset` and `ThroatBedrock.asset`: repair meshes; shared existing rock material.
- `Assets/Prototype/Editor/IceConstruction01Setup.cs`, `IceConstruction01Benchmark.cs`, `IceConstruction01Validation.cs`: reproducible setup, measurements and regression checks. Setup refuses duplicate installation.

The checkpoint includes the preceding uncommitted onboarding work. The scene preservation audit confirms 1,063 original Valley records and 573 Pillar records are byte-identical, including line endings; only the water template and Valley root list changed, plus 31 repair records. No original scene records were deleted. A generated, unreferenced mesh record was excluded during the merge. Unrelated scripts, settings and assets were preserved.

## Inspector tuning

Select the scene **Water** object and its **Water Ice Surface** component (the template), not a transient frozen object. Existing ice keeps its settings; reset/redraw to compare changes.

| Parameter | Current | Effect |
|---|---:|---|
| Maximum Connection Gap | 1.6 m | Bridges small interruptions; capped at 2.5 m |
| Minimum Ring Spacing | 0.2 m | Higher reduces geometry; sharp corners retain samples |
| Maximum Rings Per Run | 256 | Limits generated rings in each candidate run |
| Join Blend Distance | 0.65 m | Smooths new geometry into the immutable old endpoint |
| Orient To Path | On | Aligns deck frames with ascending/descending paths |
| Curve Bank Strength | 18 | Bank degrees per unit curvature; **0 disables bank but retains ramps** |
| Maximum Bank Angle | 20° | Caps bank |
| Bank Sample Distance | 0.65 m | Larger reduces sensitivity to tiny turns |

Existing width remains 1.6–2.4 m. Width/side-flare settings remain available. Player **Enable Ice Sliding** remains off.

## Performance

A reused scratch candidate removes repeated GameObject creation and avoids its initial collider cook. The complete proposed mesh still receives a collision clearance check before being committed. Smoothing is decimated, with bounded rings, existing eight-structure / 320-unit-per-structure caps and normal cleanup. No new continuous per-frame reconstruction or physics scan was added. Progressive append and budgeted melting still rebuild collision when required. Anchoring remains the existing periodic/rescheduled per-vertex algorithm; fewer vertices help, but its cost has not disappeared.

Matched production-API construction fixtures, warmed median of samples 1 and 2 (sample 0 discarded), isolated Editor on this machine:

| Case | Triangles before → after | Whole construction CPU before → after |
|---|---:|---:|
| Straight, 160 units | 2,140 → 620 | 5.60 → 1.81 ms |
| Curve, 160 units | 2,236 → 620 | 5.98 → 1.94 ms |
| Curve, 320 units | 3,980 → 956 | 20.58 → 4.73 ms |

These are cumulative construction timings, **not frame times or FPS improvements**. Baseline was measured before the changes using the previous implementation and identical fixtures. Current eight-structure stress test: 1,280 frozen units, 4,192 triangles; a deliberately obstructed anchoring sweep across all eight cost 3.61 ms. The ninth structure cap consumed no water; targeted melting freed a slot. This eight-structure number has no matched old-code comparison. Results vary by machine and Editor load; a built-player profile remains outstanding.

[Raw comparison and tests](../../Builds/IceConstruction01) · [Warm summaries](../../Builds/IceConstruction01/performance-summary.json)

## Validation and evidence

- At 30/60/144 simulated Hz: straight, long curved, ascending, descending, near-gap and deliberately separated fixtures passed connectivity/collision, frozen-prefix immutability, interrupt/resume and exact quantity checks.
- Real player motor traversed straight/curved/ascending/descending/near-gap decks at all three rates. Ramps measured about 23.2°; a curved deck measured about 5.7° with 0.15 m lateral top rise. Mirroring the turn reversed bank; zero strength restored a neutral cross-section.
- Partial melting, targeted independence, underfoot freezing, eight rejected torso-intersecting appends, scratch reuse, reset mesh cleanup and concurrent caps passed.
- Core Waterbending03, Primary Gameplay, comparable climb-safety cases and Stage D application checks passed.
- Onboarding03 full suite passed: narrative/power-sharing, companion/practical lessons, recovery routes, mandatory crossings/ascent, valley objectives, sources and sandbox.
- Native saved-spawn play-mode regression passed the opening, jump guard, physical parkour/rescue, companion/fountain progression, ordinary-water acquisition, mandatory water traversal, education and reset. [Native report](../../Builds/IceConstruction01/native-regression.txt).
- Native scripted RMB acquisition/camera sweep/strafe and LMB interruption/resume froze 160 units into one connected curved structure with no detached portion. **This is actual water input replay, not human freehand play.**

The matched before/after stills are explicitly arranged geometry fixtures. The replay uses actual liquid simulation and inputs; it does not position droplets directly. Neither substitutes for human control-feel approval.

[Curve before](../../Builds/IceConstruction01/curve-before.png) · [Curve after](../../Builds/IceConstruction01/curve-after.png)  
[Ascending before](../../Builds/IceConstruction01/ascending-before.png) · [Ascending after](../../Builds/IceConstruction01/ascending-after.png)  
[Small gap before](../../Builds/IceConstruction01/near-gap-before.png) · [Small gap after](../../Builds/IceConstruction01/near-gap-after.png)  
[Throat before](../../Builds/IceConstruction01/throat-join-before.png) · [Throat after](../../Builds/IceConstruction01/throat-join-after.png)  
[Recovery before](../../Builds/IceConstruction01/recovery-join-before.png) · [Recovery after](../../Builds/IceConstruction01/recovery-join-after.png)  
[Scripted native gesture replay](../../Builds/IceConstruction01/gesture-replay.gif)

Existing baseline issues are separate: strict historical Rock15 pose was unavailable; the obsolete ProgressiveFreeze02Extended torso fixture targets z=4.7 while the actual next tail slice is near z=1.2. The new repeated actual-frontier rejection test passes. Existing sandbox broken-PPtr import warnings were not repaired by this iteration. No success claim is made for those old fixtures.

## Human playtest

1. Reload the saved Valley01 scene. Check the exit throat and every return slope; confirm passage/headroom and no snag at the joins. Follow the spirit and check the concise text.
2. Draw a straight path, then a broad curve; hold LMB, release midway and resume. Verify old ice stays stable, the front connects and remaining liquid responds normally.
3. Sculpt rising/falling ramps and opposite curves. Walk each deck, checking top slope, bank direction and collision. Try bank strength 0 versus 18.
4. Create a small break, then a clearly deliberate large break and a separate RMB drawing session. Confirm only the small interruption connects.
5. Melt a selected structure; let another melt naturally. Repeat the mandatory cavern water challenges, then create several paths in the sandbox while watching frame rate.

Optional Editor check: **Aquarius > Ice Construction01 > Validate Continuity and Shape** (save first; restores scene setup). Sharp reversals/hairpins, self-intersections, abrupt newly sculpted turns and narrow clearance still need human scrutiny. Stable old ice cannot be globally re-smoothed without violating its immutability. Curvature banking is indirect control through the drawn path, not independent roll control. No human freehand approval or built-player FPS measurement has been claimed.

Stop here for human playtest approval; no surfing or next progression implementation is authorized by completion of this iteration.
