# Core Gameplay Refocus01 — Stage B

Implemented after Stage A approval; awaiting human playtest approval. Stage C is not started. Unity6000.3.26f1, existing URP/input retained. No commit or push.

## Playtest

Reload Assets/Scenes/Valley01.unity from disk before playing. Follow the cave normally, rescue the spirit, test the midway spire puddle, then take the existing cave-mouth leap into the lake. The Fountain's cyan crown identifies the destination on the shorter, second-highest twin spire. The main ascent curves around its eastern side.

1. Walk/parkour from the lake to the broad contested spring terrace and low stepping rocks.
2. Reach the exposed shelf and sculpt an ascending ice connection to the east recovery ledge.
3. Collect water there and build a rising connection to the north turning ledge.
4. Parkour up the upper shoulders to the final approach spring.
5. Build back towards the Fountain summit and arrive beside its basin. The open landing provides room for a later rejuvenation sequence; no completion trigger exists yet.

Try imperfect structures, falling off the east recovery ledge, recollecting water, and returning along previously built ice. No combat gates or mandated ice shapes were added. Existing gourd, melting/decay, ordinary traction and freeform sculpting parameters are unchanged. Frozone stays disabled.

## Onboarding corrections

CavernRescueOnboarding.cs restores the seven spoken lines preceding the power transfer: gratitude, insufficient healing, request for help, identity/Fountain destination, interrupted pursuer explanation, urgency and power offer. The empty player-choice beat is removed. Space continues; Enter skips. The speaker remains `...` through the identity line, becoming Water Spirit after that line is acknowledged. Reset hides the identity again. The approved power-transfer implementation/assets remain untouched.

One replenishing puddle is added on the existing east rest ledge in the spire chamber, tutorial-local(25,5.67,38), with a ceiling leak above at(25,20.5,38). The entrance source and existing chamber geometry/progression remain.

## Layout, water and future encounters

All new environment objects are under `Refocus StageB - Valley ascent and cave repairs` in Valley01. Object names are deliberately descriptive; their Transforms are the level-tuning settings.

| Place | World top position | Intended use |
|---|---|---|
| 01 Contested spring terrace | (18,1.15,-5) | Broad first water stop; future enemies can approach |
| 02/03 Low stepping rocks | (24,1.9,-3), (28,2.7,-0.2) | Ordinary jump/ledge warm-up |
| 04 Exposed construction shelf | (30,3.8,5) | Build while future enemies can approach from the shoulders |
| 05 East recovery ledge | (37,7.3,15) | Breathing room, replenishing water, rising ice challenge |
| 06 North turning ledge | (32,10.5,26) | Turn around the spire; alternative ice connections remain possible |
| 07/08 Upper shoulders | (31,11.4,30), (29.5,12.3,31) | Parkour between waterbending sections |
| 09 Final approach terrace | (29,13.4,34) | Water and open space for a later stronger encounter |
| 10 Fountain summit | Existing goal(28.97,16.85,20.71), landing top16.8 | Distinct cyan water/crown silhouette and broad arrival |

Four new outdoor replenishing pools are at(17,1.21,-5), (30,3.86,4), (37,7.36,15), (29,13.46,34.3). The last two have inexpensive visual waterfalls. Existing scattered `Natural pool` objects are disabled and removed from the active source list; they are retained in the scene for reversibility. The lake and western rock-shelf pool remain available. No global capacity/accounting changes or automatic gourd unlock.

The two existing fire ghouls are repositioned to the contested terrace(20,1.2,-2) and exposed shelf(30,3.85,6). Their scripts/health/pursuit/water reactions are unchanged. Recovery/final-approach space is prepared for Stage C without spawning more enemies or requiring defeats.

## Cave wall investigation and repair

Confirmed: numerous architectural meshes had open boundaries and only one surface, including clipped chamber walls/backing, the stone throat, ascent boundary, cave floors/slopes and mouth approach. Backfaces could be invisible/non-colliding from the opposite direction. No exact new screenshot locations were supplied for this request, so the repair covers the identified architectural cases rather than claiming reproduction of every reported spot.

