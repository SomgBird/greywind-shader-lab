# 08. A Full-Screen Pass

[Graphics Fundamentals](../COURSE.md) · 3 h · Graph + HLSL + C#<br>
Suggested preparation — [02](../Lessons/02_Spaces.md) · [04](../Lessons/04_Sampling.md) · [06](../Lessons/06_Passes.md)

**What resources are needed to display depth and what is the cost of copying the entire frame?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/01_Foundations/08_Screen/Scenes/Screen.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

A Full Screen pass works with already formed buffers. Hardware depth is usually non-linear. Depth direction depends on the API. The insertion point determines whether transparency, tone mapping, and the UI are included in the effect. Render Graph describes read and write dependencies.

## Starting scene

The camera looks at three depth markers along the optical axis and a transparent waterfall. There is an isolated Renderer, a Baseline frame switcher, and a ScriptableRendererFeature template.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:30 | Predict the depth of the markers at 2, 10, and 50 m. In HLSL, apply URP tools for linear depth and compare it with the raw buffer. |
| 0:30–1:20 | Build a Full Screen Pass with a graph. Show the fog mask and its blending with the Baseline color. Verify the result before and after transparency. |
| 1:20–2:20 | Deconstruct RecordRenderGraph in the prepared template. For blending, separate the source and destination, declare the actual resources, and exclude utility cameras. |
| 2:20–3:00 | Leave only one depth display. Remove the unnecessary color input and compare events and frame time. Check if the buffer is needed by another effect. |

## Check your result

- [ ] Compare linear depth with the marker coordinate along the camera axis. Changing the window size does not break UV mapping.
- [ ] Disabling returns the Baseline frame. For each color copy, a consumer is specified or its disappearance is shown.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

A buffer diagram and two frame captures with different input requirements.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

What input is needed for a gray depth image if the Baseline color is not used?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

Black screen. Check the input availability point, the result destination, and the attempt to simultaneously read and write the same texture.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

Where to place PS1 quantization so it doesn't ruin text rendering?

## Resources

[03 · Frame Debugger](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger) · [06 · Full Screen Pass](https://docs.unity.com/en-us/engine/7000.0/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass) · [07 · Custom render pass workflow](https://docs.unity.com/en-us/engine/7000.0/manual/render-pipelines/universal-render-pipeline/customizing-urp/custom-rendering-pass-workflow-in-urp)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
