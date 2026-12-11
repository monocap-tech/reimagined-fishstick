# Grid Escape — Project 3 documentation (draft)

CPSC 386 — optional extra credit, December 2026.

## Game and controls
Grid Escape is a small top-down 2D maze. The player moves one orthogonal cell at a time with WASD or arrows. Walls block movement; the green cell is the exit. Contact with the guard ends the run; reaching the exit wins. R resets either outcome; Escape pauses/resumes, and Canvas buttons provide start, restart, resume, main menu and quit.

## Scene and scripts
The GridEscape scene contains a GameController that generates an orthographic camera, rectangular floor/wall/exit tiles, and two actor SpriteRenderers. It owns the input loop, actor positions, and game outcome. GridPathfinder implements A* on a four-neighbor unit-cost grid. GuardBrain owns the FSM and selects its destination; GuardDecisionTree evaluates explicit questions and leaves. GridEscapeUI generates a retained Canvas with scaled anchors, HUD, and menu/pause/outcome overlays, inspired by the previous Relay Yard project. Project3Tools contains editor-only logic checks and Windows build helper.

## Technical requirements
FSM: Patrol follows waypoints, Chase targets the player, Return targets the home cell. Enter chase within four Manhattan cells; remain in chase within six; return after detection is lost; resume patrol at home. The distinct decision tree tests detection at its root and, if false, tests whether the guard is away from home and outside Patrol. Leaves request Chase, Return or Patrol; the FSM controls persistent state transitions. A* compares g+h, reconstructs the lowest-cost route via parent links, rejects walls and out-of-bounds cells, and returns null for unreachable goals. The guard moves to the first cell on that computed route each tick.

## Performance profiling — REQUIRED, NOT YET MEASURED
[Insert real Unity Profiler screenshot showing CPU Usage and GridEscape.AStar or GridEscape.GuardDecision here.]
Selected frame: [actual ms]. A* marker: [actual ms], [calls], [GC Alloc]. Explain whether the measured cost is small relative to the frame and why pathfinding runs only at guard ticks, not every rendered frame. The small-grid implementation uses a linear open list and allocates search collections per search; no performance improvement is claimed without measurements.

## Dependencies and disclosures
Unity 6 LTS built-in renderer, keyboard input and first-party uGUI; procedural colored tiles. No third-party asset downloads or tutorials used. Course Week 12/13 notes informed the design; the previous Project 2 Relay Yard Canvas layout and palette informed the UI. Built-in Unity font replaces the missing modified DotGothic16. ChatGPT assisted with the source code, repository preparation and draft documentation. Student must review the code and course policy before submission.

### Modified DotGothic16 font (proposed reuse)

The exact modified `Assets/Font/DotGothic16-Regular.ttf` is retained in the original Project 2 release branch (`cpsc386-project2-release`, blob `8b3e8ce8ff43c37739cc88c8a8cd190a601e80b8`). Copyright 2020 The DotGothic16 Project Authors; SIL Open Font License 1.1. The license permits modification and bundling with software, and its copyright header declares no Reserved Font Name. If restored, preserve the full copyright and license notice (`licenses/DotGothic16-OFL.txt`) in the source and distributed build; the font remains under OFL. The previous migration limitation concerned binary transfer, not the license. Source: https://github.com/monocap-tech/reimagined-fishstick/blob/cpsc386-project2-release/licenses/DotGothic16-OFL.txt

**Academic consent:** Project 2 documentation records that CPSC 386 requires prior instructor consent for third-party work. That consent for the font is not documented in the available records. Reuse in Project 3 is conditional on satisfying this separate course requirement. The current Project 3 implementation still uses Unity's built-in font; do not claim the modified font is included until it is actually restored and verified.

## Source and build
Source: https://github.com/monocap-tech/reimagined-fishstick/tree/cpsc386-project3-grid-escape
Build: [attach verified Windows ZIP or replace with playable WebGL link].
Verification status: implementation candidate; actual Unity execution and evidence pending.
