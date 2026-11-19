# Two draws per water supply

Each of the four pillar basins and four rock pockets now has Draw Limit = 2. The default for new WaterSource components is also 2. This is a count of separate draws, not a shared water-volume limit.

A successful start spends one draw immediately. Holding LMB continues that same mass without spending more. Releasing early still spends the attempt. Further draws from an exhausted source are refused; the aimed-source hint displays remaining draws or an empty-basin message. The water surface now changes from medium blue (two draws) to deep blue (one draw) to gray (empty). It stays visible when exhausted.

Loose-water pickup, sculpting, freezing and targeted melting remain unchanged. Player respawns/R and component toggles do not replenish supplies. Backspace is a development full reset: clears liquid/ice and replenishes the registered sources. Restarting Play Mode or reloading the scene also starts fresh. A full liquid budget or already-held water rejects a new draw without charging a use.

Implementation: WaterSource owns each allowance and exposes TryBeginDraw; StreamManipulator routes player drawing through it and updates hints/reset behavior. WaterStream's low-level BeginSource remains available to simulation tests and does not independently track basin stock. No new continuous Update loop or extra physics queries were added for this limit.

Playtest: draw and release twice from one basin, confirm a third press yields no new water, then check another basin still has two attempts. Re-grab loose water and freeze/melt it. Press R and confirm stock stays depleted; Backspace should replenish stock while clearing constructions. Check rock pockets as well as pillar basins. An early release deliberately wastes an attempt. This scarcity encourages longer, planned gestures but does not enforce a minimum shape length.

Verification: isolated Unity 6000.3.26f1 compilation and focused checks passed. The saved course was checked for eight source components, each explicitly set to two, with no other scene edits in this step. Normal in-game UI/feel checks remain pending.

PASS: two successful draws, third denied, early release charged, held redraw rejected, independent basins, loose-water reuse, no refill from toggling, full-budget attempts not charged, full sandbox refill, existing ray selection.

## Stock color feedback

WaterSource exposes Full Color, Low Color, Empty Color and an optional Water Surface Renderer reference. Existing basin and pocket surfaces are found by their child name containing Surface; stone beds are excluded. Colors use per-renderer MaterialPropertyBlock overrides without changing shared materials or shaders. Updates happen on source initialization, successful draws, reset and Inspector edits, not every frame. With non-default draw limits, more than half remaining uses Full Color, half or less uses Low Color, and zero uses Empty Color.

Isolated Unity compilation and the extended basin validation passed: full/low/empty colors, independent surface tints, stone exclusion, reset color restoration and existing draw limits. Actual color appearance under the course lighting still requires Play Mode review.
