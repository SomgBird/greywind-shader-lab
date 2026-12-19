# L21 · ForestScale — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/21_ForestScale.md). Related concepts come from 07 17 20. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you determine what exactly limits the forest — CPU draw call preparation, geometry, shadows, or foliage overdraw? Make sure the starting scene illustrates this question.

Expected learner deliverables — Table of three workloads with the active rendering path and explained exceptions.

## Implementation

Provide a generator with common sequence prefixes, a load limit, and removal of the previous set. Forward+ pairs differ only by GRD. Record why one instance was excluded.

- Main scene — `Assets/Course/05_OpenWorld/21_ForestScale/Scenes/ForestScale.unity`. Task folder — `Assets/Course/05_OpenWorld/21_ForestScale/`. Hub entry ID — `L21`.
- Suggested files — `ForestPopulation.cs + ForestProfiles.asset`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (C# + HLSL). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [03 · Frame Debugger](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger) · [13 · Rendering optimization](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/reduce-draw-calls/optimizing-draw-calls-choose-method) · [14 · GPU Resident Drawer](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer) · [23 · Forward and Forward+](https://docs.unity.com/en-us/engine/7000.0/manual/render-pipelines/universal-render-pipeline/introduction/urp-concepts/rendering-paths/forward-rendering-paths).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L21. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L21-A. For each pair of profiles, verify identical positions, meshes, cameras, and object counts. If support is missing, mark the experiment as unverified. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L21-B manually or from a recording. The actual application of the mechanism is confirmed by the debugger. A case where fewer draw calls do not mean less time is shown, or it is noted that it was not observed. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The number of draw calls did not change. Check the render path, Renderer type, properties, BRG variant, static batching, and the reasons for exclusion. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “How can you ensure color diversity while maintaining compatibility with the selected rendering method?” Keep the answer out of the worksheet. Complete Evidence/L21.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
