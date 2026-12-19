# Terrain 03C — Environmental guidance and Withered reliability

Implemented 14 December 2026. Awaiting human playtest approval. No subsequent development phase has begun.

## Environmental composition

Six worn-bank/clearing sections now lead from the landing lake along the eastern river bank, around the middle lake, beneath the existing stone gate, towards the falls and dry-gully crossing, around the upper lake's rock fingers and into the northern gathering passage. The final spring terrace is also framed. Existing water-assisted gaps and the final ascent remain; alternative routes remain open.

A native walking test found a weathered outcrop obstructing the first upper-bank proposal. An editor-only collision survey located an existing northern passage. The final trail follows that passage; all tested bank segments are walkable without jumping or reshaping the terrain. Crevice water is visible, in gathering reach, and supplies a standard160-unit body through the actual RMB acquisition entry point from the northern clearing.

Worn earth has irregular shoulders, small grass breaks and ground-conforming triangle checks. Sparse grass/shrub tufts, reeds, pale flowers, exposed roots and fallen twigs frame water-rich banks and clear walking space. These are opaque, combined static meshes, with no collision or vegetation animation. They are an initial composition pass, not final environmental art.

Reused crystal geometry/materials and eight short-range shadowless point lights frame destinations. Crystal pairs are placed off the walking line on clear ground. The existing nightfall controller fades them in; they are off in daylight. Existing sunlight, global ambient settings, water lights, enemy palette and nighttime atmosphere remain unchanged. No new shadow maps or rendering dependencies.

## Encounter placement

Six clear route-side emergence positions precede the original fallback points: lower eastern bank, middle-lake/gate approach, falls clearing, upper-bank landing, rock-finger passage and northern gathering approach. Initial nightfall still uses the approved soil emergence/anticipation and up-to-three-actor introduction.

Recurring arrivals continue using the existing authored cliff arcs and physical landing checks. A configurable preference selects entrances ahead along fountain progression, independently of camera facing. Minimum arrival distance, timing, pool/live limits, variant balance, remains and audio caps are unchanged. There are no kill requirements, invisible barriers or restrictions on water-created routes.

## Confirmed aggro failure

Two separate native reproductions identified the cause:

1. With an elevated player, the previous stall timer continued accumulating even while the enemy had no useful movement to perform. After18s, a stalled enemy more than20m away and outside the camera margin was silently deactivated. Its aggro flag remained true, but its GameObject was inactive, so returning to ground could not resume its Update. The recorded example was inactive after24s and moved0m after the player returned.
2. In an open-backed U-shaped corner, the old steering tried only forward/45/85-degree alternatives. Every tested direction hit the walls; it never considered retreating through the open rear. The actor remained active and aggressive but moved0m over10s.

This was not primarily a lost target reference or an aggro-to-idle state reset.

## Targeted recovery

The existing FireGhoul component retains target tracking and aggro while the player is unreachable; silent distant-stall retirement is removed. Ordinary steering remains. After a blocked interval, bounded, nonalloc local clearance/ground checks can choose a retreat and short sideways dogleg, then return to pursuit. Recovery legs have timeouts and retry delays; there is no teleportation or global navigation framework.

Only sustained actual immobility, with repeated attempts and a reachable-height target, can trigger the approved collapse/death path. Physical movement resets the trap timer. Elevated targets, attacks, knockdowns, arrival recovery, meaningful recoil and suspended encounters do not accumulate trap death. Collapse reuses the established ground impact, wooden fracture sounds and recognizable remains, which settle into the existing static corpse pool.

## Settings

These are serialized scene/profile values; changing script defaults does not override them.

- **Trail/vegetation:** `Assets/Prototype/Terrain03C/Guidance profile.asset`. Adjust trail width, spacing, plant-cluster budget, tufts per cluster and seed. Use **Aquarius → Terrain03C → Rebake ground clearings and plants** outside Play Mode. This rebuilds the owned visual meshes, not terrain collision, water sources or encounter markers.
- **Light intensity:** existing GameObject **Combat04 Task02 - night guidance and tutorial skip**, component **Valley Night Guidance**, `Trail Light Intensity` (3). Its `Trail Lights` array selects the eight lamps. Each lamp's range starts at7.5m; move its nearby crystal pair with it when changing placement. Lighting/encounter anchors in the profile record authoring intent; the ground/plants rebake does not reposition these manually editable scene objects.
- **Visual root:** **Terrain 03C - living banks and valley guidance**. It contains the trail/vegetation meshes, new crystal pairs, lamps and route emergence markers. Decorative meshes have no colliders. Materials are in the same Terrain03C asset folder.
- **Encounter preference:** **Combat02 - Withered survival and arrivals**, component **Withered Encounter**, `Prefer Forward Arrivals` (on). The first six `Emergence Points` are the new route-side markers. Move these transforms to tune placement; the existing cliff-arrival transforms remain unchanged.
- **Recovery:** on each pooled **Fire Ghoul** component, under **Local pursuit recovery**. Multi-select standard/large actors, including inactive pool slots, to tune common values. `Enable Stuck Recovery` disables local repositioning/collapse for comparison; retained aggro remains fixed. Legacy `stuckRetirementTime` is hidden and no longer silently retires live actors.

