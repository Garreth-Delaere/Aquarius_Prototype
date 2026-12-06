# Combat 03 — The Valley Awakens

Implemented for human playtest approval. Open **Assets/Scenes/Valley01.unity** outside Play Mode and reload it. Unity 6000.3.26f1; existing render pipeline and Input System retained. No commits or pushes. This iteration does not add enemy classes, ranged attacks, bosses, new waterbending powers or Frozone.

## Playtest sequence

1. In the cave, guide water farther away and back again. The scroll instruction must remain until both actual guiding-distance changes have been demonstrated. A clamped wheel turn at a distance bound does not count.
2. Press **H** to open/close the learned-controls reference. The quest objective stays visible. New mechanics retain prominent teaching cards; the permanent stack of control rows is gone. H is a read-only reference, not a pause/settings/inventory screen.
3. Inspect the final ascent, gourd approach and exit. The retired southwest opening has a stone backing; the current southern entrance and northern exit remain. Walk the existing cave course and leap into the lake.
4. Enjoy the ordinary lake's brighter moving surface and local water ambience. Leave the lake and move several metres beyond its edge. Daylight should turn gradually towards readable dusk. Return to the lake later: it remains a breathing space, with enemies waiting around the shore rather than pursuing you into the water. It does not heal, restore spirit vitality or permanently remove the danger.
5. Watch the first Withered rise from the soil with cracking sounds and capped dust/root particles. They cannot attack during the emergence/grace sequence. Pursuit and recurring perimeter arrivals follow. There is no timer UI, kill gate or required kill count.
6. Try **F** to shove nearby enemies, then **Left Alt + A/S/D** to sidestep or backstep. Shove can hit multiple frontal enemies, costs no water and deals no damage. Dodge moves through ordinary capsule collision, requires grounded initiation, and grants no invulnerability. The existing brief protection after taking damage is unchanged.
7. Gather from the waterfall ribbons and their pools, sculpt/freeze paths and follow the longer ascent. Waterbending remains necessary and unrestricted. The two new falls have static feeder cliffs, animated surfaces and capped decorative spray, not physical fluid simulations.
8. Die and retry. Revival preserves powers, gourd ownership and reserve quantity. The encounter clears and rearms at the lake; the repeated dusk introduction is shorter. Ordinary falls remain nonlethal. Reaching the fountain ends arrivals without requiring combat completion; the fountain narrative and Umi name reveal remain future work.

## Inspector settings

| Location | Parameter | Initial value / purpose |
| --- | --- | --- |
| Player → Waterbending Education | Depth Change Required | 0.5 m of extension **and** 0.5 m of retraction |
| Player → Mechanic Cues | Minimum Read Time / Transition Duration | Existing 0.65 / 0.4 s; success card fades instead of becoming permanent HUD |
| Player → Player Defence | Shove Reach / Half Angle | 1.9 m / 55 degrees |
| Player → Player Defence | Shove Speed / Stagger / Cooldown | 7.5 m/s / 0.65 s / 0.85 s; zero damage |
| Player → Player Defence | Dodge Distance / Duration / Cooldown | 2 m / 0.2 s / 1.2 s |
| Combat02 encounter root → Withered Encounter | Maximum Active | 9, using a fixed pool of 9; lower this to reduce pressure/cost |
| Withered Encounter | Dusk Duration / Retry Dusk Duration | 12 / 2 s |
| Withered Encounter | Emergence Duration / Grace | 2.8 / 1.2 s; retry grace 0.5 s |
| Withered Encounter | Initial Delay / Arrival Intervals | Existing 2.5 s / 6–9 s after pursuit begins |
| Combat03 root → Valley Atmosphere | Departure Margin | 4 m beyond the approximate lake footprint |
| Valley Atmosphere | Dusk Sun Intensity / Dusk Ambient | 0.55 / muted blue-grey; intentionally lifted after visual inspection |
| Valley Atmosphere | Ambient Volume | 0.2, local lake sound plus a gradual dry-wind layer |
| Water surface → Water Visual Motion | Flow / Tiling / Emission | Cosmetic movement and highlights only; no gameplay water |
| Withered → Withered Presentation | Hunched Angle | Four cosmetic presets: 10, 14, 18, 22 degrees |

