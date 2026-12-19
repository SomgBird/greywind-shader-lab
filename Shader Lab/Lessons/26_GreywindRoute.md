# 26. A Continuous Gameplay Route

[Final Route](../COURSE.md) · 12 h · All tools<br>
Suggested preparation — [08](../Lessons/08_Screen.md) · [12](../Lessons/12_MirrorBay.md) · [15](../Lessons/15_PS2Grove.md) · [19](../Lessons/19_SnowAndCave.md) · [23](../Lessons/23_SectorCrossing.md) · [25](../Lessons/25_HarbourCrowd.md)

**Which techniques from the four course tracks will remain in your game after checking the route in motion?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/07_Final/26_GreywindRoute/Scenes/GreywindRoute.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Design comparison requires a common control test scene. First, isolate the material, then study the full artistic profile. Cost is evaluated along one route from two demanding viewpoints. The portable library has explicit dependencies, default values, and a method for disabling each non-standard pass.

## Starting scene

Prepared sections of the bay, forest shelf, water fork, and ascent with a short return through a cave. There is a neutral URP, geometry, motion recording, stable colliders, and empty profiles.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–1:30 | Fix reference views, a 2–4 minute route, and a 15-second fragment B–C. Capture the Baseline. Justify visibility constraints and the target budget. |
| 1:30–4:00 | Execute the first series. Compare RetroCGI, PS1, PS2, and Greywind materials under the same lighting. Save the camera, meshes, and contacts. |
| 4:00–7:00 | In the second series, connect the sky, light, resolution, and profile effects. Record four clips. Compare reflections, silhouette, atmosphere, and jump precision. |
| 7:00–9:00 | Assemble one author's version. Check the matte forest, soft light, and distant Bryce planes. Keep only the effects that proved useful. |
| 9:00–11:00 | Conduct acceptance testing in Player. Check both directions, field of view, foliage gaps, and frame time. Optimize one identified constraint and repeat the experiment. |
| 11:00–12:00 | Separate reusable functions and materials. Assemble a demonstration in an empty verification test scene of the same project and write a short justification. |

## Check your result

- [ ] All profiles work after a clean open. Portable kit dependencies do not lead to exercises or Work. Disabling a profile returns the Baseline frame.
- [ ] There is data from two angles and a factual conclusion on the budget. Jumps and return are completed, constraints are listed. Rejection of at least one effect is justified.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Four comparisons with the Baseline, final route, report, and portable material kit.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

What will disappear from the author's style if the most expensive effect is disabled?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The same frame yields different conclusions. Check exposure, internal resolution, time of day state, number of cameras, and variant warm-up.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

Which three solutions can be moved to the main project regardless of the URP version and what will require an adapter?

## Resources

[03 · Frame Debugger](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group) · [17 · GPU Profiler](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/profiler-gpu) · [20 · Unity Alpha and API changes](https://unity.com/releases/editor/alpha)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
