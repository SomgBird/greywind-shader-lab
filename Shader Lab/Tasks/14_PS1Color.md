# L14 · PS1Color — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/14_PS1Color.md). Related concepts come from 04 08 13. The scene must run independently without other solutions or an open Hub.

## Scene objective

Why can two frames of the same low resolution have completely different textures? Make sure the starting scene illustrates this question.

Expected learner deliverables — Preset table, gradient fragment, and a frame with a readable UI.

## Implementation

Prepare the buffer, select an integer scale, a separate UI layer, and a 4 × 4 threshold map with a known order. In the starting effect, the color is passed without changes.

- Main scene — `Assets/Course/03_Console/14_PS1Color/Scenes/PS1Color.unity`. Task folder — `Assets/Course/03_Console/14_PS1Color/`. Hub entry ID — `L14`.
- Suggested files — `Quantize.hlsl + RetroFrame.shadergraph`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (Graph + HLSL). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [06 · Full Screen Pass](https://docs.unity.com/en-us/engine/7000.0/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass) · [07 · Custom render pass workflow](https://docs.unity.com/en-us/engine/7000.0/manual/render-pipelines/universal-render-pipeline/customizing-urp/custom-rendering-pass-workflow-in-urp) · [10 · PlayStation 1 Affine Texture Mapping in Shader Code](https://danielilett.com/2021-11-06-tut5-21-ps1-affine-textures/).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L14. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L14-A. At five bits at the quantization point, one channel has a maximum of 32 levels. The pattern period equals four virtual pixels along each axis. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L14-B manually or from a recording. When tilting the camera, the pattern stays locked to the screen grid. The UI preserves the Baseline resolution; the frame is not stretched. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The checkerboard grid changes scale when the window changes. Check which resolution is substituted into the index calculation. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “How can you keep soft fog in a frame with a limited palette?” Keep the answer out of the worksheet. Complete Evidence/L14.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
