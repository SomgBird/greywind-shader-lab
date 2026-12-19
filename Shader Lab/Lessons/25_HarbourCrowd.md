# 25. The Cost of a Crowd

[NPC Crowds](../COURSE.md) · 5 h · C# + HLSL + Graph<br>
Suggested preparation — [07](../Lessons/07_Wind.md) · [21](../Lessons/21_ForestScale.md) · [22](../Lessons/22_GrassCompute.md) · [24](../Lessons/24_PortSimulation.md)

**At what number of visible residents does a simplified representation become advantageous?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/06_Crowds/25_HarbourCrowd/Scenes/HarbourCrowd.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Skeletal animation preserves flexibility. VAT stores baked vertex positions per frame. Data size depends on the number of vertices, frames, channels, and format. Switching representations requires a common phase and a stable ID. A simplified mesh with a different vertex order requires its own data mapping.

## Starting scene

One character, walk and wait clips, a small test VAT, a baker, and a recording from the port. Presets for near, medium, and far views. One recording can be played back without simulation.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:45 | For each load, run an empty port, a simulation without models, a recording with models, and the full system. Repeat playback in a fixed pose. |
| 0:45–2:15 | Calculate VAT memory. Map vertex and frame indices to position data, add interpolation, orientation, and instance color. Verify normals and shadows. |
| 2:15–4:00 | Compare the skeleton, VAT, and far silhouette. Save the step phase, add different entry and exit thresholds. Maintain important NPCs at the required quality. |
| 4:00–5:00 | Perform repeated measurements for 100, 500, and 2,000 NPCs. Split update, animation, and GPU time by markers. Show the permissible density in the target camera. |

## Check your result

- [ ] For test vertices, the baseline pose and restored VAT match within the given tolerance. ID and phase are preserved during transition cycles. No duplicate game events occur.
- [ ] When replacing the model, feet do not slide significantly more than the baseline recording. Boundaries include extreme poses. Acceleration is verified over a full frame.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Mode matrix, memory calculation, level change recording, and distance recommendations.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

How can you separate pose playback time from decision-making time?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

Frames break into spikes. Check vertex order, row index, linear import, and the absence of compression or mip-levels in the data.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

At what clips, meshes, and crowd sizes does VAT memory outweigh the gains?

## Resources

[14 · GPU Resident Drawer](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/in-urp/reduce-draw-calls-urp/reduce-rendering-work-on-cpu/gpu-resident-drawer) · [16 · Graphics.RenderMeshIndirect](https://docs.unity.com/en-us/engine/7000.0/script-reference/unityengine/graphics/rendermeshindirect) · [18 · CullingGroup](https://docs.unity.com/en-us/engine/7000.0/manual/cameras/occlusion-culling/culling-group-api/api) · [19 · Animated Crowd Rendering](https://developer.nvidia.com/gpugems/gpugems3/part-i-geometry/chapter-2-animated-crowd-rendering)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
