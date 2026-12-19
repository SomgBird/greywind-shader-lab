# 15. An Early 2000s Forest

[PS1 and PS2](../COURSE.md) · 3 h · Graph + HLSL<br>
Suggested preparation — [05](../Lessons/05_Lighting.md) · [06](../Lessons/06_Passes.md) · [08](../Lessons/08_Screen.md) · [14](../Lessons/14_PS1Color.md)

**How can you achieve the softness of early console 3D graphics without losing the shape of rocks and the player's silhouette?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/03_Console/15_PS2Grove/Scenes/PS2Grove.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

The chosen stylization is characterized by stable perspective, limited detail, and pre-baked lighting and shadows. Vertex color changes along with mesh density. Overlaid transparent layers and glow can hide depth. A specific artistic solution is reproduced here.

## Starting scene

A forest slope in the same geometry as in the comparative PS1 frame, a stone arch, a waterfall, the hero, and two fog cards. There is baked lighting and a simple version without it.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:30 | Restore normal positions and perspective UVs. Compare soft filtering and point sampling on the path without changing the lighting. |
| 0:30–1:20 | In the graph, mix baked shadowing and vertex color. Verify that shadowing is not multiplied twice. Light the moving character separately. |
| 1:20–2:20 | Move a compact specular highlight based on view direction to HLSL. Add splash layers, then separately enable a weak glow for bright areas. |
| 2:20–3:00 | Record the same jump in PS1, PS2, and PS2 without post-processing. Name three factors that preserve the style in the latter version. |

## Check your result

- [ ] Switching the profile disables snapping, affine interpolation, and low resolution. Movement parameters match.
- [ ] The next ledge is visible through the splashes. The character's legs are visible in the shadow. Turning off the glow does not destroy the character of the lighting.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

A series of identical jumps, the Baseline profile, and two simplifications indicating the losses.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

What distinguishes the frame from PS1 when the glow is turned off?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The trunks became almost black. Check the baked shadow in the texture, vertex color, and material occlusion separately.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

Which parts of the image should be preserved in the matte Greywind forest?

## Resources

[04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction) · [11 · PlayStation 2](https://www.copetti.org/writings/consoles/playstation-2/)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
