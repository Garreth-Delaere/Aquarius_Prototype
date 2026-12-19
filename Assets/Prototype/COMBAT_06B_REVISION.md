# Combat 06B Revision — bending focus, camera lock and water cohesion

Historical revision: Ctrl camera lock received human approval. Its ordinary-bending camera experiment and head/tail silhouette are superseded by [Core Mechanics07](CORE_MECHANICS_07.md). Unrelated improvements remain; Terrain04E has not begun.

## What changed

The previous guide accumulated an angular lead independent of the reduced camera rotation. Broad/repeated gestures could rotate water away from the screen. That angular compensation is no longer active.

One camera-relative manipulation point now serves both bending modes. Ordinary bending turns the camera at60% sensitivity and applies the remaining gesture motion within the view. Ctrl bending holds yaw/pitch fixed and applies the full gesture to that same point. Outward input progressively softens near a finite boundary; inward input responds immediately, with no accumulated angular debt. Raw swipe-speed calculation and existing physical follow/resistance remain. The boundary reserves space for the displayed head and uses the base FOV, so the FOV transition does not move the boundary itself.

The guide target is constrained, not every physical droplet. Existing momentum, collision, internal motion and tail freedom remain. Changing Ctrl does not reset that point, reacquire water, rotate towards it or apply buffered mouse movement. Scrolling still changes camera-forward depth. Progressive LMB freezing and contextual interactions retain their existing handling.

The existing FirstPersonHeadBob FOV owner smoothly contributes10 additional degrees during bending. It combines focus, sprint and fall contributions by taking the largest active boost, within the existing maximum; effects do not stack without limit. It restores normal FOV after release. Death/dialogue input blocking and reset exit focus/lock. No time scaling or overlay was introduced.

Ctrl previously crouched. While focus is active, Ctrl locks the camera and suppresses a new crouch request; ordinary Left Ctrl crouching remains outside bending. Existing clearance checks still prevent standing into a roof. H learned controls now include the contextual binding when water guidance is learned or the tutorial is skipped. Right Ctrl also locks the camera; original crouching remains Left Ctrl.

## Rounded surface

The cosmetic leading particle was a low-sided droplet enlarged enough to expose its angular silhouette. It also joined a much thinner particle trail abruptly. The existing renderer now owns one small pooled rounded head/neck mesh, tapering into sampled physical water positions. Covered leading particles are omitted; the trailing droplets and secondary spray remain. Compact water uses a rounder resting surface. Curved/vertical extended water uses the same fixed mesh and existing material.

This is presentation only: no extra usable water, inflated damage volume, new collider, metaball grid or second fluid simulation. Physical droplets and progressive freeze snapshots remain authoritative. Rapid idle recollection and deliberate slow shaping from06B are unchanged, including freezing protection against retraction.

## Inspector settings

Open **Assets/Scenes/Valley01.unity** and edit serialized values outside Play Mode.

| Select/component | Tuning |
| --- | --- |
| Player / First Person Look | `Enable Bending Focus` true; `Allow Bending Camera Lock` true; `Bending Look Multiplier`0.6. Base mouse sensitivity unchanged. |
| Player / First Person Head Bob | `Bending Fov Increase`10 degrees; `Bending Fov Blend Speed`8. Existing return/max/sprint/fall fields remain. |
| Player / Stream Manipulator | `Gesture Responsiveness`1; `Manipulation Area Fraction`0.8. Smaller area keeps gestures closer to centre. Existing scroll sensitivity/minimum/maximum remain. |
| Water / Water Droplet Renderer | `Smooth Leading Surface` true; `Neck Body Fraction`0.3; `Neck Length In Head Radii`2.5; `Surface Taper`1.1. Existing head-volume share0.85, neck scale0.78 and tail scale0.45 remain configurable. |
| Water / Water Stream | Existing `Deliberate Sculpting`; minimum extension speed0.08m/s, active tail travel fraction0.08, extension grace0.65s, recollection speed14m/s, recollection response2.2, rapid return speed2.5m/s. |

## Reversible comparison

Disable **First Person Look → Enable Bending Focus** to restore the earlier100% coupled camera/ray guidance, original neutral water offset, ordinary crouching and no bending FOV. This retains06B rapid recollection and unrelated combat/environment improvements. `Allow Bending Camera Lock` separately disables only the lock. `Smooth Leading Surface` separately restores the preceding cosmetic head particle for visual A/B.

For the older pre06B water-follow behaviour as well, disable **Water Stream → Deliberate Sculpting**. The pre06B source reference is `.checkpoints/Combat06BRevision/pre06B-controls.zip`; the complete pre-revision checkpoint is `.checkpoints/Combat06BRevision/before.zip`. Prefer the Inspector toggles over restoring old script files across newer work. Obsolete angular-lead fields remain hidden only for serialized/editor compatibility.

## Validation

34 focused native checks pass:100/60/0% look, bounded gestures/reversals, depth scroll, FOV entry/return, lock transitions, contextual crouch, movement, release/block/reset, LMB freezing while locked and exact160-unit melt recovery. Compact/curved/vertical meshes have finite normals/positions and no cosmetic colliders. Existing near/far slow/fast shaping and two real progressively frozen bridge crossings pass. Liquid durability, launches and tactical freezing/melting pass at30/60/144Hz.

20 actual Play Mode checks pass on the delivered scene, including focus/lock/release, combat hitstop restoration, tutorial skip, staged encounters, deliberate fountain interaction, full rejuvenation, Umi revelation, completion and scene restart. Input entry points and positions were supplied programmatically; these are not physical mouse/keyboard or human usability tests. An early new Play Mode test omitted the normal drawing-distance initialization; correcting that fixture resolved its failure without changing gameplay.

Warm native Editor renderer measurements over600 calls with a compact160-unit fixture: previous0.0557ms/call, revised0.0947ms/call. The fixed surface has194 vertices/384 triangles; that compact fixture replaces161 visible particles with one surface. Extended water can add one draw call while omitting covered particles. Reused buffers, no new physics queries and no fluid grid. This microbenchmark excludes GPU/frame pacing and is not a gameplay FPS measurement. No remaining focused failures.

Matching [before](../../Builds/Combat06BRevision/water-before.png) and [after](../../Builds/Combat06BRevision/water-after.png) native renders use identical arranged water positions, velocities, lighting and camera. These are visual comparisons, not freehand gameplay recordings. Detailed checks and CPU measurements are in `Builds/Combat06BRevision/`.

The final scene changes only four existing component records; all other scene records, terrain, water sources, enemies, materials, packages and project settings are preserved. Runtime scripts modified: FirstPersonLook, FirstPersonMotor, FirstPersonHeadBob, StreamManipulator, MechanicCues, WaterStream (read-only sample helper), WaterDropletRenderer. Two focused editor helpers, this report, README and the queue are also updated. No commit/push.

## Human playtest and remaining limits

Compare ordinary and Ctrl-locked horizontal/vertical strikes, reversals, close-range scroll, movement while locked, slow curved bridge shaping, LMB freezing, water return and release/reacquisition. Check crouching without held water and under low ceilings. Compare focus on/off at the same sensitivity.

The guide is visible by construction, but the physical head can briefly lag during extreme camera whips or collision; the trailing water is deliberately unrestricted. The cosmetic surface does not enlarge combat contacts or ice snapshots. The taper still joins the inexpensive particle tail; this is not a continuous whole-body fluid surface. Camera comfort, boundary size, gesture fluency, neck shape and real gameplay FPS need human evaluation. No rendered-FPS claim is made. Historical06B camera/particle-index assertions are superseded by this revision suite.

Await human approval before further implementation.
