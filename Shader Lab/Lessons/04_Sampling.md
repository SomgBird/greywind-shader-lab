# 04. Why the Trail Shimmers

[Graphics Fundamentals](../COURSE.md) · 2.5 h · HLSL + Graph<br>
Suggested preparation — [02](../Lessons/02_Spaces.md) · [03](../Lessons/03_Masks.md)

**How can you preserve sharpness at the feet and remove flickering of stone debris in the distance?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/01_Foundations/04_Sampling/Scenes/Sampling.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

UVs define sampling coordinates. Screen derivatives ddx and ddy evaluate the change in value between adjacent fragments. fwidth helps tune the smoothing width of a procedural stripe. Mip levels reduce detail frequency. Color maps and linear data require different import settings.

## Starting scene

A long pavement with a checkerboard pattern, next to a gravel and normal stripe. Two identical paths at a small angle. Copies of textures with different import settings are prepared.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:25 | Analyze UV scale and texel density. Compare point, bilinear, and trilinear filtering at the same mip levels. |
| 0:25–1:05 | Output line density in HLSL and smooth the procedural grid via fwidth. Check for sharp transitions when distance changes. |
| 1:05–1:50 | Repeat the sampling in Graph and compare the generated code. Enable anisotropy as a separate Experiment. Measure the cost on the same frame. |
| 1:50–2:30 | Test one map as sRGB and as data. Analyze the tangent, bitangent, normal basis on a mirrored UV island and connect normals correctly. |

## Check your result

- [ ] Check import flags and the presence of a mip chain on the path texture. In a numerical mask, 0.5 should remain around 0.5 after sampling.
- [ ] Narrow lines in the distance do not form moving wide stripes. The light direction on the mirrored island is aligned with neighbors.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Three short paths and an import settings table for color, mask, and normal.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

Which UV area falls into a single pixel at the horizon?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The mask became darker. Check if sRGB decoding is being applied to data.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

Which settings will change for an intentionally pixelated PS1 wall?

## Resources

[01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [02 · Shader Graph and shader code](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/class-shader-importer) · [05 · Mipmap streaming](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/textures/texture-loading/texture-streaming/introduction)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
