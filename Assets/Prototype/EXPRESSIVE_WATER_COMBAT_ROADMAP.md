Current focus: **[Farhan Task 01 — Water integrity and collision reliability](FARHAN_TASK_01.md) implemented; awaiting human approval.** Collision-gated stranded-water release/rejoining, bounded ribbon gap handling and jump/hold wall-contact landing fixes are implemented. Cursor following is preserved. [Tasks 02–10](FARHAN_PLAYTEST_QUEUE.md) are recorded, not begun. Earlier entries below are historical.

Current focus: **[Return to Basics — Phase A.3](RETURN_TO_BASICS_PHASE_A_3.md) implemented; awaiting human approval.** Human-approved A.2 is preserved as a full checkpoint and scoped archive. A short same-path arrival segment now reaches the manipulation position before the approved broad circulation, retaining incoming speed. Circle tuning, calm guidance and scrolling remain. Focused physical arrival, curvature, interruption, freezing and quantity checks passed. Phase B and all other queued work remain paused. Earlier entries below are historical.

Current focus: **[Return to Basics — Phase A.2](RETURN_TO_BASICS_PHASE_A_2.md) implemented; awaiting human playtest approval.** The short horizontal entry connector is replaced by a stable incoming-gesture plane and whole-settle centre/radius easing. Maximum radius 2.2m, duration 7s; 3.5 turns and calm following unchanged. Native physical comparisons and preservation checks passed; inherited circular-fixture lane reversal is documented. No subsequent task has begun. Earlier entries below are historical.

Current focus: **[Return to Basics — Phase A.1](RETURN_TO_BASICS_PHASE_A_1.md) implemented; awaiting human playtest approval.** Phase A is approved. Energetic circulation now joins directly from incoming velocity, with a larger 1.1m maximum radius, 4.2s maximum duration and 3.5 diminishing turns. Calm following remains unchanged. Scripted comparisons and 11 preservation checks passed; human feel remains to evaluate. Phase B and all other queued work remain pending. Earlier entries below are historical.

Current focus: **[Return to Basics — Phase A](RETURN_TO_BASICS_PHASE_A.md) implemented; awaiting human playtest approval.**10DEUnified was rejected, archived and scoped back to its incoming foundation. Ordinary movement now has one predictable following/circular-settling path.35 focused checks plus90Hz fluid cadence passed. Phase B enemy approach/strike/curve/repeat loop is not implemented. Fuller visible volume and all other queued features remain pending. Earlier entries below are historical.

Current focus: **[10D-E priority1 — Unified Physical Momentum](CORE_MECHANICS_10D_E_UNIFIED.md) implemented; awaiting human playtest approval.** Actual velocities and common bounded forces replace stored-score propulsion and independent attack/guide motors.38 focused checks plus production-cadence validation passed. Subsequent priorities approved but pending this playtest: continuous weak attacks; fuller perceived volume at160 units. All other queued features remain banked. Earlier entries below are historical.

Current focus: **[10D-B Revision01 — Curved Momentum Dissipation](CORE_MECHANICS_10D_B_REVISION_01.md) implemented; awaiting human playtest approval.** Tangential retention, energy-preserving turning and smooth quiet settling produce actual shrinking arcs.80 checks pass; five physical trajectories recorded. Directed/offensive systems are unchanged. No subsequent task has begun. Earlier entries below are historical.

Current focus: **[10D-B — Natural Momentum Dissipation](CORE_MECHANICS_10D_B.md) implemented; awaiting human playtest approval.** Continuous RMB/aim combat retained. Energetic freeform guide overshoot and physical settling added; calm precision and actual-speed recollection retained.23 focused and29 retained checks pass. No later task has begun. Earlier entries below are historical.

Current status: [10D-A — Continuous Grasp & Aim-Driven Combat](CORE_MECHANICS_10D_A.md) implemented; awaiting human playtest approval. Hold RMB, aim-assisted physical combat, no offensive LMB, F freeze/melt.29 focused checks pass.10D-B residual swirling/freeform dissipation and Water Research01B remain pending. No automatic progression. Earlier entries below are historical.

Current status: approved dynamic extension retained. [10C Revision05 — flow continuity, live-guide return and tracked attacks](CORE_MECHANICS_10C_REVISION_05.md) implemented; awaiting human playtest approval. Water Research01B remains pending. No automatic progression.

# Aquarius — Expressive Water Combat
## Development Roadmap

### Design objective

Develop a waterbending system in which the player generates physical momentum, recognizes the power of their controlled water, selects a destination and unleashes a satisfying impact.

Preserve the distinction between calm, precise construction and powerful, expressive combat.

Each task must be implemented independently, followed by human playtesting and approval before proceeding.

---

## Core Mechanics 10 — Momentum & Direction

### 10A — Guidance Alignment & Dynamic Reticle

- Investigate and resolve the off-centre stationary water body.
- Replace the static crosshair with a dynamically projected targeting reticle.
- Project the reticle onto terrain, walls, environmental objects and enemies.
- Communicate valid enemy targeting through an orange reticle.
- Preserve ordinary camera and water manipulation behaviour.

**Success criterion:** The player intuitively understands where they are directing their water.

### 10B — Directed Water Movement

- Replace persistent LMB target locking with destination selection.
- Direct the existing water body towards the selected destination.
- Support both environmental locations and enemies.
- Preserve natural curved movement, inertia and physical collisions.
- Return smoothly to freeform manipulation.

