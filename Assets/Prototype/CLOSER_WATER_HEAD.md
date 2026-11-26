> Status: banked after playtest feedback that the closer head feel was wrong. Head Responsiveness is zero in both the saved scene and script default, restoring the previous response. Keep the implementation available for later revision; the notes below describe the rejected experiment.

# Closer water-head tracking

WaterStream / Head Responsiveness defaults to 18 and is explicitly saved on the PillarCourse water component. Increase toward 24 for tighter guidance; reduce for softer following. Zero restores the previous head feel. Tune the scene Inspector outside Play Mode and save for persistence.

The leading 35% receives a smoothly weighted damped spring toward the raw camera guidance target, correcting the positional lag of the existing smoothed guide. Its velocity feed-forward reuses the existing guide velocity. Existing head offsets/waves remain. The remaining trailing 65% keeps its prior acceleration, drag, guide path, catch-up/gathering speeds and velocity cap. Collision sweeps remain the final motion step, so the head does not teleport or bypass obstacles.

This adds only vector arithmetic to already-held leading droplets, not a new mesh, physics query or update loop. Lightweight particle rendering remains the default. Magnetic gathering, basin returns and source supplies are unchanged.

The dedicated Aquarius / Validate Closer Water Head compares old/new response at fast and gentle speeds, checks the trailing trajectories, bounded motion, exact freeze snapshots, release gravity and wall collision. Existing basin-return, magnetic and source/color/selection checks passed alongside it. Older WaterFeelValidation fastFollowBoost fixtures explicitly set Head Responsiveness to zero to isolate that older tuning; the dedicated head test covers the new behavior.

PASS: fast mean head error=0,666 -> 0,042 m; gentle error=0,371 -> 0,100 m; tail deviation=0,000000 m; bounded head motion, exact freeze snapshots, gravity after release and wall collision preserved.

These numbers are from isolated scripted trajectories with wobble disabled, not a claim that every in-game swipe stays four centimetres from the crosshair. Mouse motion, obstacles and frame rate still affect the feel. Restart Play Mode, try slow guidance and fast swipes, then compare Head Responsiveness 0 versus 18 while watching the tail.
