# Stage B refinements — cave guidance and learned controls

Implemented; awaiting human playtest approval. Stage C is on hold for the SCAMPER review of hostile-creature/water interactions. The current fire ghoul implementation is preserved. No commit or push.

Reload Assets/Scenes/Valley01.unity from disk before testing. Unity6000.3.26f1, render pipeline and native input setup are unchanged.

## Changes

- One instructional presenter now handles movement, sprint, water controls and contextual E interactions. LEFT SHIFT reads “Sprint while walking.” Key labels shrink to fit their padded containers.
- After a successful action, the prominent card moves into the learned-controls list below the objective over0.4 seconds. The list persists through later lessons and remains readable with the cursor released. It hides during blocking dialogue/cinematics and clears on player reset. Bindings are unique: freezing/melting share LMB; environmental interaction and gourd refilling share E. Fast successes observed during earlier card transitions are queued rather than lost.
- Removed the follow-the-cries passage prompt, the move-closer-to-creature prompt and the repeated jump-onto-ice instruction. Their progression checks remain. The gourd's old extra instruction paragraph is suppressed where the unified cards are available; its reserve HUD and input logic remain.
- Spirit pickup reach is2m, previously1.65m. Facing/visibility, obstruction checks, contextual E priority and approved beside-pool placement remain.
- Eighteen broad shadowless cave fills are disabled. Visible crystal clusters replace their unexplained lighting. Three clusters guide the pre-rescue route; four more are dormant until waterbending is acquired, then illuminate smoothly. The steady cave budget is seven local point lights after acquisition: three pre-rescue crystals, three post-rescue crystals and the spirit pool. All seven cluster bases are grounded on supporting rock surfaces during authoring; no grounding queries run during gameplay. The exit crystals use daylight/emissive appearance rather than another point light. The approved power-transfer effect retains its temporary light.
- The spirit-water pool has a brighter emissive material and a stronger local cyan light, distinguishing it from ordinary blue supplies.
- Cosmetic ceiling leaks emit4 drops/second instead of8, with visual size0.04375 instead of0.035 (+25%). No manipulable-water particle parameters or quantity were changed.

## Geometry findings and corrections

The screenshot's spire-entry crevice was reproduced: an obsolete southwest return opening had been left between the circular chamber backing and neighbouring rock. Five overlapping visible, solid rock sections close it. The intended south entrance and nearby recovery slope remain usable.

No progression-triggered wall activation was reproduced. The chamber completion code changes companion/progression state, not rock activation or collision. Scripted before/after snapshots confirm unchanged rock transforms, activation and collision state. A fixed right-hand mouth crag occupies much of the view when arriving at the upper landing. Both right mouth crags are moved3m outward; a closed, sloping stone lip fills the exposed floor-to-wall seam. This opens the view towards the gourd and valley without changing the existing main exit trajectory.

These are localized repairs, not a guarantee that every cave seam is eliminated. Please revisit the photographed positions during playtesting.

## Where to tune

| Setting | Location |
|---|---|
| Minimum card reading time, transition duration, key font, reference font and row height | Player → MechanicCues. Defaults:0.65s,0.4s,30,15,27. Gourd introduction display limit remains6s. |
| Objective font and pickup reach | CavernRescueOnboarding component → questFontSize / pickupDistance. Pickup is2m. |
| Post-power crystal fade, colours and light intensity | `Stage B refinements - crystal guidance and stone joins` → CaveCrystalGuidance. Defaults:0.8s fade,1.15 light intensity. This overrides post-power crystal base colour at runtime. |
| Crystal positions / static pre-rescue light ranges | Named crystal clusters under that root → Transform / child Light. All new point lights are shadowless. |
| Pre-rescue crystal colour | Assets/Prototype/StageBRefinements/CrystalGlow.mat. |
| Spirit pool glow | SpiritPoolGlow.mat in that folder; emission colour/intensity. Existing `Pool readability - one shadowless point` → intensity2, range5.5. |
| Ceiling droplet rate / size | Existing named `Ceiling leak` / `trickle` ParticleSystems → Emission rate / Main start size. Valley waterfalls and manipulated water are unchanged. |
| Sealed opening | Five `Southwest chamber seam closure` objects under the new root → Transform / MeshCollider. |
| Exit joins | Same root → `Mouth right stone lip - closed floor join`; the two existing `Mouth side crag right` objects are moved outward. |

Existing water sources, valley layout, gourd quantities, movement/coyote/jump/landing, freezing/melting and enemy scripts are preserved. PillarCourse's scene file is unchanged; shared UI sizing only applies if its presentation is used.

## Validation and screenshots

Builds/StageBRefinements contains validation.txt, font-layout.txt, changes.txt, preservation-audit.json and seven first-person screenshots.

Checks cover actual jump/sprint recognition; delayed card-to-reference transition; persistent unique bindings and LMB caption update; reset; quick Q/E observations through animation delays; font fitting for HOLD RMB/MOUSE/SCROLL/LEFT SHIFT/WASD+SPACE at720p/1080p card bounds;2m pickup with wall/distance rejection; real rescue/power transfer and crystal fade/reset; reduced cosmetic leaks; blocking the obsolete opening; passage through the south entrance, recovery slope and gourd approach; static geometry before/after spire completion; supporting rock beneath all seven crystal clusters.

The Stage B regression suite also covers the input-only lake-to-Fountain replay, water accounting/recovery, the existing spire traversal fixture, approved movement/game-feel checks and the protected cave-mouth lake leap. These are scripted tests, not human freehand usability testing.

Screenshots use arranged first-person camera positions and scripted actions. Water acquisition/sculpting/freezing/melting in the HUD demonstration uses gameplay methods; the standing-on-ice discovery flag is an observer fixture for the melt-card screenshot. Some HUD state tests likewise synthesize already-verified observer flags/stock changes to exercise presentation timing. No such setup code is included in runtime gameplay; the evidence drivers remain in the isolated validation project.

Historical tests that require the removed passage/ice-jump prompts, response menu or Frozone are superseded by this specification. Existing sandbox dangling references remain unchanged. No new local scene references are unresolved.

## Human playtest and remaining limits

Play from awakening: read the first card, jump, observe its move into the list, sprint, rescue with E from a little farther away, then compare the brighter pool with ordinary water. After receiving powers, check that the new crystal route illuminates. Draw, sculpt, scroll, freeze, walk on ice and melt; verify that the learned entries accumulate and remain useful when releasing the cursor.

Retry the photographed crevice, fall into the spire recovery area, and finish the ascent towards the gourd/valley. Check for remaining seams or an obstructive right-hand wall from your actual route. Use R/reset and verify that learned controls clear and post-power crystals darken.

Crystal visibility, brightness, transition readability and comfort require human approval. FPS has not been benchmarked on target hardware. Lighting uses fewer steady point lights; the new crystal controller only changes renderer properties/lights during its short illumination transition. No fluid simulation or expensive continuous collision query was added. Combat development remains on hold.
