using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Outbreak.UI
{
    /// <summary>
    /// Animates the segmented loading bar (40 segments) and moves the running hero along it.
    /// When finished it opens the main menu.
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

        private float _t;
        private Vector2 _runnerBase;
        private Vector2 _shadowBase;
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

        private void Capture()
        {
            if (_captured) return;
            if (runner != null) _runnerBase = runner.anchoredPosition;
            if (runnerShadow != null) _shadowBase = runnerShadow.anchoredPosition;
            _captured = true;
        }

        private void OnEnable()
        {
            Capture();
            _t = 0f;
            SetProgress(0f);
        }

        private void Update()
        {
            _t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(_t / Mathf.Max(0.01f, duration));
            SetProgress(p);
            if (p >= 1f && goToMainMenuWhenDone && OutbreakUIManager.Instance != null)
            {
                OutbreakUIManager.Instance.NavToMainMenu();
            }
        }

        public void SetProgress(float p)
        {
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
            float dx = (k - designSegments) * segmentStep;
            if (runner != null) runner.anchoredPosition = _runnerBase + new Vector2(dx, 0f);
            if (runnerShadow != null) runnerShadow.anchoredPosition = _shadowBase + new Vector2(dx, 0f);
        }
    }
}
