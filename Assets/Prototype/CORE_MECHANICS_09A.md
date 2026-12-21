# Core Mechanics09A — target lock and gesture combat

Historical report. Superseded by [Core09B Revision](CORE_MECHANICS_09B_REVISION.md): independent mouse look restored; unified manual water guide, camera-only target lock, scroll depth and definitive Continuous B. Prior activation/comparison menus and generated attack curves are archived. The horizontal/adaptive camera experiment is rejected.


Current control experiment: [Core09B](CORE_MECHANICS_09B.md). Optional horizontal manipulation/adaptive pitch extends this approved controller; disable HorizontalWaterControl to restore09A. Historical09A report below.

Current correction: [activation repair, contextual E shove and banked gourd](CORE09A_ACTIVATION_FIX.md). Use E for interaction/shove; portable storage is banked. The selector now repairs a missing/disabled component. Historical initial implementation report below.

Implemented as a reversible Valley01 experiment, awaiting human playtesting. Approved Variant B is active. No subsequent roadmap work, commit or push.

## Playtest controls

| Input | Active Valley01 behaviour |
| --- | --- |
| RMB press | Acquire source/loose water; press again to release. No button needs to remain held. |
| LMB press | Select an aimed Withered while controlling water; press again to disengage. |
| Mouse, unlocked | Original camera and freeform water guidance. |
| Horizontal mouse swipe, locked | Initiate a curved water sweep; direction changes the approach side and intensity changes physical momentum. |
| F press | Complete progressive freezing of controlled water, otherwise melt aimed ice. |
| Scroll, unlocked | Existing water depth adjustment. |
| V | Existing physical shove, moved from F to resolve the conflict. No cooldown or shove behaviour changes. |
| Q / E | Existing gourd draw / refill-return and contextual E interactions. Q-drawn water remains controlled after Q is released. |
| WASD, Space, Shift combinations | Existing movement, jumping, sprinting and directional dodging. |

Ctrl no longer locks the camera during the active experiment; it retains ordinary crouching. Dialogue guards, cursor capture, death and reset handling remain. LMB does not freeze water or launch an automatic attack. Failed acquisition does not latch onto a future source. Selection requires already controlled water.

Open Valley01; hold Enter for one second to skip onboarding if desired. Acquire water, aim at a Withered, tap LMB and swipe horizontally. Test gentle sweeps, energetic sweeps, reversals, waiting without gesturing, moving/dodging while locked, F restraint and immediate LMB disengagement. Normal freeform bending is available whenever no opponent is selected. PillarCourse's existing controls remain unchanged.

## Architecture and behaviour

`TargetDirectedBending` is one optional player component. It handles selection, a small scalar gesture accumulator and the current guidance curve. It reads enemy state; it has no damage, launch, resource-spending or teleport API. The existing WaterStream remains the only water simulation. Existing collisions, incoming-water identities and accumulated impacts still determine whether and how an enemy reacts.

Selection uses the existing camera direction with a small sphere-cast tolerance and an obstruction check. A restrained cyan bracket/LOCK label identifies the selected opponent. No automatic switching or cycling. Target loss occurs on LMB release, water release/freezing, defeat, invalidation, excessive distance, input blocking or reset. Brief obstruction retains selection; sustained obstruction releases it. Physical water always respects terrain, including while a target is retained behind an obstruction.

FirstPersonLook suppresses ordinary mouse look only while a target is selected. Smooth tracking updates yaw and pitch with bounded angular speed, including when enemies are launched. FOV and existing movement presentation remain. On disengagement, the current orientation is retained and ordinary raw mouse look resumes without accumulated pointer motion.

Horizontal displacement, velocity, duration and vertical contamination distinguish deliberate swipes from incidental motion. Input deltas are accumulated as displacement, not multiplied by frame time; velocity is displacement/time. Sensitivity and maximum input speed/intensity are bounded. Small alternating jitter resets the directional accumulation. A gesture arms again after a direction change or a brief quiet interval. Sustained movement is not repeatedly interpreted as new attacks. No recognizer allocations, elaborate patterns or separate attack button.

A recognized gesture starts a cubic curved guide from the actual current leading water position. Left-to-right approaches from the left; right-to-left approaches from the right. Curve width depends on distance and settings. The command guide accelerates along the curve; the existing guide smoothing, droplet springs/drag, inertia and swept collisions determine real motion. Destination correction is bounded, so moving enemies, obstructions and inaccurate timing can still cause misses. After the contact interval the body recollects towards the player's normal guide. A reversal can start another curve from wherever the water actually is, without resetting or teleporting it.

Gesture intensity controls guide speed and therefore real water velocity. Damage values and enemy durability are unchanged. Existing fresh-bulk thresholds, same-particle safeguards, directional rearming and temporary damage-free freezing remain. Selection alone cannot apply damage. Gentle contact does not receive a synthetic damage or launch bonus.

Scoped combat cohesion limits the guide's history to3m, concentrates the front slightly more and allows a short moving tail. During a sweep the combat catch-up setting takes priority over ordinary passive recollection, preventing the body from instantly collapsing into its resting sphere. Idle combat recollection is rapid. Unlocking restores the existing14m freeform extension and approved B distribution without rewriting serialized construction settings. All actual simulated positions remain available to freezing.

