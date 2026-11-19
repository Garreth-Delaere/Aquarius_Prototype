# Persistent ground water — 18 November 2026

Ground absorption has been retired. Released liquid falls, settles on the normal solid ground, stays visible, and can be picked up and reused. The player walks across these puddles on the supporting ground collider. Liquid does not create collision or support across empty space; freezing still creates solid walkable ice.

The Ground material has a simple matte grass-green base color, not a detailed grass texture or grass simulation. Terrain geometry and collision are unchanged. Faster tail catch-up, two draws per basin/pocket, stock colors, controls overlay and ice behavior remain intact.

Removed active WaterAbsorbingSurface and WaterAbsorptionValidation scripts plus the obsolete absorption guide and ground marker. The old absorption implementation and pre-change scene/material are preserved in .checkpoints/before-retiring-water-absorption-*.

Aquarius > Validate Persistent Ground Water checks persistence, ground-supported walking across puddles, reuse, freeze/melt and particle display. Isolated Unity compilation and these checks passed, as did existing basin limits/color checks. No active absorption code/scene references remain. Visual appearance in the actual course still requires Play Mode confirmation.

Playtest: drop water onto Ground, walk across it, re-grab and lift it, freeze/melt it, then confirm the restored puddle remains. Restart Play Mode after import.
