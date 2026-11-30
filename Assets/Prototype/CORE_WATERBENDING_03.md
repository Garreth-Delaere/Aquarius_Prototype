# Core Waterbending 03 and Movement Game Feel

Progressive Freezing 02 is human approved. This iteration is implemented for human playtest approval; do not start another phase until approved. Unity 6000.3.26f1 / existing URP and Input System. No commit/push. Reversible checkpoint: .checkpoints/core03-checkpoint.txt.

## Current controls

- WASD move; mouse look; Space jump (existing buffer and ledge protection).
- Hold Left Shift to sprint; hold Left Ctrl to crouch. Sprint onto ice, then crouch to slide. Normal walking on ice retains traction.
- Hold RMB to acquire/guide environmental or fallen water; Q draws/guides the finite gourd using its existing tutorial gate; E refills/returns water.
- Scroll adjusts held depth along camera forward.
- **Hold LMB to progressively freeze from tail to tip. Release LMB to pause; hold again to resume.** Keep RMB or Q guiding as before.
- **Aim at ice and press F to melt exactly the outlined structure.** F can melt that target while other liquid remains held, subject to the existing active-water budget.
- R returns to start; Backspace clears world water; Esc releases cursor.

C has no native binding. Neither F nor another ordinary gameplay shortcut flash-freezes water. LMB never shoots. Whole-freeze geometry and projectile implementations remain banked utilities for editor fixtures/future development; the historical ProcessBendingInput compatibility API is not sampled by native gameplay. The sole native entry is ProcessGameplayInput. Tutorial/control messages no longer advertise C, F freezing or LMB projectiles. A single optional Ctrl-slide hint appears only after the tutorial while supported by ice, and retires after the first slide; the opening rooms gain no advanced movement prompt. Toggle Show Ice Slide Hint on Environmental Onboarding if desired. The optional old projectile practice object is retained as an asset/utility target, with no active shooting prompt.

## Tail-to-tip freezing

The simulation's first selected lane is the leading tip (phase 1 in WaterStream), and the last lane is its trailing tail (phase 0). LMB consumes the **selected suffix**, traversing it from the last lane backwards. Snapshots therefore progress from the spatial tail towards the tip; surviving leading droplets retain exact positions, velocities, target and selection order at each commit. The old guide tail is trimmed rather than the guide head. This is not an arbitrary reversal of all world droplets.

The approved rate remains **200 units/s**: a standard 160-unit body transforms in about **0.8 s**, frame-quantized by the **0.067 s** geometry interval. Release clears pending credit; failed safety checks do not spend water. One bounded growing structure normally contains all 160 units, up to **320 units/object**, with the existing **eight-object** partial safeguard. Ordinary completion does not consume a new slot each section. Larger masses take proportionally longer and use another bounded structure when necessary.

The approved growing geometry is retained: immutable old vertices, joined cross-section rings, removed internal caps, full candidate-collider clearance/underfoot validation before commit, matching render/collision, and bounded recooks rather than per-frame construction. Independent lifetimes, staged natural melting, remaining-volume manual recovery, anchoring/hover and cleanup remain. A growing mass shares its oldest section's age. Physically detached liquid becomes another closed island within the same bounded mesh, without an invented bridge; islands share that structure's lifetime/hover and the whole structure is melted/highlighted together. Actual gaps remain gaps. No tethers, flattening, snapping or route repair.

Q may explicitly add water during freezing, debiting reserve normally. LMB alone never draws reserve. Starting freezing stops unfinished environmental source emission, retaining the approved rule that only already-drawn water is committed; explicit Q may continue supplying its finite reserve. Snapshot boundary geometry adds no recoverable units. Active-liquid limits and atomic manual-melt rejection remain. Runtime sources, tutorial/Mesa objectives and terrain are preserved.

## Freezing audio and melt target

