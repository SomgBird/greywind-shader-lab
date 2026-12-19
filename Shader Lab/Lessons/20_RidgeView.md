# 20. Forest to the Horizon

[Large World Sections](../COURSE.md) · 3 h · Graph + C#<br>
Suggested preparation — [04](../Lessons/04_Sampling.md) · [08](../Lessons/08_Screen.md) · [17](../Lessons/17_ForestPath.md) · [19](../Lessons/19_SnowAndCave.md)

**How can you preserve a recognizable forest and a distant waterfall from the summit without rendering every branch?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/05_OpenWorld/20_RidgeView/Scenes/RidgeView.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Projection size depends on object dimensions, depth, and field of view. Geometric LOD reduces mesh detail, while material simplification reduces pixel cost. An impostor replaces volume with an image and limits suitable viewing angles. Fog hides differences but does not remove draw calls by itself.

## Starting scene

Three coastal planes with a group of trees and a separate lighthouse. Mesh variants, simplified materials, and a normal atlas are provided. There is a view from the summit and movement from the forest diagonally.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:25 | Evaluate the tree height in pixels at three distances. Change the FOV and compare a fixed distance with the relative size on the screen. |
| 0:25–1:20 | Disable material switching. Select mesh levels by silhouette, check shadows and collider invariance. Then fix the mesh and simplify only the shader. |
| 1:20–2:20 | Replace the distant grove with a group of silhouettes or an impostor. Check the angle change during ascent and the moment the simplified shadow appears. |
| 2:20–3:00 | Compare four combinations of mesh and material detail in the forest and on the summit. Keep the cheapest acceptable option for each plane. |

## Check your result

- [ ] When visual levels change, the number and position of game colliders remain constant. For extreme distances, the expected level is selected.
- [ ] During ascent, the lighthouse does not disappear, and the grove does not flip into a noticeable plane. Quality changes are explained by frame and time.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

A 2 × 2 matrix for two cameras and a recording of the transition from needles to the distant silhouette.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

Why does the same threshold in meters yield different tree sizes on two cameras?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The transition is too noticeable. First check the average brightness and silhouette, then the distance and blending method.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

Which objects should remain as landmarks outside the loaded game segment?

## Resources

[05 · Mipmap streaming](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/textures/texture-loading/texture-streaming/introduction) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group) · [13 · Rendering optimization](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/reduce-draw-calls/optimizing-draw-calls-choose-method)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
