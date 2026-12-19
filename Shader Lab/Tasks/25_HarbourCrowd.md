# L25 · HarbourCrowd — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/25_HarbourCrowd.md). Related concepts come from 07 21 22 24. The scene must run independently without other solutions or an open Hub.

## Scene objective

At what number of visible residents does a simplified representation become advantageous? Make sure the starting scene illustrates this question.

Expected learner deliverables — Mode matrix, memory calculation, level change recording, and distance recommendations.

## Implementation

Provide a recording that works without the learner's solution to L24, a test mesh, skeletal clips, and a miniature VAT with known points. Pre-verify the baker, isolate import errors from the sampling code. The starter scene renders the skinned model.

- Main scene — `Assets/Course/06_Crowds/25_HarbourCrowd/Scenes/HarbourCrowd.unity`. Task folder — `Assets/Course/06_Crowds/25_HarbourCrowd/`. Hub entry ID — `L25`.
- Suggested files — `CrowdPose.hlsl + CrowdView.cs`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (C# + HLSL + Graph). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [14 · GPU Resident Drawer](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer) · [16 · Graphics.RenderMeshIndirect](https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/graphics/rendermeshindirect) · [18 · CullingGroup](https://docs.unity.com/en-us/engine/7000.0/manual/cameras/occlusion-culling/culling-group-api/api) · [19 · Animated Crowd Rendering](https://developer.nvidia.com/gpugems/gpugems3/part-i-geometry/chapter-2-animated-crowd-rendering).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L25. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L25-A. For test vertices, the baseline pose and restored VAT match within the given tolerance. ID and phase are preserved during transition cycles. No duplicate game events occur. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L25-B manually or from a recording. When replacing the model, feet do not slide significantly more than the baseline recording. Boundaries include extreme poses. Acceleration is verified over a full frame. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. Frames break into spikes. Check vertex order, row index, linear import, and the absence of compression or mip-levels in the data. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “At what clips, meshes, and crowd sizes does VAT memory outweigh the gains?” Keep the answer out of the worksheet. Complete Evidence/L25.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
