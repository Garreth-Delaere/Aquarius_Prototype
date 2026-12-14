# Spirit Fountain 01 — Complete rejuvenation and Chapter I

Implemented following human approval of Combat04D. Awaiting human playtest approval of the complete chapter. No terrain forming, next chapter, new waterbending abilities, enemy types, wildlife, regional restoration, commit or push.

## What changed

**Valley01:** the existing summit basin, luminous water, distant crown, waterfall, wide landing, final terrace and water sources remain in place. A weathered arch made from fifteen reused rock meshes and five low threshold stones develops the sacred silhouette. One shadowless local light supports the basin. Original mesh/material assets were reused, not edited. The new scene root is **Spirit Fountain 01 - sacred refuge and chapter conclusion**.

The existing **Final approach spring** at (33, 16.46, 44) supports the ascent to the existing summit at approximately (35.97, 20.85, 34.71). No extra traversal instructions or automatic paths were introduced. Existing freeform water sculpting, progressive freezing, melting, gourd and movement remain the means of ascent. Archived guided construction stays disabled; F remains the approved shove control.

**Sanctuary:** an elevated six-metre radius protects the immediate fountain. Withered attacks and direct combat damage are blocked there. A swept horizontal boundary constrains both pursuit movement and knockback, without continuous collision queries; an enemy incorrectly placed inside is moved out to its boundary. Below-summit combat and the lake sanctuary remain unchanged. Arrival ends the existing pursuit encounter. Existing pursuit voices and hostile wind fade down as local fountain ripples/harmony become prominent. No global nighttime lighting change or terrain restoration occurs.

**Arrival and intentional rescue:** the spirit visibly approaches the player's side of the basin, faces them and waits after a short relieved reaction. This local waiting behaviour avoids the ordinary companion leash keeping it outside pickup reach. Outside this chapter arrival, companion behaviour is unchanged.

Use the existing **E** interaction twice: pick up the spirit, then place it into the water from beside the basin. Existing carry animation, body-height reach, view/obstruction checks and E press-until-release priority are reused. The same press cannot pick up, place and refill storage. No new inventory or interaction framework was added.

**Rejuvenation:** a 0.7-second placement leads into a 4.8-second stronger echo of partial rejuvenation/power sharing. Twelve reused motes gather, a bounded cosmetic water spiral rises, the spirit brightens and opens its eyes, an outward light ring releases, and it emerges with a more energetic hover. The established harmonic buildup/acquisition sounds are reused; a soft local ripple/harmony loop supplies the fountain ambience. No cosmetic particle adds usable water.

**Conclusion:** four concise Space-advanced gratitude lines culminate in “I'm Umi.” The speaker becomes Umi on that line and remains Umi afterwards. Before the revelation it remains Water Spirit; the protagonist has no concluding spoken lines. A four-second freely controllable lookout pause precedes the two final lines about others needing help. A restrained black fade leads to **AQUARIUS / Chapter I — Complete**. **Enter or the restart button** reloads Valley01 into a fresh chapter. Space advances dialogue; holding Space for one second skips the current concluding exchange while preserving progression. Enter remains the approved full cavern skip before leaving onboarding, and never skips the chapter ending.

## Tuning in the Inspector

Select **Spirit Fountain 01 - sacred refuge and chapter conclusion > Spirit Fountain Chapter**:

| Setting | Initial value |
| --- | ---: |
| Sanctuary Radius | 6m |
| Sanctuary Below / Above water contact | 2m / 8m |
| Arrival Radius | 5m |
| Arrival Rest Duration | 1.6s |
| Sound Transition Time | 2s |
| Pursuit Sound Gain in sanctuary | 0.04 |
| Water Volume | 0.2 |
| Pickup Reach | 3m |
| Placement Reach | 2.8m, plus existing capsule radius/vertical tolerance |
| Placement Duration | 0.7s |
| Restored Rest Duration | 4s of free movement/look |
| Completion Fade Duration | 1.5s |

