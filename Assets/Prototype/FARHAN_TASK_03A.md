# Farhan Task 03A — Target Retention & Continuous Weak Attacks

## Status

Implemented as a localized pass; awaiting human playtest approval. Task 01 and Task 02 remain preserved.

## Changes

- Added a short, configurable target-release grace (`targetReleaseGrace = 0.16 s`) so minor reticle deviations do not immediately drop a valid soft latch. Deliberate loss of range/visibility still releases after the brief grace and does not rotate the camera.
- Added a weak rest-state strike start (`restAttackSpeed = 3.2 m/s`, `restAttackAcceleration = 12 m/s²`). Holding RMB on a valid Withered can now build genuine physical motion from rest instead of leaving the water parked near the player.
- After a physical contact, the latch may re-arm only after the controlled water has genuinely separated from the target (or after meaningful manual work). Stationary overlap remains unable to create repeated damage.
- Existing WaterCursorMotion remains the ordinary movement authority. No global momentum reservoir, teleport, damage rebalance, or freeze/melt change was introduced.

## Validation focus

The next Unity playtest should check small aim deviations, deliberate look-away release, stationary weak strikes, separation followed by a second strike, and return to cursor guidance. Task 01 integrity/wall safeguards and Task 02 LMB freezing/melting remain unchanged by design.

## Limitations

This is intentionally weak attack plumbing, not the full 03B momentum balance or 03C energetic combat flow. Physical impact effectiveness remains governed by the existing WaterImpactTuning and Withered rearm rules.

