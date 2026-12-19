# Terrain 04C — route clarity and standard Withered polish

Implemented for human playtesting. Terrain05 has not begun.

## Fountain approach

The existing fountain landmark, three-lake terrain, water sources, vegetation and encounter regions are preserved. Added small worn-ground launch/landing clearings and grounded crystal clusters to communicate this sequence:

**Upper-lake northern passage → crevice water → western shoulder → upper saddle → final water terrace → fountain.**

- The crevice cue marks reachable water and a gathering/takeoff area.
- A taller western-shoulder crystal at approximately30/37.5/99.5 and a saddle crystal near31/41/106 indicate the next stable landings. Their centres are visible from the preceding gathering/landing areas in native collision checks. Markers were moved forward after screenshot review showed that initial placements exposed only their tips.
- Two short-range5.5m shadowless lights illuminate those landing areas at night. Existing final-water crystals retain their established X/Z location and gain a taller2.6m silhouette. The accepted final-water light position is retained.
- Five tiny static trail patches mark supported ground and shelf landings. They do not paint a continuous route up vertical rock, bridge gaps, add collision or prescribe an ice shape. Existing final-water trail and alternative approaches remain.

The new guidance root adds six shared-mesh crystal renderers, one50-triangle clearing mesh and two local lights. No terrain mesh, rock collider, source quantity, global illumination setting or waypoint/instruction UI changed.

## Actual damage findings and revised durability

Native baseline traces are in `Builds/Terrain04C/before-damage.txt`:

| Averaged water-contact speed | Previous damage per registered hit | Revised standard damage |
|---|---:|---:|
|2m/s|0|0|
|4m/s|33.95|20.16|
|6m/s|45|27|
|8.5m/s|57.5|33.25|
|10–12m/s|65|37|

**Confirmed:** the old upper-speed curve intentionally allowed two-hit standard kills:65+65 exceeds100 health. This is not a hidden health or frozen-target multiplier.

**Also reproduced in an arranged contact fixture:** two same-direction sections separated by a short contact gap scored two hits. The old0.08s rearm gap plus0.12s damage interval allowed this, even when both sections represented one sweep. Sustained uninterrupted overlap still scored only once. This confirms a possible registration mechanism, not the exact gestures used in the human session; no human input trace was available.

Standard health remains100. Solid27-point hits take four; powerful37-point hits take three; weak hits take more. All active standard slots are authored consistently. Physical impulse, resistance, launches, hard-hit feedback, water quantity and continuous control are unchanged.

A configurable **Same Direction Repeat Interval0.35s** now guards rapid same-direction recontacts. Intentional redirection retains the existing55-degree threshold and0.12s damage interval; later deliberate same-direction returns still work. Slow/stationary overlap remains damage-free. There is no new attack input, resource cost or frozen-target damage multiplier.

## Wooden fragmentation

Fatal liquid strikes pass their actual sampled motion into the existing **WitheredRemains** pool. The intact body and glowing eyes disappear; five recognizable torso/limb pieces plus four splinter chunks detach, spread and tumble along short parabolic trajectories. Existing shared dust/wood-chip particles and fracture/lethal/rattle sounds reinforce the break.

Direction and spread reflect the fatal strike. Landing endpoints are projected onto terrain at death, excluding player and enemy colliders. Each chunk reaches a resting pose aligned to its sampled surface. Settled remains reuse the existing combined meshes, at most two draws per corpse.

This is deliberately visual kinematics, not a ragdoll or destructible-mesh system: no fragment rigidbodies or colliders are created, and no continuous fragment collision queries run. Flight may clip an intervening wall; pieces do not collide with each other or gameplay actors. Terrain-projected settling is an approximation, particularly when supports later melt. These limits need human review alongside the improved destruction feel.

Bounds remain **24 corpse slots**, **four simultaneously animated fragmenting bodies** and the existing shared particle/voice limits. Each body animates nine chunks; when the flight cap is reached, the oldest flight finishes into cheap static remains. Default flight duration is0.9s, effective duration the greater of this and the legacy collapse duration. Default range4m and arc height1.1 scale with impact strength. Group stress checks exceeded the corpse count without unbounded growth.

## Standard-only encounters

**Allow Large Withered** is off, and the existing small-variant switch remains off. Both ordinary spawning and preferred-large staged requests respect these switches.

