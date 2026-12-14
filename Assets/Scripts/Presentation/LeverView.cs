using System.Collections;
using UnityEngine;

namespace JackpotSlot.Presentation
{
    /// <summary>
    /// The pull handle on the right of the cabinet. The art ships the knob and the
    /// shaft separately, so pulling the lever is a short move of the knob down the
    /// shaft and a spring back up.
    /// </summary>
    public sealed class LeverView : MonoBehaviour
    {
        private RectTransform _knob;
        private float _restY;
        private float _pullDistance;

        public void Initialize(RectTransform knob, float pullDistance)
        {
            _knob = knob;
            _restY = knob.anchoredPosition.y;
            _pullDistance = pullDistance;
        }

        /// <summary>Pulls the handle down and lets it spring back.</summary>
        public IEnumerator Pull(float duration)
        {
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);

                // Down in the first third, back up over the rest.
                float travel = progress < 0.35f
                    ? progress / 0.35f
                    : 1f - ((progress - 0.35f) / 0.65f);

                float offset = Mathf.SmoothStep(0f, 1f, travel) * _pullDistance;
                _knob.anchoredPosition = new Vector2(_knob.anchoredPosition.x, _restY - offset);
                yield return null;
            }

            _knob.anchoredPosition = new Vector2(_knob.anchoredPosition.x, _restY);
        }
    }
}
