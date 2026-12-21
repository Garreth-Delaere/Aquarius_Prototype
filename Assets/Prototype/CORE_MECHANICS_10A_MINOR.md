# Core Mechanics10A — minor revision

Human-approved baseline. [Core10B](CORE_MECHANICS_10B.md) now replaces persistent camera locking with LMB-directed water movement. Early sphere and bottom-right resting behaviour remain. Historical10A/minor report follows.


Implemented; awaiting human approval. Projected reticle/targeting approval is preserved.10B has not begun. No commit/push.

## Reticle from the start

Cause: reticle visibility depended on `StreamManipulator.ExternalInputBlocked`, which remains true until onboarding grants waterbending. Projection visibility is now independent of permission to bend or target enemies. The sphere can project onto the environment during the opening and pre-power exploration, even while introductory input is blocked. Enemy selection still requires the existing waterbending and look permissions, held water and a valid target; the projection does not unlock anything.

The approved sphere, material/shader, alpha, colour, radius, surface-following lag and current-ray selection are unchanged. Death and chapter-completion presentation guards remain. The opening's intentional black fade still covers the world, including the marker; it becomes visible with the environment. No hit surface still means no invented floating target, as in the approved implementation.

The marker is now authored in all six existing playable first-person scenes: Valley01, PillarCourse, MovementTest, LiquidSculptingTest, ChannelWaterTest and FreezeTraversalTest. Movement-only and earlier sculpting scenes project through their player camera without requiring StreamManipulator or any water acquisition. The old static + crosshair has been removed. No sources, geometry, camera configuration, narrative triggers or interaction inputs were changed.

## Bottom-right water resting position

Re-enabled the previous Valley01 offset: **Use Held Water Offset=true; Horizontal Offset=0.9m; Vertical Offset=-0.55m**. The existing offset blend, downward-view fade and obstacle-clearance checks are reused. The existing recollection, springs, drag, motion and appearance are unchanged.

The distinction is preserved: virtual guide direction aligns with the view after camera unlock, while the water's intended position is offset bottom-right from that aligned direction. The projected reticle and LMB selection continue to use the independent camera-centred aiming ray. Quiet post-lock recovery still has its approved0.2s delay,18°/s bound and active-input override; there is no return to permanent angular divergence. The repair/selection menu now preserves the restored resting offset instead of disabling it.

## Validation

21 focused minor-revision checks,22 updated10A checks,42 controller regression checks and32 native Unity Play Mode checks passed. Verified fresh opening before powers; environmental projection in all six playable scenes; neutral marker with water input blocked and no illicit target permission; actual leading water and intended resting position bottom-right; camera-ray orange feedback independent of water position; post-lock recovery, active-input override and exact quantities; existing construction/freezing/melting/combat preservation; contextual E, environmental interactions, full tutorial skip, fountain and chapter restart.

Previous10A assertions were updated only where this authorized revision changes the expected resting position and presentation visibility. No unrelated baseline failure remains. All checks use scripted native scenes/input methods. They do not establish human freehand comfort or gameplay FPS.

[Resting-water fixture](../../Builds/CoreMechanics10AMinor/bottom-right-rest.png) and [pre-power opening projection](../../Builds/CoreMechanics10AMinor/opening-reticle.png) are native-render fixtures, not a gameplay recording. The opening render omits the GUI fade/dialogue overlay so the underlying world marker can be inspected.

## Test and settings

Stop Play, let compilation finish and reopen Valley01 without overwriting it with an older loaded scene. Start normally without tutorial skip and check the reticle as the cave becomes visible, then during exploration and spirit interactions. After gaining powers, acquire water, stop, perform sweeps and release a camera lock; the water should recollect bottom-right while the central view remains clear. Then try construction and orange enemy selection.

Tune existing **Player → StreamManipulator → World-space neutral water position** settings for the0.9/-0.55 offset and blend; **Quiet recovery after camera unlock** retains the approved delay/speed. **WaterAimReticle** appearance/lag settings are unchanged. **Aquarius → Core10A → Select guidance and reticle** selects/repairs the revised setup.

Human evaluation remains for opening readability, view clearance, smooth resting transitions and aiming comfort. Please report any stage where the reticle is absent despite aiming at a surface, or any persistent offset in the guide after unlocking. Do not start10B before approval.

## Modified files and recovery

Runtime: WaterAimReticle and FirstPersonLook. Editor: CoreMechanics10A selection/repair, updated existing10A validation and new focused minor validation. Six scene files receive only a player reticle component/reference or the Valley01 resting-offset toggle. Documentation updated.

WaterStream, StreamManipulator runtime code, TargetDirectedBending runtime code, water rendering/material/shader, physics tuning and camera rotation code are byte-preserved. The checkpoint `.checkpoints/CoreMechanics10AMinor/before.zip` contains the exact incoming project. Restore only scoped files in an isolated copy with Unity stopped for an exact comparison; preserve unrelated future edits.
