# Combat 06B — water control, attack readability and local composition

Historical06B implementation: the camera/silhouette experiment did not receive human approval and is superseded by [Combat06B Revision](COMBAT_06B_REVISION.md). Unrelated attack/environment improvements remain. Terrain04E has not begun.

## Water control and camera

Normal looking retains100% sensitivity. While holding water, the camera uses60%, applied directly without added look smoothing. Water still reads the original pointer delta and swipe speed.

A separate angular guide lead compensates for the camera's smaller turn. The existing held-water offset now uses that same guide orientation; leaving it camera-relative initially caused a measurable mismatch, which was corrected. A matched input trace turns the normal camera30° and the reduced camera18°, while both move the water guide30° with identical swipe values, leading speed and leading position. Large yaw sweeps also preserve water rotation. Manipulation distance, source acquisition and existing controls remain.

This is deliberately independent guidance, not aim assistance: water can move away from the screen centre during large sweeps. The camera experiment is toggleable. Whether60% is comfortable needs human testing.

## Shape, extension and recollection

The existing renderer redistributes visual volume into a substantially larger rounded head, with a thinner taper from neck to tail. Existing secondary droplets and contact compression remain. Physical droplets, damage radius, water accounting and frozen collision geometry are not enlarged. The head remains a cosmetic particle in the existing renderer, with no metaball pass or new fluid simulation.

Active movement of the requested guide now preserves most of its recorded path, including slow deliberate motion and body movement. Idle guide settling is distinguished from active requests. Fast returns towards the tail favour recollection; slow shaping can curve freely. When input stops, a short grace period leads into rapid recollection, with a stronger damped follow response. No droplets teleport. Starting progressive freezing suspends guide retraction so the player can commit the sculpted shape.

| Identical native trace | Before | Revised |
| --- | --- | --- |
| Slow1.2m/s movement for8s, guide distance4m: physical span while moving | 0.47m | 8.40m |
| Fast6m/s movement for2s, guide distance2m: physical span while moving | 9.43m | 10.47m |
| Same fast trace after2s idle: remaining physical span | 3.65m | 0.35m |

Both slow and fast traces produced actual progressive ice structures containing the same160 water units. The native player crossed a real floor gap on each structure. Thin, inclined and curved construction still uses the existing water/ice representation rather than an automatic bridge generator.

Depth assistance remains minimal: calmer camera rotation, head/tail separation and existing contact effects. No contact-shadow projector, extra per-droplet query, targeting snap or new UI was added. Human depth-perception feedback will determine whether more is necessary.

## Withered anticipation and sound

Existing attack states now drive distinct preparation, contact/execution and recovery poses. The body lowers, arms draw back, then swing at the existing contact moment and relax through recovery. Movement lunges also receive preparation cues. Attack range, damage, anticipation/recovery timings and cooldowns are unchanged; no additional attack type was introduced.

Inspection found a long pitched Cry on melee wind-up, while movement lunges had no dedicated sound cue. That attack trigger now uses a short tension/breath cue; existing execution transitions use a short filtered-air whoosh without a pitched bass sweep. The other improved cries, wood impacts, voices and spatialization remain. This is the localized correction to the probable spring-like trigger; final sound identity remains a listening/playtest judgement.

Liquid strikes and tactical freezing both interrupted a pending attack in native checks, without an attack being scored. New cues reuse the same eight world-space voices.

## Earlier waterfall buttress — confirmed location

The user confirmed the screenshot refers to the earlier middle-lake waterfall ledge, not the fountain approach. Dressing is confined to that buttress and its immediate surroundings.

- Existing starting/gathering ground and river water remain accessible.
- A crystal pair and local light identify the existing shoulder near29/26/48.
- A taller pair identifies the sheltered upper catchment near35/31/52. Its centre was checked from the intermediate shoulder and raised after an initially obscured view.
- Short worn-ground clearings mark supported launch/landing/onward areas. Reused vegetation clusters and fallen-root geometry frame the gathering space and pool.

The existing shoulder, upper catchment and water-assisted height difference remain. There is no new staircase, walking bypass, terrain mesh, water source or collision barrier. The original source-to-shoulder, upper catchment and recovery traversal checks still pass.

The addition is 518 static triangles in seven renderers, plus two5.5m shadowless lights. It reuses existing meshes/materials and creates no decoration colliders, animation or valley-wide scattering. General valley geography, reveal, fountain approach and encounters are preserved.

## Settings in Unity

Edit serialized Inspector values, not script defaults.

