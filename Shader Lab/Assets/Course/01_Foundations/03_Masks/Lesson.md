# L03 · The Tidal Zone

[Worksheet](../../../../Lessons/03_Masks.md) · [Study workflow](../../../../STUDY.md) · 2 h · Preparation L01 and L02

Open [Masks.unity](Scenes/Masks.unity) directly or choose **L03 → Enter** in the Hub. Press Play, then **R**. Predict which edge moves when you halve the band width. What should happen to a painted spot on the wall if you raise both the wall and the sea?

## 0:00–0:15 · Read the gauge

The left **Sea wall** moves vertically. The **Inclined plate** stays fixed. Long ticks mark whole meters and short ticks divide each meter into quarters. **Water** is a thin slab whose top face is the reference height. In Baseline, **Upper edge** marks where the upper transition starts and **Softness** shows its length. Look along the wall from C0. Use C1 to see why measuring along the plate gives a different distance.

| Control | Effect |
| --- | --- |
| Level | World Y of the water surface, −0.75 to +0.50 m. Reset gives 0. |
| Width | Distance between transition starts, 0.05 to 0.75 m. Reset gives 0.50. |
| Softness | Vertical length of each transition, 0 to 0.25 m. Reset gives 0.10. Zero requests a hard edge. |
| Wall lift | Translate the wall alone by −0.50 to +0.50 m. Reset gives 0. |
| 1 / 2 / M | Baseline guides / HLSL Experiment / cycle HLSL → Nodes → Hybrid. All three starters output zero. |
| C / R | Toggle front and oblique views / restore C0, Baseline, clock and sliders. |
| P / period | Pause the lab clock / advance one tick. You can still adjust the sliders. |
| H / F9 / Esc | Hide or show controls / capture a clean frame / return to Hub. |

At level −0.25 m a point at +0.10 m is 0.35 m above water. At width 0.50 m, gold is at +0.25 m. Sketch a vertical profile. If the gold line appears displaced from the plate, return to C0 and check the ticks.

On **study**, select the original scene and choose **Greywind → Study → Create Work from selected scene**. Open **Work/Scenes/Masks.unity** directly. All edits below belong under Work. The links point to the supplied originals for inspection. The copier redirects the materials, graphs and HLSL include. Leave [Masks.cs](Scripts/Masks.cs) shared.

## 0:15–0:50 · Inspect one signal at a time

In [Manual.shader](Shaders/Manual.shader) the vertex stage supplies world Y and the fragment stage receives its interpolated value. [TideBand.hlsl](Shaders/TideBand.hlsl) is the reusable math interface. At **Work L03.1**, implement two transitions. Inspect each in grayscale before combining them. Decide what a hard edge returns exactly at the threshold. Avoid a smooth interpolation over a zero interval. Keep the final scalar finite and between 0 and 1.

At defaults, add predictions and observations for these heights. Sample the center of the wall away from ticks. At the waterline inspect the function directly or temporarily hide the Water renderer in Work.

| World Y (m) | Region | Prediction | HLSL | Nodes | Hybrid |
| --- | --- | --- | --- | --- | --- |
| −0.25 | Submerged | | | | |
| 0 | Waterline | | | | |
| +0.25 | Inside band | | | | |
| +0.75 | Above band | | | | |

If the entire wall is wet, send the lower transition to red and the upper one to green. Find which channel stays constant. Check threshold order and meters versus centimeters. Freeze time, isolate the wall and inspect the signal immediately before the first unexpected operation.

## 0:50–1:30 · Compare the three paths

Open [Nodes](Graphs/Nodes.shadergraph). Use **Position** in World space, **Split** G and the exposed Level, Width and Softness properties. Build your equivalent with nodes, connect the scalar to **Fragment → Base Color** and save. Keep the references `_Level`, `_Width` and `_Softness` so the same renderer inputs work in every mode. A black wall after wiring can mean that Base Color still holds its default.

Open [Shore](Graphs/Shore.shadergraph). Inspect the supplied **Custom Function** in File mode. Check that Source points to **Work/Shaders/TideBand.hlsl**, Name is **TideBand**, precision is Single and the Float ports are Level, Height, Width, Softness and output Mask. Rebuild the connection yourself. Keep the function reusable. After comparing grayscale, use **Lerp** in the graph to blend two colors.

Select Shore in Project → Inspector → **View Generated Shader**. The generated surface code below has shorter temporary names for readability.

```hlsl
float height = IN.WorldSpacePosition[1];
TideBand_float(level, height, width, softness, mask);
surface.BaseColor = (mask.xxx);
```

Trace the Y component back to the vertex transformation in Manual. A camera change must leave the mask attached to the same world height. Compare [reference views](Reference/README.md) and measure repeated frames using the [performance protocol](../../../../PERFORMANCE.md). Keep resolution, view, values and HUD state fixed. Record GPU time only when available.

## 1:30–2:00 · Drive the level from C#

Create **Work/Scripts/WorkTide.cs** with a new MonoBehaviour called **WorkTide**. Attach it to Masks in the Work scene. In Start, get the Greywind.Masks component and subscribe to its Level slider. Drive a new marker at the measured water height and log the four sample heights relative to it. Read the rounded slider value and detach your listener on destruction. The existing stand already feeds the material and moves the water. Use them to check your marker. If the slider is missing, check initialization order.

Raise Level and Wall lift together by 0.25 m. Compare the same wall point before and after to within 0.00001 m in relative height. Then move only the wall. Repeat with zero softness and check for finite values. Reset twice, reopen Work and repeat. Save the table, working controls, reusable node and one difference from your prediction.

How can you apply these same parameters to a riverbank with varying height?
