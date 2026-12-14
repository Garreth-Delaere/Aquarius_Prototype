# Combat 04 Task 04D — Nightfall, fainting and respawn

Implemented 2026-12-13 following the user's “Commence” authorization after the recorded-only brief. Awaiting human playtest approval. No Spirit Fountain, terrain expansion, ranged enemies, commit or push.

## Behaviour

The existing lake remains a daylight sanctuary. After leaving its existing departure margin for 0.3 seconds, nightfall responds to both elapsed time and displacement from the shore: 18 metres horizontally or 5 metres of ascent can accelerate darkness. Progress is monotonic and rate-limited to 0.4 per second to avoid an abrupt lighting cut. Camera, movement, construction and terrain are not restricted. The original ground emergence, grace period, perimeter arrivals and population limits remain intact.

The spirit gives the two requested warnings sequentially, without blocking movement:

> Oh no... I was afraid this was going to happen...
>
> It's getting dark. The Withers will come out again.

The second warning appears before emergence. Existing water knockback/freezing advice follows when the subtitle slot is free. These remarks cannot overwrite one another or be replaced mid-line by incidental companion remarks; the separate traversal hint does not overlap them. Retry attempts retain the previously approved abbreviated introduction.

Fatal damage now starts an unscaled 2.45-second transition: 1.1-second slow-motion/audio/black fade, 0.15-second blackout, then 1.2-second awakening/fade-in. At full black the player is moved to the existing cavern-top retry point **(7, 21.31, -37.90), facing +Z**. The original awakening camera-drop amount and smooth rise are reused through the existing camera owner, alongside the existing revival sound. The overlay contains no defeat text.

Movement, looking, water interactions, H, further damage and tutorial skipping are blocked during fainting. Native R/void/fall reset cannot restart onboarding mid-transition. Held water is released; guided construction and storage input stop. Health is restored at relocation; player control returns only after awakening. The spirit returns beside the player and the existing peaceful lake retry re-arms. Acquired powers, gourd and its spent reserve, completed objectives and learned controls are retained. The fainting transition does not refill or duplicate water.

Time scale and AudioListener gain are restored to their captured pre-faint values, including non-default values. A previous hit-stop relinquishes time ownership first. Repeated triggers, explicit cancellation, scene/component teardown and reset restore the owned presentation state. Long frames still keep relocation black for its presentation frame.

## Inspector settings

In **Valley01**, select **Combat02 - Withered survival and arrivals > Withered Encounter**:

| Setting | Initial value / purpose |
| --- | --- |
| Lake Departure Delay | 0.3 seconds outside the existing lake margin |
| Progression Distance For Night | 18 metres from departure, planar displacement |
| Progression Height For Night | 5 metres positive elevation gain |
| Maximum Dusk Progress Per Second | 0.4; minimum full transition around 2.5 seconds |
| Dusk Duration / Retry Dusk Duration | Existing 12 / 2 seconds; both respect the rate cap |
| First Warning Duration / Second Warning Duration | 2 / 2.6 seconds |
| Warning Preview Before Emergence | 0.35 seconds minimum after the second warning starts |
| Combat Advice Duration | 4 seconds |

Select **Player > Combat Survival**:

| Setting | Initial value |
| --- | ---: |
| Faint Fade Out Duration | 1.1 seconds |
| Blackout Hold Duration | 0.15 seconds |
| Awakening Duration | 1.2 seconds, matching the original get-up duration |
| Faint Time Scale | 0.15 × the captured time scale |
| Faint Audio Level | 0.06 × the captured listener gain |

Camera drop remains **Player > Cavern Rescue Onboarding > Awakening Camera Drop** (0.75 metres). Revival Point remains the existing safe retry Transform. Tune serialized scene values, not just script defaults.

## Validation

[Focused results](../../Builds/Combat04Task04D/validation.txt) cover peaceful lake arrival, sanctuary, monotonic/rate-capped nightfall, warning/advice ordering, locked fainting, immunity, exact relocation, awakening, restored globals/control and retained resources/progression. Simulated 30/60/144Hz transitions and five repeated retries pass; interruption, hit-stop, reset, tutorial skip and long-frame recovery checks pass. Complete Task04C/04B/04A and prior regression checks pass, including the existing arranged freeform traversal check.

[Scripted pacing](../../Builds/Combat04Task04D/pacing.txt): 0.75m/s departure reached emergence after about 12.3 seconds; 7.5m/s after 2.8 seconds and 21 metres, before halfway along the measured 46.94-metre flat shore-to-fountain separation. A vertical 2.5m/s route also accelerated darkness. These are arranged trajectories, not a guarantee for every creative route; adjust thresholds when the valley grows.

[Actual Unity Play Mode smoke](../../Builds/Combat04Task04D/playmode-smoke.txt) and [frame trace](../../Builds/Combat04Task04D/playmode-trace.csv) verify two real-frame faint/awake cycles, retained spent reserve/progression, restored non-default time/audio, and stable physical support on the retry platform. Skip and fatal damage were invoked programmatically; this is not physical keyboard testing or freehand human gameplay. The archived StageCUICapture callback only logged mode changes; it was not a failing test.

No new runtime meshes, materials, lights, particles, collision queries or audio voices were introduced. Runtime work is scalar timers/state checks, existing atmosphere interpolation, one camera offset and one fullscreen GUI fade during fainting. No standalone FPS benchmark was performed. [Preservation audit](../../Builds/Combat04Task04D/preservation-audit.json): only encounter/survival tuning records changed in Valley01; all other 2,795 scene records, original combat materials/meshes and PillarCourse are unchanged from the pre-task checkpoint.

Modified runtime scripts: CombatSurvival, WitheredEncounter, CavernRescueOnboarding, FirstPersonMotor, FirstPersonLook, FirstPersonHeadBob, WaterGameFeel, WaterbendingTraversal and MechanicCues. Supporting edits gate inputs/presentation during fainting and prevent subtitle overlap; they do not retune water, ice, movement or enemies. Three editor authoring/validation utilities and this report/README/queue were added or updated. Rollback checkpoint: `.checkpoints/Combat04Task04D/before.zip`.

## Human test / limitations

Reopen **Valley01** outside Play after compilation. Try a slow walk and a fast guided-ice departure from the lake; confirm a peaceful landing, coherent darkening, audible/readable warnings and early emergence. Enter combat, lose all health, and repeat several times. Confirm the short black transition, awakening on the cavern roof, restored sound/control, unchanged gourd quantity and immediate ability to retry without cavern onboarding. Check freeform water/ice, shove, dodge and the full tutorial skip.

Perceived pacing, sound balance, camera comfort and extreme route usability still require human approval. Audio is faded globally then restored; no low-pass/mixer dependency was added. Existing pooled synthesized revival audio is reused rather than introducing a new recording. No further phase begins before approval.
