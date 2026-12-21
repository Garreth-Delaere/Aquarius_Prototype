# Core Mechanics10A — guidance alignment and projected aim sphere

Updated by the approved reticle/targeting playtest and [10A Minor Revision](CORE_MECHANICS_10A_MINOR.md): reticle is available before powers, and the previous bottom-right resting offset is restored while retaining post-lock alignment. The original implementation report follows for historical context.


Implemented as the first independent task of the Expressive Water Combat roadmap. Awaiting human playtest approval;10B and all later tasks remain pending. No commit or push.

## Human feedback used

The reported offset occurs mainly after releasing enemy camera lock. Human feedback also authorized testing the gentle idle return. The requested marker is a small translucent3D sphere, with a little visual lag to make movement along walls readable. This replaces the initial ring proposal.

## Confirmed causes and fix

After camera lock, the prior unified controller deliberately retained an independent virtual guide direction. On disengagement, manual mouse look and the guide rotated together, preserving their relative offset. This reproduced a persistent stationary mismatch even though no simulation force was broken.

Target release now requests quiet recovery. After0.2s without mouse/scroll input or walking, the guide gradually approaches the current ordinary view direction, bounded to18°/s and smoothed. Any mouse gesture, wheel input or walking pauses this recovery and restarts the quiet delay. The release itself changes no guide or droplet position/velocity. Existing springs, drag, inertia and swept collisions govern the water's physical return; no droplet is teleported. Freezing keeps its captured world-space guide. New acquisition/reset clears pending recovery.

A separate saved Valley01 setting also intentionally biased resting water0.9m right and0.55m down. `useHeldWaterOffset` is now false; its previous values remain available for comparison. The fresh stationary guide therefore lies on the view axis. Natural internal movement and nearby collision can still put the visible body slightly away from the guide.

Quiet return is a localized behavioural experiment to resolve the reported post-lock problem. It can move water through ordinary physical contacts while settling; it does not read the previous enemy position, recognize an attack or apply damage. Human feedback must decide whether it feels helpful or intrusive. Setting Unlock Alignment Speed to0 disables recovery without removing the reticle.

## Projected translucent sphere

`WaterAimReticle` projects the **current camera aim**, rather than following individual droplets, onto the nearest non-trigger terrain/object/enemy collider, up to100m. Player, water and ignore-raycast geometry are excluded. No hit means no fictitious floating destination marker.

A pooled small world-space sphere marks that surface. Its world position, perspective size, shading and contact overlap provide3D cues. A0.045s smoothed visual ray, bounded to1.5° of lag, is independently reprojected onto real geometry; positions are never interpolated through corners/walls. The actual selection ray remains current, so visual lag adds no input delay.

The first render confirmed that ordinary depth testing hid the marker behind centred opaque water. A tiny dedicated translucent shaded overlay material/shader is therefore used only by the reticle. The first-surface ray owns its terrain occlusion; world obstacles still change the marker position and block targeting. It remains visible over held water without changing water materials or rendering. It is an aim indicator, not usable water or a projectile.

Orange requires an available, alive, non-arriving Withered in selection range while water is controlled, and agreement between the visual and current aim candidate. LMB now consumes this same nearest-surface candidate, preventing disagreement between orange indication and selection. Existing lock tracking, manual release, invalid-target/range and ongoing obstruction safeguards remain. Exact surface selection replaces the previous tolerant near-miss sphere cast when this reticle is installed; assess whether this is sufficiently forgiving. There is no destination-directed water movement in10A.

The static + crosshair is suppressed when the new component is present. The existing restrained selected-enemy lock indicator remains. Dialogue/death/presentation input protection hides and clears the sphere. The sphere has no gameplay collider, does not cast shadows, consumes no water and never changes hit strength.

## Start and tuning

After compilation, stop Play Mode and reopen `Assets/Scenes/Valley01.unity` without saving an older loaded scene over the revision. The configuration is saved. **Aquarius → Core10A → Select guidance and reticle** repairs/selects the current setup and centres the neutral guide without rebuilding the level.

