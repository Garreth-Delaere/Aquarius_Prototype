# Core Mechanics09B — horizontal manipulation and adaptive pitch

Historical report. Superseded by [Core09B Revision](CORE_MECHANICS_09B_REVISION.md): independent mouse look restored; unified manual water guide, camera-only target lock, scroll depth and definitive Continuous B. Prior activation/comparison menus and generated attack curves are archived. The horizontal/adaptive camera experiment is rejected.


Implemented as a reversible Valley01 experiment, awaiting human playtest approval. No subsequent phase, commit or push.

## Start and controls

After Unity compiles, stop Play Mode. With Valley01 open, choose **Aquarius → Core09B → Enable or select horizontal bending**, save and Play. The scene already stores the configuration; this command also repairs an older loaded scene without rebuilding its environment. It preserves current water appearance, the09A controller, contextual E and banked storage.

| Input | While controlling water |
| --- | --- |
| Mouse X | Sweep laterally and retain original horizontal camera rotation. When locked, the existing target camera and curved gestures take priority. |
| Mouse Y forwards/back | Push/pull along the horizontal viewing direction. |
| Scroll up/down | Raise/lower the guide along world Y. |
| RMB | Toggle acquisition/release. |
| LMB | Select/release an enemy. |
| F | Complete progressive freeze or melt aimed ice. |
| E | Environmental interaction first, otherwise shove. |

Without controlled water, ordinary unrestricted mouse look resumes. While freezing, ordinary look also resumes and the guide remains fixed in world space. There is no mandatory camera modifier. Gourd pickup, controls and HUD remain banked.

## Implementation

One optional **HorizontalWaterControl** player component owns the new guide and adaptive-pitch settings. Existing StreamManipulator sequences inputs, FirstPersonLook owns camera rotation, TargetDirectedBending owns selected-enemy tracking and curved sweeps, and WaterStream remains the single physical simulation. No water renderer, material, enemy model/damage tuning, terrain, tree or resource changes.

Mouse X retains original yaw sensitivity and adds bounded lateral guide displacement. Mouse Y changes requested depth; a damped, bounded acceleration step moves the actual guide towards it. Deliberate reversals trim unused queued depth and brake guide velocity, so the player need not unwind a previous request. Neither this reversal nor normal input changes droplet positions directly. Existing water guide smoothing, resistance, collisions, inertia and accumulated contact still determine actual movement and damage.

Forward and lateral directions use the camera's forward direction projected onto world XZ. Looking up/down cannot tilt that plane. Height is seeded from the existing guide and remains world-fixed between scroll inputs, rather than following camera pitch or player bob. Wheel steps change world Y, including fractional input, within player-relative height bounds. Existing depth bounds and close-depth safety remain authoritative. Construction's14m extension is unchanged; target-locked water retains the09A compact-wave profile.

Adaptive pitch follows the intended guide, not individual droplets or the trailing tail. A comfortable central screen region, hysteresis/dead zone, smoothing and capped pitch speed avoid constant centring and minor-oscillation tracking. Near-guide tracking is guarded and automatic pitch has a separate limit from ordinary mouse look. No automatic yaw is added to freeform bending.

Selected-enemy camera tracking has exclusive priority. Combined horizontal/forward gestures retain the existing cubic sweep. Positive forward input can raise its bounded guide speed/acceleration and physical intensity; a deliberate backward gesture cancels the sweep into preparation/recollection. Vertical input alone is ordinary push/pull of the existing body, not a new canned projectile. No direct damage/launch or guaranteed hit is introduced.

F captures the current world-space smoothed guide before leaving target lock. Progressive freezing therefore does not pull the shape around when the player resumes ordinary camera look. Release/reset/death guards clear or reseed the new guide; pointer motion is never buffered for later camera application.

Scrolling during an active target-directed sweep offsets the existing curved destination smoothly in world height. Enemy tracking keeps camera priority; lifting the arc can still cause a missed attack. Adaptive pitch also stops when a height change returns the guide to the comfortable region.

## Tune

Select **Player → HorizontalWaterControl**, or use the Core09B menu.

