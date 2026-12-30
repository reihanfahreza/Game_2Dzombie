using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Outbreak.UI
{
    public enum TutorialMode
    {
        None = 0,
        Welcome = 1,
        CombatTraining = 2,
        LobbyTour = 3
    }

    /// <summary>
    /// [OOP: Single Responsibility — Controller Inti Overlay Onboarding &amp; Tutorial]
    /// Mengelola transisi 3 fase tutorial pemain baru pada layar 23_TutorialOverlay.
    /// Logika animasi &amp; presenter dipisahkan rapi ke file partial:
    /// - OutbreakTutorialOverlay.WelcomeAnim.cs (animasi 60 FPS Welcome Cut-In &amp; partikel)
    /// - OutbreakTutorialOverlay.TrainingAndTour.cs (HUD Latihan Tempur &amp; Tur Sorotan Lobi)
    /// </summary>
    public partial class OutbreakTutorialOverlay : MonoBehaviour
    {
        private const float CanvasW = 1920f;
        private const float CanvasH = 1080f;
        private const float FrameWidth = 5f;

        private struct TourStep
        {
            public Rect hole;
            public Vector2 callout;
            public Vector2 arrow;
            public float arrowRotZ; // 0 = bawah, 180 = atas, -90 = kiri, 90 = kanan
            public string title;
            public string line1;
            public string line2;
        }

        // Koordinat 1920x1080 pas dengan tata letak Lobby Comic-Action v2
        private static readonly TourStep[] LobbyTourSteps =
        {
            new TourStep
            {
                hole = new Rect(20f, 280f, 326f, 162f),
                callout = new Vector2(416f, 224f),
                arrow = new Vector2(364f, 360f),
                arrowRotZ = -90f,
                title = "7 HEROES & SIGNATURE ARSENAL",
                line1 = "Unlock 7 unique Heroes — each brings a signature weapon!",
                line2 = "Upgrade Heroes LV.1 to LV.5 with Cash to boost HP, ATK & Mag!"
            },
            new TourStep
            {
                hole = new Rect(20f, 446f, 326f, 162f),
                callout = new Vector2(416f, 390f),
                arrow = new Vector2(364f, 526f),
                arrowRotZ = -90f,
                title = "DAILY REWARDS & SHOP",
                line1 = "Day 7 Bonus Chest unlocks exclusive Hero VEX (HAZMAT)!",
                line2 = "Stock up on Medkits, Ammo Boxes & Revives in SHOP."
            },
            new TourStep
            {
                hole = new Rect(1354f, 836f, 534f, 234f),
                callout = new Vector2(1040f, 418f),
                arrow = new Vector2(1620f, 778f),
                arrowRotZ = 0f,
                title = "PICK A MISSION & DEPLOY",
                line1 = "Tap PLAY (or any map pin) to choose your mission.",
                line2 = "Clear all 5 zones & defeat the Mutant Boss. Good luck!"
            }
        };

        private static readonly string[] TrainKeyLabels = { "WASD", "CLICK", "R", "E + Q", "OK" };
        private static readonly string[] TrainTitles =
        {
            "MOVE AROUND",
            "SHOOT 3 TARGETS",
            "RELOAD YOUR GUN",
            "USE MEDKIT & AMMO BOX",
            "TRAINING COMPLETE!"
        };
        private static readonly string[] TrainDescs =
        {
            "Use W, A, S, D (or Arrow keys) to move across the street lanes.",
            "Hold Left Click (or Space) to eliminate 3 training zombies.",
            "Press R to reload your magazine cleanly.",
            "Press E to heal with a Medkit and Q to open an Ammo Box.",
            "Great job, survivor! Heading back to Base for a quick tour..."
        };

        [Header("Spotlight Tour References")]
        [SerializeField] private GameObject spotlightRoot;
        [SerializeField] private RectTransform[] shadeRects; // top, bottom, left, right
        [SerializeField] private RectTransform[] frameRects; // top, bottom, left, right
        [SerializeField] private RectTransform callout;
        [SerializeField] private RectTransform arrow;
        [SerializeField] private TextMeshProUGUI tourTitleText;
        [SerializeField] private TextMeshProUGUI stepLine1;
        [SerializeField] private TextMeshProUGUI stepLine2;
        [SerializeField] private OutbreakButton stepTag;
        [SerializeField] private TextMeshProUGUI tourStepTagText;
        [SerializeField] private OutbreakButton nextButton;
        [SerializeField] private TextMeshProUGUI[] tourNextLabelTexts;
        [SerializeField] private GameObject[] dotsOn;

        [Header("Welcome Popup (2 Choices: Start / Skip)")]
        [SerializeField] private GameObject welcomePanel;

        [Header("Welcome Cut-In Kinetic Animation (60 FPS)")]
        [SerializeField] private RectTransform cutInGroup;
        [SerializeField] private RectTransform topPillRect;
        [SerializeField] private Image topPillDot;
        [SerializeField] private RawImage welcomeStripesRaw;
        [SerializeField] private RectTransform welcomeBurstRays;
        [SerializeField] private Image welcomeBurstImg;
        [SerializeField] private RectTransform[] welcomeStreaks;
        [SerializeField] private Image[] welcomeStreakImgs;
        [SerializeField] private RectTransform[] welcomeEmbers;
        [SerializeField] private Image[] welcomeEmberImgs;
        [SerializeField] private RectTransform welcomeHeroRect;
        [SerializeField] private RectTransform welcomeHeroShadowRect;
        [SerializeField] private RectTransform welcomeNameplateRect;
        [SerializeField] private RectTransform welcomeCtaSheen;

        [Header("Base Tour Mini Cut-In Animation")]
        [SerializeField] private RawImage tourStripesRaw;
        [SerializeField] private RectTransform tourBurstRays;
        [SerializeField] private RectTransform tourHeroRect;

        [Header("Interactive Combat Training HUD")]
        [SerializeField] private GameObject trainingHudPanel;
        [SerializeField] private Image trainingAccentBar;
        [SerializeField] private TextMeshProUGUI trainingStepBadgeText;
        [SerializeField] private TextMeshProUGUI trainingKeycapText;
        [SerializeField] private TextMeshProUGUI trainingTitleText;
        [SerializeField] private TextMeshProUGUI trainingDescText;
        [SerializeField] private Image trainingProgressFill;
        [SerializeField] private TextMeshProUGUI trainingCounterText;
        [SerializeField] private GameObject trainingSuppliesRow;
        [SerializeField] private Image trainingChipEBg;
        [SerializeField] private Image trainingChipQBg;
        [SerializeField] private TextMeshProUGUI trainingChipEText;
        [SerializeField] private TextMeshProUGUI trainingChipQText;

        private TutorialMode _mode = TutorialMode.None;
        private int _step;
        private int _lastTrainStep;
        private float _lastTrainProgress;
        private string _lastTrainCounter = "0%";
        private bool _lastDoneE;
        private bool _lastDoneQ;
        private Vector2 _arrowBasePos;
        private float _arrowBaseRot;

        private bool _capturedAnimBases;
        private Vector2 _cutInBasePos;
        private Vector2 _topPillBasePos;
        private Vector2 _heroBasePos;
        private Vector2 _heroShadowBasePos;
        private Vector2 _tourHeroBasePos;
        private float _welcomeOpenTime = -10f;
        private float _sheenTimer;
        private float[] _streakProg;
        private float[] _streakY;
        private float[] _streakSpeed;
        private float[] _emberX;
        private float[] _emberY;
        private float[] _emberSpeed;
        private float[] _emberPhase;

        public TutorialMode Mode => _mode;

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

        public void SetupOnboardingV2(
            GameObject welcomeRoot,
            GameObject trainRoot, Image trainAccent, TextMeshProUGUI trainBadge, TextMeshProUGUI trainKey,
            TextMeshProUGUI trainTitle, TextMeshProUGUI trainDesc, Image trainFill, TextMeshProUGUI trainCounter,
            GameObject trainSupRow, Image chipEBg, Image chipQBg, TextMeshProUGUI chipETxt, TextMeshProUGUI chipQTxt,
            GameObject spotRoot, RectTransform[] shades, RectTransform[] frames, RectTransform calloutRt, RectTransform arrowRt,
            TextMeshProUGUI tTitle, TextMeshProUGUI l1, TextMeshProUGUI l2, TextMeshProUGUI tStepTag,
            TextMeshProUGUI[] tNextTxts, GameObject[] dots)
        {
            welcomePanel = welcomeRoot;

            trainingHudPanel = trainRoot;
            trainingAccentBar = trainAccent;
            trainingStepBadgeText = trainBadge;
            trainingKeycapText = trainKey;
            trainingTitleText = trainTitle;
            trainingDescText = trainDesc;
            trainingProgressFill = trainFill;
            trainingCounterText = trainCounter;
            trainingSuppliesRow = trainSupRow;
            trainingChipEBg = chipEBg;
            trainingChipQBg = chipQBg;
            trainingChipEText = chipETxt;
            trainingChipQText = chipQTxt;

            spotlightRoot = spotRoot;
            shadeRects = shades;
            frameRects = frames;
            callout = calloutRt;
            arrow = arrowRt;
            tourTitleText = tTitle;
            stepLine1 = l1;
            stepLine2 = l2;
            tourStepTagText = tStepTag;
            tourNextLabelTexts = tNextTxts;
            dotsOn = dots;
            stepTag = null;
            nextButton = null;
        }

        public void SetupCutInAnimation(
            RectTransform cutIn, RectTransform topPill, Image topDot,
            RawImage stripesRaw, RectTransform burstRays, Image burstImg,
            RectTransform[] streaks, Image[] streakImgs,
            RectTransform[] embers, Image[] emberImgs,
            RectTransform heroRt, RectTransform heroShadowRt,
            RectTransform nameplateRt, RectTransform ctaSheen,
            RawImage tourStripes, RectTransform tourBurst, RectTransform tourHero)
        {
            cutInGroup = cutIn;
            topPillRect = topPill;
            topPillDot = topDot;
            welcomeStripesRaw = stripesRaw;
            welcomeBurstRays = burstRays;
            welcomeBurstImg = burstImg;
            welcomeStreaks = streaks;
            welcomeStreakImgs = streakImgs;
            welcomeEmbers = embers;
            welcomeEmberImgs = emberImgs;
            welcomeHeroRect = heroRt;
            welcomeHeroShadowRect = heroShadowRt;
            welcomeNameplateRect = nameplateRt;
            welcomeCtaSheen = ctaSheen;
            tourStripesRaw = tourStripes;
            tourBurstRays = tourBurst;
            tourHeroRect = tourHero;
        }

        public void Begin() => BeginLobbyTour();

        public void ShowWelcome()
        {
            _mode = TutorialMode.Welcome;
            gameObject.SetActive(true);
            if (welcomePanel != null) welcomePanel.SetActive(true);
            if (trainingHudPanel != null) trainingHudPanel.SetActive(false);
            if (spotlightRoot != null) spotlightRoot.SetActive(false);
            EnsureAnimState();
            _welcomeOpenTime = Time.unscaledTime;
            _sheenTimer = 0.7f;
        }

        public void ShowTrainingHud()
        {
            _mode = TutorialMode.CombatTraining;
            gameObject.SetActive(true);
            if (welcomePanel != null) welcomePanel.SetActive(false);
            if (trainingHudPanel != null) trainingHudPanel.SetActive(true);
            if (spotlightRoot != null) spotlightRoot.SetActive(false);
            UpdateTrainingProgress(0, 0f, "0%", false, false);
        }

        public void BeginLobbyTour()
        {
            _mode = TutorialMode.LobbyTour;
            _step = 0;
            gameObject.SetActive(true);
            if (welcomePanel != null) welcomePanel.SetActive(false);
            if (trainingHudPanel != null) trainingHudPanel.SetActive(false);
            if (spotlightRoot != null) spotlightRoot.SetActive(true);
            ApplyTourStep();
        }

        public void HideAll()
        {
            _mode = TutorialMode.None;
            if (welcomePanel != null) welcomePanel.SetActive(false);
            if (trainingHudPanel != null) trainingHudPanel.SetActive(false);
            if (spotlightRoot != null) spotlightRoot.SetActive(false);
            gameObject.SetActive(false);
        }

        public void RefreshLocalizedTexts()
        {
            if (!gameObject.activeSelf) return;
            if (_mode == TutorialMode.LobbyTour) ApplyTourStep();
            else if (_mode == TutorialMode.CombatTraining)
                UpdateTrainingProgress(_lastTrainStep, _lastTrainProgress, _lastTrainCounter, _lastDoneE, _lastDoneQ);
        }

        public void OnClickStartTutorial() => OutbreakUIManager.Instance?.StartFullTutorial();
        public void OnClickSkipTutorial() => OutbreakUIManager.Instance?.SkipTutorial();

        public void NextStep()
        {
            if (_step >= LobbyTourSteps.Length - 1)
            {
                Finish();
                return;
            }
            _step++;
            OutbreakUIManager.Instance?.PlayClickSFX();
            ApplyTourStep();
        }

        public void Finish() => OutbreakUIManager.Instance?.CompleteTutorialOnboarding();
    }
}
