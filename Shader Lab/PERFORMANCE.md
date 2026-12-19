# Reproducible Experiment

## General Protocol

The goal of the final is approximately 60 fps at 1920 × 1080 on an RTX 3060 class PC. This is approximately 16.67 ms per frame. Specify the actual hardware. For PS1, explicitly separate output and internal resolution. If the GPU module is unavailable, enter "no data" with a reason and do not include GPU time in the FPS.

1. Record the build, graphics API, versions, driver, power, quality, HDR, MSAA, resolution, frame limits, shadow distances, and seed. For comparison, disable VSync, FPS limits, and dynamic resolution. Record window dimensions and background loads.
2. Launch the Player. Separate warm-up variants and loading from steady-state operation. Do not mix Development with a regular build. Conduct cause analysis with markers; final control is without heavy diagnostics. Do not measure frames with an active Frame Debugger.
3. Compare one variable. For the first lessons, a short series of identical frames with noted variance is sufficient. For L20–26 and gain conclusions, conduct at least 3 runs of 60 s for each combination of mode and control viewpoint. Repeat a short clip cyclically without reloading. Change A/B order, use the same path. Measure cold loading with your own series.
4. Save the Baseline frame durations. For p95 and p99, take the sorted value with the ordinal number ceil(p × N), counting from one. Calculate metrics for each run. For the summary, show the median and variance across three runs. Do not average FPS instead of analyzing time.
5. Record the main and render threads, GPU time if available, waits, calls, state changes, memory, and visible objects. These times may overlap. Compare frames and image loss. If the difference is within the variance, the conclusion is "insufficient data on gain."

## Matrices

- L20. Geometry detailed/LOD × material full/simplified. Two cameras, one recording per configuration in each run.
- L21. Steps of 1,000, 10,000, and 50,000. Start with baseline Forward. Strict pair for GPU Resident Drawer — Forward+ with GRD off/on with identical other settings. Check real exceptions in the Alpha version, exclude static batching of compared objects.
- L22. Map CPU and GPU with the same boundaries and activation rules. Check ID of small samples outside of timings. For a large set in a frame, do not perform synchronous reading during measurements. In case of memory shortage, stop load growth and save the last verified step.
- L23. Repeat the transition at the start and at a 100 km offset. Record read time, activation, reset or save phases, peak memory. Repeat the first cold transition and a separate series after warm-up.
- L24–25. For 100, 500, 2,000 agents — empty port, behavior only, recording with animation, recording in a fixed pose, full system. Compare skeleton and VAT on one recording. Count actually visible objects and distribution by modes. Do not subtract independent profiles as exact subsystem time.
- L26. Two series for four profiles and baseline, measurements of the selected version and Baseline frame from the summit and in the forest. The report covers cold start, steady movement, and the worst transition.
