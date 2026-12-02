# Frozone Movement02 — awaiting human playtest approval

Frozone01 momentum, unrestricted aiming, steep-ascent failure and downhill acceleration are retained. This iteration changes guided path geometry and the three specified onboarding lines. The spire chamber, sources, transition and valley are unchanged; their pending work remains banked. No commit/push.

## Geometry findings and implementation

The old guided builder reused independently reconstructed freeform cross-sections, including overlapping historical samples. Different local frames were then blended and joined by index. Turning could rotate/collapse corresponding edges, fold the walking surface or produce a protruding seam. Camera heading was also a poor end-tangent estimate for a moving forecast point during a curve, causing repeated bend-out/bend-back banking. Banked foot-height feedback and end-cap shading amplified the visual ridges.

**Guided paths now use a continuous swept ribbon:**

- A curved trajectory extends the actual committed endpoint and tangent. Its end orientation follows motion of the forecast point rather than independently rotating a rigid section towards camera yaw.
- Arc-length sampling and transported frames give adjacent cross-sections coherent orientation. Curvature controls the direction/severity of banking, with filtering and a distance-based limit on roll changes.
- The previous endpoint ring is welded to the new rings, with internal end caps removed. Existing collision vertices stay bit-identical during growth; already established ice is not re-sculpted under the player.
- Centreline elevation advances with the requested grade, with a bounded correction around the requested front. This avoids feeding bank/foot-height noise into every paid extension. Near-vertical aiming remains bounded and can reject body intersections without charging water.
- Tight/folding or backward extensions are deferred while existing support is reused; they do not produce inverted quads or spend water. Releasing/resuming F nearby can reuse the last coherent endpoint instead of laying an overlapping start pad. Distant restarts remain independent structures.
- At the existing bounded structure-size limit, a continuation starts with the same cross-section, frame, banking and organic phase. Saved geometry is not retroactively altered.

**Organic appearance is separate from support:** functional width varies smoothly and asymmetrically. A separate render mesh adds irregular/chipped outer lips and underside thickness. The central walking deck matches the smooth collider exactly. Deck normals avoid artificial shading ridges at caps/joins. Existing ice material, target highlight, water particles and crackle remain in use. Decorative offsets also shrink during the existing melting steps.

Water still costs12 units per successfully committed section, held first then acquired gourd storage. Reusing an already covered front or rejecting a fold spends nothing; no extra usable water is created. Default source quantities/capacities are unchanged. Freeform waterbending and progressive freezing retain their existing geometry path.

## Onboarding corrections

1. **“Follow me.”** appears immediately when the power-transfer effect completes; the companion begins guiding at that point. It is a brief nonblocking spirit subtitle using the existing presentation.
2. **“The ice will also melt slowly over time.”** is spoken through that presentation after the first successful manual melt. Its trigger is independent of whether earlier tutorial lessons were completed in order. Existing lesson/reset tracking is reused.
3. **“I'll wait for you on the other side.”** now appears after arrival on the first mandatory crossing's far bank—the middle puddle platform in the supplied cave image, near tutorial-local(24,0.4,2). The spirit departs towards the next gap immediately while the line is visible. The previous near-takeoff invitation and timed staring hold are removed. It does not repeat at every crossing; resets restore the normal sequence.

Other conversations, choices, controls and narrative phases are preserved.

## Inspector tuning

Find the water object through **Player > Stream Manipulator > Water**. On its **Water Ice Surface > Guided ribbon continuity**:

| Setting | Default | Purpose |
| --- | --- | --- |
| Guided Ring Spacing |0.18m|Smaller: more geometry samples; larger: cheaper/coarser surface.|
| Guided Bank Strength |45|How strongly curvature banks the surface.|
| Guided Maximum Bank Angle |20°|Banking limit; separate from freeform ice tuning.|
| Guided Bank Change Per Metre |18°/m|How quickly banking blends over distance.|
| Guided Width Variation |0.08m|Smooth, asymmetric edge width variation.|
| Guided Edge Irregularity |0.035m|Render-only outer-edge/underside chips.|

