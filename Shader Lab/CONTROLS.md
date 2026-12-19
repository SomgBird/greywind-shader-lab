# S01 · Calibration and Control

Open `Assets/Course/00_Start/Hub.unity` and press Play. Use the mouse to select "Open Calibration". The arrows scroll through the program. Next to the topic, you can see its duration and the path to the worksheet relative to `Shader Lab/`. The "Planned" row has no launch button. For direct entry, open `Assets/Course/00_Start/Calibration.unity` and press Play. In the editor, click into Game before entering.

| Key | Action |
|---|---|
| 1 / 2 | A — matte material, B — glossy. The cube and backpack swap. Both spheres retain Baseline materials. |
| C | Cycle through "Scale", "Depth", shore. Exits with a Reset from a recording or replay. |
| WASD, right mouse button, space | Move relative to the camera on the shore, hold the button and move the mouse for orbit. Press space on the ground to jump. Falling below −2.5 m returns you to the test scene. |
| P / period | Pause or resume / single 1/60 s step with stop. On other keyboard layouts, use the physical key immediately to the right of the US comma key. |
| F5 | Live automatic run-up and jump B–C. Records 111 states from 0 to 110. Time stops at the end. |
| F6 | Replay the last full recording without collisions. The supplied recording is available after a Reset. During an unfinished run, first wait for the stop or press R. |
| H / F9 | Hide or show the panel / record a frame without it. |
| R / Esc | Restore A, Baseline camera, hero, and local clock / exit to Hub. Files and Work are saved. |

## What to verify

On the first view, there are 11 divisions from linear 0 to 1 with a step of 0.1. In sRGB, the brightness difference between neighbors looks uneven. Check the red, green, and blue vertices under the scale. On the left, each height division represents 25 cm. On the right, each depth division represents 50 cm. Long marks run every meter. The plane under the test scene sets the horizontal.

Press C twice. The camera in the open area is 6 m away from the point above the hero, looking down at a 25° angle, vertical FOV 60°. Try to pass the edge without jumping, then pass it with a jump from the ochre stripe. For a control run, press F5. In the Baseline recording, takeoff occurs at tick 29 and landing at tick 70. Press F6, then P in flight. Capture a frame with F9 in each mode at the same step number. The position of the hero and camera must match. The change in the backpack highlight is visible in both [A](Evidence/S01/JumpA.png) and [B](Evidence/S01/JumpB.png) at t = 50/60 s.

## Where to find the result

In Editor, open `Captures/S01/`, in Player — `%USERPROFILE%/AppData/LocalLow/DefaultCompany/Shader Lab/Captures/S01/`. Each snapshot receives its own UTC-stamped folder. Inside, there are `Frame.png` 1280×720, `Record.json` with parameters, and also `Track.json` during recording or replay. In Game, the preview size depends on the window, the frame remains 16:9. Studio cameras have an FOV of 34°. Exposure is constant, post-processing is off.

For exact repetition, launch the built Player from the project folder with the `-greywind-export` key. It will transition from Hub to the test scene, record scale A at moment zero and variants A and B at step 50, then close. Folder paths will appear in the log. [Commands and results](Evidence/S01.md).
