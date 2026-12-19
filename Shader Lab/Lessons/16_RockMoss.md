# 16. Moss on a Coastal Ledge

[Greywind Environments](../COURSE.md) · 3 h · Graph + HLSL<br>
Suggested preparation — [02](../Lessons/02_Spaces.md) · [03](../Lessons/03_Masks.md) · [04](../Lessons/04_Sampling.md) · [05](../Lessons/05_Lighting.md)

**How can you place moss on stone shelves while preserving a clear landing boundary?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/04_Greywind/16_RockMoss/Scenes/RockMoss.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

The world normal describes the slope, and height above water defines the tide zone. A manual mask limits the procedural coating. Triplanar projection blends three samples with weights based on the absolute value of the normal component. For normal maps, directions from the three bases must be brought into a single space.

## Starting scene

Three rotated slate ledges, an overhang, a movable water level, and a jump camera. The red channel allows moss, the green channel sets local humidity. For the short path, there is a ready-made noise texture.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:20 | Make a prediction for each face. Compare the stone by the sea and the copy on the slope. Check the manual moss prohibition. |
| 0:20–0:55 | Show the dot product of the normal with the vertical before and after the micro-relief. Choose a signal for a stable boundary of large patches. |
| 0:55–1:40 | Separate slope, height, and manual editing by channels. Assemble the mask in the graph and move the repeating part into a function. |
| 1:40–2:25 | Blend color and roughness. On the wall, compare UV and triplanar projection. Add large variation and evaluate the number of samples. |
| 2:25–3:00 | Walk around the stone from below, cross the ravine, and repeat the jump. Simplify the distant material and compare frames at the transition boundary. |

## Check your result

- [ ] At R = 0, there is no moss. On the bottom face, the mask is zeroed. The sum of normalized projection weights is close to one on the test normals.
- [ ] At the junction of ground and cliff, there is no noticeable seam. A false platform does not appear. Changing the water level affects the wet zone.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Masks by channels, near and far variants, three ledge viewpoints.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

On which face is moss impossible even at maximum humidity?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

Moss repeats every scratch. Compare the geometric normal and the normal with micro-relief before calculating the slope.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

How can you replace moss with snow on a new mesh, preserving two masks and changing the third?

## Resources

[01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
