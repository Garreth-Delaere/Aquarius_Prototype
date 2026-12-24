# Farhan Task 03B.2 — Earned Momentum

## Status

Implemented as a focused correction; awaiting human playtest approval.

## Findings and correction

The artificial-feeling power came from two places in the approved directed handoff:

1. `DirectedWaterMovement` converted consumed offensive intensity directly into a target-speed term (`maximumMovementSpeed * 2.25 * power`) and a power-scaled acceleration term. Target acquisition therefore increased attack speed beyond the water's carried physical velocity.
2. `WaterMomentum` credited the full measured body momentum whenever guide-work was recent, without scaling the credit to the magnitude of the deliberate gesture that created it. Small corrections and depth-following could therefore produce disproportionately large stored intensity.

The directed handoff now redirects the existing carried velocity; it no longer grants target-speed or acceleration from stored intensity. `WaterMomentum` still samples actual droplets, but earned credit is bounded by deliberate guide speed (`1.5–8 m/s` ramp). Passive target acquisition and locomotion cannot create full-power credit. Existing weak rest attacks remain available through the 03A/03B tuning.

## Validation focus

Compare passive latch, small mouse movement, repeated scrolling, broad sweeps, rotational swings, and repeated attacks without new manual work. Record actual water velocity, damage, knockback, and defeat time against a 150-HP standard Withered.

## Queued follow-ups

03C remains pending for combat flow and momentum continuity. 04A is queued to author additional standard actors beyond the current pool. 04B is queued for bounded enemy physicality/ragdoll and recovery; neither was started here.

