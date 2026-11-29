# Portable Water Storage 01 and Camera Refinements

Unity 6000.3.26f1 / existing URP and Input System. Landmark Objectives 01 is human approved. This iteration awaits human playtesting. No commit/push.

## Where to play and controls

Installed in **Valley01** and **PillarCourse**. The gourd is carried from the start with **160 stored units**, equal to the existing full environmental draw. It becomes usable after the existing tutorial exit; no collectible, crafting or narrative requirement. The tutorial remains completable using its environmental puddle. For immediate spawn/airborne testing, turn off **Player > Portable Water Storage > Gate With Tutorial**.

- **Hold Q:** draw stored water and guide it using the existing mouse/movement/scroll controls. Continue holding Q after the reserve empties to guide that water, or use RMB. Releasing both releases the water normally.
- **Hold E while holding water:** return controlled water to the gourd. E alone can keep the existing selection held while returning it; RMB can also stay held. A full reserve leaves excess held water untouched.
- **Hold E without held water:** aim at an existing visible water source within the normal 6 m reach to refill. This does not create a separate liquid body or start an environmental draw.
- **F:** freeze the held mass, or melt aimed ice when no mass is held. Keep Q or RMB held while freezing liquid. F has priority over storage transfers and firing on that frame.
- **LMB while guiding:** existing 40-unit water projectile; mouse scroll and movement sculpting are unchanged. E takes priority over Q/drawing/shooting; normal source pickup remains RMB.

New Q/E bindings are configurable **Input System Key** fields on Portable Water Storage; existing input actions/bindings are untouched. The gourd is a reserve, not an inventory slot. There is no gourd model/attachment or intermediate animation.

## Inspector settings

Select **Player > Portable Water Storage**:

| Setting | Default | Meaning |
| --- | --- | --- |
| Maximum Capacity | 160 units | Approximately one standard full draw |
| Starting Quantity | 160 units | Scene-start amount, clamped to capacity |
| Initial Draw Quantity | 24 units | Immediate first-input burst; still deducted |
| Drawing Rate | 320 units/s | Following continuous draw, full initial reserve in about 0.43 s |
| Refilling Rate | 160 units/s | Empty to full in about 1 s of source contact |
| Returning Rate | 320 units/s | Controlled-water recovery rate |
| Drawing Distance | 2.5 m | Initial ordinary manipulation depth, subject to existing depth limits |
| Draw / Refill Key | Q / E | Inspect existing bindings before changing |
| Gate With Tutorial | On | Unlock after the existing water-required tutorial exit |
| Allow Returning Controlled Water | On | Disable to compare refill-only storage |
| Show Indicator / Indicator Font Size | On / 18 | Small bottom-left gourd bar and state/key labels |

Changing Starting Quantity applies at scene start, not as a live refill command. Reducing capacity in Play Mode clamps current storage; it does not spill water into the world. Rates use fractional credit but transfer only integer water units. Catch-up is bounded after a long frame/pause.

The initial new liquid mass appears at the existing manipulation target. Drawing into blocked geometry is rejected without spending water; aim into clear space. Additions to an already-held selection join its tail, preserving the current guide, target and existing particle positions. They then follow the same fluid forces. More held units naturally cost more simulation/render work.

## Refill, return and exact accounting

Storage uses the existing unit convention: one droplet = one unit; default projectile cost = 40. Maximum active liquid still uses WaterStream.dropletBudget (normally 4096), independent of the 160-unit reserve.

- Drawing accepts only available liquid-budget slots and deducts exactly the number added.
- Returning removes exactly the stored number from the held selection. It stops pending environmental emission before consuming so a fully returned mass does not emit again afterward. Partial returns leave remaining controlled water intact.
- Source refilling respects existing visibility/reach and source allowances. Endless sources refill normally. If finite-source limits are re-enabled, one authorized source draw supplies at most WaterStream.dropletsPerDraw units (160); partially used authorizations are not refunded on release/target change.
- Freezing moves selected units into an independent structure. Manual melting restores only the physically recoverable remainder. Pick loose/melted water up with RMB, then E can store it.
- Released/expired liquid, projectile consumption/expiration, natural ice melting and cosmetic basin returns do not automatically refill the reserve.
- Simultaneous controls are deterministic: F first; then E; then Q and ordinary manipulation/firing. Transactions cannot make storage negative or exceed capacity.

