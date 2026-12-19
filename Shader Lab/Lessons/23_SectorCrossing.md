# 23. Seams and Precision in Large Worlds

[Large World Sections](../COURSE.md) · 4 h · C# + HLSL<br>
Suggested preparation — [07](../Lessons/07_Wind.md) · [18](../Lessons/18_FallsDivide.md) · [19](../Lessons/19_SnowAndCave.md) · [20](../Lessons/20_RidgeView.md)

**How can you stream world sections when the player can see trees and mountains in the next section?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/05_OpenWorld/23_SectorCrossing/Scenes/SectorCrossing.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Sector position and local coordinates allow describing a large path with small numbers. Precision of float decreases as distance from the origin increases. The offset operation changes the local position, so periodic functions must preserve the phase. Resource loading and object activation produce different peaks.

## Starting scene

A 3 × 3 grid of additive scenes of 256 m, a shared horizon, a stream, and a route there and back. There is a loading coordinator, an artificial delay, a switch to a test offset of 100 km, and a memory counter.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:30 | Compare the path near the origin and with an offset. On a stopped frame, measure edge jitter, pattern shift, and seam divergence. |
| 0:30–1:40 | Prepare loading, readiness, and unloading states. Save the distant proxy during a delay. Check fast turnaround at the boundary and cancellation of an outdated request. |
| 1:40–3:05 | Pass the local position and stable phase offset to the material. Perform a controlled shift, account for the camera and previous states. Check world noise, water, and wind. |
| 3:05–4:00 | Spread out reading, activation, shader warming, and mip-levels over time. Cross the boundary multiple times and check memory after stabilization. |

## Check your result

- [ ] At a fixed time, samples from both sides match within the specified precision. Each sector has one owner and a maximum of one active instance.
- [ ] During a sharp turnaround, the distant silhouette is visible without an empty strip. At the moment of the shift, waves and gusts continue. Peaks are labeled by reason.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

A recording of two boundary crossings, frame time graph at the boundary, and a close-up of the seam.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

What value must be preserved at the junction point after shifting the start?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

Ripples jump at the seam. Compare the world phase before and after the shift at frozen time, then check separate scene clocks.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

What is the minimum representation of a distant segment needed for a view from the pass?

## Resources

[05 · Mipmap streaming](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/textures/texture-loading/texture-streaming/introduction) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group) · [17 · GPU Profiler](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/profiler-gpu)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
