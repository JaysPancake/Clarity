using System;
using UnityEngine;
using UnityEngine.UI;

namespace Clarity
{
    internal sealed class SettingsPanel : MonoBehaviour
    {
        private ClarityBootstrap owner;
        private Font font;
        private Text developer, badge, verbose, retry, warning;

        internal static void Attach(OptionsController options, ClarityBootstrap owner)
        {
            var content = options.GetComponent<RectTransform>();
            if (content.Find("ClarityEntry") != null) return;
            var menu = InGameMenuController.Instance;
            if (menu == null || !content.IsChildOf(menu.m_optionsPanel.transform)) return;
            var parent = menu.m_optionsPanel.transform;
            var overlay = new GameObject("ClaritySettings", typeof(RectTransform), typeof(Image));
            GameObject entry = null;
            try
            {
                overlay.SetActive(false);
                var rect = (RectTransform)overlay.transform;
                rect.SetParent(parent, false);
                Stretch(rect, 0f, 1f);
                overlay.GetComponent<Image>().color = new Color(0.045f, 0.17f, 0.21f, 1f);
                var panel = overlay.AddComponent<SettingsPanel>();
                panel.owner = owner;
                panel.font = content.GetComponentInChildren<Text>(true).font;
                panel.Build();

                entry = new GameObject("ClarityEntry", typeof(RectTransform), typeof(Image), typeof(Button));
                var row = (RectTransform)entry.transform;
                row.SetParent(content, false);
                row.anchorMin = row.anchorMax = row.pivot = new Vector2(0.5f, 1f);
                row.sizeDelta = new Vector2(320f, 24f);
                row.anchoredPosition = new Vector2(0f, -4f - OptionsController.ROW_HEIGHT *
                    (options.m_boolPanels.Count + options.m_sliderPanels.Count));
                panel.Bind(row, "Clarity Settings", panel.Open);
                content.sizeDelta += new Vector2(0f, OptionsController.ROW_HEIGHT);
                Debug.Log("[Clarity] Settings entry ready");
            }
            catch
            {
                if (entry != null) Destroy(entry);
                Destroy(overlay);
                throw;
            }
        }

        private static void Stretch(RectTransform rect, float bottom, float top)
        {
            rect.anchorMin = new Vector2(0f, bottom);
            rect.anchorMax = new Vector2(1f, top);
            rect.offsetMin = rect.offsetMax = Vector2.zero;
        }

        private Text Caption(Transform parent, string title)
        {
            var text = new GameObject("Caption", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            text.transform.SetParent(parent, false);
            Stretch(text.rectTransform, 0f, 1f);
            text.font = font;
            text.alignment = TextAnchor.MiddleCenter;
            text.resizeTextForBestFit = true;
            text.resizeTextMinSize = 9;
            text.resizeTextMaxSize = 16;
            text.raycastTarget = false;
            text.text = title;
            return text;
        }

        private Text Bind(RectTransform row, string title, Action action)
        {
            var image = row.GetComponent<Image>();
            image.color = new Color(0.08f, 0.42f, 0.45f, 1f);
            var button = row.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() =>
            {
                try { action(); }
                catch (Exception error)
                {
                    gameObject.SetActive(false);
                    Debug.LogError("[Clarity] Settings closed: " + error);
                }
            });
            return Caption(row, title);
        }

        private Text Control(string title, float top, Action action)
        {
            var rect = (RectTransform)new GameObject(title, typeof(RectTransform), typeof(Image), typeof(Button)).transform;
            rect.SetParent(transform, false);
            Stretch(rect, top - 0.095f, top);
            rect.offsetMin = new Vector2(24f, 0f);
            rect.offsetMax = new Vector2(-24f, 0f);
            return Bind(rect, title, action);
        }

        private void Build()
        {
            Stretch(Caption(transform, "Clarity Settings").rectTransform, 0.86f, 1f);
            var settings = owner.Settings;
            developer = Control("Developer mode", 0.85f, () => Change(() => settings.Developer = !settings.Developer));
            badge = Control("Test badge", 0.72f, () => Change(() => settings.Badge = !settings.Badge));
            verbose = Control("Verbose logging", 0.59f, () => Change(() => settings.Verbose = !settings.Verbose));
            retry = Control("Test badge paused  |  Retry", 0.46f, () => { owner.Retry(); Refresh(); });
            warning = Caption(transform, "Settings unavailable on disk. Changes apply this session only.");
            Stretch(warning.rectTransform, 0.18f, 0.35f);
            warning.color = retry.color = new Color(1f, 0.88f, 0.55f);
            Control("Back", 0.15f, () => gameObject.SetActive(false));
        }

        private void Change(Action update)
        {
            update();
            owner.Changed();
            Refresh();
        }

        private void Open()
        {
            Refresh();
            transform.SetAsLastSibling();
            gameObject.SetActive(true);
        }

        private void OnDisable()
        {
            // Escape closes the native menu. Don't reopen this overlay with it.
            if (gameObject.activeSelf) gameObject.SetActive(false);
        }

        private static void Toggle(Text label, bool enabled, bool visible)
        {
            label.transform.parent.gameObject.SetActive(visible);
            label.text = label.transform.parent.name + (enabled ? "    [ ON ]" : "    [ OFF ]");
        }

        private void Refresh()
        {
            var settings = owner.Settings;
            Toggle(developer, settings.Developer, true);
            Toggle(badge, settings.Badge, settings.Developer);
            Toggle(verbose, settings.Verbose, settings.Developer);
            retry.transform.parent.gameObject.SetActive(settings.Developer && settings.Badge && owner.Failed);
            warning.gameObject.SetActive(owner.Unsaved);
        }
    }
}
