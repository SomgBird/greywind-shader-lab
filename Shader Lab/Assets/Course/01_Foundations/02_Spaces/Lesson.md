# L02 · Coordinates and Normals

[Worksheet](../../../../Lessons/02_Spaces.md) · [Study workflow](../../../../STUDY.md) · 2 h 30 min

Open [Spaces](Scenes/Spaces.unity) or choose **L02 → Enter** in the Hub. Press Play, then **R**. Predict which face of Specimen should collect snow after a flip. Which color boundaries should move if only the camera moves? Save your prediction before changing the scene.

## Read the stand

Unit and Specimen share [Slate](Slate.asset), a flat-shaded wedge. The center cube has axis-aligned faces. Its bars mark positive X (red), Y (green) and Z (blue). At C0 the camera looks down by 22° from 9 m. The blue-green band in Slate marks a water level. It is independent of the unfinished snow exercise.

| Control | What changes |
| --- | --- |
| 1 Baseline, M Output | Slate → Object → World → View → NDC → Slate. Inspect [Coordinates](Shaders/Coordinates.shader). |
| 2 Experiment, M Output | HLSL → Graph → HLSL. Both start white. The same camera, meshes and transforms stay in use. |
| T Tilt | NonUniform (scale 1, 2, 0.5 and Z rotation 25°) → Invert (same scale, 205°) → Identity (unit scale, 0°). Only Specimen changes in the pair. |
| C Camera | C0 and C1 look down from opposite sides of center. C2 looks up from below. |
| W Tide | Cycle −0.3, 0 and +0.3 m. Return to Slate to see the waterline. |
| G Grid | Toggle 24 smaller copies of Specimen for matched comparisons. |
| P, period | Pause the local clock or advance one 60 Hz tick. Geometry changes only with the controls. |
| H, F9 | Toggle HUD or save a clean PNG under Captures/L02 in the project or Player persistent data directory. |
| R, Esc | Restore Slate, NonUniform, low tide and C0 at tick zero, or return to the Hub. |

On **study**, select the original scene in Project and use **Greywind → Study → Create Work from selected scene**. Open Work/Scenes/Spaces.unity. All edits below belong in Work. Select Spaces in the Hierarchy and inspect Baseline, Manual and Graph to check their material bindings.

## 0:00–0:25 · Follow a point

Use **1**, then **M** four times. Trace the position from object to world to view to homogeneous clip coordinates. Divide by w for NDC. For example, clip x = 0.6 and w = 2 give NDC x = 0.3 and red = 0.65 before display encoding. The shader maps local ±1 m and world ±3 m to the visible interval. View uses ±3 m about z = −9 m. NDC uses half scale and a 0.5 offset on all channels. Depth conventions depend on the graphics API.

Save the four views. Move to C1. If the local pattern appears to slide, compare the same corner on the same face. A projected screen position can change even when the object stays still.

## 0:25–1:10 · Inspect a normal in HLSL

Open [SpaceProbe](Shaders/SpaceProbe.shader) and [UpMask](Shaders/UpMask.hlsl) in your copy. At L02.1 inspect the local normal as color. Compare a direction deliberately treated as a position with a normal transformed under unequal scaling. Translation belongs to points. An inverse transpose preserves the perpendicular relationship of normal and surface. Check vector length again after interpolation.

At L02.2 inspect the signed vertical component before designing the mask. A sideways face should read zero, halfway between the extremes in a signed preview. If black jumps to white, check the range mapping and remove any early rounding. Keep the preview separate from the final 0–1 coverage. Put the shared orientation operation in UpMask_float. Check the cube from C0 and C2, then save Identity and NonUniform frames.

## 1:10–1:55 · Repeat in Shader Graph

Open [UpMask](Graphs/UpMask.shadergraph) in Work. Build a normal preview with **Normal Vector** and compare its Space setting with HLSL. Feed the result through a **Custom Function** node in File mode. Select the Work copy of UpMask.hlsl, use name **UpMask**, single precision, Vector3 input **NormalWS** and Float output **Mask**. Connect the result to Fragment → Base Color and save. If the node cannot find the function, check the precision suffix and source asset.

Select the graph in Project → Inspector → **View Generated Shader**. The supplied graph uses the same white Unlit template as L01. Before wiring the node, look for this generated line from the template in the surface function.

```hlsl
surface.BaseColor = IsGammaSpace() ? float3(1, 1, 1) : SRGBToLinear(float3(1, 1, 1));
```

After wiring the node, find the call to UpMask_float and trace its input back to the normal transformation. Compare that transformation and any normalization with L02.1. Keep generated code read-only. Pause, enable **G**, hide the HUD and alternate **M** at fixed angle and preset. Follow the [measurement protocol](../../../../PERFORMANCE.md). Record the same counters for each variant and mark unavailable timings explicitly.

## 1:55–2:30 · Challenge the result

Use the [reference sequence](Reference/README.md). Check the vertical dot on the cube against +1, 0 and −1. Choose two distinct points on one sloping face, transform them as points and subtract. Check the unit tangent against your unit normal with an absolute dot tolerance of 0.00001. If only Identity passes, inspect the scaling step.

Reopen Work and repeat after Reset. Save the graph node, captures and one surprising observation. Which space would you choose for scratches on a moving rock and for the tide? Explain what should stay fixed in each case.
