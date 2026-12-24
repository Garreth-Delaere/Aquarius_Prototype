# Farhan Task 03B — Combat Balance & Physical Momentum

## Status

Implemented as a focused balance pass; awaiting human playtest approval. Task 03C is not started.

## Revised tuning

- Rest-state directed speed: **3.2 → 2.3 m/s**.
- Rest-state directed acceleration: **12 → 6.5 m/s²**.
- Low-intensity liquid damage multiplier: **0.35** below the first quarter of the minimum-to-solid impact band.

Energetic strikes retain the existing speed, momentum, knockback, launch, and damage scaling. No input-method penalty or separate combat system was added.

## Intended result

Holding RMB on a Withered still produces a responsive, physically moving weak attack, but its low speed now yields reduced damage and displacement. Broad sweeps, rotational gestures, and deliberate acceleration remain substantially more effective because they reach the existing solid/powerful impact bands.

## Validation focus

Compare one standard Withered using passive latch, repeated depth scrolling, and deliberate energetic gestures. Record damage, knockback, defeat time, and retaliation opportunities. Also verify target retention, separation-based rearm, LMB freezing/melting, water integrity, and wall-contact fixes.

## Limitations

This pass does not implement 03C's combat-flow redesign or retune the full enemy population. Human feel and scroll-only dominance require playtesting in the actual Valley01 encounter.

