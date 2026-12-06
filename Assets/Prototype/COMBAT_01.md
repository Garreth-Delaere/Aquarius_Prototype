# Combat 01 — Fundamental interaction

Implemented for human playtest approval. Combat 02 has not begun. Open **Assets/Scenes/Valley01.unity** and reload the scene before testing. Unity 6000.3.26f1, existing render pipeline and input setup retained. No commits or pushes.

## Playtest

- During the rescued spirit's introduction, tap Space for the next line, hold Space for one second to skip that conversation, or press Enter to skip the whole introduction and power transfer. Enter grants powers and sends the spirit to his existing waiting point outside the rescue room. It does not move the player, grant the gourd, or complete traversal lessons. Ordinary-water education still follows.
- Route crystals are hidden before acquiring powers, then appear with a short scale/glow transition. The always-lit pre-rescue guides remain. The obsolete bottom-right water hint is removed; learned controls and instructional cards remain.
- Complete the freeform spire ascent. Approach the gourd and cave mouth from the last landing, walk through the exit, leap into the lake, and walk out. Try the sides of the passage and repeat after resetting.
- The two regular fire ghouls are near the replenishing **Contested spring**, around world (19, 1.18, -3) and (21, 1.18, -5.7). Try stationary water, slow pushes and fast sweeps. Liquid causes displacement, not damage, and contact does not spend water.
- Shape water across one or both enemies, then click LMB. Only the advancing freeze front hurts them. An enemy in the still-liquid portion survives until that portion freezes. Completed ice blocks pursuit but causes no passive damage. Try barricades and escaping; combat does not gate progression.
- Freeze defeats extinguish flames immediately, give a short recoil/collapse, steam, bass/crystalline audio, brief hitstop and temporary ash. R restores the encounter. Test ordinary sculpting, freezing, melting, gourd use and movement as well.

## Settings

Select either enemy under the existing valley encounter hierarchy; adjust its **Fire Ghoul** component. Both enemies have independent values.

| Parameter | Initial value | Effect |
| --- | ---: | --- |
| Water Sample Interval | 0.033 s | Contact sampling frequency; not per-droplet physics queries |
| Stationary Speed | 0.6 m/s | Motion below this does not push |
| Velocity Transfer | 0.9 | Actual contact velocity transferred to recoil |
| Maximum Water Knockback | 9 m/s | Horizontal target-speed cap |
| Knockback Deceleration | 7 m/s² | How quickly recoil settles |
| Strong Water Speed | 8 m/s | Splash/audio strength calibration |
| Contacts For Full Push | 4 | Small contact-density ramp; saturates instead of stacking |
| Maximum Water Lift / Vertical Transfer | 3.5 m/s / 0.4 | Bounded upward response |
| Liquid Contact Padding | 0.12 m | Contact tolerance around the enemy capsule |
| Impact Cooldown | 0.22 s | Suppresses repeated splashes for the same contact |
| Freezing Damage / Health | 2 / 2 | One new freeze contact defeats a regular ghoul |
| Freeze Contact Padding | 0.15 m | Tolerance around newly committed freezing samples |
| Ash Lifetime | 25 s | Duration of defeat residue |

On the player, **Water Game Feel** exposes Hitstop Duration (0.045 s), Camera Impulse (0.055 m base; freeze uses 65%), Impact Volume (0.65), and Freezing Feedback Cooldown (0.08 s). Liquid pushes do not add camera shake or hitstop. The cooldown coalesces sound/hitstop from closely coincident freeze kills; particles remain bounded by the shared pool.

**Cavern Rescue Onboarding** exposes Dialogue Skip Hold Time (1 s) and the existing outside-rescue transform assigned to Introduction Waiting Point. **Cave Crystal Guidance** exposes its existing activation fade and Appearance Overshoot (0.14). Ordinary water forces, steering, ice geometry, traction, capacities and keybindings have not been retuned.

## Implementation and confirmed exit cause

The recurring rock was not caused by progression activating a wall. The old valley cliff-rim mesh intruded into the right-hand exit approach. Centerline movement could pass underneath its single-sided surface; edge-lane capsule checks exposed the intersection. Earlier repairs to cave shells did not address this terrain mesh.

The fix trims bounded clearance out of derivative meshes of the affected cave surfaces and the high cliff rim. It replaces the prior broad-floor/lip patches with one shared static render/collision mesh: a gently joined approach, open side arrival from the spire, and an enclosed exit tunnel. The spire arrival stays open above and to its right so the ascending ice does not hit an artificial wall or roof before reaching the landing. The enclosed portion starts farther towards the mouth. The high-terrain cut starts at world height 15 m, preserving the lake bed and its collider identity. No runtime geometry switching or recovery teleport was introduced.

