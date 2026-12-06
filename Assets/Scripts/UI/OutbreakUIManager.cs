using System;
using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static Outbreak.UI.OutbreakLocalization;

namespace Outbreak.UI
{
    public enum ScreenType
    {
        Splash,
        Loading,
        MainMenu,
        Heroes,
        Guns,
        HowToPlay,
        About,
        Settings,
        TopUp,
        Shop,
        DailyReward,
        GameplayHUD,
        MissionLoading
    }

    public enum StartProfile
    {
        FreshStart, // every tester starts from zero (there is no save system on purpose)
        AllUnlocked // demo: every mission, gun and daily reward already unlocked
    }

    public enum ModalType
    {
        None,
        Pause,
        Win,
        Lose,
        ConfirmBuy,
        NotEnoughCash,
        PurchaseSuccess,
        ConfirmQuit,
        UnlockSuccess,
        Revive,
        QuitGame,
        Tutorial
    }

    public enum ToastKind
    {
        Success,
        Warning,
        Info,
        Danger
    }

    // All Sprite Swap sprites of one button colour, so a button can change colour with its states intact
    [Serializable]
    public class ButtonSkin
    {
        public Sprite normal;
        public Sprite hover;
        public Sprite pressed;
        public Sprite disabled;

        public void ApplyTo(Button button)
        {
            if (button == null) return;
            if (normal != null && button.image != null) button.image.sprite = normal;
            button.spriteState = new SpriteState
            {
                highlightedSprite = hover,
                selectedSprite = hover,
                pressedSprite = pressed,
                disabledSprite = disabled
            };
        }
    }

    // One row of the Heroes / Guns list
    [Serializable]
    public class ItemSlotUI
    {
        public GameObject lockedVisuals;
        public GameObject unlockedVisuals;
        public Image strip;
        public GameObject check;
        public GameObject focusBorder;
        public TextMeshProUGUI[] priceTexts;
    }

    // The Heroes and Guns screens share one layout
    [Serializable]
    public class ItemScreenUI
    {
        public TextMeshProUGUI[] nameTexts;
        public OutbreakButton tagBadge;
        public GameObject lockedTag;
        public Image namePlate;
        public Image previewArt;
        public GameObject previewLock;
        public TextMeshProUGUI[] statValues;
        public Image[] statFills;
        public TextMeshProUGUI hintText;
        public OutbreakButton actionButton;
        public GameObject actionCheck;
        public GameObject unlockContent;
        public TextMeshProUGUI[] unlockPriceTexts;
        public ItemSlotUI[] slots;
    }

    [Serializable]
    public class ShopCardUI
    {
        public int itemIndex;
        public string itemName;
        public string subtitle;
        public string descLine1;
        public string descLine2;
        public string effectText;
        public int unitPrice;
        public int rewardKind; // 0 = Medkit, 1 = Ammo, 2 = Revive
        public int rewardAmount;
        public Sprite artSprite;
        public GameObject selectedBorder;
        public GameObject notEnoughCashLabel;
        public Image glowImage;
        public Sprite yellowGlowSprite;
        public Sprite redGlowSprite;
        public Image priceButtonImage;
        public Sprite greenBtnSprite;
        public Sprite darkBtnSprite;
        public TextMeshProUGUI[] priceTexts;
    }

    [Serializable]
    public class DailyCardUI
    {
        public int dayNumber;
        public string amountLabel;
        public string subLabel;
        public int rewardKind; // 0 = Cash, 1 = Medkit, 2 = Ammo, 3 = MysteryGunChest
        public int rewardAmount;
        public Sprite artSprite;
        public Image headImage;
        public Sprite headClaimedSprite;
        public Sprite headTodaySprite;
        public Sprite headUpcomingSprite;
        public Sprite headBonusSprite;
        public TextMeshProUGUI[] dayTitleTexts;
        public TextMeshProUGUI[] amountTexts;
        public GameObject claimedOverlay;
        public GameObject todayBorder;
        public GameObject todayBadge;
    }

    [Serializable]
    public class MissionPinUI
    {
        public int missionNumber;
        public string difficulty;
        public Sprite badgeSprite;
        public string objectiveText;
        public string conditionText;
        public string hudProgressText;
        public string winProgressText;
        public string loseProgressText;
        public int timeSeconds;
        public int rewardCash;
        public GameObject playGlow;
        public GameObject lockOverlay;
        public Image hexImage;
        public Sprite hexSprite;
        public Sprite hexLockedSprite;
        public Image weaponImage;
        public GameObject clearedCheck;
        public GameObject starsGroup;
        public Image starsImage;
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI difficultyText;
        public Color difficultyColor;
    }

    // One card of the v9.2 Main Menu mission carousel
    [Serializable]
    public class MissionCarouselCardUI
    {
        public int missionNumber;
        public RectTransform root;
        public GameObject selectedFrame;
        public Image mapImage;
        public Image badgeImage;
        public Image diffTagImage;
        public Sprite diffSprite;
        public Sprite diffLockedSprite;
        public TextMeshProUGUI[] titleTexts;
        public TextMeshProUGUI diffText;
        public TextMeshProUGUI zoneText;
        public GameObject lockedGroup;
        public TextMeshProUGUI lockedReqText;
        public GameObject unlockedGroup;
        public TextMeshProUGUI objLabelText;
        public TextMeshProUGUI objValueText;
        public TextMeshProUGUI rewardValueText;
        public GameObject clearedStamp;
        public GameObject starsGroup;
        public Image[] starImages;
        public TextMeshProUGUI timeLimitText;
        public GameObject nextTag;
        public GameObject replayTag;
    }

    // Complete v9.2 Main Menu carousel + bottom loadout bar + map toggle
    [Serializable]
    public class MainMenuV9UI
    {
        public GameObject carouselView;
        public GameObject mapView;
        public TextMeshProUGUI[] headerTitleTexts;
        public TextMeshProUGUI headerProgressText;
        public MissionCarouselCardUI[] cards;
        public RectTransform allClearedCard;
        public TextMeshProUGUI allClearedStarsText;
        public Button prevButton;
        public Button nextButton;
        public Image prevButtonImage;
        public Image nextButtonImage;
        public Sprite arrowLeftSprite;
        public Sprite arrowRightSprite;
        public Sprite arrowDisabledSprite;
        public Sprite starFilledSprite;
        public Sprite starEmptySprite;

        // Bottom bar: Hero plate + Gun plate + Daily alert + Slanted PLAY
        public TextMeshProUGUI[] barHeroNameTexts;
        public Image[] barHeroHpSegs;
        public Image[] barHeroAtkSegs;
        public Image[] barHeroSpdSegs;
        public TextMeshProUGUI barHeroHpVal;
        public TextMeshProUGUI barHeroAtkVal;
        public TextMeshProUGUI barHeroSpdVal;
        public Sprite statSegOnSprite;
        public Sprite statSegOffSprite;

        public Image barGunArt;
        public TextMeshProUGUI[] barGunNameTexts;
        public TextMeshProUGUI barGunDmgVal;
        public TextMeshProUGUI barGunAmmoVal;

        public GameObject barDailyAlertBadge;

        public TextMeshProUGUI playTabMissionText;
        public Image playTabDiffBg;
        public TextMeshProUGUI playTabDiffText;
        public TextMeshProUGUI playTabStatusText;
        public Button playButton;
        public TextMeshProUGUI[] playButtonTexts;
        public GameObject playIconObj;
        public GameObject playChevronObj;
    }

    /// <summary>
    /// Master UI Manager for Outbreak 2D Zombie Survival.
    /// Manages full screens, pop-up modals, cash economy, sequential mission unlock progression,
    /// functional Settings (Sound, Music, HD Graphic, Vibration, Language), and procedural audio.
    /// </summary>
    public class OutbreakUIManager : MonoBehaviour
    {
        public static OutbreakUIManager Instance { get; private set; }

        [Header("Screens")]
        [SerializeField] private GameObject splashScreen;
        [SerializeField] private GameObject loadingScreen;
        [SerializeField] private GameObject mainMenuScreen;
        [SerializeField] private GameObject heroesScreen;
        [SerializeField] private GameObject gunsScreen;
        [SerializeField] private GameObject howToPlayScreen;
        [SerializeField] private GameObject aboutScreen;
        [SerializeField] private GameObject settingsScreen;
        [SerializeField] private GameObject topUpScreen;
        [SerializeField] private GameObject shopScreen;
        [SerializeField] private GameObject dailyRewardScreen;
        [SerializeField] private GameObject gameplayHUD;
        [SerializeField] private GameObject missionLoadingScreen;

        [Header("Modals & Popups")]
        [SerializeField] private GameObject modalOverlay;
        [SerializeField] private GameObject pauseModal;
        [SerializeField] private GameObject winModal;
        [SerializeField] private GameObject loseModal;
        [SerializeField] private GameObject confirmBuyPopup;
        [SerializeField] private GameObject notEnoughCashPopup;
        [SerializeField] private GameObject purchaseSuccessPopup;
        [SerializeField] private GameObject confirmQuitPopup;
        [SerializeField] private GameObject unlockSuccessPopup;
        [SerializeField] private GameObject revivePopup;
        [SerializeField] private GameObject quitGamePopup;
        [SerializeField] private OutbreakTutorialOverlay tutorialOverlay;

        [Header("Popup Dynamic UI References (build5.py)")]
        [SerializeField] private Image confirmBuyArtImage;
        [SerializeField] private TextMeshProUGUI[] confirmBuyNameTexts;
        [SerializeField] private TextMeshProUGUI confirmBuySubText;
        [SerializeField] private TextMeshProUGUI[] confirmBuyPriceTexts;
        [SerializeField] private TextMeshProUGUI notEnoughMsgText;
        [SerializeField] private Image[] notEnoughSegImages;
        [SerializeField] private TextMeshProUGUI notEnoughYourCashText;
        [SerializeField] private TextMeshProUGUI notEnoughPriceText;
        [SerializeField] private TextMeshProUGUI[] purchaseSuccessTitleTexts;
        [SerializeField] private Image purchaseSuccessArtImage;
        [SerializeField] private TextMeshProUGUI[] purchaseSuccessItemTexts;
        [SerializeField] private TextMeshProUGUI purchaseSuccessSubText;
        [SerializeField] private Image unlockSuccessArtImage;
        [SerializeField] private TextMeshProUGUI[] unlockSuccessNameTexts;
        [SerializeField] private TextMeshProUGUI reviveHaveText;
        [SerializeField] private TextMeshProUGUI[] reviveCountdownTexts;
        [SerializeField] private Image reviveRingImage;
        [SerializeField] private float reviveSeconds = 5f;

        [Header("Toast")]
        [SerializeField] private RectTransform toastRoot;
        [SerializeField] private Image toastCircle;
        [SerializeField] private TextMeshProUGUI toastGlyph;
        [SerializeField] private TextMeshProUGUI[] toastTitleTexts;
        [SerializeField] private TextMeshProUGUI toastLineText;
        [SerializeField] private GameObject toastCheck;
        [SerializeField] private float toastSeconds = 2.5f;

        [Header("Flow")]
        [SerializeField] private ScreenType startScreen = ScreenType.Splash;
        [SerializeField] private float splashDuration = 2.5f;

        [Header("Test & Demo (set from Outbreak UI Studio)")]
        [SerializeField] private StartProfile startProfile = StartProfile.FreshStart;
        [SerializeField] private bool dailyTestMode = false; // true = daily rewards can be claimed back-to-back
        [SerializeField] private GameLanguage startLanguage = GameLanguage.English;

        [Header("Shared UI Elements")]
        [SerializeField] private TextMeshProUGUI[] moneyTexts;

        [Header("Mission Selection & Lock Progression")]
        [SerializeField] private int maxUnlockedMission = 1;
        [SerializeField, Range(0f, 1f)] private float replayRewardRate = 0.3f; // share of the reward paid for replaying a cleared mission
        [SerializeField] private MissionPinUI[] missionPins;
        [SerializeField] private TextMeshProUGUI[] missionTitleTexts;
        [SerializeField] private OutbreakButton missionDifficultyBadge;
        [SerializeField] private Image missionDifficultyBadgeImage;
        [SerializeField] private TextMeshProUGUI[] missionObjectiveTexts;
        [SerializeField] private TextMeshProUGUI[] missionTimeTexts;
        [SerializeField] private TextMeshProUGUI[] missionRewardTexts;
        [SerializeField] private OutbreakButton missionCardPlayButton;
        [SerializeField] private Button missionCardPlayBtnComponent;
        [SerializeField] private GameObject missionLockedDim;
        [SerializeField] private GameObject missionLockedHint;
        [SerializeField] private TextMeshProUGUI missionLockedHintText;
        [SerializeField] private Sprite[] pinStarSprites; // index = stars - 1
        [SerializeField] private Image mainMenuGunArt;

        [Header("Main Menu v9.2 (Mission Carousel + Bottom Loadout Bar)")]
        [SerializeField] private MainMenuV9UI mainMenuV9;

        [Header("Main Menu v13 (Lobby + 5 Popups Controller)")]
        [SerializeField] private OutbreakMenuV13Controller menuV13;

        [Header("Gameplay & Modal Dynamic Mission Texts")]
        [SerializeField] private TextMeshProUGUI[] hudObjectiveTitleTexts;
        [SerializeField] private TextMeshProUGUI[] hudObjectiveCountTexts;
        [SerializeField] private TextMeshProUGUI[] hudTimerTexts;
        [SerializeField] private GameObject hudObjectivePanel;
        [SerializeField] private GameObject hudTimerPill;
        [SerializeField] private TextMeshProUGUI[] winRewardTexts;
        [SerializeField] private TextMeshProUGUI[] loseObjectiveCountTexts;

        [Header("Victory & Defeat Results")]
        [SerializeField] private Image winStarsImage;
        [SerializeField] private Sprite[] winStarSprites; // index = stars - 1
        [SerializeField] private TextMeshProUGUI[] winTimeTexts;
        [SerializeField] private TextMeshProUGUI[] winHpTexts;
        [SerializeField] private TextMeshProUGUI[] winKillsTexts;
        [SerializeField] private GameObject winUnlockBanner;
        [SerializeField] private TextMeshProUGUI winUnlockText;
        [SerializeField] private TextMeshProUGUI[] loseReasonTexts;
        [SerializeField] private Image loseReasonIcon;
        [SerializeField] private Sprite loseReasonTimeSprite;
        [SerializeField] private Sprite loseReasonDeadSprite;
        [SerializeField] private Image loseProgressFill;
        [SerializeField] private TextMeshProUGUI loseTipText;

