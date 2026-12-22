# Core Mechanics10B — directed water movement

Human-approved controller baseline. [Core10C](CORE_MECHANICS_10C.md) now adds measured one-use momentum transfer without replacing these controls. Set WaterMomentum → Directed Power Scaling to0 for the10B mechanical comparison. The original implementation report follows.


Implemented; awaiting human playtest approval.10A/minor approval retained.10C and all later tasks have not begun. No commit/push.

## Start and controls

Stop Play Mode, compile and reopen `Assets/Scenes/Valley01.unity` without saving an older loaded scene over the revised setup. Valley01 stores the new controller. **Aquarius → Core10B → Select directed water movement** selects/repairs the current setup, including the approved reticle and resting offset; it can also enable the current controls for alternate-scene testing. Earlier standalone test scenes retain their authored controls until explicitly enabled through this menu.

**LMB while controlling water:** snapshot the current reticle aiming ray's nearest physical surface, within20m, and begin directed guidance. Supports terrain, walls, loose objects, trees and existing enemy colliders. The exact ray hit is used, not enemy/object centre or the visually delayed sphere. A sky/out-of-range click does not create a destination or replace a valid ongoing movement. Different points on the same enemy remain distinct; no anatomical regions were introduced.

**Camera:** ordinary independent mouse look throughout. Persistent target locking, tracking speed limits, target glyph and automatic camera rotation are removed. **RMB** still acquires/releases; releasing immediately cancels pending movement. **F** interrupts movement and progressively freezes the actual in-flight body, or melts aimed ice normally. **E** interaction/shove, depth scroll and banked storage remain. Another valid LMB press can redirect immediately, including while returning, with no cooldown or animation lock.

## Guidance and physical contact

`DirectedWaterMovement` replaces the archived camera-lock controller, preserving its script GUID and player component registration. Each directive captures the actual leading-body position and current sampled velocity for the guide. It neither rewrites droplet positions/velocities nor creates a projectile. A bounded SmoothDamp guide then approaches the selected world point. The existing WaterStream follower, springs, drag, history, inertia and swept collisions produce the actual motion and possible curved redirection.

The existing live water responsiveness input remains common to ordinary and directed movement; no new gesture recognizer, attack-strength multiplier, stored momentum or power-transfer system was added. The directive has a modest fixed guide response/speed. Existing physical inertia can transiently exceed the guide's configured convergence speed; that setting is not a new clamp on all water velocity.

Arrival is measured against actual leading physical water, including grounded water. Arrival or timeout begins a smooth guide return from the current body towards the ordinary manipulation guide. The same maximum guide convergence speed is reused during return. The approved0.9m right/-0.55m down resting offset and all existing recollection/shape settings remain. Since the camera never locks, the old post-unlock recovery infrastructure is obsolete and removed; ordinary guide/camera integration remains shared during freeform input. Freezing preserves the existing captured world-space guide.

The selected point is fixed after clicking. Moving enemies/objects can move away, and newly intervening walls/objects/enemies can intercept water. There is no ongoing destination correction, pathfinding, guaranteed hit or damage-on-selection. Actual contact continues through the existing accumulated-impact, environmental impulse, tree destruction and tactical freezing systems.

## Tune on Player → DirectedWaterMovement

| Parameter | Initial value |
| --- | ---: |
| Maximum Targeting Distance |20m|
| Guidance Responsiveness |8|
| Maximum Movement Speed |12m/s guide convergence|
| Arrival Tolerance |0.18m|
| Movement Timeout |3s elapsed/unscaled frame time|
| Return Responsiveness |8|

Small arrival tolerance allows physical contact before recollection. Larger tolerances can turn water back before useful contact. Low response/speed may cause more timeouts. Timeout uses full elapsed frame time even when guide integration is capped for stability. Return remains interruptible by LMB, RMB or F.

Reticle appearance/projection/lag and its early-game availability are unchanged. Orange enemy validity uses the new targeting range and existing permission checks. Its100m environmental projection can remain visible beyond the20m directed selection range; clicks there are ignored. Current response values are an initial experiment for playtesting, not finalized balancing.

