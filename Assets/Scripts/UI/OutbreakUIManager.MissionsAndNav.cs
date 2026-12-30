using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Outbreak.Core;
using Outbreak.Systems;
using static Outbreak.UI.OutbreakLocalization;

namespace Outbreak.UI
{
    /// <summary>
    /// Bagian <see cref="OutbreakUIManager"/> yang menangani:
    /// navigasi antar layar penuh, pemilihan misi 1..5, tampilan carousel Main Menu,
    /// alur tutorial pemula, serta hasil menang/kalah misi.
    /// </summary>
    public partial class OutbreakUIManager
    {
        private static readonly float[] CarouselSlotX = { 236f, 566f, 960f, 1354f, 1684f };
        private const float CarouselCenterY = 516f;
        private const float CarouselSideY = 515f;
        private const float CarouselCenterScale = 1.12f;
        private const float CarouselSideScale = 0.85f;

        // ==================== SELEKSI MISI & PROGRESI ====================

        public bool IsMissionUnlocked(int missionNumber) => _progression.IsMissionUnlocked(missionNumber);

        /// <summary>Memperbarui tampilan gembok, centang, dan bintang pada 5 pin peta misi.</summary>
        public void RefreshMissionLockVisuals()
        {
            if (missionPins == null) return;
            foreach (var pin in missionPins)
            {
                if (pin == null) continue;
                bool unlocked = IsMissionUnlocked(pin.missionNumber);
                bool cleared = _progression.IsMissionCleared(pin.missionNumber);

                if (pin.lockOverlay != null) pin.lockOverlay.SetActive(!unlocked);
                if (pin.hexImage != null)
                {
                    Sprite hex = unlocked ? pin.hexSprite : pin.hexLockedSprite;
                    if (hex != null) pin.hexImage.sprite = hex;
                }
                if (pin.weaponImage != null) pin.weaponImage.gameObject.SetActive(unlocked);
                if (pin.nameText != null) pin.nameText.color = unlocked ? Color.white : new Color(0.71f, 0.71f, 0.73f, 1f);
                if (pin.difficultyText != null) pin.difficultyText.color = unlocked ? pin.difficultyColor : new Color(0.6f, 0.6f, 0.63f, 1f);
                if (pin.clearedCheck != null) pin.clearedCheck.SetActive(cleared);
                if (pin.starsGroup != null) pin.starsGroup.SetActive(cleared);

                if (cleared && pin.starsImage != null && pinStarSprites != null && pinStarSprites.Length > 0)
                {
                    int stars = _progression.GetMissionStars(pin.missionNumber);
                    pin.starsImage.sprite = pinStarSprites[Mathf.Clamp(stars - 1, 0, pinStarSprites.Length - 1)];
                }
            }
        }

        /// <summary>Memilih misi 1..5 dan menyinkronkan info misi ke Main Menu, Gameplay HUD, dan Modal.</summary>
        public void SelectMission(int missionNumber)
        {
            _progression.SelectMission(missionNumber);
            if (missionPins == null || missionPins.Length == 0) return;

            RefreshMissionLockVisuals();
            int selNum = _progression.SelectedMission;
            bool selectedUnlocked = IsMissionUnlocked(selNum);
            MissionPinUI selectedData = null;

            foreach (var pin in missionPins)
            {
                if (pin == null) continue;
                bool isSel = pin.missionNumber == selNum;
                if (pin.playGlow != null) pin.playGlow.SetActive(isSel);
                if (isSel) selectedData = pin;
            }
            if (selectedData == null) return;

            SetTextArray(missionTitleTexts, TrF("MISSION {0}", selectedData.missionNumber));
            if (missionDifficultyBadge != null) missionDifficultyBadge.SetText(Tr(selectedData.difficulty));
            if (missionDifficultyBadgeImage != null && selectedData.badgeSprite != null)
                missionDifficultyBadgeImage.sprite = selectedData.badgeSprite;

            int reward = MissionReward(selectedData);
            SetTextArray(missionObjectiveTexts, Tr(selectedData.objectiveText));
            SetTextArray(missionTimeTexts, Tr(selectedData.conditionText));
            SetTextArray(missionRewardTexts, _progression.IsMissionCleared(selectedData.missionNumber) ? TrF("+{0} (REPLAY)", reward) : $"+{reward}");

            if (missionCardPlayButton != null) missionCardPlayButton.SetText(selectedUnlocked ? Tr("PLAY") : string.Empty);
            if (missionCardPlayBtnComponent != null) missionCardPlayBtnComponent.interactable = selectedUnlocked;
            if (missionLockedDim != null) missionLockedDim.SetActive(!selectedUnlocked);
            if (missionLockedHint != null) missionLockedHint.SetActive(!selectedUnlocked);
            if (missionLockedHintText != null) missionLockedHintText.text = TrF("CLEAR MISSION {0}", selectedData.missionNumber - 1);

            SetTextArray(hudObjectiveTitleTexts, Tr(selectedData.objectiveText));
            SetTextArray(hudObjectiveCountTexts, Tr(selectedData.hudProgressText));
            SetTextArray(hudTimerTexts, selectedData.timeSeconds.ToString());
            SetTextArray(winRewardTexts, $"+{reward}");
            SetTextArray(loseObjectiveCountTexts, Tr(selectedData.loseProgressText));

            RefreshMainMenuV9();
        }

