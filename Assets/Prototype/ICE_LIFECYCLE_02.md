# Ice Lifecycle 02 and Environmental Readability

Unity 6000.3.26f1 / existing URP and Input System. Scene: `Assets/Scenes/Valley01.unity`.
Ice Lifecycle 01 is human approved. This iteration awaits human playtest approval. No commit or push.

## Ice timing and interpolation

| Region | Previous stable / melting | Updated stable / melting | Total |
| --- | --- | --- | --- |
| Outdoor | 20 / 10 s | 5 / 25 s | 30 s |
| Tutorial | 40 / 20 s | 10 / 50 s | 60 s |

Select **Drawn water - persistent droplets > Water Stream**. The editable phase controls are at the bottom of the Inspector. Changes apply to newly frozen structures. Script defaults match the new melting durations. The original PillarCourse scene file remains intact; fields absent from its older serialized data inherit the current script defaults.

Existing melting interpolation is retained: each cross-section scales linearly around its lower edge, while its route stays fixed. Width and thickness both decrease, so remaining volume is `(1 - applied fraction)^2`. This loses volume more quickly early in melting and slows toward the end; it does not hide deterioration until a late acceleration. Halfway through melting, half the initial width/thickness and one quarter of the water remain. Manual thaw uses that actual applied geometry fraction.

The existing **16 stages** and **maximum two collider updates per frame** are unchanged. There are at most 15 nonzero geometry updates before removal: approximately one every 1.56 seconds outdoors / 3.13 seconds in the tutorial, instead of 0.625 / 1.25 seconds. First physical reduction is approximately 6.56 / 13.13 seconds after freezing. Updates may defer/coalesce under accumulated load. Geometry remains staged rather than perfectly continuous; increasing stages would increase cooking work and is not part of this iteration.

Approved width, side flare, remaining-water accounting, underfoot freezing, hover/anchoring, safe climb retarget/cancellation and cleanup remain unchanged. No new meltwater particles or pools.

## Shared surface detail

Assets live in **Assets/Prototype/Valley/Readability02**:

- `GroundDetail.png` and `RockDetail.png`: deterministic 256-square seamless grayscale textures, mipmapped and compressed on import.
- `M_GroundDetail`, `CourseRockDetail`, `CourseWoodDetail`: shared materials retaining the original palette; only Valley01 renderer references change. CourseWood is the existing natural cave floor material.
- Existing **Universal Render Pipeline/Lit** shader and lighting are reused. There is no new runtime shader, normal map, parallax or environmental post-processing.
- `UV-*.asset`: cached render-only mesh variants with automatically projected planar texture coordinates. Original vertex positions, normals, triangles and collider meshes remain unchanged; no vertex splitting. Variants are reused when source mesh and scale match. This gives the existing UV-less rocks metre-scale texture detail without manual UV authoring or per-frame work.

Select a shared material asset to tune **Base Map tiling**, **Base Color**, and **Smoothness** through the standard URP material Inspector. Initial tiling: ground 0.65, rocks/cave 0.45 repeats/metre. The grayscale textures have a mean near 0.5; material RGB tint is doubled to retain the original average palette after multiplication. This is a technical compensation, not an intentional palette redesign. Keep the standard shader and shared references when experimenting. For an original flat look, assign the corresponding original material from Assets/Prototype/Materials to the renderer; the render-only UVs have no effect on an untextured material.

Original shared materials, authored mesh assets, colliders, transforms, source layout and disabled expensive decoration remain unchanged. The scene uses render-only variants rather than changing collision geometry. There is no runtime texture generation or material instantiation. Automatic planar projection may leave subtle seams where a smooth surface changes its dominant orientation; this is placeholder detail, not final environmental art.

## Sky references

`ReadableSky.mat` copies the existing procedural skybox and enables its sun disk (size 0.045). The scene sun is explicitly linked to the existing directional light; that light's transform/intensity are unchanged. Tune **Sun Size** on this material; it is assigned in the scene Lighting environment settings.

