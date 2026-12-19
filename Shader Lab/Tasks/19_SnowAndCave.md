# L19 · SnowAndCave — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/19_SnowAndCave.md). Related concepts come from 05 08 16 17. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you transition the player from a cold sunny pass into a cave and back without brightness jumps? Make sure the starting scene illustrates this question.

Expected learner deliverables — Seamless transition pass–cave and paired frames at entry and exit.

## Implementation

Provide two boundaries, an overhang, lighting states, probes, and a test route there and back. Provide a simplified mode without baking, and label what exactly cannot be tested with it.

- Main scene — `Assets/Course/04_Greywind/19_SnowAndCave/Scenes/SnowAndCave.unity`. Task folder — `Assets/Course/04_Greywind/19_SnowAndCave/`. Hub entry ID — `L19`.
- Suggested files — `SnowCap.shadergraph + CaveBlend.cs`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (Graph + C#). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L19. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L19-A. At the same position on the main path, the blending coefficients are identical in both directions. A manual mask applies under the overhang. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L19-B manually or from a recording. The hero's feet are visible in the shadow, the exit is recognizable from the inside. The rock and moving character are coordinated by light at the boundary. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The world brightens prematurely. Output the area weights and check which position controls the transition when the camera approaches the wall. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “How can you continue the transition between areas after they are separated into different scenes?” Keep the answer out of the worksheet. Complete Evidence/L19.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
