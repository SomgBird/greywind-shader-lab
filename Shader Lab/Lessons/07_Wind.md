# 07. Wind and Landing

[Graphics Fundamentals](../COURSE.md) · 2 h · HLSL + Graph + C#<br>
Suggested preparation — [02](../Lessons/02_Spaces.md) · [03](../Lessons/03_Masks.md) · [06](../Lessons/06_Passes.md)

**How can you transmit a single gust to the entire forest while preserving different branch phases and grass reactions at the feet?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/01_Foundations/07_Wind/Scenes/Wind.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Vertex displacement uses time, world position, and vertex weight. The movement has an envelope and a phase. CPU culling bounds may miss vertices displaced on the GPU. Deformations are repeated in shadows and depth.

## Starting scene

Three identical plants with marked bases, a bounds visualizer, and a looped jump. An event source with position, time, and landing force is prepared.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:15 | Output the weight as a color. Before displacement, mark static points and determine the maximum amplitude. |
| 0:15–0:50 | Implement an HLSL bending function with a common frequency and a stable phase per instance. Repeat in the Vertex part of the graph, verify the code and time. |
| 0:50–1:30 | Pass one impulse from C# and add decay by radius and time. Connect the common function to the material and shadow passes. |
| 1:30–2:00 | Place the camera at the edge of visibility. Set conservative bounds, check re-entry into the scene, and reset parameters. |

## Check your result

- [ ] Vertices with zero weight have no displacement. Only wind remains beyond the impulse radius. Playback time can be fixed.
- [ ] Bases stay in place, wind varies by phase, shadows follow the crowns, and there are no disappearances at the edge of the frame.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Two jump loops and a view of the bounds at maximum displacement.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

Which vertices should not react even to a strong gust?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

All instances sway synchronously. Output the instance phase and global time separately.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

How can you preserve the phase after unloading a sector and recreating the plant?

## Resources

[01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
