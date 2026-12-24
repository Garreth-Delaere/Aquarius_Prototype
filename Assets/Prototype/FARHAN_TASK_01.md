# Farhan Task 01 — Water Integrity & Collision Reliability

Implemented; awaiting human playtest approval. Task 02 and subsequent tasks have not begun. The full supplied playtest queue is recorded in FARHAN_PLAYTEST_QUEUE.md.

## Findings and changes

**Stranded physical water:** the incoming simulation kept obstructed droplets selected indefinitely. A real sphere-cast obstruction plus separation from the intended droplet position now accumulates a stall timer only when the drop makes negligible progress towards that position. A persistently stranded drop is deselected in place and becomes ordinary loose water. No position reset, teleport through geometry or resource deletion occurs. The existing gathering system can recollect it when the held body returns within clear reach. Transient collisions and unobstructed follower lag do not qualify. Progressive freezing suppresses detachment while committing the current shape.

Settings on WaterStream: stranded distance 1.2m, persistent stall 0.65s, automatic rejoin exclusion 0.5s. Existing loose-water lifetimes and basin-return rules still apply. No new expiry rule or capacity change.

**Continuous B artifacts:** the incoming ribbon connected all selected ranks, even when physically separated. The main connected leading range retains the approved Continuous B material, taper and 768-triangle geometry. A gap above 1.2m stops that surface range; the remaining physical units stay visible using existing droplet rendering until reconnection. This intentionally uses one bounded surface rather than adding simulations or unbounded meshes. Actual ring tangents now follow the current spatial curve rather than lagging behind rapidly moving centres; parallel transport between neighbouring rings avoids frame skew during reversals. No cursor-controller changes.

**Jump-and-hold wall bug:** following the user's clarification, jumping into a steep face and continuing forward reproduced a stuck capsule and 585 repeated ground-level dust bursts over the scripted fixture. The motor continued to request downward speed while native contact reported ground on an unwalkable face. PlayerFallDamage treated sustained contact at that requested speed as hundreds of new landings, causing PlayerSensoryFeedback's landing emitter to fire repeatedly. The emitter itself was not changed.

The motor now removes inward pressure during unsupported descending steep contact and applies the existing downhill slide direction/speed. It reuses the current ground probe and slope limits; ordinary walking, water control and camera tuning are not changed. Sustained native contact is no longer a new landing event. A real airborne-to-ground transition still produces landing feedback.

## Focused validation

Unity compilation passed. Scripted native CharacterController movement compared vertical, 70-degree, 60-degree and walkable 50-degree faces. The two stuck steep cases changed from 585 dust bursts each to zero and ended on walkable support near the floor. The walkable comparison retained its single landing burst; the vertical-wall case stayed stable. The initial no-water walking-only cavern probe did not reproduce the bug; the jump-and-hold condition was essential. These are native simulation fixtures, not a human keyboard playtest or recording of Farhan's exact wall.

Water fixtures passed 10 direct integrity checks plus 11 retained construction/freezing/melting/release/collision/dynamic-extension checks. A separate existing swept physical liquid strike still damaged a Withered. The runner reports 11 passes because the 11 retained assertions are wrapped as one group.

- The pinned-drop fixture changed from 160 selected including the stranded tail to 159 selected plus one loose unit, still 160 physical units. The blocked unit stayed behind the wall.
- Returning the held body to the actual stranded position recollected all 160 units. Freezing and melting retained the exact total.
- Four arranged physical clusters separated by four metres previously produced a ribbon triangle edge about 3.65m long. The revised surface's largest edge was about 0.157m; the connected 40-unit head remained Continuous B and the other 120 units stayed visible as droplets. Rendering changed no ownership or quantity.
- Existing precise and moving-shape progressive freezing, melting, release velocities, physical obstruction and fast/slow extension/recollection checks passed.

Evidence is in Builds/FarhanTask01: after-validation.txt, regression.txt, combat.txt, findings.txt, wall-jump-before.csv, wall-jump-after.csv and the no-water cavern probe traces/census. Historical failed development attempts are not baseline gameplay failures; the confirmed incoming failures are described above.

## Performance and limits

No additional physics casts were added to ordinary water control or the player-contact fix. Stall checks reuse existing collision results and add bounded scalar work per simulated droplet. Gap checking is linear in selected quantity, with one surface capped at the existing 768 triangles. Separated water temporarily uses the already bounded particle renderer. No additional input smoothing or latency was added. This is not a measured gameplay FPS benchmark.

Small water ripples and self-overlap of genuinely overlapping physical water can remain. A split trailing cluster temporarily appears as droplets rather than a second Continuous B surface. Stranding/rejoin thresholds and rare cave-wall configurations still need human evaluation. The exact rescue-passage wall has not been identified; the jump/hold failure was reproduced and repaired on equivalent steep-contact fixtures. No global lighting, sound redesign, combat balancing, controls remapping or new features were implemented.

## Preservation and recovery

Full incoming checkpoint: .checkpoints/FarhanTask01/before.zip. Scoped incoming runtime sources and metadata: Archives/FarhanTask01Incoming/Assets/Prototype/Scripts/. Existing approved Phase A.2/A.3 checkpoints remain. WaterCursorMotion, StreamManipulator, combat damage, quantities, camera, materials, scene geometry and all unrelated checkpoint files are preserved. Changed runtime files: WaterStream.cs, WaterDropletRenderer.cs, FirstPersonMotor.cs, PlayerFallDamage.cs; added two Editor-only reproduction/validation helpers.

Restart/reopen the scene after compilation. Hold-RMB and existing F freezing/melting remain; the requested LMB remap belongs to Task 02 and was not implemented. Stop for human playtest approval. No commit/push.
