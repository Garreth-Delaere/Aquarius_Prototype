# Core09A activation repair, E shove and banked gourd

Historical report. Superseded by [Core09B Revision](CORE_MECHANICS_09B_REVISION.md): independent mouse look restored; unified manual water guide, camera-only target lock, scroll depth and definitive Continuous B. Prior activation/comparison menus and generated attack curves are archived. The horizontal/adaptive camera experiment is rejected.


Implemented; awaiting human playtesting. No commit/push or subsequent development phase.

The saved Valley01 scene no longer contained TargetDirectedBending. The old menu only selected an existing component, so it silently did nothing when that component was absent. Restored the component through a scoped scene patch, preserving all other scene records and the currently saved water appearance selection.

**Aquarius → Core09A → Select target-directed bending** now adds a missing component, enables a disabled one, wires its player references, applies the banked-gourd setting to the currently loaded scene, marks it dirty for saving and prints an explicit confirmation. With no player present it reports that rather than silently succeeding. It does not rebuild terrain or replace the scene.

After Unity compiles, stop Play Mode, run that command once, save the scene and start Play Mode. RMB toggles water, LMB selects/releases a Withered, horizontal swipes guide attacks, F freezes/melts and E interacts/shoves.

E first goes through the existing narrative interaction handler. A valid spirit pickup, placement or fountain interaction consumes that press and prevents shoving. With no environmental interaction it invokes the existing shove, with unchanged timing, force and cooldown. Existing held-key protection prevents a second action from the same press. Contextual shove cards and the H/optional controls overlay use E.

PortableWaterStorage now has **Banked For Now**, enabled in Valley01. Pickup is hidden, acquisition is refused, Q and storage E inputs are ignored, HUD/gourd instructions are suppressed and tutorial skipping does not grant the gourd. Existing storage implementation and reserve are preserved. Future reactivation needs a refill-key decision because E now belongs to interaction/shove; the existing refill binding remains configurable. No new resource system is introduced.

Unity's log also showed renderer/tree null-reference errors. Their initialization guards could retain an initialized flag/native particle system after losing managed caches during script reload. Renderer and tree initialization now recover missing caches. Existing cosmetic emitters/meshes are reused or replaced cleanly rather than duplicated. These paths were checked by explicitly removing the relevant runtime caches in isolated native tests.

Validation:17 focused activation/E/banking/cache checks,78 combat/control regression checks and34 actual Play Mode checks pass. The latter cover tutorial skipping with storage unavailable, environmental destruction, contextual E fountain interaction without shoving, chapter completion and restart. These use scripted input/poses through native Unity APIs, not human keyboard/freehand testing. Manual confirmation in the user's loaded Editor is still needed.

The gourd-specific checks in the original09A suite now test the intentionally banked state rather than treating missing acquisition as a failure. The current water appearance setting is preserved rather than forcing a rendering variant during an input repair.

Checkpoint: `.checkpoints/Core09AActivationFix/before.zip`, including the current edited scene. The scene patch changes only the player component list, storage bank flag and pickup active flag, and adds one component record; all4785 other existing records remain byte-identical.

Modified runtime scripts: StreamManipulator, PlayerDefence, PortableWaterStorage, WaterGourdPickup, FirstPersonLook, MechanicCues, WaterDropletRenderer and WaterBreakableTree. Updated the09A Editor selector/regression checks, added focused/native Play Mode fixtures, updated Valley01 and documentation. No enemy tuning, water dynamics, terrain or tree-layout changes.
