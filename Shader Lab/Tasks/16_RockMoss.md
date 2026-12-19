# L16 · RockMoss — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/16_RockMoss.md). Related concepts come from 02 03 04 05. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you place moss on stone shelves while preserving a clear landing boundary? Make sure the starting scene illustrates this question.

Expected learner deliverables — Masks by channels, near and far variants, three ledge viewpoints.

## Implementation

Place three meshes and color masks. Provide a simple stone surface, noise samples, and a layout of check points. Leave the projection weights unconnected. This lesson must work without the CGI block.

- Main scene — `Assets/Course/04_Greywind/16_RockMoss/Scenes/RockMoss.unity`. Task folder — `Assets/Course/04_Greywind/16_RockMoss/`. Hub entry ID — `L16`.
- Suggested files — `RockMoss.shadergraph + CoverWeights.hlsl`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (Graph + HLSL). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L16. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L16-A. At R = 0, there is no moss. On the bottom face, the mask is zeroed. The sum of normalized projection weights is close to one on the test normals. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L16-B manually or from a recording. At the junction of ground and cliff, there is no noticeable seam. A false platform does not appear. Changing the water level affects the wet zone. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. Moss repeats every scratch. Compare the geometric normal and the normal with micro-relief before calculating the slope. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “How can you replace moss with snow on a new mesh, preserving two masks and changing the third?” Keep the answer out of the worksheet. Complete Evidence/L16.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
