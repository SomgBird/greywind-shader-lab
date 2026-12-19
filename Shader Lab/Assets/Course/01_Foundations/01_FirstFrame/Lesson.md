# L01 · From Mesh to Pixel

**2 hours · HLSL and Shader Graph · after [calibration](../../../../CONTROLS.md)**

Why can thousands of different colors appear between three vertices? Write a prediction for each vertex, the midpoint of the bottom edge, and the centroid. What changes if you remove only the colors from the mesh?

Open Hub → L01 → "Enter" or `Assets/Course/01_Foundations/01_FirstFrame/Scenes/FirstFrame.unity`. First, look at the Baseline scene. For edits, follow the [study guide](../../../../STUDY.md). In the study branch, select the scene in Project and choose Greywind → Study → Create Work from selected scene. Open Work/Scenes/FirstFrame.unity. On the First Frame component of the FirstFrame object, check the Manual and Graph fields. Both materials, their shaders, and both meshes must point to Work. The Shared script remains in the course.

## Play Controls

| Key | What changes |
|---|---|
| 1 / 2 | A (Baseline) — both objects use the control material. B (Experiment) — HLSL on the left, Graph on the right. All white before edits. |
| M | Both Mesh Filter components toggle between RGB and NoColor. Geometry remains the same. |
| C | Pair → only left → only right → pair. Single object occupies the center, camera is stationary. In A, the control material is preserved. |
| P / period | Pause local time / single 1/60 s step. Triangles are stationary. |
| R | Reset A, RGB, pair, panel, and time to 0. Files are saved. |
| H / F9 | Panel / PNG without panel in Captures/L01 relative to project or persistentDataPath in Player. The name specifies mode, mesh, view 0–2, and tick. |
| Esc | Return to Hub. Return to your copy via Work. |

## Where Color Comes From

The CPU selects the mesh and material for the draw call. Each corner has a position, and RGB additionally records a color. The vertex shader outputs the screen position and data for the rasterizer. Inside the triangle, the rasterizer calculates intermediate values, and the fragment shader selects the final color. With the same depth, area weights are sufficient. For example, at a quarter of the way from black to linear gray 0.8, we get 0.75 × 0 + 0.25 × 0.8 = 0.2. When outputting to sRGB, this is approximately 0.485. The eyedropper on the PNG and the linear value before output answer different questions.

## Four Experiments

**0:00–0:20 · Entry.** Set 16:9. Camera at (0, 0, −5), orthographic size 2.25. Local vertices in meters — (−1.25, −1, 0), (0, 1.25, 0), (1.25, −1, 0). Select Geometry/RGB.asset and compare data with Geometry/NoColor.asset. In B, press P, H, and C. In Window → Analysis → Frame Debugger, enable it and find the event after which the triangle appears. Record the mesh, material, and pass. If you only see the panel, disable the debugger, hide the interface, and repeat.

**0:20–0:55 · HLSL.** Open [VertexTint.shader](Shaders/VertexTint.shader) from Work. Note where Properties defines Tint, SubShader selects URP, and Pass links Vert and Frag. In L01.1, describe the COLOR input and the path to the fragment. In L01.2, first check one channel, then account for the tint from Materials/HLSL.mat. Leave Tint white. Expect a smooth transition on the left, while the right remains white for now. If both are white, check mode B, RGB, and the path to the material shader.

**0:55–1:30 · Graph.** Open [VertexTint.shadergraph](Graphs/VertexTint.shadergraph) from Work. In the Fragment stack, find Base Color. Reproduce the experiment with Vertex Color, the Tint color property with a white value, and Multiply. Save the graph. To verify, select the graph file in Project → Inspector → View Generated Shader. In the Unlit pass, the starting line looks like this

```hlsl
surface.BaseColor = IsGammaSpace() ? float3(1, 1, 1) : SRGBToLinear(float3(1, 1, 1));
```

The graph accounts for the constant's color space. For white, both branches yield one. After the edit, trace the new expression to the attribute and find the multiplication. If the transitions differ, compare Tint and channels on the same mesh. For measurements, use C and H in one Player with the Work scene according to the [protocol](../../../../PERFORMANCE.md). Disable the Frame Debugger and isolate the warmup. If the difference is less than the variance, indicate this.

**1:30–2:00 · Verification.** Press R, 2 and select Greywind → L01 → Check active experiment. Verification reads the pixel at the centroid of each object. For a white tint, expect 1/3 per channel with a tolerance of 0.02. The Baseline variant is expected to result in FAIL. A single number does not prove the gradient shape. Follow [route B](Reference/README.md), toggle M and return RGB. To replace one color in Play, create a temporary copy of RGB via Instantiate in your Work script, change one element of the colors array, and assign the array back to the copy. Assign it to both Mesh Filter components and repeat the observation. After stopping and restarting, check the Baseline inputs.

Save two gradients, event capture, a diagram tracing the attribute, and deviation from prediction in the [log](../../../../Templates/NOTE.md). Open [Hints](../../../../Lessons/01_FirstFrame.md) one by one. How can you give stones different colors with a single material?
