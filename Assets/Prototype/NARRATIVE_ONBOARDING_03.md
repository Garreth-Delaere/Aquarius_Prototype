# Narrative Onboarding 03 — Clarity, Composition & Discovery

Implemented in Valley01; awaiting human playtest approval. No commit or push. Reload the saved scene before testing; preserve any personal unsaved scene edits separately. Earlier reports are historical.

## Changes

- Post-rescue dialogue: four beats reduced to three, preserving explicit silent acceptance and the existing power transfer. Ordinary-water introduction: two beats reduced to one. The opening remains intact.
- Practical lessons now show one concise control instruction, without duplicate spoken explanations or free-practice acknowledgements. Manual melting says exactly **“Aim at ice and press F to melt it.”** The reclaim lesson and its completion requirement are removed. Reacquisition still works and is optionally observed; tests explicitly complete teaching before reacquiring water. Early discoveries remain recognized. The brief temporary-ice hint lasts2.5s.
- The adventure quest remains in the upper-left after acceptance, including subsequent conversations:17px type,24–28px typical margins, subtle translucent backing. Contextual teaching stays at the bottom. GUI content/styles are cached.
- Nine active cavern slopes were single-sided quads. Backface culling correctly hid them from below/side, and their collision lacked an underside. New enclosed meshes retain the original walkable tops and add .55m of downward thickness, end faces and sides. Rendering and MeshCollider use the same mesh; material culling was not disabled.
- The rectangular exit corridor is retained inactive. An irregular stone throat replaces it, with asymmetric cross-sections, uneven roof height and enclosed rock panels. The existing ascent and descending walking surface remain; no additional traversal technique is required. Two reused textured rock crags frame the exterior.

## Composition decision

Compared the same first-person mouth/descent/landing poses and two actual native scripted leap sequences:

**A — Framed panorama, selected.** Stone Gate reads clearly, Twin Spires provide a second destination, and only a portion of Broken Mesa is initially exposed. The leap reveals more of the mesa and the open ground. The right framing crag sits beyond the descending exit path so it cannot block the existing walk.

**B — Progressive reveal, retained inactive for comparison.** A narrower opening concentrates the initial view on Stone Gate, then exposes the other landmarks during the leap. It conceals the secondary destination too strongly and feels more constricted. A provides clearer initial choices while retaining a reveal during descent. This is an implementation judgement from comparative captures, not human preference evidence.

Use **Aquarius > Onboarding03 > Preview A / Preview B** to compare. These save the selected variant; return to A for the delivered layout. Only one group should be active. No duplicate valley or runtime composition switching system was added.

## Terrain, water and fountain

The landing shelf/pond bed rises2m while the safe landing area and protection remain. Beyond the pond, the central exploration ground descends: sampled heights at world z−24/−10/0/8 are2.00/2.00/1.34/.87m. The existing terrain mesh is cloned and adjusted locally; the valley is not rebuilt. The landing pond and one affected nearby pool move with the ground. All15 sources still draw normally and remain endless.

Existing rocks, ledges and water access remain open to different routes. Natural pool6 at(37,1.25,19) supplies the spire area; the portable reserve remains available after the cavern. No mandatory outdoor route or new source was imposed.

The provisional fountain now points to **Short Split Spire**, whose summit is16.5m, below Tall Leaning Spire22.5m and above Stone Gate16m. The marker is approximately(28.97,16.85,20.71). This uses *individual climbable structures* for “second-highest”; Stone Gate would rank second if entire landmark groups were counted instead. The spirit faces the updated marker and briefly says, “The fountain is on the shorter spire.” Broken Mesa's existing objective is preserved. Fountain artwork, arrival resolution and complete rejuvenation remain unimplemented by design.

## Validation and performance

The three internal batches were checked before proceeding. Automated checks pass at30/60/144Hz for dialogue/skip/reset, lessons without required reacquisition, unchanged movement, parkour/climb, crossings/ascent/exit, recovery and all source draws. Mesh ray tests confirm all nine slope tops and undersides with matching collision. Regression checks cover core bending/progressive freezing, jump buffering, crouch/headroom, reserve accounting, melting, sensory feedback, rescue, Broken Mesa and comparable climb safety. Outdoor boundary and below-world reset checks pass.

