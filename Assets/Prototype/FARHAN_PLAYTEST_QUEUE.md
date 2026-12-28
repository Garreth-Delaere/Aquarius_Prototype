# Farhan playtest development queue

Task 01 implemented; awaiting human playtest approval. Tasks 02–10 and additional suggested mechanics are recorded below, not authorized or begun. Current implementation: [Task 01 report](FARHAN_TASK_01.md). Existing queued features remain banked.

## Supplied evaluation and queue

Aquarius — Playtest Evaluation & Development Brief
Source: Farhan's playtest — 23 December 2026
Objective: Improve mechanical reliability, combat engagement, game feel and player guidance without another major overhaul.
1. Playtest conclusions
The waterbending system allows for creative expression, but the surrounding gameplay does not sufficiently reward it.

Two particularly interesting observations:
- Farhan naturally started performing 360-degree water swings, demonstrating a desire to experiment with momentum.
- He preferred constructing ice paths up rock formations rather than following conventional walking routes.
Both behaviours support our intended waterbending fantasy. However, the following observation reveals a fundamental combat balancing problem:
“Right now I'm holding right click and scrolling and I win.”

We need to reward expressive waterbending rather than make it technically possible but practically unnecessary.
2. Updated implementation queue
Implement each task separately. Await human playtest approval before continuing to the next.
Task	Implementation	Priority	Estimated difficulty
01	Water integrity and collision bugs	Critical	Medium–High
02	Freeze controls and environmental interactions	High	Low–Medium
03	Combat responsiveness and momentum balancing	Critical	Medium–High
04	Enemy population and encounter difficulty	High	Medium
05	Movement and camera comfort	High	Low
06	Momentum dissipation refinements	Medium	Medium
07	Audio and sensory feedback	High	Medium
08	Onboarding redesign	Critical	Medium–High
09	Valley navigation and water-driven progression	Critical	Medium–High
10	Enemy physicality and ragdoll improvements	Medium	Medium–High
Difficulty estimates are provisional and should be reassessed against the existing codebase.
Task 01 — Water Integrity & Collision Reliability
Next implementation
Before introducing additional features, resolve the recurring problems with water getting stuck, tearing apart and taking on unnatural shapes.
A. Stranded water droplets
Observed problem:
Individual droplets become caught on environmental geometry while the rest of the water body continues moving. This produces visually broken and overstretched water shapes.

Investigate the distinction between:
- Physically obstructed droplets.
- Droplets failing to recollect.
- The continuous mesh incorrectly connecting distant droplets.
Possible solutions:
- Allow genuinely stranded droplets to detach from the controlled water body and become ordinary loose water.
- Prevent the continuous renderer from connecting excessively distant clusters.
- Allow separated droplets to naturally rejoin when the player brings the water back within reach.
Do not simply teleport obstructed particles through geometry or silently destroy water resources.
B. Water shape artifacts
Investigate unnatural folds, sharp edges and disconnected-looking sections during:
- Rapid directional reversals.
- Extended water sweeps.
- Fast recollection.
- Environmental collisions.
- Momentum dissipation.
Preserve the approved Continuous B appearance and current cursor-following controller. We are fixing unreliable behaviour, not redesigning the entire simulation.
C. Indefinite particle emission
Farhan reported a particle effect repeatedly triggering near ground level while pressing against a wall.

Reproduce and identify the responsible emitter before modifying it.

Particle emission should respond to genuine events rather than continuously retriggering from persistent contact.
Acceptance criteria
- Water can be swept around rocks without permanently tearing its shape.
- Stranded droplets are handled predictably.
- Physical water accounting remains correct.
- Ordinary bending, combat, freezing and melting remain functional.
- No indefinite particle emission during stationary wall contact.
- No noticeable additional input latency or unnecessary performance cost.
Implement only Task 01 for now.
Subsequent tasks — Recorded, not yet authorized
Task 02 — Controls & Environmental Interactions
- Return freezing and contextual melting to LMB, now that combat no longer requires clicking.
- Update the existing control instructions accordingly.
- Improve feedback communicating that ice gradually melts.
- Ensure movable environmental objects remain responsive to repeated water impacts.
A world object that responds once but subsequently becomes unresponsive breaks the player's expectation of physical consistency.
Task 03 — Combat Responsiveness & Balancing
The current combat system is too easily exploited through repeated scrolling.

We want three distinguishable levels of engagement:
Weak
Low-momentum manipulation

Minor damage, small displacement and continuous flowing attacks while maintaining target focus.Moderate
Deliberate water swings

Meaningful damage, recoil and opportunities to knock enemies down.Powerful
Energetic, controlled waterbending

Significant knockback, satisfying impacts and greater destructive potential.
Retain previously discussed low-momentum attack repetition, physical follow-through and momentum transfer between successive enemies.

Investigate why repetitive depth scrolling is disproportionately effective before adjusting damage or imposing restrictions.

Expressive mouse gestures and broad sweeping motions should offer meaningful advantages, without making scrolling ineffective for legitimate combat.
Task 04 — Enemy Population & Encounter Difficulty
- Increase the number of standard Withered available during playtesting.
- Preserve the approved combination of combat encounters and quieter traversal stretches.
- Make enemies sufficiently threatening to incentivize knockback, positioning, dodging and environmental manipulation.
- Investigate whether enemy knockback against the player could create more interesting positional challenges.
Do not introduce additional enemy variants yet. The standard Withered remains our primary balancing reference.
Task 05 — Movement & Camera Comfort
- Reduce exaggerated head bobbing, particularly rotational and horizontal movement.
- Synchronize walking animations, camera movement and footsteps with actual movement cadence.
- Preserve satisfying sprinting, jumping and landing feedback.
The objective is physical immersion rather than exaggerated cartoon movement.
Task 06 — Momentum Dissipation Refinements
Farhan found the first revolution too large and the repetitive pattern too recognizable.

