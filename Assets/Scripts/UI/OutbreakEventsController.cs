using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using Outbreak.Core;
using Outbreak.Gameplay;

namespace Outbreak.UI
{
    /// <summary>
    /// Helper pointer-drag ringan untuk tiap sel huruf 9x9 pada minigame SIGNAL DECRYPT.
    /// </summary>
    public sealed class OutbreakWordCellTrigger : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerUpHandler
    {
        [SerializeField] private OutbreakEventsController controller;
        [SerializeField] private int row;
        [SerializeField] private int col;

        public void Init(OutbreakEventsController ctrl, int r, int c)
        {
            controller = ctrl;
            row = r;
            col = c;
        }

        public void OnPointerDown(PointerEventData eventData) => controller?.OnWordCellPointerDown(row, col);
        public void OnPointerEnter(PointerEventData eventData) => controller?.OnWordCellPointerEnter(row, col);
        public void OnPointerUp(PointerEventData eventData) => controller?.OnWordCellPointerUp(row, col);
    }

    [Serializable]
    public sealed class RangeTargetSlotUI
    {
        public GameObject root;
        public RectTransform rectTransform;
        public Image ringImage;
        public Image artImage;
        public GameObject tagRoot;
        public Image tagBorder;
        public TextMeshProUGUI tagText;
    }

    [Serializable]
    public sealed class EventShopCardUI
    {
        public GameObject selectedBorder;
        public Image topAccent;
        public TextMeshProUGUI subText;
        public Image buyBtnImage;
        public TextMeshProUGUI costText;
    }

    /// <summary>
    /// [OOP: Composition &amp; Single Responsibility — Controller UI Inti OUTBREAK Events Hub]
    /// Mengoordinasikan siklus hidup Popup Events Hub, navigasi 4 tab, header/sidebar,
    /// dan penyaluran hadiah event. Presenter tiap minigame dipisahkan rapi ke file partial:
    /// - OutbreakEventsController.DeadeyeRange.cs (Tab 0: Deadeye Range)
    /// - OutbreakEventsController.SignalDecrypt.cs (Tab 1: Signal Decrypt 9x9 — 4 Arah)
    /// - OutbreakEventsController.GridAndShop.cs (Tab 2: Outbreak Grid Bo3 &amp; Tab 3: Event Shop)
    /// </summary>
    public sealed partial class OutbreakEventsController : MonoBehaviour
    {
        [Header("Core References")]
        [SerializeField] private OutbreakUIManager uiManager;
        [SerializeField] private GameObject eventsPopupRoot;

        [Header("Header & Sidebar")]
        [SerializeField] private TextMeshProUGUI headerCashText;
        [SerializeField] private TextMeshProUGUI headerTokensText;
        [SerializeField] private TextMeshProUGUI pageTitleText;
        [SerializeField] private TextMeshProUGUI pageSubText;
        [SerializeField] private Image[] sidebarTabImages;
        [SerializeField] private TextMeshProUGUI[] sidebarTabTitleTexts;
        [SerializeField] private TextMeshProUGUI[] sidebarTabSubTexts;
        [SerializeField] private GameObject[] sidebarTabBadges;
        [SerializeField] private Image eventShopNavImage;
        [SerializeField] private TextMeshProUGUI eventShopNavTitleText;
        [SerializeField] private TextMeshProUGUI eventShopNavSubText;
        [SerializeField] private Sprite navActiveSprite;
        [SerializeField] private Sprite navInactiveSprite;
        [SerializeField] private Sprite btnGoldSprite;
        [SerializeField] private Sprite btnDarkSprite;
        [SerializeField] private Sprite btnGreenSprite;

        [Header("4 Tab Content Pages")]
        [SerializeField] private GameObject[] pageRoots; // 0=Range, 1=Word, 2=Grid, 3=Shop

        [Header("Tab 0: Deadeye Range")]
        [SerializeField] private RectTransform rangeArenaRect;
        [SerializeField] private TextMeshProUGUI rangeTimerText;
        [SerializeField] private TextMeshProUGUI rangeScoreText;
        [SerializeField] private TextMeshProUGUI rangeComboText;
        [SerializeField] private TextMeshProUGUI rangeBestText;
        [SerializeField] private TextMeshProUGUI rangeTipText;
        [SerializeField] private TextMeshProUGUI rangePlayBtnText;
        [SerializeField] private Image[] rangeDiffBtnImages;
        [SerializeField] private TextMeshProUGUI[] rangeDiffNameTexts;
        [SerializeField] private TextMeshProUGUI[] rangeDiffSubTexts;
        [SerializeField] private RangeTargetSlotUI[] rangeTargetSlots;
        [SerializeField] private Sprite walkerSprite;
        [SerializeField] private Sprite runnerSprite;
        [SerializeField] private Sprite toxicSprite;
        [SerializeField] private Sprite survivorHelmetSprite;

