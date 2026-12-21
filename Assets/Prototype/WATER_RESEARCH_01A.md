# Water Research01A — manipulation and fluid comparison

Historical report. Superseded by [Core09B Revision](CORE_MECHANICS_09B_REVISION.md): independent mouse look restored; unified manual water guide, camera-only target lock, scroll depth and definitive Continuous B. Prior activation/comparison menus and generated attack curves are archived. The horizontal/adaptive camera experiment is rejected.


Variant B is human-approved and active in [Core Mechanics09A](CORE_MECHANICS_09A.md). Historical comparison report below; archived references remain available. No water-rendering overhaul, Core08C tree work or subsequent research was undertaken. No commit/push.

## Switch during Play Mode

Open **Valley01** and collect water. Use **Aquarius → Water Research01A**:

| Mode | Purpose |
| --- | --- |
| Reference - current ribbon | Complete approved08B reference: existing dynamics and surface. This remains the saved starting mode. |
| Reference - original droplets | Closest practical original droplet drawing: one mesh particle per simulated unit, original size/stretch, without a synthetic head or ribbon. Approved08B gameplay/physics remain. |
| A - droplets | Original individual-unit representation with shared experimental leading concentration, reversal and recollection dynamics. |
| B - continuous | Rounded, volume-scaled, continuously tapering surface following the same experimental simulated water. |
| C - hybrid | The B surface with a reduced central volume plus every third real simulated droplet independently visible. Same simulation as A/B. |

You can change mode while holding the same water. The menu is an Editor-only development tool; it does not add gameplay bindings or change H controls. **Select live comparison** selects the water object. Its **WaterResearchComparison** Inspector contains the mode and shared tuning. Play Mode tuning does not persist after stopping. Switching references changes the profile used for subsequent simulation steps without resetting the existing water, so reset/redraw and repeat the same gestures for a fair dynamics comparison.

The original reference reproduces the recovered pre-metaball renderer's appearance, not an unsafe rollback of the entire historical game. Its old renderer is preserved at `.checkpoints/WaterResearch01A/droplet-original-WaterDropletRenderer.cs`; the approved08B project is preserved in `before.zip`. The earlier pre-Core07 source is also archived for inspection. Current controls, collision safety, combat and quantity accounting remain in both references.

## Findings and changes

The current continuous surface still uses the original droplet simulation. The renderer replaces almost all airborne controlled droplets with one surface; it averages nearby droplet positions into a centreline and formerly used a nearly uniform, flattened cross section. This masks individual inertia and internal motion, even when the real units are moving. That is a confirmed representation difference, not evidence that the renderer itself slows physical water.

There is actual physical resistance as well: the requested guide is smoothed, then droplets follow it through spring/drag forces. Approved08B already improved fast Ctrl response. The existing extension system can retain its extension state for0.65seconds after input stops, delaying recollection. Simply raising maximum speed would leave these behaviours and the visual masking in place.

A/B/C therefore share one localized experimental profile:

- Redistribute the existing units along the guide so more occupy its leading portion, with gradually changing lane width. No units are added and impact radii remain unchanged.
- Increase fast leading spring response modestly and brake opposing leading velocity on reversal. The tail retains its history, spring resistance and internal motion.
- Reduce stationary extension grace to0.16seconds and increase passive recollection speed from14 to16.8m/s. Fast moving tails catch up at a modest additional rate; slow deliberate extension retains its existing treatment.
- Keep the14m maximum extension, existing close-depth/guide boundaries, swept collision checks, water quantities, tail-to-tip freeze order and suspension of recollection while freezing.

B/C reuse the existing32-ring/12-side mesh (768 triangles). Rounded cross sections have a broad front and continuous taper, without appending a separate spherical head. Mesh thickness scales with selected quantity and path length instead of using a uniform ribbon width. Spatial smoothing has no time-based following lag. Rounded end caps avoid flat discs where the leading units cluster closely together. C exposes54 of160 simulated units in the test body; its central cosmetic volume is reduced accordingly. Rendering changes never move the actual units.

The guide-boundary reserve is identical across representations. Changing the displayed head size therefore does not independently change the player's permitted gesture area. Original ordinary camera input and Ctrl camera lock are untouched.

## Tune

On the existing water object, **WaterResearchComparison**:

| Setting | Initial value | Use |
| --- | ---: | --- |
| Leading Concentration | 1.55 | Density towards the front;1 removes the phase redistribution. |
| Fast Head Response | 1.3 | Additional leading spring response during fast gestures. |
| Reversal Braking | 8 | Brake leading velocity opposing the new direction. |
| Stop Grace | 0.16s | Delay before passive recollection. |
| Recollection Multiplier | 1.2 | Multiplies the existing14m/s passive return speed. |
| Moving Tail Follow | 2.5m/s | Additional catch-up during fast input; slow construction is preserved. |
| Tail Taper | 0.48 | B/C tail thickness relative to the body. |
| Visual Smoothing | 0.25 | B/C spatial centreline rounding, without temporal delay. |
| Secondary Intensity | 0.65 | Bounded shared movement spray and subtle motion sound. |

Existing **WaterStream → Maximum Stream Length** remains the extension limit. Existing **StreamManipulator** and **WaterStream** precision parameters from08B still govern Ctrl input/following. Existing **WaterDropletRenderer** size/material parameters remain available, but extensive material/transparency work is deferred.