**Player > Player Sensory Feedback** now has Enable Freezing Audio, optional Freezing Clip, Freezing Volume **0.20**, and Freezing Fade **0.06 s**. One reusable 3D-biased looping source follows the actual last committed freezing front. A deterministic generated two-second mono 16 kHz crackle combines short noise impulses with crystalline tones and mild continuous pitch variation. Successful geometry updates keep it alive; holding LMB without actual transformation does not. It fades on interruption/completion and clears on reset. No per-frame audio restart or overlapping voice swarm. The sounds are placeholders; final foley and listening balance remain human decisions.

The exact existing FindIce/F melt result drives the marine rim. Looking away, disabling control, clearing/resetting water or melting the target clears it. Each targeted surface lazily caches one non-colliding outline renderer sharing the existing mesh and one shared material. Its inverted-hull URP pass has no fullscreen/bloom feature, no per-frame material instances and no shadow pass. Width defaults to **0.025 m**, shrinks with physical melting, and color is a restrained dark marine blue. It preserves the ice's existing warning tint/shape. Separate islands in one affected structure are all outlined; occlusion remains normal. Angular/self-intersecting meshes can produce imperfect silhouettes.

Tune **Player > Stream Manipulator > Ice Target Outline Material**, then **Assets/Prototype/Core03/IceTargetOutline.mat** for color/width. The referenced shader/material are included through the saved scenes. The extra draw is limited to the currently targeted structure; its mesh is shared rather than copied.

## Falling feedback and FOV

Both scenes use the existing FirstPersonHeadBob as the sole camera-position and FOV owner. PlayerFallPresentation supplies temporary offsets; it does not move the capsule or rotate aim. The sandbox gains these existing camera components with walking bob disabled, preserving its prior neutral walking view.

| Setting | Previous | Current |
|---|---|---|
| Maximum falling wind volume | 0.28 | **0.50** |
| Minimum / maximum landing compression | 0.18 / 0.65 m | **0.24 / 0.90 m** |
| Landing recovery duration | 0.28 s | **0.25 s** |
| Recovery damping | 5 | **5.5** |
| Contact hold | 0.035 s | unchanged |
| Valley shared temporary camera cap | 0.72 m | **1.00 m** |
| Sprint FOV boost | none | **+7 degrees** |
| Maximum falling FOV boost | none | **+16 degrees** |
| Combined FOV boost cap | none | **+20 degrees** (max of effects, not sum) |
| FOV rise / normal return response | none | **7 /s** |
| Hard-landing FOV return response / priority | none | **26 /s, 0.16 s** |

Wind retains its **6-24 m/s** velocity mapping and **0.18 / 0.035 s** attack/release. Existing source/clip is reused. Default levels leave headroom for crackles/footsteps; no new mixer or guaranteed limiter is claimed. Safe pond impact remains **0.3** and held-water impact weighting **0.7**. Ordinary/buffered jump protection, speed lines, dust/splash pool and footsteps remain. No health, death, stun, movement penalty or forced animation.

FOV uses actual ground displacement and sprint state, suppressing stationary wall-input boosts. Falling FOV maps **8-25 m/s** and shares ordinary-jump protection. Sprint and fall boosts take their maximum within the cap. Hard contact rapidly contracts FOV towards normal with exponential smoothing; recovery temporarily overrides residual sprint/fall effects. Rotation remains unchanged, and the forward-axis water target calculation does not depend on FOV. Absolute FOV is also clamped to 30-110 degrees. Base FOV is captured from the saved camera, not replaced by a new arbitrary value. Reset restores it. Independently disable Sprint/Falling FOV or head bob in **Player > First Person Head Bob**; shake and impact retain their separate existing toggles.

Crouching height is an independent persistent camera base offset, blended at **12 /s**; impact/bob is added afterward. While crouching or transitioning, the eye also stays at least 0.10 m below the current capsule top so visual smoothing cannot peek through a roof cleared by the physical capsule. The camera stays at least **0.22 m** above the player root, limiting extreme crouched compression to keep the eye out of the ground. Consequently crouched landings may apply less than the standing 0.90 m peak. These effects do not resize or move the physical capsule.

## Crouching and ice sliding

