# 11. Landscape Depth in Bryce

[Retro CGI and Bryce](../COURSE.md) · 3.5 h · Hybrid<br>
Suggested preparation — [05](../Lessons/05_Lighting.md) · [08](../Lessons/08_Screen.md) · [09](../Lessons/09_SurfaceLab.md)

**How can you separate the distant cape from the near one without losing the expressiveness of the sky?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/02_RetroCGI/11_IslandSky/Scenes/IslandSky.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Aerial perspective reduces contrast as optical thickness increases. For a homogeneous medium, transmittance decays exponentially with distance. Height approximation allows keeping a clear peak above a dense haze. The view direction sets the sky color and sun height.

## Starting scene

Three terrain belts, a lighthouse in the middle ground, two cloud layers, and a gradient background. Cameras are available at the water and on the pass. One color landmark stands at two distances.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:30 | Analyze the composition of A Distant Island Approaches and arrange the islands by depth. Separate silhouettes without using the fog effect. |
| 0:30–1:30 | Assemble a gradient, sun, and cloud layers with different speeds in the Graph. Match the direction of the disk and shadows. |
| 1:30–2:40 | Implement the transmittance function. Compare linear, exponential, and height haze without applying fog twice. Check the transition at the horizon. |
| 2:40–3:30 | Save three versions of the same view with only density changes. Choose the profile where the lighthouse remains recognizable and test it at height. |

## Check your result

- [ ] At zero density, the path is transparent. For positive homogeneous density, transmittance does not increase with distance and remains within 0–1.
- [ ] The transition at the horizon is continuous. The distant ridge is separated by color, while the nearest area retains contrast.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

A triptych, a diagram of the depth layers, and a recording of the climb from the water to the summit.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

What depth cues would remain if all rocks had the same color?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The near tree is paler than the distant one. Check length units, depth sign, and repeated blending with the environment color.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

How can you make the same fog on the rocks, water surface, and background across different passes?

## Resources

[06 · Full Screen Pass](https://docs.unity.com/en-us/engine/7000.0/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass) · [08 · Liquid Dunes](https://www.reddit.com/r/retrocgi/comments/vxkopa/) · [09 · A Distant Island Approaches](https://www.reddit.com/r/Bryce3D/comments/1bskcto/) · [22 · It's been a little while](https://www.reddit.com/r/Bryce3D/comments/1kv4dig/)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
