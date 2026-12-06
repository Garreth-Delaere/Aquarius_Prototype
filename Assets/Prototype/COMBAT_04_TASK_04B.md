# Combat 04 Task 04B — Knockdown and recovery

Task04A is human-approved. Task04B is implemented in Valley01, awaiting human approval. No Task04C, ranged enemies, ragdolls, new control bindings or commit/push.

## Behaviour

Weak liquid impacts retain ordinary recoil. Strong or accumulated liquid knockback can topple a Withered. Balance uses the existing aggregated, velocity-dependent water force **after** the variant's weight multiplier, rather than counting individual droplets or every rendered frame. It samples at most once per 0.3s; pressure decays between impacts. Standard enemies can fall from one strong hit. Large enemies require more weighted force and generally multiple strong contacts. Existing liquid damage, displacement and water accounting are unchanged.

The first successful physical shove destabilizes the enemy with a directional lean/recoil and a twig-snap sound. A second successful shove within **2.2 seconds** knocks it down. Both standard and large enemies follow this rule. Missed/blocked shoves do not count; a late contact begins a fresh pair. Existing reach, damage-free shove, 0.64s cooldown and arm contact/retraction remain intact. Moving to keep the recoiling enemy within reach is still required; no magnetic follow-up or range increase was added.

The body falls along the applied horizontal force, accompanied by the shared branch-fracture sound, a suffering cry and bounded dust/chips. It holds a prone pose, then scrambles upright. Existing cliff-collapse limb poses, damage feedback, character-controller recoil/gravity and spatial sound/debris infrastructure are reused. Fallen/getting-up enemies cannot attack or pursue, but remain vulnerable to liquid and freezing. One freeze still defeats a standard; a full-health large still needs two distinct freeze attacks.

Further impacts still push and damage the enemy, but **never restart the recovery clock**. After getting up, a 0.9s grace period prevents immediate re-knockdown; it grants no damage immunity and does not remove existing water recoil. Normal pursuit and anticipated attacks resume. Reset/pool reuse clears knockdown, follow-up, balance and protection state. Initial ground emergence and cliff-arrival recovery remain separate and preserved.

## Inspector tuning

Select **Withered … - Standard / Large > Fire Ghoul > Balance and Temporary Knockdown**. These values are serialized on the existing twelve pool actors; small actors remain disabled under approved Task04A eligibility.

| Parameter | Standard | Large |
| --- | ---: | ---: |
| Water Balance Threshold | 6 | 9 |
| Existing knockback weight multiplier | 1 | 0.55 |
| Water Balance Decay, per second | 2.4 | 2.4 |
| Water Balance Interval | 0.3s | 0.3s |
| Minimum Balance Impulse | 1.1 | 1.1 |
| Shove Followup Window | 2.2s | 2.2s |
| Knockdown Fall Time | 0.24s | 0.24s |
| Knockdown Down Time | 1.1s | 1.35s |
| Knockdown Get Up Time | 0.75s | 0.95s |
| Total fall/down/get-up | **2.09s** | **2.54s** |
| Knockdown Grace Time | 0.9s | 0.9s |

Lower the threshold or decay to make water knockdowns easier. Higher intervals/minimum impulse reduce accumulation from weaker sustained pressure. Timing fields adjust the breathing-room window. Retained small actors use threshold 4.5 if re-enabled. Balance force is a gameplay measure of transferred velocity, not a physical Newton/impulse unit.

## Technical scope and limitations

Runtime changes are limited to **FireGhoul.cs** and **WitheredPresentation.cs**. Valley01 adds tuning fields to the existing actors only. All physical colliders, model transforms saved in the scene, original meshes/materials, approved controls, water/ice/gourd logic, population eligibility, health bars, sound bank and corpse limits remain unchanged. No new actors, physics bodies, assets, lights or collision-query loops.

This is an animated prototype, not ragdoll simulation. The **locomotion capsule remains upright** to preserve reliable movement and avoid stand-up penetration/clearance problems. A separate calculated water-contact capsule follows the falling/prone body, making ground-level liquid and freezing contact reliable. Downed bodies therefore are not accurate step-over geometry; branches can float or clip on uneven terrain, and limbs do not physically collide with individual rocks. These are playtest limitations, not a new physics system. Audio remains the approved synthesized placeholder bank; simultaneous cries may be limited by its existing eight voices.

## Validation and evidence

[Focused results](../../Builds/Combat04Task04B/validation.txt) cover weak/strong/repeated streams, standard/large resistance at 30/60/144Hz, real F contact and cooldown follow-up, late follow-up expiry, directional fall poses, fixed recovery under repeated impacts, attack suppression, post-recovery protection, resumed pursuit, sustained liquid during recovery, ground-level freezing and large two-freeze accounting, simultaneous standard/large falls, reset/pool reuse and cliff recovery.

[Task04A regression](../../Builds/Combat04Task04B/task04a-regression.txt) and [prior checks](../../Builds/Combat04Task04B/prior-regression.txt) preserve approved cooldowns, instruction sizing, small exclusion, damage margins, freeze-action deduplication, tutorial skip/environmental rock, directional dodge/collision restrictions, pursuit, arrivals, bounded audio and native freeform ascent. [Preservation audit](../../Builds/Combat04Task04B/preservation-audit.json).

[Standard down](../../Builds/Combat04Task04B/Standard-down.png) · [Large down](../../Builds/Combat04Task04B/Large-down.png) · [Large recovery](../../Builds/Combat04Task04B/Large-getting-up.png) · [Upright again](../../Builds/Combat04Task04B/Large-recovered.png). Captures use arranged initial contacts with actual controller movement and pose timing. Tests arrange stream contacts and some follow-up positioning; they do not prove human chase/shove usability or live FPS. Human timing, audiovisual quality, uneven-rock poses and practical breathing room remain approval points.

Human test: reopen Valley01 outside Play after compilation. Compare gentle water recoil against forceful swipes and sustained medium pressure. Try the same against large Withered. Land two F shoves while following the recoil, then keep pushing the fallen enemy: it should recover on schedule. Freeze enemies along their prone bodies, including two distinct attacks on a large. Use the pause to gather water or escape onto freeform ice. Try several targets together and confirm ordinary combat resumes afterward. Stop and await approval before Task04C or ranged enemies.

Local rollback checkpoint: `.checkpoints/Combat04Task04B/before.zip`. New editor files: Combat04Task04B authoring, validation and evidence; README and the existing queue record this delivery.