        public void SelectMission1() { PlayClickSFX(); SelectMission(1); }
        public void SelectMission2() { PlayClickSFX(); SelectMission(2); }
        public void SelectMission3() { PlayClickSFX(); SelectMission(3); }
        public void SelectMission4() { PlayClickSFX(); SelectMission(4); }
        public void SelectMission5() { PlayClickSFX(); SelectMission(5); }

        public void OpenMainMenuMap() { PlayClickSFX(); SetMainMenuMapOpen(true); RefreshMissionLockVisuals(); }
        public void CloseMainMenuMap() { PlayClickSFX(); SetMainMenuMapOpen(false); RefreshMainMenuV9(); }

        public void PrevMissionCarousel()
        {
            if (_progression.SelectedMission <= 1) return;
            PlayClickSFX();
            SelectMission(_progression.SelectedMission - 1);
        }

        public void NextMissionCarousel()
        {
            if (_progression.SelectedMission >= MissionProgressionManager.TotalMissions) return;
            PlayClickSFX();
            SelectMission(_progression.SelectedMission + 1);
        }

        private void SetMainMenuMapOpen(bool open)
        {
            _mainMenuMapOpen = open;
            if (mainMenuV9 == null) return;
            if (mainMenuV9.carouselView != null) mainMenuV9.carouselView.SetActive(!open);
            if (mainMenuV9.mapView != null) mainMenuV9.mapView.SetActive(open);
        }

