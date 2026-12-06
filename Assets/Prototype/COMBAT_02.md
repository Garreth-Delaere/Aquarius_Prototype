# Combat 02 — The Withered & Survival

Implemented for human playtest approval. Reload **Assets/Scenes/Valley01.unity** outside Play Mode. No commit or push; no next iteration started. Uses Unity 6000.3.26f1 and the existing input/render setup.

## What changed

The existing enemy controller now represents the Withered: emaciated bark/root bodies, hunched ribcages, long irregular limbs, hollow eyes, small root branches and articulated procedural motion. The original fire capsules and flame emitters are disabled, and the active enemy references no flame system. Shared mesh assets and simple joint transforms replace the capsule appearance without adding Animator rigs or lights. Dry breathing/creaking, anticipated swipes, water recoil, icy/wooden fragments and brittle defeat audio replace the fire identity.

Liquid contact retains Combat 01's actual-velocity knockback and now adds aggregated damage: stationary water does none, weak moving contact starts at 5 HP, and strong contact reaches 15 HP. The per-enemy damage interval prevents per-droplet stacking and continuous per-frame damage. No contact water is spent. Progressive freezing deals 100 HP when its accepted front reaches an enemy; one formation can defeat several regular enemies. Completed ice still has collision and no passive damage.

Enemy vitality bars appear on engagement or damage, follow the camera, show the actual HP fraction, and disappear on defeat. A compact top-right player vitality indicator communicates combat HP. This is separate from the banked fall-damage component: ordinary falls remain nonlethal.

A fixed six-enemy pool uses three authored perimeter entry arcs. Enemies emerge behind small reused rock ridges, climb to the crest and drop inside. Arrivals build gradually after the first lake landing, recur while there is capacity, and stop on combat death or within 3 m of the existing fountain destination. Reaching the fountain requires no kills and does not play the future rejuvenation/name-reveal scene.

Enemies have one close-range strike: anticipation, a range/line-of-sight check at impact, and recovery. Solid geometry and ice can block damage. Light local steering helps them go around obstructions. Distant out-of-view stalled enemies can be retired and reused; enemies falling outside the configured playable bounds are also retired. This is not a full pathfinding system.

After four successful unprotected regular hits, combat death briefly displays the spirit's revival message. The player returns to the elevated cave mouth overlooking the lake, with full HP. Powers, gourd ownership, reserve quantity and narrative progress remain. The encounter clears and rearms for another lake landing. Revival does not invoke the full R reset or replay the cave. Existing liquid/ice is retained and continues its normal lifecycle; held water is released, not cloned or refunded. Reserve water is not topped up. R still performs the existing full player/narrative reset.

## Local wall repair

The screenshot concerns the spire-exit area. Aperture clipping had left exposed, uncapped surfaces in the surrounding cave meshes. The repair adds bounded backs and side caps to affected faces around the existing exit, sharing the same mesh for rendering and collision. Front positions, original material groups, original UVs and outside normals are preserved. In particular, the valley terrain retains separate grass and rock submeshes. No chamber or route redesign is introduced.

The repair report is **Builds/Combat02/wall-repair.txt**. Validation samples front/back collision, full-capsule clearance and the actual spire-to-lake route. Arbitrary unseen cave locations still require human inspection; this does not claim that every surface in the entire project has been audited.

## Inspector settings

On **Combat02 - Withered survival and arrivals**, adjust **Withered Encounter**:

| Setting | Initial value | Meaning |
| --- | ---: | --- |
| Maximum Active | 6 | Living/arriving population cap; fixed pool also caps total objects |
| Initial Delay | 2.5 s | Delay after the lake landing |
| Minimum / Maximum Interval | 6 / 9 s | Random interval between arrivals when space is available |
| Arrivals Per Batch | 1 | Can be tuned to 2 |
| Entry Duration | 2.4 s | Climb and drop animation |
| Minimum Player Distance | 10 m | Reject nearby arrival destinations |
| Stuck Retirement Time | 18 s | Requires distant, out-of-view lack of progress |
| Playable Area | 136 × 80 × 136 m | Bounds used to recycle out-of-world enemies |

The three Start / Crest / Landing transform arrays are authored waypoints. Move complete entry groups carefully and recheck ground/capsule clearance. They are placed at the perimeter, separate from the required water and ascent route.

Select **Withered 1–6** and tune the existing **Fire Ghoul** component. The serialized class name is retained for compatibility; it is not the enemy's visible identity.

| Setting | Initial value |
| --- | ---: |
| Health / Freezing Damage | 100 / 100 HP |
| Slow / Strong Liquid Damage | 5 / 15 HP |
| Liquid Damage Interval | 0.65 s per enemy |
| Stationary / Strong Water Speed | 0.6 / 8 m/s |
| Velocity Transfer / Maximum Water Knockback | 0.9 / 9 m/s |
| Knockback Deceleration | 7 m/s² |
| Speed / Stopping Distance | 2.3 m/s / 1.35 m |
| Attack Range | 1.85 m, checked again at impact |
| Attack Anticipation / Recovery | 0.65 / 1.15 s |
| Attack Damage | 25 HP |
| Remains Lifetime (Ash Lifetime) | 7 s; one root-remains mesh per pool member |

