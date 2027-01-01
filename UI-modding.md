# Clarity UI modding notes

See [the setup guide](CONTRIBUTING.md) to build and install Clarity. Game source paths here are relative to the local PH-Reference/Decompiled folder. Method names are usually more useful than line numbers across game versions.

## How the badge reaches the patient panel

1. On the first database load, TitleScreenController.LoadAddons scans addon folders. It checks for 0Harmony.dll and the code mods setting before loading the other DLLs. It creates a persistent object for our HospitalMod subclass, ClarityBootstrap. It also calls Database.ReadFiles for each addon. That method enumerates the Database directory before filtering for XML. A missing directory produces a startup error that can appear over title-screen Options.
2. ClarityBootstrap.Awake loads preferences. The default build keeps Harmony 2.2.2 for native loader discovery and does not install a runtime patch. Both developer mode and the badge setting must be enabled to draw the label.
3. LateUpdate checks the active patient panel when diagnostics request a badge. It reuses the cached badge. The optional CLARITY_TEST_PATIENT_PATCH build also patches CharacterPanelPatientPanelController.Init and logs the first postfix call. Both paths share one module. Disabling detaches the badge before Unity destroys it so the same panel can be reused immediately.
4. A fault pauses only that module. Retry clears partial UI before making one attempt. Reloading a save keeps the session fault. Restarting recreates the module from saved preferences.

## Verification on Project Hospital 1.2.23726

Two launches with runtime patching crashed during loading. The logs stopped after unloading assets, before the patient postfix logged. The cause is unresolved. In a separate run with patching disabled, a tester confirmed a clean home screen, restored settings and a badge on the patient card. The tester switched patients, toggled developer mode off and back on, saved and reloaded a sandbox, returned to the menu and loaded another hospital. No duplicate badges, errors or crashes were reported.

A separate recovery build simulated a missing hook, two badge faults and a failed settings write. Patient cards remained usable across selection changes and sandbox reload. The log recorded one fault at the initial attempt and one at the first Retry. The second Retry cleared the warning and created one badge. The disk warning cleared on the next successful save.

The installed files were restored from the normal Release output and matched the package by SHA-256. On that build the tester confirmed Back and Escape, UI scaling, switching between staff and patients, and a hidden badge after restarting with developer mode disabled. The tester reported no clipping or control overlap. Captions are English. Other languages remain unverified.

A separate test ran CheckMenu with stand-in controls. A missing OptionsController and an exception from Attach each produced one warning across 100 updates. The native test callback still worked. This check did not simulate Unity rendering. See [issue #1](https://github.com/JaysPancake/Clarity/issues/1) for acceptance evidence.

## In-game settings

OptionsController.Start constructs the native list. Keep that method unpatched. The startup error was traced to the missing Database directory and cleared after restoring it. LateUpdate now waits one frame after the in-game menu opens, then looks up the list once per menu instance. It uses the native row count and height to append one entry. The dedicated overlay inherits the options panel scale. Back hides it and Escape follows the native menu path. Clarity handles its own clicks because the native BoolFlagPanel handler also updates game settings and hospital tiles.

Clarity captions currently use English and the game font with best-fit sizing. Check long labels and different UI scales in game. Keep graphics on the patient badge transparent to pointer input and the settings overlay opaque to clicks.

## Updating patient information

Init sets up controls. Switching patients calls SetCharacter on the same panel and resets pagination. A label created at initialization needs a separate update when the selection changes.

CharacterPanelController.Update calls FillPatientData and then writes the status label. A future FillPatientData postfix could refresh a separate Clarity label. The game would overwrite changes to its own status text immediately afterward. Reuse controls and update text only when values change.

## Other useful entry points

| Area | Code to inspect | Design consequence |
| --- | --- | --- |
| HUD | MainPanelController.Start and Update | Inspect wired objects after Start. Add a separate button for a Clarity window. |
| Scaling | UIManager.Update and GetUIScalePanel | Main panel and other canvases have separate scale factors rewritten every frame. Inherit the appropriate canvas scale. |
| Patient list | PatientsTable.Start, Update and OnRowSelected | Start supplies 12 columns with corresponding widths, types and sorting rules. Try styling existing cells before changing the schema. |
| Table layout | TableController.Init, CreateHeadings, CreateRows and GetRowIndexForDataRow | Headers and rows use game prefabs. Account for scrolling and sorting when mapping visible rows to patients. |
| Symptoms | SymptomsPanelController.UpdateSymptoms and DLCHardCoreModeCheck | Preserve the game's visibility rules when adding emphasis or counts. |
| Buttons | IconButtonController.cs:142–154 | SetOnClickedDelegate replaces the existing callback. Use a dedicated control for new actions. |
| Tooltips and language | TooltipManager, TooltipText.SetText, StringTable.GetInstance().GetLocalizedText | Prefer localized IDs. SetTextDirect accepts an already formatted string. Refresh cached strings on language changes. |
