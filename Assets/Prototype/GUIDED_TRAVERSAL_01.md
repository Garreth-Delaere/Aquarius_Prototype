# Guided Traversal 01 — awaiting human playtest

Refinement Queue01 Tasks01–08 are fully human-approved and complete. This iteration follows the final input amendment: no F tap/hold distinction.

## Controls and behaviour

- **Click LMB with held water:** latch gradual tail-to-tip freezing until that body is committed. Releasing LMB/RMB does not pause it. Environmental emission stops at initiation; Q/E cannot add water while it completes. Existing visible progression and freezing sound use the original progressive builder. Safety/cap rejection can stall completion; move to clear space/clear a structure, or reset. Focus loss/reset cancels the active input session safely.
- **Click LMB without held water:** melt the targeted highlighted structure. Held-water freezing takes priority; a click cannot also melt. Existing targeting/highlight and melt recovery remain. F never invokes melting.
- **Hold F + walk + mouse:** incrementally construct connected ice ahead/below the player's feet. Mouse pitch controls a bounded ascent/descent and yaw controls turns. Release F stops immediately. Active complete-freeze finishes before F can take over.
- Q/E storage, scroll depth, freeform water motion, ice inclination, normal traction and manual/natural melting remain available.

The native input adapter owns click latching/F arbitration. Existing lower-level explicit melt and hold-step APIs remain for historical editor utilities; old hold/pause tests describe those utilities, not the new native binding.

## Guided construction implementation

Uses existing WaterIceSurface/FrozenWaterStructure build, immutable append, capsule clearance, anchoring and lifetime systems. Each successful section consumes12 existing water units: held water first, then an acquired/available reserve. No Q required. Proposed geometry is validated before either source is debited. Failed clearance, insufficient water or structure caps consume nothing. A remainder smaller than a section cannot fund another section. A contextual status reports rejection/depletion while F is held. Depletion stops generation and preserves existing support; it does not automatically brake W movement, so the player can still walk off the final edge.

The initial pad starts slightly behind the feet and ends1.6m ahead. Its centre accounts for the existing ice top profile plus a small ground-contact clearance. New sections require0.55m player displacement and at least0.08s between transactions; no stationary per-frame generation. Pitch is limited to18° initially. Existing320-unit growing-structure and8-structure caps bound geometry; reaching a cap/melting old ice rolls to a new valid structure or stops. Stopping/restarting can start a new overlapping pad/structure. No new continuous collision-query loop, pathfinding or movement physics.

Inspector: **Player > Stream Manipulator > Guided traversal** — Guided Look Ahead1.6m, Guided Step0.55m, Guided Slope Limit18°, Guided Water Per Section12. Existing **Water > Water Ice Surface** settings control width/frame/bank/clearance. **Portable Water Storage** retains the existing ownership/capacity/rates; acquisition release protection still gates reserve funding. WaterStream owns the transactional geometry/debit helper; PortableWaterStorage exposes only an internal debit operation.

## Environment and backlog

“Ice melts over time.” is now **“Don't forget that your ice will melt over time.”** Five cave source puddles receive copies of the existing16-particle ceiling trickle, aligned with roof raycasts and lifetime to reach the water. The spirit-water pool retains its existing leak. These effects add no gameplay water, lights or colliders. No cave redesign or new tutorial sequence.

Banked: replace conventional reserve HUD with a physical bottom-left gourd model and animate water leaving/entering it. Further general onboarding polish is deferred in favour of the playing terrain. Crafting/component quest and other previously banked systems remain pending.

## Validation and evidence

Scripted actual CharacterController checks: flat, +8° ascending, −8° descending and yaw-changing paths cross a gap from a short starting platform without jumping. Stationary suppression and exact stored+frozen quantities pass. Separate checks pass for single-click complete progressive freezing, subsequent targeted LMB melt, held-first/mixed funding and insufficient-funds rejection without debit. Final coordinates/counters are in [check.txt](../../Builds/Guided01/check.txt).

[Outdoor gameplay recording](../../Builds/Guided01/outdoor-guided.mp4) uses the existing valley with a temporary starting platform,80 arranged environmental held units and160 stored units, scripted W/F/camera inputs, and a pause/restart. It is a feasibility demonstration, **not human freehand gameplay**. Temporary recording geometry is not in the delivered scene. The recording passed: final position(1.85,5.17,−1.79),216 frozen units+24 stored+0 liquid=240 initial units. It crosses unsupported space over the valley floor, pauses/stops and resumes while turning and changing elevation.

Existing water sculpting/ice source geometry code is retained; the native input contract changed, so historical F-melt/hold-LMB fixtures are not claims about current controls. The final compile/motor/primary-click/accounting checks passed after the status-feedback addition. No broad project-wide regression run or built-player FPS profile is claimed. Important human checks: F start/restart at real cliff edges, abrupt aiming changes, depletion near an edge, melting/expiry of supporting ice, freeform-to-guided transitions, and sound/readability. Construction can intersect environment surfaces as existing ice does; it cannot navigate obstacles for you. Sharp nooks and steep climbs remain freeform problems.

Modified runtime: StreamManipulator.cs, WaterStream.cs, PortableWaterStorage.cs, WaterbendingEducation.cs, EnvironmentalOnboarding.cs and FirstPersonLook.cs. New Editor Guided01Check.cs and Guided01Environment.cs. Valley01 adds the leak group and guided-control tuning only; original geometry is preserved. No commit/push. Stop for human playtest approval.
