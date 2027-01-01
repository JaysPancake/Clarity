# Clarity

Project Hospital UI mod using the built-in addon loader. Use the bundled Harmony 2.2.2. Version 2.3.3 failed on this Unity runtime with Could not find RuntimeType. The patient panel Init postfix attaches the test badge. LateUpdate provides a fallback if the hook fails.

## Build and install

Set GameDir to the installation root with the command below, or put the path on the second line of a local locations.md under the heading Game Directory: and omit the property.

```powershell
dotnet build -c Release "-p:GameDir=E:\SteamLibrary\steamapps\common\Project Hospital"
```

With the game closed, copy Clarity.dll and 0Harmony.dll from bin/Release/net35 into ProjectHospital_Data/StreamingAssets/Addons/Clarity under the game root. Remove that addon folder to uninstall.

## Smoke test

Enable "Enable loading of code mods (please be careful!)" in the game options and restart. Load a hospital and select a patient. Look for CLARITY TEST at the top center of the patient panel. Switch patients, select staff and reopen the panel. Expect one badge on patients only.

Search %USERPROFILE%\AppData\LocalLow\Oxymoron Games\Project Hospital\output_log.txt for [Clarity]. Expect "Harmony patient panel patch installed" at startup, then "Harmony patient panel postfix ran" and "Patient label created". The badge alone cannot confirm Harmony because the fallback creates the same label. The test badge may overlap patient information.

See [UI modding notes](UI-modding.md) for the controller map.