## Minimal feedback and performance

A/B/C reuse the existing64-particle cosmetic spray pool: movement emissions require meaningful speed, and reversals produce small directionally biased bursts with a cooldown. These cosmetic particles have no water quantity, colliders or impact contribution. Existing scored impact splashes and strong splash sounds are preserved. A quiet existing water clip is triggered by meaningful motion changes, with a0.4-second gate, without camera shake, hitstop or additional impact events. No dedicated audio assets or fluid simulation were introduced.

All modes use one WaterStream and the same accumulated-impact accounting. There are no additional per-droplet collision queries or per-frame mesh allocations. B/C reuse fixed mesh arrays; A only draws the existing units. Hybrid does more presentation work than either alone. Warm renderer-only measurements and allocation results are in `Builds/WaterResearch01A/metrics.txt`; they exclude simulation, GPU cost, combat and whole-game frame time. Human live performance remains to be assessed.

| Warm renderer-only CPU,160 units | ms/call |
| --- | ---: |
| Current ribbon reference | 0.220 |
| Original droplet reference | 0.070 |
| A | 0.069 |
| B | 0.217 |
| C | 0.194 |

These short editor measurements vary between runs and do not rank total gameplay performance. A draws more triangles than the fixed surface despite requiring less CPU work in this fixture.

## Validation and playtest

55 focused checks pass, plus the approved45-check08B regression. Each experimental variant supports repeated Ctrl reversals, leading follow, physical recollection, genuine internal movement, slow deliberate extension, progressive freezing of all160 units, native walking across the resulting ice bridge and strong tree breakage without water consumption. Each produced the same8.40m slow bridge and0.476m stationary X span in the arranged fixture. Switching all five rendering modes preserves positions, velocities, count and the guide-boundary reserve. Warm rendering measured zero managed allocations over200 calls per mode.

32 native Play Mode checks pass, covering the comparison defaults, Ctrl lock/release, live A/B/C switching, tree breakage, combat feedback gates, tutorial skip, fountain conclusion and scene restart. These use programmatic input/poses through actual Unity frames, not physical keyboard or freehand play. See the final `playmode-smoke.txt` for exact results.

These are scripted native-input/position fixtures, not a human freehand recording. Static comparison screenshots use identical water positions and matching cameras:

- [Original droplet reference](../../Builds/WaterResearch01A/OriginalDropletReference.png)
- [Current ribbon reference](../../Builds/WaterResearch01A/CurrentRibbonReference.png)
- [A — droplets](../../Builds/WaterResearch01A/A_Droplets.png)
- [B — continuous](../../Builds/WaterResearch01A/B_Continuous.png)
- [C — hybrid](../../Builds/WaterResearch01A/C_Hybrid.png)

For human comparison, use the same source, quantity, guide distance and camera position. Try stillness, slow arcs, fast horizontal sweeps, repeated reversals and stopping in each mode. Then construct a long bridge slowly, freeze/melt it, strike standard Withered, tactically freeze them and break an existing tree. Compare perceived fluidity, control, mass, clarity and live FPS. Technical timings do not select a winner.

## Limits, willow and queued work

The continuous/hybrid surfaces remain cosmetic approximations. B/C round and taper the liquid more naturally, but can still fold or self-intersect on tight reversals. Frozen geometry continues to use real simulated positions and its existing continuous construction system. Visible liquid thickness, cap extent and frozen silhouettes can differ; existing sharp ice edges remain recorded for later work. No extensive ice geometry rewrite, transparency overhaul or shader work is included.

The original supplied `WillowTree.fbx` is preserved under `.checkpoints/WaterResearch01A/supplied/`, with source metadata in `willow-source.txt`. Isolated import: one mesh,4,564 vertices,5,240 triangles, UV0 and two submeshes/materials (`M_WillowLeaves`, `M_WillowTrunk`). Imported materials have unresolved textures. FBX references `TEX/T_GradientLeave_C.png`, `TEX/WillowLeaves_O.png` and `WillowTree.psd` in the supplied model's original directory; those files are present there. Leaves need an appropriate alpha/cutout material and texture binding; trunk texture/export and collider/LOD requirements must be addressed during future integration. The FBX was imported only in the isolated validation project, not into the playable valley.

Core08C backlog: larger, easier-to-break, more naturally formed dead trees; living vegetation; recognizable willows near water; evaluate this supplied model. No tree assets, destruction thresholds, terrain or sources were changed here. Cross-world water consistency, transparency, advanced particles/materials and full dynamic motion audio remain future research.

Await human feedback before choosing a variant, removing reference paths or beginning Water Research01B.

## Modified files

- `Assets/Scenes/Valley01.unity`: adds one comparison component and reference; existing scene content is preserved byte-for-byte outside its GameObject component list.
- `WaterStream.cs`: shared optional physical profile on the current simulation.
- `WaterDropletRenderer.cs`: original/A/B/C display paths using existing particle/surface buffers.
- `WaterGameFeel.cs`: quiet, gated reuse of an existing water sound.
- New `WaterResearchComparison.cs`, plus three Editor helpers for mode selection/inspection, focused validation and Play Mode checks.
- README, development queue and this report. No tree, terrain, material, ice-generation or enemy source changes.
