using HarmonyLib;
using System;
using UnityEngine;
using UnityEngine.UI;

namespace Clarity
{
    public sealed class ClarityBootstrap : HospitalMod
    {
        private const string LabelName = "ClarityTestLabel";
        private GameObject attachedPanel;

        private void Awake()
        {
            try
            {
                InstallPatches();
                Debug.Log("[Clarity] Harmony patient panel patch installed");
            }
            catch (Exception error)
            {
                Debug.LogError("[Clarity] Using panel watcher after patch failure: " + error);
            }
        }

        private static void InstallPatches()
        {
            new Harmony("projecthospital.clarity").PatchAll(typeof(ClarityBootstrap).Assembly);
        }

        [HarmonyPatch(typeof(CharacterPanelPatientPanelController), "Init")]
        private static class ClarityPanelPatch
        {
            private static void Postfix(CharacterPanelPatientPanelController __instance)
            {
                Debug.Log("[Clarity] Harmony patient panel postfix ran");
                AddBadge(__instance.gameObject);
            }
        }

        private void LateUpdate()
        {
            var controller = CharacterPanelController.Instance;
            if (controller == null) return;
            var patientPanel = controller.m_patientPanel;
            if (patientPanel == null || patientPanel == attachedPanel || !patientPanel.activeInHierarchy) return;

            // Attempt once per panel, even on failure, to avoid logging every frame.
            attachedPanel = patientPanel;
            AddBadge(patientPanel);
        }

        private static void AddBadge(GameObject patientPanel)
        {
            GameObject badge = null;
            try
            {
                var panel = patientPanel.transform;
                if (panel.Find(LabelName) != null) return;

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
                Debug.Log("[Clarity] Patient label created");
            }
            catch (Exception error)
            {
                if (badge != null) UnityEngine.Object.Destroy(badge);
                Debug.LogError("[Clarity] Label failed: " + error);
            }
        }
    }
}
