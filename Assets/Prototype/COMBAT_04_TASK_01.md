# Combat04 Task01 — cavern joins and aligned landing lake

Status: implemented; focused verification passed and human playtest approval received on 2026-12-06. Task01 only. Combat03 is approved. No commits or pushes.

## Geometry and lake

The supplied views were matched to the entrance corridor of the final spire chamber, tutorial-local z≈18–23. Both side walls were only ≈1.88m long beneath a ≈6.67m roof, leaving large openings at both ends. Their 3.7m height also failed to fully overlap the sloping floor/roof. The two existing visible stone walls now measure 6.67m long and 4.8m high, retaining their renderer, material and matching BoxCollider. No invisible blocker or additional patch objects. The centre passage, original floor and roof are preserved.

The existing landing lake root moves from world(0,0.05,−24) to (7,0.05,−26): 7m towards the mouth centreline and 2m nearer the cliff. Its 32×28m footprint and water level are unchanged. A derivative of the existing valley terrain mesh flattens only low bed/shore vertices under the moved lake to world y=0, blending the shore back into the existing terrain. High cliff vertices remain unchanged. Mesh topology, submeshes, UVs and distant terrain are retained; normals blend locally without recalculating the entire landscape. The existing MeshFilter and MeshCollider share the derivative mesh; the collider object identity referenced by safe landing is preserved.

All runtime scripts, water simulation parameters, narrative, movement, combat and input bindings are unchanged. The source, sanctuary/ambience and encounter references continue to use the same lake object. The sandbox scene remains unchanged.

## Settings and modified files

- Scene: **Assets/Scenes/Valley01.unity**. Only five existing serialized records: two passage wall Transforms, lake Transform, terrain MeshFilter and MeshCollider. No new scene objects/components.
- Wall objects: **Join preserved ascent to new chamber rock side** (two). Transform Scale Y=4.8 / Z=6.67. These are geometry dimensions, not movement settings.
- Lake: **Landing pond - future safe landing surface**, Transform Position=(7,0.05,−26). Keep the lake and bed aligned when further moving it; moving only its visual surface can compromise protection/source accessibility.
- Mesh: **Assets/Prototype/Combat04Task01/AlignedLakeBed.asset**. Existing collider identity retained. The localized bed shaping is in Editor utility **Assets/Prototype/Editor/Combat04Task01.cs**; it is an authoring/validation tool, not a runtime update.
- Documentation: README, brainstorming workbench and existing incremental queue. The queue includes all five Combat04 tasks and the additional spirit combat advice under Task02.

## Validation and limitations

**177 focused checks passed against the delivered scene**, including 18 native motor landing combinations (walk-off/sprint jump × three mouth lanes × 30/60/144Hz), 60 inner/outer side-wall probes, passage traversal, sideways jump/escape attempts, lake drawing, sanctuary recognition, shore exit and peaceful-arrival/dusk transition. The existing four-lane cavern exit and full-capsule/headroom regression also passed. Final batch run exited successfully with zero compiler errors or warnings. Automated checks use the real motor and authored collision, with repeatable initial poses. They do not establish human freehand usability or measured FPS.

Baseline finding: walking south from the chamber stops at the existing **Final ascending crown -2.8m gain** edge (tutorial-local z≈19.33, feet y≈3.30), identically with original and repaired wall dimensions. This is a pre-existing return step; the return test includes an ordinary jump over it. No movement tuning or crown geometry was changed to hide that baseline behavior. See Builds/Combat04Task01/diagnosis.txt.

Human test: reopen Valley01 after leaving Play mode. Approach the former holes from the corridor and chamber, look down at both wall/floor joins, and try walking/jumping sideways into them. Traverse the passage both ways; jump when returning over the existing crown edge. Walk off and sprint-jump from the cave mouth in central and side lanes, land in water, draw water, walk ashore and confirm peaceful arrival followed by dusk only after leaving the sanctuary. Check the original rescue, freeform ice ascent and sandbox if desired.

Stop here. Nightfall, spirit warning/water-knockback/freezing advice, combat changes and cliff-to-lake waterfall await later authorization. No additional abilities or valley expansion.


## Evidence and preservation

![Cavern joins, matched before and after views](../../Builds/Combat04Task01/cavern-comparison.jpg)

![Lake alignment, matched before and after views](../../Builds/Combat04Task01/lake-comparison.jpg)

[Focused results](../../Builds/Combat04Task01/validation.txt) · [Baseline return-step diagnosis](../../Builds/Combat04Task01/diagnosis.txt) · [Preservation audit](../../Builds/Combat04Task01/preservation-audit.json).

Audit: all 47 runtime scripts and PillarCourse are unchanged; 2,404 unrelated Valley scene records preserved, five authorized records changed, zero added scene objects/components. Delivered scene and new mesh match the tested isolated project. One ≈2.13MB authoring mesh asset reuses the original topology; no added vertices/triangles, particles, lights, per-frame scripts or physics queries. This is a structural cost assessment, not a measured FPS claim. Human comfort, visual joins and landing readability still require playtesting. The matched captures are rendered scene evidence, not physical freehand gameplay recordings. A pre-change checkpoint is retained locally for reversal.
