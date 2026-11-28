# Ice Lifecycle 01 - Wider platforms and gradual physical melting

Status: implemented; awaiting human playtest approval. Falling 02 approval was supplied in the report. Authorized additions are the first gradual-melting iteration, earlier/stronger falling feedback and wider ice with configurable sloping sides. No commit/push. Landmark objectives, portable water and progressive freezing remain separate future iterations.

## Open and play

Reopen **Aquarius > Exploration 01 > Open Valley** (Valley01), then Play. Freeze a fresh structure to see the wider cross-section. The existing sandbox remains **Aquarius > Open Pillar Course**. Its scene file is unchanged; shared ice scripts also give newly frozen sandbox ice the new width/lifecycle defaults.

## Wider, forgiving ice

The old ribbon width came mostly from clustered droplets plus a small padding, with a 0.28-1.0 m nominal width range before bevels. The new cross-section has a **1.6 m nominal minimum**, giving about **1.51 m of flat walking top** at the existing bevel/thickness settings. Spread can widen it up to a nominal **2.4 m**. Thickness remains 0.18 m.

**Drawn water - persistent droplets > Water Ice Surface > Forgiving Walkable Cross-section**:

| Setting | Default | Meaning |
| --- | --- | --- |
| Minimum Platform Width | 1.6 m | Nominal top width before the small edge bevel |
| Maximum Platform Width | 2.4 m | Maximum nominal width from droplet spread |
| Side Flare | +0.18 | Bottom flares outward by 18% of top half-width |
| Thickness | 0.18 m | Existing total depth |
| Edge Bevel | 0.15 | Existing small edge treatment, capped by thickness |

Positive Side Flare gives a wider lower cross-section; negative values make it narrower underneath. The walking top stays broad and follows the sculpted route's elevation. This interprets the requested inward/outward slant as **side-wall taper**, not automatic banking of the whole walkway. That choice preserves predictable first-person traversal and can be evaluated now.

This is still an inexpensive ribbon approximation, not a fluid-volume simulation. The wider starting mesh does not create additional water units. Very tight curves/self-intersections and edges through nearby scenery retain the limitations of the existing representation; creation-time underfoot/headroom safety remains active.

## Lifecycle and durations

Select **Drawn water - persistent droplets > Water Stream**. Its new custom Inspector shows **Ice lifecycle durations (seconds)** near the bottom:

| Region | Stable | Melting | Total |
| --- | --- | --- | --- |
| Outdoor | 20 s | 10 s | 30 s |
| Tutorial | 40 s | 20 s | 60 s |

Edit Stable Duration and Melting Duration directly. The existing serialized total-lifetime fields remain the internal source of truth; the Inspector translates the two phases into total = stable + melting. Existing total lifetimes are preserved. Durations and region are captured when each new structure freezes, so changing settings does not abruptly reshape an existing platform's timer.

Other Water Stream controls:

- **Expire Frozen Water:** pauses/resumes natural aging, preserving current shape while paused.
- **Gradual Ice Melting:** used by newly frozen structures. On by default.
- **Ice Melt Stages = 16:** bounded physical/visual changes during the melting interval.
- **Maximum Ice Collider Updates Per Frame = 2:** shared update budget across structures in the current single-controller scene. Lower for weaker machines if needed.

Stable ice retains its full shape and all saved water. During melting, each local cross-section loses width and thickness toward its own lower edge. Its longitudinal route is preserved. No uniform scaling about a world/object origin is used, and the structure is not pulled back towards its source.

The opaque material shifts subtly towards cool blue. The old red/orange expiration warning is removed. The visible loss of volume is the primary signal. No dripping particles, persistent meltwater pools, translucency or new shader system were added.

At the end, the remaining mesh is already a very thin/narrow sliver; collision and rendering are removed together. The last nonzero shape contains less than one full water unit in the standard draw. Total lifetime still expires on schedule.

## Physical shape and collider strategy

One closed render mesh and its existing non-convex MeshCollider share the exact updated vertices. The mesh topology/triangles are built only at freeze time. During a melt stage, cached original vertices move toward cached lower-edge anchors; normals/bounds update and the same collider recooks. There is no per-frame topology generation or separate invisible collision approximation.

A default structure can apply at most **15 nonzero melt updates over its melting phase**, rather than rebuilding every frame. The global frame budget allows at most two stage recooks per frame in the current scene. If many structures request updates together, requests defer and coalesce to their latest stage; rendering and collision remain on the same applied stage. Extremely large populations/high stage counts can make this approximation more visibly stepped or delayed. Age/deadline continues normally.

