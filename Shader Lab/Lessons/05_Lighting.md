# 05. Dry and Wet Slate

[Graphics Fundamentals](../COURSE.md) · 3 h · HLSL + Graph<br>
Suggested preparation — [02](../Lessons/02_Spaces.md) · [03](../Lessons/03_Masks.md) · [04](../Lessons/04_Sampling.md)

**Why does one material look like stone and another like plastic with the same texture?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/01_Foundations/05_Lighting/Scenes/Lighting.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Lambert defines the dependence of diffuse response on the angle. Gouraud shading calculates lighting at vertices and interpolates the result. In the Blinn-Phong model, the shape of the specular highlight is determined by the angle between the normal and the half-vector. Fresnel links reflection to the viewing direction. URP Lit serves as a physically based reference.

## Starting scene

Two spheres of different densities, a slate slab, one point light source, an environment map. The tide level is set by a ready-made parameter.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:30 | Compare albedo without light, direct diffuse contribution, and sky lighting. Verify the orientation of light and view vectors. |
| 0:30–1:25 | Move the light calculation from the vertex to the fragment. Compare the movement of a narrow highlight on a sparse and dense mesh. |
| 1:25–2:20 | Assemble wet slate in the Graph, connect a shared angular function via HLSL. Study its call in the code, compare it with the standard Lit, and take measurements. |
| 2:20–3:00 | Configure two states of the same rock. Separate the display modes for the diffuse part, highlight, and reflection. Verify the stone in shadow. |

## Check your result

- [ ] When the normal turns away from the source, the direct Lambert contribution drops to zero. When reflection is disabled, the diffuse component remains.
- [ ] The highlight changes as the camera moves, while the stone pattern remains in place. The student explains the difference between Blinn and the reflection model.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Three lighting modes and a short flyby of the stone with a fixed source.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

Which part of the color should change with stationary light and camera rotation?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The surface glows in the shadow. Sequentially disable the sky contribution, direct light, and reflection, and verify the shadowing of each.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

Which part of the model is needed for matte rock in a forest, and which would be useful for chrome?

## Resources

[01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
