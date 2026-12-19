# How to write and build a single lesson

Use the Tasks card and the Lessons worksheet with the same number. The worksheet is the Baseline scenario. In the project, write a standalone Lesson.md according to the [template](Templates/LESSON.md), linked to actual scene objects. Do not copy the task to the educational text.

1. First, formulate the prediction and the observed result. Specify object names, camera position, baseline values, and units. Provide a brief explanation of the mechanism before the editor steps.
2. Provide a small broken-down example with different inputs. Show at least one intermediate signal. For math, run a number through the formula; for performance, show a readable example of marker interpretation. Fictional measurements are unacceptable.
3. Prepare the Baseline and Experiment. In the Baseline state, the scene must be useful without the solution. In the Experiment, specify the edit points, their inputs, and the expected range. An empty branch must compile and yield a meaningful result. Do not leave exceptions, pink materials, or automatically failing tests.
4. For L01–05, start with a manual implementation, repeat it in the graph, show the generated code, and measure. For repeating math in L02–05, move one function to .hlsl and connect it to the graph. For L06–08, map only general capabilities. For subsequent topics, justify the separation. Do not require the simulation of compute or an arbitrary pass using a standard graph.
5. Break down actions by time from the worksheet. For each stage, explicitly state what the student sees at the end, one likely error, and a way to verify the result. Provide hints by levels. Full solutions are excluded.
6. Prepare a numerical test or structural check and an independent visual scenario. In Reference/README.md, label the mode, angle, and origin of the reference. If no record exists, leave a fair description of the expected behavior and an open status.
7. Check clean opening, copying to Work, Reset, and the absence of effect leaks on the adjacent topic. Links from Lesson must work in the repository root; materials and controls must work in Player without access to the baseline Markdown.
