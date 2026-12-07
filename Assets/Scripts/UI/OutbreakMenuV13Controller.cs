using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Outbreak.UI
{
    public enum MenuV13Popup
    {
        None = 0,
        MissionSelect = 1,
        Daily = 2,
        Profile = 3,
        Guide = 4,
        Battlepass = 5
    }

    public enum GuideV13Page
    {
        Home = 0,
        HowToPlay = 1,
        Missions = 2,
        HeroesGrid = 3,
        GunsGrid = 4,
        Medkit = 5,
        AmmoBox = 6,
        HeroesDetail = 7,
        GunsDetail = 8
    }

    [Serializable]
    public class MissionSelectRowV13
    {
        public int missionNumber;
        public Image borderImage;
        public Image accentBar;
        public Image mapThumbImage;
        public Image pinHexImage;
        public Image pinIconImage;
        public GameObject pinLockObj;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI diffText;
        public TextMeshProUGUI mapText;
        public GameObject starsGroup;
        public Image[] starImages;
        public GameObject nextTag;
        public GameObject lockIcon;
        public TextMeshProUGUI statusText;
    }

    [Serializable]
    public class DailyCardV13
    {
        public int dayNumber;
        public Image borderImage;
        public Image tintImage;
        public GameObject dimOverlay;
        public TextMeshProUGUI dayTitleText;
        public GameObject lockIcon;
        public GameObject todayTag;
        public GameObject bonusTag;
        public Image artImage;
        public TextMeshProUGUI amountText;
        public TextMeshProUGUI subText;
        public GameObject claimedPill;
        public GameObject tomorrowPill;
        public GameObject claimButtonObj;
    }

    [Serializable]
    public class CollectionSlotV13
    {
        public Image borderImage;
        public Image artImage;
        public GameObject lockIcon;
        public TextMeshProUGUI nameText;
        public GameObject checkBadge;
        public GameObject equippedTag;
        public GameObject equipButtonObj;
        public GameObject priceChip;
        public TextMeshProUGUI priceText;
    }

    [Serializable]
    public class BgOptionV13
    {
        public Image borderImage;
        public GameObject selectedTag;
        public GameObject lockedOverlay;
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI needText;
        public Image needStarIcon;
    }

    [Serializable]
    public class MemberCardV13
    {
        public Image borderImage;
        public GameObject pointerTriangle;
    }

    [Serializable]
    public class GuideGridCardV13
    {
        public GameObject root;
        public Image frameImage;
        public Image artImage;
        public GameObject lockIcon;
        public TextMeshProUGUI nameText;
        public GameObject checkBadge;
        public GameObject priceChip;
        public TextMeshProUGUI priceText;
    }

    [Serializable]
    public class GuideStatRowV13
    {
        public Image[] segments;
        public TextMeshProUGUI valueText;
    }

    /// <summary>
    /// Drives the OUTBREAK UI Kit v13 Main Menu lobby (PROFILE + 2x3 tile grid + Loadout Hotbar + Star Progress Bar + PLAY)
    /// and all 5 v13 interactive popups (Select Mission, Daily Reward, Profile + Background Picker + About Team,
    /// Survival Guide with Heroes/Guns filter grids & detail views, and Battlepass Coming Soon).
    /// All displayed stats, unlock rules, mission maps, and controls reflect the live Unity gameplay state.
    /// </summary>
    public class OutbreakMenuV13Controller : MonoBehaviour
    {
        [Header("Core Reference")]
        [SerializeField] private OutbreakUIManager uiManager;
        [SerializeField] private GameObject popupDimmer;

        [Header("Lobby Left & Bottom Bar")]
        [SerializeField] private TextMeshProUGUI profileBtnStarsText;
        [SerializeField] private GameObject tileDailyAlertBadge;
        [SerializeField] private Image tileGunArt;
        [SerializeField] private TextMeshProUGUI hotbarHeroNameText;
        [SerializeField] private Image hotbarGunArt;
        [SerializeField] private TextMeshProUGUI hotbarGunNameText;
        [SerializeField] private TextMeshProUGUI hotbarMedkitCountText;
        [SerializeField] private TextMeshProUGUI hotbarAmmoCountText;
        [SerializeField] private Image starBarFillImage;
        [SerializeField] private TextMeshProUGUI starBarText;
        [SerializeField] private Image playPlateColorBar;
        [SerializeField] private TextMeshProUGUI playPlateMissionText;
        [SerializeField] private TextMeshProUGUI playPlateDiffText;

        [Header("Shared Sprites")]
        [SerializeField] private Sprite starFilledSprite;
        [SerializeField] private Sprite starEmptySprite;
        [SerializeField] private Sprite mapCitySprite;
        [SerializeField] private Sprite mapDuskSprite;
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
        [SerializeField] private GameObject[] guidePagePanels; // 0 Home, 1 How, 2 Missions, 3 HeroesGrid, 4 GunsGrid, 5 Medkit, 6 Ammo, 7 HeroesDetail, 8 GunsDetail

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

        [Header("Popup 5: Battlepass Coming Soon")]
        [SerializeField] private GameObject battlepassPopupRoot;

        // ---- Live UI State ----
        private MenuV13Popup _activePopup = MenuV13Popup.None;
        private int _missionPopupSel = 1;
        private int _profileTab = 0; // 0 Overview, 1 About
        private int _selectedBgIndex = 0; // 0 = CITY STREETS (unlocked at 0 stars)
        private int _pendingBgIndex = 0;
        private int _selectedMemberIndex = 0;
        private GuideV13Page _guidePage = GuideV13Page.Home;
        private int _heroFilterOwn = 0;  // 0 ALL, 1 OWNED, 2 LOCKED
        private int _heroFilterRole = 0; // 0 ALL, 1 BALANCED, 2 FAST, 3 TANK
        private int _gunFilterOwn = 0;   // 0 ALL, 1 OWNED, 2 LOCKED
        private int _gunFilterType = 0;  // 0 ALL, 1 REVOLVER, 2 RIFLE, 3 SHOTGUN
        private int _guideHeroDetailIdx = 0;
        private int _guideGunDetailIdx = 0;

        // Static visual constants & real game metadata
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

        private static readonly Color[] MissionColors =
        {
            Color.white,
            new Color(1f, 0.796f, 0.420f, 1f),     // 1 EASY
            new Color(0.659f, 0.902f, 0.204f, 1f), // 2 NORMAL
            new Color(0.698f, 0.400f, 0.949f, 1f), // 3 HARD
            new Color(0.435f, 0.776f, 1f, 1f),     // 4 EXPERT
            new Color(1f, 0.353f, 0.353f, 1f)      // 5 NIGHTMARE
        };

        private static readonly Color[] HeroColors =
        {
            new Color(0.898f, 0.224f, 0.208f, 1f), // ALEKK
            new Color(0.435f, 0.776f, 1f, 1f),     // ERIKA
            new Color(0.486f, 0.776f, 0.231f, 1f)  // HANK
        };

        private static readonly Color[] GunColors =
        {
            new Color(1f, 0.561f, 0f, 1f),         // LUCKY
            new Color(1f, 0.824f, 0.102f, 1f),     // HAZMAT
            new Color(0.698f, 0.400f, 0.949f, 1f)  // BUTCHER
        };

        private static readonly int[] ProfileBgStarsRequired = { 0, 3, 6, 9, 12, 15 };
        private static readonly Color[] ProfileBgTints =
        {
            new Color(0f, 0f, 0f, 0f),
            new Color(0f, 0f, 0f, 0f),
            new Color(0f, 0f, 0f, 0f),
            new Color(0f, 0f, 0f, 0f),
            new Color(0.702f, 0f, 0f, 0.42f),      // RED ZONE
            new Color(1f, 0.690f, 0f, 0.36f)       // GOLDEN HOUR
        };

        private static readonly string[] MemberFullNames =
        {
            "M. Reihan Fahreza",
            "M. Arroyan",
            "Zahara Febriani Ahmad",
            "Bintang Raffi Pasha Islami"
        };

        private static readonly string[][] MemberRoles =
        {
            new[] { "UI/UX & FLOW", "PROJECT MANAGER", "ALL-ROUND HELPER" },
            new[] { "2D ARTIST  •  HERO" },
            new[] { "2D ARTIST  •  ZOMBIE" },
            new[] { "SOUND DESIGNER", "SFX & BGM" }
        };

        private static readonly Color[][] MemberRoleColors =
        {
            new[] { new Color(0.78f, 0.12f, 0.12f, 1f), new Color(0.95f, 0.76f, 0f, 1f), new Color(0.35f, 0.63f, 0f, 1f) },
            new[] { new Color(0.78f, 0.12f, 0.12f, 1f) },
            new[] { new Color(0.35f, 0.63f, 0f, 1f) },
            new[] { new Color(0.95f, 0.76f, 0f, 1f), new Color(0.78f, 0.12f, 0.12f, 1f) }
        };

        private static readonly string[][] MemberJobdesks =
        {
            new[] { "Designs UI/UX, menus, and overall game flow", "Leads the team, GitHub workflow, and PR reviews", "Supports every division (Unity, SFX, and polish)" },
            new[] { "Draws playable hero characters & combat animations", "Creates per-weapon hero sprites and full-body art", "Keeps 2D hero visual style consistent in gameplay" },
            new[] { "Draws zombie enemies (Walker, Runner, Heavy) & Boss", "Creates zombie walk, attack, and death animations", "Polishes enemy visuals to match every mission map" },
            new[] { "Designs weapon, zombie, item, and UI sound effects", "Produces background music (BGM) and win/lose jingles", "Balances audio loudness and combat feedback in Unity" }
        };

        private static readonly string[] HeroAboutTexts =
        {
            "Balanced starter survivor with reliable HP, attack damage, and movement speed.\nPlayable right away — select in HEROES or in your PROFILE.",
            "Fast and agile specialist with higher damage (+37% ATK, +19% SPD) and lighter armor (80 HP).\nHas custom sprites for HAZMAT rifle and BUTCHER shotgun!",
            "Heavy frontline tank with massive durability (160 HP) and heavy damage (+50% ATK), moving slower.\nGreat for surviving waves and Mission 3's HP > 50% rule."
        };

        private static readonly string[] HeroRoleLabels = { "BALANCED", "FAST", "TANK" };

        private static readonly string[] GunAboutTexts =
        {
            "Starter revolver held together with duct tape. Reliable 30-round magazine and steady fire rate.\nUnlocked from the start.",
            "Quarantine-team automatic rifle with rapid fire (45-round mag, 42 DMG).\nUnlocked FREE from the Day 7 Daily Reward Bonus Chest!",
            "Double-barrel combat shotgun firing a 7-pellet spread (16x7 DMG, 8-round mag).\nUnlock permanently with 1.500 Cash in the GUNS menu."
        };

        private static readonly string[] GunTypeLabels = { "REVOLVER", "RIFLE", "SHOTGUN" };

        public MenuV13Popup ActivePopup => _activePopup;
        private static string Tr(string s) => OutbreakLocalization.Tr(s);
        private static string TrF(string f, params object[] a) => OutbreakLocalization.TrF(f, a);

        private void Awake()
        {
            if (uiManager == null) uiManager = FindFirstObjectByType<OutbreakUIManager>(FindObjectsInactive.Include);
        }

        private void Update()
        {
            if (uiManager == null || uiManager.ActiveScreen != ScreenType.MainMenu) return;

            if (_activePopup == MenuV13Popup.Daily)
            {
                RefreshDailyCountdown();
            }

            if (uiManager.ActiveModal != ModalType.None) return;

            if (GetKeyDown(KeyCode.Escape))
            {
                if (bgPickerPopupRoot != null && bgPickerPopupRoot.activeSelf)
                {
                    CloseProfileBgPicker();
                }
                else if (_activePopup != MenuV13Popup.None)
                {
                    CloseActivePopup();
                }
                return;
            }

            if (_activePopup != MenuV13Popup.None) return;

            if (GetKeyDown(KeyCode.P)) OpenProfileOverview();
            else if (GetKeyDown(KeyCode.H)) uiManager.NavToHeroes();
            else if (GetKeyDown(KeyCode.G)) uiManager.NavToGuns();
            else if (GetKeyDown(KeyCode.R)) OpenDailyPopup();
            else if (GetKeyDown(KeyCode.B)) uiManager.NavToShop();
            else if (GetKeyDown(KeyCode.F1)) OpenGuideHome();
        }

        public void OnEnterMainMenu()
        {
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
        }

        // ===================== POPUP NAVIGATION =====================

        private void SetPopupInternal(MenuV13Popup popup)
        {
            _activePopup = popup;
            bool any = popup != MenuV13Popup.None;
            if (popupDimmer != null) popupDimmer.SetActive(any);
            if (missionPopupRoot != null) missionPopupRoot.SetActive(popup == MenuV13Popup.MissionSelect);
            if (dailyPopupRoot != null) dailyPopupRoot.SetActive(popup == MenuV13Popup.Daily);
            if (profilePopupRoot != null) profilePopupRoot.SetActive(popup == MenuV13Popup.Profile);
            if (guidePopupRoot != null) guidePopupRoot.SetActive(popup == MenuV13Popup.Guide);
            if (battlepassPopupRoot != null) battlepassPopupRoot.SetActive(popup == MenuV13Popup.Battlepass);
            if (bgPickerPopupRoot != null) bgPickerPopupRoot.SetActive(false);
        }

        public void CloseActivePopup()
        {
            uiManager?.PlayClickSFX();
            SetPopupInternal(MenuV13Popup.None);
            RefreshLobby();
        }

        public void OpenMissionSelectDefault()
        {
            uiManager?.PlayClickSFX();
            int target = uiManager != null ? Mathf.Clamp(uiManager.MaxUnlockedMission, 1, 5) : 1;
            OpenMissionSelectFor(target);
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
            {
                uiManager.SelectMission(_missionPopupSel);
            }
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

        public void OpenProfileOverview()
        {
            uiManager?.PlayClickSFX();
            _profileTab = 0;
            SetPopupInternal(MenuV13Popup.Profile);
            RefreshProfilePopup();
        }

        public void OpenProfileAbout()
        {
            uiManager?.PlayClickSFX();
            _profileTab = 1;
            SetPopupInternal(MenuV13Popup.Profile);
            RefreshProfilePopup();
        }

        public void SelectProfileTabOverview() { uiManager?.PlayClickSFX(); _profileTab = 0; RefreshProfilePopup(); }
        public void SelectProfileTabAbout() { uiManager?.PlayClickSFX(); _profileTab = 1; RefreshProfilePopup(); }

        public void OpenProfileBgPicker()
        {
            uiManager?.PlayClickSFX();
            _pendingBgIndex = _selectedBgIndex;
            if (bgPickerPopupRoot != null) bgPickerPopupRoot.SetActive(true);
            RefreshBgPicker();
        }

        public void CloseProfileBgPicker()
        {
            uiManager?.PlayClickSFX();
            if (bgPickerPopupRoot != null) bgPickerPopupRoot.SetActive(false);
        }

        public void SelectBgOption0() => TrySelectBgOption(0);
        public void SelectBgOption1() => TrySelectBgOption(1);
        public void SelectBgOption2() => TrySelectBgOption(2);
        public void SelectBgOption3() => TrySelectBgOption(3);
        public void SelectBgOption4() => TrySelectBgOption(4);
        public void SelectBgOption5() => TrySelectBgOption(5);

        private void TrySelectBgOption(int idx)
        {
            if (uiManager == null || idx < 0 || idx >= ProfileBgStarsRequired.Length) return;
            if (uiManager.TotalStarsEarned < ProfileBgStarsRequired[idx])
            {
                uiManager.PlayErrorSFX();
                return;
            }
            uiManager.PlayClickSFX();
            _pendingBgIndex = idx;
            RefreshBgPicker();
        }

        public void ApplyProfileBgPicker()
        {
            _selectedBgIndex = _pendingBgIndex;
            uiManager?.PlayClickSFX();
            if (bgPickerPopupRoot != null) bgPickerPopupRoot.SetActive(false);
            RefreshProfilePopup();
        }

        public void SelectTeamMember0() { uiManager?.PlayClickSFX(); _selectedMemberIndex = 0; RefreshProfileAbout(); }
        public void SelectTeamMember1() { uiManager?.PlayClickSFX(); _selectedMemberIndex = 1; RefreshProfileAbout(); }
        public void SelectTeamMember2() { uiManager?.PlayClickSFX(); _selectedMemberIndex = 2; RefreshProfileAbout(); }
        public void SelectTeamMember3() { uiManager?.PlayClickSFX(); _selectedMemberIndex = 3; RefreshProfileAbout(); }

        public void ProfileClickHero0() => OnProfileHeroClick(0);
        public void ProfileClickHero1() => OnProfileHeroClick(1);
        public void ProfileClickHero2() => OnProfileHeroClick(2);

        private void OnProfileHeroClick(int idx)
        {
            if (uiManager == null) return;
            if (uiManager.IsHeroOwned(idx))
            {
                uiManager.EquipHeroDirect(idx);
                RefreshAll();
            }
            else
            {
                SetPopupInternal(MenuV13Popup.None);
                uiManager.NavToHeroes();
            }
        }

        public void ProfileClickGun0() => OnProfileGunClick(0);
        public void ProfileClickGun1() => OnProfileGunClick(1);
        public void ProfileClickGun2() => OnProfileGunClick(2);

        private void OnProfileGunClick(int idx)
        {
            if (uiManager == null) return;
            if (uiManager.IsGunOwned(idx))
            {
                uiManager.EquipGunDirect(idx);
                RefreshAll();
            }
            else if (idx == 1)
            {
                OpenDailyPopup();
            }
            else
            {
                SetPopupInternal(MenuV13Popup.None);
                uiManager.OpenGunsPreview(idx);
            }
        }

        public void OpenGuideHome() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.Home; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }
        public void OpenGuideHowToPlay() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.HowToPlay; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }
        public void OpenGuideMissions() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.Missions; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }
        public void OpenGuideHeroes() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.HeroesGrid; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }
        public void OpenGuideGuns() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.GunsGrid; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }
        public void OpenGuideMedkit() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.Medkit; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }
        public void OpenGuideAmmoBox() { uiManager?.PlayClickSFX(); _guidePage = GuideV13Page.AmmoBox; SetPopupInternal(MenuV13Popup.Guide); RefreshGuidePopup(); }

        public void GuideBackButton()
        {
            uiManager?.PlayClickSFX();
            if (_guidePage == GuideV13Page.HeroesDetail) _guidePage = GuideV13Page.HeroesGrid;
            else if (_guidePage == GuideV13Page.GunsDetail) _guidePage = GuideV13Page.GunsGrid;
            else _guidePage = GuideV13Page.Home;
            RefreshGuidePopup();
        }

        public void GuideHeroFilterOwn0() { uiManager?.PlayClickSFX(); _heroFilterOwn = 0; RefreshGuideHeroGrid(); }
        public void GuideHeroFilterOwn1() { uiManager?.PlayClickSFX(); _heroFilterOwn = 1; RefreshGuideHeroGrid(); }
        public void GuideHeroFilterOwn2() { uiManager?.PlayClickSFX(); _heroFilterOwn = 2; RefreshGuideHeroGrid(); }
        public void GuideHeroFilterRole0() { uiManager?.PlayClickSFX(); _heroFilterRole = 0; RefreshGuideHeroGrid(); }
        public void GuideHeroFilterRole1() { uiManager?.PlayClickSFX(); _heroFilterRole = 1; RefreshGuideHeroGrid(); }
        public void GuideHeroFilterRole2() { uiManager?.PlayClickSFX(); _heroFilterRole = 2; RefreshGuideHeroGrid(); }
        public void GuideHeroFilterRole3() { uiManager?.PlayClickSFX(); _heroFilterRole = 3; RefreshGuideHeroGrid(); }

        public void GuideGunFilterOwn0() { uiManager?.PlayClickSFX(); _gunFilterOwn = 0; RefreshGuideGunGrid(); }
        public void GuideGunFilterOwn1() { uiManager?.PlayClickSFX(); _gunFilterOwn = 1; RefreshGuideGunGrid(); }
        public void GuideGunFilterOwn2() { uiManager?.PlayClickSFX(); _gunFilterOwn = 2; RefreshGuideGunGrid(); }
        public void GuideGunFilterType0() { uiManager?.PlayClickSFX(); _gunFilterType = 0; RefreshGuideGunGrid(); }
        public void GuideGunFilterType1() { uiManager?.PlayClickSFX(); _gunFilterType = 1; RefreshGuideGunGrid(); }
        public void GuideGunFilterType2() { uiManager?.PlayClickSFX(); _gunFilterType = 2; RefreshGuideGunGrid(); }
        public void GuideGunFilterType3() { uiManager?.PlayClickSFX(); _gunFilterType = 3; RefreshGuideGunGrid(); }

        public void OpenGuideHeroDetail0() { uiManager?.PlayClickSFX(); _guideHeroDetailIdx = 0; _guidePage = GuideV13Page.HeroesDetail; RefreshGuidePopup(); }
        public void OpenGuideHeroDetail1() { uiManager?.PlayClickSFX(); _guideHeroDetailIdx = 1; _guidePage = GuideV13Page.HeroesDetail; RefreshGuidePopup(); }
        public void OpenGuideHeroDetail2() { uiManager?.PlayClickSFX(); _guideHeroDetailIdx = 2; _guidePage = GuideV13Page.HeroesDetail; RefreshGuidePopup(); }

        public void OpenGuideGunDetail0() { uiManager?.PlayClickSFX(); _guideGunDetailIdx = 0; _guidePage = GuideV13Page.GunsDetail; RefreshGuidePopup(); }
        public void OpenGuideGunDetail1() { uiManager?.PlayClickSFX(); _guideGunDetailIdx = 1; _guidePage = GuideV13Page.GunsDetail; RefreshGuidePopup(); }
        public void OpenGuideGunDetail2() { uiManager?.PlayClickSFX(); _guideGunDetailIdx = 2; _guidePage = GuideV13Page.GunsDetail; RefreshGuidePopup(); }

        public void OpenBattlepassPopup()
        {
            uiManager?.PlayClickSFX();
            SetPopupInternal(MenuV13Popup.Battlepass);
        }

        // ===================== REFRESH: LOBBY =====================

        private void RefreshLobby()
        {
            if (uiManager == null) return;
            int totalStars = uiManager.TotalStarsEarned;
            if (profileBtnStarsText != null) profileBtnStarsText.text = $"{totalStars} / 15";
            if (tileDailyAlertBadge != null) tileDailyAlertBadge.SetActive(uiManager.CanClaimDaily);

            Sprite eqGun = uiManager.EquippedGunSprite;
            if (tileGunArt != null && eqGun != null) OutbreakUIManager.FitArt(tileGunArt, eqGun, 122f, 76f);
            if (hotbarGunArt != null && eqGun != null) OutbreakUIManager.FitArt(hotbarGunArt, eqGun, 108f, 56f);

            if (hotbarHeroNameText != null) hotbarHeroNameText.text = uiManager.SelectedHeroName;
            if (hotbarGunNameText != null) hotbarGunNameText.text = uiManager.EquippedGunName;
            if (hotbarMedkitCountText != null) hotbarMedkitCountText.text = uiManager.OwnedMedkits.ToString();
            if (hotbarAmmoCountText != null) hotbarAmmoCountText.text = uiManager.OwnedAmmoBoxes.ToString();

            if (starBarFillImage != null) starBarFillImage.fillAmount = Mathf.Clamp01(totalStars / 15f);
            if (starBarText != null) starBarText.text = $"{totalStars} / 15";

            int nextM = Mathf.Clamp(uiManager.MaxUnlockedMission, 1, 5);
            MissionPinUI nextData = uiManager.GetMissionInfo(nextM);
            if (playPlateColorBar != null && nextM < MissionColors.Length) playPlateColorBar.color = MissionColors[nextM];
            if (playPlateMissionText != null) playPlateMissionText.text = TrF("MISSION {0}", nextM);
            if (playPlateDiffText != null && nextData != null)
            {
                playPlateDiffText.text = Tr(nextData.difficulty);
                playPlateDiffText.color = nextM < MissionColors.Length ? MissionColors[nextM] : Color.white;
            }
        }

        // ===================== REFRESH: SELECT MISSION POPUP =====================

        private void RefreshMissionSelectPopup()
        {
            if (uiManager == null) return;
            int maxUnl = uiManager.MaxUnlockedMission;

            if (missionRows != null)
            {
                foreach (var row in missionRows)
                {
                    if (row == null) continue;
                    int n = row.missionNumber;
                    bool unlocked = uiManager.IsMissionUnlocked(n);
                    bool cleared = uiManager.IsMissionCleared(n);
                    bool isSel = n == _missionPopupSel;
                    bool isCurrent = unlocked && !cleared && n == maxUnl;
                    MissionPinUI data = uiManager.GetMissionInfo(n);

                    if (row.borderImage != null) row.borderImage.color = isSel ? ColGold : ColInk;
                    if (row.accentBar != null) row.accentBar.color = unlocked ? MissionColors[n] : new Color(0.33f, 0.33f, 0.35f, 1f);
                    if (row.mapThumbImage != null)
                    {
                        row.mapThumbImage.sprite = OutbreakUIManager.IsDuskMission(n) ? mapDuskSprite : mapCitySprite;
                        row.mapThumbImage.color = new Color(1f, 1f, 1f, unlocked ? 0.55f : 0.22f);
                    }
                    if (row.pinHexImage != null)
                    {
                        Sprite hex = unlocked && pinHexUnlockedSprites != null && n - 1 < pinHexUnlockedSprites.Length
                            ? pinHexUnlockedSprites[n - 1]
                            : pinHexLockedSprite;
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
                        row.diffText.color = unlocked ? MissionColors[n] : new Color(0.478f, 0.478f, 0.502f, 1f);
                    }
                    if (row.mapText != null)
                    {
                        row.mapText.text = OutbreakUIManager.IsDuskMission(n) ? "•  MAP 2" : "•  MAP 1";
                    }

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

            // Right detail pane
            int sel = Mathf.Clamp(_missionPopupSel, 1, 5);
            MissionPinUI selData = uiManager.GetMissionInfo(sel);
            bool selUnlocked = uiManager.IsMissionUnlocked(sel);
            bool selCleared = uiManager.IsMissionCleared(sel);
            int selStars = uiManager.GetMissionStars(sel);
            bool isDusk = OutbreakUIManager.IsDuskMission(sel);

            if (previewMapImage != null) previewMapImage.sprite = isDusk ? mapDuskSprite : mapCitySprite;
            if (previewMapTagText != null) previewMapTagText.text = Tr(isDusk ? "MAP 2 • DUSK" : "MAP 1 • CITY");
            if (previewDiffStampImage != null && diffStampSprites != null && sel - 1 < diffStampSprites.Length)
                previewDiffStampImage.sprite = diffStampSprites[sel - 1];
            if (previewDiffStampText != null && selData != null)
            {
                previewDiffStampText.text = Tr(selData.difficulty);
                previewDiffStampText.color = (sel == 1 || sel == 2) ? ColInk : Color.white;
            }
            SetTexts(previewTitleTexts, TrF("MISSION {0}", sel));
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
            bool isSurvival = sel == 2 || sel == 4;
            string[] rules =
            {
                Tr("Clear the mission"),
                Tr("Clear with HP above 50%"),
                Tr(isSurvival ? "Survive until timer ends" : "Clear with 30+ sec left")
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
            string btnLabel = !selUnlocked ? Tr("LOCKED") : (selCleared ? Tr("REPLAY") : Tr("DEPLOY"));
            SetTexts(deployLabelTexts, btnLabel);
            if (deployPlayIcon != null) deployPlayIcon.SetActive(selUnlocked);
            if (deployLockIcon != null) deployLockIcon.SetActive(!selUnlocked);
        }

        // ===================== REFRESH: DAILY POPUP =====================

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
                    if (dailyStreakSegs[i] != null)
                        dailyStreakSegs[i].color = i < claimedCount ? ColHazard : ColSegOff;
            }

            bool canClickMain = canClaim || (uiManager.DailyTestMode && curDay > 7);
            if (dailyMainClaimBtn != null) dailyMainClaimBtn.interactable = canClickMain;
            if (dailyMainClaimBtnImage != null)
            {
                Sprite sp = canClickMain ? btnGreenNormalSprite : btnDarkDisabledSprite;
                if (sp != null) dailyMainClaimBtnImage.sprite = sp;
            }
            string mainLbl;
            if (curDay > 7) mainLbl = Tr("ALL 7 DAYS CLAIMED!");
            else if (!canClaim) mainLbl = Tr("COME BACK TOMORROW");
            else mainLbl = curDay == 7 ? Tr("OPEN MYSTERY CHEST") : TrF("CLAIM DAY {0}", curDay);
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
                    if (c.subText != null) c.subText.color = locked ? new Color(0.48f, 0.48f, 0.50f, 1f) : ColSoftText;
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
                int d = Mathf.Clamp(uiManager.CurrentDailyDay, 1, 7);
                dailyCountdownText.text = TrF("Day {0} ready to claim!", d);
                return;
            }
            TimeSpan left = DateTime.Today.AddDays(1) - DateTime.Now;
            dailyCountdownText.text = TrF("Next reward in {0}", $"{(int)left.TotalHours:00}h {left.Minutes:00}m");
        }

        // ===================== REFRESH: PROFILE POPUP =====================

        private void RefreshProfilePopup()
        {
            if (uiManager == null) return;
            bool isOv = _profileTab == 0;
            if (tabOverviewImage != null) tabOverviewImage.sprite = isOv ? tabActiveSprite : tabInactiveSprite;
            if (tabAboutImage != null) tabAboutImage.sprite = isOv ? tabInactiveSprite : tabActiveSprite;
            if (tabOverviewText != null) tabOverviewText.color = isOv ? Color.white : ColMuted;
            if (tabAboutText != null) tabAboutText.color = isOv ? ColMuted : Color.white;
            if (profileOverviewGroup != null) profileOverviewGroup.SetActive(isOv);
            if (profileAboutGroup != null) profileAboutGroup.SetActive(!isOv);

            if (isOv) RefreshProfileOverview();
            else RefreshProfileAbout();
        }

        private void RefreshProfileOverview()
        {
            int stars = uiManager.TotalStarsEarned;
            int cleared = uiManager.TotalMissionsCleared;

            if (profileCardBgImage != null && profileBgSprites != null && _selectedBgIndex < profileBgSprites.Length)
                profileCardBgImage.sprite = profileBgSprites[_selectedBgIndex];
            if (profileCardBgTint != null && _selectedBgIndex < ProfileBgTints.Length)
                profileCardBgTint.color = ProfileBgTints[_selectedBgIndex];

            if (profileCardStarsText != null) profileCardStarsText.text = TrF("{0} / 15 STARS", stars);
            if (profileCardMissionsText != null) profileCardMissionsText.text = TrF("{0} / 5 MISSIONS", cleared);

            int ownedHeroes = 0;
            if (collectionHeroSlots != null)
            {
                for (int i = 0; i < collectionHeroSlots.Length; i++)
                {
                    var slot = collectionHeroSlots[i];
                    if (slot == null) continue;
                    bool owned = uiManager.IsHeroOwned(i);
                    bool eq = uiManager.SelectedHeroIndex == i;
                    if (owned) ownedHeroes++;
                    Sprite sp = owned ? uiManager.GetHeroArtSprite(i) : uiManager.GetHeroLockedSprite();
                    if (slot.artImage != null && sp != null)
                    {
                        slot.artImage.sprite = sp;
                        slot.artImage.color = new Color(1f, 1f, 1f, owned ? 1f : 0.5f);
                    }
                    if (slot.lockIcon != null) slot.lockIcon.SetActive(!owned);
                    if (slot.nameText != null) slot.nameText.color = owned ? Color.white : ColMuted;
                    if (slot.borderImage != null) slot.borderImage.color = eq ? ColToxic : ColInk;
                    if (slot.checkBadge != null) slot.checkBadge.SetActive(eq);
                    if (slot.equippedTag != null) slot.equippedTag.SetActive(eq);
                    if (slot.equipButtonObj != null) slot.equipButtonObj.SetActive(owned && !eq);
                    if (slot.priceChip != null) slot.priceChip.SetActive(!owned);
                }
            }
            if (collectionHeroesCountText != null) collectionHeroesCountText.text = $"{ownedHeroes} / 3";

            int ownedGuns = 0;
            if (collectionGunSlots != null)
            {
                for (int i = 0; i < collectionGunSlots.Length; i++)
                {
                    var slot = collectionGunSlots[i];
                    if (slot == null) continue;
                    bool owned = uiManager.IsGunOwned(i);
                    bool eq = uiManager.ActiveGunIndex == i;
                    if (owned) ownedGuns++;
                    Sprite sp = owned
                        ? uiManager.GetGunSprite(i)
                        : (gunSilhouetteSprites != null && i < gunSilhouetteSprites.Length ? gunSilhouetteSprites[i] : uiManager.GetGunSprite(i));
                    if (slot.artImage != null && sp != null)
                    {
                        OutbreakUIManager.FitArt(slot.artImage, sp, 168f, 64f);
                        slot.artImage.color = new Color(1f, 1f, 1f, owned ? 1f : 0.5f);
                    }
                    if (slot.lockIcon != null) slot.lockIcon.SetActive(!owned);
                    if (slot.nameText != null) slot.nameText.color = owned ? Color.white : ColMuted;
                    if (slot.borderImage != null) slot.borderImage.color = eq ? ColToxic : ColInk;
                    if (slot.checkBadge != null) slot.checkBadge.SetActive(eq);
                    if (slot.equippedTag != null) slot.equippedTag.SetActive(eq);
                    if (slot.equipButtonObj != null) slot.equipButtonObj.SetActive(owned && !eq);
                    if (slot.priceChip != null) slot.priceChip.SetActive(!owned);
                    if (slot.priceText != null && !owned)
                        slot.priceText.text = i == 1 ? Tr("DAY 7 CHEST") : uiManager.ButcherPrice.ToString("N0").Replace(',', '.');
                }
            }
            if (collectionGunsCountText != null) collectionGunsCountText.text = $"{ownedGuns} / 3";

            if (statStarsText != null) statStarsText.text = $"{stars} / 15";
            if (statMissionsText != null) statMissionsText.text = $"{cleared} / 5";
            if (statKillsText != null) statKillsText.text = uiManager.TotalZombiesKilled.ToString();
            if (statCashText != null) statCashText.text = uiManager.TotalCashEarned.ToString();
            if (statTimeText != null)
            {
                int totalSec = Mathf.FloorToInt(uiManager.TotalPlaySeconds);
                statTimeText.text = totalSec >= 60 ? $"{totalSec / 60}m {totalSec % 60:00}s" : $"{totalSec}s";
            }
        }

        private void RefreshBgPicker()
        {
            if (uiManager == null || bgOptions == null) return;
            int stars = uiManager.TotalStarsEarned;
            if (bgPickerStarsText != null) bgPickerStarsText.text = $"{stars} / 15";
            for (int i = 0; i < bgOptions.Length && i < ProfileBgStarsRequired.Length; i++)
            {
                var opt = bgOptions[i];
                if (opt == null) continue;
                int need = ProfileBgStarsRequired[i];
                bool locked = stars < need;
                bool sel = i == _pendingBgIndex;
                if (opt.borderImage != null) opt.borderImage.color = sel ? ColGold : ColInk;
                if (opt.selectedTag != null) opt.selectedTag.SetActive(sel);
                if (opt.lockedOverlay != null) opt.lockedOverlay.SetActive(locked);
                if (opt.nameText != null) opt.nameText.color = locked ? ColMuted : Color.white;
                if (opt.needText != null)
                {
                    opt.needText.text = need == 0 ? Tr("FREE") : need.ToString();
                    opt.needText.color = need == 0 ? ColGreen : (locked ? ColDanger : ColGold);
                }
                if (opt.needStarIcon != null)
                {
                    opt.needStarIcon.gameObject.SetActive(need > 0);
                    if (need > 0) opt.needStarIcon.sprite = locked ? starEmptySprite : starFilledSprite;
                }
            }
        }

        private void RefreshProfileAbout()
        {
            int idx = Mathf.Clamp(_selectedMemberIndex, 0, MemberFullNames.Length - 1);
            if (teamMemberCards != null)
            {
                for (int i = 0; i < teamMemberCards.Length; i++)
                {
                    if (teamMemberCards[i] == null) continue;
                    bool sel = i == idx;
                    if (teamMemberCards[i].borderImage != null) teamMemberCards[i].borderImage.color = sel ? ColGold : ColInk;
                    if (teamMemberCards[i].pointerTriangle != null) teamMemberCards[i].pointerTriangle.SetActive(sel);
                }
            }
            if (memberIndexText != null) memberIndexText.text = $"{idx + 1} / 4";
            if (memberFullNameText != null) memberFullNameText.text = MemberFullNames[idx];

            string[] roles = MemberRoles[idx];
            Color[] rCols = MemberRoleColors[idx];
            if (memberRoleTagObjs != null)
            {
                for (int i = 0; i < memberRoleTagObjs.Length; i++)
                {
                    bool show = i < roles.Length;
                    if (memberRoleTagObjs[i] != null) memberRoleTagObjs[i].SetActive(show);
                    if (!show) continue;
                    if (memberRoleTagTexts != null && i < memberRoleTagTexts.Length && memberRoleTagTexts[i] != null)
                    {
                        memberRoleTagTexts[i].text = Tr(roles[i]);
                        bool isYellow = rCols[i].r > 0.85f && rCols[i].g > 0.65f;
                        memberRoleTagTexts[i].color = isYellow ? ColInk : Color.white;
                    }
                    if (memberRoleTagImages != null && i < memberRoleTagImages.Length && memberRoleTagImages[i] != null)
                        memberRoleTagImages[i].color = rCols[i];
                }
            }

            string[] jobs = MemberJobdesks[idx];
            if (memberJobTexts != null)
            {
                for (int i = 0; i < memberJobTexts.Length; i++)
                {
                    if (memberJobTexts[i] == null) continue;
                    bool has = i < jobs.Length && !string.IsNullOrEmpty(jobs[i]);
                    if (memberJobTexts[i].transform.parent != null)
                        memberJobTexts[i].transform.parent.gameObject.SetActive(has);
                    if (has) memberJobTexts[i].text = Tr(jobs[i]);
                }
            }
        }

        // ===================== REFRESH: SURVIVAL GUIDE =====================

        private void RefreshGuidePopup()
        {
            if (uiManager == null) return;

            int activeNav = _guidePage switch
            {
                GuideV13Page.Home => 0,
                GuideV13Page.HowToPlay => 1,
                GuideV13Page.Missions => 2,
                GuideV13Page.HeroesGrid => 3,
                GuideV13Page.HeroesDetail => 3,
                GuideV13Page.GunsGrid => 4,
                GuideV13Page.GunsDetail => 4,
                GuideV13Page.Medkit => 5,
                GuideV13Page.AmmoBox => 6,
                _ => 0
            };

            if (guideNavImages != null)
            {
                bool hasSprites = guideNavActiveSprite != null && guideNavInactiveSprite != null;
                for (int i = 0; i < guideNavImages.Length; i++)
                {
                    bool on = i == activeNav;
                    if (guideNavImages[i] != null)
                    {
                        if (hasSprites)
                        {
                            guideNavImages[i].sprite = on ? guideNavActiveSprite : guideNavInactiveSprite;
                            guideNavImages[i].color = Color.white;
                        }
                        else
                        {
                            guideNavImages[i].color = on ? ColRed : ColDarkBtn;
                        }
                    }
                    if (guideNavTexts != null && i < guideNavTexts.Length && guideNavTexts[i] != null)
                        guideNavTexts[i].color = on ? Color.white : ColSoftText;
                    if (guideNavActiveStrips != null && i < guideNavActiveStrips.Length && guideNavActiveStrips[i] != null)
                        guideNavActiveStrips[i].SetActive(!hasSprites && on);
                }
            }

            if (guidePagePanels != null)
            {
                int pageIdx = (int)_guidePage;
                for (int i = 0; i < guidePagePanels.Length; i++)
                    if (guidePagePanels[i] != null) guidePagePanels[i].SetActive(i == pageIdx);
            }

            string title = _guidePage switch
            {
                GuideV13Page.Home => Tr("SURVIVAL GUIDE"),
                GuideV13Page.HowToPlay => Tr("HOW TO PLAY"),
                GuideV13Page.Missions => Tr("MISSIONS & STARS"),
                GuideV13Page.HeroesGrid => Tr("HEROES"),
                GuideV13Page.GunsGrid => Tr("GUNS"),
                GuideV13Page.Medkit => "MEDKIT",
                GuideV13Page.AmmoBox => Tr("AMMO BOX"),
                GuideV13Page.HeroesDetail => OutbreakUIManager.GetHeroName(_guideHeroDetailIdx),
                GuideV13Page.GunsDetail => OutbreakUIManager.GetGunName(_guideGunDetailIdx),
                _ => Tr("SURVIVAL GUIDE")
            };
            string sub = _guidePage switch
            {
                GuideV13Page.Home => Tr("Everything you need to stay alive"),
                GuideV13Page.HeroesGrid => Tr("3 heroes  •  click a card for details"),
                GuideV13Page.GunsGrid => Tr("3 guns  •  click a card for details"),
                GuideV13Page.Medkit => Tr("ITEM"),
                GuideV13Page.AmmoBox => Tr("ITEM"),
                GuideV13Page.HeroesDetail => Tr("HEROES"),
                GuideV13Page.GunsDetail => Tr("GUNS"),
                _ => string.Empty
            };

            SetTexts(guidePageTitleTexts, title);
            if (guidePageSubText != null) guidePageSubText.text = sub;
            bool showBack = _guidePage != GuideV13Page.Home;
            if (guideBackBtnObj != null) guideBackBtnObj.SetActive(showBack);
            if (guideBackBtnText != null)
                guideBackBtnText.text = (_guidePage == GuideV13Page.HeroesDetail || _guidePage == GuideV13Page.GunsDetail) ? Tr("BACK") : Tr("HOME");

            if (_guidePage == GuideV13Page.HeroesGrid) RefreshGuideHeroGrid();
            else if (_guidePage == GuideV13Page.GunsGrid) RefreshGuideGunGrid();
            else if (_guidePage == GuideV13Page.HeroesDetail) RefreshGuideHeroDetail();
            else if (_guidePage == GuideV13Page.GunsDetail) RefreshGuideGunDetail();
        }

        private void RefreshGuideHeroGrid()
        {
            PaintFilterChips(heroFilter1Images, heroFilter1Texts, _heroFilterOwn);
            PaintFilterChips(heroFilter2Images, heroFilter2Texts, _heroFilterRole);
            if (heroGridCards == null || uiManager == null) return;

            for (int i = 0; i < heroGridCards.Length; i++)
            {
                var card = heroGridCards[i];
                if (card == null || card.root == null) continue;
                bool owned = uiManager.IsHeroOwned(i);
                bool eq = uiManager.SelectedHeroIndex == i;
                bool passOwn = _heroFilterOwn == 0 || (_heroFilterOwn == 1 && owned) || (_heroFilterOwn == 2 && !owned);
                bool passRole = _heroFilterRole == 0 || (_heroFilterRole == i + 1);
                card.root.SetActive(passOwn && passRole);
                if (!passOwn || !passRole) continue;

                if (card.frameImage != null) card.frameImage.color = owned ? HeroColors[i] : new Color(0.33f, 0.33f, 0.36f, 1f);
                Sprite sp = owned ? uiManager.GetHeroArtSprite(i) : uiManager.GetHeroLockedSprite();
                if (card.artImage != null && sp != null)
                {
                    card.artImage.sprite = sp;
                    card.artImage.color = new Color(1f, 1f, 1f, owned ? 1f : 0.5f);
                }
                if (card.lockIcon != null) card.lockIcon.SetActive(!owned);
                if (card.checkBadge != null) card.checkBadge.SetActive(eq);
                if (card.priceChip != null) card.priceChip.SetActive(!owned);
                if (card.nameText != null) card.nameText.color = owned ? Color.white : ColMuted;
            }
        }

        private void RefreshGuideGunGrid()
        {
            PaintFilterChips(gunFilter1Images, gunFilter1Texts, _gunFilterOwn);
            PaintFilterChips(gunFilter2Images, gunFilter2Texts, _gunFilterType);
            if (gunGridCards == null || uiManager == null) return;

            for (int i = 0; i < gunGridCards.Length; i++)
            {
                var card = gunGridCards[i];
                if (card == null || card.root == null) continue;
                bool owned = uiManager.IsGunOwned(i);
                bool eq = uiManager.ActiveGunIndex == i;
                bool passOwn = _gunFilterOwn == 0 || (_gunFilterOwn == 1 && owned) || (_gunFilterOwn == 2 && !owned);
                bool passType = _gunFilterType == 0 || (_gunFilterType == i + 1);
                card.root.SetActive(passOwn && passType);
                if (!passOwn || !passType) continue;

                if (card.frameImage != null) card.frameImage.color = owned ? GunColors[i] : new Color(0.33f, 0.33f, 0.36f, 1f);
                Sprite sp = owned
                    ? uiManager.GetGunSprite(i)
                    : (gunSilhouetteSprites != null && i < gunSilhouetteSprites.Length ? gunSilhouetteSprites[i] : uiManager.GetGunSprite(i));
                if (card.artImage != null && sp != null)
                {
                    OutbreakUIManager.FitArt(card.artImage, sp, 184f, 130f);
                    card.artImage.color = new Color(1f, 1f, 1f, owned ? 1f : 0.5f);
                }
                if (card.lockIcon != null) card.lockIcon.SetActive(!owned);
                if (card.checkBadge != null) card.checkBadge.SetActive(eq);
                if (card.priceChip != null) card.priceChip.SetActive(!owned);
                if (card.priceText != null && !owned)
                    card.priceText.text = i == 1 ? Tr("DAY 7 CHEST") : uiManager.ButcherPrice.ToString("N0").Replace(',', '.');
                if (card.nameText != null) card.nameText.color = owned ? Color.white : ColMuted;
            }
        }

        private void RefreshGuideHeroDetail()
        {
            int h = Mathf.Clamp(_guideHeroDetailIdx, 0, 2);
            bool eq = uiManager.SelectedHeroIndex == h;
            Sprite sp = uiManager.GetHeroArtSprite(h);
            if (heroDetailArtImage != null && sp != null) heroDetailArtImage.sprite = sp;
            SetTexts(heroDetailNameTexts, OutbreakUIManager.GetHeroName(h));
            if (heroDetailTag1Text != null) heroDetailTag1Text.text = Tr(HeroRoleLabels[h]);
            if (heroDetailTag2Text != null) heroDetailTag2Text.text = Tr(eq ? "EQUIPPED" : "OWNED");
            if (heroDetailTag2Bg != null) heroDetailTag2Bg.color = eq ? ColToxic : ColHazard;
            if (heroDetailAboutText != null) heroDetailAboutText.text = HeroAboutTexts[h];

            int[] vals = { OutbreakUIManager.GetHeroHp(h), OutbreakUIManager.GetHeroAtk(h), OutbreakUIManager.GetHeroSpd(h) };
            int[] maxs = { 200, 100, 300 };
            Color[] cols = { new Color(0.898f, 0.224f, 0.208f, 1f), new Color(1f, 0.561f, 0f, 1f), ColHazard };
            FillDetailStatRows(heroDetailStatRows, vals, new[] { vals[0].ToString(), vals[1].ToString(), vals[2].ToString() }, maxs, cols);

            for (int i = 0; i < 3; i++)
            {
                bool rowEq = uiManager.SelectedHeroIndex == i;
                if (heroDetailRosterBorders != null && i < heroDetailRosterBorders.Length && heroDetailRosterBorders[i] != null)
                    heroDetailRosterBorders[i].color = i == h ? ColGold : ColInk;
                if (heroDetailRosterStatusTexts != null && i < heroDetailRosterStatusTexts.Length && heroDetailRosterStatusTexts[i] != null)
                {
                    heroDetailRosterStatusTexts[i].text = Tr(rowEq ? "EQUIPPED" : "OWNED");
                    heroDetailRosterStatusTexts[i].color = rowEq ? Color.white : ColInk;
                }
                if (heroDetailRosterStatusBgs != null && i < heroDetailRosterStatusBgs.Length && heroDetailRosterStatusBgs[i] != null)
                    heroDetailRosterStatusBgs[i].color = rowEq ? ColToxic : ColHazard;
            }
        }

        private void RefreshGuideGunDetail()
        {
            int g = Mathf.Clamp(_guideGunDetailIdx, 0, 2);
            bool owned = uiManager.IsGunOwned(g);
            bool eq = uiManager.ActiveGunIndex == g;
            Sprite sp = uiManager.GetGunSprite(g);
            if (gunDetailArtImage != null && sp != null) OutbreakUIManager.FitArt(gunDetailArtImage, sp, 320f, 180f);
            SetTexts(gunDetailNameTexts, OutbreakUIManager.GetGunName(g));
            if (gunDetailTag1Text != null) gunDetailTag1Text.text = Tr(GunTypeLabels[g]);
            if (gunDetailTag2Text != null) gunDetailTag2Text.text = eq ? Tr("EQUIPPED") : (owned ? Tr("OWNED") : Tr("LOCKED"));
            if (gunDetailTag2Bg != null) gunDetailTag2Bg.color = eq ? ColToxic : (owned ? ColHazard : ColDarkBtn);
            if (gunDetailAboutText != null) gunDetailAboutText.text = GunAboutTexts[g];

            int[] vals = { OutbreakUIManager.GetGunDmgValue(g), OutbreakUIManager.GetGunAmmoValue(g), OutbreakUIManager.GetGunFireRateValue(g) };
            string[] lbls = { OutbreakUIManager.GetGunDmgLabel(g), vals[1].ToString(), vals[2].ToString() };
            int[] maxs = { 100, 100, 500 };
            Color[] cols = { new Color(1f, 0.561f, 0f, 1f), ColHazard, new Color(0.486f, 0.710f, 0.094f, 1f) };
            FillDetailStatRows(gunDetailStatRows, vals, lbls, maxs, cols);

            for (int i = 0; i < 3; i++)
            {
                bool rowOwned = uiManager.IsGunOwned(i);
                bool rowEq = uiManager.ActiveGunIndex == i;
                if (gunDetailRosterBorders != null && i < gunDetailRosterBorders.Length && gunDetailRosterBorders[i] != null)
                    gunDetailRosterBorders[i].color = i == g ? ColGold : ColInk;
                if (gunDetailRosterStatusTexts != null && i < gunDetailRosterStatusTexts.Length && gunDetailRosterStatusTexts[i] != null)
                {
                    gunDetailRosterStatusTexts[i].text = rowEq
                        ? Tr("EQUIPPED")
                        : (rowOwned ? Tr("OWNED") : (i == 1 ? Tr("DAY 7 CHEST") : uiManager.ButcherPrice.ToString("N0").Replace(',', '.')));
                    gunDetailRosterStatusTexts[i].color = rowEq ? Color.white : (rowOwned ? ColInk : ColGold);
                }
                if (gunDetailRosterStatusBgs != null && i < gunDetailRosterStatusBgs.Length && gunDetailRosterStatusBgs[i] != null)
                    gunDetailRosterStatusBgs[i].color = rowEq ? ColToxic : (rowOwned ? ColHazard : ColDarkBtn);
            }
        }

        private static void PaintFilterChips(Image[] imgs, TextMeshProUGUI[] txts, int activeIdx)
        {
            if (imgs == null) return;
            for (int i = 0; i < imgs.Length; i++)
            {
                bool on = i == activeIdx;
                if (imgs[i] != null) imgs[i].color = on ? ColRed : ColDarkBtn;
                if (txts != null && i < txts.Length && txts[i] != null) txts[i].color = on ? Color.white : ColSoftText;
            }
        }

        private static void FillDetailStatRows(GuideStatRowV13[] rows, int[] vals, string[] labels, int[] maxs, Color[] cols)
        {
            if (rows == null) return;
            for (int r = 0; r < rows.Length && r < vals.Length; r++)
            {
                var row = rows[r];
                if (row == null) continue;
                if (row.valueText != null) row.valueText.text = labels[r];
                if (row.segments == null || row.segments.Length == 0) continue;
                int lit = Mathf.Clamp(Mathf.RoundToInt((vals[r] / (float)Mathf.Max(1, maxs[r])) * row.segments.Length), 0, row.segments.Length);
                for (int s = 0; s < row.segments.Length; s++)
                    if (row.segments[s] != null)
                        row.segments[s].color = s < lit ? cols[r] : ColSegOff;
            }
        }

        private static void SetTexts(TextMeshProUGUI[] arr, string val)
        {
            if (arr == null) return;
            foreach (var t in arr) if (t != null) t.text = val;
        }

        private static bool GetKeyDown(KeyCode key)
        {
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb == null) return false;
            return key switch
            {
                KeyCode.Escape => kb.escapeKey.wasPressedThisFrame,
                KeyCode.P => kb.pKey.wasPressedThisFrame,
                KeyCode.H => kb.hKey.wasPressedThisFrame,
                KeyCode.G => kb.gKey.wasPressedThisFrame,
                KeyCode.R => kb.rKey.wasPressedThisFrame,
                KeyCode.B => kb.bKey.wasPressedThisFrame,
                KeyCode.F1 => kb.f1Key.wasPressedThisFrame,
                _ => false
            };
#else
            return Input.GetKeyDown(key);
#endif
        }
    }
}
