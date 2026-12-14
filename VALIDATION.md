# Validation status

## Latest change: closer exploration and conversation cameras

- Reduced the shoulder camera boom from 4.3 to 2.25 metres, retaining collision retraction. NPC dialogue uses a roughly 1.75-metre head-focused camera at 45-degree field of view, with speakers facing Arjun and a lower dialogue panel. Leaving dialogue restores the orbit and 60-degree field of view. Evidence and archive panels retain their existing layout. The flashlight dims during NPC dialogue to prevent washed-out faces.
- Source compilation and 13 standalone story checks passed. The Windows build passed nine editor story/save checks. The camera runtime suite passed 81 checks with zero logged errors, including close-ups for all three NPCs, face placement above the dialogue panel, restoration on exit, evidence-panel isolation and existing mission/collision checks. Evidence: `Logs/camera-build.log`, `Logs/CameraFinal/result.txt`, `Logs/camera-final-player.log`. Rendered captures are in `Logs/CameraFinal`. Camera feel during a complete manual playthrough remains unverified.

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

## Latest change: characters, vehicle and graphics completion pass

- Added four Microsoft Rocketbox humanoids and four idle/walk/run motion clips under MIT, retaining the complete license in `Assets/Art/Characters/LICENSE.md` and the Windows build's `ThirdPartyNotices.txt`. Verified 26 source files against Git blob hashes, converted source TGA textures to 1K PNG, and recorded derived SHA-256 hashes in `sources.json`. Stock casting and final regional art limits are described in `CREDITS.md`.
- Built distinct character prefabs and humanoid avatars for Arjun, Meera, Dev and Raghav, plus blend-tree controllers with in-place retargeted motion. Movement drives animation using controller velocity; nearby stationary NPCs turn towards the player. Animation pauses with gameplay. The short strike pose aligns the actual upper-arm/forearm bone directions, avoiding assumptions about source bone axes.
- Added an original multipart sedan mesh/prefab with body/cabin, glazing, tyres/rims, handles, mirrors, lights, grille and wipers. Added modular building windows/sills/downpipes, parapets/tanks, AC/awning, quay details, pallets, clue-object detail and archive desk/computer parts. Existing building collision and mission interaction IDs remain.
- Added a wave grid with night-sky Fresnel colour and directional highlights, additive local rain hidden inside Warehouse 03, soft transparent puddles, and quarter-resolution bloom with gentle grading. Screenshot review caught and corrected dark rain streaks and broad orange ocean reflection artifacts.
- Final Windows build succeeded: **205,443,428 bytes** reported by Unity, with **nine story/save checks passed**. No C# or shader compiler errors/warnings were found in the final build log. Evidence: `Logs/graphics2-build.log`, `Logs/story-validation.txt`.
- Final visible run passed **70 runtime checks with zero logged runtime errors**, on the RTX 4070 Ti SUPER. Twelve additional checks cover the four humanoids, sedan/collider, water grid/shader, lens shader, retargeted skeletal motion, no root drift, forward strike reach, animation pausing and indoor rain suppression. All previous mission, collision/camera, save/load, combat/retry and ending checks still passed. Evidence: `Logs/GraphicsFinal/result.txt`, `Logs/graphics-final-player.log`.
- Inspected actual 1440 × 900 screenshots of the full sedan and Dev, Arjun, Meera facing the visitor, the strike pose, cargo area, corrected waterfront/rain, and the warehouse/archive. Thirteen captures are in `Logs/GraphicsFinal`. This remains a controlled runtime/visual check, not a complete uninterrupted manual playthrough or a GPU performance benchmark.

The current deliverable is a playable graphics benchmark with animated humans, a mesh vehicle and dressed harbour. Final visual production still needs bespoke regional character/clothing design, facial/dialogue performance, polished combat/foot placement, richer architecture/signage, cinematics and scalable quality/performance work. Rain suppression uses the warehouse bounds and water uses an approximate sky reflection; neither is a physical weather/ocean simulation.
