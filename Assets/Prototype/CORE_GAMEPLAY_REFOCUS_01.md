# Core Gameplay Refocus01 — Stage A

Implemented; awaiting human playtest approval. Stage B–D remain pending.

## Changes and playtest

Reload Assets/Scenes/Valley01.unity before playing (do not overwrite the revised file with an older unsaved scene).

1. Follow the initial parkour: mechanic cards are smaller and higher; redundant lower movement/sprint instructions are suppressed after their card appears. The initial find-help objective shares the padded, left-aligned objective box.
2. Rescue with E from beside the pool. The unknown speaker is labelled `...`. Two concise lines explain the damage, Fountain destination and spirit identity; the response menu is retired. Space/Enter still progress/skip into the unchanged cinematic power transfer.
3. Attempt the narrow side bypass at the first slab crossing after the rescue pool/two puddles. Two solid rock closures seal the upper and lower seams. The southern approach and intended ice crossing remain open.
4. In the final spire chamber, use the existing single replenishing puddle and freeform ice to reach four broad rock landings. Melt/reclaim water from landings as needed. The last rising gap requires substantial ice building. The companion indicates the route; no F lecture. Recovery floor and original cave mouth/lake leap remain.
5. Verify the gourd, LMB freezing/melting and outdoor/sandbox freeform bending. F does nothing. Ordinary traction is active.

## Settings and modified systems

- Player → MechanicCues: keyFontSize 30, duration 6 seconds. Shared card layout is in MechanicCard.Draw in MechanicCues.cs: width640, height80, vertical position26% of screen. WaterbendingEducation.prominentKeySize is30.
- CavernRescueOnboarding.cs: PurposeLines contains the two rescue lines; PresentedSubtitle handles identity. Objective rendering uses the existing shared quest box.
- EnvironmentalOnboarding.cs: suppresses duplicate lower movement/sprint text while retaining help/resume.
- Player → StreamManipulator: archived enableGuidedConstruction=false (hidden). FirstPersonMotor.enableFrozoneMovement=false and enableIceSliding=false; GuidedConstructionFeedback disabled in Valley01 and PillarCourse. Other motor/water simulation tuning was preserved.
- GuidedTraversalChamber.freeformChallenge=true. Existing bounds/companion recovery are reused. Arrival bounds centre(9,12.2,46), size(5.5,4.5,4.5), relative to the tutorial frame. No gourd prerequisite.
- Valley01 → `Core Refocus01 - Freeform ascent`: four landings, two seam closures, three destination markers. Move/scale these scene objects to tune gaps/landings. Existing `Guided Traversal 02 - Spire chamber` retains its serialized name; it now operates as the freeform chamber.
- New editor builder/validation: CoreRefocus01Builder.cs and CoreRefocus01Validation.cs. Builder.Apply is for a pre-refocus scene copy only and guards against duplicate installation; do not rerun it on the delivered scene.

Landings, tutorial-frame top coordinates: (22,3.8,31), (25,5.6,38), (20,7.4,46), (9,10.3,46). Existing rock mesh/material reused; no new runtime mesh/material assets or per-frame collision-query system. Six static mesh-collider rocks added; the frame-rate effect has not been measured on target hardware. Archived F feedback/simulation no longer runs.

## Validation and limits

Unity6000.3.26f1 compilation and focused validation passed in an isolated project using the delivered scene data. Reports/screenshots: Builds/CoreRefocus01. preservation-audit.json verifies only authorized existing scene records changed, and shared water/ice, ghoul, game-feel and cinematic source remained identical to the pre-task checkpoint.

Scripted checks cover disabled F spending/feedback in both scenes; two-line narrative, power transfer and reset at30/60/144Hz; beside-pool E placement; native motor traversal over four real progressively frozen bridges; melt conservation and normal-reach/line-of-sight water reuse; both seam levels and intended approach; no unaided jump bypass at the final wide gap; coyote/jump buffer including hitstop, LMB melting/recovery, larger droplets and companion-spacing regressions.

The traversal fixtures arrange existing droplet positions directly, then use real freezing/collision/motor/reclaim systems. They establish feasibility, not freehand sculpting usability. Screenshots use arranged camera positions. The final UI capture verifies the smaller/higher movement card, shared objective box and absence of duplicate lower instruction. Human visual/usability approval is still pending. No human gameplay recording is claimed.

Historical Frozone and response-choice tests are intentionally superseded by this iteration. Baseline PillarCourse dangling local references890000000065,890000000068,890000000071 remain unchanged; no new reference cleanup was attempted. Exact main-editor unsaved state, human route readability, freehand resource recovery and target-device FPS remain for playtesting.

## Deferred and rollback

Stage B valley ascent, C enemy threat/death/revival/reset, D combat feedback/Fountain completion are not implemented. Frozone and other scope reductions are recorded in the active queue; old records remain historical. Archives/Frozone contains the experiment checkpoint and restore notes. No commit or push.
