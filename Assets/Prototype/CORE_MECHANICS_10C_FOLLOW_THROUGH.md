# Core Mechanics 10C — Momentum and follow-through revision

Historical report, superseded by [10C Revision02 — targeting and depth](CORE_MECHANICS_10C_REVISION_02.md). LMB misses are now inert; automatic attack recollection remains. New targeting and depth tuning awaits human approval.


Implemented; awaiting human playtest approval. This supersedes the earlier 10C controller and its fixed-surface/arrival expectations. No subsequent iteration has begun.

## Controls and movement

LMB at an eligible orange Withered launches a strike using the exact current aiming ray. LMB at every other surface, in empty space or during a strike initiates recall. There is no surface-directed attack any more. Manual freeform environmental destruction remains unchanged. Existing sphere translucency/lag, camera, RMB, scroll, F, E, water quantities, tactical freezing and Continuous B are preserved.

The reported hesitation was confirmed in the previous controller: SmoothDamp converged to a fixed target, arrival or timeout recaptured the body and cleared transferred power, and a second SmoothDamp converged to rest. The revised guide accelerates along a bounded moving lead. Passing the impact plane or contacting the destination initiates a short follow-through, then velocity-based steering towards the current resting guide. It does not linger at the target. Actual swept droplet collisions remain authoritative; no droplet is moved or assigned an attack velocity directly, and no enemy damage call or multiplier was added.

Return inherits the actual leading-body velocity. Heading changes are bounded and their turn plane follows observed motion; there is no predefined circle. Clicking again preserves guide position, velocity, consumed generation age and remaining power. Remaining energy is lost through physical obstruction, slowing and finite decay. Automatic travel/return cannot generate new credit. Only quiet final settling uses SmoothDamp. Releasing water, freezing, input protection and reset still cancel safely.

The unchanged freeform sampler now retains meaningful generated momentum for 1.5 seconds, then decays gradually. Time already spent aiming counts towards that lifetime; LMB cannot restart it. Stronger new freeform manipulation can generate fresh power after automatic movement ends. Freeform spring/drag, guide history, shape, resting offset and all damage thresholds are unchanged.

## Where to tune

Stop Play Mode, reopen **Assets/Scenes/Valley01.unity**, then select **Aquarius → Core10C → Select water momentum**. Edit the serialized components on **Player** and save the scene. Changing script defaults alone does not override existing scene values.

| Component / setting | Previous | Revised |
| --- | ---: | ---: |
| WaterMomentum / Preservation Duration | 0.3 s | 1.5 s |
| WaterMomentum / Decay Rate | 2.5/s | 0.9/s |
| DirectedWaterMovement / Maximum Movement Speed | 12 m/s convergence limit | 16 m/s base strike speed |
| Guidance Responsiveness | 8, SmoothDamp response | 12 rad/s heading limit |
| Return Responsiveness | 8, SmoothDamp response | 12 rad/s heading limit and final settling response |
| Directed Acceleration | Not exposed | 80 m/s² |
| Follow Through Duration | No phase; clear power on arrival | 0.2 s |
| Directed Follower Responsiveness | Ordinary 4.5–18.225 response | Minimum 18 during attack/return only |

Target range 20 m, arrival tolerance 0.18 m, approach timeout 3 s, power scaling 1, existing physical follower speed ceiling 36 m/s and bottom-right offsets +0.9/-0.55 m remain. Response fields changed meaning: do not compare the old and new numbers as the same units. The arrival tolerance now starts follow-through instead of stopping. The timeout safely turns to return without clearing motion; it does not refresh on retarget spam. A low-energy return has a five-second safety handoff through ordinary physical following, never positional teleportation.

## Focused validation

**61 focused checks, 28 preservation checks and 32 actual Unity Play Mode regression checks passed.** The final focused run changed diagnostics/tests only after the full regression run; runtime sources were identical in both runs. Logs: `Builds/CoreMechanics10CFollowThrough/`.

