# 03. The Tidal Zone

[Graphics Fundamentals](../COURSE.md) · 2 h · Hybrid<br>
Suggested preparation — [01](../Lessons/01_FirstFrame.md) · [02](../Lessons/02_Spaces.md)

**How can an artist independently change the water level and the wet band width?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/01_Foundations/03_Masks/Scenes/Masks.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

The mask is a scalar field. The threshold defines the boundary, smoothstep controls the transition, saturate clamps the value, and lerp blends two states. It is convenient to store heights in meters. The smooth transition width must remain positive.

## Starting scene

A sea wall with divisions every 0.25 m, an inclined plate, and a movable water plane. Sliders change the level, band thickness, and edge softness.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:15 | Draw the mask profile vertically. Specify values below water, at the shoreline, in the band, and above it. |
| 0:15–0:50 | Compose the band from two transitions in HLSL. Add safe behavior for zero softness and output the grayscale gradations. |
| 0:50–1:30 | Build the equivalent using nodes. Verify the code, control values, and GPU time. Connect TideBand.hlsl via Custom Function and leave the color blending in the graph. |
| 1:30–2:00 | Link C# to the water level. Move the entire pair of objects together and then only the wall. Explain the results. |

## Check your result

- [ ] When moving the rock and the level to the same height, the values at the corresponding points match. At zero softness, the output is finite.
- [ ] Changing the width does not shift the reference point. Nodes, pure HLSL, and the hybrid approach yield a consistent mask.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Working sliders, a table of four heights, and one reusable node.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

Where will the waterline be in the local coordinate system after the sea rises?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The entire wall is wet. Output two transitions on different channels and compare the order of thresholds and units.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

How can you apply these same parameters to a riverbank with varying height?

## Resources

[01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [02 · Shader Graph and shader code](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/class-shader-importer) · [04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
