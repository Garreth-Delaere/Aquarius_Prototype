> Superseded controls: dialogue now uses **Space** and standing ice glides while crouching brakes. See [current corrections](STAGE_A_CORRECTIONS_AND_ICE_TRACTION.md). Stage A remains unapproved.

# Narrative Onboarding 02 â€” Stage A, dialogue iteration

Status: first focused slice implemented; await human playtest approval. Narrative Onboarding 01 rescue is approved. This is not completion of all Stage A or the full Narrative 02 brief.

## Playtest and tuning
Open Assets/Scenes/Valley01.unity, press Play. Release Enter if it was held while loading. Enter acknowledges exactly one current dialogue line per press. Holding Enter never advances additional lines. Each of the five provisional lines waits indefinitely for acknowledgement. The unfinished player sentence is followed by the spirit interruption and its longer distress sound. After acknowledging the fifth line, a brief get-up restores normal movement, look and water input. No jump or water action is bound to Enter. On lost focus, dialogue requires releasing and pressing Enter again. Escape still releases the cursor.

F10 skips the opening in the Editor or development builds only; the component Development/Skip awakening context command also remains. Ordinary builds have only the continuation interface, no opening skip binding. Existing R reset skips the opening by default. Enable replayOpeningOnReset for repeated opening tests; scene restart begins at line one.

Select Player > Cavern Rescue Onboarding:
- openingFadeDuration: 1.2 seconds, fade starts after first acknowledgement and does not advance text.
- gettingUpDuration: .85 seconds after the last acknowledgement; controls remain blocked until complete.
- awakeningCameraDrop: .75m, uses the existing camera owner.
- playOpening / replayOpeningOnReset, subtitleFontSize, showSubtitles, cryVolume and clip references remain available.
- openingDuration is retained hidden only for serialized compatibility; it no longer times dialogue.

After the opening, repeat the approved jump/ledge route, G pickup, G pond placement and recovery. R while carrying or after recovery must restore the creature without refilling portable storage. Test long reading pauses, holding Enter, switching windows and resuming, and optional replay resets.

## Implementation
Modified Scripts/CavernRescueOnboarding.cs: five indexed opening beats, explicit acknowledgement method, held-key latch, continuation prompt, development-only F10 binding. Fade and get-up animations use time, dialogue does not. The rescue state machine and timed nonblocking contextual hints remain unchanged. The existing opening lock still prevents movement/jump/water during reading and get-up. No new dialogue engine, dependencies, geometry, renderers, lights, particles, sounds or physics queries.
Modified Editor/Narrative01Validation.cs to acknowledge manual beats instead of waiting for the removed automatic timer. New Editor/Narrative02DialogueValidation.cs tests this iteration. Its menu entry is Aquarius > Narrative 02 > Validate Manual Opening Dialogue, with scene-save protection.

## Scope boundary
Cavern expansion and the improved parkour sequence are the next slice of Stage A, not implemented here. Stage B relationship/fountain conversation/companion, Stage C water education/unlock and Stage D horizontal/vertical traversal remain pending. Current spawn, cave, refuge, spirit pond, outdoor valley, exit, gourd unlock and independent sandbox are unchanged. The supplied qualitative difficulty curve informs that next layout: parkour builds up, rescue offers a respite, then drawing/freezing/application rise gradually. No new fountain placement or highest-mesa claim.
Gradual LMB tail-to-tip freezing and F melting remain approved. No flash freezing, projectile shooting or ice inclination changes.

## Verification
See Builds/Narrative02DialoguePreview for fresh results. Manual API tests exercise 30/60/144Hz, twelve-second pauses on each beat, held input/load/refocus edge cases, final get-up and restoration, interruption cries, skip/reset/replay/disable. Existing full rescue validation, core movement/water checks and comparable climb safety are rerun. Native scripted route verification uses the existing driver: it tests opening locks, native disable/re-enable and five separate Enter-edge acknowledgements followed by get-up, then walks the saved route and rescues the spirit without player teleportation. These passed, including a 10.04-second native scripted sequence. These are automated fixtures, not human dialogue comprehension or freehand gameplay.
Historical Recorded Rock 15 candidate unavailable remains a documented baseline fixture limitation; comparable safety checks are the relevant separate regression test.
Performance: constant-sized dialogue state and one key read per frame; no additional rendering, audio sources, physics queries or gameplay simulation. No measured FPS improvement is claimed. No new cavern screenshots/video: geometry is unchanged in this dialogue-only slice; prior Narrative01Preview captures show that same environment.

No commit or push. Pre-iteration checkpoint is recorded in .checkpoints/narrative02-checkpoint.txt. Preserve human feedback before expanding this slice.
