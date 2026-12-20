# L01 · From Mesh to Pixel

**2 hours · HLSL and Shader Graph · Start after [Calibration](../../../../CONTROLS.md)**

Find out how three colors stored in a mesh can produce a smooth gradient across a triangle.

## 0:00–0:20 · See what the mesh supplies

1. Open [Hub](../../00_Start/Hub.unity) in Unity, press **Play**, and click **Enter** beside **From Mesh to Pixel**. You can also open [FirstFrame.unity](Scenes/FirstFrame.unity) directly and press **Play**.
2. Click the **Game** view and press **R**. You should see two white triangles and three swatches at the bottom. The status shows **A Baseline / RGB**. RGB is the mesh with one color stored at each corner. The swatches show those stored values. Both triangles are white because the Baseline material draws a constant white.
3. Press **M** once. The status changes to **NoColor**, and the three swatches disappear. The triangles keep the same shape and stay white. Both objects switched to a mesh with the same geometry and no stored colors. Press **M** again to restore RGB.

Imagine the material could use the colors in the swatches. What color would you expect halfway between the red and blue corners along the bottom edge? What about at the triangle’s centroid, the average position of its three corners? Write down your predictions.

### Why the color can change across the triangle

A **vertex attribute** is a value stored for each mesh vertex. In RGB, vertex 0 is red at the bottom left, vertex 1 is green at the top, and vertex 2 is blue at the bottom right. The CPU submits the mesh and material in a **draw call**. The vertex shader transforms each corner to **clip space**, the coordinates the GPU uses before mapping the triangle onto the screen. It can also pass the corner’s color along.

The **rasterizer** finds the screen samples covered by the triangle and interpolates the values passed from the corners. Interpolation means blending those values using weights that change across the triangle. The **fragment shader** can use that blended color when it writes the output. For example, take an edge with black at one end and linear gray `0.8` at the other. A quarter of the way along this equal-depth edge, the interpolated gray is `0.75 × 0 + 0.25 × 0.8 = 0.2`. An sRGB PNG encodes that linear value as approximately `0.485`. Use linear values for the shader check below.

## 0:20–0:55 · Make the left triangle use vertex color

1. Stop Play Mode. In the `study` checkout, select the original **FirstFrame** scene in Project and choose **Greywind → Study → Create Work from selected scene**. Open **Work/Scenes/FirstFrame.unity**. See the [study workflow](../../../../STUDY.md) if you need to set up the checkout. On **FirstFrame** in the Hierarchy, check that **Manual** and **Graph** point to materials in Work and that their shaders and the scene’s RGB and NoColor meshes are Work copies. Use the linked starter files below to find their counterparts under Work.
2. Enter Play Mode and press **R**, then **2**. The status should show **B Experiment / RGB** with both triangles visible. The left triangle uses HLSL and the right uses Shader Graph. Both start white. Stop Play Mode before editing.
3. Open the Work copy of [VertexTint.shader](Shaders/VertexTint.shader). **Properties** exposes **Tint** to the material. **SubShader** identifies URP as the render pipeline. **Pass** names this draw’s shader program and selects **Vert** and **Frag**. At **L01.1**, give the vertex shader access to the mesh’s `COLOR` attribute and carry it through **Varyings**, the data passed from the vertex shader to the rasterizer. At **L01.2**, preview one interpolated channel in grayscale. For the red channel, the bottom-left corner should be brightest and the opposite edge darkest.
4. Use the full interpolated color in the fragment output and multiply it by the material’s **Tint**. Leave **Tint** white in **Work/Materials/HLSL.mat** for the comparison. In Play Mode, press **R**, then **2** again. The left triangle should show a gradient and the right should still be white. If both stay white, check **B Experiment / RGB**, the **Manual** material’s shader, and the fragment output at **L01.2**.

## 0:55–1:30 · Match it in Shader Graph

1. Open the Work copy of [VertexTint.shadergraph](Graphs/VertexTint.shadergraph). In the Fragment stack, find **Base Color**. Use **Vertex Color**, a **Tint** color property set to white, and **Multiply** to produce the same result. Save the graph and compare both triangles in **B Experiment / RGB**. If the right triangle stays white, check the **Base Color** connection and the shader assigned to the **Graph** material.
2. Select the graph asset in Project and choose **View Generated Shader** in the Inspector. In the Unlit pass, trace **BaseColor** back to the vertex color and the tint multiplication. The untouched graph assigns a white constant to **BaseColor**. The edited graph should use data from the mesh. Read the generated code in the viewer and make changes in the graph.
3. In the Game view, set the aspect ratio to **16:9** and press **R**, **2**, then **C** to isolate the HLSL triangle. Open **Window → Analysis → Frame Debugger**, enable it, and find the color draw event that introduces the triangle. Record the mesh, material and **FirstFrame** pass. Disable the debugger, click the Game view and press **C** again to isolate the Graph triangle. Repeat for its **Unlit** pass. If the HUD obscures the view, disable the debugger and press **H** in the Game view before trying again.
4. Compare the variants in one Player build containing the Work scene. Use **C** to compare one triangle at a time and **H** to hide the HUD. Keep the resolution and view setup fixed, leave the Frame Debugger disabled, and follow the [measurement protocol](../../../../PERFORMANCE.md). If the timing difference is smaller than the variation between runs, report that it could not be resolved.

## 1:30–2:00 · Check the prediction

1. In the Work scene, enter Play Mode. With the Game view focused, press **R**, then **2**. With both triangles visible and both tints white, choose **Greywind → L01 → Check active experiment**. The Console reports the linear RGB at each centroid. Each channel should be within **0.02** of **1/3**. At the centroid of this equal-depth triangle, the rasterizer weights the three corner colors equally. An untouched white starter reports **FAIL** with RGB near `(1, 1, 1)`.
2. Follow the [frame verification sequence](Reference/README.md) to compare the gradients across the triangle. Press **M** to check what happens with NoColor. The result now depends on an input the mesh does not supply. Press **M** again to restore RGB. The check reports a missing COLOR attribute if you run it with NoColor.
3. Try changing only one corner color. In a temporary Work script, use **Instantiate** to copy RGB, change one element of the copy’s **colors** array, and assign the array back to the copy. In Play Mode with **B Experiment / RGB** selected, assign that copy to both **Mesh Filter** components. Predict which corner changes most and how the change spreads across the triangle. Stop Play Mode, then reopen Work and confirm that the original RGB inputs are back.
4. Save both gradients, a Frame Debugger event capture, and a sketch showing how the color reaches the fragment shader. Use **F9** in the Game view for a clean PNG in **Captures/L01** in the Editor or the Player’s persistent data directory. Record how the observations compare with your predictions in the [lesson notes](../../../../Templates/NOTE.md).

How could you make several stones use different colors while sharing one material? Name the data you would change and where you would store it.

<details>
<summary>Hint 1 · Find the data path</summary>

Follow the color from the mesh’s attributes to the data returned by **Vert**, then to the input of **Frag**.

</details>

<details>
<summary>Hint 2 · Diagnose a white triangle</summary>

Check for **B Experiment / RGB** and confirm that the left renderer is using the Work material. Preview just one color channel so you can see whether the value changes across the triangle.

</details>

<details>
<summary>Hint 3 · Compare the two implementations</summary>

Give both materials a white tint, use the same RGB mesh, and compare the same point in both triangles. Check the interpolated input before investigating the final encoded image.

</details>