        public void RefreshMainMenuV9()
        {
            if (mainMenuV9 == null) return;

            int selMission = _progression.SelectedMission;
            int clearedCount = _progression.TotalMissionsCleared;
            int totalStars = _progression.TotalStarsEarned;
            bool allCleared = clearedCount >= MissionProgressionManager.TotalMissions;

            SetTextArray(mainMenuV9.headerTitleTexts, Tr(allCleared ? "ALL CLEAR" : "SELECT MISSION"));
            if (mainMenuV9.headerProgressText != null)
            {
                mainMenuV9.headerProgressText.text = TrF("{0} OF 5 CLEARED", clearedCount);
                mainMenuV9.headerProgressText.color = allCleared
                    ? new Color(0.486f, 0.831f, 0f, 1f)
                    : new Color(0.604f, 0.604f, 0.627f, 1f);
            }

            if (mainMenuV9.cards != null)
            {
                Color mutedText = new Color(0.467f, 0.467f, 0.490f, 1f);
                Color lockedZone = new Color(0.604f, 0.604f, 0.627f, 1f);
                Color unlockedZone = new Color(0.949f, 0.933f, 0.902f, 1f);
                Color darkInk = new Color(0.043f, 0.043f, 0.043f, 1f);

                foreach (var card in mainMenuV9.cards)
                {
                    if (card == null || card.root == null) continue;
                    int n = card.missionNumber;
                    int offset = n - selMission;
                    bool visible = Mathf.Abs(offset) <= 2;
                    card.root.gameObject.SetActive(visible);
                    if (!visible) continue;

                    bool isSel = offset == 0;
                    float cx = CarouselSlotX[offset + 2];
                    float cy = isSel ? CarouselCenterY : CarouselSideY;
                    float sc = isSel ? CarouselCenterScale : CarouselSideScale;
                    card.root.anchoredPosition = new Vector2(cx, -cy);
                    card.root.localScale = new Vector3(sc, sc, 1f);
                    if (isSel) card.root.SetAsLastSibling();

                    bool unlocked = IsMissionUnlocked(n);
                    bool cleared = _progression.IsMissionCleared(n);
                    MissionPinUI data = GetMissionData(n);
                    MissionRuleConfig rule = MissionRuleConfig.ForMission(n);

                    if (card.selectedFrame != null) card.selectedFrame.SetActive(isSel);
                    if (card.mapImage != null) card.mapImage.color = new Color(1f, 1f, 1f, unlocked ? 1f : 0.35f);
                    if (card.badgeImage != null) card.badgeImage.color = unlocked ? Color.white : new Color(0.42f, 0.42f, 0.45f, 1f);
                    if (card.diffTagImage != null)
                    {
                        Sprite tagSp = unlocked ? card.diffSprite : card.diffLockedSprite;
                        if (tagSp != null) card.diffTagImage.sprite = tagSp;
                    }
                    if (card.diffText != null)
                    {
                        if (data != null) card.diffText.text = Tr(data.difficulty);
                        card.diffText.color = !unlocked ? lockedZone : ((n == 1 || n == 2) ? darkInk : Color.white);
                    }
                    if (card.zoneText != null)
                    {
                        card.zoneText.text = Tr(rule.ZoneName);
                        card.zoneText.color = unlocked ? unlockedZone : lockedZone;
                    }
                    if (card.titleTexts != null)
                    {
                        string title = TrF("MISSION {0}", n);
                        foreach (var t in card.titleTexts)
                        {
                            if (t == null) continue;
                            t.text = title;
                            if (!t.name.EndsWith("_Shadow")) t.color = unlocked ? Color.white : mutedText;
                        }
                    }

                    if (card.lockedGroup != null) card.lockedGroup.SetActive(!unlocked);
                    if (card.lockedReqText != null) card.lockedReqText.text = TrF("CLEAR MISSION {0} FIRST", Mathf.Max(1, n - 1));
                    if (card.unlockedGroup != null) card.unlockedGroup.SetActive(unlocked);

                    if (unlocked && data != null)
                    {
                        int reward = MissionReward(data);
                        if (card.objLabelText != null) card.objLabelText.text = Tr("OBJECTIVE");
                        if (card.objValueText != null) card.objValueText.text = Tr(data.objectiveText);
                        if (card.rewardValueText != null) card.rewardValueText.text = $"+{reward}";
                        if (card.timeLimitText != null)
                        {
                            card.timeLimitText.gameObject.SetActive(!cleared);
                            card.timeLimitText.text = TrF("TIME LIMIT  {0} SEC", data.timeSeconds);
                        }
                    }

                    if (card.clearedStamp != null) card.clearedStamp.SetActive(cleared);
                    if (card.starsGroup != null) card.starsGroup.SetActive(cleared);
                    if (cleared && card.starImages != null)
                    {
                        int earned = _progression.GetMissionStars(n);
                        for (int s = 0; s < card.starImages.Length; s++)
                        {
                            if (card.starImages[s] == null) continue;
                            Sprite stSp = s < earned ? mainMenuV9.starFilledSprite : mainMenuV9.starEmptySprite;
                            if (stSp != null) card.starImages[s].sprite = stSp;
                        }
                    }

                    if (card.nextTag != null) card.nextTag.SetActive(isSel && unlocked && !cleared);
                    if (card.replayTag != null) card.replayTag.SetActive(isSel && cleared);
                }
            }

            if (mainMenuV9.allClearedCard != null)
            {
                bool showAllClear = allCleared && selMission >= 4;
                mainMenuV9.allClearedCard.gameObject.SetActive(showAllClear);
                if (showAllClear)
                {
                    int slotIdx = Mathf.Clamp(5 - selMission + 3, 0, CarouselSlotX.Length - 1);
                    mainMenuV9.allClearedCard.anchoredPosition = new Vector2(CarouselSlotX[slotIdx], -CarouselSideY);
                    if (mainMenuV9.allClearedStarsText != null) mainMenuV9.allClearedStarsText.text = $"{totalStars} / 15";
                }
            }

            bool canPrev = selMission > 1;
            bool canNext = selMission < MissionProgressionManager.TotalMissions;
            if (mainMenuV9.prevButton != null) mainMenuV9.prevButton.interactable = canPrev;
            if (mainMenuV9.nextButton != null) mainMenuV9.nextButton.interactable = canNext;
            if (mainMenuV9.prevButtonImage != null)
            {
                if (mainMenuV9.arrowLeftSprite != null) mainMenuV9.prevButtonImage.sprite = mainMenuV9.arrowLeftSprite;
                mainMenuV9.prevButtonImage.color = canPrev ? Color.white : new Color(0.48f, 0.48f, 0.52f, 1f);
            }
            if (mainMenuV9.nextButtonImage != null)
            {
                if (mainMenuV9.arrowRightSprite != null) mainMenuV9.nextButtonImage.sprite = mainMenuV9.arrowRightSprite;
                mainMenuV9.nextButtonImage.color = canNext ? Color.white : new Color(0.48f, 0.48f, 0.52f, 1f);
            }

            MissionPinUI selData = GetMissionData(selMission);
            bool selUnlocked = IsMissionUnlocked(selMission);
            bool selCleared = _progression.IsMissionCleared(selMission);
            if (mainMenuV9.playTabMissionText != null) mainMenuV9.playTabMissionText.text = TrF("MISSION {0}", selMission);
            if (mainMenuV9.playTabDiffBg != null)
            {
                mainMenuV9.playTabDiffBg.color = selUnlocked
                    ? MissionRuleConfig.ForMission(selMission).AccentColor
                    : new Color(0.227f, 0.227f, 0.251f, 1f);
            }
            if (mainMenuV9.playTabDiffText != null && selData != null)
            {
                mainMenuV9.playTabDiffText.text = Tr(selData.difficulty);
                mainMenuV9.playTabDiffText.color = !selUnlocked
                    ? new Color(0.604f, 0.604f, 0.627f, 1f)
                    : ((selMission == 1 || selMission == 2) ? new Color(0.043f, 0.043f, 0.043f, 1f) : Color.white);
            }
            if (mainMenuV9.playTabStatusText != null && selData != null)
            {
                mainMenuV9.playTabStatusText.text = !selUnlocked
                    ? Tr("LOCKED")
                    : (selCleared ? Tr("REPLAY") : Tr(selData.objectiveText));
            }
            if (mainMenuV9.playButton != null) mainMenuV9.playButton.interactable = selUnlocked;
            SetTextArray(mainMenuV9.playButtonTexts, Tr(selUnlocked ? "PLAY" : "LOCKED"));
            if (mainMenuV9.playIconObj != null) mainMenuV9.playIconObj.SetActive(selUnlocked);
            if (mainMenuV9.playChevronObj != null) mainMenuV9.playChevronObj.SetActive(selUnlocked);

            RefreshMainMenuV9Loadout();
        }

