# Terrain 02 — Landmarks, sightlines and natural guidance

Implemented 14 December 2026 after Terrain 01 human approval. Awaiting human playtesting; Terrain 03 has not begun.

## Two requested corrections

**Directional movement:** removed the contextual sideways/backward jump lesson and its persistent learning card. No replacement hint or prerequisite. Shift+A/S/D+Space, ordinary jumps, cooldowns, movement and feedback remain unchanged. The H reference records the movement only after the player independently performs it.

**Deliberate conclusion:** complete rejuvenation now releases movement/look and sends the anonymous restored spirit to a waiting position beside the basin. It waits indefinitely, including if the player leaves and returns. Looking towards it within reach exposes the existing contextual E card: “Talk to the water spirit.” E starts the preserved gratitude/introduction exchange; “I'm Umi.” still reveals the name at the approved line. The existing quiet pause, farewell, completion fade/screen and restart follow that interaction. Space cannot start the waiting conversation, and one E cannot also refill water or repeat rejuvenation.

## Geographical identity

- **Landing lake:** the open basin beneath the cavern retains its peaceful sanctuary. An existing shoreline rock becomes a tall leaning sentinel, giving the basin a recognizable shore silhouette.
- **Middle lake:** the existing three-piece stone gate moves beside the northeastern bank. Its opening frames the fountain from the southeastern approach. Both sides of the lake remain optional routes.
- **Upper lake:** three shared-mesh broken rock fingers form a western silhouette, contrasting with the waterfall and larger fountain shoulders. This basin reads as the more enclosed destination-side lake.
- **Orientation:** the existing main waterfall, connected rivers and summit spires remain the large-scale anchors. Three existing crystals are repositioned near useful openings; no lights or navigation UI are added.

The 154×216m footprint, lake shapes/levels, water network, source accounting and final fountain position **(45,50.35,107)** are retained. The fountain stays on the second-highest major spire. It remains visible at the initial reveal, middle-lake arch, upper-lake shore and final approach, with an intentionally obscured view behind the central buttress.

A native walking check found an existing steep bank inside the new arch approach. Only **128 vertices** in an **8×16m** patch are eased into a shoulder. The original ground asset is preserved; the scene uses a derived mesh with identical footprint and triangle count. No other terrain heights change. The arch is a readable optional opening, not a new traversal lesson/checkpoint.

## Inspector settings

| What | Where |
| --- | --- |
| Waiting location | Spirit Fountain 01 - sacred refuge and chapter conclusion → Restored companion - summit waiting position (Transform) |
| Conversation reach / movement to waiting location | Spirit Fountain Chapter → **Conclusion Reach: 3m**, **Restored Move Duration: 1.2s**, **Restored Waiting Spot** |
| Existing post-introduction lookout pause | Spirit Fountain Chapter → Restored Rest Duration; this no longer starts before the deliberate E interaction |
| Middle-lake arch | Landmark 3 - Stone gate - placeholder; its two supports are seated to the bank |
| Landing sentinel | Valley rocks - shared simple meshes → Weathered outcrop 4 |
| Upper-lake fingers | Terrain 02 - landmarks and framed views → three named rock children |
| Local shoulder mesh | Assets/Prototype/Terrain02/Arch bank shoulder.asset |

The shoulder is baked static geometry. If relocating the arch or rebuilding the earlier watershed later, review the bank/feet and walking clearance together. Empty “View” children are inspection references; they create no player-visible markers or gameplay objectives. Approved defence tuning remains in Player Defence.

## Focused validation

[Focused results](../../Builds/Terrain02/validation.txt), [sightline probes](../../Builds/Terrain02/sightlines.txt), [arch walk](../../Builds/Terrain02/arch-walk.txt), [local patch](../../Builds/Terrain02/local-ground-patch.txt), [performance inventory](../../Builds/Terrain02/performance.txt) and [preservation audit](../../Builds/Terrain02/preservation-audit.json).

- No directional instruction appears on entering pursuit or after discovery. All existing dodge combinations, regular jumping, cooldowns and collision/input protection pass.
- Rejuvenation releases controls; native walking is possible. A ten-minute simulated wait, leaving/returning, out-of-range/obstructed interaction, Space, single-E priority and reset pass.
- Four meaningful clear fountain sightlines and one intentional obstruction pass; paired daylight/night screenshots show the framing and luminous destination.
- Native walking passes through the arch without jumping. Terrain footprint/outer heights, water-channel probes, ordinary-lake vulnerability and original sanctuary remain correct.
- Complete fountain dialogue/name/fade and terrain/combat/fainting/respawn regressions pass. Real Unity Play Mode verifies waiting, deliberate E, chapter completion, actual scene restart and tutorial skipping after restart: [results](../../Builds/Terrain02/chapter-playmode.txt).

Checks use arranged inputs/poses and native physics; they are not human freehand navigation tests. The older fainting fixture emits **180 inactive-controller warnings**, also present in the approved baseline; it directly simulates disabled enemies. These are documented separately from failed assertions. No unrelated combat fix was introduced.

## Performance and preservation

Three reused static rock meshes add **132 triangles**, three renderers/colliders and no lights, rigidbodies, fluid simulation or pathfinding. The local terrain retains **56,100 triangles** and is not generated during play. Existing arch/shoreline geometry, materials and illumination are reused. FPS and subjective nighttime navigation still require human playtesting.

Modified scene: **Valley01**. Runtime: **SpiritFountainChapter**, **MechanicCues**, and the fountain objective label in **CavernRescueOnboarding**. Existing ending validation/Play Mode fixtures updated for the intentional E transition. New editor helpers: **Terrain02**, **Terrain02Validation**. One derived terrain mesh, README and development queue added/updated. Other movement, water, ice, combat and enemy implementations remain unchanged; PillarCourse is byte-identical.

Approved MVP checkpoint **.checkpoints/Terrain01/before.zip** and pre-Terrain02 checkpoint **.checkpoints/Terrain02/before.zip** retained. No commit/push. No Terrain03, detailed art, encounter redesign, wildlife, collectibles or new navigation mechanics.

## Representative views

**Landing lake: cavern backdrop and leaning shoreline sentinel**

![Landing lake](../../Builds/Terrain02/07-original-lake-identity-day.png)

**Middle lake: river connections and stone arch**

![Middle lake](../../Builds/Terrain02/08-middle-lake-identity-day.png)

**Upper lake: broken fingers and enclosing fountain shoulders**

![Upper lake](../../Builds/Terrain02/09-upper-lake-identity-day.png)

**Fountain framed through the arch at night**

![Nighttime arch sightline](../../Builds/Terrain02/02-middle-lake-arch-night.png)

[Initial reveal — day](../../Builds/Terrain02/01-landing-lake-day.png) · [night](../../Builds/Terrain02/01-landing-lake-night.png)

[Upper-shore rediscovery — day](../../Builds/Terrain02/03-upper-lake-fingers-day.png) · [night](../../Builds/Terrain02/03-upper-lake-fingers-night.png)

[Final approach — day](../../Builds/Terrain02/04-final-approach-rediscovery-day.png) · [night](../../Builds/Terrain02/04-final-approach-rediscovery-night.png)

[Temporary obstruction](../../Builds/Terrain02/05-behind-buttress-day.png) · [overview](../../Builds/Terrain02/06-overview-day.png) · [night overview](../../Builds/Terrain02/06-overview-night.png) · [restored spirit waiting](../../Builds/Terrain02/native-waiting.png)

Saved-scene cameras and programmatic Play Mode captures; not human gameplay recordings. Stop for human approval before Terrain 03.