Native Play Mode checks complete the saved-spawn parkour/rescue/ordinary-water approach without route teleports, then exercise arranged education and water-traversal fixtures. Those water fixtures are not human freehand solutions.

Both comparison recordings use identical arranged mouth starts and scripted real controller input. Both land safely with protection; peak downward speed20.40m/s, falling FOV offset8.98°, wind-line strength .73. Existing effects are ticked once per30Hz simulation frame for the unfocused capture Editor, using their actual drawing code. GIFs are silent10fps exports of those sequences, not FPS measurements or evidence that the leap feels sensational to humans.

Active geometry14,560→15,062 triangles (+502, about3.4%). Collider count111 and light count13 are unchanged. No new runtime component, light, fluid simulation, material dependency or continuous collision query. Target-machine FPS/GC still needs manual testing.

Known baseline issues remain separate: strict historical Rock15 pose detection, the obsolete extended-freeze torso-position fixture, and existing sandbox broken-reference import warnings. Current ice fragmentation/inclination limitations are unchanged. Final cave/creature art and subjective onboarding/readability still need human evaluation.

## Settings and modified content

- **Player > Cavern Rescue Onboarding > Quest Font Size:**17. Existing subtitle font controls important dialogue.
- **Player > Waterbending Education:** instruction Font Size, Show Hints, Temporary Explanation Time2.5 and existing discovery thresholds. Legacy duplicate-speech timing fields are hidden; reclaim is not a completion condition.
- **Player > Waterbending Traversal:** existing delayed contextual hints; no movement/ice tuning changed.
- **Narrative Onboarding03 - Composition:** irregular throat, A/B groups and framing-crag Transforms. Move/scale the crags in Inspector to refine framing, maintaining exit clearance. **Focus Refinements** selects this root.
- Descent profile is authored in `Onboarding03Composition.Lift`; it is saved mesh geometry, not runtime generation. The one-time installers refuse duplicate installation. Do not rerun old scene builders over the current level.
- **Aquarius > Onboarding03 > Validate Refinements** runs the current checks with scene-save protection.

Scene: `Assets/Scenes/Valley01.unity` only. New assets: `Assets/Prototype/Onboarding03` (nine enclosed slope meshes, organic mouth and cloned valley floor). Existing rock meshes/materials are reused.

Runtime changes: CavernRescueOnboarding.cs, WaterbendingEducation.cs, WaterbendingTraversal.cs. Editor tools: Onboarding03Builder.cs, Onboarding03Composition.cs, Onboarding03Validation.cs; narrative validation helpers updated for three beats, the new fountain and completion before reclaim. Player/water/ice physics and input scripts are unchanged.

Scene audit:1,006 of1,034 original records preserved exactly;28 authorized records patched;31 added; none deleted. Other scenes, original mesh assets, ProjectSettings and unrelated work are preserved. Checkpoint: `.checkpoints/onboarding03-checkpoint.txt`. Detailed results/audit are in `Builds/Onboarding03`.

## Evidence

[Selected A — mouth](../../Builds/Onboarding03/A-native-mouth.png) · [Descent](../../Builds/Onboarding03/A-native-descent.png) · [Landing](../../Builds/Onboarding03/A-native-landing.png) · [Animated leap](../../Builds/Onboarding03/A-leap.gif)

[Comparison B — mouth](../../Builds/Onboarding03/B-native-mouth.png) · [Descent](../../Builds/Onboarding03/B-native-descent.png) · [Landing](../../Builds/Onboarding03/B-native-landing.png) · [Animated leap](../../Builds/Onboarding03/B-leap.gif)

[Quest and melting UI](../../Builds/Onboarding03/UI-melt.png) · [Silent acceptance](../../Builds/Onboarding03/UI-acceptance.png) · [Organic throat interior](../../Builds/Onboarding03/organic-mouth-interior.png) · [Slope inspection](../../Builds/Onboarding03/enclosed-slope-inspection.png)

## Human playtest

Observe first; do not explain the intended reveal or water-reuse discovery. Afterwards ask:

1. What did you want to do when you first saw the valley?
2. Which locations caught your attention?
3. Was anything about waterbending unclear?
4. How did you feel about reaching the fountain?
5. What did you discover without being told?

Also check quest readability, voluntary water use, exit clearance, landing feel/audio and target-machine FPS. Stop here for human approval; continuous ice geometry, surfing, combat and further progression remain banked.
