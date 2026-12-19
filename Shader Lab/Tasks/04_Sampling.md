# L04 · Sampling — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/04_Sampling.md). Related concepts come from 02 03. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you preserve sharpness at the feet and remove flickering of stone debris in the distance? Make sure the starting scene illustrates this question.

Expected learner deliverables — Three short paths and an import settings table for color, mask, and normal.

## Implementation

Generate a frequency table and configure filters on its copies. Provide a test linear mask, a neutral normal, and a marked mirrored island. Leave anti-aliasing to the learner.

- Main scene — `Assets/Course/01_Foundations/04_Sampling/Scenes/Sampling.unity`. Task folder — `Assets/Course/01_Foundations/04_Sampling/`. Hub entry ID — `L04`.
- Suggested files — `PathSampling.shader + GridAA.hlsl`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (HLSL + Graph). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [02 · Shader Graph and shader code](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/class-shader-importer) · [05 · Mipmap streaming](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/textures/texture-loading/texture-streaming/introduction).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L04. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L04-A. Check import flags and the presence of a mip chain on the path texture. In a numerical mask, 0.5 should remain around 0.5 after sampling. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L04-B manually or from a recording. Narrow lines in the distance do not form moving wide stripes. The light direction on the mirrored island is aligned with neighbors. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The mask became darker. Check if sRGB decoding is being applied to data. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “Which settings will change for an intentionally pixelated PS1 wall?” Keep the answer out of the worksheet. Complete Evidence/L04.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
