# Combat 05B — weight, impact and tactical freezing

Implemented for human playtesting. No next iteration started.

## Gameplay and tuning

Select a Withered from the **Population** list on **Combat02 - Withered survival and arrivals**, then edit its **Fire Ghoul** component. These are serialized per actor; editing only script defaults will not update existing scene actors.

| Setting | Combat05A | Combat05B |
|---|---:|---:|
| Standard / large health |100 /160|100 /160 — preserved|
| Minimum eligible damage speed |3m/s|2.2m/s|
| Full damage speed |8m/s|6m/s|
| Minimum eligible / maximum strike damage |8 /40|24 /60|
| Existing damage interval |0.16s|0.12s|
| Redirection angle |70 degrees|55 degrees|
| Slow/separated rearm time |0.1s|0.08s|
| Velocity transfer |0.9|1.4|
| Maximum water knockback |9|14|
| Knockback deceleration |7|5.5|
| Hard-impact threshold |not present|4m/s|

A6m/s strike is now full strength: two hits defeat a standard, three a large. At4m/s damage is about41, giving three/four hits respectively. Contact below2.2m/s causes no damage. Sustained fast overlap remains one strike; separation, slowing below half the threshold, or substantial redirection rearms it. Strong recoil is no longer overwritten by weaker trailing drops. Large knockback multiplier0.55 and health160 remain; population, attacks, navigation, shoves, knockdown recovery and player movement are unchanged.

### Hard impacts

Every eligible strike at or above **Hard Impact Speed** calls the existing player feedback and Withered sound/debris pools, including nonfatal hits. Splashes are larger; each group contact gets a local burst. Deep water-impact audio accompanies dry wooden fractures; the existing mass-layer blend increases0.55 to0.8 while its normalization retains clip headroom. Health flashes and trailing bars retain their approved implementation.

On the player **Water Game Feel** component:

- **Hard Hitstop Duration:**0.028s, using unscaled time to resume.
- **Hard Feedback Interval:**0.1s shared across enemies, preventing additive group hitstop/camera bursts.
- **Hard Camera Impulse:**0.09, directed by the impact rather than purely vertical.

The existing256 splash-particle pool,128 dust particles,48 wood chips and8 spatial voices remain bounded. Initial splash audio is grouped over25ms; additional simultaneous contacts get smaller local splashes without extra stacked sound. No new audio source pool or per-hit GameObject is created.

### Tactical freezing

On each **Fire Ghoul**:

- **Enable Tactical Freezing:**on.
- **Freeze Duration:**6s.
- **Thaw Grace Duration:**3s.
- **Enable Freezing Damage:**off. The archived offensive implementation is retained; tactical mode takes priority if both switches are enabled.

Actual newly committed progressive ice contact restrains the enemy. Ice bands visibly bind the existing body; no new collision is added. Movement, attacks, shoves and pose animation stop, while health-bar updates continue. Freezing itself preserves health; deliberate liquid hits still apply their normal damage, without a frozen-target multiplier.

The timer cannot restart while frozen. Expiration, manual melting, removal/complete melting of the linked ice, death, pooling and reset release the restraint. A3s grace follows thawing, and the same progressive action cannot refreeze an enemy repeatedly. Underlying traversal ice keeps its existing lifecycle. On an already knocked-down enemy, the existing get-up sequence resumes after thawing.

### Water appearance

Select the **Water Droplet Renderer** on the water object referenced by the player's bending component:

- **Visual Size Multiplier:**1.3 to1.55.
- **Small Body Scale / Gathered Body Scale:**0.85 /1.15, smoothly scaled by held quantity.
- **Velocity Visual Stretch:**0.12; **Maximum Visual Stretch:**0.95.
- **Contact Spread:**0.22, a brief visual compression/spreading effect using the existing collision-velocity signal.

A full160-unit body has an effective diameter multiplier1.78, approximately37% above the previous1.3. Small quantities remain visually smaller. Existing elongated/precise sculpting remains available; motion, cohesion physics, droplet count, physical radii, quantity accounting and ice geometry are unchanged. No metaball renderer is enabled and no mesh detail is increased. Greater screen coverage still requires human performance/appearance assessment.

## Dialogue and backlog

Combat guidance now explains harder liquid strikes and freezing for breathing room, using the existing nonblocking remark presentation. Its display duration increases4 to8s for readability. The nightfall warnings and sequencing are unchanged.

Banked, not implemented: dynamic manipulated-water swirling/rushing audio driven by quantity, speed, acceleration, redirection, deformation and environmental/enemy contact. Current changes strengthen impact sounds only.

## Modified systems

- `FireGhoul.cs`: forgiving strike settings, retained strong recoil, hard-impact dispatch, tactical restraint state/lifecycle.
- `WitheredPresentation.cs`: pooled cosmetic ice bands and pose pause while restrained.
- `WaterGameFeel.cs`: brief directional hard-hit feedback, shared crowd gates and localized splash bursts.
- `WaterDropletRenderer.cs`: quantity-aware visual thickness, reduced velocity stretch and visual contact spreading.
- `WaterStream.cs`: exposes the structure belonging to the existing progressive-freeze commit, plus a read-only controlled-droplet query for the renderer. Simulation forces are unchanged.
- `WitheredSoundscape.cs`: stronger normalized bass layer for existing fracture sounds.
- `WitheredEncounter.cs`: updated nonblocking combat advice.
- `Valley01.unity`:24 targeted component records only. All other original scene records, terrain, geometry, resources, colliders and encounter populations are preserved.
- `Combat05B.cs`, `Combat05BValidation.cs`, `Combat05BPlaySmoke.cs`: explicit editor authoring/evidence/tests; no automatic runtime authoring.

## Validation and limitations

See `Builds/Combat05B/validation.txt` and `playmode-smoke.txt`. Focused Unity-native fixtures cover graded damage and reversals at30/60/144Hz, passive-overlap protection, weak-tail recoil retention, both variants, freeze health/movement/attacks, repeated actions, timed thawing with ice still present, melt release with exact water recovery, reset/death cleanup, liquid hits while frozen, group sweeps and bounded camera feedback, quantity-aware rendering, existing shoves, ordinary freeform ice traversal, sanctuary and chapter dialogue.

The separate actual Play Mode smoke tests real unscaled-frame hitstop restoration, group coalescing, reset during hitstop, tutorial skip, intentional fountain interaction, complete rejuvenation, Umi naming, chapter completion and scene restart. Inputs and impact velocities are programmatically arranged; this is not human freehand combat testing. Screenshots compare identical arranged water positions using original and revised visual settings, plus a real progressive-freeze restraint.

Combat feel, night readability, audio quality and difficulty need human playtesting. Ice bands are a low-cost placeholder, not a fully simulated ice shell. No environmental collision damage, shatter bonus, new encounter, enemy variant, increased population or dynamic water-motion audio was added. Archived validators assuming old damage or lethal freezing are superseded, rather than represented as passing.

Pre-change snapshot: `.checkpoints/Combat05B/before.zip`. The approved `.checkpoints/Terrain01/before.zip` MVP checkpoint is preserved. No commit or push. Stop for human playtest approval.
