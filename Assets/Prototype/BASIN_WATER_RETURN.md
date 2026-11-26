# Cosmetic basin water return

Released droplets that settle on a water-source surface shrink and sink visually, then leave the liquid simulation. This looks like returning water to the basin but does not replenish a limited source or alter infinite supplies. The same behavior applies to the infinite grass-source puddles. Ordinary ground puddles remain persistent.

WaterSource > Accept Returned Water toggles cleanup for an individual source. WaterStream > Basin Return Duration sets the effect time (default 0.35 seconds). Detection uses the source's actual scaled/moved visible footprint and a small height tolerance; water must be grounded, loose and near the source surface. Sources are cached when WaterStream.Initialize runs, appropriate for the current static scene. If adding source objects dynamically during Play Mode, reinitialize the stream to refresh that cache.

Held water is protected. Initial pickup or magnetic recruitment cancels any in-progress return, so water can be rescued before it vanishes. Frozen water is unaffected. Expired droplets are compacted in one pass with held selection indices remapped, preserving a different held mass's sculpting and freeze/melt behavior. Removed water frees active liquid capacity. Basin stock is never credited.

The renderer shrinks droplets and offsets them slightly downward without new shaders, transparency changes or extra physics casts. Detection is sampled ten times per second; effect progression follows the existing simulation steps. This is cosmetic cleanup, not fluid transfer or a volume simulation. Your pickup/magnet tuning and saved scene transforms were preserved.

Playtest: leave loose water in a basin and wait a moment; it should sink away. Hold water over the same basin and confirm it survives. Rescue a shrinking droplet, or let magnetic gathering reclaim it. Leave water on ordinary grass away from a source and confirm it remains. Repeat while holding another mass, then freeze/melt that mass. Confirm supplies stay blue/infinite as configured.

Isolated Unity 6000.3.26f1 compilation and return, magnetic-gathering, and source/color/scaled-selection checks all passed. Normal scene visual playtesting still needs confirmation. No automatic ice melting was implemented.

PASS: resting basin water shrinks/sinks and disappears, rescue/held protection, no stock refill, ordinary ground persistence, held index remapping during return, subsequent freeze/melt, per-source return toggle.