The depth observer records real changes in the clamped `CurrentHoldDistance`; it does not use raw scroll counts. It resets its extrema when a new held session starts, so pickup-distance jumps are not credited. Both directional achievements persist across normal releases. For unusually narrow configured guide ranges, the requirement is capped at 80% of the available range; a completely disabled range cannot softlock the lesson. Water movement, smoothing, inertia, freezing geometry and capacities are not retuned.

F is assigned only to physical shove in the active Valley setup. Guided construction remains archived and disabled. Left Alt had no existing gameplay assignment. Dialogue/death/climb guards protect defensive input. A dodge adds no invulnerability or upward impulse, and normal sprint, jump, crouch and ledge assistance remain.

## World and encounter changes

The existing ascent is spaced farther into the valley, with two intermediate landings, two ordinary waterfall sources and a summit approximately 4 m higher and 14 m farther north. The occupied ascent footprint grows while retaining the existing valley perimeter and recognizable ascending arc. This is a layout extension, not a claim that the entire terrain dimensions doubled. Existing sources on moved rocks move with their ledges. The rim terrain is preserved; positions were corrected after the native replay exposed a buried source.

The waterfall ribbons have thin convex trigger proxies for selection. They do not block walking, dodging, enemies or liquid physics. Actual water still comes from `WaterSource` with the established quantity accounting. Returned-water checks deliberately ignore these input-only proxies, preserving the existing basin-return footprint. No VFX particle becomes usable water.

The ordinary lake uses a shared smooth, reflective material with subtle animated highlights and emission. Reflection is inexpensive environment/specular reflection, not a new real-time reflection pass. Ambient audio is generated through the existing lightweight approach and localized to the lake. Sun, sky tint, ambient lighting and fog colour blend at runtime; fog density is unchanged, and editing remains daylight. No individual enemy lights were added.

There are four cosmetic Withered silhouettes, using different arm proportions, body proportions and hunched posture. Their health, damage, movement settings and capsule remain identical. Small unlit HDR red-eye surfaces give an emissive appearance without requiring bloom or dynamic lights. They remain dried-out bark/root creatures with no persistent flames.

Encounter stages are **Awaiting Lake → Peaceful → Dusk → Emergence → Pursuit → Complete**. The first emergence prefers authored positions ahead of the player along the fountain route, with spacing and a recognition window. Recurring perimeter arrivals reuse the fixed pool and reject occupied landing capsules. Returning to the lake does not reset dusk or clear enemies. Revival resets enemies and temporary feedback, restores the peaceful start and retains the shorter retry presentation. R remains the existing full player/narrative reset.

## Confirmed local geometry findings

- The nearby architectural meshes already had closed skins after Combat02. Source inspection found deliberately skipped southwest shell sectors 36–40 left over from an older exit route. These retired openings now have a small closed backing behind the existing rocks. The current entrance sectors and the northern gourd/valley passage are preserved. No chamber or traversal sequence is redesigned.
- The ascent replay caught terrain intersecting an eastern source. The ledge/source pair was moved inward rather than carving away the valley rim.
- The fountain basin had an older non-uniformly scaled **CapsuleCollider** on its flattened cylinder. Its collision rose about 2.5 m above the visual basin. The capsule is disabled and a static mesh collider now matches the visible surface. This fixes arrival only; it does not implement the future fountain interaction.

See **Builds/Combat03/cave-audit.txt** and **summit-inspection.txt**. These are local findings, not a guarantee that every unseen seam in the entire cave is repaired. Human inspection of the requested areas remains part of approval.

## Modified files and preservation

New runtime scripts:

- **PlayerDefence.cs:** grounded collision-respecting dodge, frontal multi-target shove, cooldowns, temporary arms and camera-offset submission.
- **ValleyAtmosphere.cs:** ordinary-lake boundary, shore destination, runtime dusk and peaceful/unsettling ambience.
- **WaterVisualMotion.cs:** shared-material cosmetic UV flow and highlights.

Existing runtime scripts modified:

