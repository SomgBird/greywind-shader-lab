# 06. Foliage, Depth and Shadows

[Graphics Fundamentals](../COURSE.md) · 3 h · ShaderLab + Graph<br>
Suggested preparation — [04](../Lessons/04_Sampling.md) · [05](../Lessons/05_Lighting.md)

**Why is the branch silhouette detailed on screen, while its shadow is rectangular?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/01_Foundations/06_Passes/Scenes/Passes.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Fragment clipping changes coverage, blending changes color. Depth writing, depth testing, queue order, and side selection are independent. The color pass, ShadowCaster, and depth passes can use different programs. The stencil stores discrete pixel attributes.

## Starting scene

Two intersecting pine needles, an illuminated area, a transparent veil, and an opening mask. The test scene profile requests the depth texture and, if necessary, normals.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:30 | Draw the expected rendering order. Change ZWrite, ZTest, Cull, and Blend one by one in a separate copy of the material. |
| 0:30–1:20 | Implement a common alpha threshold for the main pass and ShadowCaster. Map DepthOnly and DepthNormals to the actually called passes. |
| 1:20–2:15 | Configure Alpha Clipping in the Graph. Compare the threshold, shadow, depth, and generated passes. Measure overlapping layers. |
| 2:15–3:00 | Limit the debug coloring of the opening with the stencil mask on the dedicated test scene. Compare with the mask from the texture and revert to the Baseline profile. |

## Check your result

- [ ] The threshold in all involved passes is taken from a single property. Switching between two values changes the coverage consistently.
- [ ] Light passes through the gaps. The haze is hidden behind the near stone. The missing pass in the frame is explained by the render settings.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Capture of the color buffer, depth, and shadow for one viewpoint and a state table.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

Which pass sees the light source when building the shadow map?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The depth looks solid. Check where the depth texture was obtained from and if the same clip was applied during its creation.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

Why does sorting two transparent cards not always fix intersections?

## Resources

[01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [03 · Frame Debugger](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger) · [06 · Full Screen Pass](https://docs.unity.com/en-us/engine/7000.0/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
