# 18. Sea, Stream and Waterfall

[Greywind Environments](../COURSE.md) · 5 h · Graph + HLSL<br>
Suggested preparation — [04](../Lessons/04_Sampling.md) · [06](../Lessons/06_Passes.md) · [08](../Lessons/08_Screen.md) · [16](../Lessons/16_RockMoss.md)

**How can you make three types of water part of one terrain while showing the flow direction?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/04_Greywind/18_FallsDivide/Scenes/FallsDivide.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

For the sea, the horizon is important; for the stream, consistent UV orientation along the bed; for falling water, stretching and jet breakup. Depth behind a transparent fragment often describes the nearest opaque surface. A manual shoreline mask helps where screen data is insufficient.

## Starting scene

The section from the stream's rapids to the waterfall and sea, a quiet backwater, two rocks in the water, and a bridge. A flow map with direction testing, a shoreline map, and a simple ocean profile are prepared.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:40 | Define common colors and individual speed parameters. Check the sign of flow vectors on bends with arrows and a moving pattern. |
| 0:40–2:05 | Create one material family in the graph. Align wave normals with the distant sea. For the stream, compare one motion phase and two with an offset. |
| 2:05–3:50 | Move the contact mask to HLSL. Compare foam from depth difference and from a manual map. Add jets and splashes with different speeds to the waterfall. |
| 3:50–5:00 | Walk over and under the bridge. Disable splashes, reflection, and screen depth one by one. Evaluate the cost and find a safe option for the distant view. |

## Check your result

- [ ] Fixed time reproduces the pattern. In the absence of reliable depth, the provided option without false foam is used.
- [ ] At the junction of the stream and the fall, the flow does not change direction without reason. The jump point is visible through the splashes; there is no white strip on the horizon.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Three water materials and a recording of the fork traversal from different heights.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

What surface is recorded in the depth if there are transparent splashes over the sea?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

A gap appears behind the transparent jet. Check face normals, sorting, and buffer content before the transparent pass.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

What will remain common when moving this water to a mirrored landscape?

## Resources

[06 · Full Screen Pass](https://docs.unity.com/en-us/engine/7000.0/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass) · [07 · Custom render pass workflow](https://docs.unity.com/en-us/engine/7000.0/manual/render-pipelines/universal-render-pipeline/customizing-urp/custom-rendering-pass-workflow-in-urp) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