        [Header("Settings & Audio UI References")]
        [SerializeField] private OutbreakSwitch settingsFullscreenSwitch;
        [SerializeField] private OutbreakSwitch settingsHdSwitch;
        [SerializeField] private Image[] sfxVolumeSegments;
        [SerializeField] private Image[] musicVolumeSegments;
        [SerializeField] private Sprite volumeSegmentOnSprite;
        [SerializeField] private Sprite volumeSegmentOffSprite;
        [SerializeField] private OutbreakSwitch pauseSoundSwitch;
        [SerializeField] private OutbreakSwitch pauseMusicSwitch;
        [SerializeField] private Image settingsSoundIcon;
        [SerializeField] private Image pauseSoundIcon;
        [SerializeField] private Sprite soundOnChipSprite;
        [SerializeField] private Sprite soundOffChipSprite;
        [SerializeField] private TextMeshProUGUI languageLabelText;

        [Header("Shop UI References")]
        [SerializeField] private ShopCardUI[] shopCards;
        [SerializeField] private TextMeshProUGUI[] shopDetailTitleTexts;
        [SerializeField] private Image shopDetailArtImage;
        [SerializeField] private TextMeshProUGUI shopDetailDesc1Text;
        [SerializeField] private TextMeshProUGUI shopDetailDesc2Text;
        [SerializeField] private TextMeshProUGUI[] shopDetailEffectTexts;
        [SerializeField] private TextMeshProUGUI[] shopDetailOwnedTexts;
        [SerializeField] private TextMeshProUGUI shopDetailQtyText;
        [SerializeField] private TextMeshProUGUI[] shopDetailBuyPriceTexts;
        [SerializeField] private Image shopDetailBuyBtnImage;
        [SerializeField] private Sprite shopGreenBtnSprite;
        [SerializeField] private Sprite shopDarkBtnSprite;

        [Header("Daily Reward UI References")]
        [SerializeField] private DailyCardUI[] dailyCards;
        [SerializeField] private TextMeshProUGUI[] dailyStreakDayTexts;
        [SerializeField] private TextMeshProUGUI dailyStreakCountText;
        [SerializeField] private Image[] dailyStreakSegImages;
        [SerializeField] private Sprite dailySegOnSprite;
        [SerializeField] private Sprite dailySegOffSprite;
        [SerializeField] private TextMeshProUGUI[] dailyCountdownTexts;
        [SerializeField] private OutbreakButton dailyClaimButton;
        [SerializeField] private TextMeshProUGUI dailyBottomHintText;
        [SerializeField] private GameObject mainMenuDailyAlertBadge;

        [Header("Guns & Heroes Screens (shared layout)")]
        [SerializeField] private ItemScreenUI gunsUI;
        [SerializeField] private ItemScreenUI heroesUI;
        [SerializeField] private Sprite[] gunSprites; // 0 = LUCKY, 1 = HAZMAT, 2 = BUTCHER
        [SerializeField] private Sprite heroSprite;
        [SerializeField] private Sprite heroLockedSprite;
        [Tooltip("Full-body art per hero (0 ALEKK, 1 ERIKA, 2 HANK). A hero without art stays COMING SOON.")]
        [SerializeField] private Sprite[] heroArtSprites;
        [Tooltip("Images outside the Heroes screen that show the selected hero (main menu card, loading tile, runners).")]
        [SerializeField] private Image[] heroDisplayImages;
        [SerializeField] private TextMeshProUGUI[] heroDisplayNameTexts;
        [SerializeField] private Sprite namePlateOwnedSprite;
        [SerializeField] private Sprite namePlateLockedSprite;
        [SerializeField] private Sprite slotStripRedSprite;
        [SerializeField] private Sprite slotStripDarkSprite;
        [SerializeField] private ButtonSkin actionGreenSkin;
        [SerializeField] private ButtonSkin actionDarkSkin;
        [SerializeField] private int butcherPrice = 1500; // HAZMAT stays the Day 7 Daily Chest prize

        [Header("Top Up (payments are disabled in the test build)")]
        [SerializeField] private Sprite topUpArtSprite;

        [Header("Audio Clips (empty = Resources/Audio/<name>, then the built-in synth sound)")]
        [SerializeField] private AudioClip shootRevolverClip = null;
        [SerializeField] private AudioClip shootRifleClip = null;
        [SerializeField] private AudioClip shootShotgunClip = null;
        [SerializeField] private AudioClip reloadClip = null;
        [SerializeField] private AudioClip ammoPickupClip = null;
        [SerializeField] private AudioClip dryFireClip = null;
        [SerializeField] private AudioClip hitZombieClip = null;
        [SerializeField] private AudioClip zombieDeathClip = null;
        [SerializeField] private AudioClip zombieAttackClip = null;
        [SerializeField] private AudioClip playerHurtClip = null;
        [SerializeField] private AudioClip healClip = null;
        [SerializeField] private AudioClip uiClickClip = null;
        [SerializeField] private AudioClip purchaseClip = null;
        [SerializeField] private AudioClip winClip = null;
        [SerializeField] private AudioClip loseClip = null;
        [SerializeField] private AudioClip bgmClip = null;

        // Guns screen stats per gun index (0 = LUCKY, 1 = HAZMAT, 2 = BUTCHER)
        private static readonly string[] GunNames = { "LUCKY", "HAZMAT", "BUTCHER" };
        private static readonly string[] GunStatDmg = { "25", "42", "16x7" };
        private static readonly int[] GunDmgValues = { 25, 42, 112 };
        private static readonly int[] GunAmmoValues = { 30, 45, 8 };
        private static readonly int[] GunFireRateValues = { 250, 420, 110 };
        private static readonly int[] GunStatMax = { 100, 100, 500 }; // DMG, AMMO, F.RATE

        // Heroes screen. A hero is playable once heroArtSprites has art for it (ERIKA and HANK since 2026-11-07).
        // Gameplay uses ALEKK as the reference: HP = max HP, ATK / 40 = damage scale, SPD / 235 = move speed scale.
        private static readonly string[] HeroNames = { "ALEKK", "ERIKA", "HANK" };
        private static readonly int[] HeroHpValues = { 100, 80, 160 };
        private static readonly int[] HeroAtkValues = { 40, 55, 60 };
        private static readonly int[] HeroSpdValues = { 235, 280, 180 };
        private static readonly int[] HeroStatMax = { 200, 100, 300 }; // HP, ATK, SPD
        private const float HeroPreviewScale = 1.40f;

        // v9.2 Main Menu mission zone labels & accent colours (index = mission number 1..5)
        private static readonly string[] MissionZoneNames = { "", "HIGHWAY", "BRIDGE", "WATER TOWER", "DOWNTOWN", "THE NEST" };
        private static readonly Color[] MissionAccentColors =
        {
            Color.white,
            new Color(1f, 0.796f, 0.420f, 1f),     // 1: #FFCB6B
            new Color(0.659f, 0.902f, 0.204f, 1f), // 2: #A8E634
            new Color(0.698f, 0.400f, 0.949f, 1f), // 3: #B266F2
            new Color(0.435f, 0.776f, 1f, 1f),     // 4: #6FC6FF
            new Color(1f, 0.353f, 0.353f, 1f)      // 5: #FF5A5A
        };
        private static readonly float[] CarouselSlotX = { 236f, 566f, 960f, 1354f, 1684f }; // slots -2, -1, 0, +1, +2
        private const float CarouselCenterY = 516f;
        private const float CarouselSideY = 515f;
        private const float CarouselCenterScale = 1.12f;
        private const float CarouselSideScale = 0.85f;

        // Stat bars are bar_kosong with a Filled bar_penuh_* on top: 20 slanted segments in a 342 px wide sprite
        private const int StatBarSegments = 20;
        private const float StatBarWidth = 342f;
        private const float StatBarSegmentStart = 6f;
        private const float StatBarSegmentStep = 16.35f;

        public const int AmmoBoxRounds = 30;
        private const float MenuToastY = 132f; // right under the header, above the mission pins
        private const float SfxBaseVolume = 0.55f;
        private const float MusicBaseVolume = 0.22f;
        private const int VolumeSteps = 10;
        private const int DefaultSfxVolume = 7;
        private const int DefaultMusicVolume = 5;

        private int _currentCash = 100;
        private int _ownedMedkits = 2;
        private int _ownedAmmo = 30;
        private int _ownedAmmoBoxes = 1;
        private int _ownedRevives = 0;
        private bool _unlockedDailyGun = false;
        private bool _ownsButcher = false;
        private int _equippedGunIndex = 0; // 0 = LUCKY, 1 = HAZMAT (Day 7 Chest Exclusive), 2 = BUTCHER (bought)
        private int _previewGunIndex = 0; // gun shown on the Guns screen; equipping it is a separate tap
        private int _previewHeroIndex = 0; // hero shown on the Heroes screen
        private int _selectedHeroIndex = 0; // hero played in missions (no save system: every run starts on ALEKK)
        private int _pendingGunPurchase = -1; // gun waiting on the Confirm Buy popup; -1 = a shop item
        private int _selectedShopIndex = 0;
        private int _shopQuantity = 1;
        private int _currentDailyDay = 1; // next day to claim (1-7); 8 = all seven claimed
        private DateTime _lastDailyClaimDate = DateTime.MinValue; // real calendar date of the last claim this session
        private bool _dailyClaimableShown;
        private bool _dailyToastShown;
        private readonly bool[] _missionCleared = new bool[6]; // index = mission number; first clear pays the full reward
        private readonly int[] _missionStars = new int[6]; // index = mission number; best result so far (1-3)
        private readonly float[] _missionBestTime = new float[6]; // best clear duration in seconds (0 = none yet)
        private readonly int[] _missionClears = new int[6]; // session clear count per mission
        private int _totalZombiesKilled;
        private int _totalCashEarned;
        private float _totalPlaySeconds;
        private bool _tutorialDone;
        private int _selectedMission = 1;
        private bool _mainMenuMapOpen;
        private ScreenType _activeScreen = ScreenType.MainMenu;
        private ModalType _activeModal = ModalType.None;
        private float _reviveTimer;
        private float _toastTimer;

        // Settings state
        private bool _soundOn = true;
        private bool _musicOn = true;
        private bool _hdGraphicOn = true;
        private int _sfxVolume = DefaultSfxVolume;
        private int _musicVolume = DefaultMusicVolume;
        private static readonly string[] Languages = { "ENGLISH", "INDONESIA" };
        private bool _syncingSwitches = false;

        // Audio sources + procedural fallbacks for clips that aren't assigned
        private AudioSource _bgmSource;
        private AudioSource _sfxSource;
        private bool _muteSfx;
        private float _lastZombieAttackSfxTime = -1f;
        private float _lastHurtSfxTime = -1f;
        private float _lastHitZombieSfxTime = -1f;
        private AudioClip _synthShoot;
        private AudioClip _synthZombieDeath;
        private AudioClip _synthHurt;
        private AudioClip _synthHeal;
        private AudioClip _synthClick;

        public ScreenType ActiveScreen => _activeScreen;
        public ModalType ActiveModal => _activeModal;
        public int Cash => _currentCash;
        public int OwnedMedkits => _ownedMedkits;
        public int OwnedAmmo => _ownedAmmo;
        public int OwnedAmmoBoxes => _ownedAmmoBoxes;
        public int OwnedRevives => _ownedRevives;
        public bool UnlockedDailyGun => _unlockedDailyGun;
        public bool OwnsButcher => _ownsButcher;
        public int ButcherPrice => butcherPrice;
        public int EquippedGunIndex => _equippedGunIndex;
        public int SelectedHeroIndex => _selectedHeroIndex;
        public string SelectedHeroName => HeroNames[_selectedHeroIndex];
        public static int HeroMaxHp(int hero) => HeroHpValues[Mathf.Clamp(hero, 0, HeroHpValues.Length - 1)];
        public static float HeroDamageScale(int hero) => (float)HeroAtkValues[Mathf.Clamp(hero, 0, HeroAtkValues.Length - 1)] / HeroAtkValues[0];
        public static float HeroSpeedScale(int hero) => (float)HeroSpdValues[Mathf.Clamp(hero, 0, HeroSpdValues.Length - 1)] / HeroSpdValues[0];
        // Equipped gun, falling back to LUCKY when the selected gun isn't unlocked
        public int ActiveGunIndex => (_equippedGunIndex == 1 && _unlockedDailyGun) ? 1 : ((_equippedGunIndex == 2 && _ownsButcher) ? 2 : 0);
        public Sprite EquippedGunSprite => gunSprites != null && ActiveGunIndex < gunSprites.Length ? gunSprites[ActiveGunIndex] : null;
        public string EquippedGunName => GunNames[ActiveGunIndex];
        public int SelectedMission => _selectedMission;
        public bool IsMainMenuMapOpen => _mainMenuMapOpen;
        public MissionPinUI SelectedMissionData => GetMissionData(_selectedMission);
        public int SelectedMissionReward
        {
            get
            {
                MissionPinUI mission = SelectedMissionData;
                return mission != null ? MissionReward(mission) : 0;
            }
        }
        public int MaxUnlockedMission => maxUnlockedMission;
        public bool SoundOn => _soundOn;
        public bool MusicOn => _musicOn;
        public bool HdGraphicOn => _hdGraphicOn;

