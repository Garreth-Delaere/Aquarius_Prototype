> Stage B is approved. Stage C now revises post-opening dialogue for a silent protagonist and adds practical teaching. See [current report](NARRATIVE_STAGE_C.md).

# Narrative Onboarding 02 — Stage B: A Shared Purpose

Implementation complete; awaiting human playtest approval. Stage A is approved with the requested corrections below. Stage C/D have not been implemented. No commit or push.

## Playtest route
Reload Assets/Scenes/Valley01.unity. The opening remains black throughout all five Space-acknowledged dialogue beats. The cavern appears only during getting up. Enter skips the current conversation: during the opening this starts getting up, rather than immediately restoring controls. Space never jumps or buffers a jump while blocked; release and press again after control returns. F10 is no longer sampled.
Follow the existing parkour and rescue. G picks up the weakened spirit and places it in the spirit-water pond. Partial rejuvenation starts the13-beat post-rescue conversation. Space advances; Enter completes it and establishes its milestones without skipping the rescue interaction. Movement/water input is blocked during important conversation; mouse look remains available outside the opening. The spirit expresses gratitude, hesitation about the unidentified threat, incomplete recovery and need for the Spirit Fountain. The player offers help and the spirit offers to teach. No added lore or final voice acting.
After the conversation, the top objective reads: Help the water spirit reach the Spirit Fountain. The spirit guides around the existing central outcrop into the ordinary-water chamber. On entering the chamber while grounded, a six-beat conversation distinguishes the healing spirit water from ordinary bendable water. After acknowledgement or Enter skip, the spirit follows. This ends Stage B; no new full lesson or mandatory construction challenge follows yet. Existing mechanical controls and legacy testing hints remain available.

## Requested corrections
Player > First Person Motor > Enable Ice Sliding is off by default, including the independent sandbox. Standing, sprinting and crouching on ice use ordinary traction. The existing glide implementation and its parameters remain banked behind this toggle, not deleted. Toggling it on is experimental and is not part of current gameplay. Safe capsule resizing, jumping and ledge climbing remain. No ice geometry, inclination, connection-distance or surfing redesign was attempted.
Opening Fade Duration is1.2s; Getting Up Duration is .85s, with effective get-up duration the greater of those values so black is gone before control restoration. Reading never advances either clock. Space is edge guarded; Enter has its own held-key guard. Enter on an opening line runs the same get-up completion path. Enter outside a current conversation does nothing and cannot rescue the spirit. The final Space release guard also covers narrative completion/skip. The development context-menu hard skip remains for old fixtures; it has no ordinary gameplay binding.

## Progression and reset
CavernRescueOnboarding retains ownership of the opening, rescue, important dialogue input/locks, objective and milestones. Stage B uses two static dialogue arrays and explicit completion functions, not a quest/dialogue engine. Milestones: partial recovery, PlayerOfferedHelp, SharedPurposeEstablished, companion activation, OrdinaryWaterArrived and OrdinaryWaterIntroduced. Completion/skip invokes the same milestone transitions once. Enter cannot skip G pickup/placement or partial recovery.
R and below-world recovery clear Stage B milestones and objective, reset the spirit to its weakened refuge and deactivate the companion. Opening replay on R remains off by default; enable Replay Opening On Reset if desired. Scene reload begins fresh. Portable reserve reset semantics are untouched: no refill from narrative/reset. The gourd remains available after the existing tutorial exit. There is no new inventory, persistence or fountain completion.

## Companion
WaterSpiritCompanion is driven by the narrative owner, not an independent per-frame AI loop. Four authored points guide around the cave outcrop; the spirit waits for proximity and never gates player movement. After the water introduction it follows beside the camera, with a small hover and gentle facing. No Collider, Rigidbody, NavMesh, health, escort failure or commands. It cannot block movement or water targeting.
Normal travel uses one nonalloc sphere sweep roughly every .12s. Separation or sustained obstruction attempts bounded placement near the player using a sweep and overlap check. The player is never teleported. If a safe placement is unavailable it retries as the player moves, rather than choosing an occupied position. Unexpected routes do not gate narrative progression on exact companion arrival. Lightweight geometric avoidance is not full pathfinding; occasional recovery repositioning and minor visual clipping remain possible and need playtesting.

## Environment and fountain site
Reused the existing roughly14x12m cavern beyond the rescue chamber, its continuous floor, lower entry shelf, central concealment outcrop and old exit. Added two faceted framing shoulders, a low optional practice alcove and a small shadowless fill. The route curves around the physical central outcrop; no solid-looking wall is traversed. This is an authored continuation within the existing cave envelope, not a new valley or a large boundary expansion.
The original endless ordinary puddle is retained; a second ordinary puddle was added and registered through the existing WaterSource/StreamManipulator array. Valley now has12 sources total: two ordinary cave sources and the existing ten outdoor sources. Both ordinary puddles use current quantity/budget rules. The luminous spirit pond remains narrative-only with no WaterSource and no second fluid simulation. It cannot be drawn/stored/frozen through this implementation.
Actual saved landmark inspection: Broken Mesa top13.50m; Stone Gate16.00m; Twin Spires22.50m. The future fountain marker is provisionally assigned to the highest existing flat crown, Tall leaning spire, at approximately(22.20,22.55,19.67). Broken Mesa reward and all outdoor terrain are unchanged. This is an invisible authoring marker, not a fountain model or final placement approval. Its current spire silhouette does not yet read as the dialogue's highest mesa; a later art/site decision is needed. Do not assume Broken Mesa is highest.

