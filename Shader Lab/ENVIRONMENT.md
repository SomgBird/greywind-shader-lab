# Greywind Shader Lab Environment · 2026-12-16

One project in `Shader Lab/` relative to the Git root. Unity commands and documentation paths refer to this directory. The table below records the Baseline [S00 environment](Evidence/S00.md). Current scenes and commands are in the [S01 report](Evidence/S01.md).

| Parameter | S00 Result |
|---|---|
| Unity Editor | 7000.0.0a23 (44b2333ec962), x64. ProjectVersion matches. License client confirmed editor rights |
| OS and Target | Windows 11 CoreSingleLanguage 10.0.26300 x64, WindowsStandaloneSupport, StandaloneWindows64, CoreCLR |
| CPU, RAM | AMD Ryzen 5 5600 6-Core, 32694 MB per SystemInfo |
| GPU, driver | NVIDIA GeForce RTX 5060 Ti, 16050 MB video memory, 32.0.16.2101, Editor Direct3D 12 (level 12.2) |
| Integration | Unity CLI 1.3.0, com.unity.pipeline 1.1.0, Unity Test Framework 1.9.0 |
| Graphics Packages | Universal RP, Core RP, Universal RP Config and Shader Graph 17.7.0 from editor delivery. See [manifest](Packages/manifest.json) and [lock](Packages/packages-lock.json) |
| Input, camera | Input System 7.0.0. Fixed perspective Main Camera, FOV 34°, near 0.1, far 50. Controls refer to S01 |
| Render | Quality → PC → PC_RPAsset → PC_Renderer, UniversalRenderer Forward. Graphics fallback not assigned. Linear, HDR enabled in URP, MSAA 1×, render scale 1, dynamic resolution and camera post-processing disabled. Forward+ deferred until L21 |
| Material and light | Universal Render Pipeline/Lit, one material, one white Directional Light, intensity 1.6, soft shadows, fixed AmbientMode.Flat |
| Serialization | Force Text, Visible Meta Files. Baseline SampleScene saved. Calibration is first in the general scene list |
| Additional features | Standard Lit verified in S00. Custom HLSL, Shader Graph, custom nodes, Render Graph passes, BRG, compute, indirect and GPU timing — UNVERIFIED, separate test scenes do not exist yet |
| Known issues | Two incompatible Unity AI packages excluded via UPM, see [D07](DECISIONS.md). Rider, Pipeline and URP warnings listed in the report |

## Repository and Repetition

Git 2.54.0.windows.1, Git LFS 3.7.1. At the start of S01, local `main` and `origin/main` pointed to `ebf0a93` with S00 results. Index was clean. S01 is committed locally in main over this revision. LFS filters are active, `git lfs fsck` passed, no LFS files. Hooks have not changed.

In S01, versions did not change. In the Hub build, Hub is first, Calibration is second. Controls — Input System, screen Canvas uGUI, built-in LegacyRuntime font. Exposure is fixed without post-processing. Studio 34°, shore 60°, frame 1280×720. For constant background light setup, see [D08](DECISIONS.md).

After publishing the required revision, clone the corresponding branch per [GIT_LFS.md](GIT_LFS.md), run `git lfs install --local`, `git lfs pull`, `git lfs fsck` and `git lfs ls-files` in the clone root. Open exactly `Shader Lab` in the specified Editor. Fresh clone and LFS object transfer to GitHub remain R01 checks.

Before changing the version, save the working revision and check the update on an isolated copy. Compare imports, graphs and APIs, repeat L01, L06, L08, L21, L22 and L26 in the available part. To roll back, return to the Baseline copy without opening updated files with the old editor.
