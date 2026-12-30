using System;
using UnityEngine;
using Outbreak.Core;

namespace Outbreak.UI
{
    /// <summary>
    /// Bagian <see cref="OutbreakMenuV13Controller"/> khusus menangani Popup Pilih Misi (Select Mission)
    /// dan Popup Hadiah Harian 7 Hari (Daily Reward).
    /// </summary>
    public partial class OutbreakMenuV13Controller
    {
        // ==================== POPUP 1: SELECT MISSION ====================

        private int GetRecommendedMission()
        {
            if (uiManager == null) return 1;
            for (int n = 1; n <= 5; n++)
                if (uiManager.IsMissionUnlocked(n) && !uiManager.IsMissionCleared(n)) return n;
            return Mathf.Clamp(uiManager.SelectedMission, 1, 5);
        }

        public void OpenMissionSelectDefault()
        {
            uiManager?.PlayClickSFX();
            OpenMissionSelectFor(uiManager != null ? Mathf.Clamp(uiManager.SelectedMission, 1, 5) : 1);
        }

        public void OpenMissionSelect1() { uiManager?.PlayClickSFX(); OpenMissionSelectFor(1); }
        public void OpenMissionSelect2() { uiManager?.PlayClickSFX(); OpenMissionSelectFor(2); }
        public void OpenMissionSelect3() { uiManager?.PlayClickSFX(); OpenMissionSelectFor(3); }
        public void OpenMissionSelect4() { uiManager?.PlayClickSFX(); OpenMissionSelectFor(4); }
        public void OpenMissionSelect5() { uiManager?.PlayClickSFX(); OpenMissionSelectFor(5); }

        public void OpenMissionSelectFor(int missionNumber)
        {
            _missionPopupSel = Mathf.Clamp(missionNumber, 1, 5);
            if (uiManager != null && uiManager.IsMissionUnlocked(_missionPopupSel))
                uiManager.SelectMission(_missionPopupSel);
            SetPopupInternal(MenuV13Popup.MissionSelect);
            RefreshMissionSelectPopup();
        }

        public void SelectMissionRow1() { uiManager?.PlayClickSFX(); SelectMissionRow(1); }
        public void SelectMissionRow2() { uiManager?.PlayClickSFX(); SelectMissionRow(2); }
        public void SelectMissionRow3() { uiManager?.PlayClickSFX(); SelectMissionRow(3); }
        public void SelectMissionRow4() { uiManager?.PlayClickSFX(); SelectMissionRow(4); }
        public void SelectMissionRow5() { uiManager?.PlayClickSFX(); SelectMissionRow(5); }

        private void SelectMissionRow(int n)
        {
            _missionPopupSel = Mathf.Clamp(n, 1, 5);
            if (uiManager != null) uiManager.SelectMission(_missionPopupSel);
            RefreshMissionSelectPopup();
        }

        public void DeploySelectedMission()
        {
            if (uiManager == null || !uiManager.IsMissionUnlocked(_missionPopupSel))
            {
                uiManager?.PlayErrorSFX();
                return;
            }
            uiManager.SelectMission(_missionPopupSel);
            SetPopupInternal(MenuV13Popup.None);
            uiManager.NavToGameplay();
        }

