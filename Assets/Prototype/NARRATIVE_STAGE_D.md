# Narrative Onboarding 02 — Stage D: Creating Your Own Path

Implemented in Valley01; awaiting human playtest approval. Stages A–C are approved. No commit or push. This report describes the current scene; older iteration reports are historical.

## Playtest

Reload `Assets/Scenes/Valley01.unity` after saving any personal scene edits separately. The Editor may still display its previous in-memory scene until reloaded. Start from awakening, rather than placing the player beyond the lesson.

1. Space continues dialogue; Enter skips through required completion events. Follow the cries across the elevated forward jump, turn left for the next jump, then sprint and jump near the edge to catch the higher ledge. Keep forward held during the catch.
2. A missed jump lands on lower bedrock. The nearby side slope returns to a takeoff platform. Walk through the stone passage to the preserved spirit refuge. G picks up the spirit and places it at the small spirit-water pond.
3. Acknowledge the shorter conversation, including the silent **Yes, I'll help** response. Three small water motes travel from the spirit toward the player. Waterbending unlocks when the transfer finishes.
4. Follow the spirit around the existing central outcrop. The ordinary-water introduction is two beats. Complete the nonblocking practical lessons; early discoveries still count. RMB guides water; scroll adjusts depth; hold LMB to freeze gradually; release LMB to pause; F melts the outlined structure.
5. The new route leaves the practice chamber to the right. Construct a crossing to the first island, turn left for the second crossing, then build footholds toward the higher western crown. All three application sources are endless. The catch floors and return slopes support another attempt.
6. Walk down the exit passage onto the existing valley reveal. The spirit briefly indicates the actual provisional highest crown/Spirit Fountain direction. Explore freely. The portable reserve becomes available only after leaving the completed cavern.
7. Test R during the opening, carrying, conversation, construction and after exit. It restores the new spawn and clears narrative/lesson/traversal progress without refilling the reserve. Backspace remains the existing water/ice clearing control.

Human approval is still required for difficulty, route readability, comfortable freehand constructions and pacing. No further implementation phase has begun.

## Narrative changes

Post-rescue dialogue is four beats: gratitude; the need to reach the Spirit Fountain and request for help; a clearly labelled silent response; the offer to share powers. The response is an acknowledgement selected with Space, not voiced protagonist dialogue. Enter accepts/completes the required narrative states rather than stranding progression. The opening's approved protagonist lines remain.

The existing recovery sound is reused quietly for the transfer. Three tiny shared-mesh motes animate for .7 seconds, without colliders, rigidbodies, a particle simulation or a new audio source. Movement/look remain available after the conversation; water unlocks on completion of this short transfer. Reset hides the motes and restores the power gate.

WaterbendingEducation records outcomes as soon as powers are shared, including experimentation before the ordinary-water introduction. Its presentation still waits for that introduction. Arrival does not start a blocking conversation during held water manipulation/freezing. Instructions are shortened; actual drawing, sculpting, effective depth adjustment, construction, support, manual melting and reclamation still determine lesson progress. No water or ice is constructed automatically.

## Layout and measured movement

Coordinates below are local to the existing tutorial space, whose world origin is `(0,10,-48)`.

| Challenge | Dimensions |
|---|---|
| Parkour chamber | Approximately 24 m across, 36 m long, 10 m high; narrows naturally toward the original passage |
| Spawn | `(3,2.08,-65.5)`, on the elevated starting rock |
| Forward jump | 2.3 m gap; takeoff/landing tops at y2 |
| Leftward jump | 2 m gap; tops at y2 |
| Sprint and ledge climb | 4.0 m gap; destination y2.8, .8 m higher; over 5 m of runway |
| Parkour recovery | Continuous y-1.2 bedrock, 3.2 m below the main takeoff rocks; three 4 m run / 3.2 m rise retry slopes |
| Crossing 01 | 7 m gap along +X; takeoff top .025, island top .3 |
| Crossing 02 | 7.5 m gap along +Z; island top .3, destination top .8 |
| Final ascent | Crown top3.6, 2.8 m above the second destination, across a 3 m western gap |
| Application recovery | Continuous catch floors at y-3, return slopes, standing-height low side underpass |
| Exit | Gentle stone walk from `(15,3.6,17)` to the preserved reveal around `(0,2.8,10.5)` |

The saved controller measures 2.00 m walking and 3.67 m sprinting displacement on returning to takeoff height at60Hz. Saved walk3, sprint5.5, jumpHeight1, gravity18, climb maximumRise1.45, forwardReach1 and jumpBuffer .15 were not changed. The initial4.2m design failed the earliest tested launch margin at30Hz. The final4.0m/.8m design passed four takeoff margins (.25/.45/.65/.85m) at30/60/144Hz, with an actual completed climb. Walking and sprinting with assistance disabled fail that intended jump. The high front sill prevents walking the lower floor directly into the next chamber.