## Settings

Use **Aquarius → Core09A → Select target-directed bending**, then find **TargetDirectedBending** on Player.

| Group | Initial settings |
| --- | --- |
| Selection | Tolerance0.45m; engagement20m; release buffer3m; obstruction grace2s. |
| Camera | Responsiveness5; maximum yaw85°/s, pitch limited to70% of that rate. Existing pitch limit remains. |
| Gesture | Minimum24px; minimum80px/s; powerful1200px/s; sensitivity1; maximum intensity1; accumulation window0.3s; quiet rearm0.12s. |
| Curve | Width1.5m; curvature0.35; gentle/powerful guide speeds4.5/14m/s; guide acceleration20m/s². |
| Following | Destination tracking4; correction limit1.5m; contact grace0.4s. |
| Cohesion | Combat extension3m; leading concentration1.7; moving tail follow4.5m/s; idle recollection18m/s. |

Existing WaterStream response/drag and approved B tuning still govern physical following. Existing impact tuning governs contact strength and durability. Keep B selected during the initial combat evaluation to avoid mixing rendering comparisons with control feedback. No renderer, material or shader changes are included.

## Instructions and progression

Contextual cards, water lessons, H controls and the optional controls overlay use RMB toggle, F freeze/melt and V shove. Obsolete Ctrl-lock cards are suppressed while09A is active; Ctrl is described as crouch. A concise LMB/swipe card and revised nonblocking spirit advice introduce targeted gestures when Withered are present. Faster gestures are explicitly linked to harder impacts. The existing environmental shove lesson remains before waterbending and now teaches V. Full tutorial skip, narrative dialogue input protection, gourd acquisition and chapter progression remain.

## Focused validation

80 focused checks and33 actual Play Mode checks pass. The original45-check08B baseline passed before activating09A. No unresolved baseline failures were found. Final focused results and Play Mode traces are in `Builds/CoreMechanics09A/`.

Checks cover RMB acquisition/release and gourd retention; F complete freezing/melting; input protection; selection, obstruction, death/range release and camera bounds; normal jumping/dodging while locked; jitter rejection, both directions, reversals and bounded intensity at30/60/144Hz; real curved water collision, compact moving tail, launch strength and blocked misses; unchanged accumulated-impact durability, tactical restraint, long bridge walking, tutorial skip and water accounting. The Play Mode run also covers existing impact feedback, environmental destruction, fountain conclusion and scene restart.

In the arranged stationary-enemy fixture, gentle input produced roughly4.5m/s leading speed without a launch. Strong input produced roughly12.5m/s leading speed and one real bulk launch/strike. Both directions gave distinct actual water approaches. Fast water retained approximately2.9–3m of moving head/tail separation; the large wall fixture received no enemy contact or damage. These are native simulation/physics checks with scripted gestures and positions, not human freehand gameplay.

[Left approach](../../Builds/CoreMechanics09A/left-approach.png) · [Right approach](../../Builds/CoreMechanics09A/right-approach.png). These static first-person renders show scripted water sweeps, not a gameplay recording. Camera marker/HUD evaluation requires normal Play Mode.

Performance safeguards: one reusable64-hit selection buffer and64-hit visibility buffer, no per-particle targeting queries, visibility validation coalesced to once per native frame, scalar gesture state and constant-time curve evaluation. Existing water, sound, particles, corpse and prop limits remain. A1000-call warmed recognition/guidance check allocated zero managed bytes and averaged approximately0.002–0.004ms/call across runs, including native visibility tests in the Editor fixture. This excludes water simulation/rendering and is not an FPS benchmark. Live group-combat performance remains for human testing.

## Recovery and limitations

For a quick freeform comparison, stop Play Mode, disable **TargetDirectedBending** on Player and start Play Mode again. B stays selected; native hold-RMB, LMB freezing/melting, F shove and Ctrl precision locking resume through the existing paths. Restart Play Mode so contextual H entries are rebuilt for that configuration.

`.checkpoints/CoreMechanics09A/before.zip` preserves the untouched incoming project. `approved-B-baseline.zip` preserves the same old source/assets/settings with only B selected in the scene and no target component. Restore archives into an isolated copy for exact comparisons. Do not overwrite unrelated work or mix old sources with the new09A scripts without removing those scoped additions; they depend on the added APIs.

This remains a prototype recognizer and assistive curve, not guaranteed aiming or pathfinding. First assess gesture thresholds, camera comfort during launches, frequent reversals, short-range/tight-space behaviour, bulk contact consistency, group awareness and perceived water weight. Other enemies and terrain may intercept water. The bounded destination correction can intentionally miss large movements. The existing B surface can still fold at tight bends and differs from ice thickness; no rendering/ice rewrite or dedicated audiovisual pass was attempted.

Modified: Valley01 (player component reference and approved B selection), StreamManipulator, FirstPersonLook, WaterStream, PlayerDefence, MechanicCues, WaterbendingEducation, WitheredEncounter; new TargetDirectedBending and three Editor helpers; README, development queue and reports. No enemy model, damage tuning, terrain, tree or water material changes.

Await human playtest approval. No subsequent roadmap tasks have begun.