**Player > Stream Manipulator** retains Guided Look Ahead, Step, Maximum Reach, Free Guided Inclination and Water Per Section. **Player > First Person Motor > Frozone01 experiment** retains all movement parameters byte-for-byte; this iteration adds no steering, velocity or attachment system.

Edit the source Water Ice Surface outside Play Mode and restart for a repeatable comparison. Settings are copied into new structures; existing ice keeps its committed geometry/settings. Banking/edge tuning does not rebuild established paths underneath the player.

## Validation and recordings

[Focused results](../../Builds/Frozone02/validation.txt) · [movement cases](../../Builds/Frozone02/cases.csv) · [regressions](../../Builds/Frozone02/regression.txt) · [preservation audit](../../Builds/Frozone02/preservation-audit.json).

Actual CharacterController/motor input simulations cover straight ascents/descents, left/right turns, a30° sharper direction change, a392° circular ascent, S curves, a faster descending curve, banking reversals and F release/resume. Additional cases use30 and144 simulated updates per second. Checks assert closed collision topology, no inverted walking quads, exact old-vertex preservation, matching structure-split rings, both banking directions, decorative separation from the walking deck and exact liquid/ice/reserve quantities. Near-vertical safety and distant restart after a full chunk are checked. The three dialogue triggers, immediate companion departure and reset passed.

The retained Frozone01 momentum/steep failure/free aiming/resource checks pass, as do core crouch/jump/landing/expiry, cinematic/rescue/choice, freeform continuous geometry/inclination, ice lifecycle and gourd input/accounting suites. These are focused current checks, not a claim that every historical fixture has been updated for the intentional dialogue timing changes.

Recordings:

- [Curved ascent, brief release/resume and completed path from behind](../../Builds/Frozone02/curved-ascent.mp4) —7s.
- [Banked downhill curve and completed path from behind](../../Builds/Frozone02/banked-descent.mp4) —5s.
- [Combined recording](../../Builds/Frozone02/curves-and-lookback.mp4) —12s; [recording notes](../../Builds/Frozone02/movie.txt).

These recordings use scripted W/F/camera input and actual player collision/movement over a gap; only a starting ledge is arranged. An overview and orange capsule proxy are recording-only. The videos arrange640 held units plus the existing reserve for extended geometry stress; automated long-loop stress uses800 held units. **Those are test supplies, not changes to normal game capacity or water acquisition.** Human freehand steering, appearance and feel still require approval.

## Limits and performance

Extremely abrupt reversals or bends tighter than the ribbon width can defer new construction; the player must leave space and steer into the turn. No automatic movement or path attachment was added. Self-intersecting paths, fast pitch changes and separately melting/hovering structures can still produce difficult situations; the existing collision/hover/lifecycle systems were not redesigned. The spire chamber's existing landing limitations remain queued for its dedicated redesign; this iteration does not claim that chamber solved.

New guided rings and render-only irregularity are bounded. One renderer and one functional MeshCollider remain per structure; the separate visual mesh costs additional bounded mesh memory and normal updates on paid construction commits. Existing collider commit cadence and limits remain. No fluid solver, new particle system, extra per-frame physics query or dependency is introduced. Human target-device profiling remains separate from geometry feasibility.

## Files and scope

Runtime: new **GuidedIceLoft.cs**; modified **WaterIceSurface.cs**, **FrozenWaterStructure.cs**, **WaterStream.cs**, **StreamManipulator.cs**, **CavernRescueOnboarding.cs**, **WaterbendingEducation.cs**, **WaterbendingTraversal.cs**. Added **Frozone02Validation.cs** for focused Editor checks. Report/backlog/README updated. No scene/material/terrain assets were edited. Frozone01 motor, portable storage and construction-feedback scripts remain byte-identical to their pre-iteration copies. Backup: **.checkpoints/Frozone02/before.zip**.

Human test: replay the rescue and first water lessons to confirm all three lines and immediate spirit departure. In an open play area, create ascending turns, an S path and a downhill turn, release/rehold F, then stop and look back at the finished stream. Compare smooth support with the outer-edge irregularity. The spire layout and all previously banked environmental developments remain for later iterations. Stop here for human playtest approval.
