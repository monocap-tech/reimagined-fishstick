# Grid Escape — CPSC 386 Project 3

Ported presentation from the original Relay Yard release (dfe65d9), preserving actual serialized Canvas layouts, modified font, scene architecture, music and audio settings. The platforming puzzle is replaced with one orthogonal maze and an autonomous guard.

**Candidate — import, Play Mode, profiler, build and submission are not verified.**

## Open
Clone branch `cpsc386-project3-grid-escape`. Open in the same editor as Project 2 (6000.6.4f1); confirm course Unity 6 LTS compatibility separately (do not downgrade silently). Open Assets/Scenes/MainMenu.unity and press Play. Build order MainMenu → Game → Win (shared outcome scene).

## Controls
WASD or arrows: four-direction grid movement. Esc: pause/resume. Hold R ~0.9s: restart to avoid accidental loss of a timed attempt; click reset for immediate restart. Mouse: menus/audio. No jump or plate actions. Orange trail shows guard path. Reach green without contact; result scene handles both outcomes. Only successful escapes set best time.

Project 3 > Run Logic Checks; Project 3 > Build Windows. Zip whole Builds/Windows folder including notices/license. See docs/VERIFICATION.md and docs/SUBMISSION.md. Existing Project 2 music and font are reused with attribution; see THIRD_PARTY_NOTICES.md for distribution and consent questions. No commercial puzzle-clear jingle retained.
