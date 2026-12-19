# L17 · ForestPath — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/17_ForestPath.md). Related concepts come from 06 07 16. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you create a dense forest thicket if the camera needs free space to move? Make sure the starting scene illustrates this question.

Expected learner deliverables — Two views of the same forest, a walkthrough of the trail, and a comparison of foliage card costs.

## Implementation

Create two versions of the card and two camera distances. Create deterministic trunk groups and a repeatable jump test. Provide simple wind as a switchable Baseline.

- Main scene — `Assets/Course/04_Greywind/17_ForestPath/Scenes/ForestPath.unity`. Task folder — `Assets/Course/04_Greywind/17_ForestPath/`. Hub entry ID — `L17`.
- Suggested files — `ForestCanopy.shadergraph + PineLOD.prefab`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (Graph + HLSL). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [03 · Frame Debugger](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group) · [13 · Rendering optimization](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/reduce-draw-calls/optimizing-draw-calls-choose-method).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L17. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L17-A. Placement seed is fixed. The number of materials does not grow linearly with trees. Check the silhouette when switching the level of detail. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L17-B manually or from a recording. The hero's feet and the required ledge are visible at the turn. The contour of the distant group does not disappear when changing the mip level. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The forest thins out abruptly. Fix the mesh and check alpha coverage on adjacent mip levels, then enable LOD separately. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “When can increasing the triangle count reduce the total GPU time?” Keep the answer out of the worksheet. Complete Evidence/L17.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