## Focused validation

**42 directed checks,28 non-lock preservation checks and32 native Unity Play Mode checks passed.** Native fixtures verify:

- Current-ray selection distinct from a genuinely lagged visual marker; exact noncentral wall/enemy points, floors, loose objects and existing tree colliders; sky and range rejection.
- Selection preserving immediate physical head position/velocity; stationary and moving starts; unrestricted yaw/pitch; immediate successive destinations; actual physical return to bottom-right manipulation.
- Actual wall approach (approximately0.095m closest leading-cluster distance,7.82m/s peak in the fixture), an accumulated enemy contact through its existing sampler and one genuine loose-object impact through its existing sampler. These are fixture observations, not standardized combat power guarantees.
- A wall inserted after selection intercepting the body and preventing enemy damage; safe timeout; no magnetic destination correction after an enemy moves.
- RMB release, F interruption with160 current-shape freeze units rather than endpoint geometry, death/dialogue protection, player reset, low-framerate timeout and unchanged water quantities.
- Existing accumulated impacts/durability/directional launches/damage-free tactical freezing; manual long bridge motor traversal, ascending construction/freeze/melt, scroll behaviour, Continuous B and banked storage.
- Existing early reticle, contextual E, environmental tree interaction, staged encounters, fountain completion, tutorial skip and chapter restart.

The first lag test had not seeded its prior visual direction, so the current and displayed points were identical; its fixture was corrected. No product change was made to force that assertion. Historical validation asserting persistent camera lock is archived with that explicitly removed feature, and remaining preservation checks are retained in CoreMechanics10BPreservation. No unresolved current-suite failure remains.

All measurements are scripted native simulation/input-method checks with arranged poses/surfaces. No physical-keyboard/freehand gameplay or live FPS claim is made. No gameplay recording is provided. Logs: `Builds/CoreMechanics10B/`.

## Performance and unchanged systems

One small guide state machine and bounded scalar/vector smoothing. Destination selection reuses the existing current-ray query; there are no new per-droplet collision queries, continuous actor searches, particle systems or audio systems. The old continuous enemy-camera tracking/visibility work is removed. WaterStream, Continuous B renderer/profile/materials/shader, enemy damage/physics, environment interaction code, terrain and all other scene records are byte-preserved. The approved sphere remains one pooled cosmetic renderer.

## Human feedback and limitations

Please compare a stationary click with a click during a sideways/vertical sweep. Aim at different visible points, a floor, a rock face, a loose object and a tree. Then turn the camera, click again, release RMB and freeze with F mid-flight. Assess **precision**, **fluidity**, and whether **recollection is too early, too slow or intrusive**. Try long construction afterwards.

Moving targets are not tracked; lead them deliberately. Small/fast targets, glancing contacts, close obstructions and narrow gaps may produce weak contacts or misses. The initial directed movement can be gentler than a forceful freeform swipe; advanced reliable momentum transfer belongs to10C. A guide approaching a point is not proof of contact. The body can remain behind an obstruction until timeout, then return physically; no obstacle bypass is attempted. Perceptual curvature, camera comfort and freehand transition quality still need human approval.

## Modified systems and recovery

Runtime: new DirectedWaterMovement (renamed GUID-preserving component); StreamManipulator input/guide integration; FirstPersonLook removes lock tracking; WaterAimReticle range/validity references; localized MechanicCues/H menu and Withered advice text. Editor: current selection helpers, focused/preservation checks and existing Play Mode runner references. Valley01: only the old controller's component record changes to the new six-parameter configuration. No level geometry is modified.

The previous camera-lock runtime and obsolete lock assertions are preserved under `Archives/CoreMechanics10B/`, outside Unity imports. `.checkpoints/CoreMechanics10B/before.zip` preserves the full exact incoming project. Restore scoped source/metas and scene in an isolated copy with Unity stopped for an exact rollback; do not copy archives indiscriminately over unrelated later work. Await human approval before10C.