Tune **Player > First Person Motor**:

| Parameter | Default |
|---|---|
| Crouching Height | **1.05 m**, clamped safely against radius/standing height |
| Crouching Speed | **1.5 m/s** |
| Crouch Transition Speed | **5 m/s** |
| Ice Slide Deceleration | **0.65 m/s squared** |
| Slide Entry Retention | **0.95** of actual prior horizontal motion |
| Minimum Slide Entry Speed | **2 m/s** (gentle downhill gravity can start lower) |
| Slide Steering | **1.2 radians/s**, turns existing momentum; no flat-ground thrust |
| Maximum Slide Speed | **12 m/s** |
| Slide Slope Influence | **1** |
| Slide Exit Deceleration | **18 m/s squared** toward ordinary desired movement |
| Slide Air Steering | **2 m/s squared** while retaining slide-jump momentum |

The capsule height and centre change together to preserve the local foot plane. One bounded nonallocating overlap check is used only while trying to stand; a blocked stand remains crouched and retries when clearance becomes available. The query includes terrain, rock and ice. Standing height is never forced into an obstruction. Step offset is clamped against the shorter capsule. Reset restores standing shape.

A slide requires crouch held, a crouched capsule and supported solid FrozenWaterStructure. Entry uses actual displacement momentum, not intended velocity against a wall. Standing ice walking remains unchanged. A flat stationary crouch does not generate a boost; ordinary crouch walking remains available below the entry threshold. Steering turns the velocity without increasing its magnitude; friction reduces it, and projected gravity influences slopes. Letting go or reaching ordinary ground restores traction with bounded deceleration. Jumping/leaving an edge preserves momentum with reduced airborne steering. Stopping a flat slide returns to ordinary crouch movement. Sliding does not remain active on dirt/grass/rock, and footsteps are suppressed while gliding.

The existing ground probe is reused to classify support; no separate terrain-wide slide detection or rigidbody simulation. Real landing contact is required before starting a fresh slide, so crouching during a hard fall does not suppress its landing event. Maintained probe support tolerates floating-ice contact transitions; edge loss switches to the airborne momentum path. Climbing retains its route/capsule checks using the current physical shape. No teleport recovery was added.

Existing sculpted surfaces supplied an approximately **9.5 degree** downhill fixture and measurable slope acceleration. This establishes that simple slope influence can be tested, not that all player shapes form useful ramps. **Deck inclination correction remains banked**; sidewall taper does not fulfill it. Sharp bends, local mesh normals, short platforms and hover/melt transitions still need freehand playtesting. This is not a general surfing/trick system.

## Modified files and assets

Runtime: **WaterStream**, **StreamManipulator**, **WaterIceSurface**, **FirstPersonMotor**, **FirstPersonHeadBob**, **PlayerSensoryFeedback**, **EnvironmentalOnboarding**, **FirstPersonLook**. Existing FrozenWaterStructure and PlayerFallPresentation implementations are reused; their current lifecycle/impact architecture remains.

Scenes: **Valley01 / PillarCourse**, focused tuning/material fields; sandbox adds the existing camera coordinator/presentation components. All existing rock/terrain/source/objective objects remain. Assets: **Core03/IceTargetOutline.shader / .mat** and metadata, generated placeholder audio at runtime. No new sound download, input package or post-processing dependency.

Editor: **Core03Validation**, **Core03MovementValidation**, **Core03Evidence**; tutorial route fixture now builds its example with primary LMB; banked projectile tests now require the old prompt to remain absent. Existing regression utilities remain available. **Aquarius > Core 03 > Validate Current Gameplay** saves/restores editor scenes safely. README/workbench updated. Project settings unchanged. No commit/push.

## Validation and evidence

Results are stored in **Builds/Core03Preview**. Stage A, B, C and D were validated before proceeding. Final stage checks passed at **30/60/144 Hz**: both scenes' primary LMB tail ordering, unchanged leading liquid, F without flash freezing, pause/resume/full completion, gourd/projectile invariants, manual recovery and cleanup. The shared supported rim shader, exact melt target/look-away/F behaviour and crackle interruption/reset passed. Sprinting reached +7 degrees, ordinary jumps stayed within about 0.006 degrees, and severe falls peaked around +14.8 degrees with smooth fast landing return and invariant aim/forward hold target.

