# L15 · PS2Grove — Authoring task

**Develop on the clean course branch.** Start with the [learner worksheet](../Lessons/15_PS2Grove.md). Related concepts come from 05 06 08 14. The scene must run independently without other solutions or an open Hub.

## Scene objective

How can you achieve the softness of early console 3D graphics without losing the shape of rocks and the player's silhouette? Make sure the starting scene illustrates this question.

Expected learner deliverables — A series of identical jumps, the Baseline profile, and two simplifications indicating the losses.

## Implementation

Provide a clean profile independent of the exercises with baked light and one jump recording. Lock geometry changes during A/B. Implement post-processing deactivation with a separate button.

- Main scene — `Assets/Course/03_Console/15_PS2Grove/Scenes/PS2Grove.unity`. Task folder — `Assets/Course/03_Console/15_PS2Grove/`. Hub entry ID — `L15`.
- Suggested files — `Grove.shadergraph + SoftGlint.hlsl`. Follow the [project structure](../ARCHITECTURE.md). Record names and dependencies in Lesson.md. Document unavailable Alpha features with a minimal reproduction.
- Provide local Baseline, Experiment and Reset controls. Baseline must run as supplied. In Experiment, mark the places for learner changes and ensure the starter code compiles. Keep the working implementation independent of learner files.
- Use the worksheet to write a local Lesson.md covering each control. Explain expected results, specify reproducible inputs and link to available examples. Check Inspector paths against the installed package.
- Explain the role of each tool (Graph + HLSL). Where the worksheet calls for a comparison, use identical inputs for both implementations and show the generated shader code if supported. Highlight the relevant transformation.
- Resources — [04 · Custom lighting and HLSL nodes](https://docs.unity.com/en-us/engine/7000.0/manual/lighting-overview/lighting/custom-lighting/introduction) · [11 · PlayStation 2](https://www.copetti.org/writings/consoles/playstation-2/).

## Author acceptance checks

1. Run the [acceptance procedure](../ACCEPTANCE.md) for L15. Check for references to Work, then test direct launch, re-entry, return to Hub and state restoration.
2. Prepare a controlled input and a measurable result for L15-A. Switching the profile disables snapping, affine interpolation, and low resolution. Movement parameters match. Test the scene data or an independent fixture in the starter version. Run checks for the unfinished exercise separately.
3. Verify L15-B manually or from a recording. The next ledge is visible through the splashes. The character's legs are visible in the shadow. Turning off the glow does not destroy the character of the lighting. List the required modes and viewpoints in Reference/README.md.
4. Test diagnostics in an isolated copy. The trunks became almost black. Check the baked shadow in the texture, vertex color, and material occlusion separately. Reproduce the failure or document the limitations. Fix any breakage before shipping.
5. Check understanding with this question — “Which parts of the image should be preserved in the matte Greywind forest?” Keep the answer out of the worksheet. Complete Evidence/L15.md using the [report template](../Templates/REPORT.md), then update [progress](../PROGRESS.md) and the [handoff](../HANDOFF.md).
