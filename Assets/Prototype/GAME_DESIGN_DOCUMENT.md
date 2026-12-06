# Aquarius — Active game design

## Playable direction

Aquarius is a first-person water-sculpting traversal game. Players guide cohesive water through physical gestures, create expressive shapes, progressively freeze them, and use the resulting ice for traversal or combat. The same water is both a resource and a physical tool. Freeform waterbending remains the core; Frozone construction remains archived.

The current loop is gathering water, responding to approaching enemies with sweeps and freezing, using the resulting breathing room to construct a route, and ascending towards the Spirit Fountain. Fighting every enemy is optional. Replenishing sources and a finite portable gourd support preparation and recovery.

## Official worldbuilding — Combat 02

**The Withered** were once living inhabitants of the continent. Prolonged magical dehydration stripped away their vitality, intelligence and reasoning. Only a desperate survival instinct remains. They hunger for spirit water and pursue water spirits; their aggression comes from need, not hatred or evil.

**Ordinary water** is the material used for waterbending and physical interactions. **Spirit water** originates from Spirit Fountains, sustains water spirits, and has the magical properties needed to restore dehydrated life. Ordinary combat water does not rejuvenate enemies.

Individual rejuvenation cannot solve the catastrophe. A Withered reaching a Spirit Fountain could regain consciousness and understand the harm it had caused. Other Withered would then sense the spirit water in its restored body and attack it. Their desperate need actively prevents collective salvation.

Several water spirits can unite into stronger spirit entities capable of restoring entire regions and returning the Withered to their former selves. The eventual journey crosses the ravaged continent, restores dehydrated regions, reunites water spirits and investigates the catastrophe's cause. Continental exploration, spirit unification, regional restoration and rejuvenated-Withered encounters are future narrative direction, not implemented systems.

## The companion

The companion's official name is **Umi**. This is author-facing knowledge until the player successfully brings him to the Spirit Fountain. The rescue, introduction, power transfer, dialogue speaker labels and quest UI continue to call him the water spirit.

Reserve this short exchange for the future fountain rejuvenation sequence:

> Thank you. I don't think I would have made it without you.
>
> I'm Umi, by the way.

Combat 02 does not implement that sequence, reveal his name in gameplay, introduce companion HP, or add an escort failure condition.

## Current combat hypothesis

- Regular Withered have 100 HP. Moving liquid gives limited velocity-scaled damage and displacement; meaningful contacts are aggregated, not applied independently by every droplet.
- Progressive freezing is the decisive interaction: the actual advancing front deals 100 damage. Completed ice obstructs enemies without passively damaging them.
- Withered have a close-range anticipated strike. Four unprotected regular hits defeat the player. A short protection interval prevents simultaneous group hits from overwhelming the player instantly.
- Indefinite, capped arrivals provide pressure until death or reaching the fountain. Defeating enemies creates temporary space rather than permanently clearing the valley.
- On combat death, the spirit revives the player at the elevated lake entrance. Powers, gourd ownership and reserve quantity survive. The cave is not replayed, and ordinary falls remain forgiving.

These are experimental tuning values awaiting human playtest approval. The existing class name FireGhoul remains an internal serialization compatibility detail; the visible creatures are the Withered.

## Banked development

Enemy size/speed/resistance variation; ranged fire and ice cover; deliberate encounter composition and pressure/recovery; Spirit Fountain resolution and Umi's name reveal. Additional abilities, bosses, companion health, continental exploration, spirit fusion, regional rejuvenation and extensive decoration are not part of Combat 02.


## Combat03 — The valley awakens (playtest iteration)

The first valley encounter is staged: peaceful ordinary-lake arrival and orientation, departure-triggered dusk, Withered soil emergence with recognition time, then recurring pursuit. The lake is an experimental refuge from pursuit, not Spirit Fountain water and not a healing or regional-restoration system. Returning to it offers breathing room while threats remain outside.

The player gains two supporting physical responses: F shoves nearby frontal enemies without damage or water expenditure; Left Alt with A/S/D initiates a short grounded dodge through ordinary collision, without invulnerability. Waterbending remains the primary traversal and offensive mechanic. A longer ascending layout, intermediate ledges and accessible waterfalls support gathering, defensive play and renewed construction.

Nine pooled enemies have four cosmetic silhouettes and bright red eyes; all retain regular Withered health and attacks. No enemy species, stat classes or ranged attacks are added. Death revival preserves progress and shortens the repeated atmosphere introduction. Learned controls move into an H reference, with prominent teaching cards retained.

All of these changes await human playtest approval. The fountain story, Umi's name reveal, larger worldbuilding developments and enemy-class variation remain future work.
