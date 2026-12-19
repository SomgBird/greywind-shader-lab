# L01-B · Frame verification

1. Run FirstFrame in 16:9, press R, 2, P and H. The camera looks along +Z. There is a pair of white triangles. The background outside the silhouettes must remain unchanged.
2. Press C. In the Frame Debugger, find the RGB material HLSL draw call, FirstFrame pass. Disable capture, press C again and repeat for Graph, Unlit pass. Check the color output event, skip depth and shadows. Compare the interior area of the silhouette without boundary pixels.
3. In Work after the exercise, check the correspondence of RGB corners and the centroid (0, −0.25, 0) in local coordinates. Repeat with M. NoColor lacks the attribute, so the output does not prove an interpolation error. Revert to RGB and repeat after a Reset.
4. For measurements, disable the debugger. Do not compare the frame time of two objects with one. Save both single series with identical settings.

The source of the numerical benchmark is the average of three vertices of equal depth. Observations of the baseline version are provided in the [report](../../../../../Evidence/L01.md). Gradients and Frame Debugger capture will be obtained in Work.
