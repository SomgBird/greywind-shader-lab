# Greywind Shader Lab · Course outline

This standalone Unity 7.0 Alpha project uses URP. Allow 96 hours for 25 labs and one final project with prepared scenes. You will learn to design game materials independently, understand what the GPU does and measure the cost of an effect in a build. You need C# experience and a basic understanding of Unity and vectors. The experiments introduce the rest. Lesson titles link to learner worksheets. The last column links to authoring tasks.

| ID | Lesson | Hours | Tools | Suggested preparation | Agent task |
| --- | --- | --- | --- | --- | --- |
| 01 | [From Mesh to Pixel](Lessons/01_FirstFrame.md) | 2 h | HLSL + Graph | 00 | [L01](Tasks/01_FirstFrame.md) |
| 02 | [Coordinates and Normals](Lessons/02_Spaces.md) | 2.5 h | HLSL + Graph | 01 | [L02](Tasks/02_Spaces.md) |
| 03 | [The Tidal Zone](Lessons/03_Masks.md) | 2 h | Hybrid | 01 02 | [L03](Tasks/03_Masks.md) |
| 04 | [Why the Trail Shimmers](Lessons/04_Sampling.md) | 2.5 h | HLSL + Graph | 02 03 | [L04](Tasks/04_Sampling.md) |
| 05 | [Dry and Wet Slate](Lessons/05_Lighting.md) | 3 h | HLSL + Graph | 02 03 04 | [L05](Tasks/05_Lighting.md) |
| 06 | [Foliage, Depth and Shadows](Lessons/06_Passes.md) | 3 h | ShaderLab + Graph | 04 05 | [L06](Tasks/06_Passes.md) |
| 07 | [Wind and Landing](Lessons/07_Wind.md) | 2 h | HLSL + Graph + C# | 02 03 06 | [L07](Tasks/07_Wind.md) |
| 08 | [A Full-Screen Pass](Lessons/08_Screen.md) | 3 h | Graph + HLSL + C# | 02 04 06 | [L08](Tasks/08_Screen.md) |
| 09 | [Stone, Marble and Clouds](Lessons/09_SurfaceLab.md) | 3 h | HLSL + Graph | 03 04 | [L09](Tasks/09_SurfaceLab.md) |
| 10 | [Lighting for Product CGI](Lessons/10_ChromeRoom.md) | 3.5 h | Hybrid | 05 06 09 | [L10](Tasks/10_ChromeRoom.md) |
| 11 | [Landscape Depth in Bryce](Lessons/11_IslandSky.md) | 3.5 h | Hybrid | 05 08 09 | [L11](Tasks/11_IslandSky.md) |
| 12 | [The Flooded Observatory](Lessons/12_MirrorBay.md) | 4 h | Graph + HLSL + C# | 08 10 11 | [L12](Tasks/12_MirrorBay.md) |
| 13 | [Vertex Jitter and UVs](Lessons/13_PS1Geometry.md) | 3 h | HLSL + Graph | 02 04 06 | [L13](Tasks/13_PS1Geometry.md) |
| 14 | [Virtual Resolution and Color](Lessons/14_PS1Color.md) | 3 h | Graph + HLSL | 04 08 13 | [L14](Tasks/14_PS1Color.md) |
| 15 | [An Early 2000s Forest](Lessons/15_PS2Grove.md) | 3 h | Graph + HLSL | 05 06 08 14 | [L15](Tasks/15_PS2Grove.md) |
| 16 | [Moss on a Coastal Ledge](Lessons/16_RockMoss.md) | 3 h | Graph + HLSL | 02 03 04 05 | [L16](Tasks/16_RockMoss.md) |
| 17 | [Depth in a Conifer Forest](Lessons/17_ForestPath.md) | 4 h | Graph + HLSL | 06 07 16 | [L17](Tasks/17_ForestPath.md) |
| 18 | [Sea, Stream and Waterfall](Lessons/18_FallsDivide.md) | 5 h | Graph + HLSL | 04 06 08 16 | [L18](Tasks/18_FallsDivide.md) |
| 19 | [Snow and an Underground Passage](Lessons/19_SnowAndCave.md) | 4 h | Graph + C# | 05 08 16 17 | [L19](Tasks/19_SnowAndCave.md) |
| 20 | [Forest to the Horizon](Lessons/20_RidgeView.md) | 3 h | Graph + C# | 04 08 17 19 | [L20](Tasks/20_RidgeView.md) |
| 21 | [From 1,000 to 50,000 Trees](Lessons/21_ForestScale.md) | 4 h | C# + HLSL | 07 17 20 | [L21](Tasks/21_ForestScale.md) |
| 22 | [GPU Grass Culling](Lessons/22_GrassCompute.md) | 5 h | Compute HLSL + C# | 02 07 20 21 | [L22](Tasks/22_GrassCompute.md) |
| 23 | [Seams and Precision in Large Worlds](Lessons/23_SectorCrossing.md) | 4 h | C# + HLSL | 07 18 19 20 | [L23](Tasks/23_SectorCrossing.md) |
| 24 | [Port Residents and Their Behavior](Lessons/24_PortSimulation.md) | 4 h | C# + Profiler | 20 21 | [L24](Tasks/24_PortSimulation.md) |
| 25 | [The Cost of a Crowd](Lessons/25_HarbourCrowd.md) | 5 h | C# + HLSL + Graph | 07 21 22 24 | [L25](Tasks/25_HarbourCrowd.md) |
| 26 | [A Continuous Gameplay Route](Lessons/26_GreywindRoute.md) | 12 h | All tools | 08 12 15 19 23 25 | [L26](Tasks/26_GreywindRoute.md) |