- **WaterbendingEducation.cs**, **MechanicCues.cs**, **EnvironmentalOnboarding.cs:** both-direction distance lesson, H reference, contextual cards and removal of the H-help conflict.
- **FirstPersonMotor.cs**, **FirstPersonHeadBob.cs:** integrate dodge displacement through the existing capsule move and submit subtle feedback to the sole camera owner. No second camera writer.
- **WitheredEncounter.cs**, **FireGhoul.cs**, **WitheredPresentation.cs:** staged pressure, soil emergence, lake avoidance, cosmetic posture and eye tint exclusion, and receiving a non-damaging shove.
- **CombatSurvival.cs:** retain abbreviated introduction state for combat revival.
- **WaterGameFeel.cs:** capped soil/root feedback and defensive sounds; approved melt/freezing feedback remains.
- **WaterSource.cs:** optional waterfall picking proxy; ordinary surface selection and resource rules remain.

Scene authored: **Valley01.unity** only. New assets: **Assets/Prototype/Combat03/**. Editor tools: **Combat03Builder.cs**, **Combat03Validation.cs**, **Combat03AscentReplay.cs**. PillarCourse remains unchanged. WaterStream, frozen geometry/lifecycle, gourd accounting, input-action assets and the approved rescue/introduction/power-transfer scripts are preserved. Umi's name remains hidden in runtime UI/dialogue.

Checkpoint: **.checkpoints/Combat03/before.zip**. Delivery audit: **Builds/Combat03/preservation-audit.json**. Existing unrelated changes are preserved; no commits or pushes.

## Validation and evidence

**Builds/Combat03/validation.txt** records focused scripted checks: actual extension/retraction from either guide bound; menu toggling and learned defensive controls; two-enemy shove and cooldown; approximately 2 m left/right/back dodges; blocking by walls and real frozen ice; no aerial dodge or dodge immunity; staged encounter timing, emergence safety, bounded arrivals and repeat revival; cosmetic-stat equality; red-eye material/no-light checks; waterfall picking/drawing; cave/exit collision; existing narrative skips, safe lake landings, movement, gourd and ice lifecycle checks.

The expanded ascent replay uses real movement, jump, guide-depth/mouse input, ordinary source drawing and progressive freezing. It does not arrange droplets, instantiate ice directly or reposition the player between obstacles. It reaches the fitted summit basin and conserves **five ordinary 160-unit draws (800 units)**. It is a scripted feasibility replay: it does not establish human freehand usability, concurrent combat difficulty or full timed-melting performance over a human-paced journey. The older hardcoded valley route and immediate-arrival assertions are superseded by the deliberate layout/encounter changes, not reported as unrelated regressions.

Recording: **Builds/Combat03/valley-awakens-scripted.mp4**. Scripted first-person walking demonstrates the cliff leap/lake arrival, dusk, emergence, native enemy pursuit, a connected shove and a grounded dodge. No arranged water or ice is used in that recording. Audio is an event/generated-ambience mix, not microphone capture or an exact spatial DSP recording. Camera-rendered evidence uses state annotations; it does not claim to record every IMGUI controls-menu element.

## Performance and remaining limits

The enemy pool is fixed at nine, with capped remains and shared cosmetic assets. Red eyes add no lights. Waterfall spray is capped at 24 particles per new fall; soil feedback reuses the bounded impact pool. Water surfaces animate property blocks, not meshes or physical droplets. Lighting uses the existing directional light and ambient settings, with no added reflection render pass or navigation package.

This is not a measured FPS guarantee. Profile on the target machine; recording readbacks/JPEG encoding are unsuitable for benchmarking. Local enemy steering can still struggle with complicated concave rocks and creative ice formations. Sanctuary uses an approximate expanded footprint for departure/shore spacing and actual water picking for the inner water region. The Withered and arms remain inexpensive placeholders; visual water is stylized, not a fluid-rendering overhaul. Camera comfort, encounter pressure, card timing, dusk visibility and freehand traversal require human approval.

Stop here. Enemy classes/size-stat variants, ranged attacks, bosses, new water powers, regional restoration and the Spirit Fountain resolution are not implemented.

Final delivered-scene verification: **75 focused checks and route steps passed**, alongside the invoked narrative, movement, cave, gourd and lifecycle regressions. Compiler errors/warnings: 0. Scene/runtime copies matched the isolated verification project; 9 new mesh/material/texture references resolved. The preserved water, ice, storage and narrative sources were compared directly with the pre-iteration checkpoint.
