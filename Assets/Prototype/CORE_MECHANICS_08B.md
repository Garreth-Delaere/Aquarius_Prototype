# Core Mechanics 08B — environmental destruction and Ctrl response

Human-playtested. Water representation feedback continues in [Water Research01A](WATER_RESEARCH_01A.md); tree size/fragility feedback is banked for Core08C. Historical implementation report below. Combat07 has not begun. No commit or push.

## Playtest and tuning

Open `Assets/Scenes/Valley01.unity`. Hold Enter for one second to reach the cave mouth, collect water, then compare normal bending with rapid Ctrl-locked swipes and reversals. Also try slow Ctrl construction and progressive freezing. The ordinary camera, Ctrl camera lock and water damage settings are unchanged.

Select **Player → StreamManipulator** in the Inspector, under **Camera-relative bending area**:

| Parameter | Initial value | Effect |
| --- | ---: | --- |
| Precision Fast Gesture Gain | 1.45 | More guide displacement during fast Ctrl gestures; slow gestures retain existing gain. |
| Precision Soft Edge | 0.2 | Fraction of the finite manipulation area that eases towards its boundary. Central movement and inward reversal respond immediately. |
| Precision Gesture Rise Speed | 36 | Faster Ctrl swipe-speed response; ordinary input remains at18. |

Select the **WaterStream** component on the existing water object, under **Ctrl fast-gesture response**:

| Parameter | Initial value | Effect |
| --- | ---: | --- |
| Precision Guide Multiplier | 2.2 | Guide follow response during fast Ctrl gestures. |
| Precision Head Acceleration | 1.6 | Leading water's spring response; tail resistance remains. |
| Precision Speed Multiplier | 1.5 | Raises the guide/head speed ceiling during fast Ctrl gestures. |
| Precision Reversal Braking | 16 | Removes velocity opposing a new guide direction. |

These physical multipliers blend with measured swipe speed and apply only while holding water with Ctrl active. No snapping, extra damage, new controls or global sensitivity changes. Slow input tends towards the existing physics. Release/reset clears the temporary profile. Existing swept collision safety remains active.

## Outdoor interactions

New scene root: **Core08B - optional valley interactions**. The editor menu **Aquarius → Core08B → Open valley interactions** selects it.

Eighteen small Rigidbody props form six deliberately sparse pockets: lower lake bank, lower combat/walking bank, quiet western middle-lake bank, waterfall bank, northern walking passage and upper approach. Each has a loose branch/debris piece, small log and stone. Five brittle trees accompany the first five pockets. Existing cave props, sources, terrain and mandatory challenges are preserved. Nothing must be destroyed to progress.

Props reuse `WaterResponsiveProp`, the shared08A accumulated impact calculation, existing meshes/materials, simple colliders and mass-dependent forces. Tune **Mass** on the Rigidbody and **Impact Resistance**, **Weak/Strong Impulse**, **Launch Lift**, **Maximum Speed** on the prop component. Deliberately different masses retain dramatic light-object reactions and heavier resistance. Recovery bounds return a lost prop to its authored location.

Only the new outdoor props enable **Sleep When Distant**. A slow, supported prop more than its18m activation distance away can sleep after1.5seconds below1m/s. Support comes from existing collision contacts; no ground-query polling was added. Nearby props, unsupported/airborne throws and fast-moving objects remain dynamic. Ordinary impact/contact can wake sleeping bodies. The original six cave props retain their defaults.

## Reusable dead tree

Prefab: `Assets/Prototype/CoreMechanics08B/Fragile dead tree.prefab`.

Existing dry bark, crooked log and forked-branch meshes form five predefined crown/trunk/branch sections plus a low stump. Five capsule contacts share one impact accumulator; overlapping branch contacts count each water unit once. Weak contact bends the crown subtly, meaningful impacts increase recoil and sufficient fresh moving bulk detaches the five sections once. The stump remains. This is a whole-tree first iteration, without individual branch health.

Select a scene tree's **WaterBreakableTree** component to tune:

- **Break Momentum Threshold220**, multiplied by **Resistance1.1**; **Minimum Break Speed6m/s**.
- **Recoil Degrees7**, **Sample Interval0.06s**, **Activation Distance24m**.
- **Fragment Lifetime18s**.

