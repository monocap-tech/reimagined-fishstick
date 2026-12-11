# Dependency inventory

Course concepts (instructional references, not copied proprietary slides):
- Week 12 Tuesday, Nov 10: State Machines, Behavior Trees, and Decision Trees. Sense–decide–act; named states and transitions; hysteresis; yes/no decision nodes ending in actions. GuardBrain implements this separately from the decision tree.
- Week 13 Tuesday, Nov 17: Pathfinding and A*. Grid, cumulative g cost, Manhattan heuristic h, f=g+h, open and closed sets, parent reconstruction. GridPathfinder implements this directly without Assignment 13 source.
- Week 12 Thursday, Nov 12: Profiling and Debugging. CPU Usage, Record, select a frame, Hierarchy, sort by Time ms; distinguish PlayerLoop from EditorLoop. Custom markers aid measurement.
- Week 3: GameObjects, Components, Transform and orthographic camera. Runtime-generated 2D SpriteRenderers represent grid cells.
- Week 6: course Unity 6.3 LTS screenshot version 6000.3.23f1. Uses the same retained Canvas/Scaler/Text/Button pattern as Project 2 (Relay Yard), with a single scene and generated UI.
- Unity legacy keyboard input, built-in rendering, first-party uGUI 2.0.0; no external asset packages, pathfinding plugins, prior assignment or Fire Emblem work.

UI reference: monocap-tech/relay-yard main at 02ccf2b086a0a629e019cebd856cb2f4f04cfa39, Assets/Scripts/SceneUI.cs, PauseManager.cs, Assets/Scenes/Game.unity. Adapted its dark navy panels, cyan/amber accents, status band, objective band and pause/resume interaction. No exact scene, external font, or Project 2 audio imported. Built-in LegacyRuntime.ttf substituted for the missing modified DotGothic16 font.

All code and procedural geometric visuals in this candidate were generated with ChatGPT assistance; student review and course policy confirmation required. No third-party assets or tutorials were incorporated, aside from instructional concepts and Unity APIs.

### Modified DotGothic16 font (proposed reuse)

The exact modified `Assets/Font/DotGothic16-Regular.ttf` is retained in the original Project 2 release branch (`cpsc386-project2-release`, blob `8b3e8ce8ff43c37739cc88c8a8cd190a601e80b8`). Copyright 2020 The DotGothic16 Project Authors; SIL Open Font License 1.1. The license permits modification and bundling with software, and its copyright header declares no Reserved Font Name. If restored, preserve the full copyright and license notice (`licenses/DotGothic16-OFL.txt`) in the source and distributed build; the font remains under OFL. The previous migration limitation concerned binary transfer, not the license. Source: https://github.com/monocap-tech/reimagined-fishstick/blob/cpsc386-project2-release/licenses/DotGothic16-OFL.txt

**Academic consent:** Project 2 documentation records that CPSC 386 requires prior instructor consent for third-party work. That consent for the font is not documented in the available records. Reuse in Project 3 is conditional on satisfying this separate course requirement. The current Project 3 implementation still uses Unity's built-in font; do not claim the modified font is included until it is actually restored and verified.