        private void RefreshMainMenuV9Loadout()
        {
            if (mainMenuV9 == null) return;

            HeroProfile hero = HeroCatalog.Get(_inventory.SelectedHeroIndex);
            SetTextArray(mainMenuV9.barHeroNameTexts, hero.Name);
            SetMiniStatBar(mainMenuV9.barHeroHpSegs, mainMenuV9.barHeroHpVal, hero.MaxHp, HeroCatalog.StatMaxValues[0], new Color(0.898f, 0.224f, 0.208f, 1f));
            SetMiniStatBar(mainMenuV9.barHeroAtkSegs, mainMenuV9.barHeroAtkVal, hero.AttackPower, HeroCatalog.StatMaxValues[1], new Color(1f, 0.561f, 0f, 1f));
            SetMiniStatBar(mainMenuV9.barHeroSpdSegs, mainMenuV9.barHeroSpdVal, hero.MoveSpeed, HeroCatalog.StatMaxValues[2], new Color(0.949f, 0.761f, 0f, 1f));

            WeaponInfo gun = WeaponCatalog.Get(ActiveGunIndex);
            FitArt(mainMenuV9.barGunArt, EquippedGunSprite, 174f, 108f);
            SetTextArray(mainMenuV9.barGunNameTexts, gun.Name);
            if (mainMenuV9.barGunDmgVal != null) mainMenuV9.barGunDmgVal.text = gun.DamageLabel;
            if (mainMenuV9.barGunAmmoVal != null) mainMenuV9.barGunAmmoVal.text = gun.MagSize.ToString();
            if (mainMenuV9.barDailyAlertBadge != null) mainMenuV9.barDailyAlertBadge.SetActive(_dailyReward.CanClaimNow(dailyTestMode));
        }

