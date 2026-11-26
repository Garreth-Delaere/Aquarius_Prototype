> Status: banked after playtesting still showed a substantial frame-rate drop. The saved PillarCourse and new WaterDropletRenderer components now default to original particles (Use Metaball Surface off). The experiment remains opt-in for future work; with the toggle off it performs no field extraction or mesh rebuilding. Existing water motion, gathering, return, source supplies and ice behavior are preserved. A snapshot is in .checkpoints/banked-metaball-performance-*.zip. The details below describe the retained experiment, not the current default rendering path.

# Metaball liquid surface and performance pass

## Current implementation

WaterMetaballSurface is a visual-only CPU isosurface renderer. Each droplet contributes (1-q)^3 inside a compact influence ellipsoid, zero outside; contributions sum to form a level set. A sparse world-space grid and marching tetrahedra extract it, with welded edges and analytical field normals. Neighboring droplets merge; separated groups remain separate. Existing liquid simulation, pickup, magnetic gathering, source stocks, basin returns and ice collision are unchanged. Ice still freezes to the existing walkable ribbon, not this liquid mesh.

The existing URP Lit water material is reused. No custom shader, render pass, package dependency or liquid collider was added to the main project. The failed trail-gradient material path is not reused.

## Inspector settings

Outside Play Mode, select Drawn water - persistent droplets in PillarCourse and save the scene after tuning:
- WaterDropletRenderer / Use Metaball Surface: compare with original particles.
- WaterMetaballSurface / Cell Size: current default and scene value 0.10 m, previously 0.08. Smaller is smoother and more expensive.
- Influence Radius Multiplier: 2.4 times droplet radius. Higher values merge farther apart and look bulkier.
- Surface Threshold: 0.5. Higher narrows the visible mass; lower thickens it.
- Updates Per Second: 20. Higher improves temporal smoothness but costs more CPU.

## Work limits and fallback

Defaults cap work at 60,000 field samples, 30,000 cells and 90,000 triangle-corner indices (30,000 triangles). The Maximum Vertices field is a conservative pre-weld triangle-corner budget; actual welded vertices are fewer. Sparse sampling avoids a giant empty grid spanning distant puddles.

On overflow, all liquid returns to the original particle rendering path. No simulation droplets are skipped or destroyed. Failed surface builds retry after 0.5 seconds. Basin-return droplets shrink out of the field. It remains a low-poly CPU-generated prototype, with possible visual delay of one surface-update interval. Dense/many puddles can fall back to particles.

## Approved performance changes

- Cell Size changed from 0.08 to 0.10 in both the code default and saved PillarCourse component.
- Count changes while drawing no longer bypass the configured 20 Hz rebuild schedule. Explicit activation and clearing all water still update immediately.
- Original particle-buffer calculations/uploads are skipped while the metaball surface is visible. Previously populated hidden particles are cleared once.
- Switching the toggle off or exceeding geometry budgets uploads the current liquid immediately, preserving fallback and avoiding stale particles.
- Capacity may still grow if melted water exceeds the existing buffer, preserving above-budget melt compatibility.
- A missing renderer cache is recovered safely after script reload.

No water motion, source depletion, gathering range, ice generation, gameplay rules or scene geometry changed in this performance pass. Separate static-puddle caching and GPU rendering were not implemented.

## Measurements and verification

For the same 160-droplet, 8 m test stream, five warmed runs per cell size measured median extraction of 7.91 ms at 0.08 m (4,238 vertices), versus 5.12 ms at 0.10 m (2,646 vertices), about 35% lower extraction time in this fixture. This is not a full-game FPS benchmark. Removing count-triggered rebuilds also avoids extra mesh work during emission.

Aquarius / Validate Metaball Surface tests actual merging/separation, finite mesh data, winding, reuse of scene Inspector settings, no liquid collider, unchanged simulation positions, interval enforcement during count changes, due-update inclusion of new water, hidden particle suppression, current-data toggle/fallback, immediate empty cleanup, and renderer-cache recovery. Basin return, magnetic gathering and source-limit/color/scaled-selection checks are run alongside it in the isolated Unity 6000.3.26f1 project.

The initial new surface was also captured on a real URP GPU and inspected for pink shader errors, black planes and stray long triangles. Builds/MetaballPreview/Metaball_First_Iteration.png shows the earlier 0.08-cell iteration, not a new optimized-quality capture. The isolated original-particle comparison produced pink rendering and was discarded; that fixture did not visually validate the fallback. Its existing rendering path is retained, and should be compared in the actual course.

An extra geometric smoothing experiment caused local folds and was removed. Delivered geometry follows the field directly with welded vertices and analytical normals. Main render settings/materials were not modified.

Playtest: restart Play Mode, compare frame rate and silhouette during fast swaying and source drawing; toggle Use Metaball Surface off/on. Also check rest, distant puddles, magnet recovery, basin returns and freeze/melt. Coarser cells may be more angular. Whole-scene frame time and lower-powered hardware remain unmeasured. Obtain playtest approval before another rendering or ice-system phase.

Background: Ryan Geiss, Ryan's Guide to MetaBalls, https://www.geisswerks.com/ryan/BLOBS/blobs.html (field summation and compact support). Implementation is project-local C#; no external metaball package was installed.
