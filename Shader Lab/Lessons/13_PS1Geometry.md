# 13. Vertex Jitter and UVs

[PS1 and PS2](../COURSE.md) · 3 h · HLSL + Graph<br>
Suggested preparation — [02](../Lessons/02_Spaces.md) · [04](../Lessons/04_Sampling.md) · [06](../Lessons/06_Passes.md)

**Why does the texture warp diagonally on a slanted wall, even if the vertices are stationary?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/03_Console/13_PS1Geometry/Scenes/PS1Geometry.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Perspective interpolation accounts for vertex w. Affine provides linear change across the screen. Vertex snapping to a virtual grid is a separate operation performed after division by w. To restore the clip position, you must preserve the original depth and w. Objects near the near plane require a separate check.

## Starting scene

A slanted floor made of two triangles, its fractional copy, a protrusion, and a UV grid. The slider changes the screen grid, and a separate toggle changes the interpolation method. The jump repeats via recording.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:20 | Check standard perspective sampling. Predict the line positions and mark the diagonal on both grid variants. |
| 0:20–1:15 | Quantize vertex screen coordinates in HLSL. Separately check snapping strength, position relative to the camera, and depth preservation. |
| 1:15–2:15 | Compare noperspective on the supported API by passing UVs multiplied by w and dividing by the interpolated w. In Graph, check the available custom interpolator. |
| 2:15–3:00 | Capture four combinations of the two toggles. Repeat five jumps, overlay the collider projection, and tune the gameplay strength of the effect. |

## Check your result

- [ ] With zero snapping and correct UVs, the result matches the Baseline. Changing the visual grid does not shift contact points during playback.
- [ ] Distortion is visible on the sparse mesh when snapping is disabled. The student separates it from contour jitter and compares it with a dense mesh.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

A matrix of four frames and a recording of the edge discrepancy with the collider.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

What artifact is visible on the surface with a constant color?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

Long spikes appear near the near plane. Check w before division and the handling of vertices behind the camera.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

On which coastal objects can snapping be increased without compromising jumps?

## Resources

[01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [10 · PlayStation 1 Affine Texture Mapping in Shader Code](https://danielilett.com/2021-11-06-tut5-21-ps1-affine-textures/) · [21 · PlayStation](https://www.copetti.org/writings/consoles/playstation/)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
