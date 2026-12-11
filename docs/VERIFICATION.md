# Verification and closure

Status: NOT RUN IN UNITY. No Unity Editor or build tool was available in the authoring environment. The checks below are instructions and expected behavior, not results.

1. Import in Unity 6 LTS and check Console (zero errors). Open GridEscape scene, enter Play, click START. Check HUD and buttons at 16:9 and at a resized Game view.
2. Project 3 > Run Logic Checks: expected one success message after A* detour, invalid/unreachable/same-cell tests and all FSM transition assertions.
3. Hold direction against walls; player must not move into them. Approach guard to trigger Chase; move away until distance exceeds six to trigger Return; wait at a safe distance until Patrol resumes. Observe state label and logs. The orange-brown trail marks the actual A* route; guard advances one cell every tick.
4. Demonstrate caught and escaped overlays, Play Again, R restart, pause/resume via Escape and buttons, and Main Menu. Verify guard and player stop while paused and resume without time jumps. From start the exit is reachable via the upper opening of the first wall and lower opening of the second wall; avoid guard.
5. Window > Analysis > Profiler; select CPU Usage, target Play Mode, Record, play for several seconds while moving near the guard. Stop recording; select a frame with GridEscape.AStar under PlayerLoop in Hierarchy or Timeline; expand the row. Record Time ms, Calls and GC Alloc for the marker and total frame time. Capture a screenshot with selected frame and marker. If marker is absent, select a guard-update frame (~0.36s cadence). Do not invent metrics.
6. Project 3 > Build Windows. Launch executable outside Editor; verify controls, win/lose/restart. Zip entire Builds/Windows folder. Unity may require Windows build support module.
7. Fill actual observations and embed profiler screenshot in the PDF or Word submission document. Verify Canvas requirements and source accessibility. Submit via Canvas by deadline.

Evidence ledger:
- Import/compile: PENDING
- Logic checks: PENDING
- Gameplay: PENDING
- Profiler screenshot + measured explanation: PENDING
- Windows build and launch: PENDING
- Final PDF/Word and submission: PENDING

Do not tag a verified submission until all required gates pass.
