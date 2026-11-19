# Rock water pockets

Four small water sources were added to the saved PillarCourse scene, on two freestanding rock elements and two canyon cliff ledges. The low, uneven rock was skipped. Existing pillar basins remain available.

Each Rock water pocket 1–4 root contains the existing WaterSource component, a 0.75 m square water surface using the existing basin-water material, and a small solid stone bed supporting it on uneven rock. No new runtime scripts or per-frame effects were added. These are small raised pockets, not holes carved into the imported rock meshes. The source roots are world-space scene objects: reposition them if the terrain rocks are moved later.

The four sources are registered in the player's StreamManipulator additionalSources array. Approach within the existing 6 m reach, aim at the blue surface, and hold LMB. Drawing, depth adjustment, sculpting, freezing, and melting use existing behavior. Each source now allows two separate draws; see BASIN_DRAW_LIMITS.md.

Geometry was measured in an isolated Unity 6000.3.26f1 project using the actual imported rock models and saved instance transforms. Corner samples selected modestly flat spots. Existing WaterSource ray selection and unobstructed close draw approaches were checked with all imported terrain rocks instantiated together.

PASS: 4 pockets on raycast-measured rock surfaces; existing WaterSource selection within 6 m and unobstructed draw approach for each. All imported rocks present during occlusion checks.

All pre-existing scene object blocks were preserved except adding source references and root entries. Terrain transforms, colliders, existing supplies, and the latest faster-tail tuning are unchanged. A pre-change scene ZIP is in .checkpoints/before-rock-water-pockets-*.

Visual verification in the actual course remains: stop Play Mode, reload the saved PillarCourse scene if Unity still shows the previous version, inspect Rock water pocket 1–4 in the Hierarchy, then draw from each and test traversal approaches. Sources are distributed around terrain; they are not all reachable from the original spawn without constructing a route. Check that bed edges look acceptable against the imported terrain and adjust placement if desired.
