# Core Mechanics 07 — controls, flowing water and physical practice

Historical Core07 report. Human playtesting identified impact inconsistencies now addressed by [Core08A](CORE_MECHANICS_08A.md). Current controls, ribbon and onboarding remain. Terrain04E has not begun.

## Controls and water appearance

Ordinary exploration and ordinary bending both use the original100% camera sensitivity. Ordinary water guidance again follows the camera-forward ray plus the existing neutral offset, without an independently accumulated gesture angle or reduced look multiplier. Ordinary bending no longer adds experimental FOV; existing sprint/fall FOV remains.

Ctrl retains the approved full-gesture camera lock, camera-relative soft boundary, scroll depth, movement and progressive freezing. Entering precision begins at the existing target. Releasing Ctrl immediately restores full look response and smoothly returns any residual precision offset to the normal neutral position, without reacquisition or camera backlog. The existing camera owner retains the10-degree precision FOV only during Ctrl lock. Contextual crouching remains unchanged outside held-water precision.

The supplied reference informed a broad, continuous ribbon rather than a large ball and thin tail. The same small reusable surface now spans the held body, with rounded ends, an elliptical section, gently varying thickness and a front only modestly thicker than the rear. Covered particle bodies are omitted; existing loose droplets and secondary spray remain. Resting water rounds into a compact form. No new shader, fluid grid, damage volume, usable water or freeze geometry was introduced. Physical water quantities, resistance, rapid recollection and deliberate extension remain unchanged.

The unsuccessful ordinary-bending experiment is inactive, with old serialized/editor compatibility fields hidden. Its recoverable source and scene are in `.checkpoints/CoreMechanics07/before.zip`; earlier pre06B control references also remain. There is no second active camera implementation. Use checkpoint comparisons rather than blindly restoring old files over later work.

## Safe environmental interaction

The new scene root **Core07 - safe water momentum practice** contains six reusable props beside the first post-power cave puddles: two branches, two logs and two stones. Existing stone/bark materials and simple combined geometry are reused. The central walking route, cave walls, puddles, leaks and traversal geometry are unchanged. These are optional objects, not a blocking target exercise.

One **WaterResponsiveProp** component serves every prop. It reuses **WaterStream.TryGetLiquidMotion** and the existing shared **WaterImpactTuning** thresholds, then applies bounded impulses to ordinary Rigidbody components. Mass provides resistance. Sustained contact is one strike; separation, slowing or a meaningful reversal rearms it. Water is neither created nor spent by an impact.

Existing splash and spatial sound pools supply water/wood/stone feedback. Props use simple colliders, damping, a speed cap and sleeping physics. Liquid sampling is staggered, capped to the nearby practice area and inactive during blocked/pre-power contexts; it adds no continuous overlap/raycast queries. Reset restores the authored pose. Lost props recover even when the player is distant, preventing endless off-stage falling. No destruction, inventory or valley-wide distribution was added.

## Onboarding review

| Existing stage | Outcome |
| --- | --- |
| Awakening, movement, sprint and pre-power shove rock | Preserved, including established instructions and F shove. |
| Rescue, E placement, conversation choices and power transfer | Preserved. |
| Draw, shape and distance adjustment | Existing controls retained. Ctrl-only intentional gestures now count as sculpting; holding Ctrl during passive settling does not. |
| Physical momentum practice | One short MOUSE card: sweep into loose objects; faster gestures hit harder. Observation advances without requiring any hit quota. |
| Sculpting, progressive freezing, melting and temporary ice | Existing LMB rules retained: click to finish progressive freezing; click aimed ice to melt. Freezing has priority when holding water. |
| Existing construction challenges | Optional HOLD CTRL card introduces locking the view to shape precisely after basic shaping/freezing experience. It does not gate traversal. |
| Companion guidance, gourd and valley arrival | Preserved. Physical E pickup, hold Q extraction and contextual hold E refill/return remain. |
| First Withered | Concise nonblocking advice now connects moving-water strikes, stronger sweeps, reversals and tactical freezing in place. No claim that freezing is a damage shortcut. |
| Full tutorial skip and H menu | Added lessons/controls complete and register correctly; acquired powers/gourd, quest, nightfall and chapter progression remain. |

Mechanical cards still use the existing presentation owner. No duplicated tutorial overlay or story rewrite. The legacy controls overlay now describes F as shove; archived guided-construction dialogue remains banked behind the existing disabled/freeform configuration.

## Settings and where to find them

Open **Assets/Scenes/Valley01.unity**. Use **Aquarius → Core07 → Open momentum practice** to select/frame the prop group. Edit serialized Inspector values outside Play Mode.

