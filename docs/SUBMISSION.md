# Grid Escape — Project 3 documentation (draft)

CPSC 386 — optional extra credit, December 2026.

## Game and controls
Move with WASD or arrows through the grid; reach the green exit without touching the guard. Esc pauses/resumes. Hold R deliberately to restart a timed attempt; click reset to restart immediately. No jump or plate controls.

## Scene and scripts
MainMenu, Game and Win (shared success/failure result) are actual Unity scenes ported from Project 2, retaining Canvas hierarchy, anchors, typography, audio settings, timing display, and button positions. GameController generates the maze and actors, uses the existing camera and unlit sprite material, handles movement and outcomes. GridPathfinder implements A*; GuardBrain owns the FSM and GuardDecisionTree evaluates questions and leaves. SceneLoader, SceneUI, PauseManager, ResetHoldController, RelayRunClock, AudioDirector and AudioSettingsPanel are adapted from Project 2. GameController records the outcome separately from the run clock; successful escapes update best time and defeat records attempt time without setting a record. The current gameplay HUD has no textual guard state indicator; guard color and Console transition messages expose the FSM. Detection is Manhattan proximity, including across walls, not line of sight. Project3Tools runs logic checks and builds all three scenes.

## Technical requirements
FSM: Patrol follows waypoints, Chase targets the player, Return targets the home cell. Enter chase within four Manhattan cells; remain in chase within six; return after detection is lost; resume patrol at home. The distinct decision tree tests detection at its root and, if false, tests whether the guard is away from home and outside Patrol. Leaves request Chase, Return or Patrol; the FSM controls persistent state transitions. A* compares g+h, reconstructs the lowest-cost route via parent links, rejects walls and out-of-bounds cells, and returns null for unreachable goals. The guard moves to the first cell on that computed route each tick.

## Performance profiling — REQUIRED, NOT YET MEASURED
[Insert real Unity Profiler screenshot showing CPU Usage and GridEscape.AStar or GridEscape.GuardDecision here.]
Selected frame: [actual ms]. A* marker: [actual ms], [calls], [GC Alloc]. Explain whether the measured cost is small relative to the frame and why pathfinding runs only at guard ticks, not every rendered frame. The small-grid implementation uses a linear open list and allocates search collections per search; no performance improvement is claimed without measurements.

## Dependencies and disclosures
Unity 6000.6.4f1, URP 2D, Input System and uGUI from the Project 2 release. Course Week 12/13 notes informed AI and A*. Existing Project 2 presentation is ported, not reconstructed. Modified DotGothic16 (internal Relay Yard Pixel16; capital T alignment patch), copyright 2020 The DotGothic16 Project Authors, SIL OFL 1.1, exact source blob 8b3e8ce8ff43c37739cc88c8a8cd190a601e80b8; license included in source and copied to build. MusMus BGM 172 and 134 by watson (https://musmus.main.jp/), title and gameplay/results respectively; original synthesized interaction/escape cue. The prior commercial puzzle-clear recording is not retained. See THIRD_PARTY_NOTICES.md for separate music-source redistribution and academic-consent qualifications. Prior instructor consent for third-party work is not documented. ChatGPT assisted with source, repository and documentation; review the course policy before submission. Exact LTS compatibility not verified.

## Source and build
Source: https://github.com/monocap-tech/reimagined-fishstick/tree/cpsc386-project3-grid-escape
Build: [attach verified Windows ZIP or replace with playable WebGL link].
Verification status: implementation candidate; actual Unity execution and evidence pending.
