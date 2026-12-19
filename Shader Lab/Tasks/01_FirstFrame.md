# L01 · FirstFrame — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/01_FirstFrame.md). Related concepts come from 00. The scene must run independently without other solutions or an open Hub.

## Scene objective

Why does the color inside the triangle change smoothly, even though only three colors are recorded in the mesh? Make sure the starting scene illustrates this question.

Expected learner deliverables — Two matching gradients, a draw call capture, and a diagram tracing one attribute through the pipeline.

## Implementation

Separate the RGB and NoColor meshes. Provide a white Unlit shader with a compilable input and output, a tint property, and two marked places for the attribute and return. The graph starts with a constant white.

- Main scene — `Assets/Course/01_Foundations/01_FirstFrame/Scenes/FirstFrame.unity`. Task folder — `Assets/Course/01_Foundations/01_FirstFrame/`. Hub entry ID — `L01`.
- Suggested files — `VertexTint.shader + VertexTint.shadergraph`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (HLSL + Graph). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [02 · Shader Graph and shader code](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/class-shader-importer) · [03 · Frame Debugger](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L01. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L01-A. Verify the presence of three different colors and the same vertex depth. At the centroid, the linear RGB before output is close to (1/3, 1/3, 1/3) with a white tint. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L01-B manually or from a recording. Hide objects one by one and map the visible triangle to the frame event. Record the difference as is if it is below the measurement variance. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. Everything is white. Ensure that the selected mesh has a color field and its value reaches the fragment function. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “How can one material define different colors for stones without copying the material?” Keep the answer out of the worksheet. Complete Evidence/L01.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
