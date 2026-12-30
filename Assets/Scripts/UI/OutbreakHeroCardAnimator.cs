using UnityEngine;
using UnityEngine.UI;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Single Responsibility — Efek Visual Kartu Hero &amp; Senjata]
    /// Menggerakkan animasi latar 60 FPS pada kartu Hero dan Senjata: aura berdenyut, garis energi diagonal,
    /// bara api melayang, kilau holografik, dan gerakan bernapas (floating) pada karakter.
    /// </summary>
    public class OutbreakHeroCardAnimator : MonoBehaviour
    {
        [Header("Card Targets")]
        [SerializeField] private Image bgTintImage;
        [SerializeField] private Image radialAuraImage;
        [SerializeField] private Image rimBorderImage;
        [SerializeField] private Image floorRingImage;
        [SerializeField] private Image[] themedAccentImages;
        [SerializeField] private RectTransform characterRect;
        [SerializeField] private RectTransform sheenRect;
        [SerializeField] private RectTransform[] streakRects;
        [SerializeField] private Image[] streakImages;
        [SerializeField] private RectTransform[] emberRects;
        [SerializeField] private Image[] emberImages;

        [Header("Animation Settings")]
        [SerializeField] private Vector2 panelSize = new Vector2(442f, 554f);
        [SerializeField] private bool animateCharacterFloat = true;
        [SerializeField] private float floatAmplitude = 4.5f;
        [SerializeField] private float floatSpeed = 2.1f;
        [SerializeField] private int themeIndex = 0; // 0 ALEKK/LUCKY red, 1 ERIKA/HAZMAT cyan/gold, 2 HANK/BUTCHER olive/purple, 3 VIPER cyan, 4 VULCAN crimson-orange
        [SerializeField] private bool isHighlighted = true;

        private static readonly Color[] BgColors =
        {
            new Color(0.15f, 0.055f, 0.065f, 1f), // 0 ALEKK crimson dark
            new Color(0.14f, 0.105f, 0.060f, 1f), // 1 ERIKA desert tan / cyan
            new Color(0.055f, 0.095f, 0.165f, 1f),// 2 REX cobalt SWAT blue
            new Color(0.145f, 0.130f, 0.045f, 1f),// 3 VEX biohazard yellow-lime
            new Color(0.105f, 0.060f, 0.165f, 1f),// 4 LUNA royal cyber violet
            new Color(0.165f, 0.075f, 0.035f, 1f),// 5 NOVA fiery flame orange
            new Color(0.075f, 0.125f, 0.065f, 1f) // 6 HANK military olive tank
        };

        private static readonly Color[] AuraColors =
        {
            new Color(0.95f, 0.22f, 0.20f, 0.72f), // 0 ALEKK
            new Color(0.88f, 0.66f, 0.30f, 0.70f), // 1 ERIKA
            new Color(0.24f, 0.64f, 1.00f, 0.74f), // 2 REX
            new Color(0.96f, 0.82f, 0.16f, 0.74f), // 3 VEX
            new Color(0.68f, 0.38f, 1.00f, 0.76f), // 4 LUNA
            new Color(1.00f, 0.48f, 0.14f, 0.78f), // 5 NOVA
            new Color(0.48f, 0.78f, 0.28f, 0.72f)  // 6 HANK
        };

        private static readonly Color[] EmberColors =
        {
            new Color(1.00f, 0.56f, 0.24f, 1f), // 0 ALEKK warm crimson sparks
            new Color(0.45f, 0.92f, 1.00f, 1f), // 1 ERIKA cyan optic sparks
            new Color(0.42f, 0.78f, 1.00f, 1f), // 2 REX cobalt sparks
            new Color(0.72f, 1.00f, 0.28f, 1f), // 3 VEX bio-lime sparks
            new Color(0.82f, 0.56f, 1.00f, 1f), // 4 LUNA violet plasma sparks
            new Color(1.00f, 0.64f, 0.18f, 1f), // 5 NOVA blazing embers
            new Color(0.78f, 0.92f, 0.36f, 1f)  // 6 HANK olive-gold embers
        };

        private Vector2 _charBasePos;
        private bool _capturedChar;
        private float[] _emberX;
        private float[] _emberY;
        private float[] _emberSpeed;
        private float[] _emberPhase;
        private float[] _streakOffset;
        private float _sheenTimer;
        private float _phaseSeed;

        public void Setup(
            Vector2 size,
            Image bgImg,
            Image auraImg,
            Image rimImg,
            RectTransform charRt,
            RectTransform sheenRt,
            RectTransform[] streaks,
            Image[] streakImgs,
            RectTransform[] embers,
            Image[] emberImgs,
            int initialTheme,
            bool floatChar)
        {
            panelSize = size;
            bgTintImage = bgImg;
            radialAuraImage = auraImg;
            rimBorderImage = rimImg;
            characterRect = charRt;
            sheenRect = sheenRt;
            streakRects = streaks;
            streakImages = streakImgs;
            emberRects = embers;
            emberImages = emberImgs;
            themeIndex = Mathf.Clamp(initialTheme, 0, BgColors.Length - 1);
            animateCharacterFloat = floatChar;
            ApplyThemeImmediate();
        }

        public void SetupDossierAccents(Image floorRing, Image[] accents)
        {
            floorRingImage = floorRing;
            themedAccentImages = accents;
            ApplyThemeImmediate();
        }

        public void SetTheme(int heroIndex, bool highlighted = true)
        {
            themeIndex = Mathf.Clamp(heroIndex, 0, BgColors.Length - 1);
            isHighlighted = highlighted;
            ApplyThemeImmediate();
        }

        public void SetHighlighted(bool highlighted)
        {
            isHighlighted = highlighted;
        }

        private void Awake()
        {
            InitParticles();
            ApplyThemeImmediate();
        }

        private void OnEnable()
        {
            if (!_capturedChar && characterRect != null)
            {
                _charBasePos = characterRect.anchoredPosition;
                _capturedChar = true;
            }
            InitParticles();
            ApplyThemeImmediate();
        }

        private void InitParticles()
        {
            _phaseSeed = (themeIndex + 1) * 1.73f;
            _sheenTimer = themeIndex * 0.9f;

            if (emberRects != null && (_emberX == null || _emberX.Length != emberRects.Length))
            {
                int n = emberRects.Length;
                _emberX = new float[n];
                _emberY = new float[n];
                _emberSpeed = new float[n];
                _emberPhase = new float[n];
                for (int i = 0; i < n; i++)
                {
                    float frac = (i + 0.5f) / Mathf.Max(1, n);
                    _emberX[i] = Mathf.Lerp(16f, panelSize.x - 16f, (frac * 1.618f) % 1f);
                    _emberY[i] = Mathf.Lerp(0f, panelSize.y, frac);
                    _emberSpeed[i] = Mathf.Lerp(32f, 84f, ((i * 37) % 10) / 10f);
                    _emberPhase[i] = i * 1.13f;
                }
            }

            if (streakRects != null && (_streakOffset == null || _streakOffset.Length != streakRects.Length))
            {
                _streakOffset = new float[streakRects.Length];
                for (int i = 0; i < streakRects.Length; i++)
                    _streakOffset[i] = (float)i / Mathf.Max(1, streakRects.Length);
            }
        }

        private void ApplyThemeImmediate()
        {
            int idx = Mathf.Clamp(themeIndex, 0, BgColors.Length - 1);
            if (bgTintImage != null) bgTintImage.color = BgColors[idx];
            if (radialAuraImage != null) radialAuraImage.color = AuraColors[idx];
            if (rimBorderImage != null)
            {
                Color r = AuraColors[idx];
                rimBorderImage.color = new Color(r.r, r.g, r.b, isHighlighted ? 0.45f : 0.20f);
            }
            if (floorRingImage != null)
            {
                Color fr = AuraColors[idx];
                floorRingImage.color = new Color(fr.r, fr.g, fr.b, isHighlighted ? 0.72f : 0.35f);
            }
            if (themedAccentImages != null)
            {
                Color ac = AuraColors[idx];
                ac.a = 1f;
                for (int i = 0; i < themedAccentImages.Length; i++)
                    if (themedAccentImages[i] != null)
                        themedAccentImages[i].color = ac;
            }
            if (streakImages != null)
            {
                Color s = AuraColors[idx];
                for (int i = 0; i < streakImages.Length; i++)
                    if (streakImages[i] != null)
                        streakImages[i].color = new Color(s.r, s.g, s.b, isHighlighted ? 0.16f : 0.08f);
            }
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            float t = Time.unscaledTime + _phaseSeed;
            float energy = isHighlighted ? 1f : 0.55f;
            int idx = Mathf.Clamp(themeIndex, 0, BgColors.Length - 1);

            // 1. Pulsing radial hero aura + floor spotlight ring
            if (radialAuraImage != null)
            {
                float pulse = 0.5f + 0.5f * Mathf.Sin(t * 2.2f);
                float sc = Mathf.Lerp(0.94f, 1.10f, pulse);
                radialAuraImage.rectTransform.localScale = new Vector3(sc, sc, 1f);
                Color ac = AuraColors[idx];
                ac.a = Mathf.Lerp(0.42f, 0.80f, pulse) * energy;
                radialAuraImage.color = ac;
                if (floorRingImage != null)
                {
                    float rsc = Mathf.Lerp(0.97f, 1.03f, pulse);
                    floorRingImage.rectTransform.localScale = new Vector3(rsc, rsc, 1f);
                    floorRingImage.color = new Color(ac.r, ac.g, ac.b, Mathf.Lerp(0.45f, 0.82f, pulse) * energy);
                }
            }

            // 2. Drifting diagonal energy streaks
            if (streakRects != null && _streakOffset != null)
            {
                float travelW = panelSize.x + panelSize.y * 0.65f + 160f;
                for (int i = 0; i < streakRects.Length; i++)
                {
                    if (streakRects[i] == null) continue;
                    _streakOffset[i] = (_streakOffset[i] + dt * (0.14f + (i % 3) * 0.03f) * energy) % 1f;
                    float x = -120f + _streakOffset[i] * travelW;
                    streakRects[i].anchoredPosition = new Vector2(x, -panelSize.y * 0.5f);
                }
            }

            // 3. Rising glowing embers / sparks
            if (emberRects != null && _emberY != null)
            {
                Color ec = EmberColors[idx];
                for (int i = 0; i < emberRects.Length; i++)
                {
                    if (emberRects[i] == null) continue;
                    _emberY[i] -= _emberSpeed[i] * dt * energy;
                    if (_emberY[i] < -16f)
                    {
                        _emberY[i] = panelSize.y + 12f;
                        _emberX[i] = Mathf.Lerp(16f, panelSize.x - 16f, ((_emberX[i] * 1.37f + 73f) % 100f) / 100f);
                    }
                    float sway = Mathf.Sin(t * 2.4f + _emberPhase[i]) * 12f;
                    emberRects[i].anchoredPosition = new Vector2(_emberX[i] + sway, -_emberY[i]);

                    if (emberImages != null && i < emberImages.Length && emberImages[i] != null)
                    {
                        float normY = Mathf.Clamp01(_emberY[i] / Mathf.Max(1f, panelSize.y));
                        float edgeFade = Mathf.Sin(normY * Mathf.PI);
                        float flicker = 0.65f + 0.35f * Mathf.Sin(t * 6.5f + _emberPhase[i] * 2f);
                        emberImages[i].color = new Color(ec.r, ec.g, ec.b, edgeFade * flicker * 0.88f * energy);
                    }
                }
            }

            // 4. Periodic diagonal holographic gloss sweep every ~3.4s
            if (sheenRect != null)
            {
                _sheenTimer = (_sheenTimer + dt) % 3.6f;
                float sweep = Mathf.Clamp01(_sheenTimer / 0.85f);
                bool active = _sheenTimer < 0.85f && isHighlighted;
                if (sheenRect.gameObject.activeSelf != active) sheenRect.gameObject.SetActive(active);
                if (active)
                {
                    float sx = Mathf.Lerp(-panelSize.x * 0.45f, panelSize.x * 1.45f, sweep);
                    sheenRect.anchoredPosition = new Vector2(sx, -panelSize.y * 0.5f);
                }
            }

            // 5. Smooth breathing idle float on Hero art (keeps hero alive inside the card!)
            if (animateCharacterFloat && characterRect != null && _capturedChar)
            {
                float s = Mathf.Sin(t * floatSpeed);
                characterRect.anchoredPosition = _charBasePos + new Vector2(0f, s * floatAmplitude);
                float sc = 1f + s * 0.012f;
                characterRect.localScale = new Vector3(sc, sc, 1f);
            }
        }
    }
}
