# 01. From Mesh to Pixel

[Graphics Fundamentals](../COURSE.md) · 2 h · HLSL + Graph<br>
Suggested preparation — [00 · Calibration](../BOOTSTRAP.md)

**Why does the color inside the triangle change smoothly, even though only three colors are recorded in the mesh?**

## Getting started

[Scene guide](../Assets/Course/01_Foundations/01_FirstFrame/Lesson.md) · 1/2 — Baseline and Experiment, M — RGB or NoColor, C — both objects or one at a time, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub.

Open `Assets/Course/01_Foundations/01_FirstFrame/Scenes/FirstFrame.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

The CPU sends a draw command. The vertex function calculates the vertex position in clip space. The rasterizer determines coverage and interpolates attributes. The fragment function outputs a color, which then undergoes testing and blending. The material defines the data for a specific shader usage.

## Starting scene

A triangle with red, green, and blue vertices lies in a plane parallel to the screen. Nearby is the same mesh without colors, and a camera without post-processing. There is a white Unlit shader and an empty graph.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:20 | Predict the color of the centroid and each vertex. Find the material, mesh, and draw command in the Frame Debugger. |
| 0:20–0:55 | Describe Properties, SubShader, Pass, input attributes, and the interpolator. Pass COLOR through the vertices and multiply by the material tint. |
| 0:55–1:30 | Repeat with Vertex Color in the Unlit graph. In the generated code, find the attribute read, the multiplication, and the required pass. In one build, compare the time of two variants over a series of frames. |
| 1:30–2:00 | Replace the mesh, change only one color, and repeat the experiment. Separate the linear result of the fragment function from the encoded color on the monitor. |

## Check your result

- [ ] Verify the presence of three different colors and the same vertex depth. At the centroid, the linear RGB before output is close to (1/3, 1/3, 1/3) with a white tint.
- [ ] Hide objects one by one and map the visible triangle to the frame event. Record the difference as is if it is below the measurement variance.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Two matching gradients, a draw call capture, and a diagram tracing one attribute through the pipeline.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

What can the interpolator do if the fragment function doesn't know the vertex coordinates at all?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

Everything is white. Ensure that the selected mesh has a color field and its value reaches the fragment function.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

How can one material define different colors for stones without copying the material?

## Resources

[01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [02 · Shader Graph and shader code](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/class-shader-importer) · [03 · Frame Debugger](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
