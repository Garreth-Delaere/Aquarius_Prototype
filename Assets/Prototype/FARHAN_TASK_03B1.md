# Farhan Task 03B.1 — Locomotion Independence & Combat Difficulty

## Status

Implemented as a reversible balance pass; awaiting human playtest approval.

## Changes

- `WaterMomentum.RecordGuide` now subtracts the motor's measured horizontal capsule translation from guide work. Walking, sprinting, and jumping continue to move the water naturally, but no longer qualify that translation as deliberate offensive work. Existing deliberate mouse/depth manipulation remains eligible, and previously generated credit is preserved.
- Withered health now uses a configurable `healthMultiplier` defaulting to **1.5**, preserving existing damage and impact values while raising the effective standard health from 100 to 150.
- Valley01's encounter active cap is raised from **16 to 24** as the early Task 04 population component. Existing authored pool and regional budgets remain the limiting factor until a later encounter-authoring pass expands slots.

## Validation focus

Compare walking/sprinting while holding water, deliberate stationary gestures, and deliberate gestures while moving. Verify health survives approximately 50% more damage and that existing encounter staging remains quiet in sanctuary/traversal sections.

## Limitation

The saved Valley01 pool currently contains 16 authored actor objects; the cap is prepared at 24, but actual simultaneous population cannot exceed authored slots until the future encounter population pass expands the pool. No new variants or behaviours were introduced.

