# Harbour of Ghosts

A third-person investigative RPG prototype for Windows. Explore an original harbour on the Odisha coast, collect evidence, build or break trust, and reach one of three endings.

Read [DESIGN.md](DESIGN.md) for the complete concept, scope, and engine decision.

## Continue in a new chat

Open this same project folder in the new chat and ask the agent to read `README.md`, `DESIGN.md`, and `VALIDATION.md` before making changes. These files are the persistent project context; a separate agent-instructions file is not needed for the current scope.

- **Accepted direction:** single-player Windows PC, third-person camera, realistic visual target. Exploration/secrets first, story and relationship choices second, occasional combat. Three endings. The latest setting decision is **Odisha**, using fictional **Daya Harbour**. Arjun is the investigator, Meera the source, Dev the handler, and Raghav the enforcer. *Vikram* remains a mood reference.
- **Current implementation:** Unity 6 **6000.4.4f1**, built-in renderer, one playable harbour mission. Four textured, rigged human models now use idle/walk/run animation and a procedural strike pose. The world has a detailed original sedan, imported cargo/drums/barriers, PBR surfaces, wet reflections, animated water, outdoor rain, bloom/grading, modular building details and readable clue props. This is a graphics benchmark; bespoke character likenesses, polished combat animation and final architecture remain production work. See `DESIGN.md` and `VALIDATION.md` for scope and verification.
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

The exploration camera sits about 2.3 metres behind Arjun. Speaking with Meera, Dev or Raghav switches to a close-up with the dialogue panel below their face; leaving the conversation restores your orbit view. The flashlight dims during conversations for clearer faces.

Dev is by his car near the starting checkpoint; Meera is in the west courtyard. Explore the loading yard to the east and service alley to the west. Warehouse 03 is north. Evidence appears as small amber markers on objects. Inspect with E, and use the journal for reminders. The security enforcer can be persuaded if you find the right recording. You can back out of the archive decision to investigate more.

## Edit / build

Open this folder in Unity **6000.4.4f1**. Open `Assets/Scenes/Harbour.unity` and press Play. Use **Harbour → Build Windows prototype** to regenerate the bootstrap scene, run story/save checks, and build Windows x64. The world is created at runtime from the scripts; edit the layout in `HarbourWorld.cs`.

Command line, from PowerShell in this directory:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.4.4f1\Editor\Unity.exe' -batchmode -nographics -quit -projectPath $PWD.Path -executeMethod PrototypeBuild.Build -logFile "$PWD\Logs\build.log"
```

The build requires an activated Unity editor and the Windows build module. The project uses Unity's built-in modules (including Animation) and renderer, with no third-party code packages. Environment art is CC0 from Poly Haven; see [environment credits](Assets/Art/Harbour/LICENSE.md). Human models and motion use Microsoft Rocketbox under MIT; see [character credits](Assets/Art/Characters/CREDITS.md) and the included license. The Windows build includes `ThirdPartyNotices.txt`. Assets are local; no downloads are needed to build or play. Generated Unity caches and Windows builds are excluded by `.gitignore`.

The build regenerates the environment materials and prefabs using `Assets/Editor/HarbourArtBuild.cs`. You can also use **Harbour → Rebuild environment art**. Source FBXs and textures live in `Assets/Art/Harbour`; generated, editable Unity materials/prefabs live in `Assets/Resources/HarbourArt`. The world-space PBR shader keeps texture scale consistent on differently sized buildings. `HarbourArt.cs` handles prop placement, environment details, lighting quality and one local reflection capture.

`HarbourCharacterBuild.cs` imports the four humanoids, configures in-place retargeted animation, and generates `Assets/Resources/HarbourCharacters` prefabs, materials and blend-tree controllers. `HarbourActor.cs` drives movement, nearby-NPC facing, animation pausing and the additive strike pose. `HarbourVehicleBuild.cs` is the original sedan mesh source and regenerates its prefab/meshes; **Harbour → Rebuild sedan model** runs it separately. `HarbourDetails.cs`, `HarbourWeather.cs` and `HarbourLens.cs` provide building/clue dressing, waves, local rain and the camera effect. `PrototypeBuild.Build` runs all three asset builders before building Windows.

The single save is `harbour-case.json` in Unity's persistent data directory (normally `%USERPROFILE%\AppData\LocalLow\Karai Studio\Harbour of Ghosts`). Restarting does not overwrite it until you save. There is no autosave.

## Status and limitations

This is a playable graphics benchmark, not final realistic art. Humans are stock rigged models with basic locomotion and a procedural strike, rather than bespoke Odisha character art or finished combat animation. Buildings use dressed modular geometry; the car is an original mesh model with simple collision. Water and rain are lightweight visual effects rather than a fluid/weather simulation. One close-range enforcer encounter stands in for a future polished boss; no shooting or stealth system is included. Conversations and journal screens pause character/enemy actions. English text, one mission, one save slot, keyboard/mouse input. No gamepad support, facial performance or voice acting yet.

The Windows build succeeded. The final graphics run passed 70 checks with zero logged runtime errors; these include loaded humanoids/vehicle/PBR/water/reflection assets, retargeted skeletal movement, in-place animation, strike reach, animation pausing, indoor rain suppression, clue reachability, all three endings, gate collision, camera clearance, save/load, combat, and defeat recovery. Automated progression uses controlled positions and calls the game's actual interaction/dialogue functions. This does not replace a complete manual playthrough or validate combat feel. See `VALIDATION.md` for evidence and remaining manual checks.

Screenshots from the latest graphics build are in `Logs/GraphicsFinal`; earlier environment/blockout captures remain in `Logs/ArtDisplay` and `Logs/Display`. To repeat the runtime checks, launch the executable normally with `--smoke-test` followed by an absolute output directory. The test opens a game window, writes screenshots and an isolated test save there, then exits. Hidden or batch runs may produce black screenshots; use a visible window for display validation.
