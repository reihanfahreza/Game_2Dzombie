using UnityEngine;
using UnityEngine.UI;
using Outbreak.Core;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Single Responsibility — Animator Sonar Pulse untuk Pin Misi Aktif]
    /// Menggerakkan efek radar Sonar Pulse secara halus pada <c>PlayGlow</c> di peta Lobby:
    /// cahaya belakang berdenyut lembut sementara 2 cincin konsentris mengembang keluar
    /// bergantian (staggered phase 0.0 &amp; 0.5) lalu memudar bersih.
    ///
    /// Juga menyediakan bootstrap otomatis <see cref="EnsureAttachedToAllPins"/> sehingga
    /// animasi langsung berjalan saat Play Mode tanpa wajib menjalankan ulang Scene Updater.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class OutbreakPinSonarAnimator : MonoBehaviour
    {
        [Header("Komponen Visual Sonar")]
        [SerializeField] private Image glowCoreImage;
        [SerializeField] private Image[] sonarRings;
        [SerializeField] private Color pulseColor = new Color(0.957f, 0.784f, 0.349f, 1f);

        [Header("Parameter Animasi Sonar Pulse")]
        [SerializeField] private float waveSpeed = 0.62f;
        [SerializeField] private float minRingScale = 0.56f;
        [SerializeField] private float maxRingScale = 1.08f;
        [SerializeField] private float breathSpeed = 3.0f;

        private static Sprite _cachedRuntimeGlow;
        private static Sprite _cachedRuntimeRing;

        private float _elapsed;

        /// <summary>Menyambungkan referensi glow core, 2 cincin radar, dan warna misi dari Editor Updater.</summary>
        public void Setup(Image core, Image[] rings, Color color)
        {
            glowCoreImage = core;
            sonarRings = rings;
            pulseColor = color;
            ApplyFrame(0.38f);
        }

        /// <summary>
        /// Memastikan seluruh 5 Pin Misi di Lobby memiliki komponen Sonar Pulse yang aktif &amp; siap beranimasi saat runtime.
        /// </summary>
        public static void EnsureAttachedToAllPins(Transform menuRoot)
        {
            if (menuRoot == null) return;
            Transform pinsRoot = null;
            foreach (Transform t in menuRoot.GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "MissionPins") { pinsRoot = t; break; }
            }
            if (pinsRoot == null) return;

            for (int n = 1; n <= 5; n++)
            {
                Transform pin = null;
                string prefix = $"Pin_Mission_{n}_";
                foreach (Transform ch in pinsRoot)
                {
                    if (ch.name.StartsWith(prefix)) { pin = ch; break; }
                }
                if (pin == null) continue;

                Transform glowT = pin.Find("PlayGlow");
                Transform hexT = pin.Find("PinHex");
                if (glowT == null) continue;

                OutbreakPinSonarAnimator anim = glowT.GetComponent<OutbreakPinSonarAnimator>();
                if (anim != null && anim.HasValidVisuals()) continue;

                glowT.SetSiblingIndex(0);
                RectTransform grt = glowT.GetComponent<RectTransform>();
                RectTransform hrt = hexT != null ? hexT.GetComponent<RectTransform>() : null;
                if (grt != null && hrt != null)
                {
                    grt.anchoredPosition = hrt.anchoredPosition + new Vector2(0f, 10f);
                    grt.sizeDelta = new Vector2(268f, 268f);
                    grt.localScale = Vector3.one;
                }

                Color missionCol = MissionRuleConfig.ForMission(n).AccentColor;
                Image gImg = glowT.GetComponent<Image>();
                if (gImg != null)
                {
                    gImg.sprite = GetOrCreateRuntimeGlowSprite();
                    gImg.preserveAspect = true;
                    gImg.raycastTarget = false;
                }

                Sprite ringSp = GetOrCreateRuntimeRingSprite();
                var rings = new Image[2];
                string[] ringNames = { "SonarRing_A", "SonarRing_B" };
                for (int r = 0; r < ringNames.Length; r++)
                {
                    Transform existing = glowT.Find(ringNames[r]);
                    GameObject rObj = existing != null
                        ? existing.gameObject
                        : new GameObject(ringNames[r], typeof(RectTransform), typeof(Image));
                    if (existing == null) rObj.transform.SetParent(glowT, false);

                    RectTransform rrt = rObj.GetComponent<RectTransform>();
                    rrt.anchorMin = Vector2.zero;
                    rrt.anchorMax = Vector2.one;
                    rrt.offsetMin = Vector2.zero;
                    rrt.offsetMax = Vector2.zero;
                    rrt.pivot = new Vector2(0.5f, 0.5f);

                    Image rImg = rObj.GetComponent<Image>() ?? rObj.AddComponent<Image>();
                    if (rImg.sprite == null) rImg.sprite = ringSp;
                    rImg.preserveAspect = true;
                    rImg.raycastTarget = false;
                    rings[r] = rImg;
                }

                if (anim == null) anim = glowT.gameObject.AddComponent<OutbreakPinSonarAnimator>();
                anim.Setup(gImg, rings, missionCol);
            }
        }

        private bool HasValidVisuals()
        {
            if (glowCoreImage == null || glowCoreImage.sprite == null) return false;
            if (sonarRings == null || sonarRings.Length < 2) return false;
            for (int i = 0; i < sonarRings.Length; i++)
                if (sonarRings[i] == null || sonarRings[i].sprite == null) return false;
            return true;
        }

        private void OnEnable()
        {
            _elapsed = 0.38f;
            ApplyFrame(_elapsed);
        }

        private void Update()
        {
            _elapsed += Time.unscaledDeltaTime;
            ApplyFrame(_elapsed);
        }

        private void ApplyFrame(float t)
        {
            float breath = 0.5f + 0.5f * Mathf.Sin(t * breathSpeed);

            if (glowCoreImage != null)
            {
                Color gc = pulseColor;
                gc.a = 0.28f + 0.16f * breath;
                glowCoreImage.color = gc;
                float gScale = 0.94f + 0.08f * breath;
                glowCoreImage.rectTransform.localScale = new Vector3(gScale, gScale, 1f);
            }

            if (sonarRings == null || sonarRings.Length == 0) return;

            int count = sonarRings.Length;
            for (int i = 0; i < count; i++)
            {
                Image ring = sonarRings[i];
                if (ring == null) continue;

                float phase = (t * waveSpeed + (float)i / count) % 1f;
                float scale = Mathf.Lerp(minRingScale, maxRingScale, phase);
                float alpha = Mathf.Sin(phase * Mathf.PI) * (1f - phase * 0.30f) * 0.96f;

                ring.rectTransform.localScale = new Vector3(scale, scale, 1f);
                Color rc = pulseColor;
                rc.a = Mathf.Clamp01(alpha);
                ring.color = rc;
            }
        }

        private static Sprite GetOrCreateRuntimeGlowSprite()
        {
            if (_cachedRuntimeGlow != null) return _cachedRuntimeGlow;
            const int sz = 128;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            float half = (sz - 1) * 0.5f;
            var cols = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) / half;
                    float a = Mathf.Clamp01(1f - dist);
                    a = a * a * 0.88f;
                    cols[y * sz + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(cols);
            tex.Apply(false, true);
            _cachedRuntimeGlow = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 100f);
            return _cachedRuntimeGlow;
        }

        private static Sprite GetOrCreateRuntimeRingSprite()
        {
            if (_cachedRuntimeRing != null) return _cachedRuntimeRing;
            const int sz = 256;
            var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            float half = (sz - 1) * 0.5f;
            float ringRadius = half - 14f;
            var cols = new Color32[sz * sz];
            for (int y = 0; y < sz; y++)
            {
                for (int x = 0; x < sz; x++)
                {
                    float d = Mathf.Abs(Vector2.Distance(new Vector2(x, y), new Vector2(half, half)) - ringRadius);
                    float core = Mathf.Clamp01(1f - (d - 2.0f) / 2.2f);
                    float halo = Mathf.Clamp01(1f - d / 9.5f) * 0.36f;
                    float a = Mathf.Clamp01(Mathf.Max(core, halo));
                    cols[y * sz + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(cols);
            tex.Apply(false, true);
            _cachedRuntimeRing = Sprite.Create(tex, new Rect(0, 0, sz, sz), new Vector2(0.5f, 0.5f), 100f);
            return _cachedRuntimeRing;
        }
    }
}
