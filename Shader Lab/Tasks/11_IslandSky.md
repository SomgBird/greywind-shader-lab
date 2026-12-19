# L11 · IslandSky — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/11_IslandSky.md). Related concepts come from 05 08 09. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you separate the distant cape from the near one without losing the expressiveness of the sky? Make sure the starting scene illustrates this question.

Expected learner deliverables — A triptych, a diagram of the depth layers, and a recording of the climb from the water to the summit.

## Implementation

Prepare different planes with initially identical material, a static target, controlled cloud time, and one light source. Disable the built-in fog for a controlled experiment.

- Main scene — `Assets/Course/02_RetroCGI/11_IslandSky/Scenes/IslandSky.unity`. Task folder — `Assets/Course/02_RetroCGI/11_IslandSky/`. Hub entry ID — `L11`.
- Suggested files — `Aerial.hlsl + IslandSky.shadergraph`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (Hybrid). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [06 · Full Screen Pass](https://docs.unity.com/en-us/engine/7000.0/manual/post-processing-and-full-screen-effects/urp/custom-post-processing/renderer-feature-full-screen-pass) · [08 · Liquid Dunes](https://www.reddit.com/r/retrocgi/comments/vxkopa/) · [09 · A Distant Island Approaches](https://www.reddit.com/r/Bryce3D/comments/1bskcto/) · [22 · It's been a little while](https://www.reddit.com/r/Bryce3D/comments/1kv4dig/).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L11. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L11-A. At zero density, the path is transparent. For positive homogeneous density, transmittance does not increase with distance and remains within 0–1. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L11-B manually or from a recording. The transition at the horizon is continuous. The distant ridge is separated by color, while the nearest area retains contrast. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The near tree is paler than the distant one. Check length units, depth sign, and repeated blending with the environment color. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “How can you make the same fog on the rocks, water surface, and background across different passes?” Keep the answer out of the worksheet. Complete Evidence/L11.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
