# Progressive Freezing 01 and Impact Feedback

Unity 6000.3.26f1 / existing URP and Input System. Portable Water Storage 01 is human approved. This iteration awaits human playtest approval. No commit/push.

## Controls and first experiment

Open **Valley01** or **PillarCourse**. Hold **RMB** for environmental/reclaimed water or **Q** for portable water. Sculpt as before, then **tap C to freeze the trailing section** while keeping the remaining liquid held. Continue moving/sculpting and tap C again. **F still freezes the entire held mass** or melts aimed ice when nothing is held. Q/E/LMB/scroll retain their existing roles.

C is a discrete press, not continuous automatic construction. It defaults to 40 units, has a 0.25 s minimum interval and allows eight simultaneously active partial structures. Minimum chunk = 20 units; minimum liquid remainder = 20. A small selection may produce a smaller final chunk if at least 20 units can freeze and 20 remain; otherwise C refuses without spending anything and F remains available. For example, 160 -> 40 frozen + 120 liquid -> 80 liquid -> 40 liquid; F can commit that remainder, or another C can freeze 20 and retain 20.

The key is configurable under **Player > Stream Manipulator > Partial Freeze Key**. The optional bottom-right hint explains C/F and reports successful freezing, cooldown, insufficient water, scattered tail or the object cap. It complements the existing bottom-left gourd bar. Solid opaque ice and moving liquid remain visually distinct; commits are immediate, with no queued animation, sound spam or construction menu. No new freeze or landing audio is added; the existing summit chime is not an appropriate impact sound.

## Portion selection and remaining control

WaterStream's existing ordered selection defines the guide's leading head and trailing tail. C takes a contiguous suffix at the tail, bounded by the configured quantity and remainder. It stops at a gap greater than the existing ice connection tolerance; it refuses if the coherent suffix is smaller than the minimum. It does not choose arbitrary spatially scattered particles or connect gaps with invented geometry.

The frozen snapshot uses the droplets' actual positions and existing WaterIceSurface build path. Surviving droplets keep their exact positions and velocities at the commit, as do the smoothed target and guide head. The corresponding old tail portion of the guide is trimmed, so the surviving selection is not redistributed over the entire old trail. Existing spring/drag/undulation then continue normally.

Partial freezing stops any pending environmental source emission: it cannot silently replace frozen units. A fresh environmental draw requires the existing input interaction. Holding Q afterward **is** an explicit ongoing portable draw and can replenish the held mass while deducting the reserve normally; the C activation frame itself neither draws from the gourd, returns water nor shoots. Priority is **F > C > E > Q/ordinary manipulation/fire**.

### Compact water and collision separation

A broad new ice surface can initially overlap remaining liquid. Testing confirmed that this could trap trailing droplets and prevent another coherent freeze. Surviving droplets initially inside the new ice bounds now temporarily ignore only that ice for liquid movement. Existing water forces move them clear; their positions and velocities are not changed at commit. Normal collision resumes individually after each leaves the expanded bounds. The surface remains solid for the player throughout. This uses bounded per-droplet flags and cached bounds, without extra continuous collision queries.

The existing projectile obstruction guard remains active: steer the head clear before firing. A scattered tail is rejected rather than bridged artificially. Stretching water into a stream makes the section boundary easier to anticipate. There is no automatic snapping, particle relocation or route repair.

## Inspector settings

Select **Drawn water - persistent droplets > Water Stream > Discrete progressive freezing**:

| Setting | Default |
| --- | --- |
| Enable Progressive Freezing | On |
| Partial Freeze Quantity | 40 units |
| Minimum Partial Freeze Quantity | 20 units |
| Minimum Liquid Remainder | 20 units |
| Partial Freeze Interval | 0.25 s |
| Maximum Partial Structures | 8 active C-created structures |

The quantity request is bounded by the standard Draw quantity (normally 160), the available selected water minus the remainder, and contiguous tail size. F-created structures retain the original full-freeze behavior and do not consume this additional partial-object allowance. Melting, expiring or clearing a partial structure frees its slot. R retains existing constructions and their slots, matching the approved reset policy. Backspace/world clear removes them. All existing 30/60 s regional lifetimes, physical melt stages, anchor contact rules, hover, walking width and side taper are retained.

