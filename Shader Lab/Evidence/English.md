# English translation · 2026-12-19

Working tree on main at 62607fb. Windows 11, Unity 7000.0.0a23, URP 17.7.0, Unity CLI 1.3.0. See [environment](../ENVIRONMENT.md) and [D10](../DECISIONS.md). No new LFS assets (0 bytes). Git LFS fsck passed.

| Check | Result | Observation |
| --- | --- | --- |
| Course structure | PASS | All 26 Hub entries match their worksheets, course outline, roadmap and progress table. Worksheet time ranges and link targets were preserved. |
| Text and scene labels | PASS | Scanned tracked text for Cyrillic characters and escaped Unicode. Calibration uses Scale and Depth in the scene and generator. |
| EditMode | PASS | 5/5 after including the Lessons directory in the isolated test project. The first copy lacked the worksheets required by the catalog check. |
| PlayMode | PASS | 5/5 after shortening a Calibration hint that wrapped to three lines. The test checks label height on all four Hub pages. |
| Standalone Player | UNVERIFIED | No new Player build for this language change. |

To reproduce, copy Assets, Packages, ProjectSettings and Lessons into an isolated project. From its root, run `unity test . --mode EditMode` and `unity test . --mode PlayMode`. Historical screenshots and captures in Evidence record earlier builds and may show the previous interface language. L02 remains next.