Wide landing surfaces and clipped rock corners retain reliable clear standing space. Flat rock tops, faceted walls, edge crags, ceiling-height variation and changes of direction keep this a functional cave blockout. It still uses deliberately simple geometry; it is not finished natural-cave artwork. Earlier jumps can be bypassed via recovery slopes, which prioritizes forgiving recovery; the long sprint/climb remains required by the intended ordinary-movement route. Exhaustive boundary/corner exploits require human testing.

## Waterbending application and recovery

The approved practice room, two practice sources, rescue refuge, trickle and spirit-water distinction remain. A real aperture is cut into cloned interior/exterior meshes and the local buried terrain surface; original mesh assets remain unchanged. Retained cliff collision is split around the physical passage. The former direct practice exit is visibly sealed with matching solid rock, so it cannot bypass the new route.

Crossing01 leads east to a broad island. Crossing02 turns north and adds .5m of bank height. The western ascent calls for successive ice footholds or another creative construction. There is no prescribed shape or invisible input checklist. The three new endless sources sit on the takeoff, first island and second destination, so a reserve or midair refill is unnecessary. All15 registered environmental sources were tested through the real draw handler.

Hints are nonblocking and delayed:15s for the first crossing,28s for the second and20s for ascent. They appear briefly and repeat sparsely if needed, after practical education. Traversal milestones use broad spatial evidence, accepting different structures and paths. The actual exit/reveal or an alternate drop into the outdoor region after ascent completes the cavern, so a player need not remain on one precise stone pixel to unlock the reserve.

The second recovery area has a low passage through a visible stone divider to its side-return slope. It provides lower-floor access without a walkable bridge across the main gap. Lower retaining walls close the chamber perimeter. The ascent returns via the same recovery areas and water access. The final descending passage opens before the original reveal to keep the near-field sightline toward the provisional fountain clear. Companion facing uses the existing authored fountain marker; no new fountain art, reward or ending.

## Settings

Select **Player** in Valley01:

- **Spirit Power Sharing:** Duration .7 and Arc Height .3. Motes are children of the new scene root; their Transform scales control size.
- **Cavern Rescue Onboarding:** Existing subtitle/font, get-up, recovery and presentation settings. Power Sharing references the new effect. Dialogue text remains in the concise PurposeLines/WaterLines arrays in its script.
- **Waterbending Education:** Existing experience/distance/support thresholds, spoken hint duration, reminder interval, temporary-ice duration, font and Show Hints. Physical simulation parameters are unchanged.
- **Waterbending Traversal:** First Hint Delay15, Second Hint Delay28, Ascent Hint Delay20, Font Size24; Start/Reveal Areas and companion point references. Spatial bank/crown tests are currently specific to this authored layout in the script; changing banks substantially requires updating them.
- **Water Spirit Companion:** Existing travel speed, hover and bounded recovery settings. The reveal temporarily faces the assigned fountain marker, then resumes normal facing/following.
- **Winding Parkour Guidance:** Player/Space references; concise location-based prompts are in the script. It grants no movement ability and performs no physics query.

Find geometry under **Narrative Stage D - Creating your own path > Elevated winding parkour / Waterbending application**. Sources are named **Traversal endless water**. Move their existing Water Source objects and corresponding attention markers together. Source quantity, reach and endless-supply tuning remain on the existing Water Source/Water Stream components. New geometry has matching MeshColliders; moving its Transform moves both visual and collision together. Generated mesh vertices are authored in tutorial-space coordinates, so scaling is around that origin; use translations for small scene adjustments. Exact bank/gap dimensions are authored in StageDSceneBuilder.cs. Do not rerun its installation methods on an already installed scene.

**Aquarius > Narrative Stage D > Open Complete Cavern** selects the new root. **Validate Complete Onboarding** runs current narrative/lesson, parkour, application and world fixtures, with scene-save protection/restoration. Older parkour and valley validation menus dispatch to the new layout when Stage D is installed. Banked-slide tests explicitly enable sliding only inside their remote fixtures; gameplay retains normal traction.

## Validation and limitations

Evidence and text reports are in `Builds/NarrativeStageD`.

- Parkour fixtures pass at30/60/144Hz: both directional jumps; required sprint+actual climb; three retry slopes;735 lower-floor probes per rate.
- Narrative and practical education pass at30/60/144Hz: manual/held Space, Enter completion, explicit acceptance, transfer/unlock/reset, source acquisition, moving sculpt, depth clamp rejection, early freezing, real ice support, exact remaining-volume F recovery, reclamation and lesson completion.
- Application fixtures pass at30/60/144Hz: no-water controls fail;15 sources supply160 units endlessly; two different construction lanes/heights cross each horizontal gap; separate flat footholds reach the crown; the descending route reaches the outdoor reveal; reserve gate, natural melting, ordinary traction, recovery slopes and reset pass.
- Native Play Mode completes the approach from the saved spawn, directional jumps, long sprint+climb, passage, actual G rescue and ordinary-water arrival/acquisition **without route teleports**, using scripted controller/API input. Native education and complete application fixtures also pass.
- The water/body arrangements in mechanical fixtures are explicit test setups, followed by real progressive LMB and controller/collision outcomes. A small jump boards the test bridges. These are not human freehand solutions, a continuous unassisted awakening-to-valley run or novice difficulty evidence. No video walkthrough is claimed.
- Relevant regressions cover core bending, crouch/headroom, jump buffering/depth, portable quantity/reset, natural ice lifecycle, sensory feedback, rescue, Broken Mesa and comparable climb safety. Existing historical Rock15 detection failure remains separately reported.
- The old ProgressiveFreeze02Extended unsafe-torso fixture also fails on the pre-Stage-D scene. It places the torso near z4.7 while the current tail-to-tip next batch is near z1.2. That obsolete fixture remains documented; Stage D did not change freezing or collision safety. Existing sandbox broken-PPtr import warnings remain unchanged.

