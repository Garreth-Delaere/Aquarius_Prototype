# Exploration Level 01 - Valley Stage A

Status: implemented and automated checks passed; awaiting human playtest approval. The movement softlock fix was approved before this stage. No Landmark 1 challenge, portable gourd or other banked mechanics implemented. No commit/push.

## Access and preservation

Use **Aquarius > Exploration 01 > Open Valley**, or open **Assets/Scenes/Valley01.unity**, then Play. The existing **Aquarius > Open Pillar Course** sandbox remains available and byte-identical to the pre-stage checkpoint. The existing active editor scene was PillarCourse; it was not opened or saved by automation. Build Settings retains PillarCourse as the first enabled scene and adds Valley01 second. For a valley-first standalone build, move Valley01 above PillarCourse in the active Build Profile scene list. There is no runtime scene-selection menu or scene-to-scene progression system.

The new scene copies the approved player, water solver, input references, lights, volume and both tutorial groups. Local tutorial/lifetime bounds still refer to the translated shelter. Old sandbox terrain, rocks, pillars, objectives and optional outdoor projectile practice are absent only in the new scene. No gameplay script, input asset, render pipeline asset or existing material was changed. Previously disabled expensive decorations remain absent from the valley and untouched in the sandbox. Fog is disabled in the valley only.

## Layout

The enclosed footprint is approximately **96 x 96 m**, with roughly 80-88 m of low valley floor between uneven cliff feet. The baked ground/rim mesh spans 116 x 116 m including outer cliff shoulders. The retained tutorial extends south behind the boundary; it is not extra open valley space. Tutorial floor Y=10 m, water-required exit/terrace Y=12.8 m; pond bed Y=0 m. The cave is roofed and its outer shell shelters the tutorial until emergence. The existing walking descent is removed only in Valley01 so the reveal overlooks the pond instead.

The landing pond is **22 x 28 m**, centered at (0, 0.045, -24), extending under the terrace's forward drop. It uses an existing selectable WaterSource with a static visible surface and shallow walkable ground below. It is not simulated pond water, swimming, deep water or a falling-damage immunity system; those remain future design work. Its name identifies it for later safe-landing integration.

Landmark placeholders are arranged as:

| Landmark | Position | Approximate top elevation | Purpose now |
| --- | --- | --- | --- |
| Broken mesa | (-27, 0, 8) | 13.5 m | Broad asymmetric stacked silhouette; challenge deferred |
| Twin spires | (25, 0, 20) | 22.5 m | Tall split silhouette only |
| Stone gate | (0, 0, 34) | 16 m | Arch/open-center silhouette only |

There are **11 water sources**: the retained tutorial puddle plus **10 outdoor supplies** (landing pond, eight natural ground pools, one low rock-shelf pool at Y=1.845 m). All use the existing endless-supply behavior and registered bending inputs. Ground pools are spread around the valley floor, between outcrops and near cliff feet. They are accessible without committing water to a route; supplies do not simulate droplets until drawn. No routes or landmark completion triggers were introduced.

Natural cliff slopes block ordinary movement around the floor. No invisible ceiling or arbitrary escape teleport was added. Deliberate player-built ice can potentially climb over the rim; complete containment against arbitrary construction remains unverified and would require a separately approved design decision that preserves water freedom.

## Settings and editing

All edits should be made outside Play Mode and saved in Valley01.

| To adjust | Where in Hierarchy / Inspector |
| --- | --- |
| Landmark placement/size | Valley 01 - Blockout > Landmarks - silhouettes only; select a landmark group and edit Transform. MeshColliders follow the rock transforms. |
| Scattered outcrops | Valley 01 - Blockout > Valley rocks - shared simple meshes; edit individual Transforms. |
| Outdoor pool position | Valley 01 - Blockout > Water sources - endless and inactive until drawn; edit the source parent's Transform. |
| Pool footprint | Expand a source and edit Water surface > Transform > Scale X/Z. Selection uses the visible mesh bounds, including scaling. Keep the surface just above its support. |
| Water limits/colors/return | Source parent > Water Source: Limit Draws (off), Draw Limit, Full/Low/Empty Color, Accept Returned Water. |
| Add a new supply | Add WaterSource + visible surface, then register it on Player > Stream Manipulator > Additional Sources. |
| Player movement/climb | Player > First Person Motor / Player Ledge Climb. Existing approved values and softlock safety guards are preserved. |
| Water feel/lifetimes | Drawn water - persistent droplets > Water Stream, and Player > Stream Manipulator. No changes made this iteration. |
| Spawn/reset | Player Transform is authoritative: the motor caches it on Awake. Also move the authored Spawn marker for clarity; marker alone does not move the spawn. |
| Cave shell | Valley 01 - Blockout > Cave shell; retained tutorial obstacles remain in their original Onboarding 01/02 groups. |
| Whole cliff/floor geometry | Terrain - static low poly collision > Valley floor and continuous cliff rim. This is a baked mesh, not Unity Terrain with brush sliders. Edit the mesh or the editor builder for structural redesign; moving/scaling the mesh alone does not move the separate pools/tutorial. |