To place additional instances manually, assign the existing WaterStream, onboarding story, impact tuning, shared environmental fragment pool and Withered soundscape references. The prefab stores the reusable geometry/contact configuration; the existing five scene instances supply these scene references. Do not copy entire pools for every tree.

The tree reuses Withered fragment flight/settling and existing Twig/Fracture/Lethal wood sounds plus dust/splinters. Fragment movement follows incoming horizontal force with bounded lateral scatter and vertical arcs. Ground endpoints are projected once at breakage. No runtime fracture, fragment Rigidbody, ragdoll or per-particle physics query is introduced. Trees avoid the hard-impact camera/hitstop burst.

The separate **Bounded environmental wood fragments** pool keeps at most8 sets, with at most2 in flight. Each tree contributes5 visual sections; settled sections combine into one material draw per tree and expire. Existing Withered corpse limits24/4 are preserved. Shared soundscape voice and particle budgets remain unchanged. Supported distant sleeping, distance-gated staggered impact sampling and no idle crown transform writes limit ongoing work.

## Validation and evidence

45 focused native checks pass: matched Ctrl/ordinary traces, immediate inward reversal and finite bounds; weak/strong tree response; overlapping contacts counted once; branch collision, directional fragments, combined settled geometry, expiry/reset and simultaneous destruction limits;18 outdoor props plus6 preserved cave props; mass/torque accounting; approved combat, tactical freezing, durability, camera controls, actual generated ice bridges and Withered fragments.

Matched four-second world-target sine traces measure the physical leading cluster:

| Trace | Prior mean target error | Revised mean target error |
| --- | ---: | ---: |
| Ordinary fast | 0.65277m | 0.65277m |
| Ctrl fast | 0.65277m | 0.39948m |
| Ctrl slow | 0.19243m | 0.19215m |

The identical fast target gives about39% less Ctrl tracking error. These are arranged native-physics traces, not human freehand input or an FPS benchmark. The historical08A test expecting six props globally is superseded by explicit checks for six original cave props plus eighteen outdoor props; its relevant impact/combat/freezing checks still run.

28 actual Play Mode checks pass, exercising tree breakage, unchanged water quantity, Ctrl lock/release, tutorial skip, staged encounters, fountain completion, dormant props and fresh chapter restart. All18 outdoor props were sleeping by chapter completion in this run. See final logs in `Builds/CoreMechanics08B/` for exact results.

[Intact dead tree](../../Builds/CoreMechanics08B/dead-tree-intact.png) · [Directional break](../../Builds/CoreMechanics08B/dead-tree-breaking.png). Matching static native renders with arranged water and velocity; not a freehand gameplay recording.

An initial live run found slowly rolling/jittering distant outdoor props. The scoped supported-rest safeguard addresses this instead of allowing distant physics to run indefinitely. Early failed placement fixtures, superseded all-props-idle assertions and intermediate logs are retained as development evidence; final validation results are recorded separately.

## Limits and next step

Human playtesting must assess rapid reversing feel, slow construction precision, destruction satisfaction, route clearance during normal exploration and live FPS with combat/water active. Placeholder tree artwork/audio and projected cosmetic debris trajectories are intentional. The finite first iteration does not simulate arbitrary fracture or persistent physical branch piles. No gameplay-FPS improvement is claimed from the structural safeguards alone.

The outdoor root can be disabled for an environment-only comparison. Set physical precision multipliers to1 and reversal braking to0 to reduce the fast-follow boost; this does not restore the former input boundary easing. For an exact prior-controls A/B, use the scoped baseline files from `.checkpoints/CoreMechanics08B/before.zip` in an isolated copy. Preserve unrelated work when restoring.

Water Research01 now explicitly includes consistency across lakes, rivers, waterfalls and manipulated water: colour, transparency, surface appearance and motion. Also banked: rubber-like appearance, insufficient transparency/secondary particles, head-to-tail distribution, sharp geometry artifacts, liquid/ice silhouette mismatch and missing dynamic motion audio. No water-rendering experiment is included here.

Await human playtest approval before Combat07.
