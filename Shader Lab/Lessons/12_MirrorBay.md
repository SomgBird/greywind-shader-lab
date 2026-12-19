# 12. The Flooded Observatory

[Retro CGI and Bryce](../COURSE.md) · 4 h · Graph + HLSL + C#<br>
Suggested preparation — [08](../Lessons/08_Screen.md) · [10](../Lessons/10_ChromeRoom.md) · [11](../Lessons/11_IslandSky.md)

**How can you preserve the character of a static prerender when the camera passes over water?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/02_RetroCGI/12_MirrorBay/Scenes/MirrorBay.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Two moving normals produce different ripple scales. Reflection weight increases at grazing angles. The difference in aligned depths allows estimating water thickness along the camera. Planar reflection is more accurate than a local probe for a flat surface and requires additional rendering.

## Starting scene

Original islands, flooded dome, mirror part, flat water, and a 15-second trajectory. The author provides a toggleable mirror camera test scene with clipping and recursion exclusion.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:35 | Analyze the light path and terrain repetition in Liquid Dunes. Assemble a static composition without ripples. Align the reflection with the dome base. |
| 0:35–1:45 | Combine large and small ripples, depth color, and angular reflection. Limit high frequencies at a distance and check the shoreline. |
| 1:45–3:10 | On the same path, toggle the cubemap and planar reflection. Record the total frame time with the second camera, then reduce its resolution. |
| 3:10–4:00 | Record the flyover and reference frame with color correction disabled. Move one object to the water and describe which reflections will need to be updated. |

## Check your result

- [ ] When the additional camera is disabled, its calls disappear. Check for the absence of recursion and resource recreation upon resolution change.
- [ ] The reflection does not flip when turning, the sea meets the sky, and waves maintain their scale. The comparison covers the full frame.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Cover of a hypothetical 1997 disc, flyover, and justification for the reflection choice.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

Will the dome base align with its reflection when moving towards it?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

Foam appears in the sky. Check the far depth, background, difference sign, and sampling before rendering transparent water.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

Which part of this water should be moved to the calm Greywind bay?

## Resources

[06 · Full Screen Pass](https://docs.unity.com/en-us/engine/7000.0/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass) · [07 · Custom render pass workflow](https://docs.unity.com/en-us/engine/7000.0/manual/render-pipelines/universal-render-pipeline/customizing-urp/custom-rendering-pass-workflow-in-urp) · [08 · Liquid Dunes](https://www.reddit.com/r/retrocgi/comments/vxkopa/)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