        [Header("Tab 1: Signal Decrypt (9x9 Word Radar)")]
        [SerializeField] private Image[] wordCellBgImages; // length 81 (row * 9 + col)
        [SerializeField] private Image[] wordCellBorderImages;
        [SerializeField] private TextMeshProUGUI[] wordCellTexts;
        [SerializeField] private Image[] wordListBgImages; // length 6
        [SerializeField] private Image[] wordListBorderImages;
        [SerializeField] private TextMeshProUGUI[] wordListTexts;
        [SerializeField] private TextMeshProUGUI wordFoundCountText;
        [SerializeField] private TextMeshProUGUI wordStatusText;

        [Header("Tab 2: Outbreak Grid (Bo3 3x3 vs Zombie AI)")]
        [SerializeField] private Image[] gridCellBgImages; // length 9
        [SerializeField] private Image[] gridCellBorderImages;
        [SerializeField] private Image[] gridCellArtImages;
        [SerializeField] private TextMeshProUGUI gridSurvivorScoreText;
        [SerializeField] private TextMeshProUGUI gridAiScoreText;
        [SerializeField] private Image gridStatusBg;
        [SerializeField] private Image gridStatusBorder;
        [SerializeField] private TextMeshProUGUI gridStatusText;

        [Header("Tab 3: Event Shop (6 Exclusive Rewards)")]
        [SerializeField] private EventShopCardUI[] shopOfferCards;

        // ==================== KOMPOSISI 3 MINIGAME OOP ====================
        private readonly DeadeyeRangeEvent _rangeGame = new DeadeyeRangeEvent();
        private readonly SignalDecryptEvent _wordGame = new SignalDecryptEvent();
        private readonly OutbreakGridEvent _gridGame = new OutbreakGridEvent();

        private int _activeTab;
        private int _selectedShopOffer;
        private bool _isDraggingWord;
        private int _dragStartR = -1, _dragStartC = -1;
        private int _dragCurR = -1, _dragCurC = -1;
        private int _clickAnchorR = -1, _clickAnchorC = -1;
        private Coroutine _gridAiRoutine;
        private bool _eventsBound;

        private static readonly Color ColInk = new Color(0.031f, 0.031f, 0.039f, 1f);
        private static readonly Color ColGold = new Color(1f, 0.824f, 0.102f, 1f);
        private static readonly Color ColGreen = new Color(0.337f, 0.788f, 0.149f, 1f);
        private static readonly Color ColGreenBright = new Color(0.545f, 1f, 0.439f, 1f);
        private static readonly Color ColRed = new Color(0.851f, 0.137f, 0.137f, 1f);
        private static readonly Color ColBlue = new Color(0.408f, 0.769f, 1f, 1f);
        private static readonly Color ColCellIdle = new Color(0.106f, 0.110f, 0.125f, 1f);
        private static readonly Color ColCellBorderIdle = new Color(0.188f, 0.192f, 0.220f, 1f);
        private static readonly Color ColCellFoundBg = new Color(0.133f, 0.361f, 0.102f, 1f);
        private static readonly Color ColWinCellBg = new Color(0.212f, 0.169f, 0.043f, 1f);
        private static readonly Color ColMuted = new Color(0.604f, 0.604f, 0.627f, 1f);
        private static readonly Color ColSoft = new Color(0.788f, 0.765f, 0.710f, 1f);

        private static string Tr(string s) => OutbreakLocalization.Tr(s);

        public int ActiveTab => _activeTab;
        public DeadeyeRangeEvent RangeGame => _rangeGame;
        public SignalDecryptEvent WordGame => _wordGame;
        public OutbreakGridEvent GridGame => _gridGame;

        private void Awake()
        {
            if (uiManager == null) uiManager = FindFirstObjectByType<OutbreakUIManager>(FindObjectsInactive.Include);
            BindMinigameRewards();
        }

        private void BindMinigameRewards()
        {
            if (_eventsBound) return;
            _eventsBound = true;
            _rangeGame.RewardEarned += OnAnyEventRewardEarned;
            _wordGame.RewardEarned += OnAnyEventRewardEarned;
            _gridGame.RewardEarned += OnAnyEventRewardEarned;
        }

        private void OnAnyEventRewardEarned(EventRewardPayload payload)
        {
            uiManager?.GrantEventReward(payload);
            RefreshHeaderAndSidebar();
            if (_activeTab == 3) RefreshEventShopView();
        }

        public void OnOpenPopup(int initialTab = 0)
        {
            BindMinigameRewards();
            _activeTab = Mathf.Clamp(initialTab, 0, 3);
            if (_rangeGame.IsRunning) _rangeGame.ResetGame();
            RefreshAll();
        }

