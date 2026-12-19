# L13 · PS1Geometry — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/13_PS1Geometry.md). Related concepts come from 02 04 06. The scene must run independently without other solutions or an open Hub.

## Scene objective

Why does the texture warp diagonally on a slanted wall, even if the vertices are stationary? Make sure the starting scene illustrates this question.

Expected learner deliverables — A matrix of four frames and a recording of the edge discrepancy with the collider.

## Implementation

Provide two floors with identical UV coverage, four toggle combinations, and the collider contour output. Check interpolator support on the target API. If absent, use manual UV restoration.

- Main scene — `Assets/Course/03_Console/13_PS1Geometry/Scenes/PS1Geometry.unity`. Task folder — `Assets/Course/03_Console/13_PS1Geometry/`. Hub entry ID — `L13`.
- Suggested files — `RetroProjection.hlsl + AffineRoad.shader`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (HLSL + Graph). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [10 · PlayStation 1 Affine Texture Mapping in Shader Code](https://danielilett.com/2021-11-06-tut5-21-ps1-affine-textures/) · [21 · PlayStation](https://www.copetti.org/writings/consoles/playstation/).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L13. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L13-A. With zero snapping and correct UVs, the result matches the Baseline. Changing the visual grid does not shift contact points during playback. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L13-B manually or from a recording. Distortion is visible on the sparse mesh when snapping is disabled. The student separates it from contour jitter and compares it with a dense mesh. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. Long spikes appear near the near plane. Check w before division and the handling of vertices behind the camera. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “On which coastal objects can snapping be increased without compromising jumps?” Keep the answer out of the worksheet. Complete Evidence/L13.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
