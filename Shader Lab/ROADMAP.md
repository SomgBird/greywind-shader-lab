# Development Order for Short Sessions

Start with S00 and S01 per [BOOTSTRAP.md](BOOTSTRAP.md). Then work through the lines. One ID — one independently verifiable result. For the pilot, bring S00, S01, L01–L03 to acceptance testing, and verify the full cycle "opened → made a copy → matched → Reset → reopened". Adjust the template before scaling. The time for learning tasks does not evaluate the author's effort.

| ID | Phase | Source or Criterion |
| --- | --- | --- |
| S00 | Environment | Versions fixed. Separate learning project opened. Build of an empty test scene passes. |
| S01 | Tooling | Hub, Calibration, practice jump, frame capture, A/B, and Reset work. Direct launch verified. |
| L01 | From Mesh to Pixel | [Card](Tasks/01_FirstFrame.md) |
| L02 | Coordinates and Normals | [Card](Tasks/02_Spaces.md) |
| L03 | The Tidal Zone | [Card](Tasks/03_Masks.md) |
| L04 | Why the Trail Shimmers | [Card](Tasks/04_Sampling.md) |
| L05 | Dry and Wet Slate | [Card](Tasks/05_Lighting.md) |
| L06 | Foliage, Depth and Shadows | [Card](Tasks/06_Passes.md) |
| L07 | Wind and Landing | [Card](Tasks/07_Wind.md) |
| L08 | A Full-Screen Pass | [Card](Tasks/08_Screen.md) |
| G01 | Graphics Fundamentals | Trace data from mesh to pixel, localize the error, and match the manual shader with the graph. |
| L09 | Stone, Marble and Clouds | [Card](Tasks/09_SurfaceLab.md) |
| L10 | Lighting for Product CGI | [Card](Tasks/10_ChromeRoom.md) |
| L11 | Landscape Depth in Bryce | [Card](Tasks/11_IslandSky.md) |
| L12 | The Flooded Observatory | [Card](Tasks/12_MirrorBay.md) |
| G02 | Retro CGI and Bryce | Build "Flooded observatory" and prove image stability in a 15-second flyover. |
| L13 | Vertex Jitter and UVs | [Card](Tasks/13_PS1Geometry.md) |
| L14 | Virtual Resolution and Color | [Card](Tasks/14_PS1Color.md) |
| L15 | An Early 2000s Forest | [Card](Tasks/15_PS2Grove.md) |
| G03 | PS1 and PS2 | Separate geometry, sampling, and color. Preserve jump readability across two generations of stylization. |
| L16 | Moss on a Coastal Ledge | [Card](Tasks/16_RockMoss.md) |
| L17 | Depth in a Conifer Forest | [Card](Tasks/17_ForestPath.md) |
| L18 | Sea, Stream and Waterfall | [Card](Tasks/18_FallsDivide.md) |
| L19 | Snow and an Underground Passage | [Card](Tasks/19_SnowAndCave.md) |
| G04 | Greywind Environments | Complete forest edge, water, snow, and cave with a platformer camera. |
| L20 | Forest to the Horizon | [Card](Tasks/20_RidgeView.md) |
| L21 | From 1,000 to 50,000 Trees | [Card](Tasks/21_ForestScale.md) |
| L22 | GPU Grass Culling | [Card](Tasks/22_GrassCompute.md) |
| L23 | Seams and Precision in Large Worlds | [Card](Tasks/23_SectorCrossing.md) |
| G05 | Large World Sections | Verify two viewpoints, scene size, instancing, and boundary precision. |
| L24 | Port Residents and Their Behavior | [Card](Tasks/24_PortSimulation.md) |
| L25 | The Cost of a Crowd | [Card](Tasks/25_HarbourCrowd.md) |
| G06 | NPC Crowds | Separate agent significance from rendering quality. Verify arrival at the lighthouse without a camera. |
| L26 | A Continuous Gameplay Route | [Card](Tasks/26_GreywindRoute.md) |
| G07 | Final Route | Defend one authorial style on a continuous route and verify portability. |
| R01 | Release | Clean opening in a new Work copy, package verification, Player control, report on unverified. |

## Inside a large task

If context is lacking, split Lxx into parts. Mark the last verified part in HANDOFF.md. Maintain a correct intermediate state.

1. Baseline scene, data, and fixed viewpoints. Verify reproducibility.
2. Starter code, graphs, controls, and change points. Verify importer diagnostics.
3. Learning text, hints, samples, and checks. Reproduce the expected Experiment in an isolated copy.
4. Build Player, re-entry, report. The clean branch remains unsolved.

## Priority version for Greywind

If the location is needed first, perform L16–L19 and G04 after G01, then return to L09. Place simple samples of sky, noise, and water in S01. The order of the remaining lines remains the same. For Gxx, replay one adjacent completed topic, then all scenes of the block in Player. Verify the restoration of shared parameters between them. Record Evidence/Gxx.md.

## If something blocks work

Save the first error and the minimal scenario. For Alpha capability issues, check the baseline profile and the compatible alternative path. Continue independent preparation tasks with the limitation shown. Do not mark the Baseline Experiment as completed until the claimed function is verified. For R01, repeat the acceptance testing from ACCEPTANCE.md, cross-check all 26 lines with the build, and record exceptions in the release report.
