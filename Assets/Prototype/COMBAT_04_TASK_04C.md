# Combat 04 Task 04C — Withered identity and weight

Implemented in Valley01; awaiting human approval. Task04B received human playtesting and this audiovisual follow-up was authorized. No Task04D, terrain expansion, ranged enemies, ragdolls, commit or push.

## Large identity

Large Withered now have a broader, twisted ribcage/trunk, uneven thick limbs, a canted/slightly hunched posture and two irregular shoulder-root formations. One shared torso mesh reuses and deforms the original torso and merges reused root-arm geometry. Its skull vertices retain their original positions; original face details and glowing red eyes stay aligned. Existing arm/leg meshes receive unequal proportions. Original bark, hollow-detail and eye materials are byte-unchanged.

The new anatomy adds **one shared mesh asset and zero renderers, materials, lights or physics bodies**. Torso geometry rises from 344 to 536 triangles: **192 extra triangles per large actor, 384 across the two eligible large actors**. The merged branches remain part of the torso and carry through to the existing static corpse system. Smaller variants retain their geometry and proportions.

## Weight and impact timing

Actual movement and knockback integration remain intact. Visible torso response now lags the incoming velocity and settles as recoil slows. Arms, legs and their attached branches have a brief damped secondary movement. Excessive full-body pulsing and oscillating root recoil are reduced so the tree bodies read as stiffer and heavier. These are animation responses, not reduced force or added movement restrictions.

Knockdown fall interpolation now accelerates into contact rather than easing softly to a stop. Its fall/down/get-up durations, thresholds, two-shove follow-up, grace period, attack suppression and freezing vulnerability are unchanged. The body thud and dust occur once at the end of the fall when the existing controller reports grounded. Unsupported falls wait for contact while the knockdown remains active. Cliff arrival contact also triggers the heavier thud. Corpse settling uses a more decisive fall and smaller upward bounce, with a thud/rattle on final contact; final static poses, collapse duration and population limits remain intact.

The existing upright movement-collider approximation remains. Water detection follows the prone body; branches do not individually collide with terrain. Irregular terrain can still produce floating/clipping limbs, and downed enemies are not precise step-over obstacles.

## Sound

Damage fractures, twig snaps, freezing strain, lethal fractures and ground thuds retain their established dry-wood layer, with a short downward-pitched low-frequency body pulse added underneath. Audible harmonics help smaller speakers; the bass envelope decays quickly to avoid a muddy tail. Large actors retain their deeper pitch variation. Ground/crack/cry events use the existing shared spatial voice and debris pools.

Each revised clip is normalized against its original average level and peak-limited. Master volume remains **0.55**, with **eight shared voices and thirty cached clip variations**. This does not add a separate bass AudioSource for each enemy. The compared clips' RMS stays the same or slightly lower; measured audible mass energy (50–220Hz) increases while high-frequency wood detail remains. These remain synthesized prototype sounds; human listening is still required.

## Inspector tuning

| Component / parameter | Standard | Large |
| --- | ---: | ---: |
| Withered Presentation / Recoil Follow Time | 0.11s | 0.17s |
| Secondary Motion Degrees | 2 | 3.5 |
| Secondary Settle Time | 0.22s | 0.32s |
| Body Pulse Scale | 0.2 | 0.1 |
| Torso Cant Degrees | existing/default 0 | −4 |
| Hunched Angle | existing variation | 20 |

Select **Withered … - Large > Withered Presentation** for animation settings. The large actors' existing limb Transforms control static asymmetric thickness/length; their torso MeshFilter references **Prototype/Combat04Task04C/Heavy asymmetrical torso.asset**. Avoid changing the actor root scale or physical capsule when tuning appearance.

Select the existing **Combat04 Task03 - physical onboarding and encounter feedback > Withered Soundscape** for **Low Impact Blend 0.55** and **Impact Bass Frequency 72Hz**. Set these **before Play/restart**: clips are synthesized once during initialization. Master Volume remains independently tunable. The existing per-actor Sound Pitch/Impact Weight control variation; large pitch remains 0.72. No combat tuning parameters were changed.

## Validation and comparisons

[Focused results](../../Builds/Combat04Task04C/validation.txt) cover asymmetrical anatomy, retained skull/eye alignment, unchanged renderer count and combat values, bounded/damped visual inertia at 30/60/144Hz, one correctly timed ground impact, cliff landing feedback, sound peak/RMS limits and shared audio capacity. The complete [Task04B](../../Builds/Combat04Task04C/task04b-regression.txt), [Task04A](../../Builds/Combat04Task04C/task04a-regression.txt) and [prior regression](../../Builds/Combat04Task04C/prior-regression.txt) suites also pass, including native freeform traversal. These use arranged inputs and geometry, not human freehand gameplay.

Matched native shove-recoil comparisons contain 120 position/velocity samples across standard and large actors with **zero difference** between old/new trajectories. [Recoil comparison](../../Builds/Combat04Task04C/recoil-comparison.json). Original movement, balance, cooldown, damage and freeze rules are preserved. [Preservation audit](../../Builds/Combat04Task04C/preservation-audit.json).

Visuals: [before daylight](../../Builds/Combat04Task04C/before-day.png), [revised daylight](../../Builds/Combat04Task04C/after-day.png), [revised night](../../Builds/Combat04Task04C/after-night.png), [revised collapse](../../Builds/Combat04Task04C/after-collapse.png). Captures use arranged identical cameras/contacts, with actual controller movement and pose timing.

[Sound comparison](../../Builds/Combat04Task04C/impact-comparison.wav): before twig / fracture / ground thud / lethal fracture; pause; revised versions in the same order; pause; revised large ground thud. Samples use the same 0.55 master gain; this is a direct clip comparison, not a live spatial recording. [Audio analysis](../../Builds/Combat04Task04C/audio-analysis.json). Listening quality, combined crowd loudness, perceived weight and performance still need human playtesting; no standalone FPS benchmark was performed.

Runtime modified: FireGhoul, WitheredPresentation, WitheredSoundscape and WitheredRemains. Valley01 changes large mesh references/limb proportions and presentation/synthesis settings only; original FireGhoul combat-parameter records and all physical colliders/renderers are preserved. New editor authoring, validation, audio-export and evidence utilities plus README/queue updates record the pass. Local rollback: `.checkpoints/Combat04Task04C/before.zip`.

Human test: reopen Valley01 outside Play after compilation. Compare large and standard silhouettes at night, then water-push and shove both. Confirm the same useful displacement with heavier visible settling, a decisive collapse/contact thud, and the same recovery window. Freeze prone enemies, observe a cliff arrival and corpse collapse, and listen during a mixed encounter for wooden snap plus impact mass without masking anticipation. Stop and await approval before any further phase.