All four original large and four small actors, models, materials, health/resistance values and configuration remain banked. Four pooled standard copies replace the unavailable large slots. The roster therefore contains24 stored actors:16 eligible standards, four inactive large and four inactive small. The simultaneous active cap remains16.

Encounter budgets, timing, supported posts, local pursuit areas, quiet traversal, escape reinforcements, sanctuary and chapter objectives are unchanged. Existing large-preplacement preferences remain stored for future experiments; while large enemies are disabled those requests select standards.

## Tuning in Unity

- **Combat02 - Withered survival and arrivals → Withered Encounter:** **Allow Large Withered** and **Allow Small Withered**. Both off for this iteration. **Maximum Active16** and the accepted journey reference/budgets remain.
- Select a standard actor from **Population → Fire Ghoul**: **Slow Liquid Damage14**, **Strong Liquid Damage27**, **Powerful Liquid Damage37**, **Same Direction Repeat Interval0.35**. Thresholds remain2.2/6/10m/s; the ordinary damage interval remains0.12s. Scene values are serialized per actor; changing only script defaults does not retune existing actors.
- Select the encounter's referenced **Withered Remains** component: **Maximum Flying Corpses4**, **Fragment Flight Duration0.9**, **Fragment Range4**, **Fragment Arc Height1.1** and existing **Maximum Corpses24**. Reducing the flying cap preserves settled corpses while reducing animated chunks.
- Hierarchy **Terrain04C - fountain approach guidance:** move/scale the grounded crystal children or adjust the two local lights. Recheck support and visibility after edits. The existing final-water pair is under the Terrain03C guidance root, near X41/Z117.5.
- `Assets/Prototype/Terrain04C/Route profile.asset` records static authoring values; the clearing mesh is baked, not generated at runtime. Profile edits require a deliberate rebake/review rather than changing the live mesh automatically.

## Validation and delivery

Focused native/arranged checks cover four solid/three powerful kills at30/60/144Hz, survival after two meaningful hits, one-hit continuous overlap, rapid separated32/160-droplet sections, legitimate later recontacts, retained airborne launch/recovery, damage-free tactical freezing/melting, directional anatomical fragmentation, settlement, extinguished eyes, zero added physics bodies, repeated group deaths and bounded static remains.

Guidance checks cover grounded markers, two bounded shadowless lights, low triangle cost, no barriers and centre visibility between key traversal points. Existing finite-wave, quiet-recovery, final-pressure, full-bypass/aggro-return, final ice ascent, sanctuary and chapter-conclusion regressions pass. Actual Play Mode validation additionally covers standard-only staged spawns, existing hitstop, tutorial skipping, fountain interaction, rejuvenation/name revelation, completion and scene restart. 91 focused checks and 17 Play Mode checks passed.

These are programmatic poses, velocities and native simulation, not human freehand playtesting or rendered-FPS measurements. Navigation clarity, gesture classification, perceived impact weight and destruction satisfaction await human approval. The existing local enemy steering has not been redesigned.

Existing runtime scripts modified: `FireGhoul.cs`, `WitheredEncounter.cs`, `WitheredRemains.cs`. `Valley01.unity` receives localized standard tuning, composition switches/pool copies, remains settings and guidance. New editor helpers: `Terrain04C.cs`, `Terrain04CValidation.cs`, `Terrain04CPlaySmoke.cs`, `Terrain04CRouteProfile.cs`; new static profile/clearing assets are under `Assets/Prototype/Terrain04C`. README and development queue updated.

Pre-change checkpoint: `.checkpoints/Terrain04C/before.zip`. Approved MVP `.checkpoints/Terrain01/before.zip` preserved. No commit/push. Stop before Terrain05 pending human approval.

## Representative native screenshots

Arranged cameras and a fatal strike against an actor with27 remaining health; not a claim of a full-health one-hit kill or a human gameplay recording.

![Crevice to western landing at night](../../Builds/Terrain04C/01-upper-lake-approach-night.png)

![Fountain route overview](../../Builds/Terrain04C/02-fountain-route-overview.png)

![Western shoulder to saddle](../../Builds/Terrain04C/03-shoulder-to-saddle-night.png)

![Wooden body breaking apart](../../Builds/Terrain04C/04-fragmentation-in-flight.png)

![Settled wooden remains](../../Builds/Terrain04C/05-settled-wooden-remains.png)