Each accepted press builds one closed procedural mesh and matching nonconvex collider, through the same safe-underfoot checks as F. Existing structures are not rebuilt on another C press. No mesh/collider is generated merely because C remains held. The independent melting update budget remains two recooks per frame with 16 stages. Eight partial structures is a technical guard, not a general cap on all old full-freeze constructions.

## Quantity accounting

- Only the successful snapshot count leaves held water and enters the new structure.
- Gourd storage, released water and projectile quantities are untouched by C.
- Shooting the held remainder still costs 40 units; E can return the remainder to the gourd.
- Manual melting restores only that structure's remaining recoverable quantity; natural melting does not refill the gourd or create persistent meltwater.
- A manual melt that would exceed the active-liquid budget is now rejected **before removing the structure**. Free capacity, then retry. This closes an existing overflow path exposed by accumulating more structures.
- Failed size/coherence/cooldown/cap/capsule checks leave the water and reserve unchanged.

## Falling shake and hard landing

These settings update the existing **Valley01 Player > Player Fall Presentation**; the original sandbox does not gain a separate camera stack.

| Parameter | Previous | Updated |
| --- | --- | --- |
| Shake Amplitude | 0.20 m | 0.45 m |
| Shake Frequency | 9.5 | 11.5 |
| Shake start / full speed | 3.5 / 14 m/s | unchanged |
| Minimum / Maximum Impact Offset | 0.04 / 0.16 m | 0.10 / 0.32 m |
| Impact Duration | 0.32 s | 0.32 s |
| Contact Hold | slow attack previously | 0.035 s full contact jolt |
| Recovery Damping / Oscillations | smooth return previously | 4 / 1 |
| Held-water impact weight | 0.25, shared with shake | 0.55, independent |
| Shared camera translation cap (First Person Head Bob) | 0.18 m | 0.38 m |

Significant contact is still determined from the existing pre-impact velocity/severity, above 11 m/s. On that one landing event, lingering falling shake clears and the camera immediately compresses downward, holds its contact peak briefly, then makes a small damped rebound and returns within the configured duration. A 35 ms peak makes contact perceptible at 30/60/144 Hz rather than disappearing between samples. Safe pond impact keeps its 0.3 multiplier. Falling shake keeps its 0.25 held-water attenuation; impact has its own 0.55 multiplier so landing while bending is still clear.

Ordinary and buffered jump protection, aim rotation, player capsule, walking/jumping/ledge responsiveness and disabled health/death remain unchanged. There is no stun, forced animation or movement penalty. FirstPersonHeadBob remains the sole camera-position writer. Use **Enable Falling Shake**, **Enable Landing Impact**, and the existing head-bob toggle independently. Recovery, contact hold and both amplitudes are Inspector tunable. The old attack-fraction field remains hidden only for serialized compatibility.

## Changed implementation

- **WaterStream.cs:** counted tail selection, bounded C commit, shared full/partial mesh factory, guide-tail trimming, partial-count cleanup, temporary liquid separation from overlapping new partial ice, atomic manual-melt budget check.
- **FrozenWaterStructure.cs:** runtime progressive-origin flag; existing independent mesh/collision/anchoring/melt lifecycle retained.
- **StreamManipulator.cs:** configurable C press through the existing input path, action priority and small optional feedback panel.
- **PlayerFallPresentation.cs:** contact peak, damped recovery, separate held-impact weighting and stopping residual turbulence on contact.
- **Valley01 / PillarCourse:** partial-freeze settings and control hints; Valley's existing camera fields/cap. No terrain, water-source, quest, objective, art or input-action asset changes.
- **ProgressiveFreeze01Builder / Validation / Traversal / Performance / ProgressiveImpact01Validation:** editor-only migration, accounting/safety, temporary traversal and operation-cost measurements. Falling02Validation now checks the stronger reduced held-water offset instead of its old 6.5 cm ceiling.
- **ClimbSafetyValidation:** retains the strict historical pose test and provides a separately named comparable-safety entry; the baseline issue below is not silently counted as passed.