Current ice may fragment under freehand gestures, and deck inclination remains unresolved. Tests establish viable relatively flat bridges/footholds, not smooth arbitrary ramps. Natural melting continues while players solve the route; assess whether the current lifetime gives novices sufficient time. No lifetime, water-following, smoothing, collision architecture or movement tuning was changed to force the challenges to pass.

## Performance and preservation

Matched saved-scene counts: active triangles12,208 →14,560; colliders71 →111; lights9 →13; shadowed lights remain1. The three new parkour fills replace the previous three; four additional fills illuminate the application rooms. All new lights are shadowless. The extra40 colliders are static authored geometry/boundary pieces; there is no per-frame cave generation or continuous cave collision scanning. Sources do not pre-spawn idle water.

New traversal logic uses positions and existing progression; the power effect moves only three transforms briefly. Companion collision checks retain their existing throttled cadence. No new fluid simulation, texture dependency, particle simulation or package. These counts are not FPS, GPU timing or allocation measurements. Compare before/after FPS on the target machine, including populated ice scenes; no quantified frame-rate guarantee.

The scene merge preserved673 of701 original serialized records exactly, patched28 authorized records, added333 and removed none. Original player physics/feel settings, existing source settings, outdoor objects, other scenes, ProjectSettings and prior unrelated work remain. Only localized cave openings use cloned terrain/shell mesh assets. A full pre-Stage-D checkpoint is recorded in `.checkpoints/stage-d-checkpoint.txt`.

## Modified content

Scene: `Assets/Scenes/Valley01.unity` only.

New assets: `Assets/Prototype/NarrativeStageD` contains static authored rock/catch-floor/ramp/shell meshes and cloned aperture meshes. Reuses existing rock/ground materials, BlockoutRock, spirit mesh/material and recovery sound. No new texture or audio asset.

New runtime: SpiritPowerSharing.cs, WindingParkourGuidance.cs, WaterbendingTraversal.cs.

Modified runtime: CavernRescueOnboarding.cs, AdventureDialoguePresentation.cs, WaterbendingEducation.cs, EnvironmentalOnboarding.cs, WaterSpiritCompanion.cs. WaterStream, StreamManipulator, FirstPersonMotor, PlayerLedgeClimb, ice geometry/lifecycle and portable storage runtime are unchanged by Stage D.

New Editor tools: CaveOpeningClipper.cs, StageDSceneBuilder.cs, StageDMovementMeasurement.cs, NarrativeStageDValidation.cs, StageDApplicationValidation.cs, StageDWorldValidation.cs. Existing narrative/source-count helpers, legacy-layout menu dispatch and remote reserve/banked-slide fixtures were adjusted for the new transfer timing and explicit cavern-completion gate. Test-only native drivers/baseline comparison tooling live in the ignored isolated validation project, not the delivered scene.

Documentation: this report, README current-state entry and brainstorming workbench banked follow-up.

## Captures

Screenshots in `Builds/NarrativeStageD` show the saved route:

[Forward jump](../../Builds/NarrativeStageD/01-forward-jump.png) · [Left turn](../../Builds/NarrativeStageD/02-left-turn.png) · [Sprint/climb](../../Builds/NarrativeStageD/03-sprint-climb.png) · [Recovery](../../Builds/NarrativeStageD/04-recovery.png) · [Rescue chamber](../../Builds/NarrativeStageD/05-preserved-rescue.png) · [Crossing01](../../Builds/NarrativeStageD/06-crossing-one.png) · [Crossing02](../../Builds/NarrativeStageD/07-crossing-two.png) · [Ascent](../../Builds/NarrativeStageD/08-ascent.png) · [Valley reveal](../../Builds/NarrativeStageD/09-valley-reveal.png)

[Acceptance UI](../../Builds/NarrativeStageD/ui/shared-purpose.png) · [Power offer](../../Builds/NarrativeStageD/ui/power-offer.png) · [Power transfer](../../Builds/NarrativeStageD/ui/power-sharing.png) · [Short drawing hint](../../Builds/NarrativeStageD/ui/draw.png)

They render the saved geometry without automatically constructed example bridges. UI captures deliberately stage acceptance, power offer/transfer and a short lesson; they demonstrate presentation, not achieved gameplay milestones.

Bank the next dedicated continuous-ice geometry iteration: better section connections without connecting unrelated water, reduced fragmentation, continuous collision, actual deck inclination/banking and eventually deliberate surfing. Preserve ordinary traction. Await human approval of Stage D before selecting another implementation.