        private void RefreshMissionSelectPopup()
        {
            if (uiManager == null) return;
            int nextRec = GetRecommendedMission();

            if (missionRows != null)
            {
                foreach (var row in missionRows)
                {
                    if (row == null) continue;
                    int n = row.missionNumber;
                    bool unlocked = uiManager.IsMissionUnlocked(n);
                    bool cleared = uiManager.IsMissionCleared(n);
                    bool isSel = n == _missionPopupSel;
                    bool isCurrent = unlocked && !cleared && n == nextRec;
                    MissionPinUI data = uiManager.GetMissionInfo(n);
                    MissionRuleConfig rule = MissionRuleConfig.ForMission(n);

                    if (row.borderImage != null) row.borderImage.color = isSel ? ColGold : ColInk;
                    if (row.accentBar != null) row.accentBar.color = unlocked ? rule.AccentColor : new Color(0.33f, 0.33f, 0.35f, 1f);
                    if (row.mapThumbImage != null)
                    {
                        row.mapThumbImage.sprite = GetMissionMapSprite(n);
                        row.mapThumbImage.color = new Color(1f, 1f, 1f, unlocked ? 0.55f : 0.22f);
                    }
                    if (row.pinHexImage != null)
                    {
                        Sprite hex = unlocked && pinHexUnlockedSprites != null && n - 1 < pinHexUnlockedSprites.Length
                            ? pinHexUnlockedSprites[n - 1] : pinHexLockedSprite;
                        if (hex != null) row.pinHexImage.sprite = hex;
                    }
                    if (row.pinIconImage != null) row.pinIconImage.gameObject.SetActive(unlocked);
                    if (row.pinLockObj != null) row.pinLockObj.SetActive(!unlocked);

                    if (row.titleText != null)
                    {
                        row.titleText.text = TrF("MISSION {0}", n);
                        row.titleText.color = unlocked ? Color.white : new Color(0.557f, 0.557f, 0.580f, 1f);
                    }
                    if (row.diffText != null && data != null)
                    {
                        row.diffText.text = Tr(data.difficulty);
                        row.diffText.color = unlocked ? rule.AccentColor : new Color(0.478f, 0.478f, 0.502f, 1f);
                    }
                    if (row.mapText != null) row.mapText.text = $"•  {rule.MapShortTag}";

                    if (row.starsGroup != null) row.starsGroup.SetActive(cleared);
                    if (cleared && row.starImages != null)
                    {
                        int earned = uiManager.GetMissionStars(n);
                        for (int s = 0; s < row.starImages.Length; s++)
                            if (row.starImages[s] != null)
                                row.starImages[s].sprite = s < earned ? starFilledSprite : starEmptySprite;
                    }
                    if (row.nextTag != null) row.nextTag.SetActive(isCurrent);
                    if (row.lockIcon != null) row.lockIcon.SetActive(!unlocked);
                    if (row.statusText != null)
                    {
                        row.statusText.text = cleared ? Tr("CLEARED") : (unlocked ? Tr("OPEN") : Tr("LOCKED"));
                        row.statusText.color = cleared ? ColGreen : (unlocked ? ColGold : ColDanger);
                    }
                }
            }

            int sel = Mathf.Clamp(_missionPopupSel, 1, 5);
            MissionPinUI selData = uiManager.GetMissionInfo(sel);
            MissionRuleConfig selRule = MissionRuleConfig.ForMission(sel);
            bool selUnlocked = uiManager.IsMissionUnlocked(sel);
            bool selCleared = uiManager.IsMissionCleared(sel);
            int selStars = uiManager.GetMissionStars(sel);

            if (previewMapImage != null) previewMapImage.sprite = GetMissionMapSprite(sel);
            if (previewMapTagText != null) previewMapTagText.text = Tr(selRule.MapDetailTag);
            if (previewMissionIconImage != null && missionBadgeSprites != null && sel - 1 < missionBadgeSprites.Length && missionBadgeSprites[sel - 1] != null)
            {
                previewMissionIconImage.sprite = missionBadgeSprites[sel - 1];
                previewMissionIconImage.preserveAspect = true;
            }
            if (previewDiffStampImage != null && diffStampSprites != null && sel - 1 < diffStampSprites.Length)
                previewDiffStampImage.sprite = diffStampSprites[sel - 1];
            if (previewDiffStampText != null && selData != null)
            {
                previewDiffStampText.text = Tr(selData.difficulty);
                previewDiffStampText.color = (sel == 1 || sel == 2) ? ColInk : Color.white;
            }
            SetTexts(previewTitleTexts, $"MISSION {sel} · {selRule.ZoneName}");
            if (previewObjText != null && selData != null) previewObjText.text = Tr(selData.objectiveText);
            if (previewLockedOverlay != null) previewLockedOverlay.SetActive(!selUnlocked);
            if (previewLockedText != null) previewLockedText.text = TrF("CLEAR MISSION {0} TO UNLOCK", Mathf.Max(1, sel - 1));

            if (selData != null)
            {
                int reward = uiManager.GetMissionReward(sel);
                if (intelObjText != null) intelObjText.text = Tr(selData.objectiveText);
                if (intelTimeText != null) intelTimeText.text = Tr(selData.conditionText);
                if (intelRewardText != null) intelRewardText.text = selCleared ? TrF("+{0} (REPLAY)", reward) : $"+{reward}";
            }
            if (intelLockedDim != null) intelLockedDim.SetActive(!selUnlocked);

            if (starsHeaderCountText != null) starsHeaderCountText.text = $"{selStars} / 3";
            string[] rules =
            {
                Tr("Clear the mission"),
                Tr("Clear with HP above 50%"),
                Tr(selRule.IsSurvivalTimeMode ? "Survive until timer ends" : "Clear with 30+ sec left")
            };
            for (int i = 0; i < 3; i++)
            {
                bool earned = i < selStars;
                if (starRuleStarImages != null && i < starRuleStarImages.Length && starRuleStarImages[i] != null)
                    starRuleStarImages[i].sprite = earned ? starFilledSprite : starEmptySprite;
                if (starRuleTexts != null && i < starRuleTexts.Length && starRuleTexts[i] != null)
                {
                    starRuleTexts[i].text = rules[i];
                    starRuleTexts[i].color = earned ? Color.white : new Color(0.71f, 0.69f, 0.65f, 1f);
                }
                if (starRuleChecks != null && i < starRuleChecks.Length && starRuleChecks[i] != null)
                    starRuleChecks[i].SetActive(earned);
            }
            if (starsLockedDim != null) starsLockedDim.SetActive(!selUnlocked);

            float bestSec = uiManager.GetMissionBestTime(sel);
            int clears = uiManager.GetMissionClears(sel);
            if (bestTimeText != null)
            {
                int s = Mathf.RoundToInt(bestSec);
                bestTimeText.text = bestSec > 0.01f ? $"{s / 60}:{s % 60:00}" : "--";
                bestTimeText.color = bestSec > 0.01f ? new Color(0.435f, 0.776f, 1f, 1f) : new Color(0.557f, 0.557f, 0.580f, 1f);
            }
            if (clearsText != null)
            {
                clearsText.text = clears.ToString();
                clearsText.color = clears > 0 ? ColGreen : new Color(0.557f, 0.557f, 0.580f, 1f);
            }

            if (deployButton != null) deployButton.interactable = selUnlocked;
            if (deployButtonImage != null)
            {
                Sprite btnSp = selUnlocked ? btnGreenNormalSprite : btnDarkDisabledSprite;
                if (btnSp != null) deployButtonImage.sprite = btnSp;
            }
            SetTexts(deployLabelTexts, !selUnlocked ? Tr("LOCKED") : (selCleared ? Tr("REPLAY") : Tr("DEPLOY")));
            if (deployPlayIcon != null) deployPlayIcon.SetActive(selUnlocked);
            if (deployLockIcon != null) deployLockIcon.SetActive(!selUnlocked);
        }

