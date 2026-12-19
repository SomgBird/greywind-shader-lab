# L18 · FallsDivide — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/18_FallsDivide.md). Related concepts come from 04 06 08 16. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you make three types of water part of one terrain while showing the flow direction? Make sure the starting scene illustrates this question.

Expected learner deliverables — Three water materials and a recording of the fork traversal from different heights.

## Implementation

Mark the UVs of the waterfall and stream, the shoreline map, the bridge, and the control turn. Keep different speeds and the foam mask in the exercise. The starting ocean does not pull references from MirrorBay.

- Main scene — `Assets/Course/04_Greywind/18_FallsDivide/Scenes/FallsDivide.unity`. Task folder — `Assets/Course/04_Greywind/18_FallsDivide/`. Hub entry ID — `L18`.
- Suggested files — `WaterContact.hlsl + Falls.shadergraph`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (Graph + HLSL). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [06 · Full Screen Pass](https://docs.unity.com/en-us/engine/7000.0/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass) · [07 · Custom render pass workflow](https://docs.unity.com/en-us/engine/7000.0/manual/render-pipelines/universal-render-pipeline/customizing-urp/custom-rendering-pass-workflow-in-urp) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L18. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L18-A. Fixed time reproduces the pattern. In the absence of reliable depth, the provided option without false foam is used. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L18-B manually or from a recording. At the junction of the stream and the fall, the flow does not change direction without reason. The jump point is visible through the splashes; there is no white strip on the horizon. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. A gap appears behind the transparent jet. Check face normals, sorting, and buffer content before the transparent pass. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “What will remain common when moving this water to a mirrored landscape?” Keep the answer out of the worksheet. Complete Evidence/L18.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
