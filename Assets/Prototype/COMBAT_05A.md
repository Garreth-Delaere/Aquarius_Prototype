# Combat 05A — liquid-first combat

Implemented for human playtesting; no subsequent iteration started.

## Changes

- `FireGhoul.cs` retains its existing serialized identity and enemy/navigation architecture. `enableFreezingDamage` is false on every pooled Valley01 actor and defaults false for other actors. The old progressive-front damage implementation remains behind that switch; ordinary freezing, melting and traversable ice are unaffected. No freeze immobilization was added.
- Liquid damage now scores individual aggregated impacts rather than periodic overlap damage. It uses actual averaged droplet velocity from the existing swept contact sampler. Each enemy independently remembers its last strike direction. Contact can rearm after 0.1s of separation or slowing below half the damage threshold, or a direction change of at least70 degrees. The existing damage interval is reduced, rather than adding an extra attack cooldown. A redirected contact during that interval remains eligible when it expires.
- At speeds below3m/s contact causes zero damage. From3 to8m/s damage rises from8 to40 per strike. Standard health remains100; large health160: three/four full-strength strikes respectively. Intermediate hits require more. Sustaining one direction while overlapping is one strike, rather than periodic damage.
- Existing velocity transfer, knockback caps/resistance, destabilization, knockdowns, shove timings, recovery, health bars, damage sound identity and remains are retained. Hits during knockdown still damage the horizontal body; recovery timers are not restarted. One sweep can score once against each enemy. No water is spent by combat.
- A death immediately exits the current enemy simulation step, avoiding movement on the controller just disabled by a lethal liquid impact.
- `Valley01.unity`:20 existing enemy components have localized liquid/freeze settings; one closed, static12-triangle stone infill hides overlapping old circular-wall decorations above the gourd corridor. It has no collider and its underside is above the original25.30m roof. Existing passage colliders, width, lighting, gourd and progression remain unchanged. No terrain assets were changed.

## Inspector tuning

Open `Assets/Scenes/Valley01.unity`, expand **Combat02 - Withered survival and arrivals**, then select a pooled enemy's **Fire Ghoul** component. Values are serialized per actor; edit the actor instances, not only script defaults. Standard and large actors retain their individual health/resistance values.

| Setting | Before | Current |
|---|---:|---:|
| Strong Liquid Damage |15|40|
| Slow Liquid Damage (at minimum eligible speed)|5|8|
| Liquid Damage Interval |0.65s|0.16s|
| Minimum Damage Speed |not gated separately|3m/s|
| Strong Water Speed |8m/s|8m/s|
| Redirect Attack Angle |not present|70 degrees|
| Impact Rearm Time |not present|0.1s|
| Enable Freezing Damage |always active|off|

`stationarySpeed` remains0.6m/s for physical displacement; it is distinct from the3m/s damage threshold. `velocityTransfer` stays0.9, `maximumWaterKnockback`9, standard/large multipliers1/0.55 and balance thresholds6/9. Changing these affects physical response; changing minimum damage speed or damage affects offense without altering water movement. The previous freezing damage values100/80 remain stored for later opt-in experiments.

## Validation and limits

See `Builds/Combat05A/validation.txt` and `playmode-smoke.txt`. Focused Unity-native checks use arranged droplet velocities and positions, not human freehand input. The freeze/melt check uses real progressive construction and verifies exact water recovery. Combat checks cover30/60/144Hz, repeated reversals, sustained fast overlap, zero/slow overlap, stopping and reacceleration, standard/large deaths, grounded follow-up/recovery, multi-enemy contacts, and two-shove regression. Sanctuary and chapter conclusion also run at30/60/144Hz. The separate actual Play Mode smoke covers tutorial skip, intentional fountain interaction, rejuvenation, Umi naming, completion and scene restart with programmatic actions.

Historical combat04 validators expecting15-point liquid damage or offensive freezing are intentionally superseded by this iteration's contract; their full archived regression chain was not represented as passing. Human testing must assess aiming, effective strike frequency, combat difficulty, sound/health feedback and whether frozen passive barriers remain useful. No rendered-FPS claim is made. The change adds constant-size per-enemy strike state, no extra collision queries or per-droplet allocations. Existing water rendering and contact scans retain their previous costs.

Suggested playtest: skip the cave, gather water, hold it still against an enemy, then sweep quickly and reverse. Compare standard/large enemies, hit grounded targets, and freeze a traversal path. Return to the gourd corridor to inspect the repaired ceiling. Use repeated encounters to tune damage, minimum speed and reversal angle.

## Recovery and delivery

Pre-change project snapshot: `.checkpoints/Combat05A/before.zip`. The approved `.checkpoints/Terrain01/before.zip` MVP checkpoint remains untouched. `Combat05A.cs` and `Combat05AValidation.cs` are explicit editor authoring/evidence/validation tools; they add no runtime callbacks. Scene delivery preserves every unrelated original record. No commits or pushes.
