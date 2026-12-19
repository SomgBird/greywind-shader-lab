# Art Task

## General Composition

Greywind Headland — an original forested headland with the sea to the west, a ravine, a snowy saddle, and a cave. The scale of the Baseline demo is approximately 440 × 340 m, with a drop of about 90 m. The course requires a short fragment with 2–4 minutes of movement. Do not reproduce the entire 15–20 minute demo. Game supports are natural; each has a connection to the ground, rock, or trunk.

Route A — bay, B — coastal shelves, C — meadow, D — waterfall, F — ascent, G — snow, H — summit. Return H–G–I–E–C, where I and E are the top and bottom of the cave. J — side path by the stream. For comparison, choose B–C with the same jump. Third-person view at about 6 m, 25° downward tilt, 60° vertical FOV. In the cave, about 3 m. Forward, backward, and bottom-up views are required.

## Greywind Palette

| Location | Baseline sRGB samples | Verification |
|---|---|---|
| Forest | #293625 #67734A #574737 #87765E | Path is lighter than thickets, moss is distinct from ground |
| Rocks | #54595A #808789 #384547 | Wet face is darker, upper shelf does not merge with the wall |
| Sea | #526C80 #354F62 #B6C1C0 | No hard seam between sky and water |
| Snow | #CCD5D6 #7B95A1 | Rock structure is visible |
| Cave | #242A29 #444B47 #787A6D #BA9B6A | Warm accent does not overpower the exit light |

## Four Profiles

- CGI. Take repeating geometric motifs from Bryce, varying air layer heights, and a reflected horizon. From object graphics — readable highlight shapes, chrome, and marble. Compare view with and without haze, then matte and mirror objects. Verify parallax.
- PS1. Toggle grid, affinity, filters, color depth, and dithering separately. 320 × 180 mode and 5 bits per channel — 16:9 Experiment. Artistic stylization allows limiting the effect on edges.
- PS2. Perspective UVs, stable geometry, soft textures, vertex color, and baked lighting. Evaluate the splash layer and local glow during movement.
- Greywind. Based on the natural environment of Dungeon Siege. From Great Northern Forest take clearings, from Iliarth Divide — a recognizable fork, from Mount Utrae North Slope — an open mountain slope. Preserve texture, low gloss of natural materials, large forms, and visible supports. Do not include camera jitter and sharp blur.

Variants change the visuals while preserving physics and path markers. The interface does not participate in retro filters. Materials are ported to the demo only after separate verification. Landmarks T16–T19 of the Baseline plan — surfaces, set of rocks and plants, light with water, connected B–C trial, and part of F.
