# L08 · Screen — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/08_Screen.md). Related concepts come from 02 04 06. The scene must run independently without other solutions or an open Hub.

## Scene objective

What resources are needed to display depth and what is the cost of copying the entire frame? Make sure the starting scene illustrates this question.

Expected learner deliverables — A buffer diagram and two frame captures with different input requirements.

## Implementation

Create a separate profile and an effect bypass toggle. The pass template is disabled until resources are configured. Prepare depth markers and a diagnostic material. Provide rollback instructions if the image disappears.

- Main scene — `Assets/Course/01_Foundations/08_Screen/Scenes/Screen.unity`. Task folder — `Assets/Course/01_Foundations/08_Screen/`. Hub entry ID — `L08`.
- Suggested files — `DepthView.shadergraph + DepthViewFeature.cs`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (Graph + HLSL + C#). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [03 · Frame Debugger](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger) · [06 · Full Screen Pass](https://docs.unity.com/en-us/engine/7000.0/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass) · [07 · Custom render pass workflow](https://docs.unity.com/en-us/engine/7000.0/manual/render-pipelines/universal-render-pipeline/customizing-urp/custom-rendering-pass-workflow-in-urp).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L08. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L08-A. Compare linear depth with the marker coordinate along the camera axis. Changing the window size does not break UV mapping. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L08-B manually or from a recording. Disabling returns the Baseline frame. For each color copy, a consumer is specified or its disappearance is shown. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. Black screen. Check the input availability point, the result destination, and the attempt to simultaneously read and write the same texture. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “Where to place PS1 quantization so it doesn't ruin text rendering?” Keep the answer out of the worksheet. Complete Evidence/L08.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
