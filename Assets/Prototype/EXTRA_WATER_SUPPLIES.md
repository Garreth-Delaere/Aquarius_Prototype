> Current supply setup: all sources are endless unless **Limit Draws** is explicitly enabled. The former Infinite Supply scene flag is superseded; limited-mode details below describe the historical experiment.

# Extra water supplies — 18 November 2026

Added six small two-draw basins to six distinct rocks in the terrain extension. Existing pillar basins and rock pockets are preserved. Each chosen extension rock previously had no source, maintaining at most one basin per rock.

New rock basin hosts:
- Rock water pocket 5: Terrain extension - Rock 02
- Rock water pocket 6: Terrain extension - Rock 17
- Rock water pocket 7: Terrain extension - Rock 18
- Rock water pocket 8: Terrain extension - Rock 07
- Rock water pocket 9: Terrain extension - Rock 23
- Rock water pocket 10: Terrain extension - Rock 04

Added Grass puddle - Infinite 1–3 at clear grass positions near (-25, -15), (20, 25), and (0, 50) in X/Z. These are shallow oval water surfaces using the existing material, sitting slightly above the grass with no blocking collider or stone bed. Their selectable footprint matches the oval visual. They are replenishing sources, separate from loose liquid puddles that can be picked up and moved.

All 17 sources are connected to StreamManipulator: 14 supplies allow two draws each and three grass puddles are infinite. Existing six-metre reach and obstruction checks apply. Infinite supplies stay medium blue and display Infinite supply in the interaction hint. They still respect the existing simultaneous-liquid budget; freezing or reusing water frees source-drawing capacity as before.

WaterSource now exposes Infinite Supply (default off) and Elliptical Surface (default off). Normal rectangular, limited sources retain their prior behavior. Source depletion, stock colors, resets, held-water protection and water reuse rules are unchanged for limited supplies. No extra update loop, physics simulation, texture, or runtime terrain generator was introduced.

Placement was chosen with actual imported terrain geometry in isolated Unity. Six suitable rock ledges were selected with separated positions; grass footprints were checked for obstructions. The saved scene loaded and all nine new supplies passed StreamManipulator.TryFindSource selection against the real scene colliders. Validation confirmed unique host rocks, source registration, infinite repeated drawing, full-color retention, limited-source behavior, reset colors and oval center/corner selection.

Playtest: exit Play Mode and reload saved PillarCourse if needed. Search Rock water pocket 5–10 and Grass puddle - Infinite 1–3 in the Hierarchy. Approach within 6 m, draw twice from a new rock basin and verify gray exhaustion; draw three or more times from a grass puddle and verify it stays blue. Walk across the grass puddles. Placement aesthetics and traversal routes to the distant rocks still need visual playtesting. Source roots are independent world-space scene objects and should be repositioned if their host rocks are moved later.

PASS: six new limited basins on six distinct rocks; three infinite oval grass puddles; 17 registered sources; nine new sources pass actual interaction ray selection; puddles have no blocking colliders.

PASS: two successful draws, third denied, early release charged, held redraw rejected, independent basins, loose-water reuse, no refill from toggling, full-budget attempts not charged, full sandbox refill, existing ray selection; full/low/empty stock colors, independent renderer tints, stone exclusion, reset color restoration; repeated infinite draws retain full color, oval center/corner selection.

## Scaling/moving puddle surfaces

Fixed source picking after the visual child puddles were enlarged and offset independently of their parent sources. WaterSource.TryPick now derives the selection plane and footprint from the assigned water MeshFilter local bounds and its actual transform, including child offsets, parent scaling and tilt. Oval sources retain their elliptical boundary. Surface Size is now only a fallback for sources without a surface mesh. No collider, extra physics cast or scene-transform adjustment was added. Infinite/limited stock rules and six-metre reach remain intact.

Isolated Unity tests passed for moved/scaled children, rotated/nonuniformly scaled parents, ellipse edge/corner selection and reach. The actual saved scene's three user-resized/moved grass puddles also passed visible-footprint selection checks and at least one unobstructed StreamManipulator draw approach each. User positions and sizes were preserved. Restart Play Mode after scripts reload and try drawing near the enlarged edges.
