using HarmonyLib;
using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace Clarity
{
    public sealed class ClarityBootstrap : HospitalMod
    {
        private const string LabelName = "ClarityTestLabel";
        private static ClarityBootstrap instance;
        private GameObject attachedPanel;
        private GameObject badge;
        private Module badgeModule;
        private string path;
        private bool postfixLogged;
        private Action refreshBadge;
        internal Preferences Settings = new Preferences();
        internal bool Unsaved { get; private set; }
        internal bool Failed => badgeModule.Failed;
        private bool Enabled => Settings.Developer && Settings.Badge;

        private void Awake()
        {
            instance = this;
            refreshBadge = Refresh;
            badgeModule = new Module("Test badge", RemoveBadge, message => Debug.LogWarning(message));
            try
            {
                path = Path.Combine(Path.Combine(Application.persistentDataPath, "Clarity"), "settings.ini");
                Settings = Preferences.Load(path);
            }
            catch (Exception error)
            {
                Unsaved = true;
                Debug.LogWarning("[Clarity] Using defaults: " + error);
            }
#if !CLARITY_TEST_PATIENT_PATCH
            Debug.Log("[Clarity] Patient watcher active. No Harmony patch installed.");
#else
            try
            {
                new Harmony("projecthospital.clarity").PatchAll(typeof(ClarityBootstrap).Assembly);
                Debug.Log("[Clarity] Patient patch installed. Settings use the in-game menu watcher.");
            }
            catch (Exception error)
            {
                Debug.LogWarning("[Clarity] Using panel watcher after patch failure: " + error);
            }
#endif
        }

        [HarmonyPatch(typeof(CharacterPanelPatientPanelController), "Init")]
        private static class ClarityPanelPatch
        {
            private static void Postfix(CharacterPanelPatientPanelController __instance)
            {
                if (instance != null) instance.PatientReady(__instance);
            }
        }

        private GameObject pendingMenu;
        private GameObject checkedMenu;

        // OptionsController is shared with the title screen. Never patch its Start method.
        private void CheckMenu()
        {
            var menu = InGameMenuController.Instance;
            if (menu == null) return;
            var root = menu.m_optionsPanel;
            if (root == null || root == checkedMenu || !root.activeInHierarchy) return;
            if (pendingMenu != root)
            {
                pendingMenu = root;
                return;
            }

            // Allow Start to build the native rows, then search once per menu instance.
            checkedMenu = root;
            try
            {
                var options = root.GetComponentInChildren<OptionsController>();
                if (options == null || options.m_boolPanels == null || options.m_sliderPanels == null)
                {
                    Debug.LogWarning("[Clarity] No initialized options list. Leaving menu unchanged.");
                    return;
                }
                SettingsPanel.Attach(options, this);
            }
            catch (Exception error) { Debug.LogWarning("[Clarity] Options unavailable: " + error); }
        }

        private void PatientReady(CharacterPanelPatientPanelController controller)
        {
            if (!postfixLogged)
            {
                postfixLogged = true;
                Debug.Log("[Clarity] Patient postfix ran");
            }
            if (Enabled) badgeModule.Run(() => Attach(controller.gameObject));
        }

        internal void Changed()
        {
            try
            {
                Settings.Save(path);
                Unsaved = false;
            }
            catch (Exception error)
            {
                Unsaved = true;
                Debug.LogWarning("[Clarity] Session only: " + error);
            }
            if (!Enabled) RemoveBadge();
            else badgeModule.Run(refreshBadge);
            Trace("Settings applied");
        }

        internal void Retry() => badgeModule.Retry(Refresh);

        private void Trace(string message)
        {
            if (Settings.Developer && Settings.Verbose) Debug.Log("[Clarity] " + message);
        }

        private void LateUpdate()
        {
            CheckMenu();
            if (Enabled && !Failed) badgeModule.Run(refreshBadge);
        }

        private void Refresh()
        {
            var controller = CharacterPanelController.Instance;
            if (!Enabled || controller == null) return;
            var panel = controller.m_patientPanel;
            if (panel != null && panel.activeInHierarchy) Attach(panel);
        }

        private void RemoveBadge()
        {
            attachedPanel = null;
            if (badge == null) return;
            badge.SetActive(false);
            badge.transform.SetParent(null, false);
            Destroy(badge);
            badge = null;
        }

        private void Attach(GameObject patientPanel)
        {
            if (attachedPanel == patientPanel && badge != null) return;
            RemoveBadge();
            attachedPanel = patientPanel;
            var panel = patientPanel.transform;
            var existing = panel.Find(LabelName);
            if (existing != null) { badge = existing.gameObject; return; }

            var sample = panel.GetComponentInChildren<Text>(true);
            var font = sample != null && sample.font != null
                ? sample.font : Resources.GetBuiltinResource<Font>("Arial.ttf");

            badge = new GameObject(LabelName, typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)badge.transform;
            rect.SetParent(panel, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0, -6);
            rect.sizeDelta = new Vector2(136, 26);
            var background = badge.GetComponent<Image>();
            background.color = new Color(0.02f, 0.16f, 0.2f, 0.96f);
            background.raycastTarget = false;

            var label = new GameObject("Caption", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            label.rectTransform.SetParent(rect, false);
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
            label.font = font;
            label.fontSize = 14;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(0.4f, 1f, 0.85f);
            label.raycastTarget = false;
            label.text = "CLARITY TEST";
            Trace("Patient label created");
        }
    }
}
