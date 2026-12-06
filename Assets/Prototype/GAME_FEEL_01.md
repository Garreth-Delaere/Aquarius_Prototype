# Game Feel01 & Valley Encounter01

Implemented in four validated stages; awaiting human playtest approval. Unity6000.3.26f1, existing URP/Input System retained. No commit/push.

## A — Embedded cave, direct reveal and lake leap

The whole onboarding arrangement and player spawn move45m farther behind the valley. The original challenges, rescue, sources, story-space coordinates and reset logic remain together. An opaque low-poly mountain/cliff envelope hides the interior from valley viewpoints. The former fabricated southwest return corridors and obsolete exterior shell are removed. A broad direct stone approach now connects the spire arrival apron to a rock-framed mouth, with the physical gourd along that approach. The sloped arrival apron remains intact. Outdoor landmarks/Fountain goal retain their world positions.

Valley01's existing reveal-area gate now controls the reveal explicitly; the old broad fallback would otherwise trigger inside the spire chamber. Its companion attention point moves to the actual mouth. The gourd remains an intentional contextual E pickup; its ownership, storage, shared-key priority and reset policy are unchanged.

The existing landing lake expands to32m wide. Its bed and surface are aligned and its shore remains walkable. Fall damage stays disabled. A protected high-speed entry triggers a large blue splash, three expanding ripples, bassy impact audio and a small shared camera impulse. Existing falling presentation and wind are reused; wind now ramps from5 to25m/s with maximum volume0.68. Scripted leap impact measured28.2m/s, with no damage/reset. Tests also cover three landing lanes and walking from the water onto the encounter shore.

Hierarchy: **GameFeel01 - Natural mountain and reveal**; original onboarding roots remain separate and translated together. Crags use existing rock geometry/material, with a projected-UV copy for the mouth and uneven cliff overhangs. Geometry is authored once, not generated during play.

## B — Two fire ghouls

**GameFeel01 - Shoreline fire ghoul encounter** contains two capsule placeholders with cheap flames. Grounded presence near the shore activates a brief anticipation followed by direct pursuit. They stop near the player; there are no enemy attacks or player-health changes. No navmesh or new combat input.

Actual held-liquid droplets inside a ghoul's contact volume are consumed. Default2 HP, up to4 units per successful contact,0.24s cooldown: a normal defeat costs8 units. Partial contact deals proportional fractional damage; one droplet is not a full hit, and a finishing hit spends only the units still required. Damage is independent of awareness; water can hurt an unaware ghoul without starting airborne pursuit. Recoil, white flash, rising steam and sizzling bass accompany hits. Defeat adds45ms hitstop, a collapsing/spinning silhouette and temporary ash. No frame-by-frame drain, generated usable water or reward duplication. R resets enemy state; temporary feedback is bounded.

A recorded actual160-unit environmental draw defeated both ghouls, spending16 and leaving144. Camera/guide inputs were scripted; liquid simulation and collision/movement systems remained active.

## C — Feedback and usability

- LMB manual melting emits a deep crystalline crack, brief jagged fracture lines, decorative ice shards/water particles,45ms hitstop and a subtle translation impulse. Actual recovery and targeting/priority remain unchanged. Passive melting produces no hitstop or manual burst.
- Coyote time0.12s complements the existing jump buffer. It is consumed on takeoff and cannot produce additional air jumps. Jump presses during hitstop remain buffered until movement resumes. Input is evaluated at the beginning of each simulation step for consistent low-frame-rate grace.
- Droplet rendering is1.3x larger; physical radius, water quantity and budget are unchanged. The optional metaball experiment is unchanged; current gameplay uses the existing droplet renderer.
- The companion follows at camera-local(1.8,-0.1,3.8), farther away and to the side. Authored guiding/lead/wait/recovery remains intact.
- First-use mechanical instructions use large key indicators and brief animated cards near the centre, distinct from spirit dialogue. Water-lesson cards follow existing action evidence; movement/F cards dismiss when performed. Gourd controls remain brief/nonblocking. Cards time out instead of permanently covering the view.

## D — Localized Frozone tuning

Comfortable climb threshold60→65°, with the existing8° smooth traction transition. Bank-aware centreline sampling, downhill acceleration, steering, width, thickness, organic edges, collision and aiming are preserved. Ordinary walking retains grip; ordinary terrain slope settings remain unchanged.

Distance cost3→4 units/metre. A160-unit held body now budgets approximately40m of ice arc rather than53.3m; practical player travel is shorter due to construction lead/turns. The saved spire ascent passes with F maintained and no jump workaround:155 units used,5 left. That margin is modest; wider or longer human routes may require retrying, and the replenishing puddle remains accessible. Melting returns paid units, never the decorative geometry/effect count.

## Inspector tuning