Example: 160 drawn -> one 40-unit projectile + 120 frozen units. Halfway through the existing cross-section melt, 30 units remain recoverable from that ice. Returning them stores 30; the melted-away 90 do not reappear.

## Reset policy

**R and below-world recovery preserve the remaining reserve**, cancel an active portable transfer and re-lock the tutorial gate at spawn. This matters because the existing player-reset policy preserves liquid/ice constructions: refilling the reserve on every R would create free water. Existing reset behavior for water, projectiles, objectives and sources is otherwise retained. No automatic death/fall damage.

**Scene restart/reload** restores Starting Quantity and a fresh world. **Backspace** retains its existing world-water/source reset behavior and does not refund spent portable water. Toggling the storage component does not refill it. Returning to the cave during the same run does not re-lock an already-unlocked gourd; player reset does.

## Camera changes

In Valley01, **Player > Player Fall Presentation**:

| Parameter | Previous | Updated |
| --- | --- | --- |
| Shake Start Speed | 7.5 m/s | 3.5 m/s |
| Shake Full Speed | 22 m/s | 14 m/s |
| Shake Amplitude | 0.12 m | 0.20 m |
| Shake Frequency | 8.5 | 9.5 |
| Keep Ordinary Jumps Calm | n/a | On |

The existing motor uses 18 m/s² gravity, so a normal 1 m jump can exceed the new velocity threshold. Presentation now recognizes the motor's existing jump counter and takeoff height: standard jumps stay calm, while a jump that falls below its takeoff height can transition into falling shake. This adds no collision query or movement rule. Small non-jump falls may receive gentle earlier shake; meaningful falls ramp strongly with velocity. Landing impact, speed lines, aim rotation, 0.18 m shared camera offset cap and 0.25 held-water attenuation remain unchanged. Falling health/death remain disabled.

**Player > First Person Head Bob**: Vertical Amplitude **0.085 -> 0.070 m**; existing Lateral Amplitude **0.035 -> 0.040 m**. Horizontal sway already existed; this refines its balance, rather than adding a new camera system. Existing coordinated phase, walking/sprint frequencies, sprint multiplier, bending reduction and Enable Head Bob toggle are retained. The original sandbox does not have the Valley's newer camera-presentation components; those are not added solely for storage testing.

## Implementation files

- **PortableWaterStorage.cs:** one component per player; reserve, transfer rates, source refill authorization, tutorial/reset gate, input key configuration and small fill-bar/state HUD.
- **WaterStream.cs:** narrowly scoped counted insertion into the existing held selection and stopping pending source emission. Existing liquid, freezing, melting, projectile and expiration systems remain in charge of world water.
- **StreamManipulator.cs:** Q/E sampled through the existing input sequence, clear-space check for a new mass, shared guidance/fire/depth path and deterministic action priority. Existing public calls retain optional defaults for regression compatibility.
- **WaterSource.cs:** explicit direct-storage authorization using the existing finite/endless stock policy.
- **EnvironmentalOnboarding.cs:** exposes its existing progression reset version, so a fast drop after the exit still unlocks the gourd while a stale completion flag after R does not. Tutorial behavior itself is unchanged.
- **PlayerFallPresentation.cs:** ordinary-jump recognition for the earlier shake threshold. No health, aim or movement changes.
- **Valley01.unity / PillarCourse.unity:** one storage component/reference each; selected existing Valley camera fields. No level, source, objective or ice parameter changes.
- **PortableWater01Builder.cs / PortableWater01Validation.cs:** explicit editor migration and tests. Falling02Validation permits gentle short-drop shake while still requiring calm ordinary jumps; Landmark01Validation accepts the refined camera range. Documentation and current backlog updated.

