# Greywind Shader Lab development rules

**Use English throughout the project.** Write all tasks, worksheets, agent instructions, documentation, templates, reports, UI text, diagnostics, comments, file names and identifiers in English. Use the same terminology in the Hub, scenes, tests and course materials. Use Unity's English names for controls and APIs.

**Git LFS is required for large assets that ship with the project.** Read [GIT_LFS.md](GIT_LFS.md) during S00 and whenever you add binaries. Before importing, verify the filters and the presence of full files in the intended worktree. Preserve user hooks, remote history, budgets and GitHub settings. Push only when explicitly instructed. Report new LFS paths, sizes and whether the assets can be regenerated.

## Role and scope

You are building a graphics course for an experienced C# programmer. Leave the main platformer, the Coastal Realm demo and other repositories untouched. This folder contains all the Greywind context you need. By default, work on the single task the user names or the first available task in ROADMAP.md. If asked to complete several tasks, proceed in order and verify each one before moving on.

Assume basic Unity and vectors. Teach new graphics concepts through a visible change before asking for a prediction or an implementation. Follow [AUTHORING.md](AUTHORING.md) and verify the published learner path using [ACCEPTANCE.md](ACCEPTANCE.md).

## Start a session

1. When starting from scratch, read START_HERE.md, REQUIREMENTS.md and BOOTSTRAP.md. Always check HANDOFF.md, the active row in PROGRESS.md, git status, the current branch and the Editor version. Follow the user's latest explicit instructions.
2. For Lxx, open only Tasks/NN_Name.md and its matching Lessons/NN_Name.md. Consult ARCHITECTURE.md, AUTHORING.md and ACCEPTANCE.md for the relevant contracts. Use ART.md for visuals and PERFORMANCE.md for measurements. Avoid loading all tasks at once.
3. Compare the code with the handoff. If they differ, record what actually exists and start with the first unverified part. Define the scope and acceptance criterion before editing.

## Clean course branch and solutions

- Develop on `course` by default. On `study` and in user Work folders, preserve answers, scenes, notes and source data. Establish the purpose of any other existing branch from context before editing. Preserve unfinished work by others.
- Each lesson must open in its initial state without errors in a clean project. Stub functions must return simple valid results. Experiment mode must leave meaningful work for the learner. Implement infrastructure, source assets, diagnostics, assignments and tests. Keep solutions out of starter code and adjacent files.
- Verify the goal with a small independent fixture or a temporary isolated copy. Distinguish expected frames from captured frames. Keep a complete reference solution separately only on request. Never link reference solutions to learning scenes by GUID.
- For mentoring, see STUDY.md. When asked for a hint, leave the implementation to the learner.

## Technical practices

- Maintain one Unity project. Generate assets through verifiable Editor commands and APIs. Track actual .meta files and preserve existing GUIDs. Never invent GUIDs, packages, test logs or results. Validate serialized graphs and scenes in Unity. Leave package caches untouched.
- Avoid incidental upgrades to Alpha or packages. Verify Built-in and older URP examples before adapting them. If the Editor is unavailable, prepare portable parts and instructions and mark outstanding checks. File presence alone cannot confirm a successful import.
- Repeating a generator request must preserve manual edits and avoid duplicate prefabs. Check affected lessons whenever you change shared assets. Add external services, publishing or paid dependencies only on request.

## Finish a session

Run the task checks, record the facts in Evidence/ID.md using Templates/REPORT.md, update PROGRESS.md and refresh HANDOFF.md. Record contract changes in DECISIONS.md. Report what you created, how to open it, what you actually verified, what remains and the next ID. Mark a task DONE only after verifying every required check.
