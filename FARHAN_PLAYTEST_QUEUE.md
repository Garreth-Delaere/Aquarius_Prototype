# Farhan Playtest Queue

## 03D.1 feedback

- Water remains too powerful and gathers momentum too quickly.
- Slower movement should communicate greater weight and improve precision.
- Water appearance and game-feel feedback remain insufficient.
- Slow movement can incorrectly sustain a long water tail.
- Scroll sensitivity is too high.

## Deferred

- **03D.2 — Dynamic tail length regression:** restore speed-dependent extension and compact slow movement.
- **03D.3 — Scroll sensitivity:** reduce excessive depth adjustment sensitivity while preserving gradual acceleration.
- **03D.4A — Water Visual Smoothness:** investigate held-water stutter, update timing, tail sampling, droplet spacing and ring continuity.
- **03D.4B — Momentum readability and game feel:** represent actual momentum through water motion, spray, foam and sound.
- **04A — Enemy population:** author additional standard Withered, not only a higher encounter cap.
- **04B — Enemy ragdoll:** add weightier tumble, collision and recovery reactions.
- **Companion 01A — Umi behaviour:** improve positioning, orientation and environmental awareness.
- **Companion 01B — Withered aggression:** explore Withered targeting Umi and player, without escort-failure conditions.

## Production roadmap

### Phase C.3 playtest feedback

- Camera smoothing feels slightly too heavy, and Withered health is excessive.
- Moderate movement extends the water tail too far. Slow water should resemble a compact raindrop with a tiny trailing tip.
- Depth is hard to judge, water becomes hard to see against the night sky, and deliberately hitting Withered is difficult.

### High-priority follow-ups before Phase D

- **C.3 — Physical tuning:** implemented, awaiting formal human approval.
- **C.4A — Experimental water shader:** human-approved on 28 December 2026. Preserve WaterSilhouette. The original material reference remains in `.checkpoints/PhaseC4A/before/Valley01.unity`.
- **C.4B.1 — Dynamic ground shadows (Human-evaluated, insufficient):** nearly invisible during playtesting and insufficient for depth. Disabled in Valley01. Implementation preserved in `.checkpoints/PhaseC4B1/after`.
- **C.4B.2A — Ground position indicator (Awaiting Human Playtest):** light-blue terrain-sampled outline below the physical head. Check depth readability and uneven terrain. Recovery: `.checkpoints/PhaseC4B2/A-ground`.
- **C.4B.2B — Off-screen position indicator (Awaiting Human Playtest):** peripheral chevron for the physical head with behind-camera direction and a re-entry margin. Recovery: `.checkpoints/PhaseC4B2/B-offscreen`.
- **C.4B.2 Revision 01 — Indicator reliability (Human-approved for continued development):** the ground ring is effective on terrain but still disappears over ponds. Defer pond projection to E.1. Recovery: `.checkpoints/PhaseC4B2Revision01/before`.
- **C.4B.2 Revision 02 — Depth-projected ground ring (Human-approved):** contributes significantly to spatial awareness. Preserve the approved projection. The environmental water overhaul remains E.1. Recovery: `.checkpoints/PhaseC4B2Revision02/before`.
- **C.4B.3 — Additional spatial feedback:** investigate if needed.
- **C.5A — Contact forgiveness:** inspect swept contact, test modest combat-only forgiveness and investigate glancing impacts.
  - **C.5A.1 — Physical contact reliability (Human-evaluated):** actual trajectory history improved technical detection, with no noticeable combat accuracy improvement in playtest. Retain the implementation. Recovery: `.checkpoints/PhaseC5A1/before`.
  - **C.5A.2 — Glancing impacts (Implemented, individual contribution unestablished):** after a direct miss, allow a 0.14 m combat-only margin for unobstructed recent sweeps moving at least 6 m/s, at 35% damage and knockback. Recovery: `.checkpoints/PhaseC5A2/before`.
  - **C.5A.3 — Water weight and physical presence (Human-approved for continued development):** Valley01 lowers the guide and follower speed ceilings by 25% and the follower gains and depth acceleration by 20%. The physical droplet radius is 0.08887 m at 160 droplets per draw. Recovery: `.checkpoints/PhaseC5A3/before`, `A-weight` and `B-radius`.
