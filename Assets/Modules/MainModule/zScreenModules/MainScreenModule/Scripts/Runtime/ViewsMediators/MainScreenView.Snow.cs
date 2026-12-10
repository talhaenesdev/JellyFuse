using UnityEngine;
using UnityEngine.UI;

namespace Modules.MainModule.MainScreenModule.ViewsMediators
{
    /// <summary>
    /// Snow falling softly over the main menu: small white flakes drifting down and swaying, drawn just over the
    /// background and under every button, never catching a tap. Made in code, so the prefab needs nothing new. The
    /// open command says whether it snows; off, the flakes are put away.
    /// </summary>
    public partial class MainScreenView
    {
        private const int FLAKES = 60;

        private RectTransform _snow;
        private RectTransform[] _flakes;
        private Vector2[] _flakeDrift;
        private float[] _flakeSway;
        private Sprite _flakeSprite;
        private bool _snowing;

        /// <summary>Snow on or off over the menu.</summary>
        public void ShowSnow(bool on)
        {
            _snowing = on;
            if (on && _snow == null) MakeSnow();
            if (_snow != null) _snow.gameObject.SetActive(on);
        }

        private void MakeSnow()
        {
            var go = new GameObject("Pnl_Snow", typeof(RectTransform));
            go.layer = gameObject.layer;
            _snow = (RectTransform)go.transform;
            _snow.SetParent(transform, false);
            _snow.anchorMin = Vector2.zero;
            _snow.anchorMax = Vector2.one;
            _snow.offsetMin = _snow.offsetMax = Vector2.zero;
            // Over the background - the screen's first child - and under everything else.
            _snow.SetSiblingIndex(Mathf.Min(1, transform.childCount - 1));

            _flakes = new RectTransform[FLAKES];
            _flakeDrift = new Vector2[FLAKES];
            _flakeSway = new float[FLAKES];
            var area = _snow.rect;
            for (int i = 0; i < FLAKES; i++)
            {
                var flake = new GameObject("Img_Flake", typeof(RectTransform), typeof(Image));
                flake.layer = gameObject.layer;
                var image = flake.GetComponent<Image>();
                image.sprite = FlakeSprite();
                image.raycastTarget = false;
                // Near flakes are bigger, brighter and quicker than far ones.
                float near = Random.value;
                image.color = new Color(1, 1, 1, Mathf.Lerp(.35f, .9f, near));
                var rect = image.rectTransform;
                rect.SetParent(_snow, false);
                rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
                float size = Mathf.Lerp(8f, 22f, near);
                rect.sizeDelta = new Vector2(size, size);
                rect.anchoredPosition = new Vector2(Random.Range(area.xMin, area.xMax), Random.Range(area.yMin, area.yMax));
                _flakes[i] = rect;
                _flakeDrift[i] = new Vector2(Random.Range(-12f, 12f), -Mathf.Lerp(40f, 110f, near));
                _flakeSway[i] = Random.Range(0f, 6.3f);
            }
        }

        /// <summary>The flakes' fall, a frame at a time; called from the view's LateUpdate.</summary>
        private void FallSnow()
        {
            if (!_snowing || _flakes == null) return;
            var area = _snow.rect;
            float dt = Time.unscaledDeltaTime, t = Time.unscaledTime;
            for (int i = 0; i < _flakes.Length; i++)
            {
                var rect = _flakes[i];
                var position = rect.anchoredPosition + _flakeDrift[i] * dt;
                position.x += Mathf.Sin(t * .8f + _flakeSway[i]) * 18f * dt;
                // Gone past the bottom: back in at the top, somewhere new.
                if (position.y < area.yMin - 20f) position = new Vector2(Random.Range(area.xMin, area.xMax), area.yMax + 20f);
                rect.anchoredPosition = position;
            }
        }

        /// <summary>A soft round flake, made once.</summary>
        private Sprite FlakeSprite()
        {
            if (_flakeSprite != null) return _flakeSprite;
            const int S = 32;
            var texture = new Texture2D(S, S, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[S * S];
            for (int y = 0; y < S; y++)
            for (int x = 0; x < S; x++)
            {
                float dx = (x + .5f) / S * 2 - 1, dy = (y + .5f) / S * 2 - 1;
                float a = Mathf.Clamp01(1 - Mathf.Sqrt(dx * dx + dy * dy));
                pixels[y * S + x] = new Color32(255, 255, 255, (byte)(a * a * 255));
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            _flakeSprite = Sprite.Create(texture, new Rect(0, 0, S, S), new Vector2(.5f, .5f));
            return _flakeSprite;
        }
    }
}