| Component | Settings |
| --- | --- |
| Player / First Person Look | `Enable Bending Focus` and `Allow Bending Camera Lock` enable the approved Ctrl precision feature. Ordinary sensitivity always uses the base `Mouse Sensitivity`. The old bending multiplier is inactive. |
| Player / First Person Head Bob | `Bending Fov Increase`10, `Bending Fov Blend Speed`8; these now apply to precision lock only. Existing movement/FOV limits remain. |
| Player / Stream Manipulator | `Gesture Responsiveness`1 and `Manipulation Area Fraction`0.8 tune Ctrl precision. Existing `Held Offset Blend Speed` smooths return to the ordinary neutral point. Scroll depth limits/sensitivity remain. |
| Water / Water Droplet Renderer | `Ribbon Leading Thickness`1.2, `Ribbon Tail Thickness`0.95, `Ribbon Width`1.8, `Ribbon Depth`0.85. `Smooth Leading Surface` toggles the continuous surface. Old particle fallback proportions are less exaggerated: head share0.15, tail scale0.9, neck scale1. |
| Each practice object / Rigidbody | Branch mass0.45kg, log1.8kg, stone6kg; linear damping0.45, angular damping1, sleep threshold0.03. |
| Each practice object / Water Responsive Prop | Weak/strong impulse0.35/9; minimum speed0.65m/s; maximum speed9m/s; sample interval0.06s; activation distance18m; strike interval0.18s; rearm0.08s; reversal55degrees; recovery bounds. Shared combat thresholds remain in the assigned WaterImpactTuning asset. |
| Player / Waterbending Education | `Practice Props` references the six objects; `Momentum Practice Duration`7s. A successful observed impact may finish the observation after3s; no hit is mandatory. |
| Water / Water Stream | Existing extension/recollection settings remain independent and unchanged. |

## Validation and cost

54 focused native checks pass:100% ordinary camera/ray guidance, Ctrl bounds/reversals, seamless entry/exit, depth scrolling, movement, FOV restoration, progressive freezing while locked and exact melt accounting. Compact/curved/vertical meshes have finite normals/positions and retain physical authority. Native weak/strong prop impulses, mass resistance, repeated-contact gating, reversals, reset, distant recovery and optional lessons pass. Existing slow/fast shaping, rapid recollection, two actual ice bridges and combat durability/tactical freezing pass at30/60/144Hz.

23 actual Play Mode checks pass on the delivered scene, including Ctrl manipulation, hitstop restoration, complete tutorial skip with added learned controls, staged encounters, deliberate fountain interaction, rejuvenation/name reveal, chapter completion and restart. Props settle to sleep and do no liquid polling during distant valley progression; restart recreates exactly six. Inputs, positions and progression fixtures were supplied programmatically. These are not human mouse/keyboard usability tests. Early added fixtures incorrectly inherited already-completed skip state or compared an interpolated Transform with a freshly reset Rigidbody; correcting those fixtures resolved their failures.

A native Rigidbody fixture measured weak/light0.583m/s, strong/light9.000m/s and strong/heavy1.500m/s. Continuous same-direction contact scored once; reversing allowed another hit, without changing water quantity.

Warm native Editor renderer CPU for600 compact160-unit calls was0.1419ms/call. The surface is fixed386 vertices/768 triangles with reused arrays, versus the previous head/neck mesh194/384. It replaces the covered held-particle geometry and uses the existing material/spray. Six Rigidbody props, six simple colliders and shared bounded effect/audio pools are confined to this room. This excludes GPU/frame pacing and is not a gameplay FPS measurement.

Representative native renders: [flowing ribbon](../../Builds/CoreMechanics07/water-ribbon.png), [practice area](../../Builds/CoreMechanics07/momentum-practice.png), [preceding silhouette](../../Builds/CoreMechanics07/water-before.png). The ribbon comparison uses matching arranged water positions, velocities, lighting and camera. These are static evidence, not freehand gameplay recordings.

## Scope and limitations

Runtime changes: FirstPersonLook, FirstPersonHeadBob, StreamManipulator, WaterStream (read-only sampling interpolation), WaterDropletRenderer, WaterbendingEducation, MechanicCues and WitheredEncounter, plus the single new reusable WaterResponsiveProp. FirstPersonMotor and combat balance are preserved. Scene changes are five existing configuration records and56 new records for the six props/root. Two shared wood meshes and editor authoring/validation helpers are added. README and the development queue are updated.

The ribbon is a cosmetic surface following the physical particles; ice snapshots and damage contacts still use actual water. Crossings/reversals can fold or self-intersect this inexpensive mesh, and low-density shapes can look tube-like. Water appearance, control comfort, prop satisfaction, instruction timing and gameplay FPS require human testing. Contact detection approximates simple prop shapes, and off-stage recovery deliberately returns lost practice objects. No remaining focused failures; old experiment-specific camera/silhouette assertions are superseded by this suite.

Unrelated changes and recoverable checkpoints are preserved. No commit/push. Stop and await human approval before Terrain04E.
