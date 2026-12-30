using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;
using TMPro;
using Outbreak.Core;

namespace Outbreak.Gameplay
{
    /// <summary>
    /// [OOP: Single Responsibility &amp; Object Pooling Pattern]
    /// Mengelola pool sprite VFX 2D komik (<see cref="ObjectPool{T}"/>), animasi burst
    /// (scale &amp; fade out), serta popup damage kritikal mengambang untuk semua Skill Ultimate Hero
    /// tanpa membebani Garbage Collector di tengah pertempuran.
    /// </summary>
    public sealed class UltimateVfxPool
    {
        private sealed class BurstItem
        {
            public Image Img;
            public float Timer;
            public float Duration;
            public float StartScale;
            public float EndScale;
            public float BaseAlpha;
            public Vector2 BaseSize;
        }

        private sealed class PopupItem
        {
            public TextMeshProUGUI Txt;
            public float Timer;
            public float Duration;
            public Vector2 Pos;
            public Color BaseColor;
        }

        private RectTransform _worldParent;
        private ObjectPool<Image> _vfxPool;
        private readonly List<Image> _activeSprites = new List<Image>(16);
        private readonly List<BurstItem> _bursts = new List<BurstItem>(16);
        private readonly List<PopupItem> _popups = new List<PopupItem>(12);

        public void Configure(RectTransform worldParent)
        {
            _worldParent = worldParent;
            EnsurePool();
        }

        /// <summary>Mengambil satu Image VFX dari ObjectPool dan menempatkannya di koordinat panggung.</summary>
        public Image AcquireSprite(Sprite sp, Vector2 pos, Vector2 size, Color color)
        {
            if (_worldParent == null || sp == null) return null;
            EnsurePool();
            if (_vfxPool == null) return null;

            Image im = _vfxPool.Get();
            if (im == null) return null;
            im.sprite = sp;
            im.color = color;
            RectTransform rt = im.rectTransform;
            rt.anchoredPosition = new Vector2(pos.x, -pos.y);
            rt.sizeDelta = new Vector2(Mathf.Abs(size.x), Mathf.Abs(size.y));
            rt.localScale = new Vector3(size.x < 0f ? -1f : 1f, 1f, 1f);
            rt.localEulerAngles = Vector3.zero;
            if (!_activeSprites.Contains(im)) _activeSprites.Add(im);
            return im;
        }

        /// <summary>Mengembalikan Image VFX ke dalam ObjectPool agar dapat dipakai ulang.</summary>
        public void ReleaseSprite(Image im)
        {
            if (im == null) return;
            _activeSprites.Remove(im);
            if (_vfxPool != null) _vfxPool.Release(im);
            else Object.Destroy(im.gameObject);
        }

        /// <summary>Memunculkan efek kilatan/ledakan komik singkat yang membesar lalu memudar otomatis.</summary>
        public void SpawnBurst(Sprite sp, Vector2 pos, Vector2 size, float duration, float startScale, float endScale, Color color)
        {
            Image im = AcquireSprite(sp, pos, size, color);
            if (im == null) return;
            _bursts.Add(new BurstItem
            {
                Img = im,
                Timer = 0f,
                Duration = Mathf.Max(0.05f, duration),
                StartScale = startScale,
                EndScale = endScale,
                BaseAlpha = color.a,
                BaseSize = size
            });
        }

