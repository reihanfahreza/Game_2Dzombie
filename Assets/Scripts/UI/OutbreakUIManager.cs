using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Outbreak.Core;
using Outbreak.Systems;
using static Outbreak.UI.OutbreakLocalization;

namespace Outbreak.UI
{
    /// <summary>
    /// [OOP: Facade &amp; Composition — Materi Minggu 10 TP304]
    /// Koordinator utama UI &amp; layanan global game OUTBREAK.
    ///
    /// Seluruh logika bisnis telah dipisah ke class OOP mandiri di folder <c>Systems/</c> dan <c>Core/</c>:
    /// - Inventaris &amp; uang       -> <see cref="PlayerInventory"/>
    /// - Hadiah harian 7 hari    -> <see cref="DailyRewardManager"/>
    /// - Progresi 5 misi &amp; skor  -> <see cref="MissionProgressionManager"/>
    /// - Audio SFX &amp; BGM         -> <see cref="GameAudioService"/> (<see cref="IAudioService"/>)
    /// - Data Hero &amp; Senjata     -> <see cref="HeroCatalog"/> &amp; <see cref="WeaponCatalog"/>
    ///
    /// Bagian tampilan UI-nya dipecah rapi per tanggung jawab ke file partial:
    /// <c>.MissionsAndNav.cs</c>, <c>.ModalsAndToast.cs</c>, <c>.SettingsAudio.cs</c>,
    /// <c>.ShopAndDaily.cs</c>, <c>.ArsenalUI.cs</c>, dan <c>.EditorSetup.cs</c>.
    /// </summary>
    public partial class OutbreakUIManager : MonoBehaviour
    {
        public static OutbreakUIManager Instance { get; private set; }

        public const int AmmoBoxRounds = PlayerInventory.AmmoBoxRounds;
        private const float MenuToastY = 132f;
        private const float HeroPreviewScale = 1.40f;
        private const int StatBarSegments = 20;
        private const float StatBarWidth = 342f;
        private const float StatBarSegmentStart = 6f;
        private const float StatBarSegmentStep = 16.35f;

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

        [Header("Popup Dynamic UI References")]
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
        [SerializeField] private bool dailyTestMode = false;
        [SerializeField] private GameLanguage startLanguage = GameLanguage.English;

        [Header("Shared UI Elements")]
        [SerializeField] private TextMeshProUGUI[] moneyTexts;

        [Header("Mission Selection & Lock Progression")]
        [SerializeField] private int maxUnlockedMission = 1;
        [SerializeField, Range(0f, 1f)] private float replayRewardRate = 0.3f;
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
        [SerializeField] private Sprite[] pinStarSprites;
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
        [SerializeField] private Sprite[] winStarSprites;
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
        [SerializeField] private Sprite musicVolumeSegmentOnSprite;
        [SerializeField] private Sprite volumeSegmentOffSprite;
        [SerializeField] private TextMeshProUGUI sfxVolumePercentText;
        [SerializeField] private TextMeshProUGUI musicVolumePercentText;
        [SerializeField] private Image hudMuteIconImage;
        [SerializeField] private Sprite hudMuteOnSprite;
        [SerializeField] private Sprite hudMuteOffSprite;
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
        [SerializeField] private Sprite[] gunSprites;
        [SerializeField] private Sprite heroSprite;
        [SerializeField] private Sprite heroLockedSprite;
        [SerializeField] private Sprite[] heroArtSprites;
        [SerializeField] private Sprite[] heroCardSprites;
        [SerializeField] private Sprite[] heroPreviewCutoutSprites;
        [SerializeField] private Sprite[] heroSlotSprites;
        [SerializeField] private OutbreakHeroCardAnimator previewCardAnimator;
        [SerializeField] private OutbreakHeroCardAnimator[] slotCardAnimators;
        [SerializeField] private OutbreakHeroCardAnimator gunPreviewCardAnimator;

        [Header("Heroes & Guns Dossier / Dark Tactical UI v2")]
        [SerializeField] private TextMeshProUGUI heroDossierNumText;
        [SerializeField] private TextMeshProUGUI heroDossierRoleText;
        [SerializeField] private TextMeshProUGUI heroCardSubtitleText;
        [SerializeField] private TextMeshProUGUI heroStatsHeaderSubText;
        [SerializeField] private TextMeshProUGUI heroRoleDescText;
        [SerializeField] private TextMeshProUGUI heroTraitTitleText;
        [SerializeField] private TextMeshProUGUI heroTraitDescText;
        [SerializeField] private TextMeshProUGUI heroRecGunNameText;
        [SerializeField] private TextMeshProUGUI heroRecGunNoteText;
        [SerializeField] private Image heroRecGunIcon;
        [SerializeField] private TextMeshProUGUI heroStatusHeaderText;
        [SerializeField] private Image[] heroThemedAccents;
        [SerializeField] private Button heroUpgradeButton;
        [SerializeField] private Image heroUpgradeButtonImage;
        [SerializeField] private TextMeshProUGUI heroUpgradeTitleText;
        [SerializeField] private TextMeshProUGUI heroUpgradeCostText;
        [SerializeField] private TextMeshProUGUI heroLevelBadgeText;
        [SerializeField] private TextMeshProUGUI[] heroSlotLevelTexts;
        [SerializeField] private ScrollRect heroSlotsScrollRect;