## Milestones

- **Graphics Fundamentals · 20 h**. Trace data from mesh to pixel, isolate a bug and compare a handwritten shader with a graph.
- **Retro CGI and Bryce · 14 h**. Build the Flooded Observatory and demonstrate image stability in a 15-second flyover.
- **PS1 and PS2 · 9 h**. Separate geometry, sampling and color. Keep jumps readable across both generations of visual styles.
- **Greywind Environments · 16 h**. Traverse the forest edge, water, snow and cave with a platformer camera.
- **Large World Sections · 16 h**. Test two viewpoints, scene size, instancing and precision at section boundaries.
- **NPC Crowds · 9 h**. Separate agent importance from rendering quality. Verify arrival at the lighthouse without a camera.
- **Final Route · 12 h**. Defend a coherent visual style along a continuous route and test portability.

## 16-week plan

Each row covers six hours. Times in parentheses indicate the portion of a longer lesson to complete that week. Adjust the boundaries to reach a convenient save point. At four hours per week, the same 96 hours take 24 weeks.

| Week | Work |
| --- | --- |
| 1 | 01  FirstFrame   ·   02  Spaces   ·   03  Masks (0:00–1:30) |
| 2 | 03  Masks (1:30–2:00)   ·   04  Sampling   ·   05  Lighting |
| 3 | 06  Passes   ·   07  Wind   ·   08  Screen (0:00–1:00) |
| 4 | 08  Screen (1:00–3:00)   ·   09  SurfaceLab   ·   10  ChromeRoom (0:00–1:00) |
| 5 | 10  ChromeRoom (1:00–3:30)   ·   11  IslandSky |
| 6 | 12  MirrorBay   ·   13  PS1Geometry (0:00–2:00) |
| 7 | 13  PS1Geometry (2:00–3:00)   ·   14  PS1Color   ·   15  PS2Grove (0:00–2:00) |
| 8 | 15  PS2Grove (2:00–3:00)   ·   16  RockMoss   ·   17  ForestPath (0:00–2:00) |
| 9 | 17  ForestPath (2:00–4:00)   ·   18  FallsDivide (0:00–4:00) |
| 10 | 18  FallsDivide (4:00–5:00)   ·   19  SnowAndCave   ·   20  RidgeView (0:00–1:00) |
| 11 | 20  RidgeView (1:00–3:00)   ·   21  ForestScale |
| 12 | 22  GrassCompute   ·   23  SectorCrossing (0:00–1:00) |
| 13 | 23  SectorCrossing (1:00–4:00)   ·   24  PortSimulation (0:00–3:00) |
| 14 | 24  PortSimulation (3:00–4:00)   ·   25  HarbourCrowd |
| 15 | 26  GreywindRoute (0:00–6:00) |
| 16 | 26  GreywindRoute (6:00–12:00) |

## Short route

Start with 01–08, then complete 16–19 for a total of 36 hours. The author supplies the required noise, sky, sea surface and event examples through Shared. Continue with 09–15 and 20–26. Every experiment helps with the creative final scene. Each installed lesson can also run independently.

[Study and branch workflow](STUDY.md) · [Final project requirements](FINAL.md) · [Resources](REFERENCES.md)