        // ==================== POPUP 2: DAILY REWARD ====================

        public void OpenDailyPopup()
        {
            uiManager?.PlayClickSFX();
            SetPopupInternal(MenuV13Popup.Daily);
            RefreshDailyPopup();
        }

        public void ClaimDailyFromV13()
        {
            if (uiManager == null) return;
            uiManager.ClaimDailyReward();
            RefreshDailyPopup();
            RefreshLobby();
        }

        private void RefreshDailyPopup()
        {
            if (uiManager == null) return;
            int curDay = uiManager.CurrentDailyDay;
            bool canClaim = uiManager.CanClaimDaily;
            int claimedCount = Mathf.Clamp(curDay - 1, 0, 7);

            if (dailyStreakCountText != null) dailyStreakCountText.text = TrF("{0} / 7 claimed", claimedCount);
            if (dailyStreakSegs != null)
            {
                for (int i = 0; i < dailyStreakSegs.Length; i++)
                    if (dailyStreakSegs[i] != null) dailyStreakSegs[i].color = i < claimedCount ? ColHazard : ColSegOff;
            }

            bool canClickMain = canClaim || (uiManager.DailyTestMode && curDay > 7);
            if (dailyMainClaimBtn != null) dailyMainClaimBtn.interactable = canClickMain;
            if (dailyMainClaimBtnImage != null)
            {
                Sprite sp = canClickMain ? btnGreenNormalSprite : btnDarkDisabledSprite;
                if (sp != null) dailyMainClaimBtnImage.sprite = sp;
            }
            string mainLbl = curDay > 7 ? Tr("ALL 7 DAYS CLAIMED!")
                : (!canClaim ? Tr("COME BACK TOMORROW")
                : (curDay == 7 ? Tr("OPEN MYSTERY CHEST") : TrF("CLAIM DAY {0}", curDay)));
            SetTexts(dailyMainClaimTexts, mainLbl);

            if (dailyCardsV13 != null)
            {
                foreach (var c in dailyCardsV13)
                {
                    if (c == null) continue;
                    int d = c.dayNumber;
                    bool claimed = d < curDay;
                    bool today = canClaim && d == curDay;
                    bool tomorrow = !claimed && !today && (d == curDay + (canClaim ? 1 : 0));
                    bool locked = !claimed && !today && !tomorrow;
                    bool bonus = d == 7;

                    if (c.borderImage != null)
                        c.borderImage.color = (today || (bonus && !claimed)) ? ColGold : (claimed ? new Color(0.247f, 0.478f, 0.078f, 1f) : ColInk);
                    if (c.tintImage != null)
                    {
                        Color t = (bonus || today) ? ColGold : (claimed ? ColToxic : new Color(0.23f, 0.23f, 0.25f, 1f));
                        t.a = (bonus || today) ? 0.22f : 0.14f;
                        c.tintImage.color = t;
                    }
                    if (c.dimOverlay != null) c.dimOverlay.SetActive(locked);
                    if (c.dayTitleText != null)
                    {
                        c.dayTitleText.text = TrF("DAY {0}", d);
                        c.dayTitleText.color = claimed ? ColGreen : ((today || bonus) ? ColGold : (locked ? new Color(0.48f, 0.48f, 0.50f, 1f) : Color.white));
                    }
                    if (c.lockIcon != null) c.lockIcon.SetActive(locked);
                    if (c.todayTag != null) c.todayTag.SetActive(today);
                    if (c.bonusTag != null) c.bonusTag.SetActive(bonus);
                    if (c.artImage != null) c.artImage.color = new Color(1f, 1f, 1f, locked ? 0.45f : (claimed ? 0.72f : 1f));
                    if (c.amountText != null) c.amountText.color = claimed ? ColGreen : (locked ? new Color(0.71f, 0.71f, 0.73f, 1f) : ColGold);
                    if (c.subText != null) c.subText.color = locked ? (bonus ? new Color(1f, 0.90f, 0.62f, 1f) : new Color(0.48f, 0.48f, 0.50f, 1f)) : ColSoftText;
                    if (c.claimedPill != null) c.claimedPill.SetActive(claimed);
                    if (c.tomorrowPill != null) c.tomorrowPill.SetActive(tomorrow);
                    if (c.claimButtonObj != null) c.claimButtonObj.SetActive(today);
                }
            }

            RefreshDailyCountdown();
        }

        private void RefreshDailyCountdown()
        {
            if (dailyCountdownText == null || uiManager == null) return;
            if (uiManager.CanClaimDaily || uiManager.DailyTestMode)
            {
                dailyCountdownText.text = TrF("Day {0} ready to claim!", Mathf.Clamp(uiManager.CurrentDailyDay, 1, 7));
                return;
            }
            TimeSpan left = DateTime.Today.AddDays(1) - DateTime.Now;
            dailyCountdownText.text = TrF("Next reward in {0}", $"{(int)left.TotalHours:00}h {left.Minutes:00}m");
        }
    }
}
