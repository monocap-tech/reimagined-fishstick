# Verification — pending Unity execution
1. Open in 6000.6.4f1 (Project 2 baseline); confirm required LTS compatibility. Open MainMenu, verify no compilation or runtime errors. Check serialized menu, HUD and result positions at 1920x1080 and resized Game view. Verify typography, button callbacks, audio sliders/mute/test, scene changes and one persistent AudioDirector.
2. Project 3 > Run Logic Checks; confirm success in Console. Play from MainMenu, move orthogonally, test wall collision and guard states Patrol → Chase → Return → Patrol. Confirm path bends around obstacles.
3. Test hold-R cancellation and completion, mouse reset, pause and resume with time frozen, main menu from pause, both caught and escaped outcomes in Win, retry, best time updated only by wins. Verify font and music; confirm course consent and source distribution conditions.
4. Window > Analysis > Profiler > CPU Usage, Record Play Mode while guard moves. Select guard-update frame; inspect GridEscape.AStar under PlayerLoop, record frame time, marker time, Calls, GC Alloc, capture real screenshot. Explain measurements in final Word/PDF.
5. Project 3 > Build Windows. Launch executable, verify menu/game/results and settings. ZIP full folder with notices/license. Source link and completed document go to Canvas.
No runtime checks, profiling, build, or submission are claimed complete.

Regression: verify the visible Result Title under Grid Escape Modern UI reads Caught! (red) on capture and Escaped! (cyan) on success. The former resultTitle binding pointed to the disabled legacy Canvas; fixed to active Text fileID 1479112721. No layout changes. Runtime retest pending.

Closure retests: hold R through scene reload for several seconds: only one reset until release; verify new R press works. Arrow keys during play must not move UI focus; mouse reset works, pause buttons remain usable. Confirm outcome title independent of clock and guard state via actor color/Console (text label deliberately removed in user commit c594244). Disabled legacy Canvas roots removed; check visible composition against prior scene. All checks pending Unity execution.
