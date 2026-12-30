using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Outbreak.Core;
using Outbreak.Gameplay;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Single Responsibility &amp; Modular UI Controller]
    /// Koordinator Lobby Utama (PROFILE, grid menu 2x3, Loadout Hotbar, Star Bar, PLAY)
    /// beserta 5 popup interaktif (Select Mission, Daily Reward, Profile, Survival Guide, Battlepass).
    ///
    /// Dipecah menjadi 4 file modular agar setiap file pendek dan mudah dibaca:
    /// - <c>OutbreakMenuV13Controller.cs</c> (Lobby, shortcut keyboard, navigasi popup)
    /// - <c>OutbreakMenuV13Controller.MissionAndDaily.cs</c> (Popup Pilih Misi &amp; Hadiah Harian)
    /// - <c>OutbreakMenuV13Controller.Profile.cs</c> (Popup Profil, Koleksi, Ganti Background, Tentang Tim)
    /// - <c>OutbreakMenuV13Controller.Guide.cs</c> (Popup Survival Guide Hero, Senjata, &amp; Zombie)
    /// </summary>
    public partial class OutbreakMenuV13Controller : MonoBehaviour
    {
        [Header("Core Reference")]
        [SerializeField] private OutbreakUIManager uiManager;
        [SerializeField] private GameObject popupDimmer;

        [Header("Lobby Left & Bottom Bar")]
        [SerializeField] private TextMeshProUGUI profileBtnStarsText;
        [SerializeField] private TextMeshProUGUI topStarsText;
        [SerializeField] private Image[] profileStarSegs;
        [SerializeField] private GameObject tileDailyAlertBadge;
        [SerializeField] private Image tileGunArt;
        [SerializeField] private TextMeshProUGUI hotbarHeroTagText;
        [SerializeField] private TextMeshProUGUI hotbarHeroNameText;
        [SerializeField] private Image hotbarGunArt;
        [SerializeField] private TextMeshProUGUI hotbarGunNameText;
        [SerializeField] private TextMeshProUGUI hotbarMedkitCountText;
        [SerializeField] private TextMeshProUGUI hotbarAmmoCountText;
        [SerializeField] private Image starBarFillImage;
        [SerializeField] private TextMeshProUGUI starBarText;
        [SerializeField] private Image playPlateColorBar;
        [SerializeField] private Image playPlateDiffBg;
        [SerializeField] private Image playPlateMapThumbImage;
        [SerializeField] private TextMeshProUGUI playPlateMissionText;
        [SerializeField] private TextMeshProUGUI playPlateSubtitleText;
        [SerializeField] private TextMeshProUGUI playPlateDiffText;
        [SerializeField] private Image previewMissionIconImage;
        [SerializeField] private Sprite[] missionBadgeSprites;

        [Header("Shared Sprites")]
        [SerializeField] private Sprite starFilledSprite;
        [SerializeField] private Sprite starEmptySprite;
        [SerializeField] private Sprite mapCitySprite;
        [SerializeField] private Sprite mapDuskSprite;
        [SerializeField] private Sprite[] missionMapSprites;
        [SerializeField] private Sprite[] pinHexUnlockedSprites;
        [SerializeField] private Sprite pinHexLockedSprite;
        [SerializeField] private Sprite[] diffStampSprites;
        [SerializeField] private Sprite[] gunSilhouetteSprites;
        [SerializeField] private Sprite btnGreenNormalSprite;
        [SerializeField] private Sprite btnDarkDisabledSprite;
        [SerializeField] private Sprite tabActiveSprite;
        [SerializeField] private Sprite tabInactiveSprite;

        [Header("Popup 1: Select Mission")]
        [SerializeField] private GameObject missionPopupRoot;
        [SerializeField] private MissionSelectRowV13[] missionRows;
        [SerializeField] private Image previewMapImage;
        [SerializeField] private TextMeshProUGUI previewMapTagText;
        [SerializeField] private Image previewDiffStampImage;
        [SerializeField] private TextMeshProUGUI previewDiffStampText;
        [SerializeField] private TextMeshProUGUI[] previewTitleTexts;
        [SerializeField] private TextMeshProUGUI previewObjText;
        [SerializeField] private GameObject previewLockedOverlay;
        [SerializeField] private TextMeshProUGUI previewLockedText;
        [SerializeField] private TextMeshProUGUI intelObjText;
        [SerializeField] private TextMeshProUGUI intelTimeText;
        [SerializeField] private TextMeshProUGUI intelRewardText;
        [SerializeField] private GameObject intelLockedDim;
        [SerializeField] private TextMeshProUGUI starsHeaderCountText;
        [SerializeField] private Image[] starRuleStarImages;
        [SerializeField] private TextMeshProUGUI[] starRuleTexts;
        [SerializeField] private GameObject[] starRuleChecks;
        [SerializeField] private GameObject starsLockedDim;
        [SerializeField] private TextMeshProUGUI bestTimeText;
        [SerializeField] private TextMeshProUGUI clearsText;
        [SerializeField] private Button deployButton;
        [SerializeField] private Image deployButtonImage;
        [SerializeField] private TextMeshProUGUI[] deployLabelTexts;
        [SerializeField] private GameObject deployPlayIcon;
        [SerializeField] private GameObject deployLockIcon;

        [Header("Popup 2: Daily Reward")]
        [SerializeField] private GameObject dailyPopupRoot;
        [SerializeField] private TextMeshProUGUI dailyCountdownText;
        [SerializeField] private TextMeshProUGUI dailyStreakCountText;
        [SerializeField] private Image[] dailyStreakSegs;
        [SerializeField] private Button dailyMainClaimBtn;
        [SerializeField] private Image dailyMainClaimBtnImage;
        [SerializeField] private TextMeshProUGUI[] dailyMainClaimTexts;
        [SerializeField] private DailyCardV13[] dailyCardsV13;

        [Header("Popup 3: Profile (Overview + Background Picker + About)")]
        [SerializeField] private GameObject profilePopupRoot;
        [SerializeField] private Image tabOverviewImage;
        [SerializeField] private Image tabAboutImage;
        [SerializeField] private TextMeshProUGUI tabOverviewText;
        [SerializeField] private TextMeshProUGUI tabAboutText;
        [SerializeField] private GameObject profileOverviewGroup;
        [SerializeField] private GameObject profileAboutGroup;
        [SerializeField] private Image profileCardBgImage;
        [SerializeField] private Image profileCardBgTint;
        [SerializeField] private TextMeshProUGUI profileCardStarsText;
        [SerializeField] private TextMeshProUGUI profileCardMissionsText;
        [SerializeField] private TextMeshProUGUI collectionHeroesCountText;
        [SerializeField] private TextMeshProUGUI collectionGunsCountText;
        [SerializeField] private CollectionSlotV13[] collectionHeroSlots;
        [SerializeField] private CollectionSlotV13[] collectionGunSlots;
        [SerializeField] private TextMeshProUGUI statStarsText;
        [SerializeField] private TextMeshProUGUI statMissionsText;
        [SerializeField] private TextMeshProUGUI statKillsText;
        [SerializeField] private TextMeshProUGUI statCashText;
        [SerializeField] private TextMeshProUGUI statTimeText;

        [SerializeField] private GameObject bgPickerPopupRoot;
        [SerializeField] private TextMeshProUGUI bgPickerStarsText;
        [SerializeField] private BgOptionV13[] bgOptions;
        [SerializeField] private Sprite[] profileBgSprites;

        [SerializeField] private MemberCardV13[] teamMemberCards;
        [SerializeField] private Image memberDetailPhotoImage;
        [SerializeField] private Sprite[] memberPhotoSprites;
        [SerializeField] private TextMeshProUGUI memberIndexText;
        [SerializeField] private TextMeshProUGUI memberFullNameText;
        [SerializeField] private GameObject[] memberRoleTagObjs;
        [SerializeField] private Image[] memberRoleTagImages;
        [SerializeField] private TextMeshProUGUI[] memberRoleTagTexts;
        [SerializeField] private TextMeshProUGUI[] memberJobTexts;

        [Header("Popup 4: Survival Guide")]
        [SerializeField] private GameObject guidePopupRoot;
        [SerializeField] private Sprite guideNavActiveSprite;
        [SerializeField] private Sprite guideNavInactiveSprite;
        [SerializeField] private Image[] guideNavImages;
        [SerializeField] private TextMeshProUGUI[] guideNavTexts;
        [SerializeField] private GameObject[] guideNavActiveStrips;
        [SerializeField] private TextMeshProUGUI[] guidePageTitleTexts;
        [SerializeField] private TextMeshProUGUI guidePageSubText;
        [SerializeField] private GameObject guideBackBtnObj;
        [SerializeField] private TextMeshProUGUI guideBackBtnText;
        [SerializeField] private GameObject[] guidePagePanels;

        [SerializeField] private Image[] heroFilter1Images;
        [SerializeField] private TextMeshProUGUI[] heroFilter1Texts;
        [SerializeField] private Image[] heroFilter2Images;
        [SerializeField] private TextMeshProUGUI[] heroFilter2Texts;
        [SerializeField] private GuideGridCardV13[] heroGridCards;

        [SerializeField] private Image[] gunFilter1Images;
        [SerializeField] private TextMeshProUGUI[] gunFilter1Texts;
        [SerializeField] private Image[] gunFilter2Images;
        [SerializeField] private TextMeshProUGUI[] gunFilter2Texts;
        [SerializeField] private GuideGridCardV13[] gunGridCards;

        [SerializeField] private Image heroDetailArtImage;
        [SerializeField] private TextMeshProUGUI[] heroDetailNameTexts;
        [SerializeField] private TextMeshProUGUI heroDetailTag1Text;
        [SerializeField] private TextMeshProUGUI heroDetailTag2Text;
        [SerializeField] private Image heroDetailTag2Bg;
        [SerializeField] private TextMeshProUGUI heroDetailAboutText;
        [SerializeField] private GuideStatRowV13[] heroDetailStatRows;
        [SerializeField] private Image[] heroDetailRosterBorders;
        [SerializeField] private TextMeshProUGUI[] heroDetailRosterStatusTexts;
        [SerializeField] private Image[] heroDetailRosterStatusBgs;

        [SerializeField] private Image gunDetailArtImage;
        [SerializeField] private TextMeshProUGUI[] gunDetailNameTexts;
        [SerializeField] private TextMeshProUGUI gunDetailTag1Text;
        [SerializeField] private TextMeshProUGUI gunDetailTag2Text;
        [SerializeField] private Image gunDetailTag2Bg;
        [SerializeField] private TextMeshProUGUI gunDetailAboutText;
        [SerializeField] private GuideStatRowV13[] gunDetailStatRows;
        [SerializeField] private Image[] gunDetailRosterBorders;
        [SerializeField] private TextMeshProUGUI[] gunDetailRosterStatusTexts;
        [SerializeField] private Image[] gunDetailRosterStatusBgs;

        [Header("Guide Zombies Grid & Detail Dossier")]
        [SerializeField] private Image[] zombieFilterRoleImages;
        [SerializeField] private TextMeshProUGUI[] zombieFilterRoleTexts;
        [SerializeField] private GameObject[] zombieGridCards;
        [SerializeField] private Sprite[] zombieSlotSprites;
        [SerializeField] private Image zombieDetailArtImage;
        [SerializeField] private Image zombieDetailArtBorder;
        [SerializeField] private TextMeshProUGUI[] zombieDetailNameTexts;
        [SerializeField] private Image zombieDetailRoleBg;
        [SerializeField] private TextMeshProUGUI zombieDetailRoleText;
        [SerializeField] private TextMeshProUGUI zombieDetailMissionText;
        [SerializeField] private TextMeshProUGUI zombieDetailAboutText;
        [SerializeField] private TextMeshProUGUI zombieDetailCounterTitleText;
        [SerializeField] private TextMeshProUGUI zombieDetailCounterDescText;
        [SerializeField] private Image zombieDetailCounterGunImage;
        [SerializeField] private GuideStatRowV13[] zombieDetailStatRows;
        [SerializeField] private Image[] zombieDetailRosterBorders;

        [Header("Popup 5: Events Hub (3 Minigames + Event Shop)")]
        [SerializeField] private GameObject battlepassPopupRoot;
        [SerializeField] private OutbreakEventsController eventsController;

        // ---- State UI aktif ----
        private MenuV13Popup _activePopup = MenuV13Popup.None;
        private int _missionPopupSel = 1;
        private int _profileTab;
        private int _selectedBgIndex;
        private int _pendingBgIndex;
        private int _selectedMemberIndex;
        private GuideV13Page _guidePage = GuideV13Page.Home;
        private int _heroFilterOwn;
        private int _heroFilterRole;
        private int _gunFilterOwn;
        private int _gunFilterType;
        private int _guideHeroDetailIdx;
        private int _guideGunDetailIdx;
        private int _zombieFilterRole;
        private int _guideZombieDetailIdx;

        // Palet warna komik UI bersama
        private static readonly Color ColInk = new Color(0.043f, 0.043f, 0.043f, 1f);
        private static readonly Color ColGold = new Color(1f, 0.824f, 0.102f, 1f);
        private static readonly Color ColGreen = new Color(0.545f, 0.878f, 0.306f, 1f);
        private static readonly Color ColToxic = new Color(0.353f, 0.627f, 0f, 1f);
        private static readonly Color ColRed = new Color(0.82f, 0.12f, 0.12f, 1f);
        private static readonly Color ColDarkBtn = new Color(0.11f, 0.11f, 0.125f, 1f);
        private static readonly Color ColMuted = new Color(0.604f, 0.604f, 0.627f, 1f);
        private static readonly Color ColSoftText = new Color(0.788f, 0.765f, 0.710f, 1f);
        private static readonly Color ColSegOff = new Color(0.20f, 0.20f, 0.22f, 1f);
        private static readonly Color ColHazard = new Color(0.949f, 0.761f, 0f, 1f);
        private static readonly Color ColDanger = new Color(1f, 0.353f, 0.353f, 1f);

        public MenuV13Popup ActivePopup => _activePopup;
        private static string Tr(string s) => OutbreakLocalization.Tr(s);
        private static string TrF(string f, params object[] a) => OutbreakLocalization.TrF(f, a);

        private void Awake()
        {
            if (uiManager == null) uiManager = FindFirstObjectByType<OutbreakUIManager>(FindObjectsInactive.Include);
            OutbreakPinSonarAnimator.EnsureAttachedToAllPins(transform);
        }

        private void Update()
        {
            if (uiManager == null || uiManager.ActiveScreen != ScreenType.MainMenu) return;

            if (_activePopup == MenuV13Popup.Daily) RefreshDailyCountdown();
            if (uiManager.ActiveModal != ModalType.None) return;

            if (PlayerInputReader.GetKeyDown(KeyCode.Escape))
            {
                if (bgPickerPopupRoot != null && bgPickerPopupRoot.activeSelf) CloseProfileBgPicker();
                else if (_activePopup != MenuV13Popup.None) CloseActivePopup();
                return;
            }

            if (_activePopup != MenuV13Popup.None) return;

            if (PlayerInputReader.GetKeyDown(KeyCode.P)) OpenProfileOverview();
            else if (PlayerInputReader.GetKeyDown(KeyCode.H) || PlayerInputReader.GetKeyDown(KeyCode.G)) uiManager.NavToHeroes();
            else if (PlayerInputReader.GetKeyDown(KeyCode.R)) OpenDailyPopup();
            else if (PlayerInputReader.GetKeyDown(KeyCode.B)) uiManager.NavToShop();
            else if (PlayerInputReader.GetKeyDown(KeyCode.F1)) OpenGuideHome();
            else if (PlayerInputReader.GetKeyDown(KeyCode.V)) OpenEventsPopup();
        }

        public void OnEnterMainMenu()
        {
            OutbreakPinSonarAnimator.EnsureAttachedToAllPins(transform);
            SetPopupInternal(MenuV13Popup.None);
            RefreshAll();
        }

        public void RefreshAll()
        {
            if (uiManager == null) return;
            RefreshLobby();
            if (_activePopup == MenuV13Popup.MissionSelect) RefreshMissionSelectPopup();
            else if (_activePopup == MenuV13Popup.Daily) RefreshDailyPopup();
            else if (_activePopup == MenuV13Popup.Profile) RefreshProfilePopup();
            else if (_activePopup == MenuV13Popup.Guide) RefreshGuidePopup();
            else if (_activePopup == MenuV13Popup.Events) eventsController?.RefreshAll();
        }

        private void SetPopupInternal(MenuV13Popup popup)
        {
            _activePopup = popup;
            bool any = popup != MenuV13Popup.None;
            if (popupDimmer != null) popupDimmer.SetActive(any);
            if (missionPopupRoot != null) missionPopupRoot.SetActive(popup == MenuV13Popup.MissionSelect);
            if (dailyPopupRoot != null) dailyPopupRoot.SetActive(popup == MenuV13Popup.Daily);
            if (profilePopupRoot != null) profilePopupRoot.SetActive(popup == MenuV13Popup.Profile);
            if (guidePopupRoot != null) guidePopupRoot.SetActive(popup == MenuV13Popup.Guide);
            bool openEvents = popup == MenuV13Popup.Events;
            if (battlepassPopupRoot != null) battlepassPopupRoot.SetActive(openEvents);
            if (!openEvents) eventsController?.OnClosePopup();
            if (bgPickerPopupRoot != null) bgPickerPopupRoot.SetActive(false);
        }

        public void CloseActivePopup()
        {
            uiManager?.PlayClickSFX();
            SetPopupInternal(MenuV13Popup.None);
            RefreshLobby();
        }

        public void OpenEventsPopup()
        {
            uiManager?.PlayClickSFX();
            SetPopupInternal(MenuV13Popup.Events);
            eventsController?.OnOpenPopup(0);
        }

        public void OpenBattlepassPopup() => OpenEventsPopup();

        /// <summary>Memperbarui indikator bintang, loadout hotbar, dan strip misi di Lobby Utama.</summary>
        private void RefreshLobby()
        {
            if (uiManager == null) return;
            int totalStars = uiManager.TotalStarsEarned;
            if (profileBtnStarsText != null) profileBtnStarsText.text = $"{totalStars}/15";
            if (topStarsText != null) topStarsText.text = $"{totalStars} / 15";
            if (profileStarSegs != null && profileStarSegs.Length > 0)
            {
                int lit = Mathf.Clamp(Mathf.RoundToInt((totalStars / 15f) * profileStarSegs.Length), 0, profileStarSegs.Length);
                for (int i = 0; i < profileStarSegs.Length; i++)
                    if (profileStarSegs[i] != null) profileStarSegs[i].color = i < lit ? ColGold : ColSegOff;
            }
            if (tileDailyAlertBadge != null) tileDailyAlertBadge.SetActive(uiManager.CanClaimDaily);

            Sprite eqGun = uiManager.EquippedGunSprite;
            if (tileGunArt != null && eqGun != null) OutbreakUIManager.FitArt(tileGunArt, eqGun, 126f, 64f);
            if (hotbarGunArt != null && eqGun != null) OutbreakUIManager.FitArt(hotbarGunArt, eqGun, 108f, 56f);

            if (hotbarHeroTagText != null) hotbarHeroTagText.text = Tr("HERO");
            if (hotbarHeroNameText != null) hotbarHeroNameText.text = uiManager.SelectedHeroName;
            if (hotbarGunNameText != null) hotbarGunNameText.text = uiManager.EquippedGunName;
            if (hotbarMedkitCountText != null) hotbarMedkitCountText.text = $"x{uiManager.OwnedMedkits}";
            if (hotbarAmmoCountText != null) hotbarAmmoCountText.text = $"x{uiManager.OwnedAmmoBoxes}";

            if (starBarFillImage != null) starBarFillImage.fillAmount = Mathf.Clamp01(totalStars / 15f);
            if (starBarText != null) starBarText.text = $"{totalStars} / 15";

            int selM = Mathf.Clamp(uiManager.SelectedMission, 1, 5);
            MissionPinUI selData = uiManager.GetMissionInfo(selM);
            MissionRuleConfig rule = MissionRuleConfig.ForMission(selM);

            if (playPlateColorBar != null) playPlateColorBar.color = rule.AccentColor;
            if (playPlateDiffBg != null) playPlateDiffBg.color = rule.AccentColor;
            if (playPlateMapThumbImage != null) playPlateMapThumbImage.sprite = GetMissionMapSprite(selM);
            if (playPlateMissionText != null) playPlateMissionText.text = $"M{selM} · {rule.ZoneName}";
            if (playPlateSubtitleText != null && selData != null)
                playPlateSubtitleText.text = $"{Tr(selData.objectiveText)} • +${uiManager.GetMissionReward(selM)}";
            if (playPlateDiffText != null && selData != null)
            {
                playPlateDiffText.text = Tr(selData.difficulty);
                playPlateDiffText.color = (selM == 1 || selM == 2) ? ColInk : Color.white;
            }
        }

        private Sprite GetMissionMapSprite(int missionNumber)
        {
            int idx = missionNumber - 1;
            if (missionMapSprites != null && idx >= 0 && idx < missionMapSprites.Length && missionMapSprites[idx] != null)
                return missionMapSprites[idx];
            return MissionRuleConfig.IsDuskMission(missionNumber) ? mapDuskSprite : mapCitySprite;
        }

        private static void SetTexts(TextMeshProUGUI[] arr, string val)
        {
            if (arr == null) return;
            foreach (var t in arr) if (t != null) t.text = val;
        }
    }
}
