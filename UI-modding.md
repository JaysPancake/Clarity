# Clarity UI modding notes

Based on the local Project Hospital decompilation. Source locations below are relative to `PH-Reference/Decompiled`. The references are ignored by Git. Method names are more stable than line numbers across builds.

## Loading Clarity

For a local test, use this layout under the game installation.

```text
ProjectHospital_Data/StreamingAssets/Addons/Clarity/
    0Harmony.dll
    Clarity.dll
    Database/ModAddon.xml    (optional for DLL discovery)
```

1. Build a separate class library against the installed game's `Managed/Assembly-CSharp.dll` and the Unity assemblies used by the mod, including UnityEngine.UI. Keep game references out of the deployment folder. ILSpy inferred net35 for the game project. Verify the runtime and Harmony build together before choosing a package version.
2. Enable code mods in game settings and restart the game. In `TitleScreenController.cs:27–40,60–145`, the loader runs on initial database load. It checks for a file named `0Harmony.dll` even if the mod never patches a method. It scans other DLLs directly inside each addon folder. One assembly load failure can interrupt the rest of that folder.
3. Use one concrete entry component such as `public sealed class ClarityBootstrap : HospitalMod`. The loader creates a persistent GameObject for each HospitalMod subclass or type named ModEntryPoint. It registers types by simple name, so choose distinctive class names. Check the Unity log for "Found entry point/Hospital Mod" and add a Clarity startup log.
4. Register patches once in Awake if needed. Defer UI access until the relevant controller exists. The loader runs before database post-processing and language loading. The bootstrap survives scene changes, while panel references can expire.

## First experiment

Add a small, read-only indicator to the selected patient's panel. Start with a visible test label to verify placement, then bind it to information the player already sees.

- **Without method patches** use the bootstrap to wait for `CharacterPanelController.Instance` and its public `m_patientPanel`. Attach a single Clarity component with a GetComponent guard. Recheck when the panel is destroyed. The child can read `CharacterPanelController.Character` in LateUpdate while visible. Handle missing selections and clear stale text on disable.
- **With Harmony** use a postfix on `CharacterPanelPatientPanelController.FillPatientData(BehaviorPatient)` for patient data. Use the supplied patient and attach the widget once per controller instance. Cache displayed values and update only when changed. Do not call Init again. It registers click handlers.
- Parent a RectTransform and UnityEngine.UI.Text to the patient panel. Borrow a nearby label's font, disable raycastTarget and inspect anchors, clipping and available space in game. Avoid cloning an interactive button with its existing listeners.

The selection setter in `CharacterPanelController.cs:93–175` calls SetCharacter before activating the patient panel. SetCharacter resets pagination and table references (`CharacterPanelPatientPanelController.cs:113–128`). The parent Update calls FillPatientData and then writes the status label at lines 572–573. A change to that label inside a FillPatientData postfix would immediately be overwritten. For status formatting, use a guarded parent Update postfix or a separate child in LateUpdate.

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

## Runtime checks still needed

Verify DLL loading and actual hierarchy in the installed build. Switch patients, select staff, close and reopen panels, load another save and return to the menu. Check for duplicate controls, stale data, blocked clicks and log errors. Test manual and automatic UI scales, long translations, and scrolling after sorting. No runtime test or game installation change was made during this review.
