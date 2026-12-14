# Terrain 01 — Expanded valley geography

The complete MVP/Spirit Fountain 01 received human approval. Terrain 01 is implemented and awaiting human playtesting. No Terrain 02, new mechanics, detailed encounter/challenge design, storytelling, wildlife, ranged enemies, subsequent chapters, commit or push.

## Scale and composition

| Measure | Approved MVP | Terrain 01 |
| --- | ---: | ---: |
| Approximate ground footprint | 116 × 116m | 192 × 244m |
| Shore/departure boundary → fountain, horizontal straight-line lower bound | 48.94m | 147.33m |
| Meaningful displacement ratio | 1 | **3.01** |
| Fountain destination elevation | 20.85m | 50.35m |
| Tallest major spire top | about 22.5m | about 71m |

Both distance measurements use the same current lake bounds plus the existing four-metre departure margin. This compares direct traversable displacement, not measured human journey time or a promise that every chosen route is three times as long. Arranged ground routes to the upper spring district measure about **161m west / 153m east**, before the final ascent.

The world was expanded with a new continuous elevation mesh, not by scaling the entire level. Walking, sprinting, jump height, air control, manipulation range, water quantity, stream length, ice construction and combat tuning are unchanged.

- **Cavern overlook:** original mouth (7, 21.34, −37.90), tutorial and leap preserved; the new upper spires form the distant destination.
- **Lake basin:** original scaled lake, sanctuary, collision/bed and peaceful arrival preserved. Southern terrain uses the approved mesh geometry.
- **Lower valley:** rolling ground, retained lower landmarks and an open departure area. Nightfall/emergence occur here.
- **Central valley:** contrasting hills, an uneven longitudinal ravine/depression, broad mesas and the relocated natural stone gate. Open west/east corridors offer alternatives to direct ice-assisted crossings.
- **Upper valley:** higher continuous terrain, large shoulders and a broad western saddle. Western elevations provide a more forgiving ascent; the eastern shoulder permits a steeper alternative. No route is marked or enforced.
- **Fountain summit:** destination moved to **(45, 50.35, 135)**. Its existing basin, sacred architecture, sanctuary/contact point, final terrace, rejuvenation and ending move together. The taller separate spire reaches about 71m; the fountain remains on the second-highest major spire.

The former numbered outdoor stepping-rock chain and four obsolete ascent sources/associated falls are disabled, retained for recovery. Cave challenges are not retired. The southern ground object's original “116 x 116” hierarchy name is retained for existing references; it now renders only the preserved southern section.

## Playable geography and system adaptations

Thirteen provisional ordinary-water springs/seep pockets reuse the existing WaterSource and materials. They sit on ray-tested terrain or rock surfaces, including western/eastern high shoulders and the saddle. The existing final approach spring remains usable. Ordinary sources retain the currently approved unlimited supply; the gourd and held-body/resource limits are unchanged. This is provisional distribution, not final resource optimization.

Existing crystals and fill/water lights were redistributed around the new sources without adding lights. The celestial backdrop and camera far clip cover the larger environment; camera FOV and look limits are unchanged.

Twelve authored perimeter arrival locations reuse cliff fall/collapse/recovery, supported by simple static outcrops. Initial ground emergence points move into the lower valley. Encounter bounds expand around the map and all enemy activation areas follow those bounds. A single optional **Maximum Arrival Distance** filter (55m here; zero preserves legacy behaviour) prevents the bounded population being consumed by arrivals on the far side of the expanded map. Existing live limits, standard/large eligibility, small-variant exclusion, offscreen pursuit, damage, shove, dodge, knockdowns, sounds and remains are preserved.

| Withered Encounter setting | Before | Terrain 01 |
| --- | ---: | ---: |
| Progression Distance For Night | 18m | 36m |
| Progression Height For Night | 5m | 9m |
| Dusk Duration | 12s | 16s |
| Maximum Arrival Distance | legacy/unbounded | 55m |

Departure delay 0.3s, maximum dusk rate 0.4/s, retry pacing and the warning/advice sequence remain. Arranged 3m/s and 12m/s departures both reached initial emergence around **z=30**, still in the lower valley. The lake remains peaceful.

The existing cavern-top retry stays **(7, 21.31, −37.90)**. Tutorial skip, powers/gourd acquisition, companion recovery, fountain arrival and chapter restart retain their existing behaviour.

## Settings and editing

Open **Assets/Scenes/Valley01.unity** after exiting Play Mode and compilation.

