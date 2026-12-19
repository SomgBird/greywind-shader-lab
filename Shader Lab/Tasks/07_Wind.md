# L07 · Wind — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/07_Wind.md). Related concepts come from 02 03 06. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you transmit a single gust to the entire forest while preserving different branch phases and grass reactions at the feet? Make sure the starting scene illustrates this question.

Expected learner deliverables — Two jump loops and a view of the bounds at maximum displacement.

## Implementation

Assign vertex weights at the roots and crowns. Drive a single event source from a looped recording. The starting deformation is identical to the input. Prepare the bounds gizmo and frozen time mode.

- Main scene — `Assets/Course/01_Foundations/07_Wind/Scenes/Wind.unity`. Task folder — `Assets/Course/01_Foundations/07_Wind/`. Hub entry ID — `L07`.
- Suggested files — `Bend.hlsl + LandingImpulse.cs`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (HLSL + Graph + C#). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [01 · Writing custom shaders in URP](https://docs.unity.com/en-us/engine/7000.0/manual/materials-and-shaders/shaders/writing-custom-shaders-urp) · [04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L07. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L07-A. Vertices with zero weight have no displacement. Only wind remains beyond the impulse radius. Playback time can be fixed. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L07-B manually or from a recording. Bases stay in place, wind varies by phase, shadows follow the crowns, and there are no disappearances at the edge of the frame. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. All instances sway synchronously. Output the instance phase and global time separately. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “How can you preserve the phase after unloading a sector and recreating the plant?” Keep the answer out of the worksheet. Complete Evidence/L07.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
