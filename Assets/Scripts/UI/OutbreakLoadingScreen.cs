using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Single Responsibility — Layar Loading Awal]
    /// Menganimasikan progress bar 40 segmen beserta karakter Hero yang benar-benar berlari (6 frame r4)
    /// mengikuti ujung bar sebelum masuk ke Main Menu.
    /// </summary>
    public class OutbreakLoadingScreen : MonoBehaviour
    {
        [SerializeField] private Image[] segments;
        [SerializeField] private Sprite filledSprite;
        [SerializeField] private Sprite headSprite;
        [SerializeField] private Sprite emptySprite;
        [SerializeField] private TextMeshProUGUI[] percentTexts;
        [SerializeField] private RectTransform runner;
        [SerializeField] private RectTransform runnerShadow;
        [SerializeField] private float segmentStep = 29f;
        [SerializeField] private int designSegments = 27; // segments filled in the design layout (68%)
        [SerializeField] private float duration = 3f;
        [SerializeField] private bool goToMainMenuWhenDone = true;

        [Header("Animated Runner Frames (6-frame r4 run cycle per hero — 7 Heroes)")]
        [SerializeField] private Sprite[] alekkRunFrames;
        [SerializeField] private Sprite[] erikaRunFrames;
        [SerializeField] private Sprite[] rexRunFrames;
        [SerializeField] private Sprite[] vexRunFrames;
        [SerializeField] private Sprite[] lunaRunFrames;
        [SerializeField] private Sprite[] novaRunFrames;
        [SerializeField] private Sprite[] hankRunFrames;
        [SerializeField] private float runFps = 13f;

        private float _t;
        private float _animTime;
        private Vector2 _runnerBase;
        private Vector2 _shadowBase;
        private Image _runnerImage;
        private bool _captured;

        public void Setup(Image[] segs, Sprite filled, Sprite head, Sprite empty, TextMeshProUGUI[] percents, RectTransform runnerRt, RectTransform shadowRt, float step, int designK)
        {
            segments = segs;
            filledSprite = filled;
            headSprite = head;
            emptySprite = empty;
            percentTexts = percents;
            runner = runnerRt;
            runnerShadow = shadowRt;
            segmentStep = step;
            designSegments = designK;
        }

        public void SetupRunFrames(Sprite[] alekk, Sprite[] erika, Sprite[] hank)
        {
            alekkRunFrames = alekk;
            erikaRunFrames = erika;
            hankRunFrames = hank;
        }

        public void SetupAllHeroRunFrames(
            Sprite[] alekk, Sprite[] erika, Sprite[] rex, Sprite[] vex, Sprite[] luna, Sprite[] nova, Sprite[] hank)
        {
            alekkRunFrames = alekk;
            erikaRunFrames = erika;
            rexRunFrames = rex;
            vexRunFrames = vex;
            lunaRunFrames = luna;
            novaRunFrames = nova;
            hankRunFrames = hank;
        }

        private void Capture()
        {
            if (_captured) return;
            if (runner != null)
            {
                _runnerBase = runner.anchoredPosition;
                _runnerImage = runner.GetComponent<Image>();
            }
            if (runnerShadow != null) _shadowBase = runnerShadow.anchoredPosition;
            _captured = true;
        }

        private Sprite[] ActiveRunFrames()
        {
            int hero = OutbreakUIManager.Instance != null ? OutbreakUIManager.Instance.SelectedHeroIndex : 0;
            switch (hero)
            {
                case 1: if (erikaRunFrames != null && erikaRunFrames.Length > 0) return erikaRunFrames; break;
                case 2: if (rexRunFrames != null && rexRunFrames.Length > 0) return rexRunFrames; break;
                case 3: if (vexRunFrames != null && vexRunFrames.Length > 0) return vexRunFrames; break;
                case 4: if (lunaRunFrames != null && lunaRunFrames.Length > 0) return lunaRunFrames; break;
                case 5: if (novaRunFrames != null && novaRunFrames.Length > 0) return novaRunFrames; break;
                case 6: if (hankRunFrames != null && hankRunFrames.Length > 0) return hankRunFrames; break;
            }
            return alekkRunFrames;
        }

        private void OnEnable()
        {
            Capture();
            _t = 0f;
            _animTime = 0f;
            SetProgress(0f);
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            _t += dt;
            _animTime += dt;
            float p = Mathf.Clamp01(_t / Mathf.Max(0.01f, duration));
            SetProgress(p);
            if (p >= 1f && goToMainMenuWhenDone && OutbreakUIManager.Instance != null)
            {
                OutbreakUIManager.Instance.NavToMainMenu();
            }
        }

        public void SetProgress(float p)
        {
            Capture();
            if (segments == null || segments.Length == 0) return;
            int n = segments.Length;
            int k = Mathf.Clamp(Mathf.RoundToInt(p * n), 0, n);
            for (int i = 0; i < n; i++)
            {
                if (segments[i] == null) continue;
                segments[i].sprite = i == k - 1 ? headSprite : (i < k ? filledSprite : emptySprite);
            }
            if (percentTexts != null)
            {
                string pctStr = Mathf.RoundToInt(p * 100f) + "%";
                foreach (var t in percentTexts)
                {
                    if (t != null) t.text = pctStr;
                }
            }

            // Smooth continuous glide synced with the exact bar progress + lively 6-frame sprint stride
            bool running = p > 0f && p < 1f;
            bool staticPreview = running && _animTime <= 0.0001f;
            float frame = staticPreview ? 1.35f : _animTime * runFps;
            float dx = (p * n - designSegments) * segmentStep;
            float bob = running ? Mathf.Abs(Mathf.Sin(frame * Mathf.PI / 3f)) * 7f : 0f;
            float tilt = running ? -4.5f + Mathf.Sin(frame * Mathf.PI / 1.5f) * 2.2f : 0f;

            if (runner != null)
            {
                runner.anchoredPosition = _runnerBase + new Vector2(dx, bob);
                runner.localEulerAngles = new Vector3(0f, 0f, tilt);
                Sprite[] frames = ActiveRunFrames();
                if (_runnerImage != null && frames != null && frames.Length > 0)
                {
                    int idx = staticPreview ? 1 % frames.Length : (running ? Mathf.FloorToInt(frame) % frames.Length : 0);
                    if (frames[idx] != null)
                    {
                        _runnerImage.sprite = frames[idx];
                        _runnerImage.preserveAspect = true;
                        runner.localScale = Vector3.one; // r4 frames natively face right!
                    }
                }
            }
            if (runnerShadow != null)
            {
                runnerShadow.anchoredPosition = _shadowBase + new Vector2(dx, 0f);
                float shScale = 1f - bob * 0.03f;
                runnerShadow.localScale = new Vector3(shScale, 1f, 1f);
            }
        }
    }
}