No new runtime mesh, shader, texture, material, sound, prefab, inventory framework or dependency. State text/fill bar provide feedback in this iteration; no new gourd audio is added.

## Human scenarios

1. Finish the existing tutorial, then use Q away from water. Compare drawing while walking, sprinting and jumping; scroll, sculpt, shoot, release/reclaim and freeze as before.
2. During a fall, hold Q and manually press F. Look downward if attempting an underfoot foothold; the existing freeze-clearance rules still apply. This is manual improvisation, not an automatic rescue. A first burst allows a quick attempt without waiting for the full reserve.
3. Combine environmental and portable water on Broken Mesa. Confirm the existing collectible and reset behavior still work.
4. Exhaust the gourd, then aim at a source and hold E. Check empty/partial/full states and repeat while moving within reach.
5. Pick released or manually melted water up with RMB and hold E to recover it. A full gourd should leave excess water in the selection.
6. Press R with water/ice left in the world: reserve must not recharge. Reload the scene to restore the configured start. Compare camera effects and their independent toggles.

Menu **Aquarius > Portable Water 01 > Validate Storage And Accounting**; reports in ignored **Builds/PortableWater01Preview**. Automated tests use actual input-handler/motor/fluid APIs but do not replace human evaluation of keys, reaction time, camera comfort, readable HUD, freehand shapes or target-machine FPS.

Ice deck inclination correction remains banked; sidewall taper is not that correction. No narrative quest, additional landmark challenge, progressive freezing, automatic emergency platform, combat or environmental polish. Stop for human playtest approval before the next development phase.


## Delivered validation and performance findings

Automated Unity checks passed for both saved scenes at **30/60/144 Hz**: starting reserve and tutorial gate/relock (including a fast exit/drop), full/partial draw and return, empty guiding, movement/sprint/jump drawing, actual falling and manual underfoot freezing, source refill/capacity, finite-source authorization, active-water budget, adding to an existing held guide, blocked/occluded spawn, rapid mixed inputs, shooting/freezing priority, remaining-ice recovery, natural expiration, player-only reset conservation and full scene reload. Thirteen relevant movement/climb/tutorial/water/projectile/ice/landmark/falling regression reports are copied into Builds/PortableWater01Preview.

Targeted camera checks passed at all three rates: normal and buffered jumps remain unshaken, while a jump off a ledge resumes shake after descending below takeoff (peak normalized strengths approximately 0.79/0.83/0.83). Existing landing intensity, aiming rotation, camera bounds, held-water attenuation and disabled health/death checks passed.

Native Play Mode checks also passed: stored units enter ordinary controlled droplets, freezing preserves stored+frozen total, player reset retains reserve alongside surviving ice, and scene reload restores initial reserve with a fresh world/tutorial gate. These are scripted API/motor tests, not captured human Q/E input or proof of reliable freehand rescue. A headless screenshot request did not produce a usable Game-view HUD image; HUD layout/readability remains explicitly for human validation.

Performance: the reserve has constant-size bookkeeping and produces no idle world particles. Transfers reuse the existing droplet lists/renderer and cost work proportional to transferred units. New-mass drawing checks target clearance and visibility; source refilling reuses existing aimed-source queries. There is no new fluid solver, runtime mesh/collider, material, decorative object, audio loop or per-frame collider cooking. Adding reserve to an already-full held environmental mass can increase held particle count (e.g. 160 -> 320), and therefore existing water simulation/rendering cost; the original active-liquid budget and ice cooking budget still apply. No controlled whole-frame FPS benchmark was performed for this iteration. Same-machine live FPS, especially with accumulated ice, remains a human check; this does not fix the existing cost of many ice structures.

Preservation checks confirmed only intended player fields/components changed in the saved scenes. The sandbox's previously inherited settings were kept in their original serialized form; both exact installed scenes were reloaded and revalidated. No commit/push.
