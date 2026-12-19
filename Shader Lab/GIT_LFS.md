# Git LFS on GitHub

**This repository.** For commands with paths `Assets/…`, `.gitignore`, `.gitattributes`, go to `Shader Lab`. In commands with paths from the Git root, including `git show HEAD:…`, add the `Shader Lab/` prefix and enclose the argument in quotes. For example, `git show "HEAD:Shader Lab/Assets/Course/Shared/Textures/LFS/Ocean.png"`. Cloning commands for `course` are applicable after its publication. The default branch at the time of S00 is `main`.

The .gitattributes and .gitignore files are located in the root of the kit. These are rules for a new repository with an Assets folder at the same level. If settings already exist, merge the rules with Unity closed and check the priority of nested .gitattributes. Unpacking must not overwrite the settings of an existing repository. If moving files between systems, ensure that files with dots are also moved.

## Data Distribution

| Where | What and why |
|---|---|
| Standard Git | .md, .cs, .shader, .hlsl, .compute, .shadergraph, .shadersubgraph, .unity, .prefab, .mat, .meta, text .asset, package manifests and ProjectSettings. Use text serialization. Save asset + .meta pairs. Edit the graph in Unity. |
| LFS automatically | Binary FBX, Blend, GLB, PSD/PSB, TGA, TIFF, DDS, EXR, HDR, source audio and video in Assets. Do not place walkthrough videos in Assets for reporting convenience. |
| LFS by location | Place heavy PNG, JPEG, binary .asset, .bytes and .bin in a folder with the exact name LFS inside Assets, for example Assets/Course/Shared/Textures/LFS/Ocean.png. The rule works in nested directories as well. Regular text .meta files are stored nearby. Do not place text .asset in this folder. |
| Locally | Library, Temp, Logs, Builds, Captures, Benchmarks/Raw, Study/Lxx/Raw and Evidence/Lxx/Raw. Leave the repetition description and small selected evidence in Git. |

For other large binary files, use an explicitly agreed path. The starting internal recommendation is to check every binary from 10 MiB before adding. This is not a GitHub limitation. For lightmaps, VAT and other heavy formats, first decide if they can be reproduced by a generator. Generated data required by the Player must either be included in LFS or provide a reproducible step before the first build. Do not leave links to missing assets.

## S00 · before the first asset addition

In the already created local training Git repository, check for the client. If missing, install Git LFS for your OS and resume from the first command. Do not add heavy files until there is a working filter.

```bash
git status --short --branch
git lfs version
git lfs install --local
git add -- .gitattributes .gitignore
git diff --cached -- .gitattributes .gitignore
git check-attr filter diff merge text -- Assets/Course/Shared/Textures/LFS/Ocean.png Assets/Course/Shared/Textures/LFS/Ocean.png.meta Assets/Course/Shared/Tests/Probe.shadergraph
```

filter=lfs is expected for Ocean.png. For its metadata and graph, the filter should not be lfs. This can be checked even before creating assets. In case of a pre-push hook conflict, save the existing logic and merge it according to the git lfs install --manual instruction. Do not apply --force over an existing hook. For an existing repository, ensure there are no external changes in the index. Save the rules as a separate local commit before adding binaries in accordance with the agreed Git management rules.

## Addition and Control

Add specific paths and .meta, check the index and the content of the future commit. For an as-yet untracked exception, specify the path without masks, for example `git lfs track "Assets/Course/Shared/Textures/LargeInput.png"`, then check and add the .gitattributes change. Do not do this for every small texture.

```bash
git lfs status
git diff --cached --stat
git lfs ls-files --size
git lfs fsck
```

After committing `git show HEAD:Assets/Course/Shared/Textures/LFS/Ocean.png` for a real added file, it shows a short LFS pointer; the original PNG should be in the working directory. Check the filter and size before the command. The fsck check applies to local objects. It does not prove the existence of objects on GitHub.

An already tracked binary does not switch to LFS from a single rule change. After a backup and checking index cleanliness, a targeted re-indexing via `git add --renormalize -- path` with a diff check is possible. Previous commits will remain unchanged. Evaluate the migration separately for published history. The agent does not rewrite history, perform force pushes, delete objects, or change the plan or budget.

## Cloning, Working, and Updating

Clone Git with LFS, then execute the following commands in the required copy before opening Unity. The URL and directory name in the first line are replaceable parameters.

```bash
git clone --branch course REPOSITORY_URL Greywind
cd Greywind
git lfs install --local
git lfs pull
git lfs fsck
git lfs ls-files
git status --short --branch
```

In `git lfs ls-files`, an asterisk indicates a materialized file, while a hyphen indicates a pointer. If the storage is unavailable, close Unity, check filters, access, and quota, then repeat pull and fsck. Do not save broken imports. A ZIP of source files from GitHub may contain only pointers. When LFS is enabled, downloading them from archives also consumes traffic.

Work with the worktree according to STUDY.md. After creating the working copy and after every switch or merge with the editor closed, execute `git lfs pull`, `git lfs fsck`, and inspect `git lfs ls-files` in the target folder. If synchronization with GitHub is permitted, first update the clean course via `git pull --ff-only origin course`, then merge the local course into study. It is not required to create a second remote repository or upload study to the server.

A standard coordinated push with a configured pre-push transmits the required LFS objects. Do not use bulk sending or fetching of the entire history by default. Publication, remote changes, and CI enablement are separate actions upon the owner's request. If CI is permitted, download LFS only for Unity work, for example, via the lfs parameter in actions/checkout. To check a single Markdown file, there is no need to download game resources.

## Consumption and Acceptance Testing

According to GitHub documentation at the time of preparation for GitHub Free, 10 GiB of storage and 10 GiB of monthly LFS traffic are included. Clarify the owner's plan and consumption in Billing & licensing. Paid storage is accounted for by time. A new modified binary version is considered in its entirety. Downloading, including in Actions, consumes the owner's traffic. The current file size in HEAD is not equal to the entire storage history.

Example. Ten different saved versions of VAT at 200 MiB each will occupy about 1.95 GiB. Five clean downloads of a 600 MiB set will result in about 2.93 GiB of traffic. To save, store the generator and one small reference; avoid frequent rebaking of all scenes. If extra charges are excluded, the owner should check the zero LFS budget with over-limit blocking. Removing the budget does not mean a ban on expenses.

Before release, separately check cloning from the coordinated source and the availability of imported resources from the new folder without a ready Library. If there was no GitHub check, specify this. Do not promise quota restoration after deleting a branch or a standard git rm.

## Sources

- [GitHub Pricing and Quotas](https://docs.github.com/en/billing/concepts/product-billing/git-lfs)
- [Tracking Rules](https://docs.github.com/en/repositories/working-with-files/managing-large-files/configuring-git-large-file-storage)
- [Collaborating with LFS](https://docs.github.com/en/repositories/working-with-files/managing-large-files/collaboration-with-git-large-file-storage)
- [LFS in source archives](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/managing-repository-settings/managing-git-lfs-objects-in-archives-of-your-repository)
- [Git worktree](https://git-scm.com/docs/git-worktree)