        private void SetMiniStatBar(Image[] segs, TextMeshProUGUI valTxt, int val, int max, Color fillCol)
        {
            if (valTxt != null) valTxt.text = val.ToString();
            if (segs == null || segs.Length == 0) return;
            int lit = Mathf.Clamp(Mathf.RoundToInt((val / (float)Mathf.Max(1, max)) * segs.Length), 0, segs.Length);
            for (int i = 0; i < segs.Length; i++)
            {
                if (segs[i] == null) continue;
                bool on = i < lit;
                Sprite sp = on ? mainMenuV9.statSegOnSprite : mainMenuV9.statSegOffSprite;
                if (sp != null) segs[i].sprite = sp;
                segs[i].color = on ? fillCol : Color.white;
            }
        }

        private int MissionReward(MissionPinUI mission)
        {
            return _progression.CalculateReward(mission.missionNumber, mission.rewardCash, replayRewardRate);
        }

        private MissionPinUI GetMissionData(int num)
        {
            if (missionPins == null) return null;
            foreach (var p in missionPins)
                if (p != null && p.missionNumber == num) return p;
            return null;
        }

        // ==================== LIVE HUD & HASIL MISI ====================

        public void UpdateLiveHUD(string progressStr, int timeRemaining)
        {
            SetTextArray(hudObjectiveCountTexts, progressStr);
            int sec = Mathf.Max(0, timeRemaining);
            SetTextArray(hudTimerTexts, $"{sec / 60:00}:{sec % 60:00}");
        }

        public void UpdateLiveHUDTraining(string stepStr)
        {
            SetTextArray(hudObjectiveTitleTexts, Tr("COMBAT TRAINING"));
            SetTextArray(hudObjectiveCountTexts, stepStr);
            SetTextArray(hudTimerTexts, "--:--");
        }

        /// <summary>Dipanggil saat misi menang: menghitung bintang, membayar hadiah, membuka misi berikutnya.</summary>
        public void CompleteCurrentMission(float secondsUsed, float secondsLeft, int hpLeft, string killsText, bool survivalMission)
        {
            int heroMaxHp = HeroCatalog.Get(_inventory.SelectedHeroIndex).GetUpgradedMaxHp(_inventory.SelectedHeroLevel);
            int stars = _progression.CalculateEarnedStars(hpLeft, heroMaxHp, secondsLeft, survivalMission);

            MissionPinUI selectedData = GetMissionData(_progression.SelectedMission);
            bool unlockedNext = false;
            if (selectedData != null)
            {
                int reward = MissionReward(selectedData);
                unlockedNext = _progression.RecordMissionVictory(selectedData.missionNumber, stars, secondsUsed);
                maxUnlockedMission = _progression.MaxUnlockedMission;
                AddCash(reward);
                SetTextArray(winRewardTexts, $"+{reward}");
            }

            if (winStarsImage != null && winStarSprites != null && winStarSprites.Length >= stars)
                winStarsImage.sprite = winStarSprites[stars - 1];

            int seconds = Mathf.Max(0, Mathf.RoundToInt(secondsUsed));
            SetTextArray(winTimeTexts, $"{seconds / 60}:{seconds % 60:00}");
            SetTextArray(winHpTexts, hpLeft.ToString());
            SetTextArray(winKillsTexts, killsText);

            if (winUnlockBanner != null) winUnlockBanner.SetActive(unlockedNext);
            if (winUnlockText != null) winUnlockText.text = TrF("MISSION {0} UNLOCKED!", _progression.MaxUnlockedMission);

            RefreshMissionLockVisuals();
            RefreshMainMenuV9();
            if (menuV13 != null) menuV13.RefreshAll();
            OpenWinModal();
        }

        /// <summary>Dipanggil saat misi kalah (HP habis atau waktu habis).</summary>
        public void FailCurrentMission(int kills, int wave, bool timeUp, float progress)
        {
            int sel = _progression.SelectedMission;
            MissionPinUI selectedData = GetMissionData(sel);
            if (selectedData != null)
            {
                string failStr = (sel == 2 || sel == 4)
                    ? $"WAVE {wave}"
                    : (sel == 5 ? Tr("BOSS ALIVE") : $"{kills}/{(sel == 1 ? 20 : 65)}");
                SetTextArray(loseObjectiveCountTexts, failStr);
            }

            SetTextArray(loseReasonTexts, Tr(timeUp ? "TIME'S UP!" : "YOU DIED!"));
            if (loseReasonIcon != null)
            {
                Sprite icon = timeUp ? loseReasonTimeSprite : loseReasonDeadSprite;
                if (icon != null) loseReasonIcon.sprite = icon;
            }
            SetStatFill(loseProgressFill, progress, 1f);
            if (loseTipText != null)
                loseTipText.text = Tr(timeUp ? "Keep moving and focus on the objective." : "Upgrade your Hero in HEROES or buy a REVIVE!");
            OpenLoseModal();
        }

