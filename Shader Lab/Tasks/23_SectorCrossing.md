# L23 · SectorCrossing — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/23_SectorCrossing.md). Related concepts come from 07 18 19 20. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you stream world sections when the player can see trees and mountains in the next section? Make sure the starting scene illustrates this question.

Expected learner deliverables — A recording of two boundary crossings, frame time graph at the boundary, and a close-up of the seam.

## Implementation

Assemble 9 small auxiliary scenes with unique identifiers. Provide a loader, delay simulation, common clocks, and a shift command. The student is responsible for phase transmission and the order of representation changes.

- Main scene — `Assets/Course/05_OpenWorld/23_SectorCrossing/Scenes/SectorCrossing.unity`. Task folder — `Assets/Course/05_OpenWorld/23_SectorCrossing/`. Hub entry ID — `L23`.
- Suggested files — `SectorOrigin.cs + StablePhase.hlsl`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (C# + HLSL). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [05 · Mipmap streaming](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/textures/texture-loading/texture-streaming/introduction) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group) · [17 · GPU Profiler](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/profiler-gpu).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L23. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L23-A. At a fixed time, samples from both sides match within the specified precision. Each sector has one owner and a maximum of one active instance. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L23-B manually or from a recording. During a sharp turnaround, the distant silhouette is visible without an empty strip. At the moment of the shift, waves and gusts continue. Peaks are labeled by reason. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. Ripples jump at the seam. Compare the world phase before and after the shift at frozen time, then check separate scene clocks. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “What is the minimum representation of a distant segment needed for a view from the pass?” Keep the answer out of the worksheet. Complete Evidence/L23.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