        [SerializeField] private TextMeshProUGUI gunDossierNumText;
        [SerializeField] private TextMeshProUGUI gunDossierTypeText;
        [SerializeField] private TextMeshProUGUI gunCardSubtitleText;
        [SerializeField] private TextMeshProUGUI gunStatsHeaderSubText;
        [SerializeField] private TextMeshProUGUI gunRoleDescText;
        [SerializeField] private TextMeshProUGUI gunPerkTitleText;
        [SerializeField] private TextMeshProUGUI gunPerkDescText;
        [SerializeField] private TextMeshProUGUI gunBestHeroNameText;
        [SerializeField] private TextMeshProUGUI gunBestHeroNoteText;
        [SerializeField] private Image gunBestHeroIcon;
        [SerializeField] private TextMeshProUGUI gunStatusHeaderText;
        [SerializeField] private Image[] gunThemedAccents;

        [SerializeField] private Image[] heroDisplayImages;
        [SerializeField] private TextMeshProUGUI[] heroDisplayNameTexts;
        [SerializeField] private Sprite namePlateOwnedSprite;
        [SerializeField] private Sprite namePlateLockedSprite;
        [SerializeField] private Sprite slotStripRedSprite;
        [SerializeField] private Sprite slotStripDarkSprite;
        [SerializeField] private ButtonSkin actionGreenSkin;
        [SerializeField] private ButtonSkin actionDarkSkin;
        [SerializeField] private int butcherPrice = 1500;
        [SerializeField] private int viperPrice = 900;
        [SerializeField] private int vulcanPrice = 2800;

        [Header("Top Up (payments are disabled in the test build)")]
        [SerializeField] private Sprite topUpArtSprite;

        [Header("Audio Clips (empty = Resources/Audio/<name>, then built-in synth)")]
        [SerializeField] private AudioClip shootRevolverClip = null;
        [SerializeField] private AudioClip shootRifleClip = null;
        [SerializeField] private AudioClip shootShotgunClip = null;
        [SerializeField] private AudioClip shootSmgClip = null;
        [SerializeField] private AudioClip shootLmgClip = null;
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

        // ==================== KOMPOSISI LAYANAN OOP MANDIRI ====================
        private readonly PlayerInventory _inventory = new PlayerInventory();
        private readonly DailyRewardManager _dailyReward = new DailyRewardManager();
        private readonly MissionProgressionManager _progression = new MissionProgressionManager();
        private readonly GameAudioService _audioService = new GameAudioService();
        private EventShopService _eventShop;

        private EventShopService EventShop => _eventShop ?? (_eventShop = new EventShopService(_inventory));

        // State UI layar aktif
        private int _previewGunIndex;
        private int _previewHeroIndex;
        private int _pendingGunPurchase = -1;
        private int _pendingHeroPurchase = -1;
        private int _selectedShopIndex;
        private int _shopQuantity = 1;
        private bool _dailyClaimableShown;
        private bool _dailyToastShown;
        private bool _onboardingOffered;
        private bool _mainMenuMapOpen;
        private bool _hdGraphicOn = true;
        private bool _syncingSwitches;
        private ScreenType _activeScreen = ScreenType.MainMenu;
        private ModalType _activeModal = ModalType.None;
        private float _reviveTimer;
        private float _toastTimer;

        // ==================== PROPERTIES PUBLIK TERENKAPSULASI ====================
        public PlayerInventory Inventory => _inventory;
        public DailyRewardManager DailyReward => _dailyReward;
        public MissionProgressionManager Progression => _progression;
        public IAudioService Audio => _audioService;

