using System.Collections;
using System.Collections.Generic;
using JackpotSlot.Core;
using UnityEngine;
using UnityEngine.UI;

namespace JackpotSlot.Presentation
{
    /// <summary>
    /// One reel: a masked window with a column of symbol images inside it.
    ///
    /// The column holds the strip twice over, so the scroll can wrap from the last
    /// symbol back to the first without a seam. Scrolling moves the column down and
    /// the offset is always kept modulo one lap, which keeps the numbers small and
    /// makes the stop position exact.
    /// </summary>
    public sealed class ReelView : MonoBehaviour
    {
        private RectTransform _column;
        private float _cellHeight;
        private float _lapHeight;
        private float _offset;

        /// <summary>Builds the window and its symbols under the given parent.</summary>
        public static ReelView Create(
            Transform parent,
            string name,
            Vector2 windowSize,
            float cellHeight,
            float symbolSize,
            IReadOnlyList<SymbolType> strip,
            Sprite[] spritesBySymbol)
        {
            RectTransform window = UiFactory.CreatePanel(name, parent);
            window.sizeDelta = windowSize;
            window.gameObject.AddComponent<RectMask2D>();

            var reel = window.gameObject.AddComponent<ReelView>();
            reel.Build(window, cellHeight, symbolSize, strip, spritesBySymbol);
            return reel;
        }

        /// <summary>Shows the window for a stop position with no animation.</summary>
        public void ShowInstant(int stopIndex)
        {
            SetOffset(stopIndex * _cellHeight);
        }

        /// <summary>
        /// Spins for <paramref name="duration"/> seconds and lands with
        /// <paramref name="stopIndex"/> at the top of the window. The reel always turns
        /// at least two full laps so the spin reads as a spin, not a jump.
        /// </summary>
        public IEnumerator SpinTo(int stopIndex, float duration, float delay)
        {
            if (delay > 0f)
            {
                yield return new WaitForSeconds(delay);
            }

            float start = _offset;
            float target = stopIndex * _cellHeight;
            while (target < start + (_lapHeight * 2f))
            {
                target += _lapHeight;
            }

            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);

                // Fast at the start, slowing into the stop: cubic ease out.
                float eased = 1f - Mathf.Pow(1f - progress, 3f);
                SetOffset(Mathf.Lerp(start, target, eased));
                yield return null;
            }

            SetOffset(target);
        }

        private void Build(
            RectTransform window,
            float cellHeight,
            float symbolSize,
            IReadOnlyList<SymbolType> strip,
            Sprite[] spritesBySymbol)
        {
            _cellHeight = cellHeight;
            _lapHeight = cellHeight * strip.Count;

            _column = UiFactory.CreatePanel("Symbols", window);
            _column.anchorMin = new Vector2(0.5f, 1f);
            _column.anchorMax = new Vector2(0.5f, 1f);
            _column.pivot = new Vector2(0.5f, 1f);
            _column.sizeDelta = new Vector2(window.sizeDelta.x, _lapHeight * 2f);
            _column.anchoredPosition = Vector2.zero;

            for (int i = 0; i < strip.Count * 2; i++)
            {
                SymbolType symbol = strip[i % strip.Count];
                Image image = UiFactory.CreateImage("Symbol" + i.ToString("00"), _column, spritesBySymbol[(int)symbol]);

                RectTransform rect = image.rectTransform;
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
                rect.sizeDelta = new Vector2(symbolSize, symbolSize);
                rect.anchoredPosition = new Vector2(0f, -(i * cellHeight) - ((cellHeight - symbolSize) * 0.5f));
            }

            SetOffset(0f);
        }

        private void SetOffset(float offset)
        {
            _offset = Mathf.Repeat(offset, _lapHeight);
            _column.anchoredPosition = new Vector2(0f, _offset);
        }
    }
}
