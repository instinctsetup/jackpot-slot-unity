using UnityEngine;
using UnityEngine.UI;

namespace JackpotSlot.Presentation
{
    /// <summary>
    /// Small helpers for building uGUI objects from code. The whole screen is built at
    /// runtime, so there is no prefab to keep in sync with the scripts.
    /// </summary>
    public static class UiFactory
    {
        public static RectTransform CreatePanel(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            return rect;
        }

        public static Image CreateImage(string name, Transform parent, Sprite sprite, Color? tint = null)
        {
            RectTransform rect = CreatePanel(name, parent);
            var image = rect.gameObject.AddComponent<Image>();
            image.sprite = sprite;
            image.color = tint ?? Color.white;
            image.raycastTarget = false;
            return image;
        }

        public static Text CreateLabel(
            string name,
            Transform parent,
            Font font,
            string text,
            int fontSize,
            Color color,
            TextAnchor anchor = TextAnchor.MiddleCenter)
        {
            RectTransform rect = CreatePanel(name, parent);
            var label = rect.gameObject.AddComponent<Text>();
            label.font = font;
            label.text = text;
            label.fontSize = fontSize;
            label.color = color;
            label.alignment = anchor;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.raycastTarget = false;
            return label;
        }

        /// <summary>Creates an invisible button that covers a rectangle of the screen.</summary>
        public static Button CreateHotspot(string name, Transform parent, Vector2 size)
        {
            RectTransform rect = CreatePanel(name, parent);
            rect.sizeDelta = size;

            var image = rect.gameObject.AddComponent<Image>();
            image.color = new Color(1f, 1f, 1f, 0f);
            image.raycastTarget = true;

            var button = rect.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = image;
            return button;
        }

        /// <summary>Places a rect by its centre, in canvas units.</summary>
        public static void Place(RectTransform rect, Vector2 size, Vector2 anchoredPosition)
        {
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = anchoredPosition;
        }

        /// <summary>Stretches a rect to fill its parent.</summary>
        public static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
