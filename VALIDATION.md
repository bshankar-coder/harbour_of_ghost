# Validation status

Validated on 14 December 2026 using Unity 6000.4.4f1, Windows x64, and an NVIDIA GeForce RTX 4070 Ti SUPER with Direct3D 11.

## Passed

- Unity imported and compiled the project, generated the scene, and built `Builds/Windows/HarbourOfGhosts.exe` successfully. Final build size reported by Unity: 147,346,809 bytes. Evidence: `HARBOUR_BUILD_OK` in `Logs/build.log`.
- Nine in-editor story/save checks passed, including a Unity JSON save-state round trip. Evidence: `Logs/story-validation.txt`.
- 13 separate executable checks passed against the actual `CaseState` source for evidence deduplication, ending prerequisites, coercion, and relationship changes. Evidence: `Logs/story-check.log`.
- The final visible player run passed **51 runtime checks with zero logged runtime errors**. Evidence: `Logs/Display/result.txt`, `Logs/player-display.log`.
- Runtime coverage: world/title initialization; walking on ground; locked gate physically blocking movement; camera retracting before hitting a building; all nine interaction targets reachable from nearby positions; collecting all four clues; promise and trust progression; evidence-backed handler dialogue; keycard and bypass gate routes; peaceful resolution; valid strikes incapacitating the enforcer; enemy windup/damage; defeat/retry; isolated save/load; all three ending outcomes; locked ending options after coercion.
- Inspected screenshots from the actual rendered player at 1440 × 900: title, harbour, journal, final decision, and Daybreak epilogue. Fixed world text drawing through geometry and overlapping HUD/journal content, rebuilt, and inspected the updated screenshots. Evidence: `Logs/Display/*.png`.

The initial license block was resolved by the user's Unity activation. No current build blocker remains.

## Test method and limits

Runtime checks are activated only by the `--smoke-test <absolute-output-folder>` command-line arguments. They drive the real interaction/dialogue functions, use controlled player positions between checks, test a short physical walk and gate collision, and render the normal game UI. They do not simulate a full uninterrupted keyboard/mouse playthrough. Combat strikes in the logic check are invoked directly; their human timing and feel still need playtesting.

The test uses an isolated save file in its output folder and does not overwrite the player's normal local save. Hidden and batch runs passed logic checks but produced black screenshots; only the normal visible run was used to verify display output.

## Remaining manual checks

- Full mission navigation with keyboard and mouse, including comfortable camera sensitivity, readable clue locations, and intuitive NPC discovery.
- Combat timing, retreat behavior, and perceived difficulty in normal play.
- Arbitrary-resolution resizing, alternate aspect ratios, and performance on less capable PCs.
- Longer sessions, varied save/load points, and accessibility improvements.

The realistic art target still requires authored character models, animation, textures, and a dedicated art pass. This deliverable is a playable procedural blockout.
