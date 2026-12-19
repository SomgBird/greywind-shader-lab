# 24. Port Residents and Their Behavior

[NPC Crowds](../COURSE.md) · 4 h · C# + Profiler<br>
Suggested preparation — [20](../Lessons/20_RidgeView.md) · [21](../Lessons/21_ForestScale.md)

**How can you free up CPU budget for graphics while keeping vital actions outside the camera's view?**

## Getting started

[S01 controls](../CONTROLS.md) · 1/2 — A/B, C — camera, P — pause, period — step, R — reset, H — HUD, F9 — capture, Esc — Hub. On the shore, use WASD, the right mouse button and Space. F5 records and F6 replays.

Open `Assets/Course/06_Crowds/24_PortSimulation/Scenes/PortSimulation.unity` in Unity. Run Baseline, make a prediction and [create your working copy](../STUDY.md). Make all exercise changes in this lesson's Work folder. Times below show hours and minutes from the start of the lesson.

## Key idea

Visibility, update frequency, and game significance are different attributes. Distributing neighbors into cells reduces the number of candidates at moderate density. A fixed step and agent ID allow for recording and repeating state. A participant of a mandatory event must not depend on model visibility.

## Starting scene

A port with a market, a pier, and a lighthouse. A simple state machine, an unloading queue, an agent with an assigned arrival deadline, and a mode without models. Input 100, 500, or 2,000 records.

## Lesson plan

| Elapsed time | Task |
| --- | --- |
| 0:00–0:30 | Fix the scenario and simulation time. Place markers for neighbor search, target selection, movement, and view data preparation. |
| 0:30–1:40 | Compare a brute-force search with a spatial grid. Check neighbors at the boundary and in a dense queue. For a small group, map sets in the same state. |
| 1:40–3:05 | Distribute solutions across ticks, introduce significance and visual pose interpolation. For a mandatory event, leave reliable delivery regardless of the camera. |
| 3:05–4:00 | Turn away from the port until the checkpoint time and return. Save the movement record with stable IDs, clips, and phases for the next lesson. |

## Check your result

- [ ] For the Baseline group, after radius filtering, the sets of neighbors match. The event at the lighthouse triggers exactly once in the given window and with hidden models.
- [ ] Upon turning, residents continue their path. The dense queue is measured separately. Identify the computation that limits performance at the selected load.
- [ ] Save the result in your working copy. Reopen it, explain what you observed and repeat the experiment.

## What to save

CPU profile, comparison of search, and reproducible movement recording without camera dependency.

Record one difference between your prediction and the result. If they match, describe an edge case that could change your conclusion. Follow the [measurement protocol](../PERFORMANCE.md).

<details>
<summary>Hint 1 · Question</summary>

What should an invisible resident do if an event depends on it?

</details>

<details>
<summary>Hint 2 · Troubleshooting</summary>

The character is late when the camera is turned away. Check if the visibility flag is used as permission to advance game time.

</details>

<details>
<summary>Hint 3 · Isolate the cause</summary>

Keep one test object, freeze time and display the state immediately before the operation in question. Repeat the first test case in isolation. Give the agent two observations and ask what to check next without requesting code.

</details>

## Apply what you learned

Which decisions can you update less often for a passerby but must make immediately for a merchant during a transaction?

## Resources

[17 · GPU Profiler](https://docs.unity.com/en-us/engine/7000.0/manual/analysis/graphics-performance-profiling/profile-rendering/profiler-gpu) · [18 · CullingGroup](https://docs.unity.com/en-us/engine/7000.0/manual/cameras/occlusion-culling/culling-group-api/api)

[Lesson notes](../Templates/NOTE.md) · [Course outline](../COURSE.md)
