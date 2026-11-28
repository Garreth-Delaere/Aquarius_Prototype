# Game Feel Refinements and Landmark Objectives 01

Unity 6000.3.26f1; existing URP/Input System. Ice Lifecycle 02 is human approved. This iteration awaits human playtest approval. No commit/push.

Open **Aquarius > Exploration 01 > Open Valley** (`Assets/Scenes/Valley01.unity`). Only the Broken Mesa has a reward; the other two landmark challenges remain untouched.

## Tuning: previous and updated values

| Select / component | Parameter | Previous | Updated |
| --- | --- | --- | --- |
| Player / Player Fall Presentation | Shake Amplitude | 0.038 m | 0.12 m |
| Same | Shake Frequency | 5.5 | 8.5 |
| Player / First Person Head Bob | Vertical Amplitude | 0.045 m | 0.085 m |
| Same | Lateral Amplitude | 0.018 m | 0.035 m |
| Same | Walking Frequency | 2 Hz | 2.2 Hz |
| Same | Sprinting Frequency | 3.1 Hz | 3.4 Hz |
| Same | Sprint Amplitude Multiplier | 1 (previous behaviour) | 1.3 |
| Same | Blend Speed | 12 | 18 |
| Drawn water - persistent droplets / Water Stream | Wobble Speed | 0.6 Hz | 0.85 Hz |
| Same | Internal Motion Amplitude | 0 (new feature) | 0.055 m maximum target offset |
| Same | Internal Motion Speed | n/a | 1.3 Hz |
| Same | Resting Swirl Speed | 0.5 rad/s (previous constant) | 1.25 rad/s |

Camera shake still scales with downward speed, starting at 7.5 m/s and reaching full strength at 22 m/s. Landing compression, speed lines, the 0.18 m combined camera cap, ordinary-jump thresholds and independent effect toggles remain unchanged. Holding water still multiplies camera effects by 0.25. Shake and bob translate the camera through its existing sole position writer; they do not rotate aim or change the physical capsule. **Health/death from falling remain off.** Head-bob and shake enable toggles allow independent comparisons.

Water uses the existing held-particle spring/drag simulation. Three coherent per-particle sine phases add a bounded local offset and fade to 20% amplitude during fast gestures. The existing gathered-water swirl turns faster; the existing centreline wave is faster without increasing its 0.22 m amplitude. Internal motion affects actual positions, so freezing samples it, but does not move the guide, extend the trail or add/consume water. No new solver, particles, physics queries or allocations are added by this motion. Set Internal Motion Amplitude to zero to disable the added offsets; restore Wobble Speed 0.6 and Resting Swirl Speed 0.5 for the earlier idle behaviour. Head Responsiveness remains zero; sculpting response, scroll depth, release, projectiles and freeze systems are otherwise unchanged.

Ice remains at 5+25 s outdoors / 10+50 s tutorial with approved width, taper, 16 stages and two-cooks-per-frame budget.

## Destination and reward

The existing **Landmark 1 - Broken mesa** has a broad flat crown approximately 13.5 m high. Its silhouette is readable from the cave reveal; a small amber crystal and thin halo provide colour contrast on the summit. Existing northern/western ground pools and the nearby shelf pool supply endless water. No new authored route, invisible wall, permanent stair, cliff edit or source change is installed. Some ground-level viewpoints naturally occlude the reward behind the crown; it is intended to be noticed from the reveal and open valley sightlines.

**Landmark 01 - Mesa summit reward / Landmark Collectible** holds the new reusable component. Tune Collection Radius, Bob Amplitude/Frequency, Rotation Speed, Celebration Duration, Completion Text, Completion Font Size and Show Completion Indicator. Its child mesh is visual only; no physical trigger is needed. A close-range capsule-centre distance check and one line-of-sight check on close approaches detect collection.

Collection hides the idle crystal/halo, expands a short halo pulse, plays a short mono three-note chime and shows a compact completion indicator. Collection is accepted once per run. **R/player reset**, below-world reset and scene reload restore the reward; resetting stops audio, clears the pulse and count, and restores the visual pose. Existing water/construction reset policy is unchanged. There is no inventory, save-game progression, component quest, companion or crafting system.

The shared unlit materials, eight-triangle crystal, thin double-sided halo and short WAV live in **Assets/Prototype/Valley/Landmark01**. Tune colour on AmberReward/AmberHalo materials and collection sound/volume on the root Audio Source. The crystal reads as bright without a new light, bloom, transparency or particle effect. No ambient audio loop.

## Modified files and validation workflow

