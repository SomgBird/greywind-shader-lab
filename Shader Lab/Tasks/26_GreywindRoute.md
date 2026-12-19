# L26 · GreywindRoute — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/26_GreywindRoute.md). Related concepts come from 08 12 15 19 23 25. The scene must run independently without other solutions or an open Hub.

## Scene objective

Which techniques from the four course tracks will remain in your game after checking the route in motion? Make sure the starting scene illustrates this question.

Expected learner deliverables — Four comparisons with the Baseline, final route, report, and portable material kit.

## Implementation

Prepare a neutral route with a working return and a Reset profile. Do not include the finished final view. Allow selection of your own copies from Work via local bindings. Reference measurements remain in the report.

- Main scene — `Assets/Course/07_Final/26_GreywindRoute/Scenes/GreywindRoute.unity`. Task folder — `Assets/Course/07_Final/26_GreywindRoute/`. Hub entry ID — `L26`.
- Suggested files — `GreywindRoute.unity + LookProfiles/`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (All tools). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [03 · Frame Debugger](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/frame-debugger/frame-debugger) · [12 · LOD Groups](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/lod/lod-group) · [17 · GPU Profiler](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/profiler-gpu) · [20 · Unity Alpha and API changes](https://unity.com/releases/editor/alpha).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L26. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L26-A. All profiles work after a clean open. Portable kit dependencies do not lead to exercises or Work. Disabling a profile returns the Baseline frame. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L26-B manually or from a recording. There is data from two angles and a factual conclusion on the budget. Jumps and return are completed, constraints are listed. Rejection of at least one effect is justified. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The same frame yields different conclusions. Check exposure, internal resolution, time of day state, number of cameras, and variant warm-up. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “Which three solutions can be moved to the main project regardless of the URP version and what will require an adapter?” Keep the answer out of the worksheet. Complete Evidence/L26.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