The tests drive existing native manipulation inputs and real water simulation. They are scripted fixtures, not human freehand gameplay, a recording or a gameplay-FPS claim. The Play Mode suite checks actual frames/physics and chapter restart; it uses scripted positioning and narrative entry methods. Separate synthetic fixtures test sampler filtering only.

Matched clear-space enemy-point fixtures (target collision disabled to expose a missed strike's trajectory):

| Measurement | Calm | Energetic horizontal sweep |
| --- | ---: | ---: |
| Peak leading-body speed | 10.68 m/s | 32.22 m/s |
| Starts follow-through | 0.80 s | 0.35 s |
| Starts curving return | 1.00 s | 0.55 s |
| Returns to freeform | 3.50 s | 2.75 s |
| Overshoot beyond missed target plane | 3.70 m | 10.36 m |
| Stationary frames near target | 0 | 0 |
| Physical home error at handoff | 0.43 m | 0.45 m |

No instantaneous position reset occurred. Energetic recall during a real sweep changed the moving body's heading by at most about 15.5 degrees per 60 Hz frame. Mid-attack recall preserved guide position/velocity and remaining power. Generated intensity was about 0.954 initially and after 1.3 seconds of aiming, falling to 0.407 after 2.3 seconds. Actual return energy can fall sooner when physical motion loses speed or collides.

Actual standard-enemy contact speed was about 10.59 versus 29.10 m/s. Both contacts reached the existing capped 37-damage tier and registered one damage event/launch; the enemy survived. This iteration deliberately did not increase damage to amplify the movement difference. More speed is not extra damage above the established cap. A broad inserted solid barrier prevented the water crossing and dissipated remaining power.

Other checks cover eligible-enemy/surface/sky dispatch, recall during a sweep and ongoing strike, one-use generation, successive clicks without refresh, no autonomous power generation, jitter/input spikes, idle dissipation, reset, release, interruption, exact 160-unit freezing/melting, bounded allocation-free sampling and sampler fixtures at 10/30/60/144 Hz. Preservation retained camera freedom, depth control, manual ascending construction/bridge traversal, physical environmental destruction, tactical freezing, durability and Continuous B. Native Play Mode retained contextual E, tutorial skip, fountain, conclusion and restart. No unresolved current-suite failure remains. Older fixed-surface/arrival test expectations are recoverably archived, not counted as current failures.

## Human feedback and limitations

Please compare a calm LMB strike with a large sweep followed by LMB; then recall during the swing and during flight. Does the difference feel powerful through movement alone? Does the curved return feel fluid and quick enough? Does aiming after a sweep leave enough time to strike? Can you resume precise construction comfortably?

Strong misses now overshoot substantially in open space; judge whether that arc is satisfying or too wide. Moving targets can evade the snapshot and glancing/blocked impacts can be weak. Remaining credit does not make collisions penetrable or guarantee a hit. Return follows current position/velocity and the live resting guide, so moving/turning the player changes its arc. Human comfort, power readability and gameplay performance still require playtesting. No new visual momentum effects, audio, anatomy or onboarding work was performed.

## Modified files and recovery

Runtime: DirectedWaterMovement, WaterMomentum, StreamManipulator and the active-only follower response in WaterStream. Existing LMB text updated in MechanicCues, FirstPersonLook and WitheredEncounter. Valley01 changes only the two controller/momentum tuning records. Editor validation entry points updated; a new focused suite supersedes earlier fixed-surface/clear-on-arrival suites, archived under `Archives/CoreMechanics10CFollowThrough/`. Documentation and roadmap updated. No geometry, renderer, material, camera movement, enemy implementation, damage settings, source budgets or assets were redesigned.

`.checkpoints/CoreMechanics10CFollowThrough/before.zip` preserves the full incoming project. For a strict previous-controller A/B, use that checkpoint in an isolated copy with Unity stopped. Setting power scaling to zero only disables the power boost; it no longer restores the previous fixed-point controller. Restore only scoped files when rolling back, preserving unrelated later edits. No commit/push. Stop for human approval.
