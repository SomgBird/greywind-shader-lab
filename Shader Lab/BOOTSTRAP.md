# Preparation · S00 and S01

In S00, after checking the directory and before adding the first project, perform [LFS setup](GIT_LFS.md). Initialize Git for a new dedicated root if necessary. Preserve existing user settings. For a previously cloned copy, verify materialization before opening the editor.

## S00. Fix the Environment

- Inspect the root, Git, and the presence of Assets, Packages, ProjectSettings. Do not update or import an existing game. If the root only contains the planning kit and Unity requires an empty folder, create a temporary clean project nearby, close the Editor, and move only the created project directories along with .meta to the study root without replacing user files. Do not leave the nested project.
- Verify the availability of licensed Unity 7.0 Alpha and the Windows build module, record the exact number 7000.0.0aN, revision, OS, and API. Use the available Universal 3D template option. If the required build is missing, do not silently switch to another version. Editor creation and activation depend on environment permissions.
- Accept the installed compatible URP and Shader Graph, enter the actual versions into ENVIRONMENT. Use a compatible version of Unity Test Framework for tests. The camera can be custom or Cinemachine 3 if compatibility is verified. Entities, third-party assets, or online services are not required for the basics.
- Baseline profile: Linear, URP Forward, one game camera, fixed lighting, no adaptive resolution. Create a separate Forward+ measurement profile later in L21. For tasks with screen effects, apply a separate Renderer. Do not move effects to other topics.
- Save Assets with .meta, Packages/manifest.json, Packages/packages-lock.json, and ProjectSettings with ProjectVersion.txt. Enable visible metadata and text serialization where applicable. Exclude Library, Temp, Obj, Logs, UserSettings, Builds, and local captures. Do not ignore Work in the study branch.
- Create a minimal Calibration with a standard material and light source. Wait for import, check shader errors, run in Editor and in Player. Record the Build Profile, settings, exact launch method, and the actual Evidence/S00.md report. If part of it is unavailable, move to REVIEW or WAITING with a reason.

## S01. Work Test Scene

1. Supplement Calibration with a 0–1 control scale, RGB colors, matte and glossy samples, depth markings, and a reference plane. Save viewpoints, fix exposure and resolution.
2. Create a Hub with names, IDs, durations, an entry button, and a hint about the worksheet location. During development, unfinished topics are shown as a plan and are not loaded. Launching an installed lesson directly does not require loading the Hub.
3. Provide movement relative to the camera, jump, Reset, and orbit on the baseline shoreline. The test recording stores the hero and camera state over time, the takeoff event, and landing. The visual replay reads the recording. Collision checks are performed separately via live simulation.
4. Introduce fixed time, seed, pause, step, A/B modes, and Reset. Document bindings in the Hub and each Lesson. Create a reproducible recording without an interface.
5. Create minimal common samples for the short path — neutral sky, noise map, water, pine needle card, slope, and cave fragment. Samples do not implement the target exercise.
6. Configure Work creation in the study branch according to STUDY.md. Verify dependency copying and the immutability of baseline links on a temporary example. Connect Editor- and PlayMode-tests, verify the build without UnityEditor in Runtime.

## Acceptance Testing S01

Launching Calibration directly and through the Hub yields the same geometry and parameters. Complete two cycles of loading and returning, compare recordings at the same time, verify state clearing, and perform a build. Record exact commands and unavailable checks in Evidence/S01.md. Next ID — L01.