- **Terrain 01 - expanded valley geography:** new terrain, broad formations, provisional sources and arrival markers. Move/scale the static rock children to experiment with local composition. Source surface size/scale and existing WaterSource Inspector options remain available.
- **Assets/Prototype/Terrain01/Terrain01 profile.asset:** editor-only height-bake data, including Upper Valley Height (30), Rim Height (35), Ravine Depth (10) and the two-metre grid/layout limits. **Aquarius → Terrain 01 → Rebake ground** updates the two owned baked mesh assets and marks the scene dirty; save deliberately. It does not reposition rocks/sources/fountain after height changes. Keep the two-metre lattice when editing this iteration and recheck supports/joins after rebaking.
- **Combat02 - Withered survival and arrivals → Withered Encounter:** nightfall thresholds, Maximum Arrival Distance, playable bounds and emergence/entry marker arrays. Existing population/cooldown controls are unchanged.
- **Spirit Fountain 01 - sacred refuge and chapter conclusion → Spirit Fountain Chapter:** approved sanctuary/rejuvenation/conclusion settings. Existing basin/crown/landing and goal transforms remain in their original scene groups; moving only this controller root later would not relocate the entire assembled fountain.

The profile and authoring tools run in the Editor only. Builds use saved static geometry; no terrain generator runs during gameplay. The full authoring entry refuses to overwrite an existing Terrain 01 root, preserving later hand edits.

## Validation

[Focused results](../../Builds/Terrain01/validation.txt) pass: scale/displacement; unchanged mouth/retry; second-highest major spire placement; more than 2,400 ground coverage probes; continuous southern join samples; clear overlook-to-fountain sightline; native cavern leap and peaceful lake arrival; fast/slow nightfall; supported/pickable sources; separate west/east ground routes; regional cliff arrivals/recovery; existing population policy; final freeform ascent and complete fountain/retry/combat regression chain.

[Journey trace](../../Builds/Terrain01/journey.txt): offline height/obstacle probes supply steering for an actual CharacterController run from the shore through the western approach. There are no intermediate player teleports. Four subsequent real-source draws and progressively frozen **arranged** shapes reach the western shoulder, saddle, final terrace and fountain. All spans respect the existing 14m stream limit; each draw remains 160 units. Earlier test ice is cleared at stationary source stops to isolate each leg; no water is added outside source draws. This is feasibility testing, not human freehand sculpting or combat under pressure.

[Actual expanded-map Play Mode check](../../Builds/Terrain01/expanded-chapter-playmode.txt) passes native-frame E pickup/place at the relocated fountain, full recovery, Umi revelation, chapter completion, actual scene restart and tutorial skipping after restart. Initial positioning/input/focus are supplied through gameplay entry methods because the hidden Game view is unfocused; no physical-key or human usability claim is made.

The complete [fountain](../../Builds/Terrain01/fountain-regression.txt), [Combat04D](../../Builds/Terrain01/task04d-regression.txt) and earlier combat regression chains pass. Two old arrival-unit fixtures now disable the new distance filter only while testing variant selection/fall recovery from the cavern spawn; new terrain tests retain the 55m filter and exercise actual valley regions. An initially uninitialized editor water fixture was corrected. No unresolved final regression failures remain.

## Requested screenshots

Arranged saved-scene cameras, without newly generated traversal paths:

**Cavern overlook**

![Cavern overlook](../../Builds/Terrain01/01-cavern-overlook.png)

**Lake basin**

![Lake basin](../../Builds/Terrain01/02-lake-basin.png)

**Central valley**

![Central valley](../../Builds/Terrain01/03-central-valley.png)

**Upper valley**

![Upper valley](../../Builds/Terrain01/04-upper-valley.png)

**Fountain looking back**

![Fountain looking back](../../Builds/Terrain01/05-fountain-lookback.png)

**Elevated layout overview**

![Entire valley](../../Builds/Terrain01/06-entire-valley.png)

## Performance, preservation and remaining checks

[Inventory](../../Builds/Terrain01/performance.txt): expanded ground **12,611 vertices / 21,204 triangles**; new geography root including water discs **23,080 triangles, 33 mesh renderers and 20 static colliders**, with **zero new rigidbodies or lights**. Original retired objects are inactive. The existing light count, bounded enemies, corpse/audio pools and water/ice optimizations are retained. This is an asset/query budget assessment, not an FPS benchmark. Existing simple steering remains; prolonged pursuit around large mesas/ravines needs human testing and later encounter work.

Modified scene: **Valley01**. New assets: two baked ground meshes and one editor-only Terrain01 profile. New editor files: Terrain01, Terrain01Profile and Terrain01Validation. Runtime modified: **WitheredEncounter only**, adding the optional arrival-distance filter. Two existing editor validation fixtures plus README/development queue were updated. Other runtime scripts, water/movement/combat tuning and PillarCourse are unchanged.

[Preservation audit](../../Builds/Terrain01/preservation-audit.json): 84 existing scene records intentionally updated, 2,879 preserved, one new geography root; 1,275 unrelated existing assets verified byte-identical. Recoverable approved-MVP baseline: **.checkpoints/Terrain01/before.zip** (Assets, ProjectSettings, Packages and README). No commit/push.

Human playtest priorities: reveal and lake leap; whether the valley feels substantial but readable; freeform shortcuts and both upper approaches; source visibility; enemy pressure/escape routes; nighttime navigation; fountain completion and defeat/retry. Coverage probes are not exhaustive capsule clearance proof. Detailed encounters, source optimization, environmental art and terrain-edge presentation remain later work. Stop for approval before Terrain 02.
