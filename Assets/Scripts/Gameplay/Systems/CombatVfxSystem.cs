using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Single Responsibility — Materi Minggu 10 TP304]
    /// Mengelola efek visual pertempuran: getaran layar (Screen Shake) saat menembak / terkena serangan / Boss mengamuk,
    /// serta efek ledakan cairan asam biohazard milik <see cref="ToxicZombie"/>.
    /// </summary>
    public sealed class CombatVfxSystem
    {
        private sealed class ActiveVfxItem
        {
            public RectTransform Rect;
            public Image Image;
            public float Timer;
            public float Duration;
            public float StartScale;
            public float EndScale;
        }

        private readonly List<ActiveVfxItem> _activeVfx = new List<ActiveVfxItem>();
        private float _shakeTimer;
        private float _shakeIntensity;

        /// <summary>Memicu efek guncangan kamera/arena tempur selama durasi tertentu.</summary>
        public void TriggerScreenShake(float duration, float intensity)
        {
            _shakeTimer = duration;
            _shakeIntensity = intensity;
        }

        /// <summary>Memperbarui posisi guncangan arena tempur setiap frame.</summary>
        public void UpdateScreenShake(float deltaTime, RectTransform gameplayWorld)
        {
            if (gameplayWorld == null) return;

            if (_shakeTimer > 0f)
            {
                _shakeTimer -= deltaTime;
                gameplayWorld.anchoredPosition = new Vector2(
                    Random.Range(-_shakeIntensity, _shakeIntensity),
                    Random.Range(-_shakeIntensity, _shakeIntensity));
            }
            else
            {
                gameplayWorld.anchoredPosition = Vector2.zero;
            }
        }

        /// <summary>Memunculkan efek cipratan ledakan racun hijau di titik kematian ToxicZombie.</summary>
        public void SpawnToxicBurst(RectTransform worldParent, Sprite circleSprite, float x, float y)
        {
            if (worldParent == null) return;

            GameObject obj = new GameObject("ToxicBurst", typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(worldParent, false);
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(170f, 110f);
            rt.anchoredPosition = new Vector2(x, -(y - 24f));

            Image img = obj.GetComponent<Image>();
            img.sprite = circleSprite;
            img.color = new Color(0.42f, 1f, 0.20f, 0.78f);
            img.raycastTarget = false;

            _activeVfx.Add(new ActiveVfxItem
            {
                Rect = rt,
                Image = img,
                Timer = 0f,
                Duration = 0.45f,
                StartScale = 0.45f,
                EndScale = 1.45f
            });
        }

        /// <summary>Memunculkan efek ledakan api oranye-merah saat peluru INFERNO (Hero NOVA) mengenai zombie.</summary>
        public void SpawnFireBurst(RectTransform worldParent, Sprite circleSprite, float x, float y, float radius)
        {
            if (worldParent == null) return;

            GameObject obj = new GameObject("InfernoBurst", typeof(RectTransform), typeof(Image));
            obj.transform.SetParent(worldParent, false);
            RectTransform rt = obj.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            float diameter = Mathf.Max(140f, radius * 1.85f);
            rt.sizeDelta = new Vector2(diameter, diameter * 0.72f);
            rt.anchoredPosition = new Vector2(x, -y);

            Image img = obj.GetComponent<Image>();
            img.sprite = circleSprite;
            img.color = new Color(1.00f, 0.44f, 0.10f, 0.82f);
            img.raycastTarget = false;

            _activeVfx.Add(new ActiveVfxItem
            {
                Rect = rt,
                Image = img,
                Timer = 0f,
                Duration = 0.34f,
                StartScale = 0.42f,
                EndScale = 1.38f
            });
        }

        /// <summary>Memperbarui animasi pembesaran &amp; pemudaran semua VFX aktif setiap frame.</summary>
        public void UpdateVfx(float deltaTime)
        {
            for (int i = _activeVfx.Count - 1; i >= 0; i--)
            {
                ActiveVfxItem v = _activeVfx[i];
                v.Timer += deltaTime;
                float t = Mathf.Clamp01(v.Timer / Mathf.Max(0.01f, v.Duration));

                if (v.Rect != null)
                {
                    float sc = Mathf.Lerp(v.StartScale, v.EndScale, t);
                    v.Rect.localScale = new Vector3(sc, sc, 1f);
                }
                if (v.Image != null)
                {
                    Color c = v.Image.color;
                    c.a = (1f - t) * 0.78f;
                    v.Image.color = c;
                }

                if (v.Timer >= v.Duration)
                {
                    if (v.Rect != null) Object.Destroy(v.Rect.gameObject);
                    _activeVfx.RemoveAt(i);
                }
            }
        }

        /// <summary>Menghapus seluruh efek VFX aktif dan mereset getaran layar.</summary>
        public void ClearAll()
        {
            for (int i = 0; i < _activeVfx.Count; i++)
            {
                if (_activeVfx[i].Rect != null) Object.Destroy(_activeVfx[i].Rect.gameObject);
            }
            _activeVfx.Clear();
            _shakeTimer = 0f;
            _shakeIntensity = 0f;
        }
    }
}