- Runtime: FirstPersonHeadBob.cs adds the configurable sprint amplitude multiplier; WaterStream.cs adds bounded particle motion and exposes the existing swirl speed; LandmarkCollectible.cs adds one lightweight reward component.
- Valley01.unity: selected game-feel fields and one new reward root only. Existing world geometry, source layout, ice parameters, other landmarks and project settings are preserved.
- Editor: Landmark01Builder.cs is an explicit one-time migration; Landmark01Validation.cs checks reward/reset and example traversal; LandmarkGameFeelValidation.cs measures held-water motion/coherence and fluid-step cost. No builder or validation code runs in a build.
- Documentation: this guide, current README and brainstorming checkpoint. No commit/push.

Menu: **Aquarius > Landmark 01 > Validate Reward And Traversal**. Reports and screenshots are in ignored **Builds/Landmark01Preview**. Scripted ice route examples are temporary validation fixtures, not saved solutions or prescribed player routes. Human freehand sculptability and timing must be tested separately from successful movement over deterministic test geometry.

## Ice inclination: explicitly unresolved

The earlier request to correct the **inclination of the walking deck/path** has not been implemented. The existing Side Flare changes sidewall taper only and does not satisfy that request. Keep deck inclination correction in the backlog for its own design/implementation check; this iteration does not silently change generated path slopes or waterbending rules.

## Human playtest

1. Walk/sprint in the cave and valley, then repeat while holding water. Compare Enable Head Bob and Enable Falling Shake independently. Check that aiming still feels precise and ordinary jumps remain comfortable.
2. Make a significant fall; evaluate turbulence and the unchanged landing impact. Health/death should remain disabled.
3. Hold a full water mass still, then sculpt quickly, shoot and freeze. Judge internal motion, coherence and precision; compare the three idle controls above.
4. Look for the amber summit object after the cave reveal. Try reaching it from different sides using existing water, ledge catches and temporary ice. Fall away from a failed attempt and confirm available sources remain usable.
5. Collect the reward. Confirm visible feedback/chime/indicator, no repeated collection, then R and scene restart restoration. The other two landmarks should have no new challenge or reward.
6. Compare live target-machine FPS and camera comfort. Editor CPU timings do not establish gameplay FPS or subjective satisfaction.

Stop for human approval. The next major implementation is **functional portable water storage**, immediately available for mechanical playtesting without its narrative acquisition quest. Progressive freezing follows separately. No additional environmental polish or landmark challenges during this checkpoint.


## Delivered verification and performance findings

- Two automated example routes reached the summit and collected the reward: **north approach** (ground near the northern pool, an intermediate ice landing north of the mesa, then the crown) and **west approach** (ground near the western pool, a suspended intermediate ice landing west of the mesa, then the crown). Both used two independent 160-unit frozen structures, each no longer than 14 m, real capsule movement/jumps/ledge catches, and natural lifetime clocks. Final feet were approximately (-27.98, 13.53, 9.37) and (-28.39, 13.53, 8.99), with four ledge catches each. No character position changes occurred after each ground starting placement.
- These are **deterministically arranged particle fixtures** passed through actual full source draws and FreezeHeld, not recorded freehand mouse sculpting. The reported 5.77 seconds per route is movement simulation only; draw/sculpt planning time is excluded. They demonstrate traversable geometry and alternative physical approaches; human construction precision and melting pressure still require playtesting. Neither route is saved into the playable level.
- A straight north approach using sprint/repeated jumping without water did not collect. Retreat remained controllable. This is one movement-only attempt, not proof against every possible speedrun bypass.
- Native Play Mode Update collected once, hid the idle mesh, played the audio source, rejected repeated collection, restored the reward/audio state after player reset, and restored fresh progress after scene reload. Hearing the chime and judging satisfaction remain human checks.
- Measured idle relative particle RMS speed increased from **0.0987 to 0.2622 m/s**. Maximum cloud radius was **0.243 m**, maximum centroid-to-target error **0.095 m**. All 160 droplets remained available and froze successfully. Full existing water-offset, gesture, projectile, freeze, melting, underfoot, climb-safety, tutorial, valley and falling regressions passed (12 copied regression reports).
- Short editor fluid-step CPU samples for 160 held drops overlapped: original **0.188–0.220 ms**, refined **0.194–0.210 ms**. These are small deterministic CPU samples, not full-frame timing or evidence of a speedup. Added idle math is three sine evaluations per held droplet, with no new solver, allocation or collision query. Static scene/environment cost is unchanged.
- Reward rendering adds **104 visible triangles** (8 crystal + 96 thin double-sided halo) and two shared unlit materials. The normally hidden completion pulse reuses the halo mesh/material after collection; it adds no particles, transparency, lights or physical colliders. The short mono chime plays only on collection. Proximity work is a squared-distance check while far away and one line-of-sight query only on nearby attempts. Actual target-machine FPS still needs comparison.

Comparable scene/reward views and both route step/summit screenshots, plus native and regression reports, are in **Builds/Landmark01Preview**. The saved scene's existing records changed only for water motion, head bob, falling shake and registration of the new reward root. All original world transforms/colliders, source layout, ice settings, other landmarks, sandbox and project settings were preserved. No commit/push.
