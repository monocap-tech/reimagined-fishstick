# Dependency inventory

Course concepts (instructional references, not copied proprietary slides):
- Week 12 Tuesday, Nov 10: State Machines, Behavior Trees, and Decision Trees. Sense–decide–act; named states and transitions; hysteresis; yes/no decision nodes ending in actions. GuardBrain implements this separately from the decision tree.
- Week 13 Tuesday, Nov 17: Pathfinding and A*. Grid, cumulative g cost, Manhattan heuristic h, f=g+h, open and closed sets, parent reconstruction. GridPathfinder implements this directly without Assignment 13 source.
- Week 12 Thursday, Nov 12: Profiling and Debugging. CPU Usage, Record, select a frame, Hierarchy, sort by Time ms; distinguish PlayerLoop from EditorLoop. Custom markers aid measurement.
- Week 3: GameObjects, Components, Transform and orthographic camera. Runtime-generated 2D SpriteRenderers represent grid cells.
- Week 6: course Unity 6.3 LTS screenshot version 6000.3.23f1. This project deliberately uses simple IMGUI instead of course Canvas/TMP to avoid dependencies; the Project 3 requirements recovered do not mandate Canvas.
- Unity legacy keyboard input, built-in rendering, built-in IMGUI; no external asset packages, pathfinding plugins, prior assignment or Fire Emblem work.

All code and procedural geometric visuals in this candidate were generated with ChatGPT assistance; student review and course policy confirmation required. No third-party assets or tutorials were incorporated, aside from instructional concepts and Unity APIs.
