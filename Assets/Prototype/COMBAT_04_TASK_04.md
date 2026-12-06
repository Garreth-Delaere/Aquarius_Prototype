# Combat 04 Task 04 — Melee enemy diversity

Task03 is human-approved. Task04 is implemented in Valley01 and awaiting human playtest approval. No ranged enemies, new abilities, extra enemy pool, lights or ragdolls. No commit/push.

## Playtest corrections

Player Defence's serialized dodge cooldown is **0.88 seconds**, down from **1.2** (26.7%). Directional routing, grounded/collision restrictions, dodge distance/duration, ordinary sprint jump and shove timing remain approved Task03 behaviour.

The rock-shove lesson uses the established prominent onboarding card with **1.2× card dimensions**, desired key font **42** instead of 30, and correspondingly larger instruction text. Only this lesson is enlarged. The successful action still moves the card into H; it does not explicitly teach enemy shoving.

## Initial balance

| Parameter | Small | Standard | Large |
| --- | ---: | ---: | ---: |
| Pool slots | 4 | 6 | 2 |
| Health | 45 | 100 | 160 |
| Pursuit speed, m/s | 3.05 | 2.3 | 1.55 |
| Liquid / shove knockback multiplier | 1.4 | 1 | 0.55 |
| Attack anticipation, s | 0.4 | 0.65 | 1.05 |
| Attack recovery, s | 0.85 | 1.15 | 1.65 |
| Attack damage | 15 | 25 | 35 |
| Attack reach, m | 1.55 | 1.85 | 2.2 |
| Advancing-freeze damage | 45 | 100 | 160 |
| Sound pitch multiplier | 1.16 | 1 | 0.72 |

Liquid still deals 5–15 aggregate damage per contact interval, never per droplet, without spending water. A small Withered takes three full-strength liquid damage ticks versus seven for a standard. The large's greater health encourages freezing rather than repetitive liquid damage: **one well-placed advancing freeze remains lethal to every identity**. Already-frozen ice remains a physical obstacle, not a passive damage source. Shove remains damage-free and can displace all three types.

Existing low-poly articulated meshes, original brown bark/hollow-detail materials and glowing red eyes are reused. Small bodies are roughly 72% scale. Large bodies are wider as well as taller (model multipliers 1.6× width / 1.3× height / 1.35× depth, plus a broader torso). Their colliders and health-bar elevations are fitted separately. Large movement has a slower stride and distance-triggered low-pitched heavy footsteps. Damage, cliff impact, cries, lethal fracture and corpse rattle use the existing shared audio bank with per-actor pitch/weight. Corpses inherit anatomy size and proportionate resting spread, retaining substantial large remains.

## Mixed encounters and limits

The twelve existing pool actors are interleaved by identity. Round-robin reuse avoids repeatedly selecting the first quickly defeated small actor and starving other variants. Original peaceful arrival, ground emergence, cliff drop/impact/scramble, attack recovery and 60% distant offscreen pursuit remain. Arrival clearance now uses the selected actor's capsule dimensions so a large body is not admitted into a standard-sized opening.

Limits remain **12 live actors**, **24 corpse slots**, **eight shared audio voices**, **128 dust particles / 48 chips**. Settled remains retain at most two material draws per corpse. No new material, mesh or texture assets were required; proportions reuse original meshes. This verifies bounded work, not a representative standalone FPS measurement.

## Inspector settings

