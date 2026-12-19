# Combat 06A — personality, impact readability and water physicality

Implemented for human playtesting. Combat 06B has not begun. Terrain04D is recorded as human-playtested; no terrain restructuring was performed.

## Confirmed findings and changes

**Elevated Withered.** The previous controller stopped at edges when its five-metre ground probe found no support. The failure reproduced on a six-metre shelf: after12 seconds the enemy remained above the player. On the authored western shoulder it also stalled partway down, with repeated recovery attempts.

A small `WitheredLocomotion` component now proposes supported downward routes. It checks bounds, sanctuary exclusions, landing clearance and the capsule trajectory before reusing the existing cliff-fall, collapse and recovery presentation. It rejects walls, unsupported destinations, excessive drops and already-airborne starts. A live descent preserves health, strike history and encounter ownership; it does not call the spawn reset. The wounded test enemy retained73 health and resumed pursuit below; the authored shoulder enemy reached the player without recovery retries.

**Movement personality.** Standard actors gain modest individual speed variation, uneven acceleration/deceleration, slight lateral steering, stumbling and a short telegraphed movement lunge. Stride timing follows actual movement speed. Lunges add movement, not an instant attack or expanded attack range. Existing melee anticipation/recovery, offscreen60% balancing, shoves, knockback and local navigation recovery remain. Both personality and assisted descent have Inspector toggles.

**Impact categories.** A single shared `WaterImpactTuning` asset drives enemy classification and anticipatory water visuals. Weak strikes use a pale flash/light wooden contact; solid strikes use warm gold and a stronger wooden impact; powerful strikes use violet, heavier fracture and the established airborne launch. Tier particles use the existing bounded impact pool. Colours were reviewed in native nighttime renders and brightened locally; original bark materials and red eyes remain.

The approved damage curve remains14/27/37 at the existing speed points, with100 standard health: four solid6m/s strikes or three powerful10m/s strikes. Sustained overlap remains one strike; progressive freezing remains tactical and damage-free.

**Water weight.** The leading cluster is visually consolidated into one rounded particle, with nearby leading details reduced to compensate for its volume. Momentum increases its directional deformation. The trailing shape, current compression response and manipulation physics remain. Small cosmetic droplets/spray accompany movement and sharp turns. These effects do not change positions used for combat/freezing, water quantity, collision radius or construction capacity. No metaball renderer was reactivated.

**Sound.** The old pooled voices inherited movement from their parent after playback began. Voices now live in a world-space pool; creature vocalizations follow the actual emitting enemy, while fixed impacts remain at their world positions. Mono spatial sources have clearer distance attenuation. Broadband vocal hiss was replaced by voiced harmonics, filtered breath and resonant creaks; impacts combine short wooden transients and existing low-end layers. Attack cries take priority over ambient moans. The eight-voice cap and sanctuary/fainting gain controls remain.

**Fatal fragmentation.** Five recognizable body pieces and eight splinters travel farther with more varied directional arcs/spins. Flight range4→6m, arc1.1→1.7m, duration0.9→1.05s. Four flying corpses and24 settled corpses remain the limits. Settled remains retain at most two material draws, without ragdoll bodies or debris colliders.

## Tuning in Unity

Change serialized Inspector values, rather than script defaults.

| Select | Useful settings |
| --- | --- |
| `Assets/Prototype/Combat06A/Water impact tuning.asset` | Minimum damage speed2.2, solid threshold6, powerful/launch threshold8.5, maximum-damage point10m/s; flash colours and0.16s duration. This asset is shared by all active standards and the water renderer. Legacy per-enemy threshold fields remain serialized fallbacks for banked scenes. |
| A standard Withered → **Withered Locomotion** | `Expressive Movement`, pursuit multiplier1.16, speed variation0.16, lateral angle5°, acceleration8, deceleration11; lunge anticipation0.32s, duration0.36s, recovery0.35s, interval6.5s, multiplier1.8. Multi-select standard actors to change common values consistently; seeds provide individual variation. |
| Same component → **Validated downward escapes** | `Allow Descent`, maximum drop14m, forward search5.5m, probe interval0.45s, candidates per probe4. At most two candidate arcs are checked per probe, using reusable buffers. |
| Water object → **Water Droplet Renderer** | `Show Leading Mass`, leading-detail scale0.72, leading stretch0.24; `Show Secondary Droplets`, rate24/s, capacity64. Both visual experiments can be disabled. |
| Player → **Withered Soundscape** | Volume, low-impact blend/bass, near distance1.5m, far distance42m, ambient gate0.65s. Existing Withered Presentation controls vocal level/pitch. Pool-size changes apply on initialization/restart. |
| Player → **Withered Remains** | Fragment range, arc, flight duration, eight splinters and lateral scatter1.2. Existing corpse/flying caps remain. Pool layout changes apply to newly initialized slots/restart. |
| Player → **Water Game Feel** | Existing impact volume/camera/time comfort controls and new scored-splash gate0.05s; no extra full-screen flash. |