- **C.5B.1 — Soft camera lock (Awaiting Human Playtest of Revision 07):** automatic combat entry is implemented. Revision 07 addresses abrupt release after target defeat.
  - **Revision 01 — Camera lock activation (Human-rejected):** pursuit-based acquisition and timed recentering did not produce the desired lock. Recovery: `.checkpoints/PhaseC5B1Revision01/after`.
  - **Revision 02 — Simplified manual soft lock (Human-rejected):** camera padding did not provide independent visible aiming. Recovery: `.checkpoints/PhaseC5B1Revision02/after`.
  - **Revision 03 — Camera lock and independent aiming (Human-approved):** LMB selects/releases a visible Withered. While locked, the mouse moves the sphere along a shared acquisition, melt and held-water aiming ray. Scroll places the sphere at the requested held-water depth. Camera tracking yields at the viewport edge so it cannot change the aim ray by itself. Recovery: `.checkpoints/PhaseC5B1Revision03/before`.
  - **Revision 04A — Smooth release (Human-approved):** camera eases to the live aim over 250 ms on manual unlock and target loss. Existing held water stays on the centred guide until release and reacquisition. Recovery: `.checkpoints/PhaseC5B1Revision04/A-release`.
  - **Revision 04B — Lock brackets (Human-approved):** four pale blue curved torso brackets contract on acquisition, breathe subtly and fade on release. The mesh depth-tests against scenery and checks line of sight. Recovery: `.checkpoints/PhaseC5B1Revision04/B-brackets`.
  - **Revision 05A — Target succession (Human-approved):** on defeat, select the closest visible Withered in the viewport within 20 m and 40° of camera forward. Keep independent aim and crossfade the brackets. Manual unlock and other loss conditions use smooth release. Recovery: `.checkpoints/PhaseC5B1Revision05/A-succession`.
  - **Revision 05B — Angular breakaway (Human-approved):** release if a living target moves beyond 65° from camera forward. Leave the lock off afterwards. Recovery: `.checkpoints/PhaseC5B1Revision05/B-breakaway`.
  - **Revision 06 — Automatic combat engagement (Implemented):** Valley01 locks the nearest eligible Withered actively moving to engage or attacking in its authored pursuit area. The pursuit area preserves manual opt-out through temporary gaps. A new authored engagement or leaving the area rearms automatic lock. LMB remains the manual override. Recovery: `.checkpoints/PhaseC5B1Revision06/before`.
  - **Revision 07 — Gentler camera release (Awaiting Human Playtest):** sample the displayed pose at release start and use a 500 ms ease with zero speed and acceleration at both endpoints. Keep the live aim and held-water guide independent throughout. Recovery: `.checkpoints/CameraReleaseAndOffensiveMomentum/A-before` and `A-release`.
- **C.5B.2 — Predictive physical trajectory assistance:** reassess after the camera-lock experiment. If still needed, prioritize depth correction, retain player-generated momentum and respect deliberate redirection.
- **C.5B.3 — Natural first-person attention:** explore human-like visual attention while preserving first-person immersion and player agency.
  - **C.5B.3A — Camera stability (Awaiting Human Playtest):** brief obstruction, range excursions and pursuit-area exits no longer immediately release the lock. The 65° breakaway now requires a lateral or rearward water launch. One acceleration-limited camera path brakes at viewport limits and carries its velocity into release. Recovery: `.checkpoints/PhaseC5B3A/before`.
  - **C.5B.3B — Natural shared framing and focus retention (Awaiting Human Playtest):** camera frames one Withered and a representative sample of the held water, with 35% water weighting when they compete for space and a 62% comfort region. Acquisition stays at 20 m. Retention is 35 m with 33 m recovery and 0.65 s grace. Existing combat locks may persist through a camera-only retreat margin outside authored pursuit bounds. Recovery: `.checkpoints/PhaseC5B3B/before`, `A-framing` and `B-retention`.
  - **C.5B.3B Revision 01 — Enemy-centred shared framing (Awaiting Human Playtest):** the Withered stays the centring target. Held water begins influencing framing at 72% of the enemy-centred viewport half-width or half-height. Correction builds towards the edge and caps at 12°, with a tighter cap for narrow views. Assistance fades for water too far outside the viewport to frame usefully. Retention distances carry forward from C.5B.3B. Recovery: `.checkpoints/PhaseC5B3BRevision01`.
  - **CombatLab01 — Combat practice scene (Awaiting Human Playtest):** one standard Withered in the single arena and three in the crowd arena. A replacement or full wave spawns three seconds after the last defeat in its arena. F1 enters single, F2 enters crowd, F3 returns to prep, and R resets the session. The isolated scene reuses Valley01 gameplay settings, nine infinite water sources and bounded remains. The editor’s **Aquarius → Build Combat Lab from Valley01** command refreshes serialized settings from the current saved Valley01 scene. Recovery: `.checkpoints/CombatLab01`.
  - **C.5B.3C — Smooth attention transfer between enemies:** deferred.
  - **C.5B.3D — Multiple-enemy awareness and collective framing:** deferred.
