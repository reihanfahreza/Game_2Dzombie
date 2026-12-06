using UnityEngine;
using TMPro;
using static Outbreak.UI.OutbreakLocalization;

namespace Outbreak.UI
{
    /// <summary>
    /// 3-step tutorial shown over the first mission (kit 6). The dark layer is four rects around a spotlight hole,
    /// so the highlighted part of the HUD stays lit. The game stays paused until the player finishes or skips it.
    /// </summary>
    public class OutbreakTutorialOverlay : MonoBehaviour
    {
        private const float CanvasW = 1920f;
        private const float CanvasH = 1080f;
        private const float FrameWidth = 6f;

        private struct Step
        {
            public Rect hole;
            public Vector2 callout;
            public Vector2 arrow;
            public bool arrowUp;
            public string line1;
            public string line2;
        }

        private static readonly Step[] Steps =
        {
            new Step
            {
                hole = new Rect(676f, 984f, 608f, 88f), callout = new Vector2(760f, 600f), arrow = new Vector2(980f, 920f),
                line1 = "Use W A S D to move around.", line2 = "Click the left mouse button to shoot."
            },
            new Step
            {
                hole = new Rect(32f, 854f, 292f, 206f), callout = new Vector2(60f, 480f), arrow = new Vector2(178f, 796f),
                line1 = "Press E to use a MEDKIT when you're hurt.", line2 = "Press Q to open an AMMO BOX when you run out."
            },
            new Step
            {
                hole = new Rect(640f, 20f, 640f, 210f), callout = new Vector2(560f, 330f), arrow = new Vector2(960f, 240f), arrowUp = true,
                line1 = "Finish the objective before the timer hits 0.", line2 = "Your HP and ammo are in the top-left panel."
            }
        };

        [SerializeField] private RectTransform[] shadeRects; // top, bottom, left, right of the hole
        [SerializeField] private RectTransform[] frameRects; // top, bottom, left, right edge of the hole
        [SerializeField] private RectTransform callout;
        [SerializeField] private RectTransform arrow;
        [SerializeField] private TextMeshProUGUI stepLine1;
        [SerializeField] private TextMeshProUGUI stepLine2;
        [SerializeField] private OutbreakButton stepTag;
        [SerializeField] private OutbreakButton nextButton;
        [SerializeField] private GameObject[] dotsOn;

        private int _step;

        public void Setup(RectTransform[] shades, RectTransform[] frames, RectTransform calloutRt, RectTransform arrowRt,
            TextMeshProUGUI line1, TextMeshProUGUI line2, OutbreakButton tag, OutbreakButton next, GameObject[] dots)
        {
            shadeRects = shades;
            frameRects = frames;
            callout = calloutRt;
            arrow = arrowRt;
            stepLine1 = line1;
            stepLine2 = line2;
            stepTag = tag;
            nextButton = next;
            dotsOn = dots;
        }

        public void Begin()
        {
            _step = 0;
            ApplyStep();
        }

        public void NextStep()
        {
            if (_step >= Steps.Length - 1)
            {
                Finish();
                return;
            }
            _step++;
            OutbreakUIManager.Instance?.PlayClickSFX();
            ApplyStep();
        }

        public void Finish()
        {
            OutbreakUIManager.Instance?.PlayClickSFX();
            OutbreakUIManager.Instance?.CloseModal();
        }

        private void ApplyStep()
        {
            Step s = Steps[_step];
            PlaceHole(s.hole);

            if (callout != null)
            {
                callout.anchoredPosition = new Vector2(s.callout.x + callout.sizeDelta.x * 0.5f, -(s.callout.y + callout.sizeDelta.y * 0.5f));
            }
            if (arrow != null)
            {
                // tutorial_arrow_down.png: the triangle's centre column is at x = 40 and its top edge at y = 4 of the 84x60 sprite
                arrow.anchoredPosition = new Vector2(s.arrow.x + 2f, -(s.arrow.y + 26f));
                arrow.localScale = new Vector3(1f, s.arrowUp ? -1f : 1f, 1f);
            }

            if (stepLine1 != null) stepLine1.text = Tr(s.line1);
            if (stepLine2 != null) stepLine2.text = Tr(s.line2);
            if (stepTag != null) stepTag.SetText($"{_step + 1} / {Steps.Length}");
            if (nextButton != null) nextButton.SetText(Tr(_step == Steps.Length - 1 ? "START" : "NEXT"));

            if (dotsOn != null)
            {
                for (int i = 0; i < dotsOn.Length; i++)
                {
                    if (dotsOn[i] != null) dotsOn[i].SetActive(i == _step);
                }
            }
        }

        private void PlaceHole(Rect h)
        {
            if (shadeRects != null && shadeRects.Length == 4)
            {
                SetRect(shadeRects[0], 0f, 0f, CanvasW, h.y);
                SetRect(shadeRects[1], 0f, h.yMax, CanvasW, CanvasH - h.yMax);
                SetRect(shadeRects[2], 0f, h.y, h.x, h.height);
                SetRect(shadeRects[3], h.xMax, h.y, CanvasW - h.xMax, h.height);
            }
            if (frameRects != null && frameRects.Length == 4)
            {
                SetRect(frameRects[0], h.x, h.y, h.width, FrameWidth);
                SetRect(frameRects[1], h.x, h.yMax - FrameWidth, h.width, FrameWidth);
                SetRect(frameRects[2], h.x, h.y, FrameWidth, h.height);
                SetRect(frameRects[3], h.xMax - FrameWidth, h.y, FrameWidth, h.height);
            }
        }

        // Same top-left 1920x1080 coordinates the scene builder uses
        private static void SetRect(RectTransform rt, float x, float y, float w, float h)
        {
            if (rt == null) return;
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x + w * 0.5f, -(y + h * 0.5f));
        }
    }
}
