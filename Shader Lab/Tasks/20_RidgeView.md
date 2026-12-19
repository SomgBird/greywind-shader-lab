# L20 · RidgeView — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/20_RidgeView.md). Related concepts come from 04 08 17 19. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you preserve a recognizable forest and a distant waterfall from the summit without rendering every branch? Make sure the starting scene illustrates this question.

Expected learner deliverables — A 2 × 2 matrix for two cameras and a recording of the transition from needles to the distant silhouette.

## Implementation

Create three levels of meshes, a simplified material, a grove atlas, and two independent toggles. Colliders are located on the invariant root. A projection size label shows the result for one tree.

- Main scene — `Assets/Course/05_OpenWorld/20_RidgeView/Scenes/RidgeView.unity`. Task folder — `Assets/Course/05_OpenWorld/20_RidgeView/`. Hub entry ID — `L20`.
- Suggested files — `RidgeLOD.prefab + FarForest.shadergraph`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (Graph + C#). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [05 · Mipmap streaming](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/textures/texture-loading/texture-streaming/introduction) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group) · [13 · Rendering optimization](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/reduce-draw-calls/optimizing-draw-calls-choose-method).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L20. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L20-A. When visual levels change, the number and position of game colliders remain constant. For extreme distances, the expected level is selected. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L20-B manually or from a recording. During ascent, the lighthouse does not disappear, and the grove does not flip into a noticeable plane. Quality changes are explained by frame and time. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The transition is too noticeable. First check the average brightness and silhouette, then the distance and blending method. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “Which objects should remain as landmarks outside the loaded game segment?” Keep the answer out of the worksheet. Complete Evidence/L20.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