This partially conflicts with our previous positive internal feedback. Therefore:
- Preserve the currently approved dissipation implementation.
- Experiment with slightly smaller initial revolutions.
- Investigate more varied three-dimensional circulation based on incoming movement.
- Avoid introducing abrupt turns, vertical bobbing or artificial randomness.
- Make alternatives independently configurable for comparative playtesting.
No new water controller overhaul.
Task 07 — Audio & Sensory Feedback
- Increase cave footstep audibility.
- Improve surface-specific footsteps and their timing.
- Add spatialized sounds where waterfalls enter ponds.
- Improve water splash feedback when landing in ponds.
- Improve water movement sounds according to physical intensity.
- Reassess excessive, repetitive or unpleasant sound effects.
- Strengthen the contrast between weak, moderate and powerful impacts.
Eventually, players should be able to hear the momentum they are building without needing to look directly at the water.
Task 08 — Onboarding Redesign
The onboarding has accumulated too many incremental additions and needs to be reassessed as a complete experience.

Focus on learning through action rather than explanation.

Proposed progression:
Movement

Learn ordinary traversal through natural obstacles.

Water manipulation

Acquire, guide and adjust water depth.

Physical interaction

Discover momentum by displacing objects and breaking a cracked rock.

Ice construction

Freeze, traverse, observe melting and recover water.

Independent application

Combine the learned mechanics without explicit solution hints.


Reassess the existing cavern before adding further rooms or dialogue.
Task 09 — Valley Navigation & Water-Driven Progression
Two important pieces of feedback:
“I have no idea where I'm going.”

“You give me power with freedom, but there's too much freedom.”

We should retain expressive freedom in how players overcome challenges, while improving clarity regarding what they are trying to accomplish.
- Establish water sources as recognizable intermediate destinations.
- Improve lighting, environmental composition and trail readability.
- Give players reasons to move between ponds.
- Create spaces where water availability influences decision-making.
- Preserve creative ice-climbing alternatives.
- Investigate healing at water sources as a potential incentive for returning to them.
The player should be able to identify their next objective without necessarily knowing how to reach it.
Task 10 — Enemy Physicality
- Improve ragdoll-like reactions to strong impacts.
- Make enemies stumble, lose balance and recover more naturally.
- Provide more satisfying opportunities to knock enemies into environmental objects.
- Preserve enemy weight and avoid excessive uncontrolled physics simulation.
Additional banked ideas
These are playtester suggestions requiring separate design evaluation, not approved implementations.
Idea	Potential value	Difficulty
Healing at water sources	Resource-driven progression and recovery	Low–Medium
Throwable ice shards	Offensive use of frozen water	Medium
Wall jumping	Expanded traversal expression	Medium
Offensive splash/AOE when landing in water	Connects traversal and combat	Medium
Enemy water-based knockback	Positional combat challenges	Medium–High
Rewarding full rotational water swings	Skill expression and momentum management	Medium
Clarify the intended damage interaction of landing splashes before implementation.

Previously banked systems, including the gourd, anatomical destruction, improved Umi behaviour, art direction and advanced audiovisual momentum feedback, remain in the development roadmap.
Development philosophy
We have spent considerable time refining the waterbending mechanic in isolation. We must now increasingly evaluate it through the situations in which players use it.

The goal is not merely to make water satisfying to move. It is to create satisfying reasons to move water.

Preserve approved implementations, keep settings accessible, avoid unnecessary architectural complexity, bound performance costs and proceed one task at a time.

Begin with Task 01 only, create a recoverable checkpoint, document findings and validation, and await human playtest approval.

I've distinguished Farhan's proposed mechanics from confirmed problems to avoid unnecessary scope expansion. This queue is recorded here for handover; I couldn't locate an existing Aquarius project page in Notion, so I haven't created a duplicate project record there.
# Task 02 — Controls & Environmental Interactions (approved)

- Restore LMB as the freeze/melt action while retaining hold-RMB grasp and aim-driven combat.
- Make gradual ice deterioration more readable through its existing physical volume/tint change.
- Verify repeated meaningful impacts remain available on the onboarding movable rock without enabling passive overlap force.
- Human-approved; preserve this implementation.

# Task 03 subdivisions (queued)

- **03A — Target retention & continuous weak attacks:** implemented, awaiting approval.
- **03B — Physical momentum balancing and scroll-only dominant strategy:** implemented, awaiting approval.
- **03B.1 — Locomotion independence, health, and population:** implemented, awaiting approval.
- **03B.2 — Earned momentum:** implemented, awaiting approval.
- **03C — Combat flow, energetic follow-through, acceleration space and momentum continuity between targets:** implemented, awaiting approval.
- **04A — Actual enemy population:** pending; author additional standard Withered beyond the current 16-object pool.
- **04B — Enemy physicality and ragdoll:** pending; directional stumbling, bounded tumble/ragdoll, terrain collisions, recovery, and separate displacement/damage.

