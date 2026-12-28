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

- **C.4A — Experimental water shader (Awaiting Human Playtest):** Valley01 uses the adjustable WaterSilhouette URP material for the continuous surface and droplets. Compare daytime and night-sky readability, volume and transparent overlap. The original material reference is preserved in `.checkpoints/PhaseC4A/before/Valley01.unity`.
- **C.4B — Depth perception:** investigate environmental contact cues, shading and other subtle depth cues.
- **C.5 — Subtle physical aim assistance:** investigate limited correction for intentional swings that narrowly miss. Keep assistance tied to the existing trajectory and exclude click attacks, automatic strikes, artificial acceleration, camera tracking and strong target latching.

### Phases D–G

- **Phase D — Combat experience:** ragdoll reactions, tumbling and recovery; improved water, enemy and impact audio; momentum readability and visual polish; scarier Withered models and animations; enemy population and aggression; Umi positioning, evasion and enemy targeting.
- **Phase E — World and level design.**
- **Phase F — Introductory cave and onboarding redesign.**
- **Phase G — UI/UX and final polish.**

Carry forward movement comfort, sprint-related held-water stuttering and sharp tail edges as unresolved playtest feedback.
