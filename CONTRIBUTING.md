# Developing Clarity

## Setup

You need a local copy of Project Hospital, the [.NET SDK](https://dotnet.microsoft.com/download), Git and a C# editor. [ILSpy](https://github.com/icsharpcode/ILSpy) is useful for understanding the game's classes, but not needed just to compile Clarity.

Clone this repository and open the folder in your editor. In PowerShell, from the repository root:

```powershell
dotnet build -c Release "-p:GameDir=E:\SteamLibrary\steamapps\common\Project Hospital"
```

Replace the example path with your Steam installation (right-click Project Hospital in Steam, then Manage > Browse local files). Alternatively, create a local `locations.md` containing:

```text
Game Directory:
E:\SteamLibrary\steamapps\common\Project Hospital
```

Then run `dotnet build -c Release`. The project targets `net35` and references the game's installed assemblies. Harmony 2.2.2 is pinned because 2.3.3 failed on this Unity runtime with a RuntimeType error. Do not change the target or Harmony version without checking loading in-game.

## Install and test locally

1. Close the game.
2. Copy `Clarity.dll` and `0Harmony.dll` from `bin/Release/net35` into `ProjectHospital_Data/StreamingAssets/Addons/Clarity` under your game directory. Create the Clarity folder if needed and keep both DLLs directly inside it. Do not copy the original game assemblies.
3. Enable **Enable loading of code mods (please be careful!)** in game options and restart.
4. Load a separate sandbox save and select a patient. The current prototype should show one CLARITY TEST badge in the patient panel. Switch patients, select staff, close and reopen the panel, and reload a save.
5. Check `%USERPROFILE%\AppData\LocalLow\Oxymoron Games\Project Hospital\output_log.txt` for `[Clarity]`. The Harmony path should log "Harmony patient panel patch installed" and "Harmony patient panel postfix ran". "Patient label created" alone does not prove the patch ran: the fallback watcher adds the same badge.

The badge is a proof of concept and may overlap existing information. To uninstall, close the game and remove only the Clarity addon folder.

## How it works

- `Clarity.csproj` controls references, target framework and dependencies.
- `ClarityBootstrap.cs` is the entry point through the native `HospitalMod` loader. It installs the Harmony patch and provides a fallback panel watcher.
- [UI-modding.md](UI-modding.md) records the game controllers and known UI lifecycle details. Update it as new hooks are understood.
- `example_decompiler.ps1` is an optional local inspection helper. Install `ilspycmd`, fill in the paths in a local copy, and run it from PowerShell if needed. The resulting `PH-Reference/` directory is excluded from Git and compilation. Do not publish it or the game's original assemblies/assets.

## Making a change

Choose a small issue from the active [roadmap milestone](ROADMAP.md) and explain what the player should see or be able to do. Prefer observing the simulation rather than changing its rules. Use a separate branch, keep changes focused, and describe how you tested them. For code that uses a new game method, document what calls it and any limitations discovered.

Test both the normal and fallback paths when modifying the loader or patient panel. For UI work, check selection changes, multiple UI scales, duplicate controls, clipping, clicks, long translations, and returning to the menu. Record the game version and whether testing was actually performed; a successful compile is not an in-game test.

For background, see the [official code-modding tutorial](https://projecthospital.forumotion.com/t3090-modding-tutorial-setting-up-code-mods), [Harmony documentation](https://harmony.pardeike.net/) and the [Community Resource Pack](https://github.com/sleepy068/CommunityResourcePack). The pack is optional.
