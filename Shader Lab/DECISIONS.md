# Robust Solutions

| ID | Solution | Why | When to review |
|---|---|---|---|
| D01 | Single project on fixed Unity 7 Alpha, URP | Unified import and comparable tests | Confirmed version issue or update request |
| D02 | HLSL based, graphs for composition and visual tuning | Pipeline understanding and ease of tuning | If a specific API does not support the required behavior |
| D03 | Clean course, working study and local Work | New lessons arrive without ready-made solutions | If the repository agreement is changed |
| D04 | Render and NPC simulation separated by recording | Reproducibility and bottleneck measurement | When the snapshot format changes with test migration |
| D05 | Large world and crowd live on test scenes | Greywind area remains compact | If the final goal is changed |
| D06 · 2026-12-16 | S00 and all topics use the existing Unity root `Shader Lab/` | Preserve paths and project inside the repository. Alternative — move to Git root | Upon agreed move, check LFS paths, metadata and build. To rollback, restore the entire directory including hidden files |
| D07 · 2026-12-16 | S00 excludes Sentis 2.6.1 and Assistant 2.9.0-pre.2 via UPM | Both versions blocked compilation on Alpha. Pipeline 1.1.0 is sufficient for the course | If necessary, restore one by one via Package Manager in compatible versions. Repeat compilation, Play and build per [S00](Evidence/S00.md). In case of regression, restore the verified manifest and lock pair |
| D08 · 2026-12-16 | S01 and shared Experiments use local 60 Hz steps, seed 1701, one camera, 1280×720 frame, and independent TrackFrame repeat | Global pause and re-calculating physics would interfere with comparing the same moment. For the same background, Calibration assigns constant ambient probe coefficients from linear color. Automatic calculation in Alpha depended on the launch method | When changing version or frequency, repeat direct Play, both Hub cycles, live recording and Player export per [S01](Evidence/S01.md). To rollback, restore code, both scenes and one revision recording |
| D09 · 2026-12-16 | S01 and future topics use a JSON directory without links to scene content. Work is created from the installed scene in study | Direct dependencies of Hub from all lessons would increase load time. Copying C# under the same name would lead to duplicate types | Cross-check with SCENES and repeat directory and Work tests when adding a new resource type. Rollback the generator and directory, save existing Work |
| D10 · 2026-12-19 | Use English throughout the course, including agent instructions, UI and tests | A single language makes the course accessible to more learners and keeps Unity terminology consistent across all lessons | Compare the catalog, worksheets and tasks, then run the Hub and lesson tests. Revert the language changes together if the course language changes again. |

New entries include date, reason, affected topics, alternative, verification method and rollback method. Do not change actual statuses without updating PROGRESS.