**Player → StreamManipulator**:

| Setting | Initial value |
| --- | ---: |
| Unlock Alignment Delay |0.2s|
| Unlock Alignment Speed |18°/s;0 disables recovery|
| Use Held Water Offset |off|

**Player → WaterAimReticle**:

| Setting | Initial value |
| --- | ---: |
| Sphere Radius |0.075m|
| Visual Lag |0.045s|
| Maximum Lag Degrees |1.5°|
| Projection Distance |100m|
| Neutral / Enemy Color |cyan alpha0.32 / orange alpha0.42|

Enemy validity range remains on TargetDirectedBending (20m). Scroll depth sensitivity, rapid response,14m construction extension, ordinary mouse sensitivity, Continuous B parameters and all water quantities are retained. RMB toggle, LMB camera selection, F freezing/melting, E interaction/shove and banked gourd remain unchanged.

## Validation and performance

22 new focused checks,42 unified-controller regression checks and32 native Unity Play Mode chapter/environment checks passed. No unresolved regression failure was found.

Checks cover fresh alignment, reproduced post-lock divergence, no immediate guide/physical teleport, active-input override, bounded quiet return, quantity preservation, translucent projection onto walls, visual lag remaining on the surface, matching orange selection, wall blocking, no-water validity and presentation guards. Existing controller traces, physical impacts/durability/tactical freezing, construction and exact freeze/melt quantities passed. Native Play Mode retained contextual E, environmental tree interaction, fountain completion, restart and full tutorial skip.

The first naive depth-tested marker was physically correct but hidden by water; the overlay revision was rendered and checked before delivery. [Wall marker](../../Builds/CoreMechanics10A/sphere-wall.png) and [orange enemy marker](../../Builds/CoreMechanics10A/sphere-enemy.png) are scripted native-render fixtures, not a human gameplay recording. The large opaque blue sphere is the unchanged held water; the small translucent cyan/orange sphere is the reticle.

One pooled sphere/material/renderer, no particle or water simulation. A steady marker uses one nonallocating ray query per frame; moving visual lag uses at most two, with one additional current query on a selection press. Saturated64-hit queries fail closed. No continuous mesh rebuilds, ragdolls, enemy or terrain systems were introduced. These are bounded implementation observations, not a gameplay FPS measurement.

## Feedback needed before10B

1. After releasing camera lock and stopping, does water return naturally, too slowly, or feel as if it takes control away? Test while moving, scrolling and beginning another sweep.
2. Does the sphere make its depth/location clear on floors, slopes, near walls and distant rocks? Is it too small, faint or distracting at night?
3. Does the slight surface-following lag help spatial reading, or make aiming feel imprecise? Check rapid target changes and partial enemy cover.
4. Does orange consistently mean LMB selects the enemy you expect? Does the more exact selection require too much precision?
5. Can you still make elevated footholds and long ramps comfortably, freeze them and melt/reuse the water?

Very distant spheres are intentionally small in screen space; the marker can overlap opaque water as a holographic overlay. Behind-camera/offscreen destinations are not shown. Exact visual scale/opacity, night readability, quiet-return comfort and freehand precision require human playtesting. No momentum-generation, attack redirection, foam/audio overhaul or anatomy work has begun.

## Modified assets and recovery

Valley01: player component reference, new reticle component, neutral-offset toggle. Runtime scripts: StreamManipulator, TargetDirectedBending and FirstPersonLook; new WaterAimReticle. New marker-only material/shader and Editor selection/validation helpers. README, roadmap and refinement queue updated. Unrelated scene records and assets preserved.

`.checkpoints/CoreMechanics10A/before.zip` preserves the full incoming state. Restore scoped files in an isolated copy with Unity stopped for an exact comparison. For a lightweight alignment comparison set Unlock Alignment Speed to0 and, if desired, re-enable the historical held offset. Do not start10B until this task receives human approval.
