# Terrain 01 â€” Human-playtest corrections

Implemented 14 December 2026; awaiting human approval. This supersedes Terrain 01's scale/water-layout notes. Terrain 02 has not begun.

## What changed

- **Cave recovery:** added a closed, collidable ramp and flush landing beside the initial shove approach. A fall into this floor pocket can be recovered by walking back up. The shove obstacle remains.
- **Cave enclosure:** closed the first crossing's upper eastern gap and the next water room's excessive overhead/outside openings with solid stone wedges/volumes. Both rendering and collision use closed geometry; no global backface-culling change.
- **Camera:** the old `displacement.y / dt < .5` test mistook ascending ground for airborne movement. Headbob now uses the motor's existing grounded/probe state and jump velocity, with 0.16s presentation-only contact grace for downhill gaps. Jumps, climbs and fast falls cancel grace. Terrain elevation never becomes additional bob amplitude. Flat-ground bob, bounded offsets and the 0.25 bending multiplier remain.
- **Composition:** the active footprint is approximately **154 Ã— 216m**, previously about **192 Ã— 244m**. Central masses are individually repositioned and reshaped; the whole fountain district moves **28m closer**, to **(45, 50.35, 107)**. Its elevation, relative final ascent and separate taller spire remain. The threefold distance target is retired.
- **Topography:** broad walking saddles contrast with deliberate rock faces. Grass-labelled triangles are at most 30Â°; steeper areas use rock. There is no increase to the player's slope limit or change to movement physics.
- **Three lakes:** original sanctuary at **(7, .05, -26)** preserved; middle lake **(0, 7, 29)**; upper lake **(26, 21, 76)**. Both new lakes occupy shallow local depressions and remain ordinary, damageable combat space. Neither is a checkpoint.
- **Watershed:** the tall northeastern waterfall feeds the upper lake, then smaller falls/streams descend to the middle lake and original lake. Animated downstream markings and bounded cosmetic particles communicate flow. Triangle-based WaterSource picking reuses existing gathering. A high rock seep feeds the upper collecting crevice pool and overflows to the upper lake. Existing high shoulder/saddle/final sources have shared stone collecting rims; scattered provisional pockets are disabled.
- **Orange summit gem:** active object, collection and completion indicator disabled. Assets and implementation retained.
- **Existing systems:** arrival/emergence positions and existing guidance lights/crystals follow the revised geography. Nightfall distance/height thresholds become **28m / 7m**, previously 36m / 9m; 16s dusk and 55m arrival proximity remain. Original lake, cavern mouth, retry, combat balancing, water/ice/gourd, Umi and chapter ending remain.

## Where to tune

Open **Assets/Scenes/Valley01.unity** after Unity finishes importing.

| Setting | Location |
| --- | --- |
| Bob amplitude, frequency, bending multiplier and **Slope Contact Grace** | Player â†’ First Person Head Bob |
| Lake sizes/positions, watershed bounds, basin/channel depth and river control points | Assets/Prototype/Terrain01Corrections/Watershed profile.asset |
| Apply that profile's ground/lake/river edits | Aquarius â†’ Terrain 01 Corrections â†’ Rebake configured watershed; review supports and save the scene deliberately |
| Flow colour and speed | Assets/Prototype/Terrain01Corrections/Downstream water.mat |
| Cave ramp, landing, roof closures and new water objects | Hierarchy: Terrain 01 corrections - lakes and catchments |
| Rock composition | Existing Terrain 01 geography children; fountain assembly remains distributed across its existing scene groups |
| Nightfall thresholds / arrival bounds | Combat02 - Withered survival and arrivals â†’ Withered Encounter |

The profile is editor-only bake data. Rebuilding does not automatically reseat every high source, rock, light or enemy arrival marker after arbitrary topography changes; check those supports. Use the new watershed rebake command for this iteration; the older Terrain 01 profile/menu describes the preceding terrain.

## Verification

[Focused results](../../Builds/Terrain01Corrections/validation.txt), [camera measurements](../../Builds/Terrain01Corrections/headbob.txt), [water/performance inventory](../../Builds/Terrain01Corrections/network-inspection.txt) and [preservation audit](../../Builds/Terrain01Corrections/preservation-audit.json).