Twenty affected meshes now use new solid-skin assets: original front faces retained, a back surface extruded behind them, and open boundary edges capped. Each repaired object's MeshFilter and MeshCollider reference the same new mesh. This preserves the authored openings rather than covering the cave mouth with a wall. Source mesh assets were not overwritten. The authoring thickness is approximately0.32m before scale compensation in RefocusStageBBuilder.RepairCave; edit the builder and regenerate in a scene copy if changing mesh thickness. Existing closed rocks are not duplicated.

This fixes the identified single-sided surfaces. It is not a guarantee against every inter-object seam across the entire cave. Please revisit the locations that looked wrong during playtesting; sampled collision checks cannot replace that visual pass.

## Inspector tuning

- Gap widths/heights/rest platforms: named objects01–10 under the new Stage B root → Transform position/scale. The shared SolidLedge mesh has flat top caps and closed faceted sides.
- Pool placement/size: named spring/puddle objects → Transform and child `Water surface` scale. WaterSource → Limit Draws is off; leave off for replenishing sources. Keep surfaces above their supporting rock and within reach.
- Spire leak/waterfalls: named ParticleSystems under the same root → Emission rate, Main start size/lifetime, max particles. Visual water ribbons are child LineRenderers; width/positions are visual only.
- Fountain: `Fountain broken stone crown`, ceremonial basin, bright water, flowing crown and falling water objects. The narrative goal Transform retains its existing position. No WaterSource/completion script was added to the ceremonial basin.
- Source sound: AudioSource on each new pool and on the Fountain flowing crown → Volume, Min/Max Distance. Shared WaterRill.wav is a quiet mono placeholder loop. Collection/freezing/melting feedback is unchanged.
- Dialogue: PurposeLines in CavernRescueOnboarding.cs, plus identity transition in TryContinueDialogue. Existing dialogue layout/timing fields remain in its Inspector.
- Generation/validation utilities: RefocusStageBBuilder.cs and RefocusStageBValidation.cs (Editor only). Do not rerun Apply on the delivered scene; its duplicate guard protects hand edits. Later builder refinement methods are authoring utilities, not runtime systems.

## Validation and evidence

Builds/RefocusStageB contains validation.txt, cave-repairs.txt, preservation-audit.json, screenshots and lake-to-fountain-scripted.mp4. The video is a silent, approximately45-second first-person control replay, labelled as scripted. It uses real RMB source acquisition, mouse aim/depth changes, progressive LMB freezing and native CharacterController movement/jump logic. No droplet positions or ice meshes are prearranged. The replay calls the same gameplay input methods and applies camera aim mathematically; it is not a human freehand run or a test of operating-system mouse/keyboard sampling. No position resets occur between the initial lake setup and Fountain arrival.

Passed: seven-line conversation/no choices and identity progression at30/60/144Hz; original power transfer/unlock/reset; selectable replenishing midway puddle; matching visual/collision meshes and sampled ray blocking from both sides of20 repaired surfaces; complete lake-to-Fountain ascent with three actual160-unit draws;480 total units conserved in the scripted accounting check; failed-ledgetraversal recovery around the foot of the rocks and another ordinary draw; existing spire ascent fixture; coyote/jump-buffer/melt/companion regressions; original cave-mouth route and safe lake leap/landing/walk-out.

The old Stage A two-line dialogue assertions are superseded by Stage B's restored conversation. Its spire traversal fixture remains useful and passes, but still uses arranged shapes; it is distinguished from the new input-only valley replay. Historical Frozone/response-choice tests remain outside the active specification. Existing sandbox dangling references were preserved; no new local scene references are unresolved.

Performance: ten static route rocks and three Fountain stones share one36-triangle ledge mesh. The20 cave repairs replace existing mesh/collider references rather than adding a continuous query system. New water effects are capped at24 visual particles each (four systems), with four simple LineRenderers and six quiet spatial AudioSources sharing one88KB mono clip. No extra fluid simulation, new enemies, or shadow-casting lights were added. Target-device FPS and human readability have not been benchmarked; recording/encoding is not a performance benchmark.

## Remaining work

Human playtest must judge destination recognition, comfortable ice shapes, source reach/recovery, cave seams and the complete unassisted route. Waterfall/Fountain art and audio are placeholders. The Fountain is a destination only. Stage C combat/damage/death/revival/reset and Stage D combat feedback/final rejuvenation remain pending approval. Further expansion is stopped.
