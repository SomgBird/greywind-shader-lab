# 21. From 1,000 to 50,000 Trees

[Large World Sections](../COURSE.md) · 4 h · C# + HLSL<br>
Suggested preparation — [07](../Lessons/07_Wind.md) · [17](../Lessons/17_ForestPath.md) · [20](../Lessons/20_RidgeView.md)

**How can you determine what exactly limits the forest — CPU draw call preparation, geometry, shadows, or foliage overdraw?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/05_OpenWorld/21_ForestScale/Scenes/ForestScale.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

SRP Batcher reduces state change overhead. Instancing groups compatible instances. GPU Resident Drawer uses BatchRendererGroup when meeting the requirements of the selected URP version. CPU acceleration does not guarantee overall frame acceleration. Different shader variants require verification in the build.

## Starting scene

Repeated layout of 1,000, 10,000, and 50,000 trees. Three render profiles, a test group of compatible MeshRenderers, and a group with MaterialPropertyBlock. Steps are created on request.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:30 | Capture a Baseline frame with a shared material. Correlate draw calls, state changes, thread time, and GPU time. Isolate shadow rendering. |
| 0:30–1:45 | Keep Forward+ and the SRP Batcher settings fixed. Compare GPU Resident Drawer with it off and on. Check material compatibility and why some renderers in the property block group are excluded. |
| 1:45–3:05 | Compare needle and shadow variants at the same density. Then change only the number of trees. Verify the presence of the required shader variants in the Player. |
| 3:05–4:00 | Find the first step where the budget is exceeded. Repeat the measurement on an open summit. Separately compare the benefit of occlusion culling in the forest and on the shore. |

## Check your result

- [ ] For each pair of profiles, verify identical positions, meshes, cameras, and object counts. If support is missing, mark the experiment as unverified.
- [ ] The actual application of the mechanism is confirmed by the debugger. A case where fewer draw calls do not mean less time is shown, or it is noted that it was not observed.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Table of three workloads with the active rendering path and explained exceptions.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

Is it true that reducing the number of draw calls should decrease pixel calculation time?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The number of draw calls did not change. Check the render path, Renderer type, properties, BRG variant, static batching, and the reasons for exclusion.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

How can you ensure color diversity while maintaining compatibility with the selected rendering method?

## Resources

[03 · Frame Debugger](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger) · [13 · Rendering optimization](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/reduce-draw-calls/optimizing-draw-calls-choose-method) · [14 · GPU Resident Drawer](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer) · [23 · Forward and Forward+](https://docs.unity.com/en-us/engine/7000.0/manual/render-pipelines/universal-render-pipeline/introduction/urp-concepts/rendering-paths/forward-rendering-paths)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
