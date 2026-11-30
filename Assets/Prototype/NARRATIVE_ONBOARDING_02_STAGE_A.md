> Superseded controls: dialogue now uses **Space** and standing ice glides while crouching brakes. See [current corrections](STAGE_A_CORRECTIONS_AND_ICE_TRACTION.md). Stage A remains unapproved.

# Narrative Onboarding 02 â€” Stage A cavern and parkour

Human approval pending. Enter-based dialogue is approved and unchanged. No Stage B systems implemented.

## Playtest
Open Assets/Scenes/Valley01.unity. The new spawn is inside the extended rear chamber, local (0,.08,-65.5) relative to the existing tutorial space; world (0,10.08,-113.5). Acknowledge the opening with Enter (F10 development skip), then follow the cavern and occasional spatial cries.

Route, in tutorial-space coordinates:
1. Awakening floor (-69 to -62), then a gentle .4m rise over3m.
2. Timing jump: takeoff ends z=-56, landing starts -54, 2m gap. Approach while walking and jump near the edge.
3. Landing/runway extends -54 to -47. Sprint jump: 4.2m gap to -42.8. Build momentum on the runway, Shift + Space near the edge. The central gap is validated with sprint and compared against walking; a stationary jump cannot cover it.
4. Higher ledge at z=-37.8: .4m to1.75m, 1.35m rise. Jump toward the rock and maintain forward input for existing ledge assistance.
5. Descending join leads through the previous movement chamber, its low jump, raised shelf and final refuge climb. This combines movement before the topmost spirit refuge.
6. Approved spirit/rest chamber remains unchanged. G picks up the spirit; carry it to the glowing pond and G places it. Recovery is a respite, not another timed challenge.

Both gap catch floors sit at local y=-1.2, only1.6m below the banks. The return ramps are on the right when facing forward, x=3.5: turn around and walk back up, without jumping, to retry from the takeoff. Shallow bank channels admit these ramps. A poor attempt does not require returning to spawn. R is still available and now returns to the new awakening floor. R does not refill the gourd. Please test missed jumps, early/late takeoffs, walking versus sprint, side approaches, mouse/camera readability, reset while carrying and the spirit's call audibility.

## Tuning and editing
Aquarius > Narrative 02 > Open Extended Cavern selects the new root. Geometry lives under Narrative 02 - Extended cavern approach in Valley01. Mesh assets live in Assets/Prototype/Narrative02Parkour; all geometry is static. Spawn is the saved Player transform, captured by FirstPersonMotor.Awake; the existing spawn marker was moved to match. Move both consistently if authoring a new spawn. Existing rescue markers remain unchanged.
Player > Environmental Onboarding: expandedParkour (Valley-only), timingJumpPromptZ=-59, sprintJumpPromptZ=-51, ascentPromptZ=-42; movementRoom includes the extension. Existing old movement and water hints continue afterward. Prompts are positional/nonblocking; no new tutorial gate or ability unlock. Existing Cavern Rescue Onboarding settings control cry interval/volume; spatial source range is extended to90m to reach the new awakening chamber, and ambience bounds include it. No new AudioSources.
New lights are three shadowless point fills (range13, intensity1.5), editable under the extension root. Existing textures/shared decorative rock mesh are reused. The builder is a one-time authoring migration and refuses a second install. Its recovery-bank refinement method supports the generated meshes; hand edits should not be overwritten by rerunning it. Builder constants are not live runtime settings.

## Modified content
Scene: Valley01. Adds approximately35m of cavern approach, varied faceted enclosing shell, sloped floor, broad takeoff/landing banks, two catch floors, two return ramps, higher ledge, decorative outcrops and three shadowless lights. The old rear closure is disabled to connect them; the original cave shell, movement obstacles, rescue refuge, pond, water room, exit and outdoor valley are retained. PillarCourse is unchanged.
Runtime: EnvironmentalOnboarding adds optional extended approach prompt zones. CavernRescueOnboarding extends existing cry attenuation range and cave ambience extent. FirstPersonMotor, PlayerLedgeClimb, water simulation/freezing, camera feel and carrying logic are unchanged.
Editor: Narrative02ParkourBuilder and Narrative02ParkourValidation. The latter includes scene-based controller fixtures and offscreen screenshots. Test-only native driver remains in the ignored isolated validation project, not gameplay Assets.

## Validation and limitations
Fresh evidence: Builds/Narrative02ParkourPreview. See validation.txt, native-playmode.txt and regressions. Tests use actual saved CharacterController geometry with arranged start poses for individual challenges; the native walkthrough uses scripted controller input from saved spawn without teleporting along the route. Neither is evidence of human difficulty/readability or freehand waterbending.
All listed current regression checks passed. The scripted native route completed awakening through rescue/reset in18.80seconds (not human traversal time). Individual parkour and failed-jump/recovery fixtures passed at30/60/144Hz. Historical Recorded Rock 15 candidate unavailable remains a baseline fixture limitation. Comparable climb safety passes separately. Existing PillarCourse broken-reference import warnings also occur in earlier logs; this unchanged scene was not repaired during Stage A. Expanded terrain means old fixed-route timing fixtures may need their new spawn accounted for; report these separately from gameplay failures.
The expansion is greybox with broad faceted surfaces and simple directional composition, not final cave art. Recovery lanes deliberately favor forgiveness rather than strict anti-shortcut gating. Experienced players may find edge/catch alternatives; parkour is an onboarding sequence, not a movement-proof puzzle. There are no new forced conversations or companion systems. Spirit Fountain, ordinary-water teaching, narrative water unlock and new horizontal/vertical water traversal await subsequent approval. Existing water room/exit and gourd-after-exit behavior remain for mechanical testing. No valley expansion.
Performance: all new geometry is static and low polygon. Three additional shadowless point lights are the main new rendering consideration; no new runtime particle systems, AudioSources, per-frame collision queries or water simulations. Final counts: 466 triangles, 12 static mesh colliders, 17 renderers and three shadowless lights. No FPS claim without target-machine profiling. Screenshots are offscreen authored views; any route snapshots are scripted, not human gameplay. No continuous video is claimed.

No commit/push. Checkpoint pointer: .checkpoints/narrative02-parkour-checkpoint.txt. Stop for human playtest approval before Stage B.

## Screenshots
All are authored offscreen saved-scene captures, not proof of human gameplay:
- [Awakening chamber](../../Builds/Narrative02ParkourPreview/01-awakening.png)
- [Timing gap](../../Builds/Narrative02ParkourPreview/02-timing-gap.png)
- [Sprint gap](../../Builds/Narrative02ParkourPreview/03-sprint-gap.png)
- [Higher ledge](../../Builds/Narrative02ParkourPreview/04-high-ledge.png)
- [Combined ascent](../../Builds/Narrative02ParkourPreview/05-combined-ascent.png)
- [Rescue respite](../../Builds/Narrative02ParkourPreview/06-rescue-rest.png)