**Success criterion:** Directing water feels like a natural extension of freeform bending.

### 10C — Momentum Generation & Transfer

- Establish a reliable measurement of actual water momentum.
- Reward energetic sweeping gestures.
- Preserve momentum during the transition from swinging to aiming.
- Transfer generated momentum into directed movement.
- Differentiate gentle, moderate and powerful impacts.

**Success criterion:** The player can deliberately generate and unleash powerful attacks through physical input.

---

## Water Research 01 — Power Communication

### 01B — Visual Momentum Feedback

Communicate the current energy of the controlled water through its appearance.

Calm water:

- Smooth, cohesive surface.
- Minimal secondary particles.
- Gentle internal movement.

Energetic water:

- Increasing turbulence.
- Frothy white foam.
- Escaping droplets.
- Directional spray.
- More pronounced surface deformation.

Powerful water should resemble rushing, crashing liquid waiting to be unleashed.

**Success criterion:** The player can recognize the strength of their water without relying on a numerical interface.

### 01C — Auditory Momentum Feedback

Develop responsive water sounds that communicate increasing energy.

- Gentle movement during precise manipulation.
- Increasing rushing sounds during acceleration.
- Turbulent, forceful sounds during powerful gestures.
- Satisfying release and impact sounds.
- Natural reduction in intensity as momentum dissipates.

Use existing or inexpensive placeholder sounds initially.

**Success criterion:** The player can hear the power of their water building before releasing it.

### 01D — Impact Satisfaction

Refine the moment of contact.

- Directional splashes.
- Water spray proportional to impact strength.
- Brief, appropriate impact emphasis.
- Weighty environmental reactions.
- Distinct weak and powerful impact sounds.

**Success criterion:** Powerful water impacts feel substantially different from gentle contact.

---

## Tutorial 04 — Environmental Combat Onboarding

### 04A — Cracked Rock Gateway

Introduce a cracked rock obstructing a passage in the tutorial.

- Establish a readable, visibly weakened rock formation.
- Make the obstruction resistant to gentle water movement.
- Allow sufficiently powerful water impacts to break it.
- Reuse existing accumulated-impact and destruction systems.
- Provide satisfying rock fragmentation and clearance of the passage.

**Success criterion:** The player experiences the destructive potential of water before encountering enemies.

### 04B — Teaching Momentum & Direction

Integrate the gateway into the existing onboarding sequence.

Teach the player to:

1. Acquire water.
2. Generate momentum through sweeping movements.
3. Recognize increasing visual and auditory intensity.
4. Aim towards the cracked rock.
5. Direct the water using LMB.
6. Break the obstruction.

Use concise contextual guidance and spirit dialogue.

**Success criterion:** Players understand how to perform powerful water attacks before their first combat encounter.

---

## Combat 07 — Anatomical Targeting & Withered Reactions

### 07A — Anatomical Hit Regions

Introduce identifiable hit regions on standard Withered:

- Head.
- Torso.
- Left and right arms.
- Left and right legs.

Establish reliable physical contact detection for individual body regions.

Extend the projected reticle to communicate which body region the player is aiming towards.

Do not introduce limb destruction yet.

**Success criterion:** The player can deliberately aim water towards specific parts of a Withered.

### 07B — Localized Impact Reactions

Introduce simple body-region-dependent reactions.

- Head impacts cause pronounced recoil.
- Arm impacts cause localized staggering.
- Leg impacts destabilize the enemy.
- Torso impacts communicate substantial whole-body force.

Use lightweight procedural movement or simple animations.

**Success criterion:** Different impact locations produce recognizable physical consequences.

### 07C — Limb Destruction

Allow sufficiently powerful impacts to break individual wooden body parts.

- Detachable arms.
- Detachable legs.
- Breakable head.
- Directional wooden fragmentation.
- Appropriate cracking and splintering feedback.

Reuse existing destruction infrastructure wherever possible.

Preserve bounded debris counts and inexpensive collision behaviour.

**Success criterion:** Powerful, accurately directed water attacks visibly dismantle Withered.

### 07D — Anatomical Combat States

Introduce simple behavioural consequences for lost body parts.

Potential states:

- Missing arm: reduced offensive capability.
- Missing leg: compromised movement and balance.
- Missing both legs: collapse or limited crawling.
- Destroyed head: fatal collapse.

Keep the number of states manageable.

Avoid a complex animation framework or unique animations for every possible combination of missing limbs.

**Success criterion:** Anatomical targeting creates meaningful tactical decisions rather than purely cosmetic destruction.

### 07E — Combat Balance & Readability

Evaluate the complete anatomical combat system.

- Enemy durability.
- Limb destruction thresholds.
- Tactical targeting decisions.
- Enemy attack readability.
- Combat pacing.
- Performance during multiple-enemy encounters.
- Consistency between physical impacts and enemy reactions.

**Success criterion:** Anatomical destruction rewards precision and mastery without making ordinary combat unnecessarily complicated.

---

## Implementation workflow

For every task:

- Inspect and reuse existing systems.
- Implement only the authorized task.
- Preserve unrelated changes.
- Maintain recoverable checkpoints.
- Perform focused, proportionate validation.
- Provide a concise completion report.
- Stop and await human playtest approval.

Do not automatically proceed to the next task.

Do not commit or push.