# L06 · Passes — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/06_Passes.md). Related concepts come from 04 05. The scene must run independently without other solutions or an open Hub.

## Scene objective

Why is the branch silhouette detailed on screen, while its shadow is rectangular? Make sure the starting scene illustrates this question.

Expected learner deliverables — Capture of the color buffer, depth, and shadow for one viewpoint and a state table.

## Implementation

Isolate the experiment Renderer. Provide compilable pass templates with an opaque card. If DepthNormals is unavailable, specify the conditions of its call. Do not touch the reserved URP stencil bits.

- Main scene — `Assets/Course/01_Foundations/06_Passes/Scenes/Passes.unity`. Task folder — `Assets/Course/01_Foundations/06_Passes/`. Hub entry ID — `L06`.
- Suggested files — `NeedleCutout.shader + Coverage.hlsl`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (ShaderLab + Graph). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [03 · Frame Debugger](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger) · [06 · Full Screen Pass](https://docs.unity.com/en-us/engine/7000.0/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L06. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L06-A. The threshold in all involved passes is taken from a single property. Switching between two values changes the coverage consistently. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L06-B manually or from a recording. Light passes through the gaps. The haze is hidden behind the near stone. The missing pass in the frame is explained by the render settings. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The depth looks solid. Check where the depth texture was obtained from and if the same clip was applied during its creation. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “Why does sorting two transparent cards not always fix intersections?” Keep the answer out of the worksheet. Complete Evidence/L06.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