The floor-facing lower edge stays fixed, reducing downward support changes to small increments. Existing gravity/ground contact follows the descending top. Geometry only contracts, and tests verified bounded capsule contact. Floor anchoring stays valid; wall anchoring releases when the actual shrunken shape loses contact. Hover still moves the mesh/collider together. Anchor probes use the current cached vertices rather than the old full-size outline, and retain their existing polling cadence.

During an active climb, a changed ice geometry version causes one targeted remaining-surface ray check. A valid landing is safely retargeted to the new top and retains full clearance/path checks. Lost or invalid support cancels through the existing recovery path, restoring movement/gravity. Catch reach/heights, jump buffering and forgiving climbing settings are unchanged.

## Water accounting and cleanup

Manual melting returns only the current physical remaining fraction, rounded down to whole water units. Width and height shrink while route length stays fixed, so remaining fraction is **cross-section scale squared**:

| Applied cross-section scale | Standard 160-unit return |
| --- | --- |
| 100% stable | 160 |
| 50% | 40 |
| 25% | 10 |
| Final tiny remnant | 0 whole units |

Remaining units are distributed along the saved shape, with current hover displacement and contraction applied. Liquid centres retain their earlier valid vertical clearance to avoid spawning below terrain when a thin sheet melts into a floor. This is a small thaw-placement approximation, not new player motion. Normal loose-water settling/lifetimes continue afterward.

Natural completion returns no liquid, including with the legacy automatic-expiration reclaim toggle: a fully melted structure contains zero recoverable units. No persistent pools are created. A second manual-melt request cannot reclaim the same object twice.

Expiration/reset/manual removal release the mesh/collider, cached vertex arrays, snapshot and associated objects. Shared ice materials remain shared; a MaterialPropertyBlock is reused for tint changes. No repeated per-stage material instantiation or physical melt particles are introduced.

## Falling feedback refinements

**Player > Player Fall Presentation**:

| Setting | Before | Now |
| --- | --- | --- |
| Shake Start Speed | 10 m/s | 7.5 m/s |
| Shake Full Speed | 25 m/s | 22 m/s |
| Shake Amplitude | 0.026 m | 0.038 m |
| Lines Start Speed | 8 m/s | 6.8 m/s |
| Lines Full Speed | 25 m/s | 22 m/s |
| Maximum Line Opacity | 0.65 | 0.78 |
| Maximum Line Count | 48 | 56 |
| Maximum Line Length | 0.28 | 0.32 |
| Maximum Line Thickness | 3.5 | 4 |

Shake frequency, fade, independent toggles, central clear area (0.65), reduced camera motion while bending and the shared 0.18 m offset cap remain unchanged. Ordinary 1 m jumps remain below the falling-effect thresholds. A 2 m drop can now begin to show the requested earlier response. Health/death consequences remain disabled. Camera rotation and physical movement code are unchanged.

## Validation

The isolated Unity 6000.3.26f1 project passed:

- Broad top support at 0.7 m lateral ray offset and off-centre physical walking.
- Stable 20 s geometry/quantity; half and late physical melt sizes; exact remaining-unit returns and duplicate prevention.
- Shared visible/collision mesh, fixed lower edge, opaque cool tint and floor/wall anchoring with current vertices.
- 30/60/144 Hz standing on hovering/melting ice, bounded capsule contact, jumping from remaining support and falling after expiration without ghost collision.
- Active climb retargeting as ice contracts; disappearing support cancels and allows retreat/gravity.
- Independent ages; manual/natural removal; 25 repeated creation/melt/expire cycles with native mesh cleanup.
- Existing original-rock ledge safety, forgiving steep/narrow catches, intersecting/expiring ice, jump buffering, source drawing, held-water positioning, liquid lifecycle, underfoot freeze, projectiles and sandbox tutorial regressions.
- Valley tutorial still requires waterbending; generated ice enables the exit; all eleven sources, both chamber approaches, reveal, pond descent/walk-out and resets pass.
- Falling feedback regression after earlier thresholds, including ordinary jumping, severe falls, safe pond, held-water control, reset and no health/death.

