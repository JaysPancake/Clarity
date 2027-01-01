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
2. Copy `Clarity.dll`, `0Harmony.dll` and the entire `Database` folder from `bin/Release/net35` into `ProjectHospital_Data/StreamingAssets/Addons/Clarity` under your game directory. Create the Clarity folder if needed and keep both DLLs directly inside it. Keep `Database/README.txt` so the folder survives packaging. Project Hospital scans that directory even for code-only addons. If it is missing, restore the folder and restart the game to clear the startup error. Do not copy the original game assemblies.
3. Enable **Enable loading of code mods (please be careful!)** in game options and restart.
4. Load a disposable sandbox. Confirm the badge is absent on a fresh configuration. Open Options and scroll to Clarity Settings. Turn on developer mode, verbose logging and the badge. Switch patients, select staff and reopen the panel. Toggle twice on the same patient and check for duplicate labels.
5. Disable developer mode. Check that the badge disappears. Reload the sandbox, restart and re-enable developer mode. The previous diagnostic choices should return.
6. Check the game’s output_log.txt under %USERPROFILE%\AppData\LocalLow\Oxymoron Games\Project Hospital. Look for [Clarity] Patient watcher active and Settings entry ready. Verbose logging adds Patient label created. The default build leaves the patient patch inactive.

## Foundation checks

Run `./Test-Foundation.ps1` in a fresh PowerShell 7 session. It compiles the configuration and fault handling code in memory and tests it against temporary files under obj. This does not exercise Unity.

Clarity stores Developer, Badge and Verbose in Clarity/settings.ini under Unity’s persistent data directory. Missing or invalid values default to false. To simulate an unwritable destination in a disposable profile, create a directory named settings.ini.tmp alongside a known good settings.ini. Toggle a setting, verify the warning and compare the original file. Remove the empty test directory before retrying.

For local fault testing, use a separate build with a deliberate exception in Attach before badge creation. Verify one error, a usable patient panel and no repeated attempts on save reload. Retry once while failing, then clear the fault in a debugger and retry. Keep 0Harmony.dll for native loader discovery. The watcher is the v0.1 default. The optional patient patch was active during two loading crashes. Its role remains unconfirmed. Only for isolated investigation, build with `dotnet build -c Release -p:DefineConstants=CLARITY_TEST_PATIENT_PATCH -o bin/patch-test`. Use a disposable sandbox and verify Patient postfix ran in the log. A visible badge alone cannot prove the patch executed. Separately simulate a missing OptionsController to verify native Options stays usable. Restore the original code, rebuild and retest before closing [issue #1](https://github.com/JaysPancake/Clarity/issues/1).

The badge is a proof of concept and may overlap existing information. To uninstall, close the game and remove only the Clarity addon folder.

## How it works

- `Clarity.csproj` controls references, target framework and dependencies.
- `ClarityBootstrap.cs` is the entry point through the native `HospitalMod` loader. It watches the patient and in-game Options panels.
- `Foundation.cs` handles persistent settings and module failures. `SettingsPanel.cs` owns the menu entry and controls.
- [UI-modding.md](UI-modding.md) records the game controllers and known UI lifecycle details. Update it as new hooks are understood.
- `example_decompiler.ps1` is an optional local inspection helper. Install `ilspycmd`, fill in the paths in a local copy, and run it from PowerShell if needed. The resulting `PH-Reference/` directory is excluded from Git and compilation. Do not publish it or the game's original assemblies/assets.

## Making a change

Choose a small issue from the active [roadmap milestone](ROADMAP.md) and explain what the player should see or be able to do. Prefer observing the simulation rather than changing its rules. Use a separate branch, keep changes focused, and describe how you tested them. For code that uses a new game method, document what calls it and any limitations discovered.

Test both the normal and fallback paths when modifying the loader or patient panel. For UI work, check selection changes, multiple UI scales, duplicate controls, clipping, clicks, long translations, and returning to the menu. Record the game version and whether testing was actually performed; a successful compile is not an in-game test.

For background, see the [official code-modding tutorial](https://projecthospital.forumotion.com/t3090-modding-tutorial-setting-up-code-mods), [Harmony documentation](https://harmony.pardeike.net/) and the [Community Resource Pack](https://github.com/sleepy068/CommunityResourcePack). The pack is optional.
