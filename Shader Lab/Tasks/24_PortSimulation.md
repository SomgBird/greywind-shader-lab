# L24 · PortSimulation — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/24_PortSimulation.md). Related concepts come from 20 21. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you free up CPU budget for graphics while keeping vital actions outside the camera's view? Make sure the starting scene illustrates this question.

Expected learner deliverables — CPU profile, comparison of search, and reproducible movement recording without camera dependency.

## Implementation

Prepare a deterministic scenario, one event timer, a display-independent mode, and a brute-force search as the baseline. Provide a test among neighboring cells. Fix step semantics and deadlines before optimization.

- Main scene — `Assets/Course/06_Crowds/24_PortSimulation/Scenes/PortSimulation.unity`. Task folder — `Assets/Course/06_Crowds/24_PortSimulation/`. Hub entry ID — `L24`.
- Suggested files — `PortScheduler.cs + CrowdRecorder.cs`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (C# + Profiler). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [17 · GPU Profiler](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/profiler-gpu) · [18 · CullingGroup](https://docs.unity.com/en-us/engine/7000.0/manual/cameras/occlusion-culling/culling-group-api/api).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L24. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L24-A. For the Baseline group, after radius filtering, the sets of neighbors match. The event at the lighthouse triggers exactly once in the given window and with hidden models. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L24-B manually or from a recording. Upon turning, residents continue their path. The dense queue is measured separately. Identify the computation that limits performance at the selected load. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The character is late when the camera is turned away. Check if the visibility flag is used as permission to advance game time. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “Which decisions can you update less often for a passerby but must make immediately for a merchant during a transaction?” Keep the answer out of the worksheet. Complete Evidence/L24.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