On the player, **Combat Survival** exposes Maximum Health (100), Protection Duration (1.1 s), Revival Delay (1.5 s), Hit Knockback (2.3, capped by the motor), and the safe Revival Point. **Withered Presentation** exposes Voice Volume (0.22). **Water Game Feel** retains the approved melting/hitstop parameters; freeze now layers brittle wood with crystal audio and uses bounded icy/vegetation particles rather than fire-extinguishing steam.

## Focused playtest

1. Repeat the spire exit in both directions. Inspect the photographed wall and nearby surfaces from either side; walk the approach and lake leap.
2. Land in the lake and walk into the valley. Observe gradual arrivals over the perimeter rocks. Wait through several arrivals; the population must stay bounded.
3. Compare stationary, slow and fast water. Check limited HP loss, impact intervals, clear recoil and readable health bars. Shape a formation across two enemies and freeze it. The front must reach them before the decisive hit.
4. Let an enemy approach. Look for its raised-arm anticipation, dodge or push it away, then block it with ice. It should not deal continuous touch damage or attack through solid ice.
5. Receive four separated regular attacks. Check the damage feedback, brief defeat and lake-overlook revival. Check that the gourd remains acquired with exactly the same reserve, and powers remain unlocked. Leap and retry without replaying the cave.
6. Attempt the ascent while leaving enemies alive. Reaching the fountain should end further arrivals without requiring combat completion. The fountain story and Umi name reveal remain future work.

## Scripts, assets and preservation

- **FireGhoul.cs:** reuse existing contact/collision architecture; add damage intervals, attack states, arrival interpolation and bounded recovery.
- **WitheredPresentation.cs:** shared-mesh procedural articulation, camera-facing health bar, dry voice and model tint.
- **WitheredEncounter.cs:** fixed population pool, landing trigger, authored entries, caps and encounter reset.
- **CombatSurvival.cs:** combat-only vitality, protection, feedback, death and progression-preserving revival.
- **FirstPersonMotor.cs:** bounded combat impulse and a separate revival reposition that cancels climb/momentum without incrementing narrative ResetVersion.
- **StreamManipulator.cs:** combat-death input protection while preserving existing input priority.
- **WaterGameFeel.cs:** dry/crystalline combat audio and capped ice/root feedback; melting feedback remains.
- **Combat02Builder.cs / Combat02Validation.cs:** scene authoring and focused isolated checks.

Only **Valley01.unity** is authored. New meshes/materials are in **Assets/Prototype/Combat02/**. PillarCourse, water simulation parameters, frozen geometry, source settings, gourd accounting and approved onboarding dialogue are preserved. The pre-change checkpoint is **.checkpoints/Combat02/before.zip**; the preservation audit is **Builds/Combat02/preservation-audit.json**.

The active narrative/GDD is **GAME_DESIGN_DOCUMENT.md**. Umi is named there for designers, but runtime dialogue and UI retain “water spirit.” Regional restoration, spirit unification, rejuvenated-Withered encounters and continental travel are documented future direction only.

## Validation and recording

See **Builds/Combat02/validation.txt** for scripted results and **Builds/Combat02/withered-survival-scripted.mp4** for evidence. The recording uses authored entry motion, a scripted guide swipe, an arranged two-enemy freeze formation and a stationary-player melee/death fixture. It is not human freehand gameplay. Camera-rendered evidence is annotated with actual recorded vitality state; event-based generated combat audio is mixed into the video, not a microphone/complete ambient capture.

Checks cover damage scaling and aggregation, health bars, freeze-front timing/multi-hit, quantities, attack anticipation/recovery/obstruction/protection, death and revival ownership/state, capped arrivals/reuse/completion, two-sided wall collision and existing capsule clearances. Existing narrative skips, native valley ascent, failed-jump recovery, spire ascent, safe lake landings, gourd transfers and gradual ice lifecycle are rerun. Combat 01's “no liquid damage” assertions are deliberately superseded; its movement, timing, quantity and narrative contracts remain applicable.

## Performance and limitations

There are at most six enemy objects and six remains meshes. Enemies reuse their authored anatomy/health-bar assets, procedural animation changes transforms only, and contact damage uses the previous aggregated velocity sampler. Local avoidance is evaluated with the existing coarse movement updates, not per droplet. Decorative splash/ice pools retain their existing caps (256 soft particles, 32 shards). No new fluid solver, pathfinding package, skeletal animation system, enemy lights or unbounded corpse accumulation is added.

These cost controls are not an FPS guarantee. Human usability, group pressure and profiling on the target machine remain necessary. Local steering can stall on complex concave rocks or player ice; distant unseen retirement limits permanent accumulation but does not replace navigation. Entry arcs are scripted and temporarily bypass capsule collision; unexpected structures directly on an entry landing need additional playtesting. Freeze contact still uses sampled water segments plus tolerance, rather than every wide visible ice edge. The Withered art is a procedural placeholder, not a final model or texture pass.

Stop for human approval. Do not start variants/ranged enemies, new abilities, companion health, Frozone, bosses, continental content or the future fountain resolution.

Final delivered-scene verification: **47 focused Combat02 checks passed**, plus the existing narrative, native-control traversal, gourd and gradual-melting suites. No compiler errors or C# warnings were reported by this final run. All runtime sources and the merged scene matched the isolated verification copy; new scene-referenced mesh/material GUIDs resolved.