Base standard pursuit remains2.3m/s; the personality multiplier raises the nominal target to approximately2.67m/s before variation and lunges. The arranged15-second command sample averaged2.46m/s including anticipation/recovery.

## Validation and performance

- **65 focused Unity-native checks pass**: the real and arranged descents, wounded health preservation, wall/void rejection, landing recovery, telegraphing, movement variation, offscreen/attack timing preservation, shared feedback tiers, three/four-hit durability at30/60/144Hz, sustained-contact protection, tactical freezing/melting, unchanged physical water, cosmetic limits, world-positioned audio, fragmentation and chapter conclusion.
- Native recovery diagnostics retain aggro on high-ground waiting, reacquire when the player returns, and escape an open-backed corner. The return and corner samples moved approximately3.17m and3.51m respectively.
- **17 actual Play Mode checks pass**, covering tutorial skip, local emergence, standard-only final pressure, the fountain interaction/rejuvenation, Umi revelation, completion and scene restart. Inputs and positions are supplied programmatically.
- Native editor CPU sample:300 group-combat ticks with13 active actors took approximately39.4ms total (0.13ms/tick), including movement, presentation, scheduling and audio updates. This excludes rendering and is **not a rendered FPS benchmark**.
- No additional physical water, water collision queries, ground triangles or lights. Rounded head adds one rendered particle; secondary spray is capped64 using an eight-triangle mesh. Existing impact particles256, wood/dust pools, voices8, live cap16, flying corpses4 and settled corpses24 remain bounded.

Human combat responsiveness, perceived mass, audio quality and target-machine FPS still require playtesting. The movement lunge and visual water changes are experimental and toggleable.

## Evidence

[Scripted shoulder-descent clip](../../Builds/Combat06A/scripted-shoulder-descent.gif) — silent native simulation with an arranged observer camera, not human freehand gameplay.

![Rounded leading cluster, arranged water shape](../../Builds/Combat06A/leading-water-mass.png)

Nighttime feedback: [weak](../../Builds/Combat06A/impact-Weak-night.png), [solid](../../Builds/Combat06A/impact-Solid-night.png), [powerful](../../Builds/Combat06A/impact-Powerful-night.png).

Generated mono samples: [moan](../../Builds/Combat06A/Moan.wav), [light contact](../../Builds/Combat06A/Twig.wav), [fracture](../../Builds/Combat06A/Fracture.wav), [fatal fracture](../../Builds/Combat06A/Lethal.wav). Actual playback adds spatial attenuation, individual pitch and mix limits.

## Code and remaining limitations

Modified runtime scripts: `FireGhoul`, `WitheredPresentation`, `WitheredSoundscape`, `WitheredRemains`, `WaterGameFeel`, `WaterStream`, `WaterDropletRenderer`. Added `WitheredLocomotion` for movement/descent and `WaterImpactTuning` for shared configuration. `WaterStream` changes are read-only presentation queries. Editor-only authoring, validation, evidence and Play Mode helpers are `Combat06A*.cs`.

Existing movement/collision, fall/recovery, strike aggregation, impact pools, articulated pieces, spatial voice pool and corpse baking are reused. The historical spawn-fall method was factored just enough to separate spawning from a wounded creature's live descent; no parallel combat framework was introduced.

Significant debt retained for later work: the historical `FireGhoul` name and large legacy component; editor regression helpers coupled to older balancing assumptions; one-time procedural audio generation and placeholder vocal performances; cosmetic fragment arcs do not simulate wall bounces; descent uses a validated planned arc rather than general pathfinding, so unusual overhangs or dynamically built ice still need human stress testing. Banked variants/experiments remain inactive. No broad cleanup was attempted.

Banked environmental feedback: clarify first-to-second-pond routing; preserve the impressive valley reveal; introduce small memorable compositions and points of interest inside the valley; use those compositions for local identity and natural navigation. Dynamic water-motion audio remains banked.

Pre-change checkpoint: `.checkpoints/Combat06A/before.zip`. The recoverable MVP and unrelated assets/settings are preserved. No commit/push. Await human approval before Combat06B.