## Tuning locations
Player > Cavern Rescue Onboarding:
- Stage B Enabled (set before Play), Companion, Ordinary Water Source, Ordinary Water Area and Fountain Goal references.
- Opening Fade Duration, Getting Up Duration, replay toggle, subtitle font/visibility, cry volume/interval and all previous rescue distances.
Player > Water Spirit Companion:
- Travel Speed4.5, Advance Radius3.5, Follow Offset(.9,-.15,2.2).
- Recovery Distance12, Obstruction Recovery Delay2, Collision Check Interval .12.
- Hover Amplitude .045 and Hover Speed2.7.
- Guide Points reference the four markers under Narrative Stage B - Shared purpose and discovery.
Player > First Person Motor: Enable Ice Sliding is off. Existing ordinary speeds and crouch settings are unchanged; old slide fields are inactive unless explicitly enabled.
Aquarius > Narrative Stage B > Open Shared Purpose Setup selects the authored content. Its root contains framing rocks, practice surface, guide points, second ordinary source, shadowless light and future fountain marker. Water Source > Limit Draws remains off. The builder refuses reinstalling over authored content. Validation menu saves/restores scene setup; test fixtures do not replace human playtesting.

## Modified files
Runtime: FirstPersonMotor (banked glide activation), EnvironmentalOnboarding (suppress inactive slide hint), CavernRescueOnboarding (opening/Enter, two conversations, objective/progression/companion handoff); new WaterSpiritCompanion.
Editor: new StageBCorrectionsValidation, NarrativeStageBBuilder and NarrativeStageBValidation. Existing dialogue/rescue/parkour/valley fixtures updated for effective get-up duration and12-source Stage B configuration; Core03MovementValidation explicitly enables the banked glide only within that fixture.
Scene: Valley01 only. Original records changed only for Player component attachment, motor/narrative/manipulator configuration and scene root attachment;38 new scene records. PillarCourse and ProjectSettings are preserved. Reuses all meshes/materials, spirit representation and sounds; new NarrativeStageB folder metadata accompanies scene authoring. No new voice/audio assets.

## Verification and limitations
Fresh evidence: Builds/NarrativeStageB. Corrections and Stage B state checks pass at30/60/144Hz: black reading, get-up fade, Space/Enter/held guards, no mandatory rescue skip, normal ice traction, G rescue,13 important beats, skip completion events, objective/help, companion separation/query budget, ordinary-water arrival/introduction, no repeats and reset/reserve preservation.
The native scripted route walks from the saved spawn through parkour/rescue, acknowledges post-rescue dialogue, traverses the continuation, skips the ordinary-water conversation, acquires water from the new puddle through the real RMB handler and resets without refilling reserve. It does not teleport the player along the route. Scripted controller/API input is not human freehand play or evidence of emotional clarity. See native-playmode.txt and regression-summary.txt for fresh outcomes.
Historical Recorded Rock15 candidate unavailable remains a separately documented baseline fixture failure. Existing sandbox broken-reference import warnings also predate this work. Preserve these distinctions.
New content/performance counts are in performance.txt. One added shadowless light and ordinary source, reused low-poly meshes; no new AudioSource, fluid simulation, navigation solver or runtime geometry. Companion physics is throttled and uses fixed arrays; recovery adds bounded queries. Renderer/physics cost and actual FPS need target-machine profiling; no FPS improvement is claimed.
Screenshots and native-frames are offscreen camera snapshots without IMGUI subtitles/objective overlay, not video. Creature/art/audio are placeholders. Please test emotional pacing, objective clarity, spirit visibility around both routes, rapid movement/separation, skip/reset during each conversation, ordinary-water readability and freehand experimentation space. Verify the disabled glide feels reliable on narrow, anchored, floating and melting ice.
Stop for human approval before Stage C.

## Captures and final results
- [Ordinary-water chamber](../../Builds/NarrativeStageB/ordinary-water-chamber.png)
- [Cavern continuation](../../Builds/NarrativeStageB/continuation.png)
- [Spirit during native shared-purpose sequence](../../Builds/NarrativeStageB/native-frames/08.png)
Final merged-scene regressions and native walkthrough pass. Native scripted sequence elapsed25.95s, not human traversal/read time. Exact content counts are in performance.txt; preservation is recorded in audit.txt.
