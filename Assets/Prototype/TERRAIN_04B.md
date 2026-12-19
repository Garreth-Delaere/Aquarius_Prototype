# Terrain 04B — staged encounters and airborne impacts

Implemented for human playtesting. Terrain05 has not begun.

## Encounter overview

The existing three-lake terrain, water network, trails, vegetation, lighting, spires and sanctuary remain. No terrain mesh, rock collider, source quantity or route was rebuilt. Existing gully/shoulder geometry supplies the traversal challenges; a lightweight geographic scheduler now separates enemy pressure from recovery.

| Sequence | Existing location, approximate world X/Z | Activity and population |
|---|---|---|
| Awakening and lake arrival | Cavern; landing lake7/-26 | Existing onboarding, peaceful arrival and sanctuary. No new enemies before nightfall. |
| First emergence | Eastern lower shore,16/12 to20/21 | Introductory combat: at most2 standard Withered, ground emergence. Finite group; no replacements after clearing. |
| Middle lake | Eastern bank/stone-gate approach,14/30 to26/46 | Combat around accessible lake water: at most3, including provision for one large preplaced actor. Finite group. |
| Gully and rocky passage | Existing dry gully near-6/59; buttress/shelves towards the upper basin | Quiet construction, recovery and exploration. No encounter trigger in this corridor. Existing ice shortcut, forgiving gully taper and longer ground alternative preserved. |
| Upper lake | Western/northern banks,0/76 to16/91 | More demanding combat: at most4, with a large preplaced actor where the pool permits. Lake water remains accessible. Finite group. |
| Fountain foot | Crevice pool, western shoulder and approach terraces,18/104 to53/105–116 | Escape-focused culmination: initial7, up to10 locally alive;14 total arrivals per attempt. Selected6s reinforcements can use existing cliff-fall entrances. Water at the crevice, high seep and final terrace is contested. |
| Final ascent and fountain | Upper terraces to45/50.35/107 | Reinforcements stop above the encounter's47m height limit. Existing sanctuary, spirit interaction, rejuvenation, conclusion and restart preserved. |

This adapts the proposed ordering to the actual valley: the larger interrupted-trail/gully challenge lies after the middle lake. Clearing a finite group also leaves its area quiet indefinitely for that attempt. There are no kill requirements, player collision barriers, arena lockdowns, new waypoints or scripted waterbending paths.

## Scheduling and pursuit

**WitheredJourney** schedules through the existing **WitheredEncounter** pool. It is an optional reference on the encounter; legacy spawning remains available when the reference is absent.

At nightfall, future groups can already occupy supported posts hidden from the player's current view or behind geometry. Visible or nearby posts use the existing ground-emergence sequence instead of popping in. Additional escape arrivals alternate where possible with the approved authored cliff fall/collapse/recovery. The existing10m minimum spawn distance, support/clearance checks and sanctuary exclusions remain.

Ordinary groups have finite budgets2/3/4, not a replacement timer. Initial deployments are spaced2s apart, and ordinary deployment attempts stop after14s; blocked/unsafe posts can reduce a group's actual deployment. The final group spaces its initial deployment1.4s apart, then waits6s between reinforcements. Initial counts include preplaced enemies.

Survivors pursue within their local world-space pursuit area, then return to their authored home position. They are not killed or invisibly teleported away on leaving the region, and returning players can reacquire aggro. Water damage and physical collision still work across region boundaries. This prevents a travelling horde while preserving backtracking and creative bypasses.

The global cap remains16, with20 pooled slots including four disabled small variants; corpse24 and spatial-voice8 bounds remain. Even if all nine ordinary enemies survive, seven final threats can fit simultaneously. Clearing earlier groups allows the final encounter to reach its local cap10. After14 final arrivals, a sufficiently skilled player can clear that encounter too. Nothing requires clearing it before ascending or completing the chapter.

## Combat changes

Health remains100 standard /160 large. Damage now rises from24 at2.2m/s to45 at6m/s, then65 at10m/s. Thus a standard takes three solid45-point hits, a large four; particularly powerful65-point strikes can defeat them in two/three. Weak contact remains weaker and passive overlap still cannot farm damage. Redirection, rearm and existing damage interval remain55 degrees,0.08s and0.12s.

A successful strike at8.5m/s or above launches a surviving enemy using its existing CharacterController and gravity. The default lift is5.8, scaled by the square root of the existing knockback resistance; airborne horizontal drag is1.5. Flat-floor native checks measured roughly0.84–0.91m standard rise and0.44–0.50m large rise, with substantial horizontal travel. Downward-dominant strikes retain ordinary recoil/knockdown rather than launching upward against the gesture.