        public ScreenType ActiveScreen => _activeScreen;
        public ModalType ActiveModal => _activeModal;
        public int Cash => _inventory.Cash;
        public int OwnedMedkits => _inventory.OwnedMedkits;
        public int OwnedAmmo => _inventory.OwnedAmmo;
        public int OwnedAmmoBoxes => _inventory.OwnedAmmoBoxes;
        public int OwnedRevives => _inventory.OwnedRevives;
        public int EventTokens => _inventory.EventTokens;
        public bool UnlockedDailyGun => _inventory.UnlockedDailyGun;
        public bool OwnsButcher => _inventory.OwnsButcher;
        public bool OwnsViper => _inventory.OwnsViper;
        public bool OwnsVulcan => _inventory.OwnsVulcan;
        public int ButcherPrice => butcherPrice;
        public int ViperPrice => viperPrice;
        public int VulcanPrice => vulcanPrice;
        public int GetGunPrice(int gun) => HeroCatalog.GetOwnerOfWeapon(gun).UnlockPrice;
        public int GetHeroPrice(int hero) => HeroCatalog.Get(hero).UnlockPrice;
        public int GetHeroLevel(int hero) => _inventory.GetHeroLevel(hero);
        public int SelectedHeroLevel => _inventory.SelectedHeroLevel;
        public int GetNextHeroUpgradeCost(int hero) => _inventory.GetNextHeroUpgradeCost(hero);
        public bool IsHeroMaxLevel(int hero) => _inventory.IsHeroMaxLevel(hero);
        public int EquippedGunIndex => _inventory.EquippedGunIndex;
        public int SelectedHeroIndex => _inventory.SelectedHeroIndex;
        public string SelectedHeroName => HeroCatalog.Get(_inventory.SelectedHeroIndex).Name;
        public int ActiveGunIndex => _inventory.ActiveGunIndex;
        public Sprite EquippedGunSprite => gunSprites != null && ActiveGunIndex < gunSprites.Length ? gunSprites[ActiveGunIndex] : null;
        public string EquippedGunName => WeaponCatalog.Get(ActiveGunIndex).Name;
        public int SelectedMission => _progression.SelectedMission;
        public bool IsMainMenuMapOpen => _mainMenuMapOpen;
        public MissionPinUI SelectedMissionData => GetMissionData(_progression.SelectedMission);
        public int SelectedMissionReward => SelectedMissionData != null ? MissionReward(SelectedMissionData) : 0;
        public int MaxUnlockedMission => _progression.MaxUnlockedMission;
        public bool SoundOn => _audioService.IsSoundOn;
        public bool MusicOn => _audioService.IsMusicOn;
        public bool HdGraphicOn => _hdGraphicOn;

        public int TotalZombiesKilled => _progression.TotalZombiesKilled;
        public int TotalCashEarned => _inventory.TotalCashEarned;
        public float TotalPlaySeconds => _progression.TotalPlaySeconds;
        public int CurrentDailyDay => _dailyReward.CurrentDay;
        public bool DailyTestMode => dailyTestMode;
        public bool CanClaimDaily => _dailyReward.CanClaimNow(dailyTestMode);
        public bool IsMissionCleared(int n) => _progression.IsMissionCleared(n);
        public int GetMissionStars(int n) => _progression.GetMissionStars(n);
        public float GetMissionBestTime(int n) => _progression.GetMissionBestTime(n);
        public int GetMissionClears(int n) => _progression.GetMissionClears(n);
        public int TotalStarsEarned => _progression.TotalStarsEarned;
        public int TotalMissionsCleared => _progression.TotalMissionsCleared;
        public bool IsGunOwned(int gun) => _inventory.IsGunUnlocked(gun);
        public bool IsHeroOwned(int hero) => _inventory.IsHeroUnlocked(hero);
        public Sprite GetHeroArtSprite(int hero) => HeroArt(hero);
        public Sprite GetHeroCardSprite(int hero) => (heroCardSprites != null && hero >= 0 && hero < heroCardSprites.Length && heroCardSprites[hero] != null) ? heroCardSprites[hero] : HeroArt(hero);
        public Sprite GetHeroSlotSprite(int hero) => (heroSlotSprites != null && hero >= 0 && hero < heroSlotSprites.Length && heroSlotSprites[hero] != null) ? heroSlotSprites[hero] : GetHeroCardSprite(hero);
        public Sprite GetHeroLockedSprite() => heroLockedSprite;
        public Sprite GetGunSprite(int gun) => (gunSprites != null && gun >= 0 && gun < gunSprites.Length) ? gunSprites[gun] : null;
        public MissionPinUI GetMissionInfo(int num) => GetMissionData(num);
        public int GetMissionReward(int num) { MissionPinUI d = GetMissionData(num); return d != null ? MissionReward(d) : 0; }
        public DailyCardUI[] DailyCards => dailyCards;