| Parameter | Default | Meaning |
| --- | ---: | --- |
| Horizontal Sensitivity | 0.006m/pixel | Additional lateral sweep alongside original yaw. |
| Forward Sensitivity | 0.012m/pixel | Requested push/pull displacement. |
| Forward Acceleration | 35 | Depth spring gain; determines acceleration/resistance of the guide. |
| Maximum Forward Speed | 12m/s | Guide depth-speed bound, independent of actual water's existing physics limits. |
| Vertical Scroll Sensitivity | 0.9m/step | Height adjustment; fractional wheel input stays precise. |
| Minimum / Maximum Height | -4 / +15m | Scroll limits relative to player height. The plane stays world-fixed between inputs. |
| Comfortable Half Height | 0.22 | Central viewport region, approximately Y0.28–0.72. |
| Tracking Dead Zone | 2° | Hysteresis before tracking begins. |
| Vertical Tracking Responsiveness | 3 | Smooth correction towards the comfortable region. |
| Maximum Pitch Speed | 20°/s | Bounds automatic pitch change. |
| Maximum Automatic Pitch | 60° | Automatic look limit; ordinary look keeps its existing pitch limit. |
| Minimum Tracking Distance | 1.4m | Avoids chasing very close guide positions. |

Depth bounds remain on **StreamManipulator → Minimum/Maximum Manipulation Distance**, including **Close Depth Safety**. Current effective minimum is1.65m with that safety enabled; maximum depth is10m. Target camera/arc/gesture and combat-cohesion settings remain on TargetDirectedBending. Existing water-follow parameters still govern physical response. No shape/quantity parameters were silently reduced.

## Validation and evidence

43 focused09B checks, the78-check09A regression and39 actual Play Mode checks pass. The incoming78-check baseline also passed before enabling09B; no unresolved baseline failures were found.

Covered: comparable30/60/144Hz depth response; lateral sweep plus original yaw; fixed XZ plane at steep viewing pitch and rotated yaw; forward/reverse acceleration and existing bounds; fractional world-Y scrolling; bounded/settling adaptive pitch; ordinary look on release; enemy-camera priority; combined gestures and backward recollection; F guide anchoring; death/dialogue guards; H controls; banked storage/contextual E; unchanged durability/tactical freezing; long bridges; source/structure quantities; tutorial skip, fountain and chapter restart.

In scripted native fixtures, slow forward input reached approximately0.83m/s leading-water speed; energetic input reached12.74m/s. Forward input alone, without scrolling, produced one real accumulated strike/launch against a stationary enemy. A mouse/wheel-built ascending shape spanned7.67m and rose3.01m. The native motor ascended it across a real floor gap, with139 ice-supported frames and one normal jump, then melting returned all160 units. The test landing was aligned with the actual frozen deck rather than the ahead-of-body requested guide; movement/ice geometry were not changed to make the fixture pass.

Warmed horizontal input processing allocated zero managed bytes over1000 calls. It uses bounded scalar integration and no new collision queries or per-particle processing. Existing simulation/rendering/audio budgets remain. This is not a live FPS benchmark.

[Elevated-water first-person view](../../Builds/CoreMechanics09B/elevated-water-view.png): native render after scripted forward/height inputs, with approximately22° upward camera pitch. Automated checks and this static capture use arranged inputs/poses, not human freehand or a gameplay recording. Full logs are in `Builds/CoreMechanics09B/`.

## Human evaluation and limits

Compare fast/slow pushes, pulls/reversals, lateral/diagonal sweeps, gentle/strong target arcs, short footholds, long ramps, moving/jumping while bending and freezing before traversal. Assess fatigue, camera comfort, perceived power, spatial awareness and construction precision.

Independent vertical inspection while holding water is deliberately unavailable in this experiment. Inspect a destination before acquisition or after releasing/freezing, or raise the guide to draw the view upwards. Very high/nearby destinations, selecting enemies at different elevations and large rapid height changes need particular attention: bounded pitch can lag behind them, and automatic limits can leave them near/outside the comfortable region. The intended guide can also be obstructed even though actual water remains collision-bound. These are recorded limitations, not reasons to introduce a hidden extra camera mode.

Actual fluid inertia means the requested guide and frozen shape need not exactly coincide. Aim for generous overlap with destinations; existing liquid/ice silhouette differences and tight-bend artifacts remain outside this control experiment. Human evaluation must decide whether this tradeoff supports precise upward traversal.

## Rollback and modified files

Stop Play Mode, disable **HorizontalWaterControl** on Player and start Play Mode again. This restores09A mouse/scroll mapping and camera behaviour while retaining RMB toggle, LMB targeting, F freezing, contextual E, banked storage and the current water appearance. Use a fresh Play session for comparison rather than switching during a gesture.

`.checkpoints/CoreMechanics09B/before.zip` preserves the full incoming controller/assets/settings. Restore scoped files in an isolated copy for an exact comparison; preserve unrelated later work.

Modified: Valley01 player component list; StreamManipulator, FirstPersonLook, TargetDirectedBending, MechanicCues and WaterbendingEducation; new HorizontalWaterControl plus three Editor helpers; README, development queue and this report. All unrelated scene records are preserved. No subsequent roadmap implementation has begun; await human playtest approval.