Child **Complete rejuvenation - reused spirit power effect > Spirit Power Sharing** controls the 4.8-second effect, gathering radius, particles, light and harmonic volumes. **Magical water contact - shared raised-pool placement** sets the placement point. Optional Water Ambience overrides the generated placeholder loop. Do not edit the original cavern power-sharing instance when tuning this ending. Changes to component defaults do not override existing serialized scene settings.

## Validation and evidence

[Focused results](../../Builds/SpiritFountain01/validation.txt) pass: final spring availability; one real 160-unit draw; single-click progressive freezing; native CharacterController walking/jumping over arranged freeform ice to the summit; distant silhouette sightline; 30-direction swept sanctuary intrusion checks; enemy attack/damage exclusion; gradual audio mixing; beside-pool E placement and wall rejection; single rejuvenation; correct anonymous/name sequence; quiet pause; farewell/fade; resource preservation and reset. Ending state checks pass at 30/60/144Hz. The full Combat04D/04C/04B/04A and prior regression chain also passes, including cavern traversal, approved combat balancing and repeated cavern-top fainting retries.

[Final ascent](../../Builds/SpiritFountain01/final-ascent.txt) uses one real spring draw and an arranged shape, followed by native walking/two jumps through waypoints. It demonstrates feasibility rather than freehand sculpting ease; the first approach needed a jump to clear the final lip. The existing route and movement parameters were preserved. Human usability of alternative paths still needs playtesting.

[Unity Play Mode report](../../Builds/SpiritFountain01/playmode-smoke.txt) and [frame trace](../../Builds/SpiritFountain01/playmode-trace.csv) verify real-frame carrying/placement, complete recovery, Umi revelation, unlocked lookout, completion, actual scene reload and a working tutorial skip after restart. Inputs and initial positioning were supplied through gameplay entry methods; focus was supplied because the hidden batch Game view is unfocused. This is not physical keyboard testing, a human start-to-finish run or a freehand gameplay recording.

Pictures: [daytime architecture](../../Builds/SpiritFountain01/fountain-day.png), [night sanctuary](../../Builds/SpiritFountain01/fountain-night.png), [valley silhouette](../../Builds/SpiritFountain01/valley-silhouette.png), [native rejuvenation](../../Builds/SpiritFountain01/native-rejuvenation.png). Static architecture captures use arranged cameras; the native rejuvenation capture predates a small arch-overlap correction and shows the previous stone spacing.

## Changes, performance and limitations

New runtime script: **SpiritFountainChapter**. Local integration edits: **CavernRescueOnboarding** (shared reach/carry/E and locks), **WitheredEncounter / FireGhoul / CombatSurvival** (sanctuary), **WitheredSoundscape / ValleyAtmosphere** (reversible audio gain), **WaterbendingTraversal** (prevent stale destination hints), **FirstPersonLook** (release cursor reliably for the completion button). Three editor authoring/validation tools, README/queue and this report document the work. Existing water/ice/resource simulations, enemy stats, population limits, knockdown behaviour and movement tuning were not changed.

[Performance inventory](../../Builds/SpiritFountain01/performance.txt): 32 authored mesh renderers including inactive motes, **1,488 triangles**, 20 static colliders, one persistent shadowless local light. Rejuvenation adds a transient shadowless light/48-particle pool; the separate spiral is capped at 64. No new mesh/material/texture assets, fluid solver, ragdolls or population increase. This is a bounded implementation, not a measured FPS benchmark. Sounds remain synthesized placeholders and the architecture is a simple blockout using existing rock geometry.

[Preservation audit](../../Builds/SpiritFountain01/preservation-audit.json): only the existing narrative reference, encounter reference and scene-root list changed; all other 2,794 original scene records and PillarCourse are preserved. Rollback checkpoint: `.checkpoints/SpiritFountain01/before.zip`.

Human test: reopen Valley01 outside Play after compilation. Try the entire chapter and a tutorial-skipped run. Gather water on the final terrace, sculpt/freeze your own ascent, arrive from different sides, use E to carry/place, and finish the dialogue. Test both Space progression and dialogue skipping, lookout time, mouse/Enter restart, and a combat defeat/retry before arrival. Evaluate sacred-destination readability, nighttime comfort, effect/audio cohesion and whether the ending feels earned. Terrain forming remains blocked until human approval.
