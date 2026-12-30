using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Outbreak.UI
{
    /// <summary>
    /// Bagian <see cref="OutbreakUIManager"/> khusus berisi method helper penyambungan (wiring)
    /// referensi scene Unity yang dipanggil oleh Editor Script saat membangun/memperbarui scene.
    /// </summary>
    public partial class OutbreakUIManager
    {
        public void AssignScreens(
            GameObject splash, GameObject loading, GameObject menu, GameObject heroes, GameObject guns,
            GameObject howToPlay, GameObject about, GameObject settings, GameObject topUp,
            GameObject shop, GameObject daily,
            GameObject hud, GameObject missionLoading, GameObject overlay, GameObject pause, GameObject win, GameObject lose,
            TextMeshProUGUI[] cashDisplays)
        {
            missionLoadingScreen = missionLoading;
            splashScreen = splash;
            loadingScreen = loading;
            mainMenuScreen = menu;
            heroesScreen = heroes;
            gunsScreen = guns;
            howToPlayScreen = howToPlay;
            aboutScreen = about;
            settingsScreen = settings;
            topUpScreen = topUp;
            shopScreen = shop;
            dailyRewardScreen = daily;
            gameplayHUD = hud;
            modalOverlay = overlay;
            pauseModal = pause;
            winModal = win;
            loseModal = lose;
            moneyTexts = cashDisplays;
        }

        public void AssignShopAndDailySystems(
            ShopCardUI[] sCards, TextMeshProUGUI[] sTitleTxts, Image sArtImg,
            TextMeshProUGUI sDesc1, TextMeshProUGUI sDesc2, TextMeshProUGUI[] sEffectTxts,
            TextMeshProUGUI[] sOwnedTxts, TextMeshProUGUI sQtyTxt, TextMeshProUGUI[] sBuyPriceTxts,
            Image sBuyBtnImg, Sprite sGreenSp, Sprite sDarkSp,
            DailyCardUI[] dCards, TextMeshProUGUI[] dStreakDayTxts, TextMeshProUGUI dStreakCountTxt,
            Image[] dStreakSegs, Sprite dSegOnSp, Sprite dSegOffSp,
            TextMeshProUGUI[] dCountdownTxts, OutbreakButton dClaimBtn, TextMeshProUGUI dHintTxt,
            GameObject menuDailyBadge)
        {
            shopCards = sCards;
            shopDetailTitleTexts = sTitleTxts;
            shopDetailArtImage = sArtImg;
            shopDetailDesc1Text = sDesc1;
            shopDetailDesc2Text = sDesc2;
            shopDetailEffectTexts = sEffectTxts;
            shopDetailOwnedTexts = sOwnedTxts;
            shopDetailQtyText = sQtyTxt;
            shopDetailBuyPriceTexts = sBuyPriceTxts;
            shopDetailBuyBtnImage = sBuyBtnImg;
            shopGreenBtnSprite = sGreenSp;
            shopDarkBtnSprite = sDarkSp;

            dailyCards = dCards;
            dailyStreakDayTexts = dStreakDayTxts;
            dailyStreakCountText = dStreakCountTxt;
            dailyStreakSegImages = dStreakSegs;
            dailySegOnSprite = dSegOnSp;
            dailySegOffSprite = dSegOffSp;
            dailyCountdownTexts = dCountdownTxts;
            dailyClaimButton = dClaimBtn;
            dailyBottomHintText = dHintTxt;
            mainMenuDailyAlertBadge = menuDailyBadge;
        }

        public void AssignItemScreens(
            ItemScreenUI guns, ItemScreenUI heroes, Sprite[] gunArt,
            Sprite heroArt, Sprite heroLockedArt, Sprite plateOwned, Sprite plateLocked,
            Sprite stripRed, Sprite stripDark, ButtonSkin greenSkin, ButtonSkin darkSkin)
        {
            gunsUI = guns;
            heroesUI = heroes;
            gunSprites = gunArt;
            heroSprite = heroArt;
            heroLockedSprite = heroLockedArt;
            namePlateOwnedSprite = plateOwned;
            namePlateLockedSprite = plateLocked;
            slotStripRedSprite = stripRed;
            slotStripDarkSprite = stripDark;
            actionGreenSkin = greenSkin;
            actionDarkSkin = darkSkin;
        }

        public void AssignHeroRoster(Sprite[] artPerHero, Image[] displayImages, TextMeshProUGUI[] displayNames)
        {
            heroArtSprites = artPerHero;
            heroDisplayImages = displayImages;
            heroDisplayNameTexts = displayNames;
        }

        public void AssignTopUpArt(Sprite art) => topUpArtSprite = art;

        public void AssignMainMenuExtras(GameObject lockedDim, GameObject lockedHint, TextMeshProUGUI lockedHintTxt, Sprite[] starSprites, Image gunArt)
        {
            missionLockedDim = lockedDim;
            missionLockedHint = lockedHint;
            missionLockedHintText = lockedHintTxt;
            pinStarSprites = starSprites;
            mainMenuGunArt = gunArt;
        }

        public void AssignMainMenuV9(MainMenuV9UI v9) => mainMenuV9 = v9;
        public void AssignMenuV13(OutbreakMenuV13Controller v13) => menuV13 = v13;

        public void AssignHeroCardSprites(Sprite[] cards, Sprite[] cutouts, Sprite[] slots)
        {
            heroCardSprites = cards;
            heroPreviewCutoutSprites = cutouts;
            heroSlotSprites = slots;
        }

        public void AssignHeroCardAnimators(OutbreakHeroCardAnimator previewAnim, OutbreakHeroCardAnimator[] slotAnims, OutbreakHeroCardAnimator gunAnim = null)
        {
            previewCardAnimator = previewAnim;
            slotCardAnimators = slotAnims;
            gunPreviewCardAnimator = gunAnim;
        }

        public void AssignHeroDossierUI(
            TextMeshProUGUI numTxt, TextMeshProUGUI roleTxt, TextMeshProUGUI subTxt,
            TextMeshProUGUI statsSubTxt, TextMeshProUGUI roleDescTxt,
            TextMeshProUGUI traitTitleTxt, TextMeshProUGUI traitDescTxt,
            TextMeshProUGUI recGunNameTxt, TextMeshProUGUI recGunNoteTxt, Image recGunIcon,
            TextMeshProUGUI statusHdrTxt, Image[] accents)
        {
            heroDossierNumText = numTxt;
            heroDossierRoleText = roleTxt;
            heroCardSubtitleText = subTxt;
            heroStatsHeaderSubText = statsSubTxt;
            heroRoleDescText = roleDescTxt;
            heroTraitTitleText = traitTitleTxt;
            heroTraitDescText = traitDescTxt;
            heroRecGunNameText = recGunNameTxt;
            heroRecGunNoteText = recGunNoteTxt;
            heroRecGunIcon = recGunIcon;
            heroStatusHeaderText = statusHdrTxt;
            heroThemedAccents = accents;
        }

        public void AssignHeroUpgradeUI(
            Button upgradeBtn, Image upgradeBtnImg, TextMeshProUGUI upgradeTitleTxt,
            TextMeshProUGUI upgradeCostTxt, TextMeshProUGUI levelBadgeTxt, TextMeshProUGUI[] slotLevelTxts)
        {
            heroUpgradeButton = upgradeBtn;
            heroUpgradeButtonImage = upgradeBtnImg;
            heroUpgradeTitleText = upgradeTitleTxt;
            heroUpgradeCostText = upgradeCostTxt;
            heroLevelBadgeText = levelBadgeTxt;
            heroSlotLevelTexts = slotLevelTxts;
        }

        public void AssignGunDossierUI(
            TextMeshProUGUI numTxt, TextMeshProUGUI typeTxt, TextMeshProUGUI subTxt,
            TextMeshProUGUI statsSubTxt, TextMeshProUGUI roleDescTxt,
            TextMeshProUGUI perkTitleTxt, TextMeshProUGUI perkDescTxt,
            TextMeshProUGUI bestHeroNameTxt, TextMeshProUGUI bestHeroNoteTxt, Image bestHeroIcon,
            TextMeshProUGUI statusHdrTxt, Image[] accents)
        {
            gunDossierNumText = numTxt;
            gunDossierTypeText = typeTxt;
            gunCardSubtitleText = subTxt;
            gunStatsHeaderSubText = statsSubTxt;
            gunRoleDescText = roleDescTxt;
            gunPerkTitleText = perkTitleTxt;
            gunPerkDescText = perkDescTxt;
            gunBestHeroNameText = bestHeroNameTxt;
            gunBestHeroNoteText = bestHeroNoteTxt;
            gunBestHeroIcon = bestHeroIcon;
            gunStatusHeaderText = statusHdrTxt;
            gunThemedAccents = accents;
        }

        public void AssignHudCenter(GameObject objectivePanel, GameObject timerPill)
        {
            hudObjectivePanel = objectivePanel;
            hudTimerPill = timerPill;
        }

        public void AssignResultModals(
            Image starsImg, Sprite[] starSprites, TextMeshProUGUI[] timeTxts, TextMeshProUGUI[] hpTxts,
            TextMeshProUGUI[] killsTxts, GameObject unlockBanner, TextMeshProUGUI unlockTxt,
            TextMeshProUGUI[] reasonTxts, Image reasonIcon, Sprite reasonTimeSp, Sprite reasonDeadSp,
            Image progressFill, TextMeshProUGUI tipTxt)
        {
            winStarsImage = starsImg;
            winStarSprites = starSprites;
            winTimeTexts = timeTxts;
            winHpTexts = hpTxts;
            winKillsTexts = killsTxts;
            winUnlockBanner = unlockBanner;
            winUnlockText = unlockTxt;
            loseReasonTexts = reasonTxts;
            loseReasonIcon = reasonIcon;
            loseReasonTimeSprite = reasonTimeSp;
            loseReasonDeadSprite = reasonDeadSp;
            loseProgressFill = progressFill;
            loseTipText = tipTxt;
        }

        public void AssignNewPopups(
            GameObject unlockPopup, GameObject revive, GameObject quitGame, OutbreakTutorialOverlay tutorial,
            Image unlockArt, TextMeshProUGUI[] unlockNames, TextMeshProUGUI haveTxt,
            TextMeshProUGUI[] countdownTxts, Image ring)
        {
            unlockSuccessPopup = unlockPopup;
            revivePopup = revive;
            quitGamePopup = quitGame;
            tutorialOverlay = tutorial;
            unlockSuccessArtImage = unlockArt;
            unlockSuccessNameTexts = unlockNames;
            reviveHaveText = haveTxt;
            reviveCountdownTexts = countdownTxts;
            reviveRingImage = ring;
        }

        public void AssignToast(RectTransform root, Image circle, TextMeshProUGUI glyph, TextMeshProUGUI[] titleTxts, TextMeshProUGUI lineTxt, GameObject check)
        {
            toastCheck = check;
            toastRoot = root;
            toastCircle = circle;
            toastGlyph = glyph;
            toastTitleTexts = titleTxts;
            toastLineText = lineTxt;
        }

        public void AssignMissionSystem(
            MissionPinUI[] pins, TextMeshProUGUI[] titleTxts, OutbreakButton diffBadge, Image diffBadgeImg,
            TextMeshProUGUI[] objTxts, TextMeshProUGUI[] timeTxts, TextMeshProUGUI[] rewardTxts,
            OutbreakButton cardPlayBtn, Button cardPlayBtnComp,
            TextMeshProUGUI[] hudObjTitle, TextMeshProUGUI[] hudObjCount, TextMeshProUGUI[] hudTimer,
            TextMeshProUGUI[] winReward, TextMeshProUGUI[] loseObjCount)
        {
            missionPins = pins;
            missionTitleTexts = titleTxts;
            missionDifficultyBadge = diffBadge;
            missionDifficultyBadgeImage = diffBadgeImg;
            missionObjectiveTexts = objTxts;
            missionTimeTexts = timeTxts;
            missionRewardTexts = rewardTxts;
            missionCardPlayButton = cardPlayBtn;
            missionCardPlayBtnComponent = cardPlayBtnComp;
            hudObjectiveTitleTexts = hudObjTitle;
            hudObjectiveCountTexts = hudObjCount;
            hudTimerTexts = hudTimer;
            winRewardTexts = winReward;
            loseObjectiveCountTexts = loseObjCount;
        }

        public void AssignSettingsSystem(
            OutbreakSwitch setFullscreen, OutbreakSwitch setHd, Image[] sfxSegments, Image[] musicSegments,
            Sprite segmentOn, Sprite segmentOff, OutbreakSwitch pSound, OutbreakSwitch pMusic,
            Image setSoundImg, Image pSoundImg, Sprite sOnSprite, Sprite sOffSprite, TextMeshProUGUI langTxt)
        {
            settingsFullscreenSwitch = setFullscreen;
            settingsHdSwitch = setHd;
            sfxVolumeSegments = sfxSegments;
            musicVolumeSegments = musicSegments;
            volumeSegmentOnSprite = segmentOn;
            volumeSegmentOffSprite = segmentOff;
            pauseSoundSwitch = pSound;
            pauseMusicSwitch = pMusic;
            settingsSoundIcon = setSoundImg;
            pauseSoundIcon = pSoundImg;
            soundOnChipSprite = sOnSprite;
            soundOffChipSprite = sOffSprite;
            languageLabelText = langTxt;
        }

        public void AssignPopupsSystem(
            GameObject cBuyPopup, GameObject nCashPopup, GameObject pSuccPopup, GameObject cQuitPopup,
            Image cBuyArt, TextMeshProUGUI[] cBuyNames, TextMeshProUGUI cBuySub, TextMeshProUGUI[] cBuyPrices,
            TextMeshProUGUI nCashMsg, Image[] nCashSegs, TextMeshProUGUI nCashYours, TextMeshProUGUI nCashPrice,
            TextMeshProUGUI[] pSuccTitles, Image pSuccArt, TextMeshProUGUI[] pSuccItems, TextMeshProUGUI pSuccSub)
        {
            confirmBuyPopup = cBuyPopup;
            notEnoughCashPopup = nCashPopup;
            purchaseSuccessPopup = pSuccPopup;
            confirmQuitPopup = cQuitPopup;
            confirmBuyArtImage = cBuyArt;
            confirmBuyNameTexts = cBuyNames;
            confirmBuySubText = cBuySub;
            confirmBuyPriceTexts = cBuyPrices;
            notEnoughMsgText = nCashMsg;
            notEnoughSegImages = nCashSegs;
            notEnoughYourCashText = nCashYours;
            notEnoughPriceText = nCashPrice;
            purchaseSuccessTitleTexts = pSuccTitles;
            purchaseSuccessArtImage = pSuccArt;
            purchaseSuccessItemTexts = pSuccItems;
            purchaseSuccessSubText = pSuccSub;
        }
    }
}
