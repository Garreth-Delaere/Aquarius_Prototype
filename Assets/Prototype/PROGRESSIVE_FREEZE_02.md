# Progressive Freezing 02 and Sensory Game Feel

This corrects unapproved Progressive Freezing 01. Await human playtest approval. Unity 6000.3.26f1, existing URP/Input System. No commit/push.

## Controls and direction

In Valley01 or PillarCourse, guide water with RMB or Q, then **hold C**. The first selected lanes are the leading tip (phase 1 in WaterStream); C now consumes that ordered prefix, towards the tail. Release C to stop immediately; keep guiding and hold again to resume. F remains whole-held freezing / aimed manual melting. Ordinary movement, sprint, jump, aim, scroll, explicit Q spending and LMB shots remain in their existing input paths. E returning/refilling and F take priority. C alone does not acquire new water or spend the gourd.

Default **200 units/second** transforms a standard 160 units in approximately 0.8 seconds, plus the bounded final update interval. Larger bodies take proportionally longer. Progress uses elapsed seconds, not a key-repeat loop. Releasing clears pending fractional credit: no delayed queued commit. A short tap shorter than an update interval may freeze nothing. Native input is held-C; the old discrete API remains only for historical editor fixtures and has no keyboard binding.

## Growing geometry and collision

A single structure accumulates frozen segments, up to **320 actual units** by default. Each transaction extends the ribbon using its fixed final cross-section, removes internal end caps and joins new rings into one combined mesh and collider. Previous vertices are copied unchanged: older geometry is never reshaped by gestures or re-smoothed. Remaining liquid keeps its actual positions/velocities; prefix consumption reindexes selection through the existing projectile/storage path and trims the corresponding guide head.

Geometry/collision transactions occur at most once per **0.067 seconds** (about 15 Hz; frame-quantized). There is no per-render-frame collider recook or catch-up loop, and no wait for C release. The complete candidate combined collider first passes the existing capsule/underfoot guard; rejection preserves the old solid mesh and liquid quantity. Connected extension uses the existing connection-gap tolerance. If guiding physically separates liquid from the fixed ice (especially after pausing C and moving away), C continues freezing its coherent prefix as a separate closed island within the same bounded mesh/collider. It never invents a bridge across missing water or stalls indefinitely waiting for reconnection. Such islands share the structure's lifetime/hover, as disconnected runs already do during full freezing. Actual breaks remain gaps; fast freehand route continuity must be judged in playtesting. Small native meshes provide a staged visible ice front rather than a shader-only reveal.

The eight-object limit remains a safeguard on **growing structures**, not tiny sections. Extending an existing object does not require another slot, so even a cap of one completes a normal full body. Above 320 units, another bounded structure is started if a slot is available. F remains available at the cap. Material sharing and existing independent anchoring are retained; growth does not multiply persistent anchor checks per segment. Completed growing structures use the original independent hover/melt/expiry lifecycle. A structure's age starts at its first frozen section and does not reset when extended; later appended water therefore shares its older lifetime. Once physical melting begins, further growth starts a new structure rather than resetting volume loss.

Rendering and collision use the same combined mesh. Appending costs temporary geometry arrays and a short-lived candidate object/collider for safe validation, then recooks the bounded combined collider. This is not allocation-free. Joining rings avoids stacked coplanar decks/internal caps. Self-intersecting sculpted curves are still not a volumetric boolean union. Large, very sharp or disconnected freehand curves remain a playtest risk. No path snapping, flattening, route repair or emergency platform was added. Deck inclination correction remains separately banked.

Newly overlapping liquid uses the existing per-droplet collision-separation grace, now reusing one slot for the growing collider. Only initially overlapping held droplets ignore that ice until clear of its expanded bounds; the player always collides with it. No liquid teleport occurs. As the combined bounds grow, that grace can last longer on winding paths; other environment collision remains enabled.

## Inspector settings

