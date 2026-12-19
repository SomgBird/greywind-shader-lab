# 09. Stone, Marble and Clouds

[Retro CGI and Bryce](../COURSE.md) · 3 h · HLSL + Graph<br>
Suggested preparation — [03](../Lessons/03_Masks.md) · [04](../Lessons/04_Sampling.md)

**How can you obtain three different materials from a single noise field without losing the pattern at a distance?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/02_RetroCGI/09_SurfaceLab/Scenes/SurfaceLab.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Octaves have frequency and amplitude. In fBm, several noise scales are summed. Input coordinate distortion bends layers even before sampling. Fine details falling between pixels can flicker. A baked texture trades computational load for memory and sampling costs.

## Starting scene

Slab, sphere, and cloud plane. A deterministic baseline noise field, a test texture, and a baking utility for a selected coordinate range are available.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:25 | Compare a single field in UV, local, and world coordinates. Change the object scale and describe the change in vein size. |
| 0:25–1:20 | Write an accumulation function for 1, 3, and 6 octaves. Output the contribution of each octave. Add distortion and compare regular and ridge shapes. |
| 1:20–2:15 | Connect the function to the graph. Configure color ranges for slate, marble, and clouds. Limit the contribution of fine octaves by screen scale. |
| 2:15–3:00 | Capture the same pass for live noise and its baked counterpart. Compare time, memory, artifacts on repetition, and motion stability. |

## Check your result

- [ ] For a fixed set of coordinates and time, re-sampling is reproducible. Check the mask range with one and six layers.
- [ ] Large shapes are preserved upon removal. Changing the distortion parameter bends veins without shifting the entire texture.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Three samples, an octave contribution map, and a cost table for two implementations.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

Which octave will first stop fitting into a screen pixel?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The pattern drifts when moving the model. Output coordinates before distortion and check their binding.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

What data is efficient to bake for an entire island, and what should change over time?

## Resources

[01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [02 · Shader Graph and shader code](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/class-shader-importer) · [08 · Liquid Dunes](https://www.reddit.com/r/retrocgi/comments/vxkopa/)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
