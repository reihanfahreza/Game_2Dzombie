using UnityEngine;
using static Outbreak.UI.OutbreakLocalization;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Single Responsibility — Presenter HUD Latihan Tempur &amp; Tur Sorotan Lobi]
    /// Mengelola 4 langkah latihan tempur langsung (WASD, Serang, Reload, Medkit/Ammo)
    /// serta tur sorotan 3 langkah di Lobby (Heroes, Daily/Shop, Play).
    /// </summary>
    public partial class OutbreakTutorialOverlay
    {
        public void UpdateTrainingProgress(int step, float progress, string counter, bool doneE, bool doneQ)
        {
            _lastTrainStep = Mathf.Clamp(step, 0, TrainTitles.Length - 1);
            _lastTrainProgress = Mathf.Clamp01(progress);
            _lastTrainCounter = counter;
            _lastDoneE = doneE;
            _lastDoneQ = doneQ;

            bool complete = _lastTrainStep >= 4;
            Color accentCol = complete ? new Color(0.45f, 0.88f, 0.24f, 1f) : new Color(1f, 0.80f, 0.14f, 1f);
            if (trainingAccentBar != null) trainingAccentBar.color = accentCol;
            if (trainingStepBadgeText != null)
                trainingStepBadgeText.text = complete ? Tr("COMPLETE") : TrF("STEP {0} / 4", _lastTrainStep + 1);
            if (trainingKeycapText != null)
                trainingKeycapText.text = Tr(TrainKeyLabels[_lastTrainStep]);
            if (trainingTitleText != null)
                trainingTitleText.text = Tr(TrainTitles[_lastTrainStep]);
            if (trainingDescText != null)
                trainingDescText.text = Tr(TrainDescs[_lastTrainStep]);
            if (trainingProgressFill != null)
            {
                trainingProgressFill.rectTransform.localScale = new Vector3(_lastTrainProgress, 1f, 1f);
                trainingProgressFill.color = accentCol;
            }
            if (trainingCounterText != null)
                trainingCounterText.text = counter;

            if (trainingSuppliesRow != null)
                trainingSuppliesRow.SetActive(_lastTrainStep == 3);
            if (_lastTrainStep == 3)
            {
                Color onCol = new Color(0.22f, 0.56f, 0.14f, 1f);
                Color offCol = new Color(0.14f, 0.16f, 0.22f, 1f);
                if (trainingChipEBg != null) trainingChipEBg.color = doneE ? onCol : offCol;
                if (trainingChipQBg != null) trainingChipQBg.color = doneQ ? onCol : offCol;
                if (trainingChipEText != null) trainingChipEText.text = (doneE ? "[OK] " : "") + $"E  •  {Tr("MEDKIT")}";
                if (trainingChipQText != null) trainingChipQText.text = (doneQ ? "[OK] " : "") + $"Q  •  {Tr("AMMO BOX")}";
            }
        }

        private void ApplyTourStep()
        {
            TourStep s = LobbyTourSteps[Mathf.Clamp(_step, 0, LobbyTourSteps.Length - 1)];
            PlaceHole(s.hole);

            if (callout != null)
            {
                callout.anchoredPosition = new Vector2(s.callout.x + callout.sizeDelta.x * 0.5f, -(s.callout.y + callout.sizeDelta.y * 0.5f));
            }
            if (arrow != null)
            {
                _arrowBasePos = new Vector2(s.arrow.x, -s.arrow.y);
                _arrowBaseRot = s.arrowRotZ;
                arrow.anchoredPosition = _arrowBasePos;
                arrow.localScale = Vector3.one;
                arrow.localEulerAngles = new Vector3(0f, 0f, s.arrowRotZ);
            }

            if (tourTitleText != null) tourTitleText.text = Tr(s.title);
            if (stepLine1 != null) stepLine1.text = Tr(s.line1);
            if (stepLine2 != null) stepLine2.text = Tr(s.line2);

            string tagStr = $"{_step + 1} / {LobbyTourSteps.Length}";
            if (tourStepTagText != null) tourStepTagText.text = tagStr;
            if (stepTag != null) stepTag.SetText(tagStr);

            string nextStr = Tr(_step == LobbyTourSteps.Length - 1 ? "LET'S GO!" : "NEXT");
            if (nextButton != null) nextButton.SetText(nextStr);
            if (tourNextLabelTexts != null)
            {
                for (int i = 0; i < tourNextLabelTexts.Length; i++)
                    if (tourNextLabelTexts[i] != null) tourNextLabelTexts[i].text = nextStr;
            }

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

        private static void SetRect(RectTransform rt, float x, float y, float w, float h)
        {
            if (rt == null) return;
            rt.sizeDelta = new Vector2(w, h);
            rt.anchoredPosition = new Vector2(x + w * 0.5f, -(y + h * 0.5f));
        }
    }
}
