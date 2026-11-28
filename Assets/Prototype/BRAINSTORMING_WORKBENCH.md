# Brainstorming workbench — after the pillar-course playtest

## Assessment priority

The user prioritises an exceptional creative brainstorming process: broad innovative exploration, evidence of originality, and deliberate use of brainstorming techniques. A functioning waterbending prototype is our test instrument, not sufficient evidence of a distinctive final concept. Avatar is an acknowledged reference, not our originality claim.

The SCAMPER session has not been completed. Do not present these prompts or empty logs as completed research, generated ideas, or playtest findings.

## Evidence already available

- User feedback: the first elastic blob felt like molten glass. We changed to sourced low-poly streams.
- User decision: released water stays where it lands and can be bent again; sources replenish.
- Play feedback drove smoother ice, a usable jump, midair steering, and more forgiving slopes.
- The updated vision changed freezing from a global toggle to independent route constructions.
- The pillar course tests the proposition: the destination is known, but the route is invented.

These are recorded iterations and design decisions. They do not establish that the final idea is unique or that a full reference-game analysis has been done.

## Session procedure

1. Capture the user's itch.io analysis and pillar-course observations. Separate observations, interpretations, and unanswered questions.
2. Diverge before judging: aim for 4-6 different ideas per SCAMPER operation (28-42 seeds), varying more than elemental powers.
3. Explore source/material, player role, environment, route purpose, time, cost, and relationships. Include surprising ideas and alternatives that could fail.
4. Cluster recurring themes, then combine seeds across different operations. Build three substantially different concept directions.
5. Evaluate the directions for expressive traversal, distinctive decisions, fantasy/role, readability, feasibility, and testability. Compare specific overlaps with references; avoid unsupported claims of global uniqueness.
6. Record rejected alternatives and reasons. Choose one small experiment, not an entire new feature list.

## SCAMPER prompts

| Operation | Exploration prompt |
| --- | --- |
| Substitute | What could replace the material, source, protagonist role, or route-building purpose while preserving physical sculpting? |
| Combine | What unrelated activity or system would make water/ice construction create a new decision rather than just another power? |
| Adapt | What processes from engineering, ecology, craft, transport, or social cooperation could change how a route is made or used? |
| Modify / magnify / minimise | What changes if scale, persistence, visibility, time, volume, or responsibility is exaggerated or reduced? |
| Put to another use | Who or what besides the player might need the route, and how would that change the shapes worth making? |
| Eliminate | Which familiar elemental-power assumptions could disappear? What remains interesting without combat, unlimited supply, or permanent construction? |
| Reverse / rearrange | What changes if water controls the player, construction is undone rather than added, the destination moves, or the consequences occur in another order? |

## Logs to fill during the session

Idea ledger: seed ID; SCAMPER operation; inspiration/observation; specific player action; consequence; novelty argument; tradeoff; possible combination; status.

Concept comparison: fantasy/role; core decision loop; two or three combined seeds; distinction from named references; what could be fun; what could fail; smallest falsifiable prototype.

Playtest observation log: situation; player intention; actual outcome; felt response (user-reported); question raised; candidate SCAMPER operation. Leave findings unfilled until observed or supplied by the user.

## Banked experiments

Slippery ice; encapsulating objects; pulling/pushing objects with liquid; pushing things onto/off committed ice; ledge climbing onto constructed ledges. These are seeds to examine, not an approved implementation queue or proof of originality. Independent ice and liquid masses are already implemented.


## Banked after Valley Stage A - not implemented

The valley blockout is a separate approval checkpoint. Landmark 1 needs its own approved iteration; Landmarks 2/3 remain placeholders. These ideas are not an authorization to expand Stage A:

- **Portable water gourd:** limited independent supply, refill at ponds, draw during jumping/falling/ice traversal using the existing bending system. Deduct every draw to conserve quantity. Capacity, refill rate, bindings and water return remain open; dedicated iteration after blockout approval.
- **Projectile puddles:** limited collectible impact water; conserve quantity, reuse loose-water lifetime, bound accumulation and simulation cost.
- **Falling damage:** severity thresholds, health and consequences undecided; deep-water landings and deliberate waterbending could mitigate it. Not part of the shallow landing-pond blockout.
- **Emergency downward platform:** explore natural downward sculpting while falling, with deliberate manual freezing; do not override ordinary bending.
- **Momentum-dependent ice cushioning:** experimental downward ice displacement on catching a falling player; separate collision, feel and performance testing.
- **Falling feedback:** configurable speed lines and independently optional speed-dependent motion blur, smooth fades and clear visibility.
- **Ice targeting feedback:** marine-blue outline/glow only on structures actually selected by existing melt targeting; no per-frame material allocation or mesh duplication.
- **Optional head bob:** configurable walking/sprint frequency and amplitude; preserve aiming, water control and camera comfort.
- **Pending refinements:** gradual physical/visual ice melting, extinguishable fires, thermal evaporation/melting, water sense, further bending responsiveness. Secondary elemental gameplay remains deferred.


