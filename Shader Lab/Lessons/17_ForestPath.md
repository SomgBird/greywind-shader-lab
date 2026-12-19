# 17. Depth in a Conifer Forest

[Greywind Environments](../COURSE.md) · 4 h · Graph + HLSL<br>
Suggested preparation — [06](../Lessons/06_Passes.md) · [07](../Lessons/07_Wind.md) · [16](../Lessons/16_RockMoss.md)

**How can you create a dense forest thicket if the camera needs free space to move?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/04_Greywind/17_ForestPath/Scenes/ForestPath.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Readability depends on large silhouettes, contrast, and gaps between tree groups. Empty parts of the needle cards may also require processing. The coverage share at mip levels affects the crown thickness. Instance color and wind phase should not fragment the set of shared materials unnecessarily.

## Starting scene

A fork with a dense and sparse group of coniferous trees, a cliff edge, and a route with two turns. Two forms of cards, LOD, and an alpha texture are prepared.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:35 | Arrange groups by silhouette and leave a visible gap toward the ocean. Check the path without textures and with wind disabled. |
| 0:35–1:50 | Assemble bark, undergrowth, and two needle profiles in the graph. Input a stable color change and connect the shared HLSL wind function. |
| 1:50–3:10 | Preserve crown density in the distance. Compare a loose rectangular card and a tightly trimmed card. Record the triangle count and GPU time. |
| 3:10–4:00 | Repeat the path with the camera at approximately 6 and 3 m from the character. Check the roots, the turn by the trunk, and the landing zone. Simplify shadows in the distance. |

## Check your result

- [ ] Placement seed is fixed. The number of materials does not grow linearly with trees. Check the silhouette when switching the level of detail.
- [ ] The hero's feet and the required ledge are visible at the turn. The contour of the distant group does not disappear when changing the mip level.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Two views of the same forest, a walkthrough of the trail, and a comparison of foliage card costs.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

How many card layers are hidden behind the nearest branch?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The forest thins out abruptly. Fix the mesh and check alpha coverage on adjacent mip levels, then enable LOD separately.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

When can increasing the triangle count reduce the total GPU time?

## Resources

[03 · Frame Debugger](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group) · [13 · Rendering optimization](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/reduce-draw-calls/optimizing-draw-calls-choose-method)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
