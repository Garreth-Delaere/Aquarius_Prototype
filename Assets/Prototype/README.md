## Iteration 02 - Environmental onboarding (current)

Open **Aquarius > Iteration 02 > Open Environmental Onboarding**, then Play. Stop Play mode and reload PillarCourse before testing if it was already open with unsaved scene changes; preserve your own edits when Unity asks. The scene remains the existing build entry. The two Joshua trees remain inactive. No commit or push was made for this iteration.

### Layout and playtest route

1. Spawn in the new sheltered movement lane. Walk and look around; a single bottom-center prompt introduces the relevant action. The open stretch suggests sprinting. Space clears the 0.6 m barrier. Jump toward the final 1.55 m ledge while holding forward to catch and climb it. Step down through the doorway into Room 2. No input-completion flags block traversal.
2. The original 14 x 12 m practice shelf and endless puddle are Room 2. Aim at the puddle and hold **RMB** to draw/guide water; release to drop it. Loose water can be picked up again. Scroll pushes/pulls along eyesight. Approach the far end while bending for the F-freeze prompt; aim at existing ice for the F-melt prompt. Completed instructions disappear during this attempt.
3. The exit ledge is now **2.8 m** above the practice floor, above the ordinary jump-plus-climb reach. Sculpt and freeze any useful construction to climb out. There is no required ice shape or hidden construction check. A terrace frames the existing outdoor rocks/course; a simple railed descent reaches the original grass. Tutorial instructions stop after reaching the terrace. Brief action-error feedback still works outdoors.
4. **R** restores the movement-room spawn and tutorial lesson state; it preserves water/ice as before. **Backspace** clears water/ice and resets source stock for a fresh attempt (existing functionality). **Esc** releases the cursor. Hold **H** for this small recovery overlay; the cursor-release overlay also advertises H. No permanent all-controls panel remains.

### Changes and tuning

- FirstPersonLook: optional legacy all-controls panel, disabled in this scene; crosshair retained. Either mouse button can recapture the cursor.
- StreamManipulator: RMB acquisition/release, matching hints, a testable input handler, and small success counters/aim state for prompts. Optional close-depth safety raises the near hold-distance floor to 1.65 m in this scene to reduce holding water inside/against the player. Toggle **Use Close Depth Safety** for A/B testing and tune **Close Depth Safety Distance** independently. It is off by default for other scenes. Original min/max depth and scroll sensitivity remain available. WaterStream spring/drag, momentum, shaping and head responsiveness were not changed.
- FirstPersonMotor: delegates optional ledge assistance to PlayerLedgeClimb and reports jump/sprint/reset observations. Existing movement/jump parameters are retained. PlayerLedgeClimb exposes Assistance Enabled, Forward Reach (0.7 m), Minimum Rise (0.1 m), Maximum Rise (1.05 m above current airborne feet), Landing Inset, Surface Clearance, Climb Speed (6 m/s), Jump Catch Window (0.9 s), and Ledge Mask. It requires a recent jump, forward intent, a near-vertical face and walkable top. Full capsule clearance and swept vertical/forward routes are checked before and during the climb; crowded query buffers fail closed. Six bounded face probes also cover thin ice. Melting/removing support cancels climbing.
- EnvironmentalOnboarding: a separate positional presenter on the new grouped layout. Exposes room bounds, prompt Z thresholds, exit height/threshold, font size and error-feedback duration. It observes actions but never gates movement or bends water. Costs one positional/state evaluation per frame; no scene-wide searches or physics queries in its frame loop.
- EnvironmentalOnboardingBuilder/Validation: editor-only layout/open and deterministic checks. The builder is idempotent and does not rebuild an existing Iteration 02 group. ChannelTestSceneBuilder's generated instruction sign now says RMB because it uses the same stream input.

The scene adds one grouped movement room and outdoor descent, opens the previous shelter's rear wall, moves the existing Player/spawn marker, raises the exit, and attaches the optional climb/prompt components. Existing materials (CourseRock, M_Ground, CourseDeck) and primitive colliders are reused. All 18 sources and unrelated outdoor objects/settings are preserved. No new textures, models, packages, fluid solver, combat, projectiles, fire, inventory, elementals or destination objectives were added.

### Validation and limits

**Aquarius > Iteration 02 > Validate Environmental Onboarding** validates a freshly loaded saved scene and restores the previous saved scene afterward. Save your own changes first. This supersedes the Iteration 01 layout-specific validator, whose original spawn/wall assumptions no longer apply. Validation performs temporary movements and water operations without saving them.

Passed in an isolated Unity 6000.3.26f1 copy of the actual saved scene: spawn support; walk/sprint/jump; Room 1 ledge and entrance traversal; valid static and generated non-convex ice ledges; ceiling/idle/stale-jump rejection; RMB input-handler drawing/release, camera-depth scrolling, freeze, targeted melt and loose pickup; contextual movement/scroll/freeze/melt prompts; close-depth toggle; movement-only exit rejection; a generated **160-droplet** ice ramp reaching the outdoor terrace; walking the descent onto original grass; prompt completion and R recovery. The synthetic ramp is a collision/traversal test, not an installed solution or a simulation of novice sculpting. Four GPU URP previews were inspected for spawn, water room, overview and outdoor landmark framing, with no shader-error pixels.

Performance evidence: active saved-scene mesh triangles are **1,185,696**, versus **1,185,540** after disabling the trees (net +156). Prompt evaluation averaged about **0.0004 ms** per call in an Editor CPU microbenchmark. Ledge checks run only while attempting a recent-jump catch or climbing. These are not live frame-rate measurements; no claim is made that the earlier FPS problem is solved. Original repeated ice-contact checking and high-detail outdoor rocks remain unchanged.

