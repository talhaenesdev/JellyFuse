using System.Collections;
using UnityEngine;

namespace Modules.GameplayModule.GameplayScreenModule.ViewsMediators
{
    /// <summary>
    /// The way on, made plain: once the win or the lose card is up, its main button - Continue, or Try Again - breathes
    /// gently, and if a few seconds pass without a tap it hops every so often to be found. Players were finishing a
    /// level and not seeing where to go next. Leaving the panel stops it and puts the button back at its size.
    /// </summary>
    public partial class GameplayScreenView
    {
        private const float NUDGE_AFTER = 3f;
        private const float HOP_EVERY = 1.5f;

        private Coroutine _nudge;
        private Transform _nudged;

        private void StartNudge(Transform button)
        {
            StopNudge();
            if (button == null || !button.gameObject.activeInHierarchy) return;
            _nudged = button;
            _nudge = StartCoroutine(Nudge(button));
        }

        private IEnumerator Nudge(Transform button)
        {
            float t = 0, hop = 0, nextHop = NUDGE_AFTER;
            while (button != null && button.gameObject.activeInHierarchy)
            {
                float dt = Time.unscaledDeltaTime;
                t += dt;
                // Breathing: a slow, small swell the eye catches without it shouting.
                float scale = 1f + Mathf.Sin(t * 3.2f) * .045f;
                // Waited and still not tapped: a quick hop, then rest, again and again.
                if (t >= nextHop)
                {
                    hop += dt;
                    float k = hop / .45f;
                    scale += Mathf.Sin(Mathf.Clamp01(k) * Mathf.PI) * .16f;
                    if (k >= 1f) { hop = 0; nextHop = t + HOP_EVERY; }
                }
                button.localScale = Vector3.one * scale;
                yield return null;
            }
            _nudge = null;
        }

        private void StopNudge()
        {
            if (_nudge != null) { StopCoroutine(_nudge); _nudge = null; }
            if (_nudged != null) _nudged.localScale = Vector3.one;
            _nudged = null;
        }
    }
}