- **Player > Player Defence > Dodge Cooldown**: 0.88. Existing distance 2m, duration 0.2s, shove contact 0.075s and shove cooldown 0.85s are unchanged.
- **Player > Mechanic Cues > Shove Key Font Size / Shove Card Scale**: 42 / 1.2. General lesson font and H reference settings are unchanged.
- Search Hierarchy for **Withered … - Small / Standard / Large**. On **Fire Ghoul**, tune Melee Variant (identity label), Health, Speed, Knockback Multiplier, Remains Spread, Attack Anticipation/Recovery/Damage/Range, Stopping Distance and Freezing Damage. The label does not overwrite your tuning values at runtime. To keep decisive freezing after changing health, tune Freezing Damage deliberately alongside it.
- On the same actor's **Withered Presentation**, tune Sound Pitch, Impact Weight, Stride Rate, Footstep Volume and Footstep Distance. Large defaults: pitch 0.72, weight 1.2, stride 0.72, footstep volume 0.5, spacing 1.15m. Other actors have footstep volume zero, preserving their earlier presentation.
- Actor **Character Controller**, model Transform and health-bar Transform control physical size, silhouette and bar elevation. Small capsule height/radius: 1.45/0.24m; large: 2.7/0.48m. Avoid scaling the actor root: contact calculations assume the existing unit root scale.
- Existing **Withered Encounter** holds Population and Maximum Active (12), offscreen tuning, arrival spacing and timings. To rebalance the mix, edit the existing slots' parameters/proportions before Play; there is no separate spawn-weight framework. The editor authoring utility records this initial mix once and must not be reapplied to an already authored scene.

## Validation and known limits

[Task04 checks](../../Builds/Combat04Task04/validation.txt) cover reduced cooldown with native dodge movement, card dimensions at three resolutions, silhouettes/colliders/bar heights, configured attack timing/damage/recovery, actual liquid response, timed physical shove against all identities, decisive progressive freezing and exact melt accounting, rotating mixed arrivals, weighted spatial feedback/large footsteps, mixed corpse size and pool/draw limits.

[Task03 regression](../../Builds/Combat04Task04/task03-regression.txt) covers environmental shove/reset/tutorial skip, the 30/60/144Hz dodge matrix, ordinary jumping, offscreen pursuit/close attacks, six cliff routes, ground emergence, health feedback, corpse permanence, audio limits, twelve simultaneous enemies, native aimed RMB water gathering and dodge/sprint escape under pressure. The approved native freeform cave ascent also passes. Inputs and initial poses are arranged; this is not physical keyboard or human freehand playtesting.

[Day comparison](../../Builds/Combat04Task04/mixed-day.png) · [Night comparison](../../Builds/Combat04Task04/mixed-night.png) · [Preservation audit](../../Builds/Combat04Task04/preservation-audit.json). Comparison images show small / standard / large from left to right with the same camera and approved lighting.

Existing baseline: the standard actor's 1.8m collision capsule is shorter than its roughly 2.15m visual silhouette. It remains unchanged; small and large receive their own fitted capsule settings. Collision represents the body rather than every extending branch. Authored cliff trajectories and decorative corpse recovery retain Task03's limitations. Synthesized audio, actual crowd difficulty and readability across untested valley viewpoints need human approval.

## Human playtest

Reload Valley01 after compilation, outside Play. Check the larger F card at the loose rock, then dodge repeatedly after the defence unlock. Enter the night encounter (or hold Enter for one second to skip onboarding first). Compare each silhouette, attack tell, recoil and defeat rhythm; test both water gestures and freezing, including heavy enemies. Try shoving a large enemy away, gather water in mixed pressure, escape onto freeform ice and inspect the larger remains. Verify damage bars, haunted/wooden sound identity and performance in prolonged combat.

## Modified files

Valley01: existing actor names, variant stats/proportions/capsules/health-bar heights, dodge cooldown and shove card settings; one inert editor-delivery marker. Runtime: PlayerDefence, MechanicCues, FireGhoul, WitheredEncounter, WitheredPresentation, WitheredSoundscape and WitheredRemains. Editor: new Combat04Task04 authoring, validation and evidence utilities. README and the existing queue record Task03 approval and this delivery. Original materials/meshes, all water/ice/gourd scripts, FirstPersonMotor, tutorial skip implementation and PillarCourse are preserved. Local rollback reference: `.checkpoints/Combat04Task04/before.zip`.

Stop and await human playtest approval. Ranged enemies remain pending.