        // ==================== TUTORIAL ONBOARDING ====================

        public void OpenTutorialWelcome()
        {
            if (tutorialOverlay == null) return;
            _onboardingOffered = true;
            if (menuV13 != null && menuV13.ActivePopup != MenuV13Popup.None) menuV13.CloseActivePopup();
            ShowModal(ModalType.Tutorial);
            tutorialOverlay.ShowWelcome();
        }

        public void StartFullTutorial()
        {
            PlayClickSFX();
            _onboardingOffered = true;
            CloseModal();
            if (menuV13 != null && menuV13.ActivePopup != MenuV13Popup.None) menuV13.CloseActivePopup();
            ShowScreen(ScreenType.GameplayHUD);
            GameplayController()?.StartTutorialTraining();
            if (tutorialOverlay != null) tutorialOverlay.ShowTrainingHud();
        }

        public void ReplayTutorial()
        {
            PlayClickSFX();
            if (menuV13 != null && menuV13.ActivePopup != MenuV13Popup.None) menuV13.CloseActivePopup();
            ShowScreen(ScreenType.MainMenu);
            OpenTutorialWelcome();
        }

        public void UpdateTutorialTrainingProgress(int step, float progress, string counter, bool doneE, bool doneQ)
        {
            if (tutorialOverlay != null)
                tutorialOverlay.UpdateTrainingProgress(step, progress, counter, doneE, doneQ);
        }

        public void FinishCombatTrainingAndStartLobbyTour()
        {
            var ctrl = GameplayController();
            if (ctrl != null && ctrl.IsTrainingMode) ctrl.StopTutorialTraining();
            SelectMission(_progression.SelectedMission);
            ShowScreen(ScreenType.MainMenu);
            if (tutorialOverlay != null)
            {
                ShowModal(ModalType.Tutorial);
                tutorialOverlay.BeginLobbyTour();
            }
        }

        public void SkipTutorial()
        {
            PlayClickSFX();
            _onboardingOffered = true;
            var ctrl = GameplayController();
            bool wasTraining = ctrl != null && ctrl.IsTrainingMode;
            if (wasTraining) ctrl.StopTutorialTraining();
            if (tutorialOverlay != null) tutorialOverlay.HideAll();
            CloseModal();
            if (wasTraining || _activeScreen != ScreenType.MainMenu)
            {
                SelectMission(_progression.SelectedMission);
                ShowScreen(ScreenType.MainMenu);
            }
        }

        public void CompleteTutorialOnboarding()
        {
            PlayClickSFX();
            _onboardingOffered = true;
            if (tutorialOverlay != null) tutorialOverlay.HideAll();
            CloseModal();
            ShowToast(ToastKind.Success, Tr("TUTORIAL COMPLETE!"), Tr("Pick a mission and click PLAY to begin."), MenuToastY);
        }

        // ==================== NAVIGASI LAYAR PENUH ====================

