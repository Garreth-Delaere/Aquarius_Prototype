# Terrain 03 — Traversal challenges and water distribution

Implemented 14 December 2026 after Terrain 02 human approval. Awaiting human playtesting; Terrain 04 has not begun.

## Fountain correction

Entering the fountain sanctuary now makes the spirit independently approach its existing waiting position. The objective becomes exactly **Speak to the water spirit**. The player retains movement/look and can leave/return or wait indefinitely.

One contextual **E** starts the entire concluding sequence: the spirit glides into the magical water itself, complete rejuvenation plays, then the preserved gratitude/introduction reveals Umi's name. Existing quiet pause, farewell, Chapter I screen and restart remain. No fountain pickup, carrying, placement or second post-rejuvenation E is required. The original cavern carry-and-place rescue is unchanged. E still takes priority over storage only for a valid interaction target.

## Enemy pressure

| Setting | Before | Terrain 03 |
| --- | ---: | ---: |
| Eligible standard / large actors | 6 / 2 | 12 / 4 |
| Actual eligible population | 8 | **16** |
| Configured live cap | 12 | **16** |
| Total fixed pool, including disabled small slots | 12 | 20 |
| Recurring arrival interval | 6–9s | **3.5–5s** |
| Actors per arrival batch | 2 | 2 |
| Minimum player distance / cliff entry duration | 10m / 2.4s | unchanged |
| Corpse cap / shared audio voices | 24 / 8 | unchanged |

The previous cap exceeded the eight eligible slots, so raising that number alone would not have increased the actual population. Eight existing-prototype copies are pre-authored; no per-arrival instantiation or new variant. Small Withered remain disabled. Health, damage, freezing, knockback, pursuit, attacks, knockdowns, sounds and appearance are preserved. Existing arrival locations, warnings, lake/fountain sanctuaries and nightfall timing remain. Detailed encounter placement remains Terrain 04.

## Traversal spaces

**Dry saddle gully — north/west of the middle lake, around (-6,59).** A localized dry depression interrupts the direct ascent. A single held-water body can make a short rising bridge; curved crossings, footholds and existing ice reuse remain possible. A tapered western end provides walking recovery after a failed attempt. Longer ground approaches remain available around the formation.

**Attached buttress shoulder — the large rock east of the middle lake.** One shared-mesh shoulder projects from its southwest face, around (31,21.5,46), with a landing near height26m. It presents a substantial water-assisted ascent and an elevated escape option. It intersects the existing formation rather than floating. A further construction can reach the formation's upper catchment; its northern rim permits a descending ice shortcut towards the upper basin. No prescribed path, kill gate or new instruction is added.

The arranged route uses river water for the first ascent, the existing **160-unit gourd reserve** for the next construction, and the catchment for the descent. A separate gully bridge uses only a held **160-unit** lake draw. All tested shapes respect the existing **14m** stream length. These are feasible examples, not required solutions; source gathering, manual melting/reclaiming, longer routes and creative alternatives remain available.

Only **495 terrain vertices** change for the gully. The approved arch shoulder, valley dimensions, three lakes, water network, landmarks and fountain position remain. Terrain stays at **56,100 triangles**; one reused static rock adds44 triangles and one collider. No new lights, rigidbodies, abilities or runtime terrain generation.

## Water distribution

- Three lakes and existing connected river surfaces remain the principal gathering/recovery network.
- The former **Upper saddle seep** moves to **Buttress rain catchment**, at **(36,31.07,50)**. Its existing pool, renderer and collecting rim are reused. The selected rim is lowered to roughly17cm above the rock floor so the player can walk across it comfortably.
- This shared formation-top source serves multiple decisions; no extra source is placed on each intermediate foothold. Removing the old saddle convenience pocket makes reserve planning/reclamation more relevant in the final approach.
- Western/eastern high seeps, upper collecting crevice and final approach spring remain. Existing unlimited environmental supply policy, finite held/gourd quantities and melting accounting are unchanged.
- Failed constructions do not exhaust the reservoirs. Native walking recovery from the gully is verified; returning to water or reclaiming ice remains possible. New pools do not become sanctuaries.

## Settings

