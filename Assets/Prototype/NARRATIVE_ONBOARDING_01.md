# Narrative Onboarding 01 — Stage 1: Awakening and rescue

Implemented; awaiting human playtest approval. Core Waterbending 03 is approved. Gradual LMB tail-to-tip freezing remains the foundation; no flash-freeze binding was restored.

## Playtest
Open Assets/Scenes/Valley01.unity, then Play. Existing saved spawn is unchanged. Listen to the cries and follow the existing low jump and shelf towards the spirit's rock refuge. Enter skips the 10.5-second opening. Look at the spirit nearby and press G to carry it. Approach and look at the small cyan pond, then G places it. Watch the 2-second partial recovery: brighter color, eyes opening and livelier hovering. The spirit remains at the pond afterward; this is the end of Stage 1.

G away from the pond retains the spirit, preventing accidental loss. Placement uses a short local transition rather than transporting it from discovery. Carrying has no physics body or player-blocking collider. R and below-world reset restore the spirit to its refuge and restore controls without refilling portable water. Opening replays on scene reload; R skips it by default. Test resets both while carrying and after recovery. Test Enter, Escape/cursor recapture and disabling the component during the opening. Audio direction, discovery, emotional clarity and FPS require human playtesting.

## Tuning
Select Player > Cavern Rescue Onboarding:
- Opening: playOpening, replayOpeningOnReset, openingDuration (10.5), awakeningCameraDrop (.75).
- Rescue: interactionKey (G), discoveryDistance (3.5), pickupDistance (1.65), pondPlacementDistance (1.4), carryOffset (.42,-.42,.85), carryResponse (14), placementDuration (.45), rejuvenationDuration (2).
- Presentation: weakenedColor/revivedColor, cryVolume (.6), cryInterval (14), ambienceVolume (.035), showSubtitles/showObjective, subtitleFontSize (24). Replace the four audio clip references for better recordings.

Select Narrative 01 - Awakening and rescue for new rocks, spirit home, pond/rest marker, ceiling crevice, particle trickle and local light. Keep home and creature positions together when editing the refuge. Existing tutorial-space coordinates are reused. New approach top is 1.95m; refuge top 2.40m relative to cave origin. Existing low jump, 1.55m shelf, cave shell, water room, exit, valley and landmark remain. The ceiling crevice is an attached visual placeholder, not a cut through the existing roof. Trickle is visual only.

Aquarius > Narrative 01 > Open Rescue Setup selects the content. Validate Awakening and Rescue runs the editor checks with a scene-save guard. Component context menus provide development-only opening skip/recovery preview; preview is not a progression test.

## Files and architecture
Modified scene: Assets/Scenes/Valley01.unity only. PillarCourse is byte-identical to the pre-iteration checkpoint.
New runtime: Scripts/CavernRescueOnboarding.cs, a specific five-state rescue flow, not a quest engine.
Existing scripts: FirstPersonMotor, FirstPersonLook and StreamManipulator have default-off external input-block hooks for the opening; FirstPersonHeadBob accepts a narrative offset while remaining sole camera position owner; EnvironmentalOnboarding accepts presentation suppression. Existing tutorial progression still runs. Water forces, quantities, freezing, gourd reset semantics and climb tuning are unchanged.
New Editor tools: Narrative01Builder, Narrative01Validation, Narrative01Evidence and Narrative01Performance. The builder refuses a second installation; do not rebuild the saved scene just to tune it.
New assets: Narrative01 contains four generated mono PCM placeholder sounds, five materials and four small meshes. Distress sounds are wordless placeholders; provisional dialogue is subtitled, not voice acted.

## Scope and compatibility
Only Stage 1 is implemented. Companion following, fountain conversation/objective, narrative waterbending unlock, new horizontal/vertical escape challenges and highest-mesa fountain placement await later approval. No assumption was made that Broken Mesa is highest. The existing water room/escape remain playable, and water is not story-gated after the opening yet. Portable storage still unlocks at the existing tutorial exit. The spirit pond is narrative-only: no WaterSource and no water accounting changes. Existing ordinary sources remain available. No new inventory, AI, combat or world expansion.

## Validation and performance
Evidence and reports: Builds/Narrative01Preview. State checks pass at 30/60/144Hz, including opening/skip, blocked controls and restoration, pickup/occlusion/carry/place, single recovery, reset/disable/replay, quantities and sandbox separation. An actual Unity Play Mode scripted controller walkthrough passed from saved spawn through jump/ledge/refuge to pickup, walk, placement, recovery and reset without teleporting the player. Scripted API input is not human playtesting.
Existing core movement/water, portable reserve, fall feedback, sensory, ice lifecycle, valley, landmark and comparable climb checks were rerun; see regressions. Historical Recorded Rock 15 candidate unavailable remains an existing fixture failure, not a newly confirmed movement regression.
New content totals 1112 rendered triangles, two static mesh colliders, one shadowless point light and one trickle (8/sec, maximum16 particles), two AudioSources. Four mono16kHz sounds total257776 bytes on disk. Same-process 4000-call CPU microbenchmarks measured about .0005ms idle/.0016ms carried per Advance call. These are not frame times or evidence of GPU/audio/FPS cost; test the target machine. No companion navigation, skeletal animation or gameplay droplet simulation added. Small prompt/IMGUI allocations remain.
Screenshots are authored offscreen camera views. Native-frames contains scripted route snapshots without IMGUI overlay; recovered portrait is an arranged visual preview. No continuous video recording is claimed.

Checkpoint: .checkpoints/before-narrative01-20261129-203515/project.zip. Unrelated changes preserved. No commit or push. Stop here for approval before Stage 2.