The physical capsule stays upright while the existing model tumbles visually. Ceiling contact cancels upward speed; normal capsule collision handles walls and ground. Airborne enemies cannot attack. Landing reuses the cliff-arrival ground impact, wood fracture/cry, collapse and recovery duration. This adds no terrain collision damage. Fatal strikes preserve the existing persistent remains. Tactical freezing can suspend an airborne enemy without damage; thawing/melting restores gravity. Existing hard-impact hitstop, splashes, camera kick, sounds, shoves and ordinary knockdowns remain.

## Inspector settings

- **Terrain04B - staged Chapter I encounters → Withered Journey → Regions:** activity, world-space **Trigger Area**, **Pursuit Area**, supported post references, **Preplaced**, **Large Preplaced**, **Initial Count**, **Total Budget**, **Maximum Alive**, **Deploy Interval**, **Reinforcement Interval** and cliff-entry indices. Trigger areas schedule arrivals; pursuit areas govern local return behaviour. Moving the root alone does not translate these world-space bounds.
- Children named **03 Lower shore**, **05 Middle lake**, **07 Upper lake** and **08 Fountain foot** contain the supported arrival posts. Recheck support, water/sanctuary exclusion and capsule clearance after moving them or modifying terrain.
- **Combat02 - Withered survival and arrivals → Withered Encounter:** existing global cap, minimum spawn distance, offscreen pursuit balance and the new **Journey** reference. No new instruction/waypoint UI is installed.
- Select a pooled enemy's **Fire Ghoul** component: **Strong Liquid Damage45**, **Powerful Liquid Damage65**, **Powerful Water Speed10**, **Launch Speed Threshold8.5**, **Launch Lift5.8**, **Airborne Drag1.5**. Existing health, knockback resistance, freeze6s/grace3s and feedback parameters remain per actor.

## Validation and limitations

133 focused Unity-native assertions pass. They cover graded durability and flight/landing at30/60/144Hz, large resistance, wall-obstructed launches, fatal airborne follow-ups/remains, passive-overlap protection, freezing in flight, melt/gravity recovery, supported posts, finite clearing,60s of quiet recovery, final pressure, the16-actor bypass case, backtracking aggro, sanctuary arrival with living enemies, existing real-ice final ascent/gully recovery, shoves, fainting and five repeated retries preserving time/audio/progression/gourd.

The additional actual Play Mode smoke covers localized emergence and final approach scheduling on native frames, existing hitstop restoration, tutorial skip, fountain interaction, rejuvenation/name revelation, completion and scene restart. Spawns, movement targets and impact velocities are programmatically arranged; this is not human freehand combat/traversal testing. Screenshots are native arranged views, not gameplay recordings.

The archived fainting fixture emitted177 inactive-controller Move warnings, from its deliberate direct simulation of disabled actors at `Combat04Task04DValidation.cs:142`, consistent with the previously documented warning class. All assertions passed. The new Play Mode smoke contains no inactive-controller warnings. Older fixtures expecting two solid kills or lethal freezing are superseded rather than represented as passing.

Human testing must judge whether pressure, recovery length, launch weight, alternate routes and final escape feel right. AI retains the existing lightweight local steering/recovery; it is not a new navigation solver. A test target across an obstructed bank did not move reliably, while a reachable return along the trail reacquired, moved and attacked. No claim is made that every irregular bank is navigable. Launch heights are deliberately conservative; steep uphill terrain can shorten a flight. No ragdolls or rendered-FPS benchmark were added.

## Modified files and recovery

Existing runtime scripts: `FireGhoul.cs`, `WitheredEncounter.cs`, `WitheredPresentation.cs`. New runtime scheduler: `WitheredJourney.cs`. Scene: `Assets/Scenes/Valley01.unity`, with21 localized existing component records plus one new configuration root and its post transforms; no added renderers or colliders. Explicit editor helpers: `Terrain04B.cs`, `Terrain04BValidation.cs`, `Terrain04BPlaySmoke.cs`. Development queue and README updated.

Pre-change checkpoint: `.checkpoints/Terrain04B/before.zip`. Approved MVP `.checkpoints/Terrain01/before.zip` retained. Unrelated changes preserved; no commit/push. Stop for human playtest approval before Terrain05.

## Native views

![Lower emergence](../../Builds/Terrain04B/01-lower-emergence.png)

![Quiet gully](../../Builds/Terrain04B/02-quiet-gully.png)

![Upper lake](../../Builds/Terrain04B/03-upper-lake.png)

![Fountain approach](../../Builds/Terrain04B/04-fountain-approach.png)

![Native airborne water strike](../../Builds/Terrain04B/05-native-water-launch.png)
