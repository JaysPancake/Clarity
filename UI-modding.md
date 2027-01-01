# Clarity UI modding notes

See [the setup guide](CONTRIBUTING.md) to build and install Clarity. Game source paths here are relative to the local PH-Reference/Decompiled folder. Method names are usually more useful than line numbers across game versions.

## How the badge reaches the patient panel

1. On the first database load, TitleScreenController.LoadAddons scans addon folders. It checks for 0Harmony.dll and the code mods setting before loading the other DLLs. It creates a persistent object for our HospitalMod subclass, ClarityBootstrap.
2. ClarityBootstrap.Awake installs the Harmony 2.2.2 patch. A postfix runs after CharacterPanelPatientPanelController.Init finishes. This lets the game connect its buttons before Clarity adds a child label.
3. AddBadge checks for ClarityTestLabel first. The background and text ignore pointer clicks. The label inherits the patient panel’s visibility and scale.
4. LateUpdate also checks each newly active panel. If the badge already exists, AddBadge returns. This fallback explains why a visible badge alone cannot verify Harmony.

The live game log confirmed patch installation, postfix execution and badge creation. Harmony 2.3.3 previously failed with “Could not find RuntimeType”. The test badge can overlap patient details.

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