        /// <summary>Berpindah ke satu layar penuh dan menyinkronkan tampilan layar tujuan.</summary>
        public void ShowScreen(ScreenType screenType)
        {
            // Senjata kini menyatu dengan Hero — layar Guns lama otomatis diarahkan ke layar terpadu HEROES!
            if (screenType == ScreenType.Guns) screenType = ScreenType.Heroes;
            _activeScreen = screenType;
            HideToast();

            SetScreenActive(splashScreen, screenType == ScreenType.Splash);
            SetScreenActive(loadingScreen, screenType == ScreenType.Loading);
            SetScreenActive(mainMenuScreen, screenType == ScreenType.MainMenu);
            SetScreenActive(heroesScreen, screenType == ScreenType.Heroes);
            SetScreenActive(gunsScreen, screenType == ScreenType.Guns);
            SetScreenActive(howToPlayScreen, screenType == ScreenType.HowToPlay);
            SetScreenActive(aboutScreen, screenType == ScreenType.About);
            SetScreenActive(settingsScreen, screenType == ScreenType.Settings);
            SetScreenActive(topUpScreen, screenType == ScreenType.TopUp);
            SetScreenActive(shopScreen, screenType == ScreenType.Shop);
            SetScreenActive(dailyRewardScreen, screenType == ScreenType.DailyReward);
            SetScreenActive(gameplayHUD, screenType == ScreenType.GameplayHUD);
            SetScreenActive(missionLoadingScreen, screenType == ScreenType.MissionLoading);

            if (screenType == ScreenType.Shop) RefreshShopUI();
            else if (screenType == ScreenType.DailyReward) RefreshDailyUI();
            else if (screenType == ScreenType.Guns) { _previewGunIndex = ActiveGunIndex; RefreshGunsUI(); }
            else if (screenType == ScreenType.Heroes) { _previewHeroIndex = _inventory.SelectedHeroIndex; RefreshHeroesUI(); ScrollHeroSlotIntoView(_previewHeroIndex); }
            else if (screenType == ScreenType.MainMenu)
            {
                if (menuV13 != null) menuV13.OnEnterMainMenu();
                else { SetMainMenuMapOpen(false); RefreshMainMenuV9(); }

                RefreshDailyUI();
                if (Application.isPlaying && !_onboardingOffered && tutorialOverlay != null)
                {
                    OpenTutorialWelcome();
                }
                else if (!_dailyToastShown && _dailyReward.CanClaimNow(dailyTestMode))
                {
                    _dailyToastShown = true;
                    ShowToast(ToastKind.Info, Tr("DAILY REWARD READY"), Tr("Claim it from the main menu."), MenuToastY);
                }
            }

            if (screenType != ScreenType.GameplayHUD && _activeModal != ModalType.Tutorial) CloseModal();
            if (screenType != ScreenType.GameplayHUD && tutorialOverlay != null && tutorialOverlay.Mode == TutorialMode.CombatTraining)
                tutorialOverlay.HideAll();
        }

        private static void SetScreenActive(GameObject screenObj, bool active)
        {
            if (screenObj != null) screenObj.SetActive(active);
        }

        public void NavToSplash() => ShowScreen(ScreenType.Splash);
        public void NavToLoading() => ShowScreen(ScreenType.Loading);
        public void NavToMainMenu() { PlayClickSFX(); SelectMission(_progression.SelectedMission); ShowScreen(ScreenType.MainMenu); }
        public void NavToHeroes() { PlayClickSFX(); ShowScreen(ScreenType.Heroes); }
        public void NavToGuns() { NavToHeroes(); }
        public void NavToSettings() { PlayClickSFX(); ShowScreen(ScreenType.Settings); }
        public void NavToTopUp() { PlayClickSFX(); ShowScreen(ScreenType.TopUp); }
        public void NavToShop() { PlayClickSFX(); ShowScreen(ScreenType.Shop); }

        public void NavToHowToPlay()
        {
            if (menuV13 != null)
            {
                if (_activeScreen != ScreenType.MainMenu) ShowScreen(ScreenType.MainMenu);
                menuV13.OpenGuideHowToPlay();
                return;
            }
            PlayClickSFX();
            ShowScreen(ScreenType.HowToPlay);
        }

        public void NavToAbout()
        {
            if (menuV13 != null)
            {
                if (_activeScreen != ScreenType.MainMenu) ShowScreen(ScreenType.MainMenu);
                menuV13.OpenProfileAbout();
                return;
            }
            PlayClickSFX();
            ShowScreen(ScreenType.About);
        }

        public void NavToDailyReward()
        {
            if (menuV13 != null)
            {
                if (_activeScreen != ScreenType.MainMenu) ShowScreen(ScreenType.MainMenu);
                menuV13.OpenDailyPopup();
                return;
            }
            PlayClickSFX();
            ShowScreen(ScreenType.DailyReward);
        }

        public void NavToGameplay()
        {
            if (!IsMissionUnlocked(_progression.SelectedMission)) return;
            PlayClickSFX();
            ShowScreen(ScreenType.MissionLoading);
        }

        /// <summary>Dipanggil setelah bar Mission Loading penuh untuk memulai pertempuran.</summary>
        public void BeginSelectedMission()
        {
            _onboardingOffered = true;
            ShowScreen(ScreenType.GameplayHUD);
            GameplayController()?.StartMission();
        }
    }
}
