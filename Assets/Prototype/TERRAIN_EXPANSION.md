# Expanded terrain — 18 November 2026

Ground X/Z dimensions changed from 504 × 787.5 m to 1,008 × 1,575 m, with its centre, Y position and thickness preserved. This is twice the width and length, four times the ground area.

The authored rock-covered region was expanded around the existing course toward twice its original width/length: original bounds approximately 69.56 × 59.35 m, target region approximately 139.12 × 118.70 m. The grass plane already extends far beyond this decorated region; the entire enlarged grass plane is not densely filled with rocks.

Added 24 static prefab instances named Terrain extension - Rock 01–24. Existing cliff_rock1 and SOURCE meshes/materials are reused. Placement uses a fixed random seed (18112026) and varied yaw/scale/aspect ratios. Bases are slightly embedded in the ground. Bounding-box checks keep the additions outside the existing rock footprint, separated from one another, and within the expanded region. No original rocks, water pockets, pillars, spawn or objective positions were changed. No new water supplies or objectives were added in the extension.

This is a saved scene layout, not a runtime terrain generator. No new runtime scripts or update loops are added. New imported mesh assets are not duplicated; prefab instances share existing assets. However, additional renderers and colliders still have a performance cost. Scene validation counted 981,128 additional visible-mesh triangles across the added rocks. No GPU/CPU frame-time benchmark was performed, so smooth performance is not established.

Verification used isolated Unity 6000.3.26f1 and the actual imported models: geometry/placement checks passed, the saved expanded scene loaded, all 24 additions had enabled non-null mesh colliders, and ground dimensions were checked. Original scene object blocks were preserved except the ground X/Z scale and scene-root entries. A pre-change scene backup is under .checkpoints/before-expanded-terrain-*.

Playtest: exit Play Mode and reload the saved PillarCourse scene if the old layout is still open. Search Terrain extension in the Hierarchy to find additions. Walk/sprint around the original course and outer rocks; check visible ground contact, collisions, navigation, framing and frame rate. Large random rocks are scenery/traversal opportunities, not a verified complete route through the extension.
