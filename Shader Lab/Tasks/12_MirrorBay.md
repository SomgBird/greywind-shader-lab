# L12 · MirrorBay — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/12_MirrorBay.md). Related concepts come from 08 10 11. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you preserve the character of a static prerender when the camera passes over water? Make sure the starting scene illustrates this question.

Expected learner deliverables — Cover of a hypothetical 1997 disc, flyover, and justification for the reflection choice.

## Implementation

Provide a safely disabled mirror camera, an aligned clipping matrix, resource cleanup, and layer limits. Leave water blending and reflection selection in the exercise. Exclude the water from the reflection camera's culling mask.

- Main scene — `Assets/Course/02_RetroCGI/12_MirrorBay/Scenes/MirrorBay.unity`. Task folder — `Assets/Course/02_RetroCGI/12_MirrorBay/`. Hub entry ID — `L12`.
- Suggested files — `BayWater.shadergraph + MirrorProfile.asset`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (Graph + HLSL + C#). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [06 · Full Screen Pass](https://docs.unity.com/en-us/engine/7000.0/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass) · [07 · Custom render pass workflow](https://docs.unity.com/en-us/engine/7000.0/manual/render-pipelines/universal-render-pipeline/customizing-urp/custom-rendering-pass-workflow-in-urp) · [08 · Liquid Dunes](https://www.reddit.com/r/retrocgi/comments/vxkopa/).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L12. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L12-A. When the additional camera is disabled, its calls disappear. Check for the absence of recursion and resource recreation upon resolution change. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L12-B manually or from a recording. The reflection does not flip when turning, the sea meets the sky, and waves maintain their scale. The comparison covers the full frame. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. Foam appears in the sky. Check the far depth, background, difference sign, and sampling before rendering transparent water. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “Which part of this water should be moved to the calm Greywind bay?” Keep the answer out of the worksheet. Complete Evidence/L12.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
