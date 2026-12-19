# Baseline Resource Set

Choose the storage method according to [GIT_LFS.md](GIT_LFS.md). Specify the size, reproduction method, and Git or LFS in the resource registry. If a VAT map cannot be obtained locally, provide it in LFS along with the standard text .meta file in Git.

The author creates the test scene by the start of the lesson. The student handles the graphical task. Generate heavy sets upon entering the corresponding Experiment with output control. At the beginning, verify one small copy.

| When | What to prepare | Minimum verification |
|---|---|---|
| S01 | RGB triangle, height divisions, stone, ground jump corridor, mannequin, camera markers, noise map, water, needle card | Collisions, scale in meters, contact recording |
| L01–08 | Two mesh densities, checkerboard marking, data map, tangents, mirrored UV, test cutout, three depths, color weights | Linear data, tangent sign, coverage mask |
| L09–12 | Noise generator, spheres, directional studio, water plane, observatory dome, ridge and cloud layers | Flyover, identical time fixation, mirrored camera excludes own surface |
| L13–15 | Two surfaces with identical UVs, gradient and small UI, forest turn with baked lighting | Projection of real collider, absence of physics changes |
| L16–19 | Stone shelf, bark, moss, path, snow, needles, flow, manual foam, canopy, tunnel and samples | Verify RGB/masks, bottom angles, biomes in both directions |
| L20–23 | Multiple mesh levels, impostor, tree generator, grass, nine small sectors | List prefixes are identical, boundaries include curvature |
| L24–25 | Port with three targets, two clips of one mesh, test VAT and small route data | Vertex order is fixed, data import without color transformation |
| L26 | Connected neutral route, four profile slots and camera B–C | Passability without ready style |

Each resource is accompanied by the entry below. Original procedural and custom materials are preferred. For external assets, conditions must allow including source files in the distributed educational project. A paid package or an image from a forum is not automatically considered available for distribution.

| Path and purpose | Author, source or generator | Rights, attribution | Import, scale, channels | Used by | Verified |
|---|---|---|---|---|---|
| 00_Start/{Hub,Calibration}.unity and Catalog.json · 7 136, 98 739 and 7 163 bytes | S00 and StandBuilder, COURSE and SCENES strings | Project, MIT | Unity YAML and JSON, 1 unit = 1 m | S01 | Two entries from Hub and direct |
| Shared/Prefabs/Coast.prefab · 149 163 bytes | StandBuilder.Coast, Unity primitives | Project, MIT | Cliffs, slope, cave fragment, water, needles, mannequin 1.8 m | S01 | Live jump and fall |
| Shared/Rendering/*.mat · 13 files, 47 215 bytes | StandBuilder.Mat and Card | Project, MIT, standard URP shaders | Lit and Unlit, neutral background set by camera color in Calibration | S01 | Verify Material and ShaderUtil, Player |
| Shared/Textures/ValueScale.png and Noise.png · 996 and 1 813 bytes | StandBuilder.Texture, grain 1701 for noise | Project, MIT | 550×60 and 64×64, linear RGB, no compression. Noise repeats, read R | S01 | EditMode |
| Shared/Textures/RGB.png and Needles.png · 2 562 and 2 551 bytes | StandBuilder.Texture | Project, MIT | 128×112 and 128×128, sRGB, silhouette alpha. Needles have mip | S01 | Player, visual verification |
| Shared/Fixtures/Jump.json · 35 913 bytes | LessonRoot.BeginRun and CharacterController.Move | Project, MIT | 111 states, 60 Hz, positions in meters, orientations quaternion, FOV in degrees | S01 | Two runs and repeat |
| 01_Foundations/01_FirstFrame/Geometry/{RGB,NoColor}.asset | Unity Mesh, three positions from [lesson](Assets/Course/01_Foundations/01_FirstFrame/Lesson.md), indices 0, 1, 2 | Project, MIT | R, G, B colors in vertex order or without channel. Text serialization | L01 | EqualDepthAndBarycentre |

Paths are relative to `Assets/Course/`. All listed files are stored in standard Git with Unity metadata. New LFS objects: 0, 0 bytes. External source files are not used. [Project License](../LICENSE). Sizes refer to working files on Windows.

To verify generation, use an isolated copy of state S00 with code S01, Catalog.json, and Jump.json. In the **Greywind → S01 → Create stand from S00** menu, [StandBuilder](Assets/Course/Shared/Editor/StandBuilder.cs) is launched. In a completed project, a repeated call replaces nothing. Do not delete completed files for regeneration; their GUIDs are required by the scene. To create a new entry, press F5 in Calibration, wait for it to stop, and press F9. Compare the resulting Track.json with Jump.json before intentional replacement. Keyframes and verification order are in the [report](Evidence/S01.md).
