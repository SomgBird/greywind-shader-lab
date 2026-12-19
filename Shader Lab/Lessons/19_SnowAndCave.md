# 19. Snow and an Underground Passage

[Greywind Environments](../COURSE.md) · 4 h · Graph + C#<br>
Suggested preparation — [05](../Lessons/05_Lighting.md) · [08](../Lessons/08_Screen.md) · [16](../Lessons/16_RockMoss.md) · [17](../Lessons/17_ForestPath.md)

**How can you transition the player from a cold sunny pass into a cave and back without brightness jumps?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/04_Greywind/19_SnowAndCave/Scenes/SnowAndCave.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Slope and height provide the Baseline snow distribution, while enclosed areas require additional masks. Static rock receives baked light and shadow. The character needs probes or coordinated alternative lighting. State blending by position is stable when stopping and turning.

## Starting scene

Short pass, overhang, enclosed tunnel with two exits, and a moving mannequin. There are lightmaps, test probes, standard light for fallback mode, and two influence areas.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:30 | Compare snow on the peak, slope, and under the overhang. Transfer familiar surface masks to the new mesh. Define a manual precipitation ban. |
| 0:30–1:40 | Blend snow with open rock. Configure cool shadow, compare the hero material on probes and under a single constant light. |
| 1:40–3:00 | Smoothly change environment color and haze density based on position along the route. Check area intersections and the individual influence of the camera and the hero. |
| 3:00–4:00 | Walk in both directions, stop at the boundary, and turn around. Repeat with the camera at the wall. Record two entrances at a fixed exposure. |

## Check your result

- [ ] At the same position on the main path, the blending coefficients are identical in both directions. A manual mask applies under the overhang.
- [ ] The hero's feet are visible in the shadow, the exit is recognizable from the inside. The rock and moving character are coordinated by light at the boundary.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

Seamless transition pass–cave and paired frames at entry and exit.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

Should a single point on the path look different after turning in place?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The world brightens prematurely. Output the area weights and check which position controls the transition when the camera approaches the wall.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

How can you continue the transition between areas after they are separated into different scenes?

## Resources

[04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