**Readability 02 - static sky references** holds one mesh of six static cloud cards (12 triangles), one shared transparent URP Unlit material and one 256-by-128 alpha texture. Cards have no shadows, probes, colliders, scripts, volumetrics or dynamic facing. Toggle the root's active state for comparison; adjust tint/opacity using `Cloud.mat` Base Color. The mesh asset stores the card positions/sizes; they are deliberately fixed for the current valley footprint.

Clouds are outside the playable geometry; cave ceilings should occlude them naturally. No island exterior, weather, day/night, bloom, lens flare, waterfall or new level geometry.

## Validation and playtesting

Editor check: **Aquarius > Ice Lifecycle 02 > Validate Tuning And Readability**. Reports/previews are in `Builds/IceLifecycle02Preview` (ignored output). The builder is an explicit one-time migration; it refuses to overwrite an already-applied iteration. It does not run on scene load.

Playtest independently:

1. Freeze fresh outdoor ice. Confirm early visible reduction, comfortable broad initial surface, gradual loss until about 30 seconds and no invisible support afterward.
2. Repeat inside the tutorial region for the 60-second lifetime. Stand, jump and attempt climbs during melting. Manually thaw once midway: it should return less water, not duplicate the initial mass.
3. Walk the cave and valley without bending. Look for floor motion cues, readable ledges and low-noise surface detail. Compare the matched before/after screenshots.
4. Look around outdoors for clouds and the sun; check several valley positions, then return to the cave to confirm the roof occludes the sky.
5. Compare live FPS before bending and with many ice structures on the actual target machine. Render-request timings are controlled editor observations, not gameplay FPS.

## Next checkpoint

Stop for human approval. Then return to functional gameplay: landmark objectives/collectibles, immediately testable portable water storage, and progressive freezing while manipulating the remaining water. Narrative gourd acquisition, awakening/faerie, waterfall and floating island presentation remain banked. Do not extend environmental polish before these priorities.


## Delivered changes and verification

Modified existing files: WaterStream.cs (two default melting durations only); Valley01.unity (two duration fields, shared material references, render-only UV mesh references, skybox/sun and cloud root); IceLifecycle01Validation.cs (explicit historical 10/20 s fixture so its original assertions remain useful); README and brainstorming checkpoint.

Added: IceLifecycle02Builder.cs (explicit editor migration), IceLifecycle02Validation.cs (phase/accounting, preservation, render and cost checks), this guide and Readability02 shared visual assets/metas. No new runtime component or shader. The continuous terrain retains its existing seamless projection; other render-only UV variants are cached by mesh/scale. Original authored asset files and physics meshes remain byte-preserved.

Validation passed in an isolated Unity project: new 5/25 and 10/50 s timing, first physical reduction, monotonic geometry/volume loss, manual remaining-water reclaim, unchanged cook budget, cleanup; prior 30/60/144 Hz standing/jumping/melting and climb safety; movement/jump buffering; held/released water, underfoot freeze, projectiles, original sandbox onboarding, natural cave/valley traversal and Falling 02. Saved-scene preservation compares every original collider's identity, enabled state, transform and collision mesh. Eight matched URP screenshots were captured and inspected; cave lighting, ground detail, rock detail, sun and cloud reference points are visible without shader errors.

Final same-process ABBA reveal-view render-request CPU medians: before 1.086 / 1.044 ms, after 1.098 / 1.042 ms; p95 before 1.513 / 1.152 ms, after 1.433 / 1.148 ms, on an RTX 5070 Laptop GPU. This small controlled submission-time sample shows no substantial regression; it does not establish target-machine gameplay FPS or isolate GPU work. Added rendering geometry is 12 cloud triangles, one transparent renderer, plus small mipmapped textures and render-only UV mesh copies. No new physical colliders, runtime simulation, particles or material instances; ice update frequency/budget unchanged. Full reports and comparison images: Builds/IceLifecycle02Preview.

Remaining human checks: perceived melting cadence, low-end/live accumulated-ice FPS, cloud-card perspective at valley edges, projection stretching/seams on steep surfaces, and whether the placeholder texture contrast helps depth judgement without distracting from traversal. No further polish or gameplay phase begins before approval.
