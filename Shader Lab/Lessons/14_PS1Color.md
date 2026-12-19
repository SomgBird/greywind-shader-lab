# 14. Virtual Resolution and Color

[PS1 and PS2](../COURSE.md) · 3 h · Graph + HLSL<br>
Suggested preparation — [04](../Lessons/04_Sampling.md) · [08](../Lessons/08_Screen.md) · [13](../Lessons/13_PS1Geometry.md)

**Why can two frames of the same low resolution have completely different textures?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/03_Console/14_PS1Color/Scenes/PS1Color.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Buffer size defines the image grid. Point filtering determines interpolation between samples. Quantization sets the number of color levels. The Bayer matrix spatially distributes the error. Encoded and linear spaces distribute steps in shadows differently.

## Starting scene

Dark tunnel, smooth gradient, path pointer, UI with small text. Target buffer and screen output are prepared. There are two window size tests.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:25 | Render the world at 320 × 180 and upscale by 6x to 1920 × 1080. Define fields for non-multiple windows. Test material and buffer filtering separately. |
| 0:25–1:10 | Compare 8 and 5 bits per channel. Implement ordered dithering 4 × 4 with an index in the virtual pixel coordinates. |
| 1:10–2:15 | Connect the function in the full-screen effect graph. Verify the order of tone mapping, color transformation, quantization, and UI output. |
| 2:15–3:00 | Walk through the dark section with camera rotation. Toggle the grid, quantization, and noise separately. Save the game and demo presets. |

## Check your result

- [ ] At five bits at the quantization point, one channel has a maximum of 32 levels. The pattern period equals four virtual pixels along each axis.
- [ ] When tilting the camera, the pattern stays locked to the screen grid. The UI preserves the Baseline resolution; the frame is not stretched.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Preset table, gradient fragment, and a frame with a readable UI.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

At which step does the color first become discrete?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The checkerboard grid changes scale when the window changes. Check which resolution is substituted into the index calculation.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

How can you keep soft fog in a frame with a limited palette?

## Resources

[06 · Full Screen Pass](https://docs.unity.com/en-us/engine/7000.0/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass) · [07 · Custom render pass workflow](https://docs.unity.com/en-us/engine/7000.0/manual/render-pipelines/universal-render-pipeline/customizing-urp/custom-rendering-pass-workflow-in-urp) · [10 · PlayStation 1 Affine Texture Mapping in Shader Code](https://danielilett.com/2021-11-06-tut5-21-ps1-affine-textures/)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