        /// <summary>Memunculkan teks angka damage/efek komik mengambang (contoh: "-240 CRIT!").</summary>
        public void SpawnFloatingPopup(float x, float y, string text, Color color)
        {
            if (_worldParent == null || string.IsNullOrEmpty(text)) return;
            GameObject go = new GameObject("UltCritPop", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(_worldParent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(320f, 52f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.localEulerAngles = new Vector3(0f, 0f, Random.Range(-7f, 7f));

            TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = 30f;
            tmp.fontStyle = FontStyles.Bold | FontStyles.Italic;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = color;
            tmp.outlineWidth = 0.28f;
            tmp.outlineColor = Color.black;
            tmp.raycastTarget = false;

            _popups.Add(new PopupItem
            {
                Txt = tmp,
                Timer = 0f,
                Duration = 0.85f,
                Pos = new Vector2(x, y),
                BaseColor = color
            });
        }

        /// <summary>Memperbarui seluruh animasi burst dan popup angka setiap frame.</summary>
        public void Tick(float simDt, float unscaledDt)
        {
            for (int i = _bursts.Count - 1; i >= 0; i--)
            {
                BurstItem b = _bursts[i];
                b.Timer += simDt;
                float p = Mathf.Clamp01(b.Timer / b.Duration);
                float sc = Mathf.Lerp(b.StartScale, b.EndScale, OutbreakEase.OutCubic(p));
                if (b.Img != null)
                {
                    float sx = b.BaseSize.x < 0f ? -sc : sc;
                    b.Img.rectTransform.localScale = new Vector3(sx, sc, 1f);
                    Color c = b.Img.color;
                    c.a = b.BaseAlpha * (p < 0.65f ? 1f : Mathf.Clamp01(1f - (p - 0.65f) / 0.35f));
                    b.Img.color = c;
                }
                if (b.Timer >= b.Duration)
                {
                    ReleaseSprite(b.Img);
                    _bursts.RemoveAt(i);
                }
            }

            for (int i = _popups.Count - 1; i >= 0; i--)
            {
                PopupItem p = _popups[i];
                p.Timer += unscaledDt;
                float t = Mathf.Clamp01(p.Timer / p.Duration);
                if (p.Txt != null)
                {
                    float y = p.Pos.y - OutbreakEase.OutCubic(t) * 68f;
                    p.Txt.rectTransform.anchoredPosition = new Vector2(p.Pos.x, -y);
                    float popSc = t < 0.18f ? OutbreakEase.OutBack(t / 0.18f) : 1f;
                    p.Txt.rectTransform.localScale = new Vector3(popSc, popSc, 1f);
                    Color c = p.BaseColor;
                    c.a = t < 0.68f ? 1f : Mathf.Clamp01(1f - (t - 0.68f) / 0.32f);
                    p.Txt.color = c;
                }
                if (p.Timer >= p.Duration)
                {
                    if (p.Txt != null) Object.Destroy(p.Txt.gameObject);
                    _popups.RemoveAt(i);
                }
            }
        }

        /// <summary>Memastikan seluruh VFX aktif &amp; teks damage selalu berada di lapisan terdepan di atas zombie.</summary>
        public void BringActiveToFront()
        {
            for (int i = 0; i < _activeSprites.Count; i++)
                if (_activeSprites[i] != null) _activeSprites[i].transform.SetAsLastSibling();
            for (int i = 0; i < _popups.Count; i++)
                if (_popups[i].Txt != null) _popups[i].Txt.transform.SetAsLastSibling();
        }

        /// <summary>Mengembalikan semua burst aktif ke pool dan menghapus popup teks saat misi selesai/reset.</summary>
        public void ClearAll()
        {
            for (int i = _bursts.Count - 1; i >= 0; i--)
                if (_bursts[i].Img != null) ReleaseSprite(_bursts[i].Img);
            _bursts.Clear();

            for (int i = _popups.Count - 1; i >= 0; i--)
                if (_popups[i].Txt != null) Object.Destroy(_popups[i].Txt.gameObject);
            _popups.Clear();
            _activeSprites.Clear();
        }

        private void EnsurePool()
        {
            if (_vfxPool != null || _worldParent == null) return;
            _vfxPool = new ObjectPool<Image>(
                createFunc: () =>
                {
                    GameObject go = new GameObject("UltVfxPooled", typeof(RectTransform), typeof(Image));
                    go.transform.SetParent(_worldParent, false);
                    RectTransform rt = go.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0f, 1f);
                    rt.anchorMax = new Vector2(0f, 1f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    Image im = go.GetComponent<Image>();
                    im.raycastTarget = false;
                    im.preserveAspect = false;
                    go.SetActive(false);
                    return im;
                },
                actionOnGet: im =>
                {
                    if (im == null) return;
                    im.gameObject.SetActive(true);
                    im.transform.SetAsLastSibling();
                },
                actionOnRelease: im =>
                {
                    if (im == null) return;
                    im.gameObject.SetActive(false);
                },
                actionOnDestroy: im =>
                {
                    if (im != null) Object.Destroy(im.gameObject);
                },
                collectionCheck: false,
                defaultCapacity: 12,
                maxSize: 48);
        }
    }
}