        // Live session stats & data accessors for v13 Lobby / Profile / Select Mission / Survival Guide
        public int TotalZombiesKilled => _totalZombiesKilled;
        public int TotalCashEarned => _totalCashEarned;
        public float TotalPlaySeconds => _totalPlaySeconds;
        public int CurrentDailyDay => _currentDailyDay;
        public bool DailyTestMode => dailyTestMode;
        public bool CanClaimDaily => CanClaimDailyNow();
        public bool IsMissionCleared(int n) => n >= 1 && n <= 5 && _missionCleared[n];
        public int GetMissionStars(int n) => (n >= 1 && n <= 5) ? _missionStars[n] : 0;
        public float GetMissionBestTime(int n) => (n >= 1 && n <= 5) ? _missionBestTime[n] : 0f;
        public int GetMissionClears(int n) => (n >= 1 && n <= 5) ? _missionClears[n] : 0;
        public int TotalStarsEarned { get { int s = 0; for (int i = 1; i <= 5; i++) s += _missionStars[i]; return s; } }
        public int TotalMissionsCleared { get { int c = 0; for (int i = 1; i <= 5; i++) if (_missionCleared[i]) c++; return c; } }
        public bool IsGunOwned(int gun) => IsGunUnlocked(gun);
        public bool IsHeroOwned(int hero) => IsHeroPlayable(hero);
        public Sprite GetHeroArtSprite(int hero) => HeroArt(hero);
        public Sprite GetHeroLockedSprite() => heroLockedSprite;
        public Sprite GetGunSprite(int gun) => (gunSprites != null && gun >= 0 && gun < gunSprites.Length) ? gunSprites[gun] : null;
        public MissionPinUI GetMissionInfo(int num) => GetMissionData(num);
        public int GetMissionReward(int num) { MissionPinUI d = GetMissionData(num); return d != null ? MissionReward(d) : 0; }
        public DailyCardUI[] DailyCards => dailyCards;
        public static string GetHeroName(int i) => HeroNames[Mathf.Clamp(i, 0, HeroNames.Length - 1)];
        public static int GetHeroHp(int i) => HeroHpValues[Mathf.Clamp(i, 0, HeroHpValues.Length - 1)];
        public static int GetHeroAtk(int i) => HeroAtkValues[Mathf.Clamp(i, 0, HeroAtkValues.Length - 1)];
        public static int GetHeroSpd(int i) => HeroSpdValues[Mathf.Clamp(i, 0, HeroSpdValues.Length - 1)];
        public static string GetGunName(int i) => GunNames[Mathf.Clamp(i, 0, GunNames.Length - 1)];
        public static string GetGunDmgLabel(int i) => GunStatDmg[Mathf.Clamp(i, 0, GunStatDmg.Length - 1)];
        public static int GetGunDmgValue(int i) => GunDmgValues[Mathf.Clamp(i, 0, GunDmgValues.Length - 1)];
        public static int GetGunAmmoValue(int i) => GunAmmoValues[Mathf.Clamp(i, 0, GunAmmoValues.Length - 1)];
        public static int GetGunFireRateValue(int i) => GunFireRateValues[Mathf.Clamp(i, 0, GunFireRateValues.Length - 1)];
        public static bool IsDuskMission(int missionNumber) => missionNumber == 2 || missionNumber == 4 || missionNumber == 5;

        public void RecordZombieKill() => _totalZombiesKilled++;
        public void RecordPlayTime(float dt) { if (dt > 0f) _totalPlaySeconds += dt; }

        public void EquipHeroDirect(int hero)
        {
            hero = Mathf.Clamp(hero, 0, HeroNames.Length - 1);
            if (!IsHeroPlayable(hero) || hero == _selectedHeroIndex) return;
            _selectedHeroIndex = hero;
            PlayClickSFX();
            RefreshHeroesUI();
            RefreshHeroDisplays();
            if (menuV13 != null) menuV13.RefreshAll();
        }

        public void EquipGunDirect(int gun)
        {
            gun = Mathf.Clamp(gun, 0, GunNames.Length - 1);
            if (!IsGunUnlocked(gun) || gun == ActiveGunIndex) return;
            _equippedGunIndex = gun;
            if (reloadClip != null) PlayReloadSFX();
            else PlayClickSFX();
            RefreshGunsUI();
            if (menuV13 != null) menuV13.RefreshAll();
        }

        public void OpenGunsPreview(int gun)
        {
            PlayClickSFX();
            ShowScreen(ScreenType.Guns);
            _previewGunIndex = Mathf.Clamp(gun, 0, GunNames.Length - 1);
            RefreshGunsUI();
        }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            // Unity plays nothing without an AudioListener (older builds of the scene had none on the camera)
            if (FindFirstObjectByType<AudioListener>() == null)
            {
                Camera cam = Camera.main;
                (cam != null ? cam.gameObject : gameObject).AddComponent<AudioListener>();
                Debug.LogWarning("[OutbreakUI] The scene had no AudioListener, so one was added at runtime. Run Outbreak UI > 3. Apply Latest Updates to fix the scene itself.");
            }

            InitProceduralAudio();
            _muteSfx = true; // the settings switches below would otherwise click during the splash
            BindSettingsListeners();
            ApplySettingsState();
            _muteSfx = false;
            ApplyStartProfile();
            SetLanguage(startLanguage); // also fills every runtime text (money, missions, shop, daily, guns)
        }

        private void Update()
        {
            UpdateToast();
            if (_activeModal == ModalType.Revive) UpdateReviveCountdown();

            if (_activeScreen != ScreenType.DailyReward) return;

            // Real-date daily reward: redraw when midnight unlocks the next day, otherwise just tick the countdown
            if (CanClaimDailyNow() != _dailyClaimableShown) RefreshDailyUI();
            UpdateDailyCountdown();
        }

        // There is deliberately no save system (many testers share one build): every run starts from the
        // profile picked in Outbreak UI Studio
        private void ApplyStartProfile()
        {
            if (startProfile != StartProfile.AllUnlocked) return;
            _currentCash = 50000;
            _ownedMedkits = 10;
            _ownedAmmo = 500;
            _ownedAmmoBoxes = 10;
            _ownedRevives = 3;
            _unlockedDailyGun = true;
            _ownsButcher = true;
            maxUnlockedMission = 5;
            _currentDailyDay = 8; // all seven daily rewards claimed
            _lastDailyClaimDate = DateTime.Today;
            _tutorialDone = true; // the demo goes straight to the action
        }

        private void Start()
        {
            CloseModal();
            RefreshHeroDisplays();
            ShowScreen(startScreen);
            if (startScreen == ScreenType.Splash)
            {
                StartCoroutine(SplashRoutine());
            }
        }

        private IEnumerator SplashRoutine()
        {
            yield return new WaitForSecondsRealtime(splashDuration);
            if (_activeScreen == ScreenType.Splash)
            {
                ShowScreen(ScreenType.Loading);
            }
        }

        #region Mission Selection & Lock Progression

        public bool IsMissionUnlocked(int missionNumber)
        {
            return missionNumber <= maxUnlockedMission;
        }

        public void RefreshMissionLockVisuals()
        {
            if (missionPins == null) return;
            foreach (var pin in missionPins)
            {
                if (pin == null) continue;
                bool unlocked = IsMissionUnlocked(pin.missionNumber);
                bool cleared = _missionCleared[pin.missionNumber];
                if (pin.lockOverlay != null)
                {
                    pin.lockOverlay.SetActive(!unlocked);
                }
                if (pin.hexImage != null)
                {
                    Sprite hex = unlocked ? pin.hexSprite : pin.hexLockedSprite;
                    if (hex != null) pin.hexImage.sprite = hex;
                }
                if (pin.weaponImage != null)
                {
                    pin.weaponImage.gameObject.SetActive(unlocked);
                }
                if (pin.nameText != null)
                {
                    pin.nameText.color = unlocked ? Color.white : new Color(0.71f, 0.71f, 0.73f, 1f);
                }
                if (pin.difficultyText != null)
                {
                    pin.difficultyText.color = unlocked ? pin.difficultyColor : new Color(0.6f, 0.6f, 0.63f, 1f);
                }
                if (pin.clearedCheck != null) pin.clearedCheck.SetActive(cleared);
                if (pin.starsGroup != null) pin.starsGroup.SetActive(cleared);
                if (cleared && pin.starsImage != null && pinStarSprites != null && pinStarSprites.Length > 0)
                {
                    pin.starsImage.sprite = pinStarSprites[Mathf.Clamp(_missionStars[pin.missionNumber] - 1, 0, pinStarSprites.Length - 1)];
                }
            }
        }

        public void SelectMission(int missionNumber)
        {
            _selectedMission = Mathf.Clamp(missionNumber, 1, 5);
            if (missionPins == null || missionPins.Length == 0) return;

            RefreshMissionLockVisuals();

            bool selectedUnlocked = IsMissionUnlocked(_selectedMission);
            MissionPinUI selectedData = null;

            foreach (var pin in missionPins)
            {
                if (pin == null) continue;
                bool isSel = (pin.missionNumber == _selectedMission);
                if (pin.playGlow != null) pin.playGlow.SetActive(isSel);
                if (isSel) selectedData = pin;
            }

            if (selectedData == null) return;

            SetTextArray(missionTitleTexts, TrF("MISSION {0}", selectedData.missionNumber));
            if (missionDifficultyBadge != null)
            {
                missionDifficultyBadge.SetText(Tr(selectedData.difficulty));
            }
            if (missionDifficultyBadgeImage != null && selectedData.badgeSprite != null)
            {
                missionDifficultyBadgeImage.sprite = selectedData.badgeSprite;
            }

            int reward = MissionReward(selectedData);
            SetTextArray(missionObjectiveTexts, Tr(selectedData.objectiveText));
            SetTextArray(missionTimeTexts, Tr(selectedData.conditionText));
            SetTextArray(missionRewardTexts, _missionCleared[selectedData.missionNumber] ? TrF("+{0} (REPLAY)", reward) : $"+{reward}");

            // Update bottom-left Mission Detail Card Play button state (PLAY vs dimmed "clear the previous mission")
            if (missionCardPlayButton != null)
            {
                missionCardPlayButton.SetText(selectedUnlocked ? Tr("PLAY") : string.Empty);
            }
            if (missionCardPlayBtnComponent != null)
            {
                missionCardPlayBtnComponent.interactable = selectedUnlocked;
            }
            if (missionLockedDim != null) missionLockedDim.SetActive(!selectedUnlocked);
            if (missionLockedHint != null) missionLockedHint.SetActive(!selectedUnlocked);
            if (missionLockedHintText != null) missionLockedHintText.text = TrF("CLEAR MISSION {0}", selectedData.missionNumber - 1);

            // Sync Gameplay HUD & Modals with selected mission
            SetTextArray(hudObjectiveTitleTexts, Tr(selectedData.objectiveText));
            SetTextArray(hudObjectiveCountTexts, Tr(selectedData.hudProgressText));
            SetTextArray(hudTimerTexts, selectedData.timeSeconds.ToString());
            SetTextArray(winRewardTexts, $"+{reward}");
            SetTextArray(loseObjectiveCountTexts, Tr(selectedData.loseProgressText));

            RefreshMainMenuV9();
        }

        public void OpenMainMenuMap()
        {
            PlayClickSFX();
            SetMainMenuMapOpen(true);
            RefreshMissionLockVisuals();
        }

        public void CloseMainMenuMap()
        {
            PlayClickSFX();
            SetMainMenuMapOpen(false);
            RefreshMainMenuV9();
        }

        public void PrevMissionCarousel()
        {
            if (_selectedMission <= 1) return;
            PlayClickSFX();
            SelectMission(_selectedMission - 1);
        }

