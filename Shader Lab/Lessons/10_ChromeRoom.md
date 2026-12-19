# 10. Lighting for Product CGI

[Retro CGI and Bryce](../COURSE.md) · 3.5 h · Hybrid<br>
Suggested preparation — [05](../Lessons/05_Lighting.md) · [06](../Lessons/06_Passes.md) · [09](../Lessons/09_SurfaceLab.md)

**How will the viewer distinguish between chrome, plastic, marble, and glass on identical shapes?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/02_RetroCGI/10_ChromeRoom/Scenes/ChromeRoom.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Reflection depends on the view direction and the normal. The environment map stores directions from a single point and produces parallax errors when moving. The refractive index determines ray deviation, while screen-space approximation is limited by the available color buffer. The shape of the highlight reveals the size of the light source.

## Starting scene

A studio with four identical spheres, a matte floor, contrasting bright panels, and a local reflection cutout. Striped targets are placed in the center of the frame and at the boundary.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:30 | Capture silhouettes without highlights. Set up key, fill, and rim lighting, then lock the exposure. |
| 0:30–1:35 | Compare metallic and dielectric responses. Set up chrome and plastic with the same shape, changing only the roughness. |
| 1:35–2:45 | Combine marble with lighting. For glass, compare environment sampling and screen color shift. Check the grazing angle and screen edges. |
| 2:45–3:30 | Move one sphere toward the wall. Compare reflection, contact shadow, and the disappearance of the target behind the screen edge. Prepare a 10-second rotation. |

## Check your result

- [ ] All four samples use one mesh. Camera rotation preserves the position of the object and lighting. The mode without screen sampling does not require its input.
- [ ] Materials are distinguishable without labels. The student explains which object is missing from the reflection or refraction and why.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

A still life, four labeled materials, and a frame demonstrating a reflection error.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

Where does part of the room appear in the reflection that is not currently on the screen?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

Glass produces a black outline. Check UVs outside the screen and the presence of opaque color at the time of sampling.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

Why can't the reflection parallax be fixed by simply increasing the resolution of the cubemap?

## Resources

[04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction) · [08 · Liquid Dunes](https://www.reddit.com/r/retrocgi/comments/vxkopa/) · [24 · r/RetroCGI](https://www.reddit.com/r/retrocgi/) · [25 · r/Bryce3D](https://www.reddit.com/r/Bryce3D/)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
