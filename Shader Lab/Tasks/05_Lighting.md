# L05 · Lighting — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/05_Lighting.md). Related concepts come from 02 03 04. The scene must run independently without other solutions or an open Hub.

## Scene objective

Why does one material look like stone and another like plastic with the same texture? Make sure the starting scene illustrates this question.

Expected learner deliverables — Three lighting modes and a short flyby of the stone with a fixed source.

## Implementation

Let the learner move the light and toggle each lighting contribution separately. The starter shader returns unlit color. Keep the highlights under comparison out of the baked texture. Assemble the URP Lit reference material.

- Main scene — `Assets/Course/01_Foundations/05_Lighting/Scenes/Lighting.unity`. Task folder — `Assets/Course/01_Foundations/05_Lighting/`. Hub entry ID — `L05`.
- Suggested files — `SlateLight.hlsl + WetSlate.shadergraph`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (HLSL + Graph). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L05. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L05-A. When the normal turns away from the source, the direct Lambert contribution drops to zero. When reflection is disabled, the diffuse component remains. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L05-B manually or from a recording. The highlight changes as the camera moves, while the stone pattern remains in place. The student explains the difference between Blinn and the reflection model. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The surface glows in the shadow. Sequentially disable the sky contribution, direct light, and reflection, and verify the shadowing of each. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “Which part of the model is needed for matte rock in a forest, and which would be useful for chrome?” Keep the answer out of the worksheet. Complete Evidence/L05.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