        public void NextMissionCarousel()
        {
            if (_selectedMission >= 5) return;
            PlayClickSFX();
            SelectMission(_selectedMission + 1);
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

            int clearedCount = 0;
            int totalStars = 0;
            for (int m = 1; m <= 5; m++)
            {
                if (_missionCleared[m]) clearedCount++;
                totalStars += _missionStars[m];
            }
            bool allCleared = clearedCount >= 5;

            SetTextArray(mainMenuV9.headerTitleTexts, Tr(allCleared ? "ALL CLEAR" : "SELECT MISSION"));
            if (mainMenuV9.headerProgressText != null)
            {
                mainMenuV9.headerProgressText.text = TrF("{0} OF 5 CLEARED", clearedCount);
                mainMenuV9.headerProgressText.color = allCleared
                    ? new Color(0.486f, 0.831f, 0f, 1f)    // #7CD400
                    : new Color(0.604f, 0.604f, 0.627f, 1f); // #9A9AA0
            }

            if (mainMenuV9.cards != null)
            {
                Color mutedText = new Color(0.467f, 0.467f, 0.490f, 1f);   // #77777D
                Color lockedZone = new Color(0.604f, 0.604f, 0.627f, 1f);  // #9A9AA0
                Color unlockedZone = new Color(0.949f, 0.933f, 0.902f, 1f);// #F2EEE6

                foreach (var card in mainMenuV9.cards)
                {
                    if (card == null || card.root == null) continue;
                    int n = card.missionNumber;
                    int offset = n - _selectedMission;
                    bool visible = Mathf.Abs(offset) <= 2;
                    card.root.gameObject.SetActive(visible);
                    if (!visible) continue;

                    bool isSel = offset == 0;
                    int slotIdx = offset + 2;
                    float cx = CarouselSlotX[slotIdx];
                    float cy = isSel ? CarouselCenterY : CarouselSideY;
                    float sc = isSel ? CarouselCenterScale : CarouselSideScale;
                    card.root.anchoredPosition = new Vector2(cx, -cy);
                    card.root.localScale = new Vector3(sc, sc, 1f);
                    if (isSel) card.root.SetAsLastSibling();

                    bool unlocked = IsMissionUnlocked(n);
                    bool cleared = _missionCleared[n];
                    MissionPinUI data = GetMissionData(n);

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
                        Color darkInk = new Color(0.043f, 0.043f, 0.043f, 1f);
                        card.diffText.color = !unlocked ? lockedZone : ((n == 1 || n == 2) ? darkInk : Color.white);
                    }
                    if (card.zoneText != null && n >= 1 && n < MissionZoneNames.Length)
                    {
                        card.zoneText.text = Tr(MissionZoneNames[n]);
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
                        int earned = _missionStars[n];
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
                bool showAllClear = allCleared && _selectedMission >= 4;
                mainMenuV9.allClearedCard.gameObject.SetActive(showAllClear);
                if (showAllClear)
                {
                    int emptySlot = 5 - _selectedMission + 1; // +2 when sel=4, +1 when sel=5
                    int slotIdx = Mathf.Clamp(emptySlot + 2, 0, CarouselSlotX.Length - 1);
                    mainMenuV9.allClearedCard.anchoredPosition = new Vector2(CarouselSlotX[slotIdx], -CarouselSideY);
                    if (mainMenuV9.allClearedStarsText != null) mainMenuV9.allClearedStarsText.text = $"{totalStars} / 15";
                }
            }

            bool canPrev = _selectedMission > 1;
            bool canNext = _selectedMission < 5;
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

            // Bottom PLAY tab + slanted PLAY button
            MissionPinUI selData = GetMissionData(_selectedMission);
            bool selUnlocked = IsMissionUnlocked(_selectedMission);
            bool selCleared = _missionCleared[_selectedMission];
            if (mainMenuV9.playTabMissionText != null) mainMenuV9.playTabMissionText.text = TrF("MISSION {0}", _selectedMission);
            if (mainMenuV9.playTabDiffBg != null)
            {
                mainMenuV9.playTabDiffBg.color = selUnlocked && _selectedMission < MissionAccentColors.Length
                    ? MissionAccentColors[_selectedMission]
                    : new Color(0.227f, 0.227f, 0.251f, 1f);
            }
            if (mainMenuV9.playTabDiffText != null && selData != null)
            {
                mainMenuV9.playTabDiffText.text = Tr(selData.difficulty);
                Color darkInk = new Color(0.043f, 0.043f, 0.043f, 1f);
                mainMenuV9.playTabDiffText.color = !selUnlocked
                    ? new Color(0.604f, 0.604f, 0.627f, 1f)
                    : ((_selectedMission == 1 || _selectedMission == 2) ? darkInk : Color.white);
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

            int hero = Mathf.Clamp(_selectedHeroIndex, 0, HeroNames.Length - 1);
            SetTextArray(mainMenuV9.barHeroNameTexts, HeroNames[hero]);
            SetMiniStatBar(mainMenuV9.barHeroHpSegs, mainMenuV9.barHeroHpVal, HeroHpValues[hero], HeroStatMax[0], new Color(0.898f, 0.224f, 0.208f, 1f));
            SetMiniStatBar(mainMenuV9.barHeroAtkSegs, mainMenuV9.barHeroAtkVal, HeroAtkValues[hero], HeroStatMax[1], new Color(1f, 0.561f, 0f, 1f));
            SetMiniStatBar(mainMenuV9.barHeroSpdSegs, mainMenuV9.barHeroSpdVal, HeroSpdValues[hero], HeroStatMax[2], new Color(0.949f, 0.761f, 0f, 1f));

            int gun = ActiveGunIndex;
            FitArt(mainMenuV9.barGunArt, EquippedGunSprite, 174f, 108f);
            SetTextArray(mainMenuV9.barGunNameTexts, GunNames[gun]);
            if (mainMenuV9.barGunDmgVal != null) mainMenuV9.barGunDmgVal.text = GunStatDmg[gun];
            if (mainMenuV9.barGunAmmoVal != null) mainMenuV9.barGunAmmoVal.text = GunAmmoValues[gun].ToString();

            if (mainMenuV9.barDailyAlertBadge != null) mainMenuV9.barDailyAlertBadge.SetActive(CanClaimDailyNow());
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

        // Full reward on the first clear, a smaller one for replays, so the easiest mission isn't worth farming
        private int MissionReward(MissionPinUI mission)
        {
            return _missionCleared[mission.missionNumber]
                ? Mathf.RoundToInt(mission.rewardCash * replayRewardRate)
                : mission.rewardCash;
        }

        public void SelectMission1() { PlayClickSFX(); SelectMission(1); }
        public void SelectMission2() { PlayClickSFX(); SelectMission(2); }
        public void SelectMission3() { PlayClickSFX(); SelectMission(3); }
        public void SelectMission4() { PlayClickSFX(); SelectMission(4); }
        public void SelectMission5() { PlayClickSFX(); SelectMission(5); }

        public void UpdateLiveHUD(string progressStr, int timeRemaining)
        {
            SetTextArray(hudObjectiveCountTexts, progressStr);
            SetTextArray(hudTimerTexts, timeRemaining.ToString());
        }

        // Stars: 1 = won, 2 = won with HP above half the hero's max (50 for ALEKK), 3 = also more than 30 seconds to spare
        // (survival missions always run the clock out)
        public void CompleteCurrentMission(float secondsUsed, float secondsLeft, int hpLeft, string killsText, bool survivalMission)
        {
            int stars = 1;
            if (hpLeft * 2 > HeroMaxHp(_selectedHeroIndex))
            {
                stars = (survivalMission || secondsLeft > 30f) ? 3 : 2;
            }

            MissionPinUI selectedData = GetMissionData(_selectedMission);
            if (selectedData != null)
            {
                int reward = MissionReward(selectedData);
                int m = selectedData.missionNumber;
                _missionCleared[m] = true;
                _missionStars[m] = Mathf.Max(_missionStars[m], stars);
                _missionClears[m]++;
                if (secondsUsed > 0.01f && (_missionBestTime[m] <= 0.01f || secondsUsed < _missionBestTime[m]))
                {
                    _missionBestTime[m] = secondsUsed;
                }
                AddCash(reward);
                SetTextArray(winRewardTexts, $"+{reward}");
            }

            if (winStarsImage != null && winStarSprites != null && winStarSprites.Length >= stars)
            {
                winStarsImage.sprite = winStarSprites[stars - 1];
            }
            int seconds = Mathf.Max(0, Mathf.RoundToInt(secondsUsed));
            SetTextArray(winTimeTexts, $"{seconds / 60}:{seconds % 60:00}");
            SetTextArray(winHpTexts, hpLeft.ToString());
            SetTextArray(winKillsTexts, killsText);

            // Unlock the next mission sequentially!
            bool unlockedNext = false;
            if (_selectedMission >= maxUnlockedMission && maxUnlockedMission < 5)
            {
                maxUnlockedMission = _selectedMission + 1;
                unlockedNext = true;
            }
            if (winUnlockBanner != null) winUnlockBanner.SetActive(unlockedNext);
            if (winUnlockText != null) winUnlockText.text = TrF("MISSION {0} UNLOCKED!", maxUnlockedMission);

            RefreshMissionLockVisuals();
            RefreshMainMenuV9();
            if (menuV13 != null) menuV13.RefreshAll();
            OpenWinModal();
        }

        public void FailCurrentMission(int kills, int wave, bool timeUp, float progress)
        {
            MissionPinUI selectedData = GetMissionData(_selectedMission);
            if (selectedData != null)
            {
                string failStr = (_selectedMission == 2 || _selectedMission == 4)
                    ? $"WAVE {wave}"
                    : (_selectedMission == 5 ? Tr("BOSS ALIVE") : $"{kills}/{(_selectedMission == 1 ? 20 : 65)}");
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
            {
                loseTipText.text = Tr(timeUp ? "Keep moving and focus on the objective." : "Buy a REVIVE to get a second chance.");
            }
            OpenLoseModal();
        }

        private MissionPinUI GetMissionData(int num)
        {
            if (missionPins == null) return null;
            foreach (var p in missionPins)
            {
                if (p != null && p.missionNumber == num) return p;
            }
            return null;
        }

        private static void SetTextArray(TextMeshProUGUI[] arr, string val)
        {
            if (arr == null) return;
            foreach (var t in arr)
            {
                if (t != null) t.text = val;
            }
        }

        #endregion

        #region Screen Navigation

        public void ShowScreen(ScreenType screenType)
        {
            _activeScreen = screenType;
            HideToast(); // a notice about the previous screen would cover this one's header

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
            else if (screenType == ScreenType.Guns)
            {
                _previewGunIndex = ActiveGunIndex; // open on the equipped gun
                RefreshGunsUI();
            }
            else if (screenType == ScreenType.Heroes)
            {
                _previewHeroIndex = _selectedHeroIndex; // open on the selected hero
                RefreshHeroesUI();
            }
            else if (screenType == ScreenType.MainMenu)
            {
                if (menuV13 != null)
                {
                    menuV13.OnEnterMainMenu();
                }
                else
                {
                    SetMainMenuMapOpen(false);
                    RefreshMainMenuV9();
                }
                RefreshDailyUI(); // keeps the DAILY "!" badge in sync with the real date
                if (!_dailyToastShown && CanClaimDailyNow())
                {
                    _dailyToastShown = true;
                    ShowToast(ToastKind.Info, Tr("DAILY REWARD READY"), Tr("Claim it from the main menu."), MenuToastY);
                }
            }

            if (screenType != ScreenType.GameplayHUD)
            {
                CloseModal();
            }
        }

        private static void SetScreenActive(GameObject screenObj, bool active)
        {
            if (screenObj != null)
            {
                screenObj.SetActive(active);
            }
        }

        public void NavToSplash() => ShowScreen(ScreenType.Splash);
        public void NavToLoading() => ShowScreen(ScreenType.Loading);
        public void NavToMainMenu() { PlayClickSFX(); SelectMission(_selectedMission); ShowScreen(ScreenType.MainMenu); }
        public void NavToHeroes() { PlayClickSFX(); ShowScreen(ScreenType.Heroes); }
        public void NavToGuns() { PlayClickSFX(); ShowScreen(ScreenType.Guns); }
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
        public void NavToSettings() { PlayClickSFX(); ShowScreen(ScreenType.Settings); }
        public void NavToTopUp() { PlayClickSFX(); ShowScreen(ScreenType.TopUp); }
        public void NavToShop() { PlayClickSFX(); ShowScreen(ScreenType.Shop); }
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
            if (!IsMissionUnlocked(_selectedMission)) return;
            PlayClickSFX();
            ShowScreen(ScreenType.MissionLoading);
        }

        // Called by the mission loading screen when its bar is full
        public void BeginSelectedMission()
        {
            ShowScreen(ScreenType.GameplayHUD);
            var ctrl = gameplayHUD != null ? gameplayHUD.GetComponent<OutbreakGameplayController>() : null;
            if (ctrl != null) ctrl.StartMission();

            if (!_tutorialDone && _selectedMission == 1 && tutorialOverlay != null)
            {
                _tutorialDone = true;
                ShowModal(ModalType.Tutorial);
                tutorialOverlay.Begin();
            }
        }

        #endregion

        #region Modals

        public void ShowModal(ModalType modalType)
        {
            _activeModal = modalType;
            bool anyModal = modalType != ModalType.None;
            bool tutorial = modalType == ModalType.Tutorial; // the tutorial draws its own spotlight instead of the dimmer

            if (anyModal) HideToast();
            if (modalOverlay != null) modalOverlay.SetActive(anyModal && !tutorial);
            if (pauseModal != null) pauseModal.SetActive(modalType == ModalType.Pause);
            if (winModal != null) winModal.SetActive(modalType == ModalType.Win);
            if (loseModal != null) loseModal.SetActive(modalType == ModalType.Lose);
            if (confirmBuyPopup != null) confirmBuyPopup.SetActive(modalType == ModalType.ConfirmBuy);
            if (notEnoughCashPopup != null) notEnoughCashPopup.SetActive(modalType == ModalType.NotEnoughCash);
            if (purchaseSuccessPopup != null) purchaseSuccessPopup.SetActive(modalType == ModalType.PurchaseSuccess);
            if (confirmQuitPopup != null) confirmQuitPopup.SetActive(modalType == ModalType.ConfirmQuit);
            if (unlockSuccessPopup != null) unlockSuccessPopup.SetActive(modalType == ModalType.UnlockSuccess);
            if (revivePopup != null) revivePopup.SetActive(modalType == ModalType.Revive);
            if (quitGamePopup != null) quitGamePopup.SetActive(modalType == ModalType.QuitGame);
            if (tutorialOverlay != null) tutorialOverlay.gameObject.SetActive(tutorial);
            SetHudCenterVisible(!anyModal || tutorial); // the objective and timer would peek out behind a modal's badge

            // Previewing a layer in the editor must not write a paused time scale into the project settings
            if (Application.isPlaying) Time.timeScale = (anyModal && _activeScreen == ScreenType.GameplayHUD) ? 0f : 1f;
        }

        public void CloseModal()
        {
            _activeModal = ModalType.None;
            _pendingGunPurchase = -1;
            if (modalOverlay != null) modalOverlay.SetActive(false);
            if (pauseModal != null) pauseModal.SetActive(false);
            if (winModal != null) winModal.SetActive(false);
            if (loseModal != null) loseModal.SetActive(false);
            if (confirmBuyPopup != null) confirmBuyPopup.SetActive(false);
            if (notEnoughCashPopup != null) notEnoughCashPopup.SetActive(false);
            if (purchaseSuccessPopup != null) purchaseSuccessPopup.SetActive(false);
            if (confirmQuitPopup != null) confirmQuitPopup.SetActive(false);
            if (unlockSuccessPopup != null) unlockSuccessPopup.SetActive(false);
            if (revivePopup != null) revivePopup.SetActive(false);
            if (quitGamePopup != null) quitGamePopup.SetActive(false);
            if (tutorialOverlay != null) tutorialOverlay.gameObject.SetActive(false);
            SetHudCenterVisible(true);

            if (Application.isPlaying) Time.timeScale = 1f;
        }

        private void SetHudCenterVisible(bool visible)
        {
            if (hudObjectivePanel != null) hudObjectivePanel.SetActive(visible);
            if (hudTimerPill != null) hudTimerPill.SetActive(visible);
        }

        public void OpenPauseModal() { PlayClickSFX(); ShowModal(ModalType.Pause); }
        public void OpenWinModal() { PlayWinSFX(); ShowModal(ModalType.Win); }
        public void OpenLoseModal() { PlayLoseSFX(); ShowModal(ModalType.Lose); }
        public void OpenConfirmQuitPopup() { PlayClickSFX(); ShowModal(ModalType.ConfirmQuit); }
        public void ConfirmQuitToMainMenu() { PlayClickSFX(); CloseModal(); NavToMainMenu(); }
        public void PopupGoToTopUp() { PlayClickSFX(); CloseModal(); NavToTopUp(); }
        public void OpenQuitGamePopup() { PlayClickSFX(); ShowModal(ModalType.QuitGame); }

        public void QuitGame()
        {
            PlayClickSFX();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // Offered once per mission when HP hits zero; the game stays paused behind the popup and the timer runs on real time
        public void OpenRevivePopup()
        {
            _reviveTimer = reviveSeconds;
            if (reviveHaveText != null) reviveHaveText.text = TrF("YOU HAVE  x{0}", _ownedRevives);
            UpdateReviveCountdown();
            ShowModal(ModalType.Revive);
        }

        private void UpdateReviveCountdown()
        {
            _reviveTimer -= Time.unscaledDeltaTime;
            SetTextArray(reviveCountdownTexts, Mathf.Max(0, Mathf.CeilToInt(_reviveTimer)).ToString());
            if (reviveRingImage != null) reviveRingImage.fillAmount = Mathf.Clamp01(_reviveTimer / Mathf.Max(0.01f, reviveSeconds));
            if (_activeModal == ModalType.Revive && _reviveTimer <= 0f) ReviveGiveUp();
        }

        public void ReviveAccept()
        {
            PlayClickSFX();
            CloseModal();
            GameplayController()?.AcceptRevive();
        }

        public void ReviveGiveUp()
        {
            PlayClickSFX();
            CloseModal();
            GameplayController()?.DeclineRevive();
        }

        private OutbreakGameplayController GameplayController()
        {
            return gameplayHUD != null ? gameplayHUD.GetComponent<OutbreakGameplayController>() : null;
        }

        // Short notice under the timer; y is the top edge in canvas coordinates
        public void ShowToast(ToastKind kind, string title, string line, float y = 240f)
        {
            if (!Application.isPlaying || toastRoot == null) return;

            Color circle;
            switch (kind)
            {
                case ToastKind.Success: circle = new Color(0.353f, 0.627f, 0f, 1f); break;
                case ToastKind.Warning: circle = new Color(0.949f, 0.761f, 0f, 1f); break;
                case ToastKind.Danger: circle = new Color(0.702f, 0f, 0f, 1f); break;
                default: circle = new Color(0.416f, 0.416f, 0.439f, 1f); break;
            }
            if (toastCircle != null) toastCircle.color = circle;
            if (toastCheck != null) toastCheck.SetActive(kind == ToastKind.Success);
            if (toastGlyph != null)
            {
                toastGlyph.gameObject.SetActive(kind != ToastKind.Success);
                toastGlyph.text = kind == ToastKind.Info ? "i" : "!";
                toastGlyph.color = kind == ToastKind.Warning ? new Color(0.043f, 0.043f, 0.043f, 1f) : Color.white;
            }
            SetTextArray(toastTitleTexts, title);
            if (toastLineText != null) toastLineText.text = line;

            toastRoot.anchoredPosition = new Vector2(toastRoot.anchoredPosition.x, -(y + toastRoot.sizeDelta.y * 0.5f));
            toastRoot.gameObject.SetActive(true);
            _toastTimer = toastSeconds;
        }

        private void UpdateToast()
        {
            if (_toastTimer <= 0f) return;
            _toastTimer -= Time.unscaledDeltaTime;
            if (_toastTimer <= 0f) HideToast();
        }

        private void HideToast()
        {
            _toastTimer = 0f;
            if (toastRoot != null) toastRoot.gameObject.SetActive(false);
        }

        public void ResumeGame() { PlayClickSFX(); CloseModal(); }

        public void RetryGame()
        {
            PlayClickSFX();
            CloseModal();
            ShowScreen(ScreenType.GameplayHUD);
            var ctrl = gameplayHUD != null ? gameplayHUD.GetComponent<OutbreakGameplayController>() : null;
            if (ctrl != null) ctrl.StartMission();
        }

        public void NextLevel()
        {
            PlayClickSFX();
            CloseModal();
            if (_selectedMission < 5)
            {
                int next = _selectedMission + 1;
                if (next > maxUnlockedMission) maxUnlockedMission = next;
                SelectMission(next);
            }
            ShowScreen(ScreenType.MissionLoading);
        }

        #endregion

        #region Settings & Procedural Audio

        private void BindSettingsListeners()
        {
            if (pauseSoundSwitch != null)
            {
                pauseSoundSwitch.OnValueChanged += SetSoundOn;
            }
            if (pauseMusicSwitch != null)
            {
                pauseMusicSwitch.OnValueChanged += SetMusicOn;
            }
            if (settingsHdSwitch != null)
            {
                _hdGraphicOn = settingsHdSwitch.IsOn;
                settingsHdSwitch.OnValueChanged += SetHdGraphicOn;
            }
            if (settingsFullscreenSwitch != null)
            {
                settingsFullscreenSwitch.SetValue(Screen.fullScreen);
                settingsFullscreenSwitch.OnValueChanged += SetFullscreenOn;
            }
        }

        public void SetSoundOn(bool on)
        {
            if (_syncingSwitches) return;
            _syncingSwitches = true;
            _soundOn = on;

            if (pauseSoundSwitch != null && pauseSoundSwitch.IsOn != on)
                pauseSoundSwitch.SetValue(on);

            Sprite sp = on ? soundOnChipSprite : soundOffChipSprite;
            if (sp != null)
            {
                if (settingsSoundIcon != null) settingsSoundIcon.sprite = sp;
                if (pauseSoundIcon != null) pauseSoundIcon.sprite = sp;
            }

            // Turning sound back on from the pause switch has to be audible even if the slider was at zero
            if (on && _sfxVolume == 0) ApplySfxVolume(DefaultSfxVolume);
            if (on) PlayClickSFX();
            _syncingSwitches = false;
        }

        public void SetMusicOn(bool on)
        {
            if (_syncingSwitches) return;
            _syncingSwitches = true;
            _musicOn = on;

            if (pauseMusicSwitch != null && pauseMusicSwitch.IsOn != on)
                pauseMusicSwitch.SetValue(on);

            if (on && _musicVolume == 0) ApplyMusicVolume(DefaultMusicVolume);
            if (_bgmSource != null)
            {
                _bgmSource.mute = !on;
                if (on && !_bgmSource.isPlaying) _bgmSource.Play();
            }

            PlayClickSFX();
            _syncingSwitches = false;
        }

        public void SfxVolumeDown() => SetSfxVolume(_sfxVolume - 1);
        public void SfxVolumeUp() => SetSfxVolume(_sfxVolume + 1);
        public void MusicVolumeDown() => SetMusicVolume(_musicVolume - 1);
        public void MusicVolumeUp() => SetMusicVolume(_musicVolume + 1);

        private void SetSfxVolume(int level)
        {
            ApplySfxVolume(level);
            bool audible = _sfxVolume > 0;
            if (audible != _soundOn) SetSoundOn(audible);
            PlayClickSFX();
        }

        private void SetMusicVolume(int level)
        {
            ApplyMusicVolume(level);
            bool audible = _musicVolume > 0;
            if (audible != _musicOn) SetMusicOn(audible);
            else PlayClickSFX();
        }

        private void ApplySfxVolume(int level)
        {
            _sfxVolume = Mathf.Clamp(level, 0, VolumeSteps);
            if (_sfxSource != null) _sfxSource.volume = SfxBaseVolume * _sfxVolume / DefaultSfxVolume;
            SetVolumeBar(sfxVolumeSegments, _sfxVolume);
        }

        private void ApplyMusicVolume(int level)
        {
            _musicVolume = Mathf.Clamp(level, 0, VolumeSteps);
            if (_bgmSource != null) _bgmSource.volume = MusicBaseVolume * _musicVolume / DefaultMusicVolume;
            SetVolumeBar(musicVolumeSegments, _musicVolume);
        }

        private void SetVolumeBar(Image[] segments, int level)
        {
            if (segments == null) return;
            for (int i = 0; i < segments.Length; i++)
            {
                if (segments[i] == null) continue;
                Sprite sp = i < level ? volumeSegmentOnSprite : volumeSegmentOffSprite;
                if (sp != null) segments[i].sprite = sp;
            }
        }

        public void SetHdGraphicOn(bool on)
        {
            _hdGraphicOn = on;
            QualitySettings.antiAliasing = on ? 4 : 0;
            Application.targetFrameRate = on ? 120 : 60;
            PlayClickSFX();
        }

        public void SetFullscreenOn(bool on)
        {
            Screen.fullScreen = on;
            PlayClickSFX();
        }

        public void PrevLanguage()
        {
            SetLanguage((GameLanguage)(((int)Current + Languages.Length - 1) % Languages.Length));
            PlayClickSFX();
        }

        public void NextLanguage()
        {
            SetLanguage((GameLanguage)(((int)Current + 1) % Languages.Length));
            PlayClickSFX();
        }

        public void SetLanguage(GameLanguage language)
        {
            OutbreakLocalization.SetLanguage(language);
            OutbreakLocalization.ApplyTo(transform);
            if (languageLabelText != null) languageLabelText.text = Languages[(int)language];

            // Texts that code fills in at runtime
            UpdateMoneyDisplay();
            SelectMission(_selectedMission);
            RefreshShopUI();
            RefreshDailyUI();
            RefreshGunsUI();
            RefreshHeroesUI();
            if (menuV13 != null) menuV13.RefreshAll();
        }

        private void ApplySettingsState()
        {
            SetSoundOn(_soundOn);
            SetMusicOn(_musicOn);
            ApplySfxVolume(_sfxVolume);
            ApplyMusicVolume(_musicVolume);
            QualitySettings.antiAliasing = _hdGraphicOn ? 4 : 0;
        }

        private void InitProceduralAudio()
        {
            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.volume = MusicBaseVolume;
            _bgmSource.playOnAwake = false;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.volume = SfxBaseVolume;
            _sfxSource.playOnAwake = false;

            _synthShoot = CreateShootClip();
            _synthZombieDeath = CreateZombieDeathClip();
            _synthHurt = CreateHurtClip();
            _synthHeal = CreateHealClip();
            _synthClick = CreateClickClip();

            // Empty Inspector slots use Resources/Audio/<name> (replace a same-named file there to swap a sound),
            // and anything still missing falls back to the synth sounds above
            shootRevolverClip = OrDefaultClip(shootRevolverClip, "shoot_revolver");
            shootRifleClip = OrDefaultClip(shootRifleClip, "shoot_rifle");
            shootShotgunClip = OrDefaultClip(shootShotgunClip, "shoot_shotgun");
            reloadClip = OrDefaultClip(reloadClip, "reload");
            ammoPickupClip = OrDefaultClip(ammoPickupClip, "ammo_pickup");
            dryFireClip = OrDefaultClip(dryFireClip, "dry_fire");
            hitZombieClip = OrDefaultClip(hitZombieClip, "hit_zombie");
            zombieDeathClip = OrDefaultClip(zombieDeathClip, "zombie_death");
            zombieAttackClip = OrDefaultClip(zombieAttackClip, "zombie_attack");
            playerHurtClip = OrDefaultClip(playerHurtClip, "player_hurt");
            healClip = OrDefaultClip(healClip, "heal");
            uiClickClip = OrDefaultClip(uiClickClip, "ui_click");
            purchaseClip = OrDefaultClip(purchaseClip, "purchase");
            winClip = OrDefaultClip(winClip, "win_jingle");
            loseClip = OrDefaultClip(loseClip, "lose_jingle");
            bgmClip = OrDefaultClip(bgmClip, "bgm");

            _bgmSource.clip = bgmClip != null ? bgmClip : CreateDarkSurvivalBGMClip();
            if (_musicOn) _bgmSource.Play();
        }

        private static AudioClip OrDefaultClip(AudioClip clip, string fileName)
        {
            return clip != null ? clip : Resources.Load<AudioClip>("Audio/" + fileName);
        }

        // Plays the assigned clip, or the synth fallback when the slot is empty
        private void PlaySfx(AudioClip clip, AudioClip fallback, float volume)
        {
            AudioClip c = clip != null ? clip : fallback;
            if (_soundOn && !_muteSfx && _sfxSource != null && c != null) _sfxSource.PlayOneShot(c, volume);
        }

        public void PlayShootSFX(int gunIndex)
        {
            // HAZMAT fires ~9 shots/s, so its overlapping shots play quieter; the shotgun is the slow, heavy one
            if (gunIndex == 1) PlaySfx(shootRifleClip, _synthShoot, 0.45f);
            else if (gunIndex == 2) PlaySfx(shootShotgunClip, _synthShoot, 0.8f);
            else PlaySfx(shootRevolverClip, _synthShoot, 0.55f);
        }
        public void PlayReloadSFX() => PlaySfx(reloadClip, null, 0.7f);
        public void PlayAmmoPickupSFX() => PlaySfx(ammoPickupClip, reloadClip, 0.7f);
        public void PlayDryFireSFX() => PlaySfx(dryFireClip, _synthClick, 0.6f);
        public void PlayHitZombieSFX()
        {
            // Throttle so shotgun 7-pellet bursts don't stack 7x hit volume on the same frame
            if (Time.unscaledTime - _lastHitZombieSfxTime < 0.06f) return;
            _lastHitZombieSfxTime = Time.unscaledTime;
            PlaySfx(hitZombieClip, null, 0.42f);
        }
        public void PlayZombieDeathSFX() => PlaySfx(zombieDeathClip, _synthZombieDeath, 0.6f);

        public void PlayZombieAttackSFX()
        {
            // A crowd biting at once would stack into noise: one growl per 0.35 s is plenty
            if (Time.unscaledTime - _lastZombieAttackSfxTime < 0.35f) return;
            _lastZombieAttackSfxTime = Time.unscaledTime;
            PlaySfx(zombieAttackClip, null, 0.45f);
        }

        public void PlayHurtSFX()
        {
            if (Time.unscaledTime - _lastHurtSfxTime < 0.25f) return;
            _lastHurtSfxTime = Time.unscaledTime;
            PlaySfx(playerHurtClip, _synthHurt, 0.75f);
        }
        public void PlayHealSFX() => PlaySfx(healClip, _synthHeal, 0.7f);
        public void PlayClickSFX() => PlaySfx(uiClickClip, _synthClick, 0.45f);
        public void PlayPurchaseSFX() => PlaySfx(purchaseClip, _synthHeal, 0.7f);
        public void PlayWinSFX() => PlaySfx(winClip, _synthHeal, 0.8f);
        public void PlayLoseSFX() => PlaySfx(loseClip, _synthHurt, 0.8f);
        public void PlayErrorSFX() => PlaySfx(null, _synthHurt, 0.6f); // UI "not allowed" beep (not the player-hurt grunt)

        private static AudioClip CreateShootClip()
        {
            int sr = 22050;
            int len = sr / 8;
            float[] data = new float[len];
            System.Random rng = new System.Random(101);
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float env = Mathf.Pow(1f - t, 2.4f);
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                float punch = Mathf.Sin(2f * Mathf.PI * (160f - 110f * t) * ((float)i / sr));
                data[i] = (noise * 0.65f + punch * 0.35f) * env;
            }
            AudioClip c = AudioClip.Create("SFX_Shoot", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        private static AudioClip CreateZombieDeathClip()
        {
            int sr = 22050;
            int len = sr / 4;
            float[] data = new float[len];
            System.Random rng = new System.Random(202);
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float env = Mathf.Sin(t * Mathf.PI) * (1f - t * 0.5f);
                float growl = Mathf.Sin(2f * Mathf.PI * (95f - 40f * t) * ((float)i / sr));
                float grit = (float)(rng.NextDouble() * 2.0 - 1.0) * 0.3f;
                data[i] = (growl * 0.7f + grit) * env * 0.8f;
            }
            AudioClip c = AudioClip.Create("SFX_ZombieDeath", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        private static AudioClip CreateHurtClip()
        {
            int sr = 22050;
            int len = sr / 6;
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float env = 1f - t;
                data[i] = Mathf.Sin(2f * Mathf.PI * (140f - 70f * t) * ((float)i / sr)) * env;
            }
            AudioClip c = AudioClip.Create("SFX_Hurt", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        private static AudioClip CreateHealClip()
        {
            int sr = 22050;
            int len = sr / 3;
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                float freq = t < 0.5f ? 523.25f : 659.25f;
                float env = 1f - t * 0.7f;
                data[i] = Mathf.Sin(2f * Mathf.PI * freq * ((float)i / sr)) * env * 0.5f;
            }
            AudioClip c = AudioClip.Create("SFX_Heal", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        private static AudioClip CreateClickClip()
        {
            int sr = 22050;
            int len = sr / 25;
            float[] data = new float[len];
            for (int i = 0; i < len; i++)
            {
                float t = (float)i / len;
                data[i] = Mathf.Sin(2f * Mathf.PI * 800f * ((float)i / sr)) * (1f - t) * 0.5f;
            }
            AudioClip c = AudioClip.Create("SFX_Click", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        private static AudioClip CreateDarkSurvivalBGMClip()
        {
            int sr = 22050;
            int seconds = 8;
            int len = sr * seconds;
            float[] data = new float[len];
            float[] bassNotes = { 55f, 55f, 65.41f, 49f }; // A1, A1, C2, G1
            for (int i = 0; i < len; i++)
            {
                float time = (float)i / sr;
                int bar = ((int)(time / 2f)) % bassNotes.Length;
                float f = bassNotes[bar];
                float pulse = 0.55f + 0.45f * Mathf.Sin(2f * Mathf.PI * 2f * time);
                float drone = Mathf.Sin(2f * Mathf.PI * f * time) * 0.4f
                            + Mathf.Sin(2f * Mathf.PI * (f * 1.5f) * time) * 0.2f;
                data[i] = drone * pulse;
            }
            AudioClip c = AudioClip.Create("BGM_Outbreak", len, 1, sr, false);
            c.SetData(data, 0);
            return c;
        }

        #endregion

        #region Cash, Shop, Daily Reward & Inventory Economy

        public void AddCash(int amount)
        {
            _currentCash += amount;
            if (amount > 0) _totalCashEarned += amount;
            UpdateMoneyDisplay();
            RefreshShopUI();
            if (menuV13 != null) menuV13.RefreshAll();
            PlayClickSFX();
        }

        // Top Up packs: payments are off in the test build so testers can't skip the economy; the screen stays for showing the design
        public void ShowTopUpUnavailable()
        {
            PlayClickSFX();
            OpenPurchaseSuccessPopup(Tr("COMING SOON"), topUpArtSprite, "TOP UP", Tr("Payments aren't available in this test version."), true);
        }

        public bool ConsumeMedkit()
        {
            if (_ownedMedkits <= 0) return false;
            _ownedMedkits--;
            return true;
        }

        public int ConsumeReserveAmmo(int requested)
        {
            if (_ownedAmmo <= 0 || requested <= 0) return 0;
            int taken = Mathf.Min(_ownedAmmo, requested);
            _ownedAmmo -= taken;
            return taken;
        }

        public void EnsureStarterAmmoForMission(int starterAmount = 30)
        {
            // Player always gets at least 30 normal starter bullets at the start of a mission;
            // any extra ammo above 30 comes from buying AMMO BOX (+30) / AMMO PACK (+120) in the SHOP!
            if (_ownedAmmo < starterAmount)
            {
                _ownedAmmo = starterAmount;
            }
        }

        public void RefundUnusedMagAmmo(int unusedMagBullets)
        {
            if (unusedMagBullets > 0)
            {
                _ownedAmmo += unusedMagBullets;
            }
        }

        public bool ConsumeRevive()
        {
            if (_ownedRevives <= 0) return false;
            _ownedRevives--;
            return true;
        }

        // Moves one box worth of rounds into the reserve that reloads draw from
        public bool OpenAmmoBox()
        {
            if (_ownedAmmoBoxes <= 0) return false;
            _ownedAmmoBoxes--;
            _ownedAmmo += AmmoBoxRounds;
            return true;
        }

        private void UpdateMoneyDisplay()
        {
            SetTextArray(moneyTexts, _currentCash.ToString());
        }

        // --- SHOP SYSTEM ---
        public void SelectShopItem0() => SelectShopItem(0);
        public void SelectShopItem1() => SelectShopItem(1);
        public void SelectShopItem2() => SelectShopItem(2);
        public void SelectShopItem3() => SelectShopItem(3);
        public void SelectShopItem4() => SelectShopItem(4);
        public void SelectShopItem5() => SelectShopItem(5);

        public void SelectShopItem(int idx)
        {
            _selectedShopIndex = Mathf.Clamp(idx, 0, shopCards != null ? Mathf.Max(0, shopCards.Length - 1) : 0);
            _shopQuantity = 1;
            PlayClickSFX();
            RefreshShopUI();
        }

        public void BuyShopCard0() => QuickBuyShopCard(0);
        public void BuyShopCard1() => QuickBuyShopCard(1);
        public void BuyShopCard2() => QuickBuyShopCard(2);
        public void BuyShopCard3() => QuickBuyShopCard(3);
        public void BuyShopCard4() => QuickBuyShopCard(4);
        public void BuyShopCard5() => QuickBuyShopCard(5);

        private void QuickBuyShopCard(int idx)
        {
            _selectedShopIndex = idx;
            _shopQuantity = 1;
            BuySelectedShopItem();
        }

        public void ShopQtyMinus()
        {
            _shopQuantity = Mathf.Max(1, _shopQuantity - 1);
            PlayClickSFX();
            RefreshShopUI();
        }

        public void ShopQtyPlus()
        {
            _shopQuantity = Mathf.Min(9, _shopQuantity + 1);
            PlayClickSFX();
            RefreshShopUI();
        }

        public void BuySelectedShopItem()
        {
            if (shopCards == null || _selectedShopIndex < 0 || _selectedShopIndex >= shopCards.Length) return;
            ShopCardUI item = shopCards[_selectedShopIndex];
            if (item == null) return;

            int totalCost = item.unitPrice * _shopQuantity;
            if (_currentCash < totalCost)
            {
                PlayErrorSFX();
                RefreshShopUI();
                OpenNotEnoughCashPopup(totalCost);
                return;
            }

            PlayClickSFX();
            OpenConfirmBuyPopup(item, _shopQuantity, totalCost);
        }

        private void OpenConfirmBuyPopup(ShopCardUI item, int qty, int totalCost)
        {
            _pendingGunPurchase = -1;
            SetPopupArt(confirmBuyArtImage, item.artSprite, false);
            SetTextArray(confirmBuyNameTexts, Tr(item.itemName));
            if (confirmBuySubText != null)
            {
                int totalUnits = item.rewardAmount * qty;
                string unitStr = item.rewardKind == 1 ? $"+{totalUnits} AMMO" : $"x{totalUnits}  •  {Tr(item.effectText)}";
                confirmBuySubText.text = unitStr;
            }
            SetTextArray(confirmBuyPriceTexts, totalCost.ToString());
            ShowModal(ModalType.ConfirmBuy);
        }

        private void OpenNotEnoughCashPopup(int totalCost)
        {
            int needed = Mathf.Max(1, totalCost - _currentCash);
            if (notEnoughMsgText != null)
            {
                notEnoughMsgText.text = TrF("You need {0} more cash for this item.", needed);
            }
            if (notEnoughYourCashText != null)
            {
                notEnoughYourCashText.text = TrF("YOUR CASH  {0}", _currentCash);
            }
            if (notEnoughPriceText != null)
            {
                notEnoughPriceText.text = TrF("PRICE  {0}", totalCost);
            }
            if (notEnoughSegImages != null && notEnoughSegImages.Length > 0)
            {
                int n = notEnoughSegImages.Length;
                int litCount = Mathf.Clamp(Mathf.RoundToInt((_currentCash / (float)Mathf.Max(1, totalCost)) * n), 0, n);
                Color goldCol = new Color(1f, 0.824f, 0.102f, 1f);
                Color emptyCol = new Color(0.2f, 0.2f, 0.216f, 1f);
                for (int i = 0; i < n; i++)
                {
                    if (notEnoughSegImages[i] != null)
                    {
                        notEnoughSegImages[i].color = (i < litCount) ? goldCol : emptyCol;
                    }
                }
            }
            ShowModal(ModalType.NotEnoughCash);
        }

        public void ConfirmShopPurchase()
        {
            // The Confirm Buy popup is shared: its BUY button lands here for guns too
            if (_pendingGunPurchase == 2)
            {
                CompleteButcherPurchase();
                return;
            }

            if (shopCards == null || _selectedShopIndex < 0 || _selectedShopIndex >= shopCards.Length)
            {
                CloseModal();
                return;
            }
            ShopCardUI item = shopCards[_selectedShopIndex];
            if (item == null)
            {
                CloseModal();
                return;
            }

            int totalCost = item.unitPrice * _shopQuantity;
            if (_currentCash < totalCost)
            {
                PlayErrorSFX();
                OpenNotEnoughCashPopup(totalCost);
                return;
            }

            _currentCash -= totalCost;
            int totalGain = item.rewardAmount * _shopQuantity;
            if (item.rewardKind == 0) _ownedMedkits += totalGain;
            else if (item.rewardKind == 1) _ownedAmmoBoxes += totalGain / AmmoBoxRounds; // rounds stay boxed until Q opens them
            else if (item.rewardKind == 2) _ownedRevives += totalGain;

            PlayPurchaseSFX();
            UpdateMoneyDisplay();
            RefreshShopUI();

            string gainedLabel = item.rewardKind == 1 ? $"+{totalGain} AMMO" : $"{Tr(item.itemName)} x{totalGain}";
            OpenPurchaseSuccessPopup(Tr("PURCHASED!"), item.artSprite, gainedLabel, Tr("was added to your items."));
        }

        public void OpenPurchaseSuccessPopup(string headerTitle, Sprite itemSprite, string itemTitle, string subLine, bool fitArt = false)
        {
            SetTextArray(purchaseSuccessTitleTexts, headerTitle);
            SetPopupArt(purchaseSuccessArtImage, itemSprite, fitArt);
            SetTextArray(purchaseSuccessItemTexts, itemTitle);
            if (purchaseSuccessSubText != null)
            {
                purchaseSuccessSubText.text = subLine;
            }
            ShowModal(ModalType.PurchaseSuccess);
        }

        // Item art boxes in the popups are sized for shop items; wide gun art needs fitting instead of stretching
        private static void SetPopupArt(Image img, Sprite sprite, bool fit)
        {
            if (img == null || sprite == null) return;
            img.sprite = sprite;
            img.preserveAspect = fit;
        }

        // Scales the image around its centre so the sprite fits the box without distortion
        public static void FitArt(Image img, Sprite sprite, float maxW, float maxH)
        {
            if (img == null || sprite == null) return;
            float k = Mathf.Min(maxW / sprite.rect.width, maxH / sprite.rect.height);
            img.sprite = sprite;
            img.rectTransform.sizeDelta = new Vector2(sprite.rect.width * k, sprite.rect.height * k);
        }

        private static string FormatCash(int amount)
        {
            return amount.ToString("N0", CultureInfo.InvariantCulture).Replace(',', '.');
        }

        // Fills a bar_penuh_* sprite up to a whole segment; the cut sits at the next segment's lower-left corner
        private static void SetStatFill(Image fill, float value, float max)
        {
            if (fill == null) return;
            int lit = Mathf.Clamp(Mathf.RoundToInt(value / Mathf.Max(0.01f, max) * StatBarSegments), value > 0f ? 1 : 0, StatBarSegments);
            fill.fillAmount = lit >= StatBarSegments ? 1f : (StatBarSegmentStart + lit * StatBarSegmentStep) / StatBarWidth;
        }

        public void RefreshShopUI()
        {
            if (shopCards == null || shopCards.Length == 0) return;

            Color whiteCol = Color.white;
            Color brokeCol = new Color(1f, 0.416f, 0.416f, 1f);

            for (int i = 0; i < shopCards.Length; i++)
            {
                ShopCardUI c = shopCards[i];
                if (c == null) continue;
                bool isSel = (i == _selectedShopIndex);
                bool canAfford = (_currentCash >= c.unitPrice);

                if (c.selectedBorder != null) c.selectedBorder.SetActive(isSel);
                if (c.notEnoughCashLabel != null) c.notEnoughCashLabel.SetActive(!canAfford);
                if (c.glowImage != null)
                {
                    Sprite gSp = isSel ? c.yellowGlowSprite : c.redGlowSprite;
                    if (gSp != null) c.glowImage.sprite = gSp;
                }
                if (c.priceButtonImage != null)
                {
                    Sprite bSp = canAfford ? c.greenBtnSprite : c.darkBtnSprite;
                    if (bSp != null) c.priceButtonImage.sprite = bSp;
                }
                if (c.priceTexts != null && c.priceTexts.Length > 0)
                {
                    foreach (var pt in c.priceTexts)
                    {
                        if (pt == null) continue;
                        pt.text = c.unitPrice.ToString();
                        if (!pt.name.EndsWith("_Shadow"))
                            pt.color = canAfford ? whiteCol : brokeCol;
                    }
                }
            }

            ShopCardUI sel = shopCards[Mathf.Clamp(_selectedShopIndex, 0, shopCards.Length - 1)];
            if (sel == null) return;

            SetTextArray(shopDetailTitleTexts, Tr(sel.itemName));
            if (shopDetailArtImage != null && sel.artSprite != null)
            {
                shopDetailArtImage.sprite = sel.artSprite;
                shopDetailArtImage.rectTransform.sizeDelta = new Vector2(sel.artSprite.rect.width, sel.artSprite.rect.height) * 1.25f;
            }
            if (shopDetailDesc1Text != null) shopDetailDesc1Text.text = Tr(sel.descLine1);
            if (shopDetailDesc2Text != null) shopDetailDesc2Text.text = Tr(sel.descLine2);
            SetTextArray(shopDetailEffectTexts, Tr(sel.effectText));

            int ownedCount = sel.rewardKind == 0 ? _ownedMedkits : (sel.rewardKind == 1 ? _ownedAmmoBoxes : _ownedRevives);
            SetTextArray(shopDetailOwnedTexts, $"x{ownedCount}");

            if (shopDetailQtyText != null) shopDetailQtyText.text = _shopQuantity.ToString();

            int totalBuyCost = sel.unitPrice * _shopQuantity;
            bool canAffordTotal = _currentCash >= totalBuyCost;
            SetTextArray(shopDetailBuyPriceTexts, totalBuyCost.ToString());
            if (shopDetailBuyBtnImage != null)
            {
                Sprite buySp = canAffordTotal ? shopGreenBtnSprite : shopDarkBtnSprite;
                if (buySp != null) shopDetailBuyBtnImage.sprite = buySp;
            }
        }

        // --- DAILY REWARD SYSTEM (7-Day Streak + Day 7 Exclusive Gun Unlock) ---
        // One claim per real calendar day. Test mode (Outbreak UI Studio) allows claiming back-to-back for demos.
        private bool CanClaimDailyNow()
        {
            if (dailyTestMode) return _currentDailyDay <= 7;
            return _lastDailyClaimDate.Date < DateTime.Today;
        }

        // After Day 7, the next calendar day starts a fresh cycle
        private void RollDailyCycle()
        {
            if (!dailyTestMode && _currentDailyDay > 7 && _lastDailyClaimDate.Date < DateTime.Today) _currentDailyDay = 1;
        }

        private void UpdateDailyCountdown()
        {
            if (dailyCountdownTexts == null || dailyCountdownTexts.Length == 0) return;
            if (CanClaimDailyNow() || dailyTestMode)
            {
                SetTextArray(dailyCountdownTexts, Tr("READY!"));
                return;
            }
            TimeSpan left = DateTime.Today.AddDays(1) - DateTime.Now;
            SetTextArray(dailyCountdownTexts, $"{(int)left.TotalHours:00}:{left.Minutes:00}:{left.Seconds:00}");
        }

        public void ClaimDailyReward()
        {
            if (dailyCards == null || dailyCards.Length == 0) return;

            if (dailyTestMode && _currentDailyDay > 7)
            {
                // Test mode: restart the 7-day cycle so it can be shown again
                _currentDailyDay = 1;
                PlayClickSFX();
                RefreshDailyUI();
                return;
            }

            RollDailyCycle();
            if (!CanClaimDailyNow())
            {
                PlayErrorSFX();
                return;
            }

            DailyCardUI todayCard = dailyCards[Mathf.Clamp(_currentDailyDay - 1, 0, dailyCards.Length - 1)];
            if (todayCard != null)
            {
                if (todayCard.rewardKind == 0) // Cash
                {
                    _currentCash += todayCard.rewardAmount;
                    _totalCashEarned += todayCard.rewardAmount;
                }
                else if (todayCard.rewardKind == 1) // Medkit
                {
                    _ownedMedkits += todayCard.rewardAmount;
                }
                else if (todayCard.rewardKind == 2) // Ammo
                {
                    _ownedAmmoBoxes += todayCard.rewardAmount / AmmoBoxRounds;
                }
                else if (todayCard.rewardKind == 3) // Day 7 Mystery Chest -> Unlock Exclusive HAZMAT Rifle!
                {
                    _unlockedDailyGun = true; // equipping it is the player's choice on the Guns screen
                    _currentCash += 300;
                    _totalCashEarned += 300;
                    _ownedRevives += 1;
                }
            }

            _currentDailyDay++;
            _lastDailyClaimDate = DateTime.Today;
            PlayPurchaseSFX();
            UpdateMoneyDisplay();
            RefreshDailyUI();
            RefreshShopUI();
            RefreshGunsUI();

            if (todayCard != null)
            {
                string rTitle = todayCard.dayNumber == 7 ? Tr("HAZMAT + 300 CASH + 1 REVIVE") : $"{Tr(todayCard.amountLabel)} {Tr(todayCard.subLabel)}";
                string rSub = todayCard.dayNumber == 7 ? Tr("Equip it in GUNS. Cash & revive added.") : TrF("Day {0} reward added to your account.", todayCard.dayNumber);
                OpenPurchaseSuccessPopup(Tr("REWARD CLAIMED!"), todayCard.artSprite, rTitle, rSub);
            }
        }

        public void RefreshDailyUI()
        {
            if (dailyCards == null || dailyCards.Length == 0) return;

            RollDailyCycle();
            bool canClaim = CanClaimDailyNow();
            _dailyClaimableShown = canClaim;
            // The day the player is on: the claimable one, or the one already claimed today
            int todayDay = Mathf.Clamp(canClaim ? _currentDailyDay : _currentDailyDay - 1, 1, 7);
            SetTextArray(dailyStreakDayTexts, TrF("DAY {0}", todayDay));
            if (dailyStreakCountText != null)
            {
                int claimedCount = Mathf.Clamp(_currentDailyDay - 1, 0, 7);
                dailyStreakCountText.text = TrF("STREAK  {0} / 7", claimedCount);
            }

            if (dailyStreakSegImages != null)
            {
                Color litCol = new Color(0.95f, 0.76f, 0f, 1f);
                Color dimCol = new Color(0.15f, 0.15f, 0.17f, 1f);
                for (int i = 0; i < dailyStreakSegImages.Length; i++)
                {
                    if (dailyStreakSegImages[i] == null) continue;
                    bool lit = (i < (_currentDailyDay - 1));
                    Sprite sp = lit ? dailySegOnSprite : dailySegOffSprite;
                    if (sp != null) dailyStreakSegImages[i].sprite = sp;
                    else dailyStreakSegImages[i].color = lit ? litCol : dimCol;
                }
            }

            Color inkCol = new Color(0.043f, 0.043f, 0.043f, 1f);
            Color goldCol = new Color(1f, 0.824f, 0.102f, 1f);
            Color claimedGray = new Color(0.55f, 0.55f, 0.56f, 1f);

            for (int i = 0; i < dailyCards.Length; i++)
            {
                DailyCardUI dc = dailyCards[i];
                if (dc == null) continue;
                int d = dc.dayNumber;
                bool isClaimed = d < _currentDailyDay;
                bool isToday = canClaim && d == _currentDailyDay; // after today's claim the next card waits for tomorrow
                bool isBonus = d == 7;

                if (dc.claimedOverlay != null) dc.claimedOverlay.SetActive(isClaimed);
                if (dc.todayBorder != null) dc.todayBorder.SetActive(isToday);
                if (dc.todayBadge != null) dc.todayBadge.SetActive(isToday);

                if (dc.headImage != null)
                {
                    Sprite hSp = isClaimed
                        ? dc.headClaimedSprite
                        : (isToday ? dc.headTodaySprite : (isBonus ? dc.headBonusSprite : dc.headUpcomingSprite));
                    if (hSp != null) dc.headImage.sprite = hSp;
                }

                if (dc.dayTitleTexts != null)
                {
                    bool darkTitle = (!isClaimed && (isToday || isBonus));
                    foreach (var dt in dc.dayTitleTexts)
                    {
                        if (dt == null) continue;
                        if (dt.name.EndsWith("_Shadow"))
                            dt.gameObject.SetActive(!darkTitle);
                        else
                            dt.color = darkTitle ? inkCol : Color.white;
                    }
                }

                if (dc.amountTexts != null)
                {
                    foreach (var at in dc.amountTexts)
                    {
                        if (at == null || at.name.EndsWith("_Shadow")) continue;
                        at.color = isClaimed ? claimedGray : goldCol;
                    }
                }
            }

            if (dailyClaimButton != null)
            {
                string label;
                if (_currentDailyDay > 7) label = Tr("ALL 7 DAYS CLAIMED!");
                else if (!canClaim) label = Tr("COME BACK TOMORROW");
                else label = _currentDailyDay == 7 ? Tr("OPEN MYSTERY CHEST") : TrF("CLAIM DAY {0}", _currentDailyDay);
                dailyClaimButton.SetText(label);

                var claimBtn = dailyClaimButton.GetComponent<Button>();
                if (claimBtn != null) claimBtn.interactable = canClaim || (dailyTestMode && _currentDailyDay > 7);
            }

            if (dailyBottomHintText != null)
            {
                if (_currentDailyDay > 7)
                {
                    dailyBottomHintText.text = dailyTestMode
                        ? Tr("Test mode: click to restart the 7-day cycle.")
                        : Tr("All 7 days claimed! A new cycle starts tomorrow.");
                }
                else if (canClaim)
                {
                    dailyBottomHintText.text = _currentDailyDay == 7
                        ? Tr("Day 7 Bonus Chest unlocks the exclusive HAZMAT Rifle!")
                        : TrF("Day {0} reward is ready to claim!", _currentDailyDay);
                }
                else
                {
                    dailyBottomHintText.text = TrF("Come back tomorrow for Day {0}", _currentDailyDay);
                }
            }

            if (mainMenuDailyAlertBadge != null)
            {
                mainMenuDailyAlertBadge.SetActive(canClaim);
            }
            if (mainMenuV9 != null && mainMenuV9.barDailyAlertBadge != null)
            {
                mainMenuV9.barDailyAlertBadge.SetActive(canClaim);
            }
            if (menuV13 != null) menuV13.RefreshAll();

            UpdateDailyCountdown();
        }

        // --- GUNS SCREEN: tapping a slot previews a gun; the action button equips / buys / points to the Daily Chest ---
        public void SelectGun0() => PreviewGun(0);
        public void SelectGun1() => PreviewGun(1);
        public void SelectGun2() => PreviewGun(2);

        private void PreviewGun(int gun)
        {
            _previewGunIndex = gun;
            PlayClickSFX();
            RefreshGunsUI();
        }

        private bool IsGunUnlocked(int gun)
        {
            return gun == 0 || (gun == 1 && _unlockedDailyGun) || (gun == 2 && _ownsButcher);
        }

        public void OnGunActionButton()
        {
            int gun = _previewGunIndex;
            if (!IsGunUnlocked(gun))
            {
                if (gun == 1) NavToDailyReward();
                else OpenButcherPurchasePopup();
                return;
            }
            if (gun == ActiveGunIndex) return; // already EQUIPPED

            _equippedGunIndex = gun;
            if (reloadClip != null) PlayReloadSFX(); // racking the gun reads as "equipped"
            else PlayClickSFX();
            RefreshGunsUI();
        }

        private void OpenButcherPurchasePopup()
        {
            if (_currentCash < butcherPrice)
            {
                PlayErrorSFX();
                OpenNotEnoughCashPopup(butcherPrice);
                return;
            }

            PlayClickSFX();
            SetPopupArt(confirmBuyArtImage, gunSprites[2], true);
            SetTextArray(confirmBuyNameTexts, GunNames[2]);
            if (confirmBuySubText != null) confirmBuySubText.text = Tr("SHOTGUN  •  7 PELLETS  •  PERMANENT");
            SetTextArray(confirmBuyPriceTexts, FormatCash(butcherPrice));
            ShowModal(ModalType.ConfirmBuy);
            _pendingGunPurchase = 2;
        }

        private void CompleteButcherPurchase()
        {
            _pendingGunPurchase = -1;
            if (_currentCash < butcherPrice)
            {
                PlayErrorSFX();
                OpenNotEnoughCashPopup(butcherPrice);
                return;
            }

            _currentCash -= butcherPrice;
            _ownsButcher = true;
            _previewGunIndex = 2; // stay on BUTCHER so EQUIP is one tap away
            PlayPurchaseSFX();
            UpdateMoneyDisplay();
            RefreshShopUI();
            RefreshGunsUI();
            OpenUnlockSuccessPopup(2);
        }

        private void OpenUnlockSuccessPopup(int gun)
        {
            FitArt(unlockSuccessArtImage, gunSprites[gun], 250f, 110f);
            SetTextArray(unlockSuccessNameTexts, GunNames[gun]);
            ShowModal(ModalType.UnlockSuccess);
        }

        public void UnlockPopupEquip()
        {
            _equippedGunIndex = _previewGunIndex;
            if (reloadClip != null) PlayReloadSFX();
            else PlayClickSFX();
            RefreshGunsUI();
            CloseModal();
        }

        public void RefreshGunsUI()
        {
            if (gunsUI == null || gunsUI.slots == null || gunsUI.slots.Length < 3) return;

            for (int i = 0; i < gunsUI.slots.Length; i++)
            {
                ItemSlotUI slot = gunsUI.slots[i];
                bool owned = IsGunUnlocked(i);
                if (slot.lockedVisuals != null) slot.lockedVisuals.SetActive(!owned);
                if (slot.unlockedVisuals != null) slot.unlockedVisuals.SetActive(owned);
            }
            SetTextArray(gunsUI.slots[2].priceTexts, FormatCash(butcherPrice));

            int gun = Mathf.Clamp(_previewGunIndex, 0, GunNames.Length - 1);
            int equipped = ActiveGunIndex;
            bool unlocked = IsGunUnlocked(gun);
            bool buyable = !unlocked && gun == 2;
            bool canAfford = _currentCash >= butcherPrice;

            SetTextArray(gunsUI.nameTexts, GunNames[gun]);
            if (gunsUI.tagBadge != null) gunsUI.tagBadge.SetText(TrF("GUN {0} / 3", gun + 1));
            if (gunsUI.lockedTag != null) gunsUI.lockedTag.SetActive(!unlocked);
            SetNamePlate(gunsUI, unlocked);
            if (gunSprites != null && gun < gunSprites.Length) FitArt(gunsUI.previewArt, gunSprites[gun], 400f, 300f);

            SetStat(gunsUI, 0, GunStatDmg[gun], GunDmgValues[gun], GunStatMax[0]);
            SetStat(gunsUI, 1, GunAmmoValues[gun].ToString(), GunAmmoValues[gun], GunStatMax[1]);
            SetStat(gunsUI, 2, GunFireRateValues[gun].ToString(), GunFireRateValues[gun], GunStatMax[2]);

            // Yellow frame = gun being previewed; green check and red strip = gun that's equipped
            for (int i = 0; i < gunsUI.slots.Length; i++)
            {
                SetItemSlotState(gunsUI.slots[i], gun == i, equipped == i);
            }

            string action = string.Empty;
            if (!unlocked) action = buyable ? string.Empty : Tr("DAY 7 CHEST");
            else action = gun == equipped ? Tr("EQUIPPED") : Tr("EQUIP");
            bool showCheck = unlocked && gun == equipped;
            SetActionButton(gunsUI, action, showCheck, buyable, buyable ? canAfford : true, true);
            SetTextArray(gunsUI.unlockPriceTexts, FormatCash(butcherPrice));
            SetPriceColor(gunsUI.unlockPriceTexts, canAfford);

            if (gunsUI.hintText != null)
            {
                if (!unlocked) gunsUI.hintText.text = Tr(gun == 1 ? "Unlock: Day 7 Daily Chest" : "Unlock this gun with cash\nearned from missions.");
                else gunsUI.hintText.text = Tr(gun == equipped ? "Pick another gun from the list." : "You own this gun.");
            }

            // The main menu's GUNS card shows whatever is equipped
            FitArt(mainMenuGunArt, EquippedGunSprite, 210f, 110f);
            RefreshMainMenuV9Loadout();
            if (menuV13 != null) menuV13.RefreshAll();
        }

        // --- HEROES SCREEN: same layout as Guns. Tapping a slot only previews; the action button SELECTs the hero ---
        public void SelectHero0() => PreviewHero(0);
        public void SelectHero1() => PreviewHero(1);
        public void SelectHero2() => PreviewHero(2);

        private void PreviewHero(int hero)
        {
            _previewHeroIndex = hero;
            PlayClickSFX();
            RefreshHeroesUI();
        }

        private Sprite HeroArt(int hero)
        {
            if (heroArtSprites != null && hero < heroArtSprites.Length && heroArtSprites[hero] != null) return heroArtSprites[hero];
            return hero == 0 ? heroSprite : null;
        }

        private bool IsHeroPlayable(int hero) => HeroArt(hero) != null;

        public void OnHeroActionButton()
        {
            int hero = Mathf.Clamp(_previewHeroIndex, 0, HeroNames.Length - 1);
            if (!IsHeroPlayable(hero) || hero == _selectedHeroIndex) return;
            _selectedHeroIndex = hero;
            PlayClickSFX();
            RefreshHeroesUI();
            RefreshHeroDisplays();
        }

        // Everything outside the Heroes screen that shows "the" hero follows the selection
        private void RefreshHeroDisplays()
        {
            Sprite art = HeroArt(_selectedHeroIndex);
            if (heroDisplayImages != null && art != null)
            {
                foreach (Image img in heroDisplayImages)
                {
                    if (img != null) img.sprite = art; // all hero art shares hero_run.png's 372x233 canvas, so sizes stay right
                }
            }
            SetTextArray(heroDisplayNameTexts, HeroNames[_selectedHeroIndex]);
            RefreshMainMenuV9Loadout();
            if (menuV13 != null) menuV13.RefreshAll();
        }

        public void RefreshHeroesUI()
        {
            if (heroesUI == null || heroesUI.slots == null || heroesUI.slots.Length < 3) return;

            int hero = Mathf.Clamp(_previewHeroIndex, 0, HeroNames.Length - 1);
            bool available = IsHeroPlayable(hero);
            bool selected = hero == _selectedHeroIndex;

            SetTextArray(heroesUI.nameTexts, HeroNames[hero]);
            if (heroesUI.tagBadge != null) heroesUI.tagBadge.SetText(TrF("HERO {0} / 3", hero + 1));
            if (heroesUI.lockedTag != null) heroesUI.lockedTag.SetActive(!available);
            SetNamePlate(heroesUI, available);
            if (heroesUI.previewLock != null) heroesUI.previewLock.SetActive(!available);

            Image art = heroesUI.previewArt;
            Sprite artSprite = available ? HeroArt(hero) : heroLockedSprite;
            if (art != null && artSprite != null)
            {
                art.sprite = artSprite;
                art.color = new Color(1f, 1f, 1f, available ? 1f : 0.7f);
                art.rectTransform.sizeDelta = new Vector2(artSprite.rect.width * HeroPreviewScale, artSprite.rect.height * HeroPreviewScale);
            }

            SetStat(heroesUI, 0, HeroHpValues[hero].ToString(), HeroHpValues[hero], HeroStatMax[0]);
            SetStat(heroesUI, 1, HeroAtkValues[hero].ToString(), HeroAtkValues[hero], HeroStatMax[1]);
            SetStat(heroesUI, 2, HeroSpdValues[hero].ToString(), HeroSpdValues[hero], HeroStatMax[2]);

            for (int i = 0; i < heroesUI.slots.Length; i++)
            {
                ItemSlotUI slot = heroesUI.slots[i];
                bool playable = IsHeroPlayable(i);
                if (slot != null && slot.unlockedVisuals != null) slot.unlockedVisuals.SetActive(playable);
                if (slot != null && slot.lockedVisuals != null) slot.lockedVisuals.SetActive(!playable);
                SetItemSlotState(slot, hero == i, i == _selectedHeroIndex);
            }

            if (!available)
                SetActionButton(heroesUI, Tr("COMING SOON"), false, false, false, false);
            else if (selected)
                SetActionButton(heroesUI, Tr("SELECTED"), true, false, true, true);
            else
                SetActionButton(heroesUI, Tr("SELECT"), false, false, true, true);

            if (heroesUI.hintText != null)
            {
                heroesUI.hintText.text = Tr(!available ? "This hero isn't available yet." : selected ? "Pick another hero from the list." : "Tap SELECT to play as this hero.");
            }
        }

        private void SetNamePlate(ItemScreenUI ui, bool owned)
        {
            Sprite plate = owned ? namePlateOwnedSprite : namePlateLockedSprite;
            if (ui.namePlate != null && plate != null) ui.namePlate.sprite = plate;
        }

        private static void SetStat(ItemScreenUI ui, int row, string label, float value, float max)
        {
            if (ui.statValues != null && row < ui.statValues.Length && ui.statValues[row] != null) ui.statValues[row].text = label;
            if (ui.statFills != null && row < ui.statFills.Length) SetStatFill(ui.statFills[row], value, max);
        }

        private void SetItemSlotState(ItemSlotUI slot, bool previewed, bool equipped)
        {
            if (slot == null) return;
            if (slot.focusBorder != null) slot.focusBorder.SetActive(previewed);
            if (slot.check != null) slot.check.SetActive(equipped);
            Sprite strip = equipped ? slotStripRedSprite : slotStripDarkSprite;
            if (slot.strip != null && strip != null) slot.strip.sprite = strip;
        }

        // label empty + showUnlock = the UNLOCK [cash] [price] content instead of a text label
        private void SetActionButton(ItemScreenUI ui, string label, bool showCheck, bool showUnlock, bool green, bool interactable)
        {
            if (ui.actionButton != null)
            {
                ui.actionButton.SetText(label);
                ui.actionButton.SetLabelOffsetX(showCheck ? 36f : 0f);
                Button button = ui.actionButton.GetComponent<Button>();
                ButtonSkin skin = green ? actionGreenSkin : actionDarkSkin;
                if (skin != null) skin.ApplyTo(button);
                if (button != null) button.interactable = interactable;
            }
            if (ui.actionCheck != null) ui.actionCheck.SetActive(showCheck);
            if (ui.unlockContent != null) ui.unlockContent.SetActive(showUnlock);
        }

        private static void SetPriceColor(TextMeshProUGUI[] priceTexts, bool canAfford)
        {
            if (priceTexts == null) return;
            foreach (var t in priceTexts)
            {
                if (t == null || t.name.EndsWith("_Shadow")) continue;
                t.color = canAfford ? new Color(1f, 0.824f, 0.102f, 1f) : new Color(1f, 0.416f, 0.416f, 1f);
            }
        }

        #endregion

        #region Editor Setup Helper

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
            ShopCardUI[] sCards,
            TextMeshProUGUI[] sTitleTxts,
            Image sArtImg,
            TextMeshProUGUI sDesc1,
            TextMeshProUGUI sDesc2,
            TextMeshProUGUI[] sEffectTxts,
            TextMeshProUGUI[] sOwnedTxts,
            TextMeshProUGUI sQtyTxt,
            TextMeshProUGUI[] sBuyPriceTxts,
            Image sBuyBtnImg,
            Sprite sGreenSp,
            Sprite sDarkSp,
            DailyCardUI[] dCards,
            TextMeshProUGUI[] dStreakDayTxts,
            TextMeshProUGUI dStreakCountTxt,
            Image[] dStreakSegs,
            Sprite dSegOnSp,
            Sprite dSegOffSp,
            TextMeshProUGUI[] dCountdownTxts,
            OutbreakButton dClaimBtn,
            TextMeshProUGUI dHintTxt,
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
            ItemScreenUI guns,
            ItemScreenUI heroes,
            Sprite[] gunArt,
            Sprite heroArt,
            Sprite heroLockedArt,
            Sprite plateOwned,
            Sprite plateLocked,
            Sprite stripRed,
            Sprite stripDark,
            ButtonSkin greenSkin,
            ButtonSkin darkSkin)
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

        public void AssignTopUpArt(Sprite art)
        {
            topUpArtSprite = art;
        }

        public void AssignMainMenuExtras(GameObject lockedDim, GameObject lockedHint, TextMeshProUGUI lockedHintTxt, Sprite[] starSprites, Image gunArt)
        {
            missionLockedDim = lockedDim;
            missionLockedHint = lockedHint;
            missionLockedHintText = lockedHintTxt;
            pinStarSprites = starSprites;
            mainMenuGunArt = gunArt;
        }

        public void AssignMainMenuV9(MainMenuV9UI v9)
        {
            mainMenuV9 = v9;
        }

        public void AssignMenuV13(OutbreakMenuV13Controller v13)
        {
            menuV13 = v13;
        }

        public void AssignHudCenter(GameObject objectivePanel, GameObject timerPill)
        {
            hudObjectivePanel = objectivePanel;
            hudTimerPill = timerPill;
        }

        public void AssignResultModals(
            Image starsImg,
            Sprite[] starSprites,
            TextMeshProUGUI[] timeTxts,
            TextMeshProUGUI[] hpTxts,
            TextMeshProUGUI[] killsTxts,
            GameObject unlockBanner,
            TextMeshProUGUI unlockTxt,
            TextMeshProUGUI[] reasonTxts,
            Image reasonIcon,
            Sprite reasonTimeSp,
            Sprite reasonDeadSp,
            Image progressFill,
            TextMeshProUGUI tipTxt)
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
            GameObject unlockPopup,
            GameObject revive,
            GameObject quitGame,
            OutbreakTutorialOverlay tutorial,
            Image unlockArt,
            TextMeshProUGUI[] unlockNames,
            TextMeshProUGUI haveTxt,
            TextMeshProUGUI[] countdownTxts,
            Image ring)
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
            MissionPinUI[] pins,
            TextMeshProUGUI[] titleTxts,
            OutbreakButton diffBadge,
            Image diffBadgeImg,
            TextMeshProUGUI[] objTxts,
            TextMeshProUGUI[] timeTxts,
            TextMeshProUGUI[] rewardTxts,
            OutbreakButton cardPlayBtn,
            Button cardPlayBtnComp,
            TextMeshProUGUI[] hudObjTitle,
            TextMeshProUGUI[] hudObjCount,
            TextMeshProUGUI[] hudTimer,
            TextMeshProUGUI[] winReward,
            TextMeshProUGUI[] loseObjCount)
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
            OutbreakSwitch setFullscreen,
            OutbreakSwitch setHd,
            Image[] sfxSegments,
            Image[] musicSegments,
            Sprite segmentOn,
            Sprite segmentOff,
            OutbreakSwitch pSound,
            OutbreakSwitch pMusic,
            Image setSoundImg,
            Image pSoundImg,
            Sprite sOnSprite,
            Sprite sOffSprite,
            TextMeshProUGUI langTxt)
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
            GameObject cBuyPopup,
            GameObject nCashPopup,
            GameObject pSuccPopup,
            GameObject cQuitPopup,
            Image cBuyArt,
            TextMeshProUGUI[] cBuyNames,
            TextMeshProUGUI cBuySub,
            TextMeshProUGUI[] cBuyPrices,
            TextMeshProUGUI nCashMsg,
            Image[] nCashSegs,
            TextMeshProUGUI nCashYours,
            TextMeshProUGUI nCashPrice,
            TextMeshProUGUI[] pSuccTitles,
            Image pSuccArt,
            TextMeshProUGUI[] pSuccItems,
            TextMeshProUGUI pSuccSub)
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

        #endregion
    }
}
