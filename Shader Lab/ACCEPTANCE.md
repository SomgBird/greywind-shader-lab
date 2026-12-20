# Author acceptance testing

Include [LFS check](GIT_LFS.md) in the R01 verification in a clean clone. Record the clone source. If GitHub is not connected, separately note that remote availability was not confirmed.

## For each Lxx

1. **Import.** No new errors, pink materials, missing references, or unbuilt graphs in the working editor. Version and path are recorded. No Work, solutions, or links to other educational projects in asset dependencies.
2. **Execution.** Open directly, then from Hub, enter Play Mode twice. Toggle A/B, pause, Reset, and exit. Ensure the adjacent scene restores light, time, cameras, profiles, and resolution. Confirm functionality in Player. For optional sensors, "not measured" with a reason is acceptable.
3. **Lxx-A.** Take a specific check from Tasks. Use EditMode for data and pure functions, PlayMode for the lifecycle, a graphical test, or a numerical fixture for visual algorithms. Record the tolerance and units before the Experiment. When comparing images, fix the color space, camera, time, and the mask of modified pixels. Do not require identity of all pixels across different GPUs.
4. **Lxx-B.** Walk through the scenario from the student's perspective. Check the author-defined baseline states, input data availability, and result reachability. For complex exercises, check in an isolated solution, then confirm that in a clean branch, the solution check runs only on request. Do not leave reference code in the course.
5. **Learner walkthrough.** Start at the worksheet listed in the Hub, follow its walkthrough link and use only the published learner text. Reach the first observation, explain what changed and why, and identify the expected unfinished output before editing. Follow the edit instructions through the first self-check and any required recovery steps. Cross-check controls, paths and Inspector labels against Unity. Record what was observed and any point where the text required extra context. Fix those gaps before marking the check PASS.
6. **Report.** Evidence/Lxx.md indicates the real run, state before and after, links to captured materials, unresolved errors, and the next step. Keep large records outside of Git with the path and reproduction method specified.

## Resolution by status

PASS — observation confirmed. FAIL — discrepancy reproduced. UNVERIFIED — no check. N/A applies only to optional items with justification. Author's DONE requires all mandatory PASS. An empty exercise in the baseline state is not a defect. A real defect cannot be masked by an "exercise" label.

## R01 Release

- [ ] A clean checkout without Library and Work imports in the recorded editor. Packages, documents, and licenses are verified.
- [ ] Hub opens 26 lessons. Service scenes and nine sectors are verified separately, each key is unambiguous. Answers for L09–15 are not required for the short route.
- [ ] Chains 08→01, 12→06, 14→15, 21→17, 23→19, and 25→26 are completed with a check for no remaining resources and settings.
- [ ] No false failures from uncompleted tasks for basic tests. Confirmed that the diagnostic check of the solution detects an intentional error on the test copy.
- [ ] Build passes with a clean import. Shader variants, compute, and reflections are verified in the target Player. Limitations are shown explicitly.
- [ ] Update check from course → study is completed with a real copy of the lesson. User GUID, changes, and notes are saved.
- [ ] Release contains a compatibility log, G01–G07 reports, and the launch method. Completion of author's work does not replace the evaluation of the student's final.