| Select | Settings |
|---|---|
| Player > First Person Motor | Coyote Time0.12; existing Jump Buffer Duration0.15; Guided Climb Threshold65; Guided Slip Transition8 |
| Player > Stream Manipulator | Guided Water Per Metre4; existing Guided Distance Cost toggle and movement/geometry settings |
| Player > Water Game Feel (also sandbox Player) | Hitstop Duration0.045; Camera Impulse0.055m; Impact Volume0.65; Particle Material |
| Player > Player Sensory Feedback | Maximum Wind Volume0.68; Wind Start Speed5 / Full Speed25 |
| Drawn water - persistent droplets > Water Droplet Renderer | Visual Size Multiplier1.3; original mesh detail/metaball toggle |
| Player > Water Spirit Companion | Follow Offset(1.8,-0.1,3.8); existing Travel Speed/recovery controls |
| Player > Mechanic Cues | Duration6s; Key Font Size34 |
| Player > Waterbending Education | Prominent Instruction Duration7s; Prominent Key Size34; ordinary dialogue font remains separate |
| Each Fire ghoul > Fire Ghoul | Health2; Detection Range14m; Speed1.5m/s; Anticipation0.5s; Stopping Distance1.8m; Contact Cooldown0.24s; Water Contact Radius1m; Water Per Hit4; Knockback Speed5.5m/s; Activation Area |

Ghoul models/effects/ash are placeholders. Procedural impact audio is generated once per player; it is not final sound design. The chamber and mouth positions are ordinary saved scene transforms/meshes. **Do not rerun the builder over hand edits**: StageA deliberately refuses an already-installed scene. The Editor builder records the authoring workflow; it does not run in a build.

## Validation and evidence

[Stage checks](../../Builds/GameFeel01/validation.txt) · [Regression groups](../../Builds/GameFeel01/regression.txt) · [Preservation audit](../../Builds/GameFeel01/preservation-audit.json).

[Valley reveal / gourd / leap recording](../../Builds/GameFeel01/reveal.mp4) · [Fire-ghoul water encounter recording](../../Builds/GameFeel01/encounter.mp4) · [Exterior inspection screenshot](../../Builds/GameFeel01/cave-exterior.png).

Tests use arranged poses and scripted inputs, not human usability approval. The recordings use the saved scene, actual CharacterController, normal environmental water draw and actual liquid simulation; no extra water supply or forced movement along a path. Recording notes identify arranged starting progression/poses. Audio and video tracks are included.

Focused checks cover exit walk/leap and protected impact, off-centre lake lanes and walk-out, mountain masking from valley viewpoints, grounded pursuit/airborne protection, unaware water damage, exact hit cost/cooldown/defeat/reset, coyote grace and double-jump prevention at30/60/144Hz, LMB melt/recovery, passive-melt separation, and65° ascent/72° sliding/downhill momentum plus held-only spire traversal.

Six regression groups pass: guided curves/banks/downhill/pause/splits; complete LMB freezing/melting and held-first accounting/stationary suppression; gourd/shared E/storage/narrative and physical course; rescue/dialogue/power transfer; crouch/jumps/ordinary traction; gradual ice lifecycle. Two historical storage/traversal fixtures now use the authored reveal area rather than the removed return loop. Historical Frozone01/03 angle assertions and old Guided02 return geometry are superseded by this iteration's focused checks. Existing PillarCourse dangling local references remain documented baseline warnings, preserved rather than silently cleaned up.

## Performance and limits

Two simple CharacterControllers; bounded held-droplet contact checks and occasional ground probes; no pathfinding or fluid solver. One256-particle impact pool, one32-fragment pool, three reused line renderers and two28-particle flame systems. Cosmetic particles cannot be recovered as water. Materials/audio/soft texture/fragment mesh are created once per player and released on destruction. The transparent feedback material is a referenced asset so its shader variant is available to builds. Existing guided mesh limits remain unchanged.

No target-device FPS benchmark or standalone player build was performed. Human steering, resource balance, placeholder audio, UI prominence/overlap, steam/splash readability and cave composition still need playtesting. Ghoul contact uses current held-droplet positions; extreme high-speed/low-frame-rate gestures can miss the small contact volume. Pursuit is for open ground and does not navigate complex obstacles. The generous torso contact volume is not per-triangle collision; thin-obstacle interactions have not been validated. This is a shallow walkable lake, not a swimming system.

## Modified files and next test

Scenes: Valley01; PillarCourse gets shared feedback and localized motor/cost tuning only. New runtime: WaterGameFeel, FireGhoul, MechanicCues. Modified runtime: FirstPersonMotor, FirstPersonHeadBob, StreamManipulator, WaterStream, WaterDropletRenderer, WaterbendingEducation, WaterbendingTraversal. Companion spacing is a serialized scene change. New GameFeel01 geometry/material assets and Editor authoring/validation tools; two existing validation fixtures updated for the relocated reveal. Pre-iteration checkpoint: .checkpoints/GameFeel01/before.zip. Unrelated scene records and prior uncommitted Frozone work are preserved.

Reload Valley01. Play through the cave, acquire the gourd, inspect the framed reveal, jump into the lake and walk onto shore. Wet the ghouls with RMB-guided water; try sustained contact and swipes. LMB-melt ice, compare passive melting, jump just after an edge, and check the new cards/companion spacing. Compare65° climbing and downhill flow; retry the spire with one held body.

The roadmap banks vertical F pillars, downhill-first onboarding, enemy attacks/player recovery, broader combat, reactive objects, ecosystem, waterfalls, landmarks and Fountain resolution. Full32-point lecture notes were not attached; available principles are retained without inventing their missing text. Await human approval before further implementation.
