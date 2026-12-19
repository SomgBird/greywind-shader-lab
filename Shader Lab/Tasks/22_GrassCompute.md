# L22 · GrassCompute — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/22_GrassCompute.md). Related concepts come from 02 07 20 21. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you turn a list of all grass blades into draw commands without making the CPU wait every frame? Make sure the starting scene illustrates this question.

Expected learner deliverables — CPU baseline, standalone kernel, rendering, and a table of accuracy and time.

## Implementation

Provide a working CPU path, a bounds visualization, buffer structure description, and an empty safe kernel. A GPU check example is available separately from the measurements. Prevent double disposal when leaving Play Mode.

- Main scene — `Assets/Course/05_OpenWorld/22_GrassCompute/Scenes/GrassCompute.unity`. Task folder — `Assets/Course/05_OpenWorld/22_GrassCompute/`. Hub entry ID — `L22`.
- Suggested files — `GrassCull.compute + IndirectGrass.cs`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (Compute HLSL + C#). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [15 · Creating a compute shader](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom/class-compute-shader/create) · [16 · Graphics.RenderMeshIndirect](https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/graphics/rendermeshindirect).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L22. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L22-A. For group size G, check 0, 1, G−1, G, and G+1 elements, all inside and all outside. The empty case skips the launch. No duplicates and no stale counter. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L22-B manually or from a recording. Grass does not disappear at the edge with wind. Reopening the scene does not leave buffers. The comparison includes data preparation and drawing. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. An entire group disappears randomly. Check the boundaries of the whole command, then the entry size, index, and counter reset. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “When is culling a grass cluster as a whole more efficient than checking each instance?” Keep the answer out of the worksheet. Complete Evidence/L22.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