ValleySceneBuilder is editor-only and refuses to overwrite an existing saved valley. Opening it never rebuilds hand edits. Its dimensions/shape and deterministic rock placements are generation code, not runtime settings. Both generated meshes are in Assets/Prototype/Valley. Existing materials are reused.

## Validation evidence

In the isolated Unity 6000.3.26f1 copy, using byte-identical current gameplay scripts:

- Saved valley loads with one player and one solver; safe supported/sheltered spawn; walk, sprint, jump, Room 1 ledge catch and Room 2 entry pass.
- All 11 supplies selectable through the actual RMB bending handler, each emitting a full 160-droplet draw; endless supply flags intact.
- Movement-only tutorial escape fails from three approaches. Existing generated 160-droplet ice solution reaches the terrace. This is an automated collision fixture, not an installed route or proof of novice sculpting ease.
- Tutorial prompt ends before the reveal. Walking off the actual terrace reaches the pond bed and visible pond footprint; continued walking exits the pond onto the valley floor.
- Sprint/jump attempts against four cliff quadrants remain inside and do not retain climbing state; reset and actual controller Update-based below-world recovery return to the tutorial spawn.
- Existing real-rock softlock replay at 30/60/144 Hz and obstruction/corner/steep/narrow/ice-expiry safety checks pass. Existing jump-buffer, held-water offset, lifecycle, projectile and original tutorial regression suite passes.
- Five GPU URP previews were inspected: reveal, overhead, pond, landmark silhouettes and sheltered spawn; no shader-error pixels.

Reports/screenshots are under **Builds/Valley01Preview**. Menu tools: **Aquarius > Exploration 01 > Validate Valley Blockout**, **Capture Valley Previews**, **Compare Blockout Cost**. Validation uses the saved scene; it restores the prior scene setup when invoked interactively. Save edits before running it. Automated helpers do not replace captured-device human playtesting.

## Performance findings

Active scene geometry: **8,816 triangles** versus **1,185,684** in the saved sandbox. The valley has **52 active colliders including the player**. Terrain uses one shared rendered/collision mesh (6,728 triangles); repeated rock formations share a 44-triangle mesh. Other collision is simple cave/tutorial boxes. No new runtime Update scripts, fluid solver, continuous collision-query system, imported dependencies or decorative trees were added.

Controlled offscreen comparison: same process, URP settings, 1440x900, FOV70, equivalent tutorial-exit offsets, ABBA scene order, 30 warmups and 80 samples/pass, RTX 5070 Laptop GPU:

| Scene/pass | Render-request CPU median | p95 | 10,000 identical downward-ray fixture |
| --- | --- | --- | --- |
| Sandbox A1 | 1.099 ms | 2.558 ms | 3.439 ms |
| Valley B1 | 1.009 ms | 3.992 ms | 2.594 ms |
| Valley B2 | 0.957 ms | 1.067 ms | 2.470 ms |
| Sandbox A2 | 1.028 ms | 1.106 ms | 3.087 ms |

Median submission cost and the ray fixture are lower here; initial p95 spikes show editor/driver variability. Submission CPU timing can include GPU waits; different geometry is hit by the identical rays. These are **not GPU frame times or live gameplay FPS**, and do not establish a live performance guarantee. Reproducible human checks should compare both scenes at the same resolution/quality first idle, then with one full draw, then the same number of frozen structures. Existing accumulated-ice costs remain unchanged.

## Human playtest checkpoint

1. Open Valley01, play from spawn, complete both tutorial rooms and build your own exit. Check roof/headroom and unexpected bypasses.
2. At the cave exit, assess whether all three landmarks and the pond are readable and suggest exploration without a prompt obscuring them.
3. Drop/walk into the pond, draw from it, leave its edge, and explore the other supplies. Sculpt, release/reclaim, freeze, melt and shoot as usual.
4. Try imperfect ice against the new rocks, including intersections and expiration during a climb. Check that failed catches always allow retreat/falling.
5. Test all cliff corners and cave joins for accidental exits or snags. Deliberate ice-assisted rim crossing is a known open boundary-design question.
6. Test R and compare live FPS against PillarCourse at matching settings and water/ice counts.

Approve or request changes to Stage A before Landmark 1, the gourd or any further mechanics. The pre-stage checkpoint is .checkpoints/before-valley01-20261128-144527; unrelated pre-existing changes are preserved.

## Files changed for this stage

Added Valley01.unity (+ meta), editor-only ValleySceneBuilder.cs and ValleyValidation.cs (+ metas), Assets/Prototype/Valley folder with ValleyGround.asset and BlockoutRock.asset (+ metas), and this report (+ meta). Updated EditorBuildSettings.asset with Valley01 second, README with an entry, and BRAINSTORMING_WORKBENCH with the requested future experiments. Generated review images/reports are under ignored Builds/Valley01Preview. Gameplay scripts and PillarCourse.unity are byte-identical to the pre-stage checkpoint.