| What | Inspector location |
| --- | --- |
| Live cap, recurring interval/batch and pool | Combat02 - Withered survival and arrivals → Withered Encounter |
| Dry gully depth, width and taper | Assets/Prototype/Terrain03/Route profile.asset; Centre uses world **X,Z** |
| Apply gully profile edits | Aquarius → Terrain 03 → Rebake dry gully; review routes/water/arrival supports and save deliberately |
| Attached shoulder size/position | Terrain 03 - water-assisted routes → Sheared buttress shoulder - attached elevated escape |
| Relocated water source / rim | Hierarchy search **Buttress rain catchment** (two existing objects) |
| Fountain waiting point / speech range / entry timing | Spirit Fountain Chapter → Restored Waiting Spot, Conclusion Reach (3m), Arrival Rest Duration (1.6s), Spirit Entry Duration (.7s) |

Movement, defence and water settings retain their approved values. The pool has16 eligible actors; Max Active directly limits how many can appear.

## Validation and limits

[Focused results](../../Builds/Terrain03/validation.txt), [native routes](../../Builds/Terrain03/routes.txt), [CPU/cadence measurements](../../Builds/Terrain03/performance.txt), [preservation audit](../../Builds/Terrain03/preservation-audit.json) and [Play Mode chapter/restart](../../Builds/Terrain03/chapter-playmode.txt).

- Independent spirit arrival, exact objective, ten-minute waiting, deliberate single E, water entry, rejuvenation, introduction, completion and restart pass. Cavern rescue and tutorial skipping remain covered by regressions.
- Fixed20-slot pool reaches16 active standard/large actors without enabling small enemies. Timer-only simulation produces **10 arrivals in24s**. Distance/anticipation and corpse/audio bounds remain.
- Native capsule movement crosses an arranged gully bridge, walks out through its recovery taper, follows the longer western approach, ascends the shoulder/catchment and descends towards the upper basin.
- Source reach and unobstructed collection rays pass. The reserve supplies exactly160 units; manual melting preserves snapshot quantity and permits existing pickup/reuse.
- Approved fountain sightlines, water/terrain probes, final ascent, combat balancing, knockdowns, fainting and respawn regressions pass. Population-only fixture expectations were updated to the authorized16 eligible /20 total slots; old combat assertions remain.

Warm editor/native AI-only mean step measurements were approximately **.062ms for8 actors / .132ms for16**. They exclude rendering, presentation animation and human input; **these are not FPS measurements**. Routes and crowds were tested separately with arranged inputs. Freehand traversal under live combat, difficulty, source spacing and rendered FPS still require human playtesting.

The historical fainting fixture still logs180 inactive-controller warnings, matching the prior approved baseline; it directly simulates disabled enemies. No unresolved failed assertions remain. Greybox art and straight fault-like gully edges remain provisional.

## Delivery

Scene: **Valley01**. Runtime changes: **SpiritFountainChapter** and the fountain objective in **CavernRescueOnboarding**. Enemy changes are scene configuration and pooled copies; combat code is unchanged. New editor helpers: **Terrain03**, **Terrain03RouteProfile**, **Terrain03Validation**. One derived terrain mesh and editor route profile added. Existing ending/Play Mode fixtures and three population expectation fixtures updated, alongside README and the development queue.

Approved MVP checkpoint **.checkpoints/Terrain01/before.zip** and pre-Terrain03 checkpoint **.checkpoints/Terrain03/before.zip** retained. Unrelated assets and PillarCourse preserved. No commit/push. No Terrain04, ranged enemies, wildlife, additional abilities or detailed art.

## Views

Saved-scene arranged cameras; not human gameplay recordings.

![Dry gully](../../Builds/Terrain03/01-dry-gully.png)

![Western recovery](../../Builds/Terrain03/02-western-recovery.png)

![Attached buttress shoulder](../../Builds/Terrain03/03-buttress-shoulder.png)

![Upper catchment and descending route](../../Builds/Terrain03/04-catchment-and-descent.png)

![Valley overview](../../Builds/Terrain03/05-overview.png)

[Spirit waiting before E](../../Builds/Terrain03/native-waiting.png) · [independent rejuvenation](../../Builds/Terrain03/native-rejuvenation.png)

Stop for human approval before Terrain 04.