- **Drawn water - persistent droplets > Water Stream:** Enable Progressive Freezing; Progressive Freeze Rate (200 units/s); Progressive Geometry Interval (0.067 s); Maximum Growing Ice Quantity (320, bounded 160-640); Maximum Partial Structures (8). Old discrete quantity/remainder/interval fields remain serialized but are hidden for historical editor fixtures; they do not affect held C. All current controls are grouped under Continuous tip-to-tail freezing.
- **Player > Stream Manipulator:** Partial Freeze Key (C), Show Progressive Freeze Hint. No 40-unit chunk or minimum-20-liquid requirement applies to continuous mode: holding C can consume the final drop.
- **Valley01 Player > Player Fall Presentation:** Minimum Impact Offset **0.10 -> 0.18 m**, Maximum **0.32 -> 0.65 m**; Duration **0.32 -> 0.28 s**; Contact Hold **0.035 s** retained; Recovery Damping **4 -> 5**; one recovery oscillation; Bending Impact Multiplier **0.55 -> 0.70**. Safe pond multiplier remains 0.3. Falling shake stays at the previous 0.45 m / 11.5 settings and ordinary/buffered jump suppression remains active.
- **Valley01 Player > First Person Head Bob:** shared Maximum Camera Offset **0.38 -> 0.72 m**, allowing the stronger contact jolt. This remains the sole camera-position writer; no capsule/aim displacement, damage, death or movement penalty.
- **Player > Player Sensory Feedback** (both scenes): independent wind, footstep and landing-particle toggles; Maximum Wind Volume **0.28**; Wind Start/Full Speed **6/24 m/s**; Attack/Release **0.18/0.035 s**; Footstep Volume **0.12**; pitch variation **0.12**; fallback stride **1.8 m**; hard-landing threshold **11 m/s**; **10-40** particles scaled by severity. Optional AudioClip slots replace generated placeholders.

PillarCourse retains its existing camera setup; it gains the sensory component and a damage-disabled landing-contact component, without adding a competing camera stack. Valley has the strong camera compression.

## Sound, particles and surfaces

Only the summit chime existed; it is not reused as a footstep or wind. Generated placeholders are created once per player: one three-second mono 16 kHz filtered-noise loop and four brief procedural surface clips. Wind starts one looping source, changes volume with downward speed, uses existing jump suppression where available, fades quickly on ground contact, and clears on reset/focus loss. It is never restarted per frame. These are functional placeholders, not final foley.

Footsteps follow the existing actual-grounded-motion head-bob cycle. With bob disabled/missing, distance-based stride timing is used instead. Actual displacement excludes stationary wall input; airborne/climbing movement is silent. Sprint cadence increases with the existing bob frequency, or naturally through the distance fallback. Small pitch/volume variation reduces repetition. A short ray occurs only on a footstep or hard landing, not every frame.

Classification uses existing collider/object/material names and WaterSource/ice identity. The composite valley mesh resolves its hit triangle to the appropriate material submesh, distinguishing M_GroundDetail grass from CourseRockDetail rock. Cave stone is rock; unknown surfaces use configurable Dirt fallback. Pond/puddle/source water gets the water clip; ice uses rock fallback. No environment-wide tags/annotations. Decorative/unrecognised assets can still use fallback; currently rendered loose liquid has no new surface collider.

One persistent, world-space particle system (maximum 96 particles) emits a short outward burst at the recorded ground contact. Dirt/rock use warm debris, grass subdued green-brown, protected pond water pale blue splash-like particles. Lifetimes **0.2-0.55 s**, sizes **0.025-0.09 m**, no particle collision/rigidbodies/lights/shadows. The same pool is cleared on reset. Water particles are placeholder colored flecks rather than final splash assets.

## Accounting and safety

Only accepted new units leave selected liquid and enter the growing snapshot. The shared boundary ring never adds recoverable water. Q may explicitly draw while C is held, debiting reserve normally; C never authorizes reserve draw. F, LMB consumption, E returns and budget-safe manual melting retain prior rules. Gradual melting shrinks the combined cross-section and only its remaining volume is recoverable. Natural expiration does not refill storage. Release, reset, clear, expiry and destruction retain cleanup paths; no empty structure is built without liquid.

## Modified files