- Native capsule walking/sprinting checks at **0Â°, Â±15Â°, Â±25Â°** retain cadence. Flat walking/sprinting RMS offsets remain .03913/.04195m; bending sprint RMS .01049m. Real jumps suppress steps; offsets remain bounded.
- Native walking reaches the original shove approach from the new floor recovery ramp without jumping. Ramp mesh is a closed two-manifold solid; upward probes confirm roof coverage and lesson-route clearance.
- More than 1,400 ground coverage probes find no holes. Water gathering/picking, distinct descending lake levels, damage at both new lakes, regional cliff arrivals and disabled gem are checked.
- **204** centreline probes find no channel overburial above +.35m or unsupported gap below -1.6m. This is a geometric sampling tolerance, not proof of every shoreline pixel; cosmetic falls are intentionally above solid terrain.
- Real source drawing, progressive freezing and native movement still reach the fountain over an **arranged** freeform ice ascent. The fountain, nightfall/fainting/respawn, tutorial and prior combat regression chain pass.
- Actual Play Mode chapter/restart results are in [native chapter check](../../Builds/Terrain01Corrections/chapter-playmode.txt). Inputs, initial positioning and focus are supplied programmatically; this is not physical-key or human freehand validation.

One existing arrival test now measures peak-to-contact fall height rather than its launch height; its substantial-drop threshold is unchanged. Investigation failures involving a ramp lip, intersecting feeder, hidden outlet and a test fixture's damage cooldown were corrected and rerun. No unresolved final regression failure is being treated as an approved baseline.

## Performance and limits

The replacement static ground has **56,100 triangles**, versus 21,204 in the previous expanded ground. The one-metre sampling improves river/shore conformity; the mesh is baked once, not rebuilt during play. Correction-root meshes total **744 triangles**, with no new lights or rigidbodies. Five reused cosmetic particle systems have a combined **80-particle cap**. No fluid simulation or extra camera physics queries were added. This is an asset budget assessment, **not an FPS benchmark**.

Greybox shorelines, rock/grass material borders and waterfall ribbons remain visibly faceted. Human playtesting is still needed for overall travel time, comfortable freehand routes, elevated-source access under pressure, sustained enemy pursuit and target-hardware FPS. Water-source balancing remains provisional for Terrain 03.

## Modified files and preservation

Scene: **Valley01**. Runtime: **FirstPersonHeadBob.cs** and a presentation-only getter in **FirstPersonMotor.cs**. Existing editor fixture: **Combat04Task03Validation.cs**. New editor helpers: **Terrain01Corrections**, **Terrain01WaterProfile**, **Terrain01CorrectionsValidation**. New assets: nine meshes, one material, one profile under **Assets/Prototype/Terrain01Corrections**, plus **GreyboxWaterFlow.shader**. README and development queue updated.

Scoped scene merge changes 142 original records, preserves 3,098 other records and adds one corrections root. **1,290 existing assets** were verified unchanged against the pre-correction snapshot, excluding explicitly modified scene/scripts/development queue. PillarCourse is byte-identical. Approved MVP checkpoint **.checkpoints/Terrain01/before.zip** and pre-correction **.checkpoints/Terrain01Corrections/before.zip** are retained. No commit/push.

## Screenshots

Saved-scene arranged cameras; not human gameplay recordings.

![Original sanctuary lake](../../Builds/Terrain01Corrections/01-original-lake.png)

![Middle lake](../../Builds/Terrain01Corrections/02-middle-lake.png)

![Upper lake](../../Builds/Terrain01Corrections/03-upper-lake.png)

![Main waterfall and water network](../../Builds/Terrain01Corrections/04-waterfall-network.png)

![Valley overview](../../Builds/Terrain01Corrections/05-overview.png)

![Recovery ramp beside shove approach](../../Builds/Terrain01Corrections/06-cave-recovery.png)

![Closed water-room overhead space](../../Builds/Terrain01Corrections/07-cave-closure.png)

Stop for human approval before Terrain 02.