Modified runtime scripts:

- **WaterStream.cs:** short-lived incoming collision velocity history, allocation-free averaged liquid contact query, and a freezing event emitted only after a new progressive section is accepted. No change to water forces or resource accounting.
- **FireGhoul.cs:** sampled aggregate recoil, progressive-front damage, rapid defeat and reset. The existing lightweight pursuit remains.
- **WaterGameFeel.cs:** pooled water-push/freeze feedback, generated audio and bounded/coalesced hitstop; optional sound observer used by isolated evidence capture.
- **CavernRescueOnboarding.cs**, **SpiritPowerSharing.cs**, **AdventureDialoguePresentation.cs:** held-Space conversation skip and complete Enter introduction skip with input protection.
- **CaveCrystalGuidance.cs:** hidden pre-power route renderers and magical appearance.
- **StreamManipulator.cs:** remove the superseded contextual box only.

Scene: **Valley01.unity**. New derivative meshes: **Assets/Prototype/Combat01/**. Editor authoring/validation utilities: **Combat01Builder.cs**, **Combat01Validation.cs**. PillarCourse and unrelated scene records are preserved; the delivery audit is in Builds/Combat01/preservation-audit.json. The pre-change checkpoint is .checkpoints/Combat01/before.zip.

## Validation and evidence

Automated checks run in an isolated project, followed by a repeat against the merged delivery scene:

- Dialogue, skipping, progression and reset at 30, 60 and 144 Hz; one power acquisition, no accidental jump, no gourd grant or traversal completion.
- Full-capsule clearance along three exit lanes sampled every 0.5 m; four actual walking lanes; shared render/collision geometry; no activation/collision changes on spire completion.
- Stationary / 1.6 / 12 m/s contact fixtures: 0 / 0.424 / 4.153 m horizontal displacement over 35 simulated frames. These are controlled contact tests, not measurements of freehand gesture speed. No health loss or water loss. Collision incoming velocity survives the collision projection.
- Actual progressive-front timing: two regulars defeated at different advances (14 and 34); not on LMB press. One hit each; all 160 units retained and recoverable by melting. Old frozen ice obstructs pursuit without damage. Enemy reset restores flames, health, collision and counters.
- Existing rescue dialogue/power transfer, actual-control lake-to-Fountain replay, failed-jump walk-out to replenishing water, arranged-shape spire ascent using actual motor collision, jump buffer/coyote checks, LMB melting feedback and safe lake landings.

Recording: **Builds/Combat01/combat-scripted.mp4**. Slow/fast portions use the existing liquid simulation with scripted guide motion; freeze formations are arranged fixtures. Pursuit is paused for readability. The MP4 uses the actual generated combat clips mixed from recorded feedback events; it is not microphone capture or a complete ambient mix. PlayMode verifies single and multi-enemy defeats and actual hitstop. This does not establish human freehand usability.

The historical GameFeel01Validation.StageB expects liquid damage and water expenditure, which are deliberately superseded by this brief; it is not an applicable regression contract. Archived Frozone construction remains outside the active design. Existing baseline sandbox missing references are not repaired by this iteration.

## Performance and limitations

Two enemies sample contacts approximately 30 times per second. Each sample scans existing liquid records with cheap broad rejection before segment distance checks. There are no added physics queries or effects per droplet, no new fluid simulation, and no new gameplay water. New-freeze contact checks inspect only accepted samples and a connecting segment. Shared feedback pools cap decorative steam/splash at 256 particles and shards at 32. The exit mesh is static; no continual collision rebuilding occurs there.

These are structural cost controls, not a measured FPS guarantee. Existing liquid simulation and procedural ice remain potential costs; profile with the intended playtest hardware. Compact recoil parameters, encounter fairness and feel still require human approval.

Freeze contact uses new water-sample segments and capsule tolerance, not the full width of every visible ice triangle. Very broad edges may look like a hit without satisfying contact; tune padding cautiously. Pursuit has no pathfinding or attacks. Knockback can push enemies off terrain; R resets them. No enemy variation, player combat damage/death/revival, or Fountain resolution has been added.

## Next, only after approval

1. **Combat 02 — Threat and Survival:** attacks/anticipation, player combat damage/death, spirit revival at elevated valley entrance, repeatable cliff-leap encounter loop.
2. **Combat 03 — Enemy Variation:** small fast fragile enemies; large resistant enemies; ranged fire and ice cover.
3. **Combat 04 — Valley Encounters:** placement, contested water, pressure/recovery and combat/traversal balancing.

Stop for human playtest approval. No automatic progression to Combat 02.