        // Static catalog facades (menjaga kompatibilitas dengan semua script UI & Editor)
        public static int HeroMaxHp(int hero) => HeroCatalog.Get(hero).MaxHp;
        public static float HeroDamageScale(int hero) => HeroCatalog.Get(hero).DamageScale;
        public static float HeroSpeedScale(int hero) => HeroCatalog.Get(hero).SpeedScale;
        public static string GetHeroName(int i) => HeroCatalog.Get(i).Name;
        public static int GetHeroHp(int i) => HeroCatalog.Get(i).MaxHp;
        public static int GetHeroAtk(int i) => HeroCatalog.Get(i).AttackPower;
        public static int GetHeroSpd(int i) => HeroCatalog.Get(i).MoveSpeed;
        public static string GetGunName(int i) => WeaponCatalog.Get(i).Name;
        public static string GetGunDmgLabel(int i) => WeaponCatalog.Get(i).DamageLabel;
        public static int GetGunDmgValue(int i) => WeaponCatalog.Get(i).DamageDisplayValue;
        public static int GetGunAmmoValue(int i) => WeaponCatalog.Get(i).MagSize;
        public static int GetGunFireRateValue(int i) => WeaponCatalog.Get(i).FireRateRpm;
        public static bool IsDuskMission(int missionNumber) => MissionRuleConfig.IsDuskMission(missionNumber);

        public void RecordZombieKill() => _progression.RecordZombieKill();
        public void RecordPlayTime(float dt) => _progression.RecordPlayTime(dt);

        /// <summary>Menambahkan hadiah Cash &amp; Event Token dari minigame Events Hub lalu menyegarkan HUD Lobby.</summary>
        public void GrantEventReward(EventRewardPayload reward)
        {
            if (reward.Cash > 0) _inventory.AddCash(reward.Cash);
            if (reward.Tokens > 0) _inventory.AddEventTokens(reward.Tokens);
            UpdateMoneyDisplay();
            menuV13?.RefreshAll();
            PlayWinSFX();
            if (!string.IsNullOrEmpty(reward.Summary))
                ShowToast(ToastKind.Success, Tr("EVENT REWARD!"), Tr(reward.Summary));
        }

        public bool CanAffordEventOffer(int offerIndex) => EventShop.CanAfford(offerIndex);

        /// <summary>Menukar Event Token dengan salah satu dari 6 hadiah eksklusif Event Shop.</summary>
        public bool TryBuyEventOffer(int offerIndex, out string message)
        {
            bool ok = EventShop.TryPurchase(offerIndex, out message);
            if (ok)
            {
                PlayPurchaseSFX();
                UpdateMoneyDisplay();
                RefreshHeroDisplays();
                menuV13?.RefreshAll();
                ShowToast(ToastKind.Success, Tr("EVENT SHOP"), Tr(message));
            }
            else
            {
                PlayErrorSFX();
                ShowToast(ToastKind.Warning, Tr("NOT ENOUGH TOKENS"), Tr(message));
            }
            return ok;
        }

        // Referensi langsung untuk automated test
        public Image WinStarsImage => winStarsImage;
        public Sprite[] WinStarSprites => winStarSprites;
        public Image[] HeroDisplayImages => heroDisplayImages;
        public TextMeshProUGUI[] HeroDisplayNameTexts => heroDisplayNameTexts;

        // ==================== LIFECYCLE UNITY ====================

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }

            if (FindFirstObjectByType<AudioListener>() == null)
            {
                Camera cam = Camera.main;
                (cam != null ? cam.gameObject : gameObject).AddComponent<AudioListener>();
            }

            _progression.SetInitialMaxUnlocked(maxUnlockedMission);
            InitializeAudioService();
            _audioService.SetSuppressSfx(true);
            BindSettingsListeners();
            ApplySettingsState();
            _audioService.SetSuppressSfx(false);

            ApplyStartProfile();
            SetLanguage(startLanguage);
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

        private void Update()
        {
            UpdateToast();
            if (_activeModal == ModalType.Revive) UpdateReviveCountdown();

            if (_activeScreen != ScreenType.DailyReward) return;
            if (_dailyReward.CanClaimNow(dailyTestMode) != _dailyClaimableShown) RefreshDailyUI();
            UpdateDailyCountdown();
        }

        private void ApplyStartProfile()
        {
            if (startProfile != StartProfile.AllUnlocked) return;
            _inventory.ApplyDemoAllUnlockedProfile();
            _progression.UnlockUpTo(MissionProgressionManager.TotalMissions);
            maxUnlockedMission = _progression.MaxUnlockedMission;
            _dailyReward.ApplyDemoAllClaimed();
            _onboardingOffered = false;
        }

        private IEnumerator SplashRoutine()
        {
            yield return new WaitForSecondsRealtime(splashDuration);
            if (_activeScreen == ScreenType.Splash)
            {
                ShowScreen(ScreenType.Loading);
            }
        }

        private OutbreakGameplayController GameplayController()
        {
            return gameplayHUD != null ? gameplayHUD.GetComponent<OutbreakGameplayController>() : null;
        }

        private static void SetTextArray(TextMeshProUGUI[] arr, string val)
        {
            if (arr == null) return;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] != null) arr[i].text = val;
            }
        }
    }
}
