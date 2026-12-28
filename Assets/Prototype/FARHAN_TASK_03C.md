# Farhan Task 03C — Deliberate Momentum-Based Combat

## Status

Implemented as a focused input/attack pass; awaiting human playtest approval.

## Changes

- Soft spherical target latching and orange feedback remain available as aiming assistance, but target acquisition no longer starts an attack.
- **LMB** now requests a directed attack only when a valid Withered is latched and earned offensive intensity is available. The water's existing carried velocity is redirected; the click does not add velocity.
- Automatic weak attack repetition and rest-state attack acceleration were removed from the directed path. Stationary water cannot initiate a meaningful directed strike.
- **F** is restored for progressive freezing and contextual melting. Unsuccessful LMB presses leave ordinary bending and accumulated momentum intact.
- Existing follow-through, collision-based damage/knockback, target retention, WaterCursorMotion, dissipation, water integrity, and 150-HP enemies are preserved.

## Validation focus

Compare stationary clicks, low-momentum attacks, energetic attacks, consecutive LMB strikes against different Withered, and natural dissipation after combat. Confirm F freezing/melting and no attack from merely looking at a target.