| Recovery parameter | Initial value |
| --- | ---: |
| Blocked before reposition | .9s |
| Local reposition distance | 2.5m |
| Retry interval | 1.3s |
| Trapped collapse after | 20s of actual immobility |
| Attempts before collapse | 4 |
| Elevated-target tolerance | 3.5m |

## Validation

- Native high-ground wait for40s: actor stays active/aggressive and cannot die from elevation. Returning to accessible ground produces over5m of pursuit movement in the recorded case.
- Open-backed U-pocket: standard and large actors retreat, dogleg and resume pursuit using their actual capsules/speeds; the recorded standard case needed one recovery attempt.
- Closed pocket: standard and large actors collapse once after multiple attempts; each creates recognizable remains and settles into static geometry. No silent deactivation.
- Elevated closed-pocket case stays alive; two-shove knockdown still works and recovery clocks are not restarted by navigation.
- All proposed continuous bank sections pass native walking without jumping. The established gully and final water-assisted routes remain covered by shared regressions.
- Actual initial emergence occurs near the route; actual recurring landing is ahead along progression. Turning the camera around does not redirect that landing.
- Real crevice-water acquisition, source availability, movement integrity, cave traversal, freeform water/ice, combat balancing/knockdowns, nightfall/retry, fountain ending and shared regression chain pass.
- The scoped prospective delivered scene passes actual Unity Play Mode fountain interaction, rejuvenation, Umi revelation, chapter completion, scene restart and tutorial skip after restart.

All movement/combat checks use native collision with arranged inputs, targets and shapes. Play Mode uses programmatic interaction/positioning, not physical keyboard or human freehand. Screenshots are saved-scene renders; encounter actors in the screenshot are arranged presentation fixtures.

Raw results: [validation](../../Builds/Terrain03C/validation.txt), [before aggro](../../Builds/Terrain03C/before-aggro.txt), [after aggro](../../Builds/Terrain03C/after-aggro.txt), [walking](../../Builds/Terrain03C/bank-walking.txt), [performance](../../Builds/Terrain03C/performance.txt), [Play Mode](../../Builds/Terrain03C/playmode-smoke.txt), [preservation](../../Builds/Terrain03C/preservation.txt).

Historical exact Rock15 pose remains unavailable on the already-approved baseline; the comparable climb-safety suite passes. Existing inactive-controller warnings in legacy fainting fixtures are separate from this iteration.

## Performance and limits

The addition is10,427 triangles in26 static renderers, eight7.5m-range point lights and zero new shadow maps, colliders, rigidbodies, vegetation animators or fluid simulation. Existing live/pool/corpse/audio caps remain16/20/24/8. A warm16-actor native/editor CPU sample measured roughly.078ms with local recovery disabled and.257ms enabled. These sequential pressure samples have evolving actors and exclude rendering; they are not an identical-trajectory comparison or a rendered FPS guarantee.

Recovery is deliberately local, not full valley pathfinding. Withered can still wait below inaccessible terrain; creative high-ground escape remains viable. Human playtesting must assess route readability, threat placement, sustained crowd behaviour and rendered FPS. Vegetation and trail presentation remain placeholders.

## Screenshots

- [Illuminated lower bank](../../Builds/Terrain03C/01-illuminated-lower-bank.png)
- [Middle-lake passage](../../Builds/Terrain03C/02-middle-lake-passage.png)
- [Falls and gully approach](../../Builds/Terrain03C/03-falls-and-gully-approach.png)
- [Upper-bank composition](../../Builds/Terrain03C/04-upper-bank.png)
- [Preliminary route encounter — arranged actors](../../Builds/Terrain03C/06-preliminary-route-encounter.png)
- [Living bank in daylight](../../Builds/Terrain03C/08-living-bank-day.png)
- [Day overview](../../Builds/Terrain03C/07-overview-day.png) / [night overview](../../Builds/Terrain03C/05-overview-night.png)

## Files and preservation

Modified runtime scripts: `Scripts/FireGhoul.cs`, `Scripts/WitheredEncounter.cs`, `Scripts/ValleyNightGuidance.cs`. Added editor authoring/profile/validation helpers: `Editor/Terrain03C.cs`, `Editor/Terrain03CEnvironment.cs`, `Editor/Terrain03CGuidanceProfile.cs`, `Editor/Terrain03CValidation.cs`. Added static assets in `Terrain03C/`; modified `Assets/Scenes/Valley01.unity` with an additive environment root and scoped existing-component updates. README and development queue are updated.

The scene merge modifies22 existing components and adds142 records;3,854 original records are preserved verbatim. Existing enemy health, damage, speed, attack timing, freezing and knockdown settings are explicitly checked unchanged. Terrain/rock meshes, three-lake geography, water network/sources, landmarks, orange-gem disabled state, player movement/water scripts, PillarCourse, Packages and ProjectSettings are preserved.

Pre-iteration checkpoint: `.checkpoints/Terrain03C/before.zip`. Approved MVP archive remains `.checkpoints/Terrain01/before.zip`. No commit or push. Stop for human playtest approval.
