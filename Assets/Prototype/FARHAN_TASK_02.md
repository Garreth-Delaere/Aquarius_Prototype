# Farhan Task 02 — Controls & Environmental Interactions

## Status

Implemented as a localized pass; awaiting human playtest approval. Task 01 water-integrity and wall-contact fixes remain intact.

## Changes

- Native input now samples **LMB** for the existing progressive freeze action and contextual ice melt. Hold **RMB** remains the water grasp/manipulation action. The obsolete F binding is no longer sampled.
- Active tutorial prompts, H controls text, water lifecycle messages, and Withered advice now say LMB for freezing/melting.
- Gradual melting retains its existing lifetime, geometry contraction, collider updates, and water accounting. The existing physical shrink is paired with a stronger cool tint (`meltReadability = 0.85`) so deterioration is easier to read without adding HUD or changing timing.
- `WaterResponsiveProp` and `WaterImpactAccumulator` were inspected. Distinct later impacts already re-arm after meaningful separation/direction changes, while continuous overlap remains gated; no global prop destruction or passive-force change was introduced.

## Validation

Source-level review confirms the LMB edge is isolated from RMB grasp and target-latching. Existing freeze/melt interruption and accounting paths are preserved. A Unity playtest should verify actual mouse presses, gradual visual deterioration, and two deliberate impacts against the large onboarding rock.

## Limitations

No movement, combat balance, enemy population, dissipation, or water simulation changes were made. The rock's repeated response remains subject to its authored Rigidbody mass/resistance and available approach space.

