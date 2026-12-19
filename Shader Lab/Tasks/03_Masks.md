# L03 · Masks — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/03_Masks.md). Related concepts come from 01 02. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can an artist independently change the water level and the wet band width? Make sure the starting scene illustrates this question.

Expected learner deliverables — Working sliders, a table of four heights, and one reusable node.

## Implementation

Prepare the TideBand interface with level, height, width, and softness. The initial mask value is zero. In C#, link the slider to the level and output measurement marks. The graph and the code read the same scale.

- Main scene — `Assets/Course/01_Foundations/03_Masks/Scenes/Masks.unity`. Task folder — `Assets/Course/01_Foundations/03_Masks/`. Hub entry ID — `L03`.
- Suggested files — `TideBand.hlsl + Shore.shadergraph`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (Hybrid). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [02 · Shader Graph and shader code](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/class-shader-importer) · [04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L03. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L03-A. When moving the rock and the level to the same height, the values at the corresponding points match. At zero softness, the output is finite. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L03-B manually or from a recording. Changing the width does not shift the reference point. Nodes, pure HLSL, and the hybrid approach yield a consistent mask. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The entire wall is wet. Output two transitions on different channels and compare the order of thresholds and units. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “How can you apply these same parameters to a riverbank with varying height?” Keep the answer out of the worksheet. Complete Evidence/L03.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