| Component | Settings |
| --- | --- |
| Player → **First Person Look** | `Reduce Look While Bending`, `Bending Look Multiplier`0.6. Turning off the toggle restores100% look and coupled guidance. Base mouse sensitivity is unchanged. |
| Player → **Stream Manipulator** | Independent guide lead limits180° horizontal/80° vertical by default, preserving broad gestures; existing depth sensitivity/minimum/maximum remain. Lowering guide limits intentionally constrains relative guidance. |
| Water → **Water Stream** | `Deliberate Sculpting` toggle; `Minimum Extension Speed`0.08m/s, `Active Tail Travel Fraction`0.08, `Extension Grace`0.65s, `Recollection Speed`14m/s, `Recollection Response`2.2, `Rapid Return Speed`2.5m/s. Freezing automatically protects the guide. Disabling the toggle restores legacy catch-up parameters. |
| Water → **Water Droplet Renderer** | `Tail Visual Scale`0.45, `Neck Visual Scale`0.78, `Head Volume Share`0.85. For the06A silhouette, set all three to1. Existing spray capacity64 and rendering detail remain. |
| Standard Withered → **Withered Presentation** | `Windup Crouch`0.17m, `Windup Arm Draw`48°. Multi-select standard actors for consistent changes. |
| Standard Withered → **Fire Ghoul** | Existing0.65s attack anticipation/1.15s recovery; `Attack Execution Duration`0.12s affects presentation, not an extra damage window. |
| Player → **Withered Soundscape** | Existing volume, spatial attenuation and voice cap; Tension and Whoosh join the existing generated clip bank. Dynamic swirling-water audio remains banked. |
| Scene root **Combat06B - waterfall buttress composition** | Crystal pairs, local lights and three combined decoration meshes. Existing Night Guidance controls illumination. |

Runtime scripts changed: `FirstPersonLook`, `StreamManipulator`, `WaterStream`, `WaterDropletRenderer`, `FireGhoul`, `WitheredPresentation`, `WitheredLocomotion`, `WitheredSoundscape`. No new runtime framework or component type. Editor authoring/evidence/validation helpers are `Combat06B*.cs`; three derived static meshes are in `Assets/Prototype/Combat06B/`.

## Validation and limitations

38 focused native checks pass:100/60% look and unscaled guide/swipe/physical motion; slow/fast shaping at close and middle distances; fast idle recollection; bounded integration and unchanged water quantities; actual slow/fast ice bridge crossings; silhouette contrast; attack phases; short bounded audio; destination sightlines; source accessibility; original buttress ice traversal; preserved three/four-strike durability, launches and tactical freezing at30/60/144Hz. Two additional checks confirm liquid and freezing interruption.

17 actual Play Mode checks passed for chapter, tutorial skip and restart with programmatic positions and interaction entry points. These are not human mouse/keyboard usability tests. Camera comfort, off-centre guidance, grace duration, head size, sound quality and navigation clarity still need playtesting. No rendered-FPS claim is made.

Runtime work stays within the existing water, particle and audio pools. Recollection reuses spring integration and collision handling; rendering reuses one cosmetic head and the64-particle spray pool. The only scene lighting additions are the two local shadowless lights.

Technical limits retained: legacy banked catch-up fields remain for reversibility; physical water and its enlarged cosmetic head intentionally have different contact extents; guidance has no target assistance; short synthetic cues remain placeholders. No camera smoothing, new abilities, automatic construction, new enemy variants or comprehensive art/terrain rewrite.

## Evidence

Matched native scene renders and arranged physical water/velocity fixtures, not human freehand gameplay.

| Water silhouette | |
| --- | --- |
| Before | ![06A-style silhouette](../../Builds/Combat06B/water-original-silhouette.png) |
| Revised | ![Larger head and tapered tail](../../Builds/Combat06B/water-revised-silhouette.png) |

![Localized buttress composition](../../Builds/Combat06B/buttress-1-after-day.png)

[Launch view at night](../../Builds/Combat06B/buttress-0-after-night.png), [before](../../Builds/Combat06B/buttress-0-before-night.png). Audio samples: [tension](../../Builds/Combat06B/Tension.wav), [whoosh](../../Builds/Combat06B/Whoosh.wav). Before/after traces, bridge-support results and input comparison are alongside them.

Pre-change checkpoint: `.checkpoints/Combat06B/before.zip`. Preserve the MVP checkpoint and unrelated work. No commit/push. Await human approval before Terrain04E.
