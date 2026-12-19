# 22. GPU Grass Culling

[Large World Sections](../COURSE.md) · 5 h · Compute HLSL + C#<br>
Suggested preparation — [02](../Lessons/02_Spaces.md) · [07](../Lessons/07_Wind.md) · [20](../Lessons/20_RidgeView.md) · [21](../Lessons/21_ForestScale.md)

**How can you turn a list of all grass blades into draw commands without making the CPU wait every frame?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/05_OpenWorld/22_GrassCompute/Scenes/GrassCompute.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

The kernel launches in thread groups. The index must be checked before reading the buffer. The visible indices buffer separates constant data from the culling result. The write order from parallel threads is not guaranteed. The indirect draw command uses the number of instances that passed the check.

## Starting scene

One field, an immutable list of instances, and a CPU baseline culling against six planes. Provided are simple grass, cell boundaries, a test camera, and a C# wrapper for buffer creation and release.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:45 | Fix the field layout of a single entry in C# and HLSL. Verify the size, read the control data by index, and prepare a safe branch without compute. |
| 0:45–2:15 | First let every element through. Then test each bounding sphere against the camera frustum, allowing for wind. Reset the counter before each run. Handle the group tail. |
| 2:15–4:00 | Build the indirect draw arguments in the platform's required format. Pass the number of instances to the GPU, bind the index to the baseline data, and call Graphics.RenderMeshIndirect. Verify the common boundaries. |
| 4:00–5:00 | For small sets, verify the sets of identifiers via a deferred debug check. Disable readback during profiling. Increase the load and find the break-even point. |

## Check your result

- [ ] For group size G, check 0, 1, G−1, G, and G+1 elements, all inside and all outside. The empty case skips the launch. No duplicates and no stale counter.
- [ ] Grass does not disappear at the edge with wind. Reopening the scene does not leave buffers. The comparison includes data preparation and drawing.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

CPU baseline, standalone kernel, rendering, and a table of accuracy and time.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

How many threads of the last group actually correspond to the baseline data?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

An entire group disappears randomly. Check the boundaries of the whole command, then the entry size, index, and counter reset.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

When is culling a grass cluster as a whole more efficient than checking each instance?

## Resources

[15 · Creating a compute shader](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom/class-compute-shader/create) · [16 · Graphics.RenderMeshIndirect](https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/graphics/rendermeshindirect)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
