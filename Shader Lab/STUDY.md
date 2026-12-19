# Study guide

[Git LFS and GitHub](GIT_LFS.md). In a new working copy and after every merge before opening Unity, run `git lfs pull`, `git lfs fsck`, and check `git lfs ls-files`. Store text Work and .meta files in Git, and records locally in Study/Lxx/Raw.

After the first verified version of the training project, save the clean state in Git on the course branch. If using an existing repository, first clarify the branch names and make a commit of your changes. One repository and two working copies provide independent states of the same project.

## First Run

Close Unity before copying or switching branches. If the course is already committed to course, but the study branch does not exist yet, run the following commands from the root of the clean copy.

```bash
git status --short --branch
git worktree add -b study ../Greywind-Study course
```

If study already exists but is not yet open in a worktree, use `git worktree add ../Greywind-Study study`. Each directory opens in the same version of Unity with its own Library. You can get by with one working copy and switch branches while the editor is closed.

## Working on a Topic

After setting up the topic in the `study` branch, stop Play, save changes, and select the Baseline scene file from `Scenes` in the Project window. Select **Greywind → Study → Create Work from selected scene**. This option is available for SceneAsset. The command checks the current branch via Git and the setup status in the directory. Open the selected copy `Work/Scenes/…` directly. Hub continues to run the Baseline. For L01, select [FirstFrame](Assets/Course/01_Foundations/01_FirstFrame/Scenes/FirstFrame.unity).

Local scenes, prefabs, materials, text settings, ShaderLab, Graph, Sub Graph, HLSL, and compute are moved into Work. The command creates new GUIDs, redirects links and paths to local files, and adds the prefix `Work/NN_Slug/` to the ShaderLab name. Relative includes preserve the folder structure. Shared data, textures, LFS, Tests, Reference, and C# remain Baseline. Check the specific topic's worksheet for the separate C# type, function prefixes, and special links. If you try again, the existing Work folder is preserved, and creation stops.

1. In study, open the Baseline scene and check the base. Create Work in the topic folder via the Editor. Copy modifiable materials, shaders, subgraphs, settings, and the scene using Unity tools with new GUIDs. Check copies of internal links. Leave shared resources for read-only.
2. Change the internal name of the ShaderLab copy and the prefixes of modifiable functions where conflicts are possible. When modifying C# Baseline files, do not duplicate same-named types in one build. Create a separate type in its own namespace and update bindings. Explicitly link modifiable .hlsl files from Work. Ensure the Baseline scene has not changed.
3. Make a prediction, change one factor, and compare frames. Save `Study/Lxx/NOTE.md` according to the [form](Templates/NOTE.md) and your personal [tracker](Templates/STUDY_PROGRESS.md). Check git status and commit Work along with .meta and notes. Do not ignore Study or Work in this branch.
4. Ask the mentor to explain an intermediate value and suggest a test. After the hint, move the idea to a new object independently.

## Updating from local course branch

In study, with the editor closed and changes saved, check the status and perform a merge.

```bash
git status --short --branch
git merge course
```

The merge preserves both branches. Conflicts are possible, especially in shared settings. Do not replace your scenes or .meta files entirely. In case of a conflict, determine which objects the GUIDs belong to. If necessary, abort the unfinished merge with the `git merge --abort` command before manual transfer in a separate copy. Check the import, Baseline scene, and your solution after the update. Do not merge study back into the clean course.