- **Scripts/WaterStream.cs:** held-time rate/front accounting, ordered prefix consumption, guide trimming, bounded growing-object ownership and detached-section tracking; shared liquid separation reuses collider slots.
- **Scripts/StreamManipulator.cs:** native held-C input while retaining aim, scroll, Q, E, F and projectile sequencing; updated optional control hint. Historical discrete fixture entry remains available only to editor tests.
- **Scripts/FrozenWaterStructure.cs:** append validated geometry/snapshot without resetting age or previous committed positions.
- **Scripts/WaterIceSurface.cs:** ring joining, internal-cap removal, disconnected-island consolidation, combined collision safety and mesh cleanup; existing melt cross-section data extended consistently.
- **Scripts/FirstPersonHeadBob.cs:** read-only cumulative step counter from the existing actual-motion cycle; bob movement itself is unchanged.
- **Scripts/PlayerFallDamage.cs:** read-only last contact collider/point; existing damage flag remains off.
- **Scripts/PlayerSensoryFeedback.cs** (new): two audio sources, generated reusable clips, pooled landing particles, cached surface identity and movement-state gating. No camera writing or controller changes.
- **Scenes/Valley01.unity / PillarCourse.unity:** explicit freeze defaults, sensory component/material; Valley camera intensity/cap; damage-disabled landing-contact component added to the original sandbox. All original rocks, colliders, sources, tutorial/landmark geometry and input-action assets retained.
- **Sensory02/LandingFlecks.mat:** one shared URP particle material explicitly referenced from both saved scenes, ensuring its shader is included in builds. Audio is generated once at runtime; no downloaded sound assets.
- **Editor/ProgressiveFreeze02Validation.cs, ProgressiveFreeze02ExtendedValidation.cs, ProgressiveFreeze02Performance.cs, Sensory02Validation.cs:** editor-only accounting/input, movement/collision/melt, visual evidence, operation-cost and sensory tests. README and brainstorming workbench updated. No project settings changes.

Use the saved scenes for playtesting; old milestone regeneration commands are historical workflows, not a migration for the current scene.

## Validation

See Builds/ProgressiveFreeze02Preview. Automated fixtures and scripted native Play Mode are distinct from human freehand play. Final automated checks passed at 30/60/144 Hz for direction, release/resume, complete-body transformation, old-vertex stability, collision availability, resource totals, manual melt and cleanup. Explicit Q+C conserves the combined initial water and finite reserve; C alone spends no reserve. Growing-path traversal, safe underfoot extension, torso rejection, half-cross-section melting/recovery, and expiration/falling passed. A detached-water fixture completes within the same object and raycasts confirm no invented bridge across the empty gap.

Native Play Mode with real fluid updates passed Q draw, C interruption/resumption and full 160-unit completion in one solid object. A further native session walked, jumped, sprinted and changed aim during the same action; it completed with two physically detached islands within that one object. This is scripted input, not human freehand gameplay, and demonstrates why uninterrupted route continuity still needs playtesting.

Sensory tests measured walk/sprint cadence of 4/7 steps per two seconds, no stationary or airborne footsteps, zero ordinary-jump wind, severe wind volume about 0.259, one landing burst, a 0.650 m contact compression and rapid wind reset at 30/60/144 Hz. Existing movement, water lifecycle, projectile, gourd, falling/pond/toggles, both ice lifecycle, tutorial, Valley and Mesa regressions were rerun; the historical strict rock-pose failure remains the only documented fixture failure. Comparable climbing safety passed separately.

Equal-water same-process CPU samples: one full 160-unit freeze took **0.64-0.86 ms**. The growing equivalent took **6.03-6.54 ms summed over ten transactions**, with a **0.88-0.89 ms maximum transaction**, one persistent object and **2140 vs 2044 triangles**. A 640-unit growing stress used two objects / 8648 triangles and 39 transactions, **38.67-39.21 ms summed**, **1.45-1.73 ms maximum transaction**; all-object anchor sweeps about **1.10-1.16 ms**. The full 640-unit equivalent was one object / 8188 triangles, **2.09-2.49 ms**. These are editor native mesh-cook/query CPU operation samples with fluid wait excluded, not live FPS/GPU or a performance guarantee. Mesh cleanup returned to its baseline after every repeated case.

Evidence: **tip-to-tail-validation.gif** shows nine actual mesh states over 0.8 seconds of held-C simulation (stretched stream and starting positions arranged for clarity; endpoint display holds added). **native-moving-front.png** captures the real-fluid moving session. These are validation evidence, not a recording of human gameplay. The historical Rock 15 pose remains explicitly failing on the unchanged approved baseline; comparable movement safety is reported separately, never counted as a passing reproduction.

## Human playtest

Reopen the saved scene. Stretch a visible snake, hold C and watch the leading tip freeze backwards. Release halfway, move/scroll the liquid, resume; compare holding C through completion. Walk/jump on the ice before the transformation ends. Try Q+C and verify reserve spends only with Q; fire, return, use F and melt/reclaim partially melted structures. Try cramped geometry, underfoot freezing, natural expiration, multiple masses, sprinting and airborne improvisation. Judge any front pauses/seams against the game's intended fast motion.

Compare ordinary jumps, moderate and severe falls, safe pond contact, and held-water landings. Listen for wind ramp/stop, discreet walk/sprint footsteps and surface changes. Check reset/focus changes and your target-machine FPS. Camera comfort and placeholder audio quality require human approval. Stop before the next major implementation.