## Validation and evidence

Reports and screenshots: **Builds/ProgressiveFreeze01Preview**. Editor menus: **Aquarius > Progressive Freeze 01 > Validate Partial Freezing / Compare Equal Water Cost**.

Automated checks cover both scenes, three consecutive C commits in one held session, unchanged surviving positions/head/reserve, F remainder, cooldown/minimum/cap/scattered-tail failure, real 30/60/144 Hz movement and airborne selection, underfoot support, walking/jumping, successful partial-ice ledge catch, support expiration/falling, unsafe torso-level rejection, gourd draw, projectile and return integration, manual melt accounting, independent expiration and budget-safe rejection. Existing tutorial, storage, projectile, ice lifecycle, valley and Mesa checks run alongside them.

Temporary flat bridge and ascending-path fixtures were traversed using the existing motor/jump/ledge system while guiding 40 remaining units. The initial player pose and droplet layout were arranged for deterministic testing; no player teleport occurred after the start, no path was saved into the level, and no runtime auto-construction/snapping was added. These are not human freehand gameplay claims.

Severe landing tests measured the full **0.320 m raw and applied first-contact compression** at 30/60/144 Hz, with roughly 0.03 m damped rebound, one event, immediate continued walking, recovered offset, unchanged aim and no health/reset consequences. Safe pond softness, jump protection, effect toggles and held-water accuracy are covered by the existing falling regressions.

### Historical recorded-rock test: baseline limitation

The exact old Rock 15 recorded pose does not detect a face in the current saved sandbox. It fails with both this iteration and the untouched approved checkpoint scene; the rock asset and importer metadata match, and movement/climb code and world geometry were not changed. Baseline and diagnostic reports retain the failure explicitly. The strict original test still reports it; a separate comparable run covers stall/timeout cancellation, route obstruction, concave corners, steep/narrow catches, intersecting ice and disappearing support. Human replay or a refreshed historical fixture is still needed; this is not reported as a passing reproduction.

### Native session and measured operation cost

A native Play Mode session drew 160 units through Q, made three timed C commits with actual fluid/collision updates, retained control of the head, and used F for the final 40. It verified reset/resource cleanup. This used scripted aim/input, without arranged particle positions; human freehand testing remains required.

Same-process Editor CPU samples compared equal water quantities: 160 units cost 0.76–0.84 ms for one full commit versus 1.53–2.21 ms summed across four smaller commits. At 640 units, four full pieces cost 6.39–6.98 ms versus 7.42–7.99 ms across sixteen pieces. Triangle counts were comparable (2044 versus 2032 per 160 units). All-object anchor sweeps measured up to 2.33 ms in the stress fixture; connectivity differed, so these samples do not establish that partial ice is cheaper to anchor. Construction cleanup checks passed. These are CPU operation samples, not live frame times or GPU/FPS measurements. Default partial cap remains eight; the stress test temporarily raised it.

## Human playtest and limits

Try stretched-tail bridge construction, airborne C footholds, gentle ascending steps, and gourd-assisted Mesa approaches. Compare F and C; try Q while progressively freezing versus releasing Q and keeping RMB held to stop spending reserve. Test manual melt/recovery, object-limit feedback, cramped capsule rejection and expired support. Judge whether the tail boundary and compact overlap are predictable. Evaluate strong falling turbulence and contact jolt with and without bending; tune comfort independently.

Ice deck/path inclination correction remains **unimplemented and banked**. Sidewall taper is not that correction. Steep sculpted slopes may still exceed the controller's walkable angle; no automatic flattening or banking was introduced. The tested gentle ascent does not establish that every freehand curve is walkable. Natural seams/gaps and different hover/melt phases may need player adjustment. Live FPS, actual key ergonomics, freehand continuity, reaction timing and camera comfort require human approval.

No automatic emergency platform, momentum cushioning, additional landmark challenge, narrative gourd quest, combat, fire, inventory/crafting or environmental polish. Stop for approval before the next phase.