Four GPU URP phase captures were inspected: **Builds/IceLifecycle01Preview/01-stable-wide.png**, **02-half-melted.png**, **03-late-melt.png**, **04-expired.png**. No shader-error pixels. They show matched camera poses and actual geometry; material highlights can wash out some subtle tint, so volume loss is the main cue.

Menu: **Aquarius > Ice Lifecycle 01 > Validate Melting And Width**. Save edits before invoking editor tests. They restore the prior scene setup interactively and write reports to Builds/IceLifecycle01Preview. The historical lifecycle test was updated for the intentional change from red-warning/full-snapshot expiration to physical shrinking/remaining-mass accounting. The falling test's ordinary-drop fixture is now 1 m because 2 m falls intentionally activate feedback earlier.

## Performance comparison

Native Play Mode lifecycle benchmark, equivalent new wide meshes with deformation off/on, fixed 1/60 s steps, 1 s stable + 10 s melting to emphasize lifecycle cost. Hover/contact polling was disabled equally in both benchmark passes; entities were offscreen. These timings isolate lifecycle work, including stage cooking and removal, not complete rendering/physics PlayerLoop or live FPS:

| Structures | Mode | Mean per-frame lifecycle work | Maximum observed | Maximum melt recooks/frame |
| --- | --- | --- | --- | --- |
| 1 | Deformation off | 0.0027 ms | 0.8973 ms | 0 |
| 1 | Gradual melting | 0.0130 ms | 0.6935 ms | 1 |
| 48 | Deformation off | 0.0108 ms | 1.1287 ms | 0 |
| 48 | Gradual melting | 0.4679 ms | 2.2167 ms | 2 |

All sweeps ended with no runtime frozen meshes or meltwater remaining. Peaks include timing variability/removal; the single-structure maximum is not evidence that melting is faster than the control. The 48-structure mean adds roughly 0.46 ms in this deliberately melting-heavy fixture. Real production stable phases are longer (20/40 s), but this does not guarantee live FPS on other machines.

No extra triangles are added to an individual ice ribbon by widening or melting; its existing eight-vertex cross-sections/topology are reused. New cached original/current vertices and section data cost memory per structure. Existing many-ice anchoring/rendering costs remain and were not solved by this iteration. A full focused Game view comparison at matched resolution/quality and ice counts remains required.

The isolated Editor logged a SearchDatabase startup indexing exception in the native benchmark sessions. Its stack is in UnityEditor.Search, outside gameplay/collider cooking; both probes completed and cleanup assertions passed. Main-project search/index data was not changed.

## Known limitations and manual approval

This is **staged physical melting**, not continuous fluid simulation. Shape steps can be visible, especially at the end or with a large coalesced backlog. Colour stays opaque for reliable readability; no rounded-edge remeshing or dripping effect is implemented. Snapshot water uses whole-unit rounding and a safe-height thaw approximation. Width is a forgiving gameplay envelope rather than a physically measured water volume.

Please test:

1. Freeze a fresh long ramp/bridge and compare comfortable walking, jumping and steep catches with the old narrow feel.
2. Try Side Flare positive/negative and judge the sloping sides. The top is not automatically banked.
3. Remain on ice through melting, jump away, climb it mid-melt and try a catch just before disappearance. Check collisions, gravity and retreat.
4. Manually melt stable, half and late structures; confirm less water returns as the geometry disappears.
5. Create several independent platforms, then deliberately accumulate many. Compare FPS and visual stepping; adjust collider budget/stage count if needed.
6. Complete the cave with your own ice, explore the valley, check hover/anchoring and the earlier falling effects while bending. Confirm health/death remain off and reset works.

Stop for human playtest approval before landmark objectives, portable water or progressive freezing.

## Files and preservation

Modified runtime: **WaterStream.cs**, **WaterIceSurface.cs**, **FrozenWaterStructure.cs**, **PlayerLedgeClimb.cs**. Added editor-only **WaterStreamInspector.cs**, **IceLifecycle01Builder.cs**, **IceLifecycle01Validation.cs**, this report and metas. Updated **WaterLifecycleValidation.cs**, **Falling02Validation.cs**, README and backlog. Valley01 changes only lifecycle/ice-template/falling settings and an empty migration marker; environment, source data, player pose, sandbox scene and Build Settings are unchanged. Shared scripts intentionally update newly frozen sandbox ice too.

Checkpoint: **.checkpoints/before-ice-lifecycle01-20261128-223558**. Reports/previews are under ignored Builds/IceLifecycle01Preview. No commits/pushes performed.