Still requires human Editor/build playtesting: captured real mouse/RMB input, prompt pacing and text readability at different resolutions, novice freeform ice solutions, close-water tactile feel, irregular/moving ice edges, and a same-machine live FPS comparison. This is a greybox layout with open roofs, simple box walls and the pre-existing outdoor world labels; no visual overhaul or complete reveal sequence. Checkpoints before implementation and before the scene patch are under .checkpoints/before-onboarding02-*. Preview images are under Builds/Onboarding02Preview. Await playtest feedback/approval before further development.

## Previous entry: Iteration 01 isolated starting area

PillarCourse now starts on a sheltered 14 x 12 m raised rock shelf. An endless oval puddle is visible and selectable from the spawn, with clear floor for experimenting. The surrounding shelter and higher front ledge isolate the space and provide geometry for a later exit lesson. The original course and all 17 earlier water supplies remain in place; the new puddle brings the total to 18.

Use Aquarius > Iteration 01 > Open Starting Area to open the scene, select the grouped area and frame it in Scene view. The editor-only builder adds the group only when missing; it does not overwrite later layout edits. The actual placed Player transform remains authoritative for spawn/reset. The Spawn marker records the authored pose; moving the marker alone does not move the Player. The Future onboarding expansion anchor and exit ledge are layout placeholders, with no new triggers, prompts or progression scripts.

The existing controller caches its placed pose in Awake, so R resets to this shelf. Inputs, water response, rendering choice, source behavior, ice mechanics and the existing build-scene list are unchanged. No new meshes, materials or textures were imported; primitives use existing CourseRock, M_Ground and CourseWater materials. The new puddle uses the existing WaterSource/StreamManipulator registration.

Validation: safe capsule clearance/support, initial puddle visibility and actual draw selection (about 4.84 m), retained sources, walking/jumping/sprinting/reset, drawing/manipulating/freezing/solid ice/melting/pickup passed in the isolated Unity scene. The working scene patch preserves every pre-existing serialized block except player pose, source registration and scene roots. The archived pre-change scene is under .checkpoints/before-isolated-start-*.

Iteration boundary: this is a greybox starting space, not a complete onboarding sequence. No RMB/control/prompt changes, water smoothing changes, projectiles, ledge assistance, fire, elementals or inventory were added. The future full exit route and human readability/fun still need playtesting. The grass outside remains safe; no new ground-respawn hazard was introduced.

# Current prototype

Latest local playtest: stronger floating-ice bobbing and stationary floor/wall-connected ice. The gradient attempt was reverted after visible rendering artifacts; the original water renderer is restored. See READABILITY_AND_CONNECTED_ICE.md.
Latest local playtest: gentle ice bobbing, a smaller spherical resting cloud, and closer fast-gesture head tracking. See WATER_FEEL_POLISH.md for tuning and three separate checks.
Current feel iteration: timed tail catch-up keeps slow guidance compact; quick gestures leave a stretched curved wake that can be frozen. See FOLLOWING_STREAM_TAIL.md.
Current playtest: **Aquarius > Open Pillar Course**. The earlier thin stream/ice behavior is restored, with one adjustment: a free following tail instead of a source anchor. See FOLLOWING_STREAM_TAIL.md. The finite-water/fire experiment is banked outside Assets; wait for feedback before expanding this step.

Latest control update: scroll while bending to push/pull water along camera forward. Held water now has coherent physical waves and catch-up resistance. See WATER_TACTILE_CONTROLS.md for Inspector settings, independent tests, and validation results.

For the new representative level, use **Aquarius > Open Pillar Course**. See PILLAR_COURSE.md for the level and BRAINSTORMING_WORKBENCH.md for the planned SCAMPER process. The existing sandboxes below remain available.

Use **Aquarius > Open Freeze Traversal Test** for the latest draw/drop/re-bend and independent ice construction. See INDEPENDENT_ICE.md for current freeze/melt controls and test steps. See SANDBOX_POLISH.md for smoother ice, rounded droplets, and the current 1 m jump. Earlier scenes remain available for comparison.

# Movement milestone

In Unity, let scripts import, then choose Aquarius > Open Movement Test and press Play.
If the menu has not appeared, use Assets > Refresh and check the Console.
The editor builder creates Assets/Scenes/MovementTest.unity on its first successful import.
It preserves the currently open scene and does not change build settings.

Controls: WASD, mouse, Space (1 m prototype jump), R (reset), Escape (release cursor), click (resume).
Select Player to tune FirstPersonMotor and FirstPersonLook in the Inspector.
Changes made during Play Mode are temporary unless copied back after stopping.

Acceptance checks:
- Walk forward and diagonally: diagonal speed should not be faster.
- Walk into the back/left walls: no passing through them or camera clipping.
- Walk over the 0.10 m step; test the small jump on the 0.22 m block.
- The 1 m ledge should remain inaccessible from the floor.
- Ascend and descend the green 20-degree ramp without hopping or losing ground contact.
- The red 50-degree ramp should reject uphill movement and slide the player down.
- Holding Space must not repeatedly jump; pressing in midair must not double jump.
- Walk off the open floor edges: falling below -8 m resets the player.
- Escape releases the cursor and stops new movement input; click resumes without a sudden look jump.
- Check the Console for exceptions while repeating these tests.

Validation: the three scripts compile together against Unity 6000.3.26f1 and the project's Input System assembly. Interactive Play Mode testing is still required.

No water deformation, freezing, bridge course, or fall-damage system is included in this milestone.







