using UnityEngine;
using Outbreak.Gameplay;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Single Responsibility — Presenter Tab 0: DEADEYE RANGE (Shooting Range 30 Detik)]
    /// Menangani pilihan tingkat kesulitan (Easy/Normal/Hard), tembakan target zombie vs helm survivor,
    /// serta sinkronisasi tampilan arena, skor, kombo, dan timer di Popup Events Hub.
    /// </summary>
    public sealed partial class OutbreakEventsController
    {
        public void SetRangeDiff0() { uiManager?.PlayClickSFX(); _rangeGame.SetDifficulty(0); RefreshRangeView(); }
        public void SetRangeDiff1() { uiManager?.PlayClickSFX(); _rangeGame.SetDifficulty(1); RefreshRangeView(); }
        public void SetRangeDiff2() { uiManager?.PlayClickSFX(); _rangeGame.SetDifficulty(2); RefreshRangeView(); }

        public void OnRangePlayClicked()
        {
            uiManager?.PlayClickSFX();
            if (_rangeGame.IsRunning) _rangeGame.ResetGame();
            else _rangeGame.StartGame();
            RefreshRangeView();
        }

        public void OnRangeArenaMissedClick()
        {
            if (!_rangeGame.IsRunning) return;
            uiManager?.PlayDryFireSFX();
            _rangeGame.RecordMissedShot();
            RefreshRangeView();
        }

        public void OnRangeTargetClicked0() => HandleRangeTargetClick(0);
        public void OnRangeTargetClicked1() => HandleRangeTargetClick(1);
        public void OnRangeTargetClicked2() => HandleRangeTargetClick(2);
        public void OnRangeTargetClicked3() => HandleRangeTargetClick(3);

        private void HandleRangeTargetClick(int slotIdx)
        {
            if (!_rangeGame.IsRunning)
            {
                // Auto-start latihan 30 detik langsung saat pemain menembak target di posisi idle
                uiManager?.PlayClickSFX();
                _rangeGame.StartGame();
                RefreshRangeView();
                return;
            }
            _rangeGame.ClickTarget(slotIdx, out RangeTargetKind kind);
            if (kind == RangeTargetKind.None) return;

            if (kind == RangeTargetKind.SurvivorDecoy) uiManager?.PlayErrorSFX();
            else
            {
                uiManager?.PlayShootSFX(5); // Suara sniper PHANTOM yang tegas
                uiManager?.PlayHitZombieSFX();
            }
            RefreshRangeView();
        }

        private void RefreshRangeView()
        {
            if (rangeTimerText != null)
            {
                int sec = Mathf.CeilToInt(_rangeGame.TimeRemaining);
                rangeTimerText.text = $"TIME  00:{sec:00}";
            }
            if (rangeScoreText != null) rangeScoreText.text = $"SCORE  {_rangeGame.Score:N0}".Replace(',', '.');
            if (rangeComboText != null) rangeComboText.text = $"COMBO x{_rangeGame.Combo} • {_rangeGame.AccuracyPercent}%";
            if (rangeBestText != null) rangeBestText.text = $"BEST: {_rangeGame.BestScore:N0}  •  RANK {_rangeGame.CurrentRank}".Replace(',', '.');
            if (rangeTipText != null)
            {
                string msg = string.IsNullOrEmpty(_rangeGame.StatusMessage)
                    ? $"Score {DeadeyeRangeEvent.GetTargetScore(_rangeGame.Difficulty)}+ to earn +${DeadeyeRangeEvent.GetRewardCash(_rangeGame.Difficulty)} & +{DeadeyeRangeEvent.GetRewardTokens(_rangeGame.Difficulty)} Tokens!"
                    : _rangeGame.StatusMessage;
                rangeTipText.text = Tr(msg);
            }
            if (rangePlayBtnText != null) rangePlayBtnText.text = _rangeGame.IsRunning ? Tr("STOP RANGE") : Tr("PLAY RANGE");

            if (rangeDiffBtnImages != null)
            {
                for (int d = 0; d < rangeDiffBtnImages.Length; d++)
                {
                    bool act = (_rangeGame.Difficulty == d);
                    if (rangeDiffBtnImages[d] != null) rangeDiffBtnImages[d].sprite = act ? btnGoldSprite : btnDarkSprite;
                    if (rangeDiffNameTexts != null && d < rangeDiffNameTexts.Length && rangeDiffNameTexts[d] != null)
                        rangeDiffNameTexts[d].color = act ? ColInk : Color.white;
                    if (rangeDiffSubTexts != null && d < rangeDiffSubTexts.Length && rangeDiffSubTexts[d] != null)
                        rangeDiffSubTexts[d].color = act ? new Color(0.16f, 0.11f, 0.02f, 1f) : new Color(0.69f, 0.71f, 0.75f, 1f);
                }
            }

            if (rangeTargetSlots != null)
            {
                float arenaW = rangeArenaRect != null ? rangeArenaRect.rect.width : 824f;
                float arenaH = rangeArenaRect != null ? rangeArenaRect.rect.height : 434f;
                if (arenaW < 100f) arenaW = 824f;
                if (arenaH < 100f) arenaH = 434f;

                for (int i = 0; i < rangeTargetSlots.Length; i++)
                {
                    var ui = rangeTargetSlots[i];
                    if (ui == null || ui.root == null) continue;

                    RangeTargetSlot slot = _rangeGame.IsRunning ? _rangeGame.GetSlot(i) : GetIdlePreviewSlot(i);
                    ui.root.SetActive(slot.Active);
                    if (!slot.Active) continue;

                    if (ui.rectTransform != null)
                    {
                        float px = slot.NormX * arenaW;
                        float py = -slot.NormY * arenaH;
                        ui.rectTransform.anchoredPosition = new Vector2(px, py);
                    }

                    Sprite sp = slot.Kind switch
                    {
                        RangeTargetKind.ToxicBonus => toxicSprite,
                        RangeTargetKind.Runner => runnerSprite,
                        RangeTargetKind.SurvivorDecoy => survivorHelmetSprite,
                        _ => walkerSprite
                    };
                    Color ringCol = slot.Kind switch
                    {
                        RangeTargetKind.ToxicBonus => ColGold,
                        RangeTargetKind.SurvivorDecoy => ColBlue,
                        _ => ColRed
                    };
                    string label = slot.Kind switch
                    {
                        RangeTargetKind.ToxicBonus => "+200 BONUS",
                        RangeTargetKind.SurvivorDecoy => "DON'T SHOOT!",
                        RangeTargetKind.Walker => "+100 KILL!",
                        _ => ""
                    };

                    if (ui.artImage != null && sp != null) ui.artImage.sprite = sp;
                    if (ui.ringImage != null) ui.ringImage.color = ringCol;
                    bool showTag = !string.IsNullOrEmpty(label);
                    if (ui.tagRoot != null) ui.tagRoot.SetActive(showTag);
                    if (showTag)
                    {
                        Color tagCol = slot.Kind == RangeTargetKind.ToxicBonus ? ColGold
                            : (slot.Kind == RangeTargetKind.SurvivorDecoy ? ColBlue : ColGreenBright);
                        if (ui.tagBorder != null) ui.tagBorder.color = tagCol;
                        if (ui.tagText != null) { ui.tagText.text = label; ui.tagText.color = tagCol; }
                    }
                }
            }
        }

        private static RangeTargetSlot GetIdlePreviewSlot(int i)
        {
            return i switch
            {
                0 => new RangeTargetSlot { Active = true, Kind = RangeTargetKind.Walker, NormX = 0.19f, NormY = 0.52f },
                1 => new RangeTargetSlot { Active = true, Kind = RangeTargetKind.ToxicBonus, NormX = 0.53f, NormY = 0.43f },
                2 => new RangeTargetSlot { Active = true, Kind = RangeTargetKind.Runner, NormX = 0.82f, NormY = 0.58f },
                3 => new RangeTargetSlot { Active = true, Kind = RangeTargetKind.SurvivorDecoy, NormX = 0.37f, NormY = 0.67f },
                _ => default
            };
        }
    }
}
