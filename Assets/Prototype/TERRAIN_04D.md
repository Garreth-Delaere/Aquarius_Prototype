# Terrain 04D — walkable spaces and ambient enemy presence

Implemented for human playtesting. Combat 06A has not begun.

## What changed

In **Assets/Scenes/Valley01.unity**, five localized walking areas now have broader, graded ground rather than relying on lighting alone:

- Middle-lake eastern bank and the approach to the dry gully.
- Gully landing, western rock passage and northern approach around the existing outcrop.
- Western bank of the crevice stream above the upper lake.
- A wider, nearly level observation/combat/sculpting apron below the fountain approach.
- A short walking bench beside the larger river, ending below the existing eastern rock step.

Walking cores are approximately **4.2–5 m wide**, with feathered shoulders; the fountain apron has an approximately **8 m-wide grading footprint**. Existing water footprints are protected. The dry-gully floor, western shoulder, upper saddle and final climb remain deliberate water-assisted traversal opportunities. No rocks were moved or new barriers added.

The terrain rendering and collider use the same derived mesh. Only 1,631 of 34,807 vertices change height, by at most 3.5 m. Original terrain assets are retained. The valley retains 56,100 ground triangles, its footprint, three lakes, source meshes and river network.

Existing worn-ground markings, vegetation, crystals, lights and affected arrival-post heights follow the revised ground. Vegetation frames the walking cores instead of covering them. One combined worn-earth ribbon adds 632 triangles; 1,192 plant triangles were removed from the cores. No additional lights, plant colliders or runtime terrain generation.

## Ambient Withered

Two finite, isolated **standard** Withered placements supplement the existing combat groups: one on the riverside stretch before the gully, and one near the northern ridge beyond the upper-lake fight. Each has one survivor per attempt, no replacement budget and a local pursuit area. The gully remains peaceful.

Two reserved pool slots retain these survivors without recycling them into major encounters. Distant, hidden, settled survivors sleep in place and wake only when nearby, hidden and unobstructed. Health and position persist. Frozen, recoiling, attacking and recovering actors are not silently retired. Defeated ambient actors do not return until a retry/reset.

The first four encounter regions retain their approved budgets, timing and horizontal positions. The global live cap stays **16**; the pool grows from 24 to 26, with large/small variants still banked. Existing standard combat, damage, launches, tactical freezing, fragmentation, sounds and movement scripts are unchanged. Looking back at a distant survivor can keep it active temporarily; the shared cap still applies.

## Settings

- Select **Terrain04B - staged Chapter I encounters**, component **Withered Journey**. The final two Regions contain the ambient bounds, posts and reserved actors. Defaults: wake distance **18 m**, sleep distance **24 m**, check interval **0.5 s**. Each region's total budget and maximum alive are **1**.
- Existing **Withered Encounter** retains `Maximum Active = 16`, with small/large encounters disabled.
- **Assets/Prototype/Terrain04D/Walking banks profile.asset** records the corridors, height limits, widths and feathering. These are **baked authoring values**, not live terrain sliders; changing them alone does not reshape the scene. The authoring pass refuses to overwrite an existing authored root, protecting subsequent human edits.
- Scene root **Terrain04D - comfortable walking banks** owns the new visual ribbon and two arrival posts. The physical ground remains on **Expanded continuous valley - terrain 01**.

Runtime changes: `WitheredJourney.cs`, `WitheredEncounter.cs`. Editor-only authoring/evidence/validation helpers: `Terrain04D*.cs`. Derived meshes/profile: `Assets/Prototype/Terrain04D/`. Queue and root README updated.

## Validation and limits

- **110 focused native checks passed**: no-jump walking along each revised corridor; arrival support and sanctuary exclusions; ambient activation, no visible retirement, wounded return, obstruction-safe waking, permanent defeat within an attempt and reset; preserved major encounter budgets; seven final threats after bypassing ordinary groups; peaceful gully; real ice bridge/recovery, cave crossing and final ascent; fountain sanctuary and chapter conclusion.
- **Three additional native navigation checks passed**: standard Withered pursued and attacked across the middle bank, northern passage and fountain apron.
- **17 actual Play Mode checks passed on the exact merged delivery scene**: tutorial skip, local emergence, standard-only final pressure, deliberate fountain interaction, rejuvenation, Umi revelation, completion, restart and repeat skip.
- Tests use arranged positions and inputs. They are not human navigation/combat usability tests or a rendered FPS benchmark. The existing local navigation system remains in use; no valley-wide pathfinding was introduced.
- Ambient checks are bounded to two actors, twice per second. Terrain triangle count and lighting count are unchanged. Human testing should judge passage comfort, destination clarity, combat rhythm and FPS on the target machine.

Focused logs and matching-camera day/night comparisons are in **Builds/Terrain04D/**. A pre-change backup is **.checkpoints/Terrain04D/before.zip**; the recoverable MVP checkpoint is retained. Unrelated scene records, original assets, packages and project settings are preserved. No commit or push.

## Before / after

Native scene renders with matching arranged cameras, not human gameplay captures.

| Area | Before | After |
| --- | --- | --- |
| Fountain-foot gathering space | ![Before](../../Builds/Terrain04D/03-fountain-foot-before-day.png) | ![After](../../Builds/Terrain04D/03-fountain-foot-after-day.png) |
| Northern rock passage | ![Before](../../Builds/Terrain04D/02-northern-walk-before-day.png) | ![After](../../Builds/Terrain04D/02-northern-walk-after-day.png) |

Additional comparisons: [middle riverside before](../../Builds/Terrain04D/01-middle-riverside-before-day.png), [after](../../Builds/Terrain04D/01-middle-riverside-after-day.png); [main river before](../../Builds/Terrain04D/04-main-river-bank-before-day.png), [after](../../Builds/Terrain04D/04-main-river-bank-after-day.png). Matching nighttime views are alongside them.

## Human playtest

Walk from the middle lake through the northern passage to the crevice water and fountain foot. Judge whether the ground clearly communicates ordinary walking, and whether the elevated destinations remain inviting ice challenges. Fight or evade each lone watcher, return after leaving, then clear it and confirm it stays gone. Compare quiet gully recovery with the larger upper-lake and fountain fights. Try the full ascent, defeat/retry and chapter ending.

Await human approval before Combat 06A.
