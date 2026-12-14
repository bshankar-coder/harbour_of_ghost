# Harbour of Ghosts

A third-person investigative RPG prototype for Windows. Explore an original harbour on the Odisha coast, collect evidence, build or break trust, and reach one of three endings.

Read [DESIGN.md](DESIGN.md) for the complete concept, scope, and engine decision.

## Continue in a new chat

Open this same project folder in the new chat and ask the agent to read `README.md`, `DESIGN.md`, and `VALIDATION.md` before making changes. These files are the persistent project context; a separate agent-instructions file is not needed for the current scope.

- **Accepted direction:** single-player Windows PC, third-person camera, realistic visual target. Exploration/secrets first, story and relationship choices second, occasional combat. Three endings. The latest setting decision is **Odisha**, using fictional **Daya Harbour**. Arjun is the investigator, Meera the source, Dev the handler, and Raghav the enforcer. *Vikram* remains a mood reference.
- **Current implementation:** Unity 6 **6000.4.4f1**, built-in renderer, one playable harbour mission with a first environment art pass: imported textured FBX cargo, drums and barriers, 1K PBR road/building/steel surfaces, wet reflections, warehouse details and dock silhouettes. Characters and the vehicle remain blockouts. `DESIGN.md` separates implemented features from proposed future scope. See `VALIDATION.md` for checks actually run and remaining manual checks.
- **Code map:** `Assets/Scripts/HarbourWorld.cs` creates the environment at runtime; `HarbourGame.cs` owns interactions, dialogue, progression, and saves; `CaseState.cs` owns evidence and ending rules; `HarbourUI.cs` draws the interface; `ThirdPersonAgent.cs` handles player/camera and enforcer movement. `HarbourSmoke.cs` runs opt-in runtime checks. `Assets/Editor/PrototypeBuild.cs` generates the bootstrap scene, runs story/save checks, and builds Windows.
- **Compatibility:** internal interaction ID `sethu` still identifies Raghav, and publisher/save-directory identifier `Karai Studio` is retained so existing saves continue to load. These are legacy technical identifiers, not the current setting. Do not rename save fields/IDs or relocate the save directory without a migration plan.
- **Workflow:** make authorized changes, build using the command below, run checks appropriate to the change, and update these existing docs with meaningful decisions and validation results. Do not edit generated `Library`, `Temp`, or build output as source. Unity is installed and activated; if the sandbox blocks its license/cache folders or GUI launch, request the required execution escalation.
- **Next production work:** manual playtesting and a small realistic art benchmark before expanding the map. Movement feel, clue visibility, combat timing, Odisha art/cultural detail, and Odia localization still need dedicated work. Follow the user's next request; this is context, not authorization to expand scope automatically.

Suggested first message in a new chat: "Continue this project. Read README.md, DESIGN.md, and VALIDATION.md first. My next change is: ..."

## Play

Double-click **Play Harbour of Ghosts.cmd** in this folder, or run `Builds/Windows/HarbourOfGhosts.exe`. A Windows x64 development build is included. Keep the accompanying `HarbourOfGhosts_Data` folder and DLLs beside the executable. The title screen has Begin Investigation and Continue Saved Case options; press Escape in play for controls and save/load.

| Control | Action |
| --- | --- |
| WASD / mouse | Move / orbit camera |
| Left Shift | Sprint |
| E | Inspect, speak, use |
| J | Case journal and ending requirements |
| F | Flashlight |
| Left click | Close-range strike |
| Number keys / mouse | Choose dialogue |
| F5 / F9 | Save / load one local slot |
| M | Mute |
| Escape | Pause / close conversation or journal |
| R after defeat | Retry encounter |

## First mission

Dev is by his car near the starting checkpoint; Meera is in the west courtyard. Explore the loading yard to the east and service alley to the west. Warehouse 03 is north. Evidence appears as small amber markers on objects. Inspect with E, and use the journal for reminders. The security enforcer can be persuaded if you find the right recording. You can back out of the archive decision to investigate more.

## Edit / build

Open this folder in Unity **6000.4.4f1**. Open `Assets/Scenes/Harbour.unity` and press Play. Use **Harbour → Build Windows prototype** to regenerate the bootstrap scene, run story/save checks, and build Windows x64. The world is created at runtime from the scripts; edit the layout in `HarbourWorld.cs`.

Command line, from PowerShell in this directory:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.4.4f1\Editor\Unity.exe' -batchmode -nographics -quit -projectPath $PWD.Path -executeMethod PrototypeBuild.Build -logFile "$PWD\Logs\build.log"
```

The build requires an activated Unity editor and the Windows build module. The project uses Unity's built-in modules and renderer, with no third-party code packages. Downloaded environment art is CC0 from Poly Haven; see [asset credits](Assets/Art/Harbour/LICENSE.md) and the pinned source manifest beside it. Assets are included locally; no downloads are needed to build or play. Generated Unity caches and Windows builds are excluded by `.gitignore`.

The build regenerates the environment materials and prefabs using `Assets/Editor/HarbourArtBuild.cs`. You can also use **Harbour → Rebuild environment art**. Source FBXs and textures live in `Assets/Art/Harbour`; generated, editable Unity materials/prefabs live in `Assets/Resources/HarbourArt`. The world-space PBR shader keeps texture scale consistent on differently sized buildings. `HarbourArt.cs` handles prop placement, environment details, lighting quality and one local reflection capture.

The single save is `harbour-case.json` in Unity's persistent data directory (normally `%USERPROFILE%\AppData\LocalLow\Karai Studio\Harbour of Ghosts`). Restarting does not overwrite it until you save. There is no autosave.

## Status and limitations

This is an environment art benchmark with real textured prop models and PBR surfaces, not final realistic art. Buildings still use simple modular geometry; characters use primitive geometry and simple limb motion, and the vehicle remains a blockout. One close-range enforcer encounter stands in for a future polished boss; no shooting or stealth system is included. Conversations and journal screens pause character/enemy actions. English text, one mission, one save slot, keyboard/mouse input. No gamepad support or voice acting yet.

The Windows build succeeded. The environment art run passed 58 checks with zero logged runtime errors; these include loaded model/PBR/reflection assets, clue reachability, all three endings, gate collision, camera clearance, save/load, combat, and defeat recovery. Automated progression uses controlled positions and calls the game's actual interaction/dialogue functions. This does not replace a complete manual playthrough or validate combat feel. See `VALIDATION.md` for evidence and remaining manual checks.

Screenshots from the environment art build are in `Logs/ArtDisplay` (the earlier blockout captures remain in `Logs/Display`). To repeat the runtime checks, launch the executable normally with `--smoke-test` followed by an absolute output directory. The test opens a game window, writes screenshots and an isolated test save there, then exits. Hidden or batch runs may produce black screenshots; use a visible window for display validation.