- **C.5C — Momentum and damage cap:** evaluate whether lateral and rotational swings can outperform scroll thrusts through physical behaviour.
  - **C.5C.1 — Minimum offensive momentum (Awaiting Human Playtest):** sprinting with held water could score damage. Direct and glancing controlled droplets now require 80 earned momentum units. Credit requires deliberate angular/depth movement and locomotion-discounted physical motion, and falls as the water settles. Existing contact thresholds and damage curves still apply. Recovery: `.checkpoints/CameraReleaseAndOffensiveMomentum/B-before` and `B-offense`.
- **C.5D — Physical follow-through:** research chained swings.
- **C.6 — Optional decoupled controls:** experiment with independent camera and water input while retaining the approved controller.

### Approved design direction — 28 December 2026

Lateral swings feel satisfying but miss too often. Improve spatial feedback, collision forgiveness and deliberate trajectory execution to raise the skill floor while retaining expressive physical control. Keep directed attacks, automatic strikes and strong target locking suspended.

For later world and onboarding work, remove the scripted nightfall transition and populate the valley before arrival. The player witnesses Withered feeding on a deceased spirit, understands their hunger for magical water and the danger to Umi, then jumps into an elevated sanctuary lake. Geography keeps the lake safe and gives the player a vantage point to plan the journey to the fountain. Preserve combat, creative traversal, defence and evasion as valid approaches.

### Phases D–G

- **Phase D — Combat and living creatures:** D.1 ragdoll, tumbling and recovery. D.2 water, enemy and impact audio. D.3 momentum readability, polish and movement smoothness. D.4 scarier Withered models and animations, using Garreth's references. D.5 population, ambient behaviour, awareness and engagement. D.6 Umi positioning, evasion and enemy targeting.
- **Phase E — World and artistic direction:** E.1 elevated sanctuary and valley geography. E.2 traversal and encounters. E.3 environmental storytelling and navigation. E.4 graphics, lighting, materials and atmosphere.
  - **E.1 environmental water:** replace walkable pond surfaces with genuine bodies of water. Support shallow wading, eventually deep-water swimming, and water entry, exit and surface feedback. Project water position indicators onto pond surfaces while preserving water acquisition and manipulation.
- **Phase F — Onboarding redesign:** F.1 teach bending through environmental challenges. F.2 deceased spirit encounter. F.3 transition into the sanctuary and inhabited valley.
- **Phase G — Presentation and polish:** G.1 UI/UX and identity. G.2 settings and accessibility. G.3 final playtesting and optimization.

### Banked research

- Velocity-dependent dispersion, contextual combat intent, awareness as an assistance signal, input forgiveness and soft targeting references. Aggression alone must never trigger assistance.
- Withered inhabiting the world independently: wandering, attempting fountain climbs, feeding on deceased spirits, investigating disturbances and fighting amongst themselves.
- Rocket League-inspired position cues, independent camera and water controls, and coherent environmental and manipulated water visuals.
- Graphics research: procedural noise, normal maps, roughness, ambient occlusion, HDRI skies, soft shadows, reflections, subsurface scattering, particles, volumetric lighting, motion blur and colour grading. Revisit timing alongside scarier models and sound.
- If nighttime ground cues need a clearer lighting rationale, prefer testing a bright full moon before shifting the valley to dusk. The current lighting schedule is unchanged for the shadow playtest.

Carry forward movement comfort, sprint-related held-water stuttering and sharp tail edges as unresolved playtest feedback.
