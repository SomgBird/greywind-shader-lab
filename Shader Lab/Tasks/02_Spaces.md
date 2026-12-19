# L02 · Spaces — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/02_Spaces.md). Related concepts come from 01. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you keep snow on the top side of a rock when the model is rotated and scaled? Make sure the starting scene illustrates this question.

Expected learner deliverables — Four types of coordinates, a pair of frames during scaling, and a working node for the upward-facing mask.

## Implementation

Create Identity, NonUniform, and Invert presets. Show the axes and position output. Keep the normal calculation and mask in Work. A control cube with known axes serves as an independent reference.

- Main scene — `Assets/Course/01_Foundations/02_Spaces/Scenes/Spaces.unity`. Task folder — `Assets/Course/01_Foundations/02_Spaces/`. Hub entry ID — `L02`.
- Suggested files — `SpaceProbe.shader + UpMask.hlsl`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (HLSL + Graph). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [02 · Shader Graph and shader code](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/class-shader-importer).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L02. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L02-A. For surfaces with normals facing up, sideways, and down, the dot product with the vertical is close to 1, 0, and −1. The normal is perpendicular to the tangent. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L02-B manually or from a recording. When the camera moves, the boundary does not crawl. When flipped, the mask moves to the new top side. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The color jumps from black to white. Check the mapping of the −1 to 1 range into the visible interval and normalization after interpolation. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “Which coordinate system should be chosen for scratches on a moving rock and for the tide?” Keep the answer out of the worksheet. Complete Evidence/L02.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
