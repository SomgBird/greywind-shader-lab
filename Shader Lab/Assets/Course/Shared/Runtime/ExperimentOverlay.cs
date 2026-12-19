using UnityEngine;
using UI = UnityEngine.UI;

namespace Greywind
{
    // A centred design surface shared by both scenes. Expand keeps all controls onscreen.
    public static class LabUI
    {
        public static readonly Color Ink = new Color32(17, 33, 42, 248);
        public static readonly Color Slate = new Color32(32, 53, 64, 255);
        public static readonly Color Paper = new Color32(240, 245, 239, 255);
        public static readonly Color Mist = new Color32(177, 201, 207, 255);
        public static readonly Color Sand = new Color32(246, 191, 111, 255);

        public static RectTransform Surface(Transform parent)
        {
            var root = new GameObject("Overlay", typeof(Canvas), typeof(UI.CanvasScaler), typeof(UI.GraphicRaycaster));
            root.transform.SetParent(parent, false);
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<UI.CanvasScaler>();
            scaler.uiScaleMode = UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.screenMatchMode = UI.CanvasScaler.ScreenMatchMode.Expand;
            var surface = Rect(root.transform, "Surface", 0, 0, 1280, 720);
            surface.anchorMin = surface.anchorMax = surface.pivot = Vector2.one * .5f;
            surface.anchoredPosition = Vector2.zero;
            return surface;
        }

        static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
            rect.sizeDelta = new Vector2(w, h);
            rect.anchoredPosition = new Vector2(x, -y);
            return rect;
        }

        public static UI.Image Panel(Transform parent, Color color, float x, float y, float w, float h)
        {
            var image = Rect(parent, "Panel", x, y, w, h).gameObject.AddComponent<UI.Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        public static UI.Text Label(Transform parent, string text, float x, float y, float w, float h,
            int size, Color color, bool bold = false, TextAnchor align = TextAnchor.MiddleLeft)
        {
            var label = Rect(parent, "Label", x, y, w, h).gameObject.AddComponent<UI.Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            label.fontSize = size;
            label.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            label.alignment = align;
            label.color = color;
            label.raycastTarget = false;
            label.text = text;
            return label;
        }

        public static void Button(Transform parent, string title, float x, float y, float w, float h,
            UnityEngine.Events.UnityAction action)
        {
            var bg = Panel(parent, Color.white, x, y, w, h);
            bg.name = title;
            bg.raycastTarget = true;
            var button = bg.gameObject.AddComponent<UI.Button>();
            button.targetGraphic = bg;
            var colors = button.colors;
            colors.normalColor = Sand;
            colors.highlightedColor = new Color32(255, 219, 164, 255);
            colors.pressedColor = new Color32(207, 145, 67, 255);
            colors.selectedColor = Paper;
            button.colors = colors;
            button.onClick.AddListener(action);
            Label(bg.transform, title, 0, 0, w, h, 19, Ink, true, TextAnchor.MiddleCenter);
        }
    }

    public sealed class ExperimentOverlay
    {
        readonly UI.Text status;
        public bool Visible { get => status.transform.parent.gameObject.activeSelf;
            set => status.transform.parent.gameObject.SetActive(value); }

        public ExperimentOverlay(Transform parent)
        {
            var surface = LabUI.Surface(parent);
            LabUI.Panel(surface, LabUI.Ink, 24, 20, 895, 42);
            LabUI.Panel(surface, LabUI.Sand, 24, 20, 5, 42);
            status = LabUI.Label(surface, "", 46, 20, 865, 42, 19, LabUI.Paper, true);
            LabUI.Panel(surface, LabUI.Ink, 24, 654, 1232, 46);
            LabUI.Label(surface, "1 / 2  A / B     C  camera     P  pause     .  step     R  reset     F5  record     F6  replay     F9  capture     H  HUD     Esc  menu",
                26, 654, 1228, 46, 18, LabUI.Paper, false, TextAnchor.MiddleCenter);
        }
        public void Show(string text) => status.text = text;
    }
}
