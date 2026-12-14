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

## Latest change: Odisha setting and chat handoff

- Updated the fictional setting to **Daya Harbour on the Odisha coast** in the design, title/location UI, world signs, journal, dialogue, and ending text. The investigator is **Arjun** and the enforcer is **Raghav**. Dialogue remains English; regional environment art and Odia localization remain future work.
- Expanded the existing `README.md` with a new-chat entry point, accepted user preferences, code map, build workflow, compatibility constraints, and next-work context. `DESIGN.md` and this file remain the design and verification references. No additional Markdown/agent file was needed.
- Recompiled all source, reran the 13 standalone story checks and nine in-editor story/save checks, rebuilt the Windows executable, and reran all **51 runtime checks**, with **zero logged runtime errors**.
- Inspected the updated title and journal screenshots in `Logs/Display`, confirming Odisha location text, Arjun's field notes, and Raghav in evidence text.
- Kept existing save fields, the legacy `sethu` interaction ID, and the `Karai Studio` publisher/save-directory identifier for save compatibility. These technical names do not describe the current fictional setting.

## Test method and limits

Runtime checks are activated only by the `--smoke-test <absolute-output-folder>` command-line arguments. They drive the real interaction/dialogue functions, use controlled player positions between checks, test a short physical walk and gate collision, and render the normal game UI. They do not simulate a full uninterrupted keyboard/mouse playthrough. Combat strikes in the logic check are invoked directly; their human timing and feel still need playtesting.

The test uses an isolated save file in its output folder and does not overwrite the player's normal local save. Hidden and batch runs passed logic checks but produced black screenshots; only the normal visible run was used to verify display output.

## Latest change: environment art benchmark

- Added three locally included CC0 Poly Haven FBX assets (cargo chest, drum and road barrier) and three 1K PBR surface sets (asphalt, concrete and corrugated iron). Downloaded 27 files with source MD5 verification; exact URLs and hashes are in `Assets/Art/Harbour/sources.json`, with credits and licensing beside it.
- Added a repeatable editor pipeline that imports normal/data textures correctly, converts roughness to Standard smoothness, normalizes model bounds and generates prefabs/materials. The barrier uses only its LOD2 mesh, avoiding six overlapping source detail variants. Cargo uses stacked chests and collision proxies; original interaction IDs and save fields remain.
- Added world-space PBR mapping with variable wetness, a single 128-pixel local reflection capture, warehouse roof/uprights/gutters, container doors, quay moorings, checkpoint barriers and distant crane silhouettes. Explicitly enabled realtime reflections because the existing game quality preset disabled them.
- Built the Windows executable and passed nine in-editor story/save checks. Evidence: `Logs/art-build.log`, `Logs/story-validation.txt`.
- The visible player passed **58 runtime checks with zero logged runtime errors** on the RTX 4070 Ti SUPER. The seven new checks verify three supported textured surface materials, three textured FBX models and an available reflection capture. Existing checks still cover all interactions, physical movement/gate collision, camera obstruction, both access routes, combat/defeat recovery, save/load and all endings. Evidence: `Logs/ArtDisplay/result.txt`, `Logs/art-player.log`.
- Inspected actual 1440 × 900 screenshots of the cargo area, harbour overview, title and warehouse interior. Evidence: `Logs/ArtDisplay/*.png`. This is a first environment pass; characters, the vehicle and most architecture still need authored art. Lower-end GPU performance and a complete manual playthrough remain unverified.

## Remaining manual checks

- Full mission navigation with keyboard and mouse, including comfortable camera sensitivity, readable clue locations, and intuitive NPC discovery.
- Combat timing, retreat behavior, and perceived difficulty in normal play.
- Arbitrary-resolution resizing, alternate aspect ratios, and performance on less capable PCs.
- Longer sessions, varied save/load points, and accessibility improvements.

The final realistic art target still requires authored characters and animation, vehicle art, richer architecture and a dedicated regional art review. The current deliverable is a playable mission with a first imported environment art benchmark.
