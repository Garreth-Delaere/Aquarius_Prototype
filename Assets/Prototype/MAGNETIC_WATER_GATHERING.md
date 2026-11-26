# Magnetic water gathering

While any water mass is held, nearby loose droplets can join it and flow toward the existing sculpting guide. This works after re-grabbing dropped water and while drawing from a supply. It consumes existing liquid only: it does not drain nearby source surfaces automatically, create new water or affect frozen structures.

WaterStream Inspector settings:
- Magnetic Gathering: enabled by default; disable to stop automatic recruitment.
- Magnet Radius: 3 m around sampled positions of the actual held water and its guide head.
- Magnet Scan Interval: 0.1 seconds by default (ten scans/second).

Gathered droplets keep their current position and velocity when recruited, wake from grounded sleep, take the held mass shape ID and use the existing spring/drag/collision behavior. They are not teleported. Release stops the gathering forces; water falls and remains reusable. Initial pickup and gathering both check terrain visibility, ignoring the player and triggers. A blocked nearest anchor conservatively leaves water loose until an unobstructed approach is available.

Cost is bounded by sampling at most eight held-droplet anchors plus the guide head, using distance tests to reject distant liquid, and checking at most 64 nearby candidates per scan for visibility. A rotating cursor prevents blocked early candidates from starving later puddles. Dense piles can take multiple scans to collect. New recruits cannot extend a scan's reach until a later scan. Selected indices are sorted to preserve existing sculpting order and backward-removal freeze semantics.

Initial Pickup Radius remains 1.8 m; the magnetic radius broadens gathering while holding. Water beyond the magnetic neighborhood remains independent, so a widely scattered stream may need guiding nearer to the remaining pieces. Head/tail catch-up and existing Inspector response values still control how the gathered water moves.

Playtest: release a stretched stream, re-grab one part, and guide it near the remaining puddles. Nearby droplets should rise and merge smoothly. Repeat beside a wall: water on the other side should remain loose. Freeze the combined mass, walk on it, melt it and pick it up again. Compare Magnetic Gathering on/off. Tune Magnet Radius first if collecting feels too weak or too indiscriminate.

Verification: isolated Unity 6000.3.26f1 compilation, focused gathering checks and existing basin limit/color/scaled-picking checks passed. Actual feel and frame-time impact still require normal Editor playtesting. No automatic ice melting was added.

PASS: nearby grounded droplets recruited without teleport or new water, smooth convergence, release and settling, initial/magnetic wall blocking, removal of obstruction, distant-water isolation, collected freeze/melt counts and indices, gathering toggle.
