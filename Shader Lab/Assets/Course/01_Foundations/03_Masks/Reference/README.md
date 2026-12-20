# L03 · Reference views

Open [Masks](../Scenes/Masks.unity), press **R** then **P**. Use the [lesson](../Lesson.md) controls. Hold the camera and settings fixed between outputs. F9 saves a clean frame under Captures/L03. Keep a separate note of the four slider values.

| Frame | Action | What to inspect |
| --- | --- | --- |
| Baseline C0 | Start at level 0, width 0.50, softness 0.10 and lift 0 m | Cyan crosses the central long tick. Gold sits two divisions higher. The short sand bar extends above gold. |
| Baseline C1 | Press C once | The water surface cuts the inclined plate. Perspective on the screen can hide the foot of the wall. Return to C0 for measurements. |
| Starter C0 | Press 2 then M twice | Both test surfaces are black in HLSL, Nodes and Hybrid. The ruler and water remain visible. |
| Completed Work C0 | Compare all three at widths 0.50 and 0.25 m | The lower transition stays fixed. The upper one moves by one division. Compare the wall and plate at equal world heights. |
| Hard edge C0 | Keep width 0.25, set softness to 0, raise Level and Wall lift together by 0.25 m | Follow the same wall point. The band moves up one division and remains finite. The plate stays fixed. |
| Recovery | Move only the wall, then reset twice and reopen Work | A point attached to the wall changes height relative to the water. All four defaults return on reset. |

The first three views were captured from the starter. The completed and hard-edge views were recorded with a temporary independent fixture. See [L03 evidence](../../../../../Evidence/L03.md) for files, limitations and capture settings. Compare interior pixels away from the water geometry and tick marks. Do not compare a raw linear mask to a gamma-encoded screenshot value.
