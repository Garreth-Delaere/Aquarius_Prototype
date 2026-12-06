# Combat 04 Task 03 — Combat feel, pursuit and Withered identity

Implemented in Valley01; awaiting human playtest approval. Task02 is approved. Task04 has not started. No commit or push.

## Changes

- The existing nine-enemy pool is now twelve, with two arrivals per batch. Six authored perimeter routes allow desperate cliff falls, violent impacts and a 0.95-second collapse/scramble before pursuit. Initial nightfall ground emergence is unchanged. Nearby landing alternatives prevent crowds permanently blocking arrival points; descending enemies check for terrain/ice contact.
- Offscreen pursuit smoothly approaches 60%. Within 3.5m, and during attack anticipation/recovery, enemies retain normal pressure. Looking away does not suppress attacks. This uses camera viewport tests, not expensive occlusion queries: an occluded enemy inside the viewport still counts as onscreen.
- F starts arm extension immediately, applies shove contact after 0.075 seconds and retracts over 0.27 seconds. The existing 0.85-second cooldown, reach, knockback and damage-free shove remain. A frontal contact batch synchronizes recoil and feedback.
- An ochre rock blocks the descending portal on the way to the injured spirit. The existing contextual card teaches F before powers. One shove sends it out and into a side pocket with inertia, scrape/thud sounds and bounded dust/chips. It follows an authored kinematic track rather than unrestricted rolling physics, preventing lost props and blocked routes. Reset restores it; full tutorial skip clears it. No explicit enemy-shove instruction remains.
- After the existing defence unlock, Shift+A/D/S+Space performs grounded sidestep/backstep. Forward wins diagonals: W+A/D remains an ordinary sprint jump; S+A/D is a normalized diagonal backstep. A cooling-down dodge press cannot also jump. Before the unlock, ordinary jumping remains available. H and contextual controls use the new chord; Alt is removed.
- Ten procedural sound families supply varied moans, breathing, cries, twig/branch fractures, freezing strain, lethal splintering, corpse rattles and stone movement. Thirty prewarmed clips share eight spatial voices with distance attenuation, priority, pitch variation and an ambient overlap gate. These are synthesized prototype sounds, not recorded voice performances; human listening is necessary.
- Up to 24 recognizable corpses retain torso, limbs, hollow face detail and scattered wood, with extinguished eyes. Their brief varied collapse settles into static geometry combined by material into at most two draws per corpse. No corpse colliders, ragdolls or continuous physics. The oldest slot is replaced at the limit. Combat retry preserves remains; a full reset clears them. Expired supporting ice causes a single ground reprojection.
- Health bars use a dark depleted background, green responsive remaining health, a short white flash and delayed amber damage trail. Compact world positioning, viewport/range gating and brief lethal feedback limit clutter. No damage numbers.

Original Combat02 bark/hollow assets and Combat03 glowing red-eye materials remain byte-identical. Approved night lighting/crystals, water mechanics, gourd quantities, tutorial skip implementation and PillarCourse are unchanged.

## Inspector tuning

| Select / component | Initial values |
| --- | --- |
| Existing encounter root / Withered Encounter | Maximum Active **12**, pool **12**; Arrivals Per Batch **2**; intervals **6–9s**; Offscreen Speed Multiplier **0.6**; Pursuit Speed Responsiveness **3**; Close Threat Distance **3.5m**; Entry Duration **2.4s** |
| Player / Player Defence | Shove Contact Time **0.075s**, Retraction **0.27s**, unchanged cooldown **0.85s**; dodge **2m / 0.2s**, cooldown **1.2s** |
| Combat04 Task03 - physical onboarding and encounter feedback / child rock / Shoveable Rock | Mass **85**, Shove Impulse **60**, Drag **1.4**, Maximum Speed **4.5**, Clear Distance **3.3m**; authored world-space Track points |
| Each pooled enemy / Fire Ghoul | Landing Recovery Duration **0.95s**; existing attack anticipation/recovery **0.65 / 1.15s** |
| Each enemy / Withered Presentation | Health Bar Range **14m**; Trail Delay **0.32s**, Drain **1.5**, Responsiveness **22**; existing Voice Volume multiplier |
| New Task03 root / Withered Soundscape | **8** shared voices, volume **0.55**, range **36m**; three variants per sound family |
| New Task03 root / Withered Remains | Maximum Corpses **24**, Collapse Duration **0.65s** |

The live pool bounds Maximum Active even if its Inspector limit is increased above twelve. Change corpse/audio pool sizes before entering Play; these pools initialize once. Authoring/validation tools are in Prototype/Editor; do not rerun Apply on an already authored scene.

## Validation and limits

[Focused results](../../Builds/Combat04Task03/validation.txt) cover native controller collision and arranged gameplay entry methods: blocked/cleared rock, pre-power instruction, reset/full skip, delayed shove, 30/60/144Hz dodge matrix, cooldown/wall/dialogue protection, normal jump, onscreen/offscreen pursuit and close attacks, six cliff routes/recovery, initial emergence, real progressive freezing damage, health trails, 24 combined static corpses, spatial sound variation/overlap, twelve concurrent enemies, native aimed RMB water gathering and dodge/sprint escape under simulated group pressure. Approved freeform cave ascent also passes. These are scripted tests, not physical-key or human usability validation.

[Preservation audit](../../Builds/Combat04Task03/preservation-audit.json). [Rock before](../../Builds/Combat04Task03/rock-before.png), [cleared](../../Builds/Combat04Task03/rock-cleared.png), [night health feedback](../../Builds/Combat04Task03/night-health-feedback.png), [settled remains](../../Builds/Combat04Task03/settled-remains.png) are arranged camera captures, not gameplay footage. Structural limits were verified; no representative standalone FPS benchmark was performed.

Older Combat03 defence tests assume immediate shove, Alt and nine enemies; those expectations are superseded by this task, not new regressions. The old introduction-only Enter test likewise does not describe the already approved full skip. Current task tests exercise the functioning full skip without changing its code.

Cliff travel uses authored trajectories rather than a general ragdoll/navigation solution; terrain and ice underneath are detected, but unusual player-created vertical walls across a flight arc need playtesting. Corpse ground reprojection is decorative, not a physical fall. Audio identity, crowd difficulty, rock readability and contact timing remain subjective approval points.

## Human playtest

Reload Valley01 after compilation, outside Play mode. Follow the cries: confirm the ochre rock reads as movable, F clears it and movement continues. Try R there, then hold Enter for one second from the opening to bypass everything. At night, compare front/rear pursuit, shove at close contact, all Shift+Space directions, ordinary jumps, ice traversal, water gathering and escape. Listen for branch damage/freezing/death/landing sounds, watch delayed health loss and inspect corpses after repeated kills and a combat retry. Confirm the original brown/red-eyed identity. Stop for approval before Task04.

## Modified files

Runtime: PlayerDefence, FirstPersonMotor, MechanicCues, FireGhoul, WitheredEncounter, WitheredPresentation. New: ShoveableRock, WitheredSoundscape, WitheredRemains. Valley01 adds the rock, shared presentation systems, three pool actors/routes and health trails; new assets live in Prototype/Combat04Task03. Editor: Combat04Task03 authoring, validation and evidence. README and the existing queue record this delivery. Local rollback reference: `.checkpoints/Combat04Task03/before.zip`.