        public void OnClosePopup()
        {
            if (_rangeGame.IsRunning) _rangeGame.ResetGame();
            if (_gridAiRoutine != null) { StopCoroutine(_gridAiRoutine); _gridAiRoutine = null; _gridGame.CancelPendingAiTurn(); }
            _isDraggingWord = false;
            _clickAnchorR = _clickAnchorC = -1;
        }

        private void Update()
        {
            if (eventsPopupRoot == null || !eventsPopupRoot.activeInHierarchy) return;
            if (_activeTab == 0 && _rangeGame.IsRunning)
            {
                _rangeGame.Tick(Time.unscaledDeltaTime);
                RefreshRangeView();
            }
        }

        // ==================== TAB NAVIGATION & HEADER ====================
        public void SelectTab0() => SelectTab(0);
        public void SelectTab1() => SelectTab(1);
        public void SelectTab2() => SelectTab(2);
        public void SelectTab3() => SelectTab(3);

        public void SelectTab(int tabIndex)
        {
            uiManager?.PlayClickSFX();
            if (_rangeGame.IsRunning && tabIndex != 0) _rangeGame.ResetGame();
            if (_gridAiRoutine != null && tabIndex != 2) { StopCoroutine(_gridAiRoutine); _gridAiRoutine = null; _gridGame.CancelPendingAiTurn(); }
            _isDraggingWord = false;
            _clickAnchorR = _clickAnchorC = -1;
            _activeTab = Mathf.Clamp(tabIndex, 0, 3);
            RefreshAll();
        }

        public void RefreshAll()
        {
            RefreshHeaderAndSidebar();
            if (pageRoots != null)
            {
                for (int i = 0; i < pageRoots.Length; i++)
                    if (pageRoots[i] != null) pageRoots[i].SetActive(i == _activeTab);
            }

            if (pageTitleText != null)
            {
                pageTitleText.text = _activeTab switch
                {
                    0 => Tr("DEADEYE RANGE"),
                    1 => Tr("SIGNAL DECRYPT"),
                    2 => Tr("OUTBREAK GRID"),
                    _ => Tr("EVENT SHOP")
                };
            }
            if (pageSubText != null)
            {
                pageSubText.text = _activeTab switch
                {
                    0 => Tr("30 sec live zombie shooting range  •  shoot zombies, spare survivors!"),
                    1 => Tr("Drag horizontally, vertically, or diagonally (/ \\) on the 9x9 radar!"),
                    2 => Tr("Best-of-3 tactical 3x3 duel  •  Red Helmet vs Walker Zombie AI!"),
                    _ => Tr("Spend Event Tokens on exclusive bundles, Hero Upgrades & Hero Contracts!")
                };
            }

            RefreshRangeView();
            RefreshWordView();
            RefreshGridView();
            RefreshEventShopView();
        }

        private void RefreshHeaderAndSidebar()
        {
            int cash = uiManager != null ? uiManager.Cash : 0;
            int tokens = uiManager != null ? uiManager.EventTokens : 0;
            if (headerCashText != null) headerCashText.text = cash.ToString("N0").Replace(',', '.');
            if (headerTokensText != null) headerTokensText.text = $"{tokens} {Tr("TOKENS")}";

            if (sidebarTabImages != null)
            {
                for (int i = 0; i < sidebarTabImages.Length; i++)
                {
                    bool act = (_activeTab == i);
                    if (sidebarTabImages[i] != null)
                        sidebarTabImages[i].sprite = act ? navActiveSprite : navInactiveSprite;
                    if (sidebarTabTitleTexts != null && i < sidebarTabTitleTexts.Length && sidebarTabTitleTexts[i] != null)
                        sidebarTabTitleTexts[i].color = act ? Color.white : ColSoft;
                    if (sidebarTabSubTexts != null && i < sidebarTabSubTexts.Length && sidebarTabSubTexts[i] != null)
                        sidebarTabSubTexts[i].color = act ? new Color(1f, 0.91f, 0.72f, 1f) : ColMuted;
                    if (sidebarTabBadges != null && i < sidebarTabBadges.Length && sidebarTabBadges[i] != null)
                        sidebarTabBadges[i].SetActive(!act);
                }
            }

            bool shopAct = (_activeTab == 3);
            if (eventShopNavImage != null)
                eventShopNavImage.sprite = shopAct ? navActiveSprite : btnGoldSprite;
            if (eventShopNavTitleText != null)
                eventShopNavTitleText.color = shopAct ? Color.white : ColInk;
            if (eventShopNavSubText != null)
            {
                eventShopNavSubText.text = $"{tokens} {Tr("TOKENS READY")}";
                eventShopNavSubText.color = shopAct ? new Color(1f, 0.894f, 0.608f, 1f) : new Color(0.169f, 0.118f, 0.016f, 1f);
            }
        }
    }
}
