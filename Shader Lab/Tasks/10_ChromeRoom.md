# L10 · ChromeRoom — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/10_ChromeRoom.md). Related concepts come from 05 06 09. The scene must run independently without other solutions or an open Hub.

## Scene objective

How will the viewer distinguish between chrome, plastic, marble, and glass on identical shapes? Make sure the starting scene illustrates this question.

Expected learner deliverables — A still life, four labeled materials, and a frame demonstrating a reflection error.

## Implementation

Create a studio prefab with shared geometry, cutout, and orbit code. Assign neutral plastic. Ensure access to the opaque color on this scene's profile and a toggleable fallback option.

- Main scene — `Assets/Course/02_RetroCGI/10_ChromeRoom/Scenes/ChromeRoom.unity`. Task folder — `Assets/Course/02_RetroCGI/10_ChromeRoom/`. Hub entry ID — `L10`.
- Suggested files — `StudioResponse.hlsl + Glass.shadergraph`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (Hybrid). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction) · [08 · Liquid Dunes](https://www.reddit.com/r/retrocgi/comments/vxkopa/) · [24 · r/RetroCGI](https://www.reddit.com/r/retrocgi/) · [25 · r/Bryce3D](https://www.reddit.com/r/Bryce3D/).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L10. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L10-A. All four samples use one mesh. Camera rotation preserves the position of the object and lighting. The mode without screen sampling does not require its input. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L10-B manually or from a recording. Materials are distinguishable without labels. The student explains which object is missing from the reflection or refraction and why. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. Glass produces a black outline. Check UVs outside the screen and the presence of opaque color at the time of sampling. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “Why can't the reflection parallax be fixed by simply increasing the resolution of the cubemap?” Keep the answer out of the worksheet. Complete Evidence/L10.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
