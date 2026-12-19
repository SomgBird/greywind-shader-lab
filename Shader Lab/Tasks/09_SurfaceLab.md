# L09 · SurfaceLab — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/09_SurfaceLab.md). Related concepts come from 03 04. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you obtain three different materials from a single noise field without losing the pattern at a distance? Make sure the starting scene illustrates this question.

Expected learner deliverables — Three samples, an octave contribution map, and a cost table for two implementations.

## Implementation

Place simple noise and a test baked map into the same range. Provide an export tool with explicit size and gamma. Start with one octave in the accumulator. Leave the final blend to the learner.

- Main scene — `Assets/Course/02_RetroCGI/09_SurfaceLab/Scenes/SurfaceLab.unity`. Task folder — `Assets/Course/02_RetroCGI/09_SurfaceLab/`. Hub entry ID — `L09`.
- Suggested files — `SurfaceNoise.hlsl + Marble.shadergraph`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (HLSL + Graph). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [02 · Shader Graph and shader code](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/class-shader-importer) · [08 · Liquid Dunes](https://www.reddit.com/r/retrocgi/comments/vxkopa/).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L09. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L09-A. For a fixed set of coordinates and time, re-sampling is reproducible. Check the mask range with one and six layers. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L09-B manually or from a recording. Large shapes are preserved upon removal. Changing the distortion parameter bends veins without shifting the entire texture. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The pattern drifts when moving the model. Output coordinates before distortion and check their binding. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “What data is efficient to bake for an entire island, and what should change over time?” Keep the answer out of the worksheet. Complete Evidence/L09.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
