# Single Project Organization

## Dependency Boundaries

Assets, Packages, ProjectSettings, and these documents are located in the root. The list of scenes is defined in [SCENES](SCENES.md). Runtime, Editor, Tests, Prefabs, Geometry, Textures, Lighting, Rendering, Shaders/Math, Shaders/URP, Graphs, and Fixtures are located in Assets/Course/Shared. 00_Start contains Hub and Calibration. Each section directory contains NN_Slug folders. Lesson.md, Scenes, Materials, Shaders, Graphs, Scripts, Tests, Reference, and local data (if necessary) are located inside the topics.

Shared Runtime does not reference Editor or lessons. Local lessons read Shared, do not use prefabs from Work, and do not use completed exercises. Hub knows the catalog entries and scene keys. Do not pull heavy dependencies of all lessons into the loading scene. For L26, collect selected materials into a standalone folder with an explicit list of dependencies. Access to work copies is only allowed inside study.

## Behavior Contracts

| Component | State and Boundaries |
|---|---|
| LessonCatalog | Unique ID Lxx, name, time, scene path, availability status, and worksheet key. The validator checks for duplicates and build. |
| LessonRoot | Initialization on direct launch, A/B selection, Reset, and completion. Repeated calls to Reset do not add a second light source or handler. |
| ExperimentClock | Seed, local time, pause, single step, return to t=0. Experiment animation reads this time. |
| CameraTrack | Moments, position, orientation, FOV, screen markers, and jump events. A/B comparison is performed sequentially by one camera, without double rendering. |
| LookProfile | Materials, volume profile, environment color, resolution, and return rule. Use individual profiles instead of all combinations of keywords for a single shader. |
| ExperimentOverlay | ID, selected mode, time, camera, key hints. Hidden in the final capture. |
| CaptureRecord | Experiment ID, launch parameters, variant, seed, path, version, time, counter availability, relative links to evidence. |
| PopulationSnapshot | Step time, ID, position, orientation, clip, phase, tint. Rendering reads the snapshot. No reverse dependency of events on visibility. |

Names are proposed local types. Other names with equivalent behavior are permissible. Do not build a general streaming system for short scenes. Sectors are only needed for the L23 test scene.

## Graphics and Resources

- The .hlsl mathematical core does not depend on the camera or user interface. It receives explicit spaces, time, and input parameters. URP wrappers focus on light, depth, matrix retrieval, and Shader Graph calls. Document ranges and units.
- Use Sub Graph or Custom Function from a file for repetitive operations. HLSL reflection is permitted after verifying the installed package. Do not modify the generated graph code. In ShaderLab, isolate passes with differing states. In applicable passes, synchronize UnityPerMaterial, alpha, and vertex offset.
- For a screen effect, define the insertion point, active cameras, source, destination, and required inputs. A custom pass uses the current Render Graph API. Do not read the active backbuffer as a regular texture. Prepare a valid source to access color. Do not perform unsupported simultaneous read and write of a single resource.
- Global parameters must have an owner. Upon completion, restore the camera, time, RenderSettings, quality, and active profiles. Release created buffers and temporary materials, and stop subscriptions. Do not touch student data during Reset.
- Alternatives for unstable Alpha functions are provided to continue the lesson. Custom Function mapping instead of a reflected node, standard Full Screen Pass, regular MeshRenderer, CPU culling, and recording instead of live NPCs. A replaced mandatory Experiment remains unverified.

## Minimal Management

Select the topic in the Hub using the mouse. In Experiments, provide for A/B, pause, single step, Reset, camera selection, panel hiding, and return. For movement — WASD, mouse, and space. Experiment bindings do not overlap with movement. Re-entering Play Mode and build are verified separately. Do not connect services and persistent network state.
