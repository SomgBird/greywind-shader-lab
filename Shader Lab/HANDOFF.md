# Project handoff · 2026-12-20

**S00, S01, L01 and L02 are complete. Next is L03 "The Tidal Zone".** See [roadmap](ROADMAP.md), [statuses](PROGRESS.md), [L01 checks](Evidence/L01.md) and [L02 checks](Evidence/L02.md).

1. The Git root is one level above Shader Lab. The course was developed on main. A separate study branch was created for L01 verification. Before starting, verify git status -sb, git worktree list and ProjectVersion. Do not switch the branch of the open editor. Local changes to the Web profile, ProjectSettings.asset and ProjectSettings/Packages/ in L01 are not included.
2. Unity 7000.0.0a23, URP 17.7.0. L01 and L02 are available in the Hub. The Baseline FirstFrame scene launches directly and from the Hub. Acceptance testing includes two color events in the Frame Debugger, Work after restart, diagnostics, Player and a 10/10 re-run. White placeholders are intentional. Do not move student solutions into the course.
3. Rider integration was removed at the user's request. Visual Studio Community is used. Three Pipeline warnings and one URP warning during package compilation are left unchanged. Do not suppress them and do not modify packages simultaneously.
4. For L03, read AGENTS.md, the card and worksheet 03 from ROADMAP and COURSE, verify the path in SCENES.md. Preserve the GUIDs of existing scenes and repeat regression tests. The clean clone and remote LFS checks are part of R01.

5. All course materials and agent instructions now use English. Keep lesson titles and UI labels consistent across documentation and tests. See [translation checks](Evidence/English.md).
6. L02 was developed on main over b927d19. Spaces passed 6/6 EditMode and 7/7 PlayMode across the project, plus 2/2 targeted Windows Player tests. The shared Work copier now imports HLSL includes first. No new LFS files. Preserve the existing local L01 Baseline.mat edit. The study worktree was untouched.
