# Combat 04 Task 04A — Final combat balancing

Implemented in Valley01; awaiting human playtest approval. Task04 has received approval for this localized balancing follow-up. No knockdowns, model deformation, ranged enemies, new visual assets or other features. No commit/push.

## Changes and tuning

| Setting | Previous | Updated | Inspector location |
| --- | ---: | ---: | --- |
| Directional dodge cooldown | 0.88s | **0.66s** (−25%) | Player / Player Defence / Dodge Cooldown |
| Physical shove cooldown | 0.85s | **0.64s** (−24.7%) | Player / Player Defence / Shove Cooldown |
| Large freeze damage | 160 | **80**, health remains **160** | Each Large Withered / Fire Ghoul / Freezing Damage |
| Standard liquid contact padding | 0.12m | **0.22m** | Each Standard Withered / Fire Ghoul / Liquid Contact Padding |
| Standard freeze contact padding | 0.15m | **0.25m** | Each Standard Withered / Fire Ghoul / Freeze Contact Padding |

**Small Withered are excluded from encounters** through **Withered Encounter / Allow Small Withered**, disabled in Valley01. Their four actors, stats, meshes and implementation remain available. Ground emergence and cliff arrivals both obey this toggle. The saved pool remains twelve slots, with **eight currently eligible actors: six standard and two large**. No replacement actors or extra enemies were added. Enabling the toggle before Play restores the small variant.

Large Withered survive one successful freeze at full health with 80 HP, then die to a second independent freeze. Existing liquid damage remains cumulative: for example, 15 liquid damage → 145 HP → first freeze leaves 65 → second freeze kills. Prior sufficient liquid damage can therefore make one freeze lethal. No new stun, knockdown or freeze resistance system.

WaterStream now identifies each continuous progressive freeze action. FireGhoul remembers the last action that actually contacted it, so subsequent sections, disconnected geometry chunks or additional LMB presses during the same latched action cannot damage that enemy again. Missing a section does not consume the action's opportunity to hit later. Each target has its own guard, allowing one stream to hit multiple enemies. Completion/release ends the action; a new action receives a new ID. Zero-time frames do not create a second attack. Resetting/reusing an enemy clears its contact guard. This adds metadata only; water motion, geometry and quantity calculations are unchanged.

Standard water contact becomes 0.1m more forgiving radially for both liquid and progressive freezing. These are **damage/contact-query margins**, not physical collider or attack-range changes. The standard's 1.8m / 0.35m capsule, 1.85m attack range and approved movement remain intact.

## Instruction correction

The shove lesson again uses the normal approved prominent-card dimensions and general font setting. Its temporary Task04 enlargement is removed.

The **directional dodge/jump chord** receives the enlarged card instead: **Mechanic Cues / Dodge Key Font Size 42 / Dodge Card Scale 1.4**. The chord is displayed on two lines, with a wider key area and taller card so the long binding is not squeezed back into tiny text. H retains the original single-line reference binding. Input combinations and success/progression logic are unchanged. Historical shove-size fields remain hidden only for archived editor-utility compatibility.

## Validation

[Focused results](../../Builds/Combat04Task04A/validation.txt) test serialized settings, instruction rectangles at 1920×1080 / 1280×720 / 800×600, native cooldown boundaries, shared input-path freezing at 30/60/144Hz, repeated presses/zero-time frames, one hit per action, second-action kills, multi-target contact, initial misses followed by contact, prior liquid contribution, exact freeze/melt quantities, old/new standard edge-contact comparisons and small-variant exclusion in emergence and repeated arrivals. Re-enabling the small variant is also checked.

[Regression checks](../../Builds/Combat04Task04A/focused-regression.txt) exercise the environmental shove and full tutorial skip, timed shove, directional dodge combinations and collision restrictions, offscreen pursuit/close attack pressure, cliff arrivals/recovery and bounded spatial audio. The approved native freeform ascent remains viable. [Preservation audit](../../Builds/Combat04Task04A/preservation-audit.json) verifies the limited changes, preserved small actors, unchanged physical colliders/model transforms and untouched assets.

These are scripted checks with arranged inputs/geometry, not human freehand or an FPS benchmark. Historical Task04 assertions that small enemies spawn, all variants die to one freeze, and the shove card is enlarged are intentionally superseded. No unexpected runtime failures remain in the focused checks; human dodge-card readability and encounter balance still need approval.

Modified runtime scripts: **WaterStream**, **FireGhoul**, **WitheredEncounter**, **PlayerDefence**, **MechanicCues**. Valley01 changes only encounter eligibility, damage margins/large freeze damage, cooldowns and card settings. New editor authoring/validation utilities and this report record the pass. Player motor, companion/tutorial progression, water quantities, ice movement/appearance, audio, health-bar and corpse systems are otherwise unchanged. Local rollback: `.checkpoints/Combat04Task04A/before.zip`.

Human test: reopen Valley01 outside Play after compilation. Verify the normal-sized F rock lesson, then the enlarged two-line dodge lesson at night. Check frequent dodging/shoving without input or animation regressions. Confirm no small enemies spawn, a full-health large survives a complete freeze but dies to the next independent one, and liquid damage continues contributing. Test grazing standard enemies with water/freezing and escaping over existing freeform ice. Stop for approval before any further phase.
