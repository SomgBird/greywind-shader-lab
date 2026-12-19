# 02. Coordinates and Normals

[Graphics Fundamentals](../COURSE.md) · 2.5 h · HLSL + Graph<br>
Suggested preparation — [01](../Lessons/01_FirstFrame.md)

**How can you keep snow on the top side of a rock when the model is rotated and scaled?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/01_Foundations/02_Spaces/Scenes/Spaces.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Translation affects positions. Directions use only the linear part of the transform. For normals with non-uniform scaling, the inverse transpose matrix and normalization are required. After projection, division by w yields normalized coordinates. The sign of the dot product determines the side, and the cross product defines the perpendicular.

## Starting scene

Two slate wedges and coordinate axes. One wedge is scaled along the axes in a 1:2:0.5 ratio. Buttons change the mesh tilt, camera position, and water height.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:25 | Mark the vertex path Object → World → View → Clip → NDC. Show position and normal using different output modes. |
| 0:25–1:10 | Build the top mask based on the world normal in HLSL. Compare it with the local normal and an intentionally incorrect transformation of the direction as position. |
| 1:10–1:55 | Build the equivalent in Shader Graph. Compare the generated transformations and the cost on the wedge grid. Move the shared orientation calculation into a small function. |
| 1:55–2:30 | Rotate the camera, then the wedge. Calculate the tangent direction based on two points and check its orthogonality to the transformed normal. |

## Check your result

- [ ] For surfaces with normals facing up, sideways, and down, the dot product with the vertical is close to 1, 0, and −1. The normal is perpendicular to the tangent.
- [ ] When the camera moves, the boundary does not crawl. When flipped, the mask moves to the new top side.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Four types of coordinates, a pair of frames during scaling, and a working node for the upward-facing mask.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

Can an object's translation rotate the normal?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The color jumps from black to white. Check the mapping of the −1 to 1 range into the visible interval and normalization after interpolation.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

Which coordinate system should be chosen for scratches on a moving rock and for the tide?

## Resources

[01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [02 · Shader Graph and shader code](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/class-shader-importer)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