Movement checks passed physical crouch height/foot-plane/camera, blocked standing and clearance recovery, ordinary-ground speed, normal ice traction, flat momentum slide, slide jumping, airborne edge exit, restored ground traction, anchored/floating crouch, expired support and reset. Flat-slide speed after half a second was approximately **4.88-4.99 m/s**. Existing ~9.5 degree ice accelerated from about **5.26-5.30 to 5.98-6.25 m/s** across the sampled frame rates. These fixtures establish functionality, not subjective feel or exact numerical equality.

Native Play Mode passed real-fluid Q draw during a jump, primary LMB tail-to-tip while moving/sprinting/aiming, interruption/resumption, exact 160-unit one-object completion, no projectiles, and highlighted F recovery. A separately arranged floating-ice fixture passed crouch/sliding while guiding/freezing 80 additional units through LMB (exact total 240), slide jumping, expiry/falling and reset. It uses scripted API input and actual native fluid/collision updates; background focus does not establish subjective audio/FOV comfort or hardware-input ergonomics.

Relevant movement/water lifecycle, banked projectile utility, gourd, falling/pond/comfort toggles, footsteps/particles, ice lifecycle, Mesa and Valley regressions were rerun. The tutorial exit's arranged solution is now constructed through **primary held LMB**, then traversed by the existing motor; movement alone still cannot bypass the exit. The projectile prompt regression now explicitly requires the banked prompt to stay absent. Historical Stage 02 tests asserting the superseded tip-to-tail direction are retained as historical artifacts, not counted as passing current controls.

Representative same-process Editor CPU samples from this iteration: growing 160 units used **one object / 2140 triangles**, about **5.9-6.5 ms summed over ten transactions**, with sampled maximum transactions approximately **0.9-1.1 ms**. Growing 640 units used **two objects / 8648 triangles**, about **36-38 ms summed over 39 transactions**, sampled maximum **1.4-1.7 ms** and all-object anchor sweeps **1.1-1.3 ms**. Full-freeze geometry utilities remain comparison baselines only, not a gameplay bypass. Native mesh cleanup returned to baseline after repeated construction. These are Editor mesh-cook/query CPU samples excluding fluid wait, not live FPS/GPU timings. Only a targeted shared-mesh rim adds a draw; sliding reuses existing ground probes and crouch standing attempts add one bounded nonallocating overlap query. Automated fixtures and native scripted API input are distinct from human freehand gameplay. Historical Rock 15's recorded pose is still unavailable on the approved baseline; its strict failure is kept separate from comparable climb safety.

The six-metre freezing animation uses arranged droplet positions but actual primary LMB input processing, real mesh commits and render captures. The target screenshots use the same melt ray/structure as F, before/after actual physical shrinking. They are visual validation, not human play footage.

## Human playtest

Reopen Valley01 or PillarCourse. Sculpt a snake and hold/release/resume LMB: ice should form behind its liquid head. Try Q during a jump/fall, scroll depth, construction while moving, manual targeted melting while other liquid stays held, and partial natural melt/recovery. Check no flash freeze or projectile occurs from F/LMB/C.

Build a path, sprint onto it and hold Ctrl. Test steering, jump exits, ordinary-ground traction, floating/anchored support, melting support and crouching beneath rocks/ice. Try guiding/freezing water while sliding. Compare standing ice walking with gliding; judge whether the limited steering and deceleration are satisfying.

Compare normal jumps, moderate/severe falls and safe pond landings. Judge stronger wind, crackling clarity, FOV/impact coordination and camera comfort, including crouched landings. Check actual mouse capture, controller reach/outline occlusion, reset/out-of-bounds and live FPS on the target machine. Subjective sound, comfort and freehand continuity require human approval before any further major implementation.