## Awakening report and development addendum - current ordering

- **Implemented, awaiting playtest approval:** natural cave Stage A plus optional walking/sprinting head bob in Valley01. No companion, ambient awakening or collapsing path yet. See AWAKENING_A.md.
- **High-priority next proposal (not authorized yet):** falling damage with pre-impact downward-speed severity, safe ordinary jumps, one damage event per landing, reset/climb exclusions, minimal readable health/damage feedback and safe cave-to-pond landing. Pair planning with configurable falling-speed feedback; speed lines and optional motion blur need comfort/performance checks.
- **Grounded water appearance:** rendering-level settling/flattening, support alignment using existing contact information, overlapping puddle-like visuals; preserve airborne/held appearance, quantity/ownership/collection and expiration. No extra per-droplet raycasts or physical radius changes merely for visuals.
- **Awakening B/C:** lightweight magical ambient water and brief awakening presentation, then authored water-faerie movement/contextual dialogue. Evaluate separately; avoid lengthy camera control or companion AI frameworks. Future spirit water sense, creature guidance, fire warnings and dynamic companionship remain banked.
- **Breaking tutorial path:** separate scripted natural ice bridge (or branch) collapse, clear crack/break visual/audio feedback, survivable controlled fall, collision removal, replenishing lower pool and multiple ice escape solutions. Support jumping/alternate solutions, restore on reset and coordinate with future spirit guidance. Requires damage/safe landings first; no lower chamber or collapse installed now.
- **Generalized breakable ice:** separate future experiment with predictable thresholds, reliable ordinary traversal, correct collision/resource cleanup and no water duplication; prefer cheap visual fragments over many rigidbodies.
- **Ice impact combat:** deferred until ice motion/destruction and fire creatures exist; impact severity, damage, water accounting and collision cost undecided.
- **Landmark 1 reward:** simple one-time completion collectible/trigger, cheap feedback, reusable completion event and proper reset; no inventory/quest framework. Subsequent encounter activation should remain exploration-friendly and handle early visits without duplicate spawns.
- **Still deferred:** portable gourd, landmark challenges, sequential encounters, gradual ice melting, targeting outline, projectile puddles, emergency platforms/cushioning, environmental fire/thermal and secondary-element systems.

Only one approved iteration should be implemented at a time. The user's request prioritizes falling damage/falling feel over treating the report's suggested sequence as fixed.


## Latest world identity report - banked; Falling 01 status

Natural cave and original head bob are human approved. **Falling 01 is implemented, awaiting playtest approval:** slightly stronger bob, landing damage, explicit safe pond, falling-speed lines and cave exterior correction. It does not implement the following concepts:

- **Floating valley:** preserve the playable layout, later add a coherent floating landmass, decorative inaccessible world/clouds below and safe rim observation opportunities. Reaching the rim through skilled bending should be rewarded, not automatically treated as an exploit. Keep fall recovery; no island descent or second playable world yet.
- **Waterfall:** first evaluate inexpensive decorative flow/mist/audio connected to a believable water body/channel, visible from valley/rim. No active-droplet waterfall simulation. Drawing/freezing waterfall water, traversal/descent and concealed locations remain future experiments.
- **Revised portable container acquisition:** test limited portable water mechanics in the sandbox separately; in Valley01 unlock it through three components, potentially collected in any order. Candidate materials are waterproof leaves/shed hide, vine/fibre strap, silk/thread binding; waterskin versus gourd appearance undecided. Each landmark retrieval must work without the container. One-time collections, clear feedback, correct reset and faerie-assisted assembly; no generic crafting/inventory/quest framework.
- **Friendly ambient wildlife:** inexpensive authored movement/idle for birds, insects, spiders, amphibians, grazers or harmless elementals; some may simply inhabit the world. No ecosystem/navigation framework or mandatory creature-resource interactions before their landmark is individually designed.
- **Beyond-island experiments:** water propulsion, ice recovery/cushioning, waterfall descent and travel between islands remain open. Aquarius may remain entirely within this island.

After Falling 01 approval, propose the separate environmental island/waterfall/rim iteration or another explicitly agreed priority. Awakening ambient water, faerie, collapsing tutorial path, gourd prototype, individual landmark components and assembly remain separate approval checkpoints. Generalized ice destruction/combat is still deferred.
