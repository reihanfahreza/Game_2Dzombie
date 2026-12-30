using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using TMPro.EditorUtilities;
using Outbreak.UI;

[InitializeOnLoad]
public static class OutbreakSceneBuilder
{
    private const string BuildVersion = "v14_kit7_zombie_bars_and_toasts";
    private const string BaseAssetPath = "Assets/UI/OutbreakUI";
    private const string PrefabSavePath = "Assets/UI/Prefabs";
    private const string SceneSavePath = "Assets/Scenes/OutbreakUIScene.unity";
    private const string VersionFilePath = "Assets/Scenes/OutbreakUIScene.version";

    // Exact Palette from build2.py / build3.py
    private static readonly Color ColorInk = Hex("#0B0B0B");
    private static readonly Color ColorDarah = Hex("#B30000");
    private static readonly Color ColorMarun = Hex("#700000");
    private static readonly Color ColorBone = Hex("#F2EEE6");
    private static readonly Color ColorHazard = Hex("#F2C200");
    private static readonly Color ColorToxic = Hex("#5AA000");
    private static readonly Color ColorGold = Hex("#FFD21A");
    private static readonly Color ColorMuted = Hex("#9A9AA0");
    private static readonly Color ColorFooterVer = Hex("#8C8C90");
    private static readonly Color ColorBodyText = Hex("#DAD5CA");
    private static readonly Color ColorDarkText = Hex("#161616");
    private static readonly Color ColorHintText = Hex("#A8A8AD");
    private static readonly Color ColorSubText = Hex("#B5B0A6");
    private static readonly Color ColorPauseSub = Hex("#C9C3B5");
    private static readonly Color ColorOffRed = Hex("#E05555");
    private static readonly Color ColorBroke = Hex("#FF6A6A");
    private static readonly Color ColorWhite = Color.white;

    // Gun art moved out of 10_game_art_png in kit 7. Index = gun: 0 LUCKY, 1 HAZMAT, 2 BUTCHER.
    internal static readonly string[] GunArtPaths =
    {
        "17_senjata/png/gun_lucky.png",
        "17_senjata/png/gun_hazmat.png",
        "17_senjata/png/gun_butcher.png"
    };
    private static readonly string[] GunSilhouettePaths =
    {
        "17_senjata/png/sil_lucky.png",
        "17_senjata/png/sil_hazmat.png",
        "17_senjata/png/sil_butcher.png"
    };

    private static TMP_FontAsset _defaultFont;

    static OutbreakSceneBuilder()
    {
        EditorApplication.delayCall += () =>
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            string currentVer = File.Exists(VersionFilePath) ? File.ReadAllText(VersionFilePath).Trim() : "";
            if (!File.Exists(SceneSavePath) || currentVer != BuildVersion)
            {
                Debug.Log("[OutbreakUI] Auto-building modular Rakit UI Scene (" + BuildVersion + ")...");
                BuildCompleteUIScene();
            }
        };
    }

    [MenuItem("Outbreak UI/2. Build Complete Outbreak UI Scene & Prefabs")]
    public static void BuildCompleteUIScene()
    {
        // The Studio's test & demo choices live on the scene's manager, so a rebuild carries them over
        StudioSettings studioSettings = ReadStudioSettings();

        EnsureTMPFont();
        EnsureModularBarParts();
        OutbreakUIImporter.SetupSpritesAndSlicing();
        EnsureTMPFont();

        if (!Directory.Exists(PrefabSavePath))
            Directory.CreateDirectory(PrefabSavePath);

        string sceneDir = Path.GetDirectoryName(SceneSavePath);
        if (!string.IsNullOrEmpty(sceneDir) && !Directory.Exists(sceneDir))
            Directory.CreateDirectory(sceneDir);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera
        GameObject cameraObj = new GameObject("Main Camera");
        Camera cam = cameraObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = ColorInk;
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cameraObj.transform.position = new Vector3(0, 0, -10);
        cameraObj.tag = "MainCamera";
        cameraObj.AddComponent<AudioListener>(); // without a listener Unity plays no sound at all

        // EventSystem (compatible with both Input System & Old Input Manager)
        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        var inputSysType = System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputSysType != null)
            eventSystem.AddComponent(inputSysType);
        else
            eventSystem.AddComponent<StandaloneInputModule>();

        // Master Canvas (1920x1080)
        GameObject canvasObj = new GameObject("OutbreakCanvas");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<GraphicRaycaster>();

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        OutbreakUIManager uiManager = canvasObj.AddComponent<OutbreakUIManager>();
        ApplyStudioSettings(uiManager, studioSettings);
        List<TextMeshProUGUI> moneyDisplays = new List<TextMeshProUGUI>();

        // Dynamic mission UI references
        MissionPinUI[] missionPins;
        TextMeshProUGUI[] missionTitleTxts, missionObjTxts, missionTimeTxts, missionRewardTxts;
        OutbreakButton missionDiffBadge, missionCardPlayBtn;
        Button missionCardPlayBtnComp;
        Image missionDiffBadgeImg;
        TextMeshProUGUI[] hudObjTitleTxts, hudObjCountTxts, hudTimerTxts;
        OutbreakSwitch setFullscreenSw, setHdSw;
        Image setSoundImg;
        Image[] sfxVolumeSegs, musicVolumeSegs;
        TextMeshProUGUI langLabelTxt;

        // Build all 13 screens + every modal and popup
        GameObject splashObj = BuildSplashScreen(canvasObj.transform, uiManager);
        GameObject loadingObj = BuildLoadingScreen(canvasObj.transform, uiManager);
        GameObject mainMenuAlertBadge;
        GameObject mainMenuObj = BuildMainMenuScreen(canvasObj.transform, uiManager, moneyDisplays,
            out missionPins, out missionTitleTxts, out missionDiffBadge, out missionDiffBadgeImg,
            out missionObjTxts, out missionTimeTxts, out missionRewardTxts, out missionCardPlayBtn, out missionCardPlayBtnComp,
            out mainMenuAlertBadge);
        GameObject heroesObj = BuildHeroesScreen(canvasObj.transform, uiManager, moneyDisplays, out ItemScreenUI heroesUI);
        GameObject gunsObj = BuildGunsScreen(canvasObj.transform, uiManager, moneyDisplays, out ItemScreenUI gunsUI);
        GameObject howToPlayObj = BuildHowToPlayScreen(canvasObj.transform, uiManager, moneyDisplays);
        GameObject aboutObj = BuildAboutScreen(canvasObj.transform, uiManager, moneyDisplays);
        GameObject settingsObj = BuildSettingsScreen(canvasObj.transform, uiManager, moneyDisplays,
            out setFullscreenSw, out setHdSw, out sfxVolumeSegs, out musicVolumeSegs, out setSoundImg, out langLabelTxt);
        GameObject shopObj = BuildShopScreen(canvasObj.transform, uiManager, moneyDisplays,
            out ShopCardUI[] shopCards, out TextMeshProUGUI[] shopDetTitles, out Image shopDetArt,
            out TextMeshProUGUI shopDetDesc1, out TextMeshProUGUI shopDetDesc2,
            out TextMeshProUGUI[] shopDetEffects, out TextMeshProUGUI[] shopDetOwneds,
            out TextMeshProUGUI shopQtyTxt, out Image shopBuyBtnImg, out TextMeshProUGUI[] shopBuyPrices);
        GameObject dailyObj = BuildDailyRewardScreen(canvasObj.transform, uiManager, moneyDisplays,
            out DailyCardUI[] dailyCards, out TextMeshProUGUI[] streakDayTxts, out TextMeshProUGUI streakProgTxt,
            out Image[] streakSegs, out TextMeshProUGUI[] dailyTimerTxts,
            out OutbreakButton dailyClaimBtn, out TextMeshProUGUI dailyBottomHintTxt);
        GameObject topUpObj = BuildTopUpScreen(canvasObj.transform, uiManager, moneyDisplays);
        GameObject hudObj = BuildGameplayHUDScreen(canvasObj.transform, uiManager, out hudObjTitleTxts, out hudObjCountTxts, out hudTimerTxts);
        GameObject missionLoadingObj = BuildMissionLoadingScreen(canvasObj.transform);

        GameObject overlayObj = CreateModalOverlay(canvasObj.transform);
        GameObject pauseModal = BuildPauseModal(overlayObj.transform, uiManager,
            out OutbreakSwitch pauseSoundSw, out OutbreakSwitch pauseMusicSw, out Image pauseSoundImg);
        GameObject winModal = BuildWinModal(overlayObj.transform, uiManager,
            out Image winStars, out TextMeshProUGUI[] winTimeTxts, out TextMeshProUGUI[] winHpTxts, out TextMeshProUGUI[] winKillsTxts,
            out TextMeshProUGUI[] winRewardTxts, out GameObject winBanner, out TextMeshProUGUI winBannerTxt);
        GameObject loseModal = BuildLoseModal(overlayObj.transform, uiManager,
            out TextMeshProUGUI loseObjTitle, out TextMeshProUGUI[] loseObjCountTxts, out TextMeshProUGUI[] loseReasonTxts, out Image loseReasonIcon,
            out Image loseProgress, out TextMeshProUGUI loseTip);

        // Popups from OUTBREAK_UI_KIT 5 + 6 (build5.py)
        GameObject confirmBuyPopup = BuildConfirmBuyPopup(overlayObj.transform, uiManager,
            out Image cBuyArt, out TextMeshProUGUI[] cBuyNames, out TextMeshProUGUI cBuySub, out TextMeshProUGUI[] cBuyPrices);
        GameObject notEnoughCashPopup = BuildNotEnoughCashPopup(overlayObj.transform, uiManager,
            out TextMeshProUGUI nCashMsg, out Image[] nCashSegs, out TextMeshProUGUI nCashYours, out TextMeshProUGUI nCashPrice);
        GameObject purchaseSuccessPopup = BuildPurchaseSuccessPopup(overlayObj.transform, uiManager,
            out TextMeshProUGUI[] pSuccTitles, out Image pSuccArt, out TextMeshProUGUI[] pSuccItems, out TextMeshProUGUI pSuccSub);
        GameObject confirmQuitPopup = BuildConfirmQuitPopup(overlayObj.transform, uiManager);
        GameObject unlockPopup = BuildUnlockSuccessPopup(overlayObj.transform, uiManager, out Image unlockArt, out TextMeshProUGUI[] unlockNames);
        GameObject revivePopup = BuildRevivePopup(overlayObj.transform, uiManager, out TextMeshProUGUI reviveHave, out TextMeshProUGUI[] reviveCount, out Image reviveRing);
        GameObject quitGamePopup = BuildQuitGamePopup(overlayObj.transform, uiManager);

        OutbreakTutorialOverlay tutorial = BuildTutorialOverlay(canvasObj.transform);
        BuildToast(canvasObj.transform, uiManager);

        var allObjTitles = new List<TextMeshProUGUI>(hudObjTitleTxts);
        if (loseObjTitle != null) allObjTitles.Add(loseObjTitle);

        uiManager.AssignScreens(
            splashObj, loadingObj, mainMenuObj, heroesObj, gunsObj,
            howToPlayObj, aboutObj, settingsObj, topUpObj, shopObj, dailyObj,
            hudObj, missionLoadingObj, overlayObj, pauseModal, winModal, loseModal,
            moneyDisplays.ToArray()
        );

        uiManager.AssignMissionSystem(
            missionPins, missionTitleTxts, missionDiffBadge, missionDiffBadgeImg,
            missionObjTxts, missionTimeTxts, missionRewardTxts,
            missionCardPlayBtn, missionCardPlayBtnComp,
            allObjTitles.ToArray(), hudObjCountTxts, hudTimerTxts,
            winRewardTxts, loseObjCountTxts
        );

        uiManager.AssignResultModals(
            winStars, LoadSpriteSet("06_icons_ui/png/stars_{0}of3.png", 1, 3), winTimeTxts, winHpTxts, winKillsTxts, winBanner, winBannerTxt,
            loseReasonTxts, loseReasonIcon, LoadSprite("06_icons_ui/png/uiicon_clock.png"), LoadSprite("10_game_art_png/w_skull.png"), loseProgress, loseTip
        );

        uiManager.AssignSettingsSystem(
            setFullscreenSw, setHdSw, sfxVolumeSegs, musicVolumeSegs,
            LoadSprite("13_rakit_parts/volume_seg_on.png"), LoadSprite("13_rakit_parts/volume_seg_off.png"),
            pauseSoundSw, pauseMusicSw,
            setSoundImg, pauseSoundImg,
            LoadSprite("07_stats_bars/ikon/ikon_sound_on_chip.png"),
            LoadSprite("07_stats_bars/ikon/ikon_sound_off_chip.png"),
            langLabelTxt
        );

        uiManager.AssignItemScreens(
            gunsUI, heroesUI,
            new[] { LoadSprite(GunArtPaths[0]), LoadSprite(GunArtPaths[1]), LoadSprite(GunArtPaths[2]) },
            LoadSprite("10_game_art_png/hero_run.png"), LoadSprite("10_game_art_png/sil_hero.png"),
            LoadSprite("13_rakit_parts/name_strip_450x100.png"), LoadSprite("13_rakit_parts/name_strip_dark.png"),
            LoadSprite("13_rakit_parts/slot_strip_red.png"), LoadSprite("13_rakit_parts/slot_strip_dark.png"),
            LoadButtonSkin("green", "L"), LoadButtonSkin("dark", "L")
        );

        uiManager.AssignNewPopups(unlockPopup, revivePopup, quitGamePopup, tutorial, unlockArt, unlockNames, reviveHave, reviveCount, reviveRing);

        uiManager.AssignShopAndDailySystems(
            shopCards, shopDetTitles, shopDetArt, shopDetDesc1, shopDetDesc2,
            shopDetEffects, shopDetOwneds, shopQtyTxt, shopBuyPrices, shopBuyBtnImg,
            LoadSprite("15_button_states/png/btn_green_L_normal_blank.png"),
            LoadSprite("15_button_states/png/btn_dark_L_normal_blank.png"),
            dailyCards, streakDayTxts, streakProgTxt, streakSegs,
            null, null,
            dailyTimerTxts, dailyClaimBtn, dailyBottomHintTxt, mainMenuAlertBadge
        );

        uiManager.AssignPopupsSystem(
            confirmBuyPopup, notEnoughCashPopup, purchaseSuccessPopup, confirmQuitPopup,
            cBuyArt, cBuyNames, cBuySub, cBuyPrices,
            nCashMsg, nCashSegs, nCashYours, nCashPrice,
            pSuccTitles, pSuccArt, pSuccItems, pSuccSub
        );

        OutbreakSceneUpdater.ApplyHeroRoster(uiManager.transform, uiManager); // ERIKA / HANK frames, art and hero displays
        uiManager.RefreshGunsUI();
        uiManager.RefreshHeroesUI();

        // Show MainMenu in Edit Mode so the user immediately sees the assembled UI;
        // on Play, OutbreakUIManager starts from Splash -> Loading -> MainMenu.
        splashObj.SetActive(false);
        loadingObj.SetActive(false);
        mainMenuObj.SetActive(true);
        heroesObj.SetActive(false);
        gunsObj.SetActive(false);
        howToPlayObj.SetActive(false);
        aboutObj.SetActive(false);
        settingsObj.SetActive(false);
        shopObj.SetActive(false);
        dailyObj.SetActive(false);
        topUpObj.SetActive(false);
        hudObj.SetActive(false);
        missionLoadingObj.SetActive(false);
        overlayObj.SetActive(false);
        tutorial.gameObject.SetActive(false);

        EditorSceneManager.SaveScene(scene, SceneSavePath);
        File.WriteAllText(VersionFilePath, BuildVersion);

        PrefabUtility.SaveAsPrefabAsset(canvasObj, Path.Combine(PrefabSavePath, "OutbreakMasterCanvas.prefab"));

        // Ensure scene is in EditorBuildSettings
        var buildScenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!buildScenes.Exists(s => s.path == SceneSavePath))
        {
            buildScenes.Insert(0, new EditorBuildSettingsScene(SceneSavePath, true));
            EditorBuildSettings.scenes = buildScenes.ToArray();
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[OutbreakUI] Complete Rakit UI (13 screens + all modals, kit 7) built and saved to " + SceneSavePath);
    }

    private struct StudioSettings
    {
        public bool found;
        public int startProfile;
        public bool dailyTestMode;
        public int startLanguage;
    }

    private static StudioSettings ReadStudioSettings()
    {
        var settings = new StudioSettings();
        if (!File.Exists(SceneSavePath)) return settings;

        EditorSceneManager.OpenScene(SceneSavePath, OpenSceneMode.Single);
        var previous = Object.FindFirstObjectByType<OutbreakUIManager>(FindObjectsInactive.Include);
        if (previous == null) return settings;

        var so = new SerializedObject(previous);
        settings.found = true;
        settings.startProfile = so.FindProperty("startProfile").enumValueIndex;
        settings.dailyTestMode = so.FindProperty("dailyTestMode").boolValue;
        settings.startLanguage = so.FindProperty("startLanguage").enumValueIndex;
        return settings;
    }

    private static void ApplyStudioSettings(OutbreakUIManager uiManager, StudioSettings settings)
    {
        if (!settings.found) return;

        var so = new SerializedObject(uiManager);
        so.FindProperty("startProfile").enumValueIndex = settings.startProfile;
        so.FindProperty("dailyTestMode").boolValue = settings.dailyTestMode;
        so.FindProperty("startLanguage").enumValueIndex = settings.startLanguage;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    #region 00 - Splash RRBY (Modular Rakit Assembly)

    private static GameObject BuildSplashScreen(Transform parent, OutbreakUIManager uiManager)
    {
        GameObject s = CreateScreenRoot("00_SplashRRBY", parent);
        BuildMenuBackground(s.transform);

        // Separate modular top & bottom red striped banners + independent full-width yellow-black hazard lines
        Img(s.transform, "TopBar", "13_rakit_parts/rrby_red_bar_top.png", 0, 0, 1920, 72);
        Img(s.transform, "TopHazardLine", "13_rakit_parts/hazard_line_full.png", 0, 72, 1920, 18);
        Img(s.transform, "BottomBar", "13_rakit_parts/rrby_red_bar_bottom.png", 0, 1008, 1920, 72);
        Img(s.transform, "BottomHazardLine", "13_rakit_parts/hazard_line_full.png", 0, 990, 1920, 18);

        // Center red glow + RRBY 3D logo wordmark + PROJECT text + divider line & yellow diamond
        Img(s.transform, "CenterGlow", "13_rakit_parts/glow_red.png", 960 - 320, 420 - 320, 640, 640);
        Img(s.transform, "RRBY_Logo", "13_rakit_parts/rrby_logo.png", 580, 262, 760, 277);
        SvgText(s.transform, "ProjectTitle", 960, 720, "P R O J E C T", 116, ColorBone, "middle", true);
        ColorRect(s.transform, "RedDividerLine", 520, 770, 880, 5, ColorDarah);
        Img(s.transform, "YellowDiamond", "13_rakit_parts/rrby_diamond.png", 960 - 26, 772 - 24, 52, 48);

        // Make background clickable to skip splash during Play mode without blocking individual UI element selection in Scene view
        Transform bgPhoto = s.transform.Find("Background_4Layer/BG_1_DarkPhoto");
        if (bgPhoto != null)
        {
            Image bgImg = bgPhoto.GetComponent<Image>();
            if (bgImg != null)
            {
                bgImg.raycastTarget = true;
                Button skip = bgImg.gameObject.AddComponent<Button>();
                skip.transition = Selectable.Transition.None;
                UnityEventTools.AddPersistentListener(skip.onClick, new UnityAction(uiManager.NavToLoading));
            }
        }
        return s;
    }

    #endregion

    #region 01 - Loading Screen (build3.py -> layer_loading)

    private static GameObject BuildLoadingScreen(Transform parent, OutbreakUIManager uiManager)
    {
        GameObject s = CreateScreenRoot("01_LoadingScreen", parent);

        // Background + dark overlay + splatters + vignette
        Img(s.transform, "BG_Game", "02_background/bg_game.jpg", 0, 0, 1920, 1080);
        ColorRect(s.transform, "DarkOverlay", 0, 0, 1920, 1080, new Color(0f, 0f, 0f, 0.62f));
        Img(s.transform, "BG_Splatters", "02_background/bg_3_cipratan_darah.png", 0, 0, 1920, 1080);
        Img(s.transform, "BG_Vignette", "02_background/bg_4_vignette.png", 0, 0, 1920, 1080);

        // Top & bottom hazard bands
        Img(s.transform, "HazardTop", "13_rakit_parts/hazard_band_top.png", 0, 0, 1920, 32);
        Img(s.transform, "HazardBottom", "13_rakit_parts/hazard_band_bottom.png", 0, 1048, 1920, 32);

        // Center skull, wordmark & tagline
        Img(s.transform, "LogoGlow", "13_rakit_parts/glow_red.png", 960 - 320, 300 - 320, 640, 640);
        ImgScaled(s.transform, "SkullBig", "10_game_art_png/skull_big.png", 960f - 216f * 0.95f * 0.5f, 100f, 0.95f);
        ImgScaled(s.transform, "LogoWord", "10_game_art_png/logo_word.png", 960f - 378f * 1.5f * 0.5f, 356f, 1.5f);
        SvgText(s.transform, "Tagline", 960, 520, "Survive in a city that fell apart.", 30, ColorBodyText, "middle", true);

        // Loading bar (bx=360, by=700, bw=1200, bh=84, n=40)
        float bx = 360f, by = 700f, bw = 1200f;
        int n = 40, k = 27; // 68%
        float step = (bw - 40f) / n; // 29px
        Img(s.transform, "LoadingFrame", "13_rakit_parts/loading_frame.png", bx - 4, by - 4, 1218, 102);

        Sprite segRed = LoadSprite("13_rakit_parts/loading_seg_red.png");
        Sprite segHead = LoadSprite("13_rakit_parts/loading_seg_head.png");
        Sprite segEmpty = LoadSprite("13_rakit_parts/loading_seg_empty.png");

        GameObject segsContainer = CreateGroup("LoadingSegments", s.transform);
        Image[] segments = new Image[n];
        for (int i = 0; i < n; i++)
        {
            float sx = bx + 20f + i * step;
            Sprite sp = (i == k - 1) ? segHead : (i < k ? segRed : segEmpty);
            segments[i] = ImgSprite(segsContainer.transform, $"Seg_{i:00}", sp, sx, by + 16f, 36f, 52f);
        }

        float tipx = bx + 20f + k * step;
        Image runnerShadow = Img(s.transform, "RunnerShadow", "13_rakit_parts/ellipse_black.png", tipx - 20f - 64f, by - 6f - 9f, 128f, 18f, false, 0.5f);
        Image runnerHero = ImgAutoH(s.transform, "RunnerHero", "10_game_art_png/hero_run.png", tipx - 120f, by - 128f, 186f, false);

        SvgText(s.transform, "TxtLoading", bx, by - 28f, "LOADING", 36, ColorWhite, "start", true);
        SvgText(s.transform, "TxtDots", bx + 190f, by - 18f, "...", 36, ColorHazard, "start", true); // midline-aligned, so it sits lower to reach the baseline
        TextMeshProUGUI[] pctTexts = SvgTextWithShadowPair(s.transform, "TxtPercent", bx + bw, by - 20f, "68%", 64, ColorGold, "end");

        // Tips Box (bx=360, y=850, bw=1200, h=110)
        Img(s.transform, "TipsBox", "13_rakit_parts/tips_box.png", bx - 4, 850 - 4, 1216, 126);
        Btn(s.transform, "Badge_TIP", bx + 24, 872, 110, 66, "TIP", "yellow", 34);
        Img(s.transform, "TipMedkitIcon", "06_icons_ui/png/uiicon_medkit.png", bx + 156, 880, 56, 56).preserveAspect = true;
        SvgText(s.transform, "TipLine1", bx + 236, 898, "Buy medkits in the SHOP and press E during a mission", 29, ColorWhite, "start", false);
        SvgText(s.transform, "TipLine2", bx + 236, 938, "to restore your health.", 29, ColorWhite, "start", false);
        SvgText(s.transform, "VersionText", 1880, 1038, "OUTBREAK  v0.1", 22, ColorFooterVer, "end", false);

        OutbreakLoadingScreen loader = s.AddComponent<OutbreakLoadingScreen>();
        loader.Setup(segments, segRed, segHead, segEmpty, pctTexts, runnerHero.rectTransform, runnerShadow.rectTransform, step, k);

        return s;
    }

    #endregion

    #region 02 - Main Menu (build3.py -> layer_main_menu)

    private static GameObject BuildMainMenuScreen(
        Transform parent, OutbreakUIManager uiManager, List<TextMeshProUGUI> moneyDisplays,
        out MissionPinUI[] missionPins,
        out TextMeshProUGUI[] missionTitleTxts,
        out OutbreakButton missionDiffBadge,
        out Image missionDiffBadgeImg,
        out TextMeshProUGUI[] missionObjTxts,
        out TextMeshProUGUI[] missionTimeTxts,
        out TextMeshProUGUI[] missionRewardTxts,
        out OutbreakButton missionCardPlayBtn,
        out Button missionCardPlayBtnComp,
        out GameObject mainMenuAlertBadge)
    {
        GameObject s = CreateScreenRoot("02_MainMenu", parent);

        // Map + top/bottom fades + dashed route
        Img(s.transform, "BG_Map", "02_background/bg_map.jpg", 0, 0, 1920, 1080);
        Img(s.transform, "TopFade", "13_rakit_parts/grad_top.png", 0, 100, 1920, 260);
        Img(s.transform, "BottomFade", "13_rakit_parts/grad_bottom.png", 0, 640, 1920, 440);
        Img(s.transform, "MapRoute", "13_rakit_parts/map_route.png", 0, 0, 1920, 1080);

        // 5 Interactive Mission Pins (Mission 1 unlocked initially; Missions 2..5 locked until sequential completion!)
        GameObject pinsGroup = CreateGroup("MissionPins", s.transform);
        missionPins = new MissionPinUI[]
        {
            BuildMissionPin(pinsGroup.transform, 5, 1592, 425, "NIGHTMARE", "w_skull", Hex("#FF8A8A"),
                "SLAY MUTANT BOSS", "100 ZOMBIE + TYRANT", "BOSS 0/1", "BOSS SLAIN", "BOSS 0/1", 300, 3000, false, uiManager.SelectMission5),
            BuildMissionPin(pinsGroup.transform, 4, 1107, 395, "EXPERT", "w_scythe", Hex("#8FD6FF"),
                "SURVIVE TOXIC FOG", "240 SEC • NO MEDKIT", "WAVE 1/6", "6/6 WAVES", "1/6 WAVES", 240, 1400, false, uiManager.SelectMission4),
            BuildMissionPin(pinsGroup.transform, 3, 618, 410, "HARD", "w_katana", Hex("#CD94FF"),
                "DEFEND BARRICADE", "KILL 65 • HP > 50%", "0/65", "65/65", "0/65", 180, 650, false, uiManager.SelectMission3),
            BuildMissionPin(pinsGroup.transform, 2, 768, 690, "NORMAL", "w_rifle", Hex("#C6F26B"),
                "SURVIVE 150 SEC", "4 WAVES • RUNNERS", "WAVE 1/4", "4/4 WAVES", "1/4 WAVES", 150, 300, false, uiManager.SelectMission2),
            BuildMissionPin(pinsGroup.transform, 1, 1222, 810, "EASY", "w_knife", Hex("#FFDD99"),
                "KILL 20 ZOMBIE", "90 SEC • BRIDGE ZONE", "0/20", "20/20", "0/20", 90, 100, true, uiManager.SelectMission1)
        };

        // Left Column: DAILY Card (40, 150, 250, 290)
        GameObject dailyGroup = CreateGroup("DailyCard", s.transform);
        Panel(dailyGroup.transform, "DailyPanel", 40, 150, 250, 290, true);
        Head(dailyGroup.transform, "DailyHead", 40, 150, 250, 56, "DAILY", 32, true);
        Img(dailyGroup.transform, "DailyGlow", "13_rakit_parts/glow_yellow.png", 165 - 86, 272 - 86, 172, 172, false, 0.7f);
        Img(dailyGroup.transform, "GiftIcon", "06_icons_ui/png/uiicon_gift.png", 105, 214, 120, 120);
        Btn(dailyGroup.transform, "Btn_CLAIM", 62, 362, 206, 56, "CLAIM", "green", 28, uiManager.NavToDailyReward);
        mainMenuAlertBadge = CreateGroup("DailyAlertBadge", dailyGroup.transform);
        Img(mainMenuAlertBadge.transform, "BadgeAlert", "13_rakit_parts/badge_red_20.png", 258 - 22, 178 - 22, 44, 44);
        SvgText(mainMenuAlertBadge.transform, "BadgeExcl", 258, 187, "!", 24, ColorWhite, "middle", false);

        // Left Column: SHOP Button (40, 462, 250, 78) - Opens 08_ShopScreen!
        Btn(s.transform, "Btn_SHOP", 40, 462, 250, 78, "SHOP", "yellow", 36, uiManager.NavToShop, 3f);
        Img(s.transform, "ShopMedkitIcon", "06_icons_ui/png/uiicon_medkit.png", 54, 476, 50, 50).preserveAspect = true;

        // Bottom-Left: Mission Detail Card (40, 590, 470, 360) - Updates dynamically when any mission pin is clicked!
        GameObject missionCard = CreateGroup("MissionDetailCard", s.transform);
        float mx = 40, my = 590, mw = 470, mh = 360;
        Panel(missionCard.transform, "MissionPanel", mx, my, mw, mh, true);
        missionTitleTxts = HeadWithPair(missionCard.transform, "MissionHead", mx, my, mw, 62, "MISSION 1", 36, true);
        GameObject diffBtnObj = BtnCustomSprite(missionCard.transform, "Badge_Difficulty", "13_rakit_parts/btn_mission_1_blank.png", mx + mw - 170, my + 10, 150, 42, "EASY", ColorInk, false, 20);
        missionDiffBadge = diffBtnObj.GetComponent<OutbreakButton>();
        missionDiffBadgeImg = diffBtnObj.GetComponent<Image>();

        missionObjTxts = BuildInfoRow(missionCard.transform, mx + 26, my + 80, "OBJECTIVE", "KILL 20 ZOMBIE", ColorWhite, 20,
            () => Img(missionCard.transform, "RowIcon_Skull", "10_game_art_png/w_skull.png", mx + 36, my + 86, 42, 42));
        missionTimeTxts = BuildInfoRow(missionCard.transform, mx + 26, my + 144, "TIME", "90 SEC • BRIDGE ZONE", ColorWhite, 19,
            () => Img(missionCard.transform, "RowIcon_Clock", "06_icons_ui/png/uiicon_clock.png", mx + 34, my + 148, 44, 44));
        missionRewardTxts = BuildInfoRow(missionCard.transform, mx + 26, my + 208, "REWARD", "+100", ColorGold, 26,
            () => MoneyIcon(missionCard.transform, "RowIcon_Money", mx + 28, my + 212, 56));

        GameObject playCardObj = Btn(missionCard.transform, "Btn_PLAY_Mission", mx + 26, my + 276, mw - 52, 66, "PLAY", "green", 42, uiManager.NavToGameplay);
        missionCardPlayBtn = playCardObj.GetComponent<OutbreakButton>();
        missionCardPlayBtnComp = playCardObj.GetComponent<Button>();

        // Locked mission: info rows dimmed, PLAY replaced by a lock + "CLEAR MISSION n"
        Image lockedDim = ColorRect(missionCard.transform, "LockedDim", mx + 3, my + 64, mw - 6, 208, new Color(0f, 0f, 0f, 0.45f));
        lockedDim.gameObject.SetActive(false);
        GameObject lockedHint = CreateGroup("LockedHint", missionCard.transform);
        Img(lockedHint.transform, "LockIcon", "13_rakit_parts/lock_icon.png", mx + 96 - 18, my + 309 - 22, 36, 43);
        TextMeshProUGUI lockedHintTxt = SvgText(lockedHint.transform, "LockedHintText", mx + mw * 0.5f + 26, my + 321, "CLEAR MISSION 1", 30, Hex("#B5B5BA"), "middle", false);
        lockedHint.SetActive(false);

        // Bottom-Right: GUNS + HEROES cards (same size, button inside the card)
        Image gunArtImg = BuildMenuCard(s.transform, "GunsCard", 1352, 772, 250, 258, "GUNS", GunArtPaths[0], false, uiManager.NavToGuns);
        BuildMenuCard(s.transform, "HeroesCard", 1630, 772, 250, 258, "HEROES", "10_game_art_png/hero_run.png", true, uiManager.NavToHeroes);

        uiManager.AssignMainMenuExtras(lockedDim.gameObject, lockedHint, lockedHintTxt, LoadSpriteSet("09_mission_pins/png/pin_stars_{0}of3.png", 1, 3), gunArtImg);

        // Header on top
        BuildHeader(s.transform, uiManager, moneyDisplays);

        return s;
    }

    private static Image BuildMenuCard(Transform parent, string name, float x, float y, float w, float h, string label, string artPath, bool isHero, UnityAction onClick)
    {
        GameObject card = CreateGroup(name, parent);
        float cx = x + w * 0.5f;
        Panel(card.transform, $"{name}Panel", x, y, w, h, true);
        Img(card.transform, $"{name}Glow", "13_rakit_parts/glow_red.png", cx - 92, y, 184, 184);
        if (isHero) Img(card.transform, $"{name}Shadow", "13_rakit_parts/ellipse_black.png", cx - 78, y + 147, 156, 22, false, 0.5f);
        Image art = FitSprite(card.transform, $"{name}Art", LoadSprite(artPath), cx, y + (isHero ? 96 : 92), w - 40, isHero ? 128 : 110, isHero);
        Btn(card.transform, $"Btn_{label}", x + 14, y + h - 82, w - 28, 62, label, "red", 34, onClick);
        return art;
    }

    private static MissionPinUI BuildMissionPin(
        Transform parent, int n, float cx, float cy, string diff, string weaponIcon, Color accentColor,
        string objText, string condText, string hudProg, string winProg, string loseProg, int timeSec, int rewardCash, bool startSelected, UnityAction onSelect)
    {
        GameObject pin = CreateGroup($"Pin_Mission_{n}_{diff}", parent);
        bool unlockedInitially = (n == 1);

        // Color-matched glow per mission!
        Image glowImg = Img(pin.transform, "PlayGlow", $"13_rakit_parts/pin_play_glow_{n}.png", cx - 120, cy - 120, 240, 240);
        glowImg.gameObject.SetActive(startSelected);

        Sprite hexSprite = LoadSprite($"13_rakit_parts/pin_hex_{n}.png");
        Sprite hexLockedSprite = LoadSprite("13_rakit_parts/pin_hex_locked.png");
        Image hexImg = ImgSprite(pin.transform, "PinHex", unlockedInitially ? hexSprite : hexLockedSprite, cx - 76, cy - 76, 156, 176);
        hexImg.raycastTarget = true;
        Button hexBtn = hexImg.gameObject.AddComponent<Button>();
        hexBtn.transition = Selectable.Transition.None;
        UnityEventTools.AddPersistentListener(hexBtn.onClick, onSelect);

        // Weapon icon scaled so max(w, h) == 76, centered at (cx, cy + 2); locked pins only show the padlock
        Image weaponImg = null;
        Sprite wSprite = LoadSprite($"10_game_art_png/{weaponIcon}.png");
        if (wSprite != null)
        {
            weaponImg = FitSprite(pin.transform, "WeaponIcon", wSprite, cx, cy + 2f, 76f, 76f);
            weaponImg.gameObject.SetActive(unlockedInitially);
        }

        // Lock icon overlay for locked missions (Missions 2..5 initially locked)
        Image lockImg = Img(pin.transform, "LockOverlay", "13_rakit_parts/lock_icon.png", cx - 26, cy - 30, 52, 62);
        lockImg.gameObject.SetActive(!unlockedInitially);

        // Cleared missions get a check on the pin and their best star rating below it
        Image checkImg = Img(pin.transform, "ClearedCheck", "06_icons_ui/png/check_badge.png", cx + 46 - 24, cy - 44 - 24, 48, 48);
        checkImg.gameObject.SetActive(false);
        GameObject starsGroup = CreateGroup("StarsRow", pin.transform);
        Img(starsGroup.transform, "StarsPlate", "13_rakit_parts/stars_plate.png", cx - 66, cy + 92, 132, 46);
        Image starsImg = Img(starsGroup.transform, "Stars", "09_mission_pins/png/pin_stars_3of3.png", cx - 60, cy + 91, 120, 52);
        starsGroup.SetActive(false);

        float px = cx - 150f, py = cy - 128f, pw = 300f;
        Image plateImg = Img(pin.transform, "PinPlate", $"13_rakit_parts/pin_plate_{n}.png", px - 4, py - 4, 312, 60);
        plateImg.raycastTarget = true;
        Button plateBtn = plateImg.gameObject.AddComponent<Button>();
        plateBtn.transition = Selectable.Transition.None;
        UnityEventTools.AddPersistentListener(plateBtn.onClick, onSelect);

        int diffFontSize = diff.Length > 7 ? 18 : 20;
        TextMeshProUGUI nameTxt = SvgText(pin.transform, "MissionName", px + 18, py + 31, $"MISSION {n}", 20, ColorWhite, "start", false);
        TextMeshProUGUI diffTxt = SvgText(pin.transform, "MissionDiff", px + pw - 14, py + 31, diff, diffFontSize, accentColor, "end", false);

        return new MissionPinUI
        {
            missionNumber = n,
            difficulty = diff,
            badgeSprite = LoadSprite($"13_rakit_parts/btn_mission_{n}_blank.png"),
            objectiveText = objText,
            conditionText = condText,
            hudProgressText = hudProg,
            winProgressText = winProg,
            loseProgressText = loseProg,
            timeSeconds = timeSec,
            rewardCash = rewardCash,
            playGlow = glowImg.gameObject,
            lockOverlay = lockImg.gameObject,
            hexImage = hexImg,
            hexSprite = hexSprite,
            hexLockedSprite = hexLockedSprite,
            weaponImage = weaponImg,
            clearedCheck = checkImg.gameObject,
            starsGroup = starsGroup,
            starsImage = starsImg,
            nameText = nameTxt,
            difficultyText = diffTxt,
            difficultyColor = accentColor
        };
    }

    private static TextMeshProUGUI[] BuildInfoRow(Transform parent, float x, float y, string label, string value, Color valueColor, int valSize, System.Action drawIcon)
    {
        Img(parent, $"InfoRow_{label}", "13_rakit_parts/inforow_418.png", x - 4, y - 4, 426, 62);
        drawIcon?.Invoke();
        SvgText(parent, $"Lbl_{label}", x + 68, y + 35, label, 15, ColorMuted, "start", false);
        TextMeshProUGUI[] vals = SvgTextWithShadowPair(parent, $"Val_{label}", x + 418 - 16, y + 36, value, valSize, valueColor, "end");
        float maxW = 248f;
        float boxH = valSize * 1.6f;
        float cy = (y + 36f) - valSize * 0.36f;
        for (int i = 0; i < vals.Length; i++)
        {
            float ox = (i == 0) ? 3f : 0f;
            float oy = (i == 0) ? 4f : 0f;
            Place(vals[i].rectTransform, (x + 418f - 16f + ox) - maxW, (cy + oy) - boxH * 0.5f, maxW, boxH);
            vals[i].enableAutoSizing = true;
            vals[i].fontSizeMin = 13f;
            vals[i].fontSizeMax = valSize;
        }
        return vals;
    }

    #endregion

    #region 03 & 04 - Heroes & Guns Screens (build2.py -> stats_layer, kit 6/7 locked states)

    private static GameObject BuildHeroesScreen(Transform parent, OutbreakUIManager uiManager, List<TextMeshProUGUI> moneyDisplays, out ItemScreenUI ui)
    {
        const string heroArt = "10_game_art_png/hero_run.png";
        const string heroSil = "10_game_art_png/sil_hero.png";
        var rows = new (string lb, string chip, string fill, string val)[]
        {
            ("HP", "ikon_hp_heart_chip", "bar_penuh_merah", "100"),
            ("ATK", "ikon_atk_peluru_chip", "bar_penuh_oranye", "40"),
            ("SPD", "ikon_spd_chip", "bar_penuh_kuning", "235")
        };
        // ERIKA and HANK are playable since 2026-11-07 (art + 36 frames each); OutbreakUIManager shows their unlocked visuals at runtime.
        // COMING SOON stays as the locked fallback if their art is ever missing.
        var slots = new (string name, string art, string sil, UnityAction onClick, string lockHint, string price, bool owned)[]
        {
            ("ALEKK", heroArt, heroSil, uiManager.SelectHero0, null, null, true),
            ("ERIKA", OutbreakSceneUpdater.HeroArtPaths[1], heroSil, uiManager.SelectHero1, "COMING SOON", null, false),
            ("HANK", OutbreakSceneUpdater.HeroArtPaths[2], heroSil, uiManager.SelectHero2, "COMING SOON", null, false)
        };
        return BuildItemScreen("03_HeroesScreen", parent, uiManager, moneyDisplays, 0, true,
            "HERO 1 / 3", "ALEKK", rows, slots, 44, "SELECTED", uiManager.OnHeroActionButton, "Pick another hero from the list.", out ui);
    }

    private static GameObject BuildGunsScreen(Transform parent, OutbreakUIManager uiManager, List<TextMeshProUGUI> moneyDisplays, out ItemScreenUI ui)
    {
        var rows = new (string lb, string chip, string fill, string val)[]
        {
            ("DMG", "ikon_dmg_chip", "bar_penuh_oranye", "25"),
            ("AMMO", "ikon_ammo_chip", "bar_penuh_kuning", "30"),
            ("F.RATE", "ikon_frate_chip", "bar_penuh_hijau", "250")
        };
        // Slot 0: LUCKY (revolver), slot 1: HAZMAT (Day 7 Daily Chest), slot 2: BUTCHER (bought with cash; the chip is refreshed from OutbreakUIManager.butcherPrice)
        var slots = new (string name, string art, string sil, UnityAction onClick, string lockHint, string price, bool owned)[]
        {
            ("LUCKY", GunArtPaths[0], GunSilhouettePaths[0], uiManager.SelectGun0, null, null, true),
            ("HAZMAT", GunArtPaths[1], GunSilhouettePaths[1], uiManager.SelectGun1, "DAY 7 DAILY CHEST", null, false),
            ("BUTCHER", GunArtPaths[2], GunSilhouettePaths[2], uiManager.SelectGun2, null, uiManager.ButcherPrice.ToString("N0").Replace(',', '.'), false)
        };
        return BuildItemScreen("04_GunsScreen", parent, uiManager, moneyDisplays, 1, false,
            "GUN 1 / 3", "LUCKY", rows, slots, 38, "EQUIPPED", uiManager.OnGunActionButton, "Pick another gun from the list.", out ui);
    }

    private static GameObject BuildItemScreen(
        string screenName, Transform parent, OutbreakUIManager uiManager, List<TextMeshProUGUI> moneyDisplays, int activeTab, bool isHero,
        string tag, string itemName, (string lb, string chip, string fill, string val)[] rows,
        (string name, string art, string sil, UnityAction onClick, string lockHint, string price, bool owned)[] slots, int slotFontSize,
        string actionLabel, UnityAction onAction, string hintText, out ItemScreenUI ui)
    {
        GameObject s = CreateScreenRoot(screenName, parent);
        BuildMenuBackground(s.transform);
        BuildTabs(s.transform, new[] { "HEROES", "GUNS" }, activeTab, new UnityAction[] { uiManager.NavToHeroes, uiManager.NavToGuns });
        ui = new ItemScreenUI();

        // Left Preview Panel (sx=70, sy=266, sw=450, sh=658)
        float sx = 70, sy = 266, sw = 450, sh = 658, pcx = sx + sw * 0.5f;
        GameObject leftGroup = CreateGroup("PreviewPanel", s.transform);
        Panel(leftGroup.transform, "DarkPanel", sx, sy, sw, sh, true);
        Img(leftGroup.transform, "RedGlow", "13_rakit_parts/glow_red.png", pcx - 250, sy + 50, 500, 500);
        Img(leftGroup.transform, "FloorShadow", "13_rakit_parts/ellipse_black.png", pcx - 170, sy + 470 - 22, 340, 44, false, 0.55f);

        Sprite previewSp = LoadSprite(slots[0].art);
        float previewW = isHero && previewSp != null ? previewSp.rect.width * 1.15f : 400f;
        float previewH = isHero && previewSp != null ? previewSp.rect.height * 1.15f : 300f;
        ui.previewArt = FitSprite(leftGroup.transform, "PreviewArt", previewSp, pcx, sy + 300, previewW, previewH, isHero);
        if (isHero)
        {
            Image previewLock = Img(leftGroup.transform, "PreviewLock", "13_rakit_parts/lock_icon.png", pcx - 48, sy + 300 - 58, 96, 115);
            ui.previewLock = previewLock.gameObject;
            ui.previewLock.SetActive(false);
        }

        ui.tagBadge = Btn(leftGroup.transform, "TagBadge", sx + 18, sy + 18, 160, 46, tag, "yellow", 22).GetComponent<OutbreakButton>();

        // LOCKED badge on the panel's top-right corner
        float lockedW = 164f, lockedX = sx + sw - 18f - lockedW;
        ui.lockedTag = CreateGroup("LockedTag", leftGroup.transform);
        Btn(ui.lockedTag.transform, "LockedTagBg", lockedX, sy + 18, lockedW, 46, null, "dark", 22);
        Img(ui.lockedTag.transform, "LockedTagIcon", "13_rakit_parts/lock_icon.png", lockedX + 33 - 12, sy + 41 - 14, 24, 29);
        FitLeftAlignedText(SvgText(ui.lockedTag.transform, "LockedTagText", lockedX + 58, sy + 49, "LOCKED", 22, ColorWhite, "start", false), 96f, 14f);
        ui.lockedTag.SetActive(false);

        ui.namePlate = Img(leftGroup.transform, "NameStrip", "13_rakit_parts/name_strip_450x100.png", sx - 4, sy + sh - 100 - 4, 458, 108);
        ui.nameTexts = SvgTextWithShadowPair(leftGroup.transform, "ItemName", pcx, sy + sh - 30, itemName, 64, ColorWhite, "middle");

        // Center Stats Panel (kx=580, ky=266, kw=770, kh=470)
        float kx = 580, ky = 266, kw = 770, kh = 470;
        GameObject statsGroup = CreateGroup("StatsPanel", s.transform);
        Panel(statsGroup.transform, "BonePanel", kx, ky, kw, kh, false);
        Head(statsGroup.transform, "StatsHead", kx, ky, kw, 62, "STATS", 36);

        ui.statValues = new TextMeshProUGUI[rows.Length];
        ui.statFills = new Image[rows.Length];
        for (int i = 0; i < rows.Length; i++)
        {
            var r = rows[i];
            float ry = ky + 62 + 48 + i * 124;
            Img(statsGroup.transform, $"StatIcon_{r.lb}", $"07_stats_bars/ikon/{r.chip}.png", kx + 30, ry, 64, 64);
            SvgText(statsGroup.transform, $"StatLbl_{r.lb}", kx + 112, ry + 46, r.lb, 38, ColorInk, "start", false);
            Img(statsGroup.transform, $"StatBarEmpty_{r.lb}", "07_stats_bars/bar/bar_kosong.png", kx + 290 - 6, ry + 12 - 6, 342, 52);
            ui.statFills[i] = MakeFilled(Img(statsGroup.transform, $"StatBar_{r.lb}", $"07_stats_bars/bar/{r.fill}.png", kx + 290 - 6, ry + 12 - 6, 342, 52));
            ui.statValues[i] = SvgText(statsGroup.transform, $"StatVal_{r.lb}", kx + kw - 28, ry + 48, r.val, 46, ColorInk, "end", false);
            if (i < rows.Length - 1)
            {
                Img(statsGroup.transform, $"Divider_{i}", "13_rakit_parts/dashed_710.png", kx + 30, ry + 88, 710, 4);
            }
        }

        // Hint + action button; both are filled by OutbreakUIManager.RefreshGunsUI / RefreshHeroesUI
        ui.hintText = SvgText(s.transform, "HintText", kx, 839, hintText, 25, ColorHintText, "start", false);
        float ax = kx + 390, ay = 778;
        ui.actionButton = Btn(s.transform, $"Btn_{actionLabel}", ax, ay, 380, 100, actionLabel, "green", 42, onAction).GetComponent<OutbreakButton>();
        ui.actionCheck = Img(s.transform, "CheckWhite", "13_rakit_parts/check_white.png", ax + 64 - 28, ay + 50 - 28, 56, 56).gameObject;

        if (!isHero)
        {
            // UNLOCK [cash] [price] content of btn_unlock_price, kept as live text so the price and its colour can change
            ui.unlockContent = CreateGroup("UnlockContent", s.transform);
            float ux = ax + 24;
            SvgText(ui.unlockContent.transform, "UnlockLabel", ux, ay + 64, "UNLOCK", 38, ColorWhite, "start", true);
            MoneyIcon(ui.unlockContent.transform, "UnlockMoney", ux + 166, ay + 28, 60);
            ui.unlockPriceTexts = SvgTextWithShadowPair(ui.unlockContent.transform, "UnlockPrice", ux + 230, ay + 64, "1.500", 38, ColorGold, "start");
            ui.unlockContent.SetActive(false);
        }

        // Right 3 Slots
        GameObject slotsGroup = CreateGroup("SlotsList", s.transform);
        ui.slots = new ItemSlotUI[slots.Length];
        for (int i = 0; i < slots.Length; i++)
        {
            ui.slots[i] = BuildItemSlot(slotsGroup.transform, 266 + i * 226, slots[i], isHero, slotFontSize);
        }

        BuildHeader(s.transform, uiManager, moneyDisplays);
        BuildFooter(s.transform, uiManager, true);
        return s;
    }

    // One row of the list: owned = real art, locked = silhouette + padlock + price chip or a gold caption
    private static ItemSlotUI BuildItemSlot(
        Transform parent, float y, (string name, string art, string sil, UnityAction onClick, string lockHint, string price, bool owned) sl, bool isHero, int nameFontSize)
    {
        float x = 1420, w = 470, h = 206, cx = x + 190f, cy = y + h * 0.5f;
        GameObject slot = CreateGroup($"Slot_{sl.name}_{y}", parent);
        var ui = new ItemSlotUI();

        Image frameImg = Img(slot.transform, "SlotFrame", "13_rakit_parts/slot_frame_lock.png", x - 4, y - 4, 486, 222);
        frameImg.raycastTarget = true;
        Button b = frameImg.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.None;
        if (sl.onClick != null) UnityEventTools.AddPersistentListener(b.onClick, sl.onClick);

        ui.unlockedVisuals = CreateGroup("UnlockedVisuals", slot.transform);
        Img(ui.unlockedVisuals.transform, "SlotGlow", "13_rakit_parts/glow_red.png", cx - 110, cy - 110, 220, 220);
        if (sl.art != null) FitSprite(ui.unlockedVisuals.transform, "SlotArt", LoadSprite(sl.art), cx, cy, 240, 140, isHero);
        ui.unlockedVisuals.SetActive(sl.owned);

        ui.lockedVisuals = CreateGroup("LockedVisuals", slot.transform);
        bool hasPrice = !string.IsNullOrEmpty(sl.price);
        float lockedCy = hasPrice ? cy + 8f : cy;
        FitSprite(ui.lockedVisuals.transform, "SlotSil", LoadSprite(sl.sil), cx, lockedCy, 240, 120, isHero, 0.55f);
        Img(ui.lockedVisuals.transform, "LockIcon", "13_rakit_parts/lock_icon.png", cx - 30, lockedCy - 34, 60, 72);
        if (hasPrice)
        {
            Img(ui.lockedVisuals.transform, "PriceChip", "13_rakit_parts/price_chip_blank.png", x + 18 - 4, y + 16 - 4, 158, 48);
            MoneyIcon(ui.lockedVisuals.transform, "PriceMoney", x + 24, y + 20, 46);
            ui.priceTexts = SvgTextWithShadowPair(ui.lockedVisuals.transform, "PriceValue", x + 18 + 150 - 14, y + 16 + 31, sl.price, 28, ColorGold, "end");
        }
        else if (!string.IsNullOrEmpty(sl.lockHint))
        {
            SvgTextWithShadowPair(ui.lockedVisuals.transform, "LockHint", cx, cy + 68, sl.lockHint, 16, ColorGold, "middle");
        }
        ui.lockedVisuals.SetActive(!sl.owned);

        ui.check = Img(slot.transform, "CheckGreen", "13_rakit_parts/check_green.png", x + 40 - 28, y + 40 - 28, 56, 56).gameObject;
        ui.check.SetActive(sl.owned);

        float sx = x + w - 100f;
        ui.strip = Img(slot.transform, "SlotStrip", sl.owned ? "13_rakit_parts/slot_strip_red.png" : "13_rakit_parts/slot_strip_dark.png", sx - 4, y - 4, 110, 216);
        TextMeshProUGUI nameTxt = SvgText(slot.transform, "SlotName", sx + 50, cy + nameFontSize * 0.36f, sl.name, nameFontSize, ColorWhite, "middle", false);
        nameTxt.rectTransform.localEulerAngles = new Vector3(0f, 0f, 90f);

        // Yellow frame goes last so it wraps the whole slot, name strip included
        ui.focusBorder = Img(slot.transform, "SlotFocus", "13_rakit_parts/slot_focus_border.png", x - 4, y - 4, 478, 214).gameObject;
        ui.focusBorder.SetActive(sl.owned);
        return ui;
    }

    #endregion

    #region 05 - How To Play Screen (build3.py -> layer_how)

    private static GameObject BuildHowToPlayScreen(Transform parent, OutbreakUIManager uiManager, List<TextMeshProUGUI> moneyDisplays)
    {
        GameObject s = CreateScreenRoot("05_HowToPlayScreen", parent);
        BuildMenuBackground(s.transform);
        BuildTabs(s.transform, new[] { "HOW TO PLAY" }, 0, null);

        // Left GOAL Panel (gx=40, gy=250, gw=520, gh=690)
        float gx = 40, gy = 250, gw = 520, gh = 690;
        GameObject goalGroup = CreateGroup("GoalPanel", s.transform);
        Panel(goalGroup.transform, "GoalDarkPanel", gx, gy, gw, gh, true);
        Head(goalGroup.transform, "GoalHead", gx, gy, gw, 62, "GOAL", 36);
        Img(goalGroup.transform, "GoalGlow", "13_rakit_parts/glow_red.png", 300 - 200, 500 - 200, 400, 400);
        Img(goalGroup.transform, "GoalShadow", "13_rakit_parts/ellipse_black.png", 300 - 150, 690 - 20, 300, 40, false, 0.55f);
        ImgAutoH(goalGroup.transform, "GoalHero", "10_game_art_png/hero_run.png", 300 - 223, 430, 446, true);

        // HP bar in GOAL panel
        Img(goalGroup.transform, "GoalHpIcon", "07_stats_bars/ikon/ikon_hp_heart_chip.png", 80, 330, 56, 56);
        Img(goalGroup.transform, "GoalHpFrame", "13_rakit_parts/goal_hp_frame.png", 142 - 4, 338 - 4, 346, 46);
        Img(goalGroup.transform, "GoalHpFill", "13_rakit_parts/goal_hp_fill.png", 142 - 4, 338 - 4, 346, 46);
        SvgText(goalGroup.transform, "GoalHpTxt", 315, 369, "100", 26, ColorWhite, "middle", true);

        // Objective & Time rows in GOAL panel
        Img(goalGroup.transform, "GoalObjRow", "13_rakit_parts/dark_row_400x56.png", 80 - 4, 716 - 4, 408, 64);
        SvgText(goalGroup.transform, "GoalObjLbl", 100, 753, "KILL 20 ZOMBIE", 26, ColorWhite, "start", false);
        SvgText(goalGroup.transform, "GoalObjVal", 462, 755, "0/20", 30, ColorGold, "end", true);

        Img(goalGroup.transform, "GoalTimeRow", "13_rakit_parts/dark_row_400x56.png", 80 - 4, 782 - 4, 408, 64);
        Img(goalGroup.transform, "GoalClock", "06_icons_ui/png/uiicon_clock.png", 90, 786, 46, 46);
        SvgText(goalGroup.transform, "GoalTimeLbl", 150, 819, "TIME LIMIT", 22, ColorMuted, "start", false);
        SvgText(goalGroup.transform, "GoalTimeVal", 462, 821, "90 SEC", 30, ColorWhite, "end", true);

        SvgText(goalGroup.transform, "GoalDesc1", 300, 880, "Survive the horde and", 26, ColorBodyText, "middle", false);
        SvgText(goalGroup.transform, "GoalDesc2", 300, 912, "clear all missions.", 26, ColorBodyText, "middle", false);

        // Right 2x2 Control Cards (cw=620, chh=325)
        BuildHowCard(s.transform, 600, 250, "MOVE", new[] { "Press W, A, S, D", "to move up, down,", "left, and right." }, (rt, cx, cy) =>
        {
            float top = cy - 65f;
            BuildWasdKey(rt, cx - 35, top, "W", "UP");
            BuildWasdKey(rt, cx - 113, top + 74, "A", "LEFT");
            BuildWasdKey(rt, cx - 35, top + 74, "S", "DOWN");
            BuildWasdKey(rt, cx + 43, top + 74, "D", "RIGHT");
        });

        BuildHowCard(s.transform, 1260, 250, "SHOOT", new[] { "Click the left mouse", "button to shoot", "the zombies ahead." }, (rt, cx, cy) =>
        {
            float gcx = cx + 6f; // the target art has empty space on its right, so the group is nudged to look centred
            Img(rt, "Mouse", "13_rakit_parts/mouse.png", gcx - 64 - 50, cy - 78, 100, 138);
            ImgAutoH(rt, "ShootIcon", "10_game_art_png/ic_shoot.png", gcx + 2, cy - 64, 110, false);
            SvgText(rt, "LblLeftClick", gcx - 64, cy + 92, "LEFT CLICK", 20, ColorWhite, "middle", false);
        });

        BuildHowCard(s.transform, 600, 615, "HEAL", new[] { "Buy medkits in the", "SHOP, then press E", "during a mission to", "restore your health." }, (rt, cx, cy) =>
        {
            Img(rt, "MedkitIcon", "13_shop_komponen/png/artitem_medkit_x1.png", cx - 125, cy - 108, 250, 192);
            Btn(rt, "Key_E", cx - 82, cy + 60, 46, 40, "E", "bone", 24);
            Btn(rt, "Btn_MiniShop", cx - 24, cy + 60, 106, 40, "SHOP", "yellow", 22, uiManager.NavToShop);
        });

        BuildHowCard(s.transform, 1260, 615, "GET PAID", new[] { "Complete missions to", "earn money, or top it", "up with the + button." }, (rt, cx, cy) =>
        {
            MoneyIcon(rt, "MoneyIcon", cx - 92, cy - 76, 184);
            Btn(rt, "Btn_MiniPlus", cx - 29, cy + 62, 58, 44, "+", "green", 34, uiManager.NavToTopUp);
        });

        BuildHeader(s.transform, uiManager, moneyDisplays);
        BuildFooter(s.transform, uiManager, true);
        return s;
    }

    // Keyboard key with its letter and a small direction caption
    private static void BuildWasdKey(Transform parent, float x, float y, string letter, string caption)
    {
        const float w = 70f;
        Btn(parent, $"Key_{letter}", x, y, w, 66, null, "bone", 32);
        SvgText(parent, $"KeyLetter_{letter}", x + w * 0.5f, y + 36, letter, 32, ColorInk, "middle", false);
        SvgText(parent, $"KeyCaption_{letter}", x + w * 0.5f, y + 56, caption, 11, Hex("#6A6A70"), "middle", false);
    }

    private static void BuildHowCard(Transform parent, float x, float y, string title, string[] lines, System.Action<Transform, float, float> buildVisual)
    {
        float w = 620, h = 325;
        GameObject card = CreateGroup($"HowCard_{title}", parent);
        Panel(card.transform, "BonePanel", x, y, w, h, false);
        Head(card.transform, "CardHead", x, y, w, 62, title, 36);

        float bx = x + 22, by = y + 82, bw = 268, bh = h - 82 - 22; // 221
        Img(card.transform, "InnerDarkBox", "13_rakit_parts/inner_box_268x221.png", bx - 4, by - 4, 276, 229);
        Img(card.transform, "InnerGlow", "13_rakit_parts/glow_red.png", bx + bw * 0.5f - 110, by + bh * 0.5f - 110, 220, 220);

        buildVisual?.Invoke(card.transform, bx + bw * 0.5f, by + bh * 0.5f - 8f);

        // Text block centred vertically against the illustration box
        float ty = by + bh * 0.5f - (lines.Length - 1) * 19f + 9.5f;
        for (int i = 0; i < lines.Length; i++)
        {
            SvgText(card.transform, $"Line_{i}", x + 314, ty + i * 38, lines[i], 26, ColorDarkText, "start", false);
        }
    }

    #endregion

    #region 06 - About Screen (build2.py -> layer_about)

    private static GameObject BuildAboutScreen(Transform parent, OutbreakUIManager uiManager, List<TextMeshProUGUI> moneyDisplays)
    {
        GameObject s = CreateScreenRoot("06_AboutScreen", parent);
        BuildMenuBackground(s.transform);
        BuildTabs(s.transform, new[] { "OPTIONS", "ABOUT" }, 1, new UnityAction[] { uiManager.NavToSettings, uiManager.NavToAbout });

        // Left ABOUT Panel (40, 262, 810, 680)
        GameObject left = CreateGroup("AboutPanel", s.transform);
        Panel(left.transform, "DarkPanel", 40, 262, 810, 680, true);
        Head(left.transform, "AboutHead", 40, 262, 810, 66, "ABOUT", 38);
        Img(left.transform, "RedGlow", "13_rakit_parts/glow_red.png", 445 - 150, 470 - 150, 300, 300);
        ImgScaled(left.transform, "SkullBig", "10_game_art_png/skull_big.png", 445f - 216f * 0.72f * 0.5f, 356f, 0.72f);
        ImgScaled(left.transform, "LogoWord", "10_game_art_png/logo_word.png", 445f - 378f * 0.85f * 0.5f, 534f, 0.85f);
        Btn(left.transform, "Badge_Version", 445 - 95, 612, 190, 48, "Version 0.1", "yellow", 26);

        string[] desc =
        {
            "Survive in a city that fell apart.",
            "Complete 5 missions, earn money,",
            "and unlock new weapons."
        };
        for (int i = 0; i < desc.Length; i++)
        {
            SvgText(left.transform, $"AboutDesc_{i}", 445, 712 + i * 34, desc[i], 26, ColorBodyText, "middle", false);
        }

        // Social buttons: 60 px icon centred in the button
        string[] socials = { "soc_fb", "soc_dc", "soc_mail" };
        for (int i = 0; i < socials.Length; i++)
        {
            float bx = 445 - 48 + (i - 1) * 124;
            Btn(left.transform, $"Btn_{socials[i]}", bx, 822, 96, 88, null, "dark", 24);
            Img(left.transform, $"Icon_{socials[i]}", $"10_game_art_png/{socials[i]}.png", bx + 18, 836, 60, 60);
        }

        // Right CREDITS Panel (890, 262, 990, 680): roles follow the team's job split in the ATS report
        GameObject right = CreateGroup("CreditsPanel", s.transform);
        Panel(right.transform, "BonePanel", 890, 262, 990, 680, false);
        Head(right.transform, "CreditsHead", 890, 262, 990, 66, "CREDITS", 38);

        BuildCreditSection(right.transform, 940, 366, "GAME DESIGN & PROGRAMMING");
        string[] progNames = { "M. Reihan Fahreza", "M. Arroyan", "Bintang Raffi Pasha Islami", "Zahara Febriani Ahmad" };
        for (int i = 0; i < progNames.Length; i++)
        {
            BuildCreditChip(right.transform, 940 + (i % 2) * 450, 426 + (i / 2) * 62, progNames[i], null);
        }

        BuildCreditSection(right.transform, 940, 564, "ART, UI & SOUND");
        var artCredits = new (string role, string name)[]
        {
            ("UI & LAYERS", "M. Reihan Fahreza"),
            ("CHARACTERS & SFX", "M. Arroyan"),
            ("ZOMBIES", "Zahara Febriani Ahmad"),
            ("SOUND EFFECTS", "Bintang Raffi Pasha Islami")
        };
        for (int i = 0; i < artCredits.Length; i++)
        {
            BuildCreditChip(right.transform, 940 + (i % 2) * 450, 624 + (i / 2) * 76, artCredits[i].name, artCredits[i].role);
        }

        BuildCreditSection(right.transform, 940, 790, "ENGINE");
        BuildCreditChip(right.transform, 940, 850, "Unity 6", null);

        BuildHeader(s.transform, uiManager, moneyDisplays);
        BuildFooter(s.transform, uiManager, true);
        return s;
    }

    private static void BuildCreditSection(Transform parent, float x, float y, string title)
    {
        Img(parent, $"Section_{title}", "13_rakit_parts/section_890.png", x - 4, y - 4, 888, 52);
        SvgText(parent, $"SecTxt_{title}", x + 18, y + 32, title, 25, ColorWhite, "start", true);
    }

    private static void BuildCreditChip(Transform parent, float x, float y, string personName, string role)
    {
        bool hasRole = !string.IsNullOrEmpty(role);
        Img(parent, $"Chip_{personName}", hasRole ? "13_rakit_parts/chip_430x62.png" : "13_rakit_parts/chip_430x50.png",
            x - 4, y - 4, 440, hasRole ? 72 : 60);
        TextMeshProUGUI nameTxt;
        if (hasRole)
        {
            SvgText(parent, $"Role_{personName}", x + 26, y + 22, role, 15, ColorDarah, "start", false);
            nameTxt = SvgText(parent, $"Name_{personName}", x + 26, y + 49, personName, 23, ColorInk, "start", false);
        }
        else
        {
            nameTxt = SvgText(parent, $"Name_{personName}", x + 26, y + 34, personName, 23, ColorInk, "start", false);
        }
        Place(nameTxt.rectTransform, x + 26, (hasRole ? (y + 49) : (y + 34)) - 23f * 0.36f - 17f, 386f, 34f);
        nameTxt.enableAutoSizing = true;
        nameTxt.fontSizeMin = 14f;
        nameTxt.fontSizeMax = 23f;
    }

    #endregion

    #region 07 - Settings Screen (build2.py -> settings_body)

    private static GameObject BuildSettingsScreen(
        Transform parent, OutbreakUIManager uiManager, List<TextMeshProUGUI> moneyDisplays,
        out OutbreakSwitch fullscreenSw, out OutbreakSwitch hdSw, out Image[] sfxSegs, out Image[] musicSegs,
        out Image soundIconImg, out TextMeshProUGUI langLabelTxt)
    {
        GameObject s = CreateScreenRoot("07_SettingsScreen", parent);
        BuildMenuBackground(s.transform);
        ImgScaled(s.transform, "BgSkullLeft", "10_game_art_png/skull_big.png", 60, 330, 1.55f, false, 0.07f);
        ImgScaled(s.transform, "BgSkullRight", "10_game_art_png/skull_big.png", 1500, 330, 1.55f, false, 0.07f);

        BuildTabs(s.transform, new[] { "OPTIONS", "ABOUT" }, 0, new UnityAction[] { uiManager.NavToSettings, uiManager.NavToAbout });

        float px = 520, py = 246, pw = 880, ph = 694;
        GameObject panel = CreateGroup("SettingsPanel", s.transform);
        Panel(panel.transform, "BonePanel", px, py, pw, ph, false);
        Head(panel.transform, "SettingsHead", px, py, pw, 84, "SETTINGS", 48);

        float RowY(int i) => py + 104 + i * 92;
        float controlX = px + pw - 374;

        soundIconImg = BuildSettingsRow(panel.transform, 0, px, RowY(0), "SFX VOLUME", "ikon_sound_on_chip");
        sfxSegs = BuildVolumeControl(panel.transform, "SfxVolume", controlX, RowY(0) + 3, 7, uiManager.SfxVolumeDown, uiManager.SfxVolumeUp);

        BuildSettingsRow(panel.transform, 1, px, RowY(1), "MUSIC VOLUME", "ikon_music_chip");
        musicSegs = BuildVolumeControl(panel.transform, "MusicVolume", controlX, RowY(1) + 3, 5, uiManager.MusicVolumeDown, uiManager.MusicVolumeUp);

        BuildSettingsRow(panel.transform, 2, px, RowY(2), "FULLSCREEN", "ikon_fullscreen_chip");
        fullscreenSw = BuildModularSwitch(panel.transform, "Switch_FULLSCREEN", px + pw - 250, RowY(2) + 3, true, 1f).GetComponent<OutbreakSwitch>();

        BuildSettingsRow(panel.transform, 3, px, RowY(3), "HD GRAPHIC", "ikon_hd_chip");
        hdSw = BuildModularSwitch(panel.transform, "Switch_HD GRAPHIC", px + pw - 250, RowY(3) + 3, true, 1f).GetComponent<OutbreakSwitch>();

        BuildSettingsRow(panel.transform, 4, px, RowY(4), "LANGUAGE", "ikon_language_chip");
        langLabelTxt = BuildLanguageSelector(panel.transform, controlX, RowY(4) + 3, "ENGLISH", uiManager);

        // QUIT GAME: power icon + label centred as one group
        float qx = px + pw * 0.5f - 180f, qy = py + ph - 108f;
        Btn(panel.transform, "Btn_QUIT_GAME", qx, qy, 360, 74, null, "red", 36, uiManager.OpenQuitGamePopup);
        Img(panel.transform, "QuitIcon", "07_stats_bars/ikon/ikon_power_chip.png", qx + 38, qy + 12, 50, 50);
        foreach (var quitTxt in SvgTextWithShadowPair(panel.transform, "QuitLabel", qx + 104, qy + 50, "QUIT GAME", 36, ColorWhite, "start"))
        {
            FitLeftAlignedText(quitTxt, 232f, 22f);
        }

        BuildHeader(s.transform, uiManager, moneyDisplays);
        BuildFooter(s.transform, uiManager, true);
        return s;
    }

    private static Image BuildSettingsRow(Transform parent, int index, float px, float ry, string label, string iconChip)
    {
        Image icon = Img(parent, $"Icon_{label}", $"07_stats_bars/ikon/{iconChip}.png", px + 44, ry, 64, 64);
        SvgText(parent, $"Lbl_{label}", px + 134, ry + 45, label, 36, ColorInk, "start", false);
        Img(parent, $"Divider_{index}", "13_rakit_parts/dashed_800.png", px + 40, ry + 76, 800, 4);
        return icon;
    }

    // Same footprint as the language selector: [-] [10 slanted segments] [+]
    private static Image[] BuildVolumeControl(Transform parent, string name, float x, float y, int level, UnityAction onDown, UnityAction onUp)
    {
        GameObject grp = CreateGroup(name, parent);
        Btn(grp.transform, "Btn_Minus", x, y, 56, 58, null, "dark", 24, onDown);
        ColorRect(grp.transform, "MinusBar", x + 17, y + 25, 22, 8, ColorWhite);

        float boxX = x + 70, boxW = 184, gap = 3;
        Img(grp.transform, "VolumeBox", "13_rakit_parts/volume_bar_box.png", boxX - 4, y - 4, boxW + 8, 66);
        Sprite on = LoadSprite("13_rakit_parts/volume_seg_on.png");
        Sprite off = LoadSprite("13_rakit_parts/volume_seg_off.png");
        var segs = new Image[10];
        float segW = (boxW - 24f - (segs.Length - 1) * gap) / segs.Length;
        for (int i = 0; i < segs.Length; i++)
        {
            segs[i] = ImgSprite(grp.transform, $"Seg_{i + 1}", i < level ? on : off, boxX + 12 + i * (segW + gap), y + 14, segW + 5, 30);
        }

        Btn(grp.transform, "Btn_Plus", x + 268, y, 56, 58, null, "green", 24, onUp);
        Img(grp.transform, "PlusIcon", "13_rakit_parts/plus_white.png", x + 285, y + 18, 22, 22);
        return segs;
    }

    private static GameObject BuildModularSwitch(Transform parent, string name, float x, float y, bool startOn, float scale = 1f)
    {
        Sprite onSp = LoadSprite("13_rakit_parts/switch_on_blank.png");
        Sprite offSp = LoadSprite("13_rakit_parts/switch_off_blank.png");

        GameObject swObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(OutbreakSwitch));
        swObj.transform.SetParent(parent, false);
        Place(swObj.GetComponent<RectTransform>(), x - 4f * scale, y - 4f * scale, 212f * scale, 72f * scale);

        Image img = swObj.GetComponent<Image>();
        img.sprite = startOn ? onSp : offSp;
        img.raycastTarget = true;

        // Separate ON / OFF labels inside switch
        TextMeshProUGUI onTxt = SvgText(parent, $"{name}_ON", x + 28f * scale, y + 40f * scale, "ON", Mathf.RoundToInt(28f * scale), ColorWhite, "start", false);
        TextMeshProUGUI offTxt = SvgText(parent, $"{name}_OFF", x + (200f - 28f) * scale, y + 40f * scale, "OFF", Mathf.RoundToInt(28f * scale), ColorOffRed, "end", false);

        OutbreakSwitch sw = swObj.GetComponent<OutbreakSwitch>();
        sw.Setup(img, onSp, offSp, onTxt.gameObject, offTxt.gameObject, startOn);
        return swObj;
    }

    private static TextMeshProUGUI BuildLanguageSelector(Transform parent, float x, float y, string label, OutbreakUIManager uiManager)
    {
        GameObject grp = CreateGroup("LanguageSelector", parent);
        Btn(grp.transform, "Btn_LangPrev", x, y, 56, 58, null, "dark", 24, uiManager.PrevLanguage);
        Img(grp.transform, "ArrowLeft", "13_rakit_parts/arrow_lang_left.png", x + 14, y + 10, 26, 38);

        Img(grp.transform, "LangBox", "13_rakit_parts/lang_box.png", x + 62 - 4, y - 4, 208, 66);
        TextMeshProUGUI langTxt = SvgText(grp.transform, "LangLabel", x + 162, y + 40, label, 28, ColorWhite, "middle", false);

        Btn(grp.transform, "Btn_LangNext", x + 268, y, 56, 58, null, "dark", 24, uiManager.NextLanguage);
        Img(grp.transform, "ArrowRight", "13_rakit_parts/arrow_lang_right.png", x + 284, y + 10, 26, 38);
        return langTxt;
    }

    #endregion

    #region 08 - Shop Screen (build4.py -> shop_body)

    private static GameObject BuildShopScreen(
        Transform parent, OutbreakUIManager uiManager, List<TextMeshProUGUI> moneyDisplays,
        out ShopCardUI[] shopCards,
        out TextMeshProUGUI[] detailTitleTxts,
        out Image detailArtImg,
        out TextMeshProUGUI detailDesc1Txt,
        out TextMeshProUGUI detailDesc2Txt,
        out TextMeshProUGUI[] detailEffectTxts,
        out TextMeshProUGUI[] detailOwnedTxts,
        out TextMeshProUGUI qtyTxt,
        out Image buyBtnImg,
        out TextMeshProUGUI[] buyPriceTxts)
    {
        GameObject s = CreateScreenRoot("08_ShopScreen", parent);
        BuildMenuBackground(s.transform);
        BuildTabs(s.transform, new[] { "SHOP" }, 0, null);
        SvgText(s.transform, "Subtitle", 520, 174, "Buy supplies for your missions", 26, ColorSubText, "start", false);

        // 6 Balanced Shop Items (+25 HP heal balance); ammo is sold in boxes of 30 that Q opens during a mission
        var items = new (string name, string sub, int price, string artPath, string tag, string desc1, string desc2, string effect, int kind, int amt, UnityAction onSelect, UnityAction onQuickBuy)[]
        {
            ("MEDKIT", "x1  •  +25 HP", 60, "13_shop_komponen/png/artitem_medkit_x1.png", null,
                "Restores 25 HP instantly.", "Press E during a mission to use it.", "+25 HP", 0, 1, uiManager.SelectShopItem0, uiManager.BuyShopCard0),
            ("MEDKIT PACK", "x3  •  +25 HP each", 140, "13_shop_komponen/png/artitem_medkit_x3.png", "SAVE 20%",
                "Three medkits, +25 HP each.", "Press E during a mission to use one.", "x3 (+25 HP)", 0, 3, uiManager.SelectShopItem1, uiManager.BuyShopCard1),
            ("MEDKIT PACK", "x5  •  +25 HP each", 220, "13_shop_komponen/png/artitem_medkit_x5.png", "BEST VALUE",
                "Five medkits, +25 HP each.", "Press E during a mission to use one.", "x5 (+25 HP)", 0, 5, uiManager.SelectShopItem2, uiManager.BuyShopCard2),
            ("AMMO BOX", "+30 AMMO", 40, "13_shop_komponen/png/artitem_ammo_x1.png", null,
                "Refills 30 ammo instantly.", "Press Q during a mission to use it.", "+30 AMMO", 1, 30, uiManager.SelectShopItem3, uiManager.BuyShopCard3),
            ("AMMO PACK", "+120 AMMO", 120, "13_shop_komponen/png/artitem_ammo_x4.png", "SAVE 25%",
                "Four ammo boxes, 30 ammo each.", "Press Q during a mission to use one.", "+120 AMMO", 1, 120, uiManager.SelectShopItem4, uiManager.BuyShopCard4),
            ("REVIVE", "1 EXTRA LIFE • MAX 1/GAME", 350, "13_shop_komponen/png/artitem_revive.png", "MAX 1/GAME",
                "Get back up once per game.", "Restores 100% HP + shockwave.", "1 EXTRA LIFE", 2, 1, uiManager.SelectShopItem5, uiManager.BuyShopCard5)
        };

        float cw = 390, ch = 330, gap = 34, vgap = 30;
        GameObject grid = CreateGroup("ShopGrid", s.transform);
        shopCards = new ShopCardUI[items.Length];

        for (int i = 0; i < items.Length; i++)
        {
            var it = items[i];
            float cx = 40 + (i % 3) * (cw + gap);
            float cy = 250 + (i / 3) * (ch + vgap);
            shopCards[i] = BuildShopItemCard(grid.transform, i, cx, cy, cw, ch,
                it.name, it.sub, it.price, it.artPath, it.tag,
                it.desc1, it.desc2, it.effect, it.kind, it.amt,
                i == 0, it.onSelect, it.onQuickBuy);
        }

        // Right Detail Panel (1330, 250, 550, 690); the art sits behind the header so tall art can overlap it
        float dx = 1330, dy = 250, dw = 550, dh = 690, dcx = dx + dw * 0.5f;
        GameObject det = CreateGroup("ShopDetailPanel", s.transform);
        Panel(det.transform, "DarkPanel", dx, dy, dw, dh, true);
        Img(det.transform, "DetailGlow", "13_rakit_parts/glow_yellow.png", dcx - 120, dy + 172 - 120, 240, 240, false, 0.7f);
        detailArtImg = Img(det.transform, "DetailArt", "13_shop_komponen/png/artitem_medkit_x1.png", dcx - 162, dy + 172 - 125, 325, 250);
        detailTitleTxts = HeadWithPair(det.transform, "DetailHead", dx, dy, dw, 62, "MEDKIT", 36);

        detailDesc1Txt = SvgText(det.transform, "DetailDesc1", dcx, dy + 304, "Restores 25 HP instantly.", 26, ColorBodyText, "middle", false);
        detailDesc2Txt = SvgText(det.transform, "DetailDesc2", dcx, dy + 338, "Press E during a mission to use it.", 26, ColorBodyText, "middle", false);

        // EFFECT row (dx+30, dy+362, 490x54)
        Img(det.transform, "Row_EFFECT", "13_rakit_parts/inforow_418.png", dx + 30 - 4, dy + 362 - 4, dw - 60 + 8, 62);
        Img(det.transform, "EffectIcon", "07_stats_bars/ikon/ikon_hp_heart_chip.png", dx + 36, dy + 368, 38, 38);
        SvgText(det.transform, "Lbl_EFFECT", dx + 100, dy + 397, "EFFECT", 16, ColorMuted, "start", false);
        detailEffectTxts = SvgTextWithShadowPair(det.transform, "Val_EFFECT", dx + dw - 48, dy + 399, "+25 HP", 28, ColorWhite, "end");

        // OWNED row (dx+30, dy+428, 490x54)
        Img(det.transform, "Row_OWNED", "13_rakit_parts/inforow_418.png", dx + 30 - 4, dy + 428 - 4, dw - 60 + 8, 62);
        SvgText(det.transform, "Lbl_OWNED", dx + 100, dy + 463, "OWNED", 16, ColorMuted, "start", false);
        detailOwnedTxts = SvgTextWithShadowPair(det.transform, "Val_OWNED", dx + dw - 48, dy + 465, "x2", 28, ColorGold, "end");

        // QUANTITY Stepper (right aligned at dy+508)
        SvgText(det.transform, "Lbl_QUANTITY", dx + 34, dy + 548, "QUANTITY", 24, ColorMuted, "start", false);
        float stx = dx + dw - 30 - 226, sty = dy + 508;
        Btn(det.transform, "Btn_QtyMinus", stx, sty, 60, 60, "-", "dark", 44, uiManager.ShopQtyMinus);
        Img(det.transform, "QtyBox", "13_rakit_parts/stepper_val_box.png", stx + 68 - 4, sty - 4, 98, 68);
        qtyTxt = SvgText(det.transform, "QtyValue", stx + 113, sty + 44, "1", 38, ColorWhite, "middle", false);
        Btn(det.transform, "Btn_QtyPlus", stx + 166, sty, 60, 60, "+", "green", 44, uiManager.ShopQtyPlus);

        // BUY Button (dx+30, dy+dh-96, dw-60, 78): cash icon + BUY + total, centred as a group
        float by = dy + dh - 96;
        GameObject buyBtnObj = Btn(det.transform, "Btn_BUY_Detail", dx + 30, by, dw - 60, 78, null, "green", 40, uiManager.BuySelectedShopItem);
        buyBtnImg = buyBtnObj.GetComponent<Image>();
        MoneyIcon(det.transform, "BuyMoneyIcon", dx + 154, by + 12, 78);
        SvgText(det.transform, "BuyLabel", dx + 242, by + 53, "BUY", 40, ColorWhite, "start", true);
        buyPriceTxts = SvgTextWithShadowPair(det.transform, "BuyTotalPrice", dx + 344, by + 53, "60", 40, ColorGold, "start");

        BuildHeader(s.transform, uiManager, moneyDisplays);
        BuildFooter(s.transform, uiManager, true);
        return s;
    }

    private static ShopCardUI BuildShopItemCard(
        Transform parent, int index, float x, float y, float w, float h,
        string itemName, string subText, int price, string artPath, string tag,
        string desc1, string desc2, string effect, int kind, int amt,
        bool startSelected, UnityAction onSelect, UnityAction onQuickBuy)
    {
        GameObject card = CreateGroup($"ShopCard_{index}_{itemName.Replace(' ', '_')}", parent);
        float cx = x + w * 0.5f, artCy = y + 114;
        Image panelImg = Panel(card.transform, "DarkPanel", x, y, w, h, true);
        panelImg.raycastTarget = true;
        Button selBtn = panelImg.gameObject.AddComponent<Button>();
        selBtn.transition = Selectable.Transition.None;
        UnityEventTools.AddPersistentListener(selBtn.onClick, onSelect);

        Image glowImg = Img(card.transform, "CardGlow", startSelected ? "13_rakit_parts/glow_yellow.png" : "13_rakit_parts/glow_red.png",
            cx - 84, artCy - 84, 168, 168, false, 0.85f);

        Sprite artSp = LoadSprite(artPath);
        ImgSprite(card.transform, "ItemArt", artSp, cx - 95, artCy - 73, 190, 146);

        SvgText(card.transform, "ItemName", cx, y + 204, itemName, 30, ColorWhite, "middle", true);
        SvgText(card.transform, "ItemSub", cx, y + 230, subText, 20, ColorMuted, "middle", false);
        TextMeshProUGUI notEnoughTxt = SvgText(card.transform, "NotEnoughCash", cx, y + 252, "NOT ENOUGH CASH", 16, ColorBroke, "middle", false);
        notEnoughTxt.gameObject.SetActive(price > 100);

        // Price Button (x+30, y+h-66, w-60, 52)
        bool affordInit = price <= 100;
        GameObject priceBtnObj = Btn(card.transform, "Btn_Price", x + 30, y + h - 66, w - 60, 52, null, affordInit ? "green" : "dark", 36, onQuickBuy);
        Image priceBtnImg = priceBtnObj.GetComponent<Image>();
        MoneyIcon(card.transform, "PriceMoneyIcon", cx - 66, y + h - 66 + 6, 59);
        TextMeshProUGUI[] priceTxts = SvgTextWithShadowPair(card.transform, "PriceValue", cx - 2, y + h - 66 + 39, price.ToString(), 38, affordInit ? ColorWhite : ColorBroke, "start");

        if (!string.IsNullOrEmpty(tag))
        {
            bool redTag = (tag == "BEST VALUE" || tag == "MAX 1/GAME");
            float tagW = tag.Length > 8 ? 160f : 128f;
            Btn(card.transform, "TagBadge", x + 18, y + 16, tagW, 36, tag, redTag ? "red" : "yellow", 19);
        }

        // Yellow frame goes last so it wraps the card, tag included
        Image selBorder = Img(card.transform, "SelectedBorder", "13_rakit_parts/shop_sel_border_330.png", x - 4, y - 4, w + 8, h + 8);
        selBorder.gameObject.SetActive(startSelected);

        return new ShopCardUI
        {
            itemIndex = index,
            itemName = itemName,
            subtitle = subText,
            descLine1 = desc1,
            descLine2 = desc2,
            effectText = effect,
            unitPrice = price,
            rewardKind = kind,
            rewardAmount = amt,
            artSprite = artSp,
            selectedBorder = selBorder.gameObject,
            notEnoughCashLabel = notEnoughTxt.gameObject,
            glowImage = glowImg,
            yellowGlowSprite = LoadSprite("13_rakit_parts/glow_yellow.png"),
            redGlowSprite = LoadSprite("13_rakit_parts/glow_red.png"),
            priceButtonImage = priceBtnImg,
            greenBtnSprite = LoadSprite("04_buttons/png/btn_green_M_blank.png"),
            darkBtnSprite = LoadSprite("04_buttons/png/btn_dark_M_blank.png"),
            priceTexts = priceTxts
        };
    }

    #endregion

    #region 09 - Daily Reward Screen (build4.py -> daily_body, Day 7 Mystery Chest Unlocks HAZMAT!)

    private static GameObject BuildDailyRewardScreen(
        Transform parent, OutbreakUIManager uiManager, List<TextMeshProUGUI> moneyDisplays,
        out DailyCardUI[] dailyCards,
        out TextMeshProUGUI[] streakDayTxts,
        out TextMeshProUGUI streakProgressTxt,
        out Image[] streakSegments,
        out TextMeshProUGUI[] dailyTimerTxts,
        out OutbreakButton claimBtn,
        out TextMeshProUGUI bottomHintTxt)
    {
        GameObject s = CreateScreenRoot("09_DailyRewardScreen", parent);
        BuildMenuBackground(s.transform);
        BuildTabs(s.transform, new[] { "DAILY REWARD" }, 0, null);
        SvgText(s.transform, "Subtitle", 520, 174, "Log in every day for bigger rewards", 26, ColorSubText, "start", false);

        // Streak Banner (40, 250, 1840, 130)
        float bx = 40, by = 250, bw = 1840, bh = 130;
        GameObject banner = CreateGroup("StreakBanner", s.transform);
        Panel(banner.transform, "DarkPanel", bx, by, bw, bh, true);
        Img(banner.transform, "GiftGlow", "13_rakit_parts/glow_yellow.png", bx + 90 - 62, by + bh * 0.5f - 62, 124, 124, false, 0.7f);
        Img(banner.transform, "GiftIcon", "06_icons_ui/png/uiicon_gift.png", bx + 40, by + bh * 0.5f - 50, 100, 100);
        SvgText(banner.transform, "Lbl_LoginStreak", bx + 170, by + 52, "LOGIN STREAK", 22, ColorMuted, "start", false);
        streakDayTxts = SvgTextWithShadowPair(banner.transform, "Txt_StreakDay", bx + 170, by + 104, "DAY 3", 58, ColorGold, "start");

        // 7-Segment Streak Bar, centred between the day text and the countdown pill
        float segX0 = 690, segY = by + 64, segTotalW = 560, segH = 36, segGap = 8;
        streakProgressTxt = SvgText(banner.transform, "Txt_StreakCount", segX0, by + 50, "STREAK  2 / 7", 22, ColorMuted, "start", false);
        ColorRect(banner.transform, "StreakBarBg", segX0 - 6, segY - 6, segTotalW + 12, segH + 12, ColorInk);
        float segW = (segTotalW - 6f * segGap) / 7f;
        streakSegments = new Image[7];
        for (int i = 0; i < 7; i++)
        {
            streakSegments[i] = ColorRect(banner.transform, $"StreakSeg_{i + 1}", segX0 + i * (segW + segGap), segY, segW, segH, i < 2 ? ColorHazard : Hex("#333337"));
        }

        // Countdown Pill (right side of the banner, 304x76)
        float pillX = bx + bw - 40 - 304, pillY = by + (bh - 76) * 0.5f;
        GameObject pill = CreateGroup("CountdownPill", s.transform);
        Img(pill.transform, "PillBg", "13_rakit_parts/daily_countdown_bg_304.png", pillX - 4, pillY - 4, 312, 84);
        Img(pill.transform, "ClockIcon", "06_icons_ui/png/uiicon_clock.png", pillX + 16, pillY + 11, 54, 54);
        SvgText(pill.transform, "Lbl_NextReward", pillX + 84, pillY + 32, "NEXT REWARD IN", 17, ColorMuted, "start", false);
        dailyTimerTxts = SvgTextWithShadowPair(pill.transform, "Txt_Countdown", pillX + 84, pillY + 64, "12:34:56", 36, ColorWhite, "start");

        // 7 Day Cards (cw=245, h=340, y=414)
        var days = new (int d, string amt, string sub, string artPath, int kind, int val)[]
        {
            (1, "+50", "CASH", "13_shop_komponen/png/artitem_cash_x1.png", 0, 50),
            (2, "+100", "CASH", "13_shop_komponen/png/artitem_cash_x1.png", 0, 100),
            (3, "x1", "MEDKIT", "13_shop_komponen/png/artitem_medkit_x1.png", 1, 1),
            (4, "+150", "CASH", "13_shop_komponen/png/artitem_cash_x2.png", 0, 150),
            (5, "x30", "AMMO", "13_shop_komponen/png/artitem_ammo_x1.png", 2, 30),
            (6, "x2", "MEDKIT", "13_shop_komponen/png/artitem_medkit_x3.png", 1, 2),
            (7, "HAZMAT", "MYSTERY CHEST", "13_shop_komponen/png/artitem_chest.png", 3, 250)
        };

        float cw = 245f, ch = 340f, gap = (1840f - 7f * cw) / 6f;
        GameObject rowGrp = CreateGroup("DaysGrid", s.transform);
        dailyCards = new DailyCardUI[7];
        for (int i = 0; i < 7; i++)
        {
            var d = days[i];
            float cx = 40f + i * (cw + gap);
            dailyCards[i] = BuildDailyCard(rowGrp.transform, cx, 414f, cw, ch, d.d, d.amt, d.sub, d.artPath, d.kind, d.val, uiManager);
        }

        // Claim Button (700, 788, 520, 92)
        GameObject claimObj = Btn(s.transform, "Btn_ClaimDaily", 700, 788, 520, 92, "CLAIM DAY 3", "green", 42, uiManager.ClaimDailyReward);
        claimBtn = claimObj.GetComponent<OutbreakButton>();
        bottomHintTxt = SvgText(s.transform, "BottomHintTxt", 960, 926, "Come back tomorrow for Day 4", 22, ColorMuted, "middle", false);

        BuildHeader(s.transform, uiManager, moneyDisplays);
        BuildFooter(s.transform, uiManager, true);
        return s;
    }

    private static DailyCardUI BuildDailyCard(
        Transform parent, float x, float y, float w, float h,
        int day, string amount, string sub, string artPath, int rewardKind, int rewardVal, OutbreakUIManager uiManager)
    {
        bool isBonus = (day == 7);
        bool isClaimed = (day < 3);
        bool isToday = (day == 3);

        GameObject card = CreateGroup($"DayCard_{day}", parent);
        Image panelImg = Panel(card.transform, "DarkPanel", x, y, w, h, true);
        panelImg.raycastTarget = true;
        Button cardBtn = panelImg.gameObject.AddComponent<Button>();
        cardBtn.transition = Selectable.Transition.None;
        UnityEventTools.AddPersistentListener(cardBtn.onClick, new UnityAction(uiManager.ClaimDailyReward));

        string headPath = isClaimed ? "13_rakit_parts/day_head_dark.png"
                        : (isBonus ? "13_rakit_parts/day_head_gold.png"
                        : (isToday ? "13_rakit_parts/day_head_yellow.png" : "13_rakit_parts/day_head_red.png"));
        Image headImg = Img(card.transform, "DayHead", headPath, x - 4, y - 4, w + 8, 64);
        Color headCol = (isBonus || isToday) ? ColorInk : ColorWhite;
        TextMeshProUGUI[] dayTitleTxts = SvgTextWithShadowPair(card.transform, "DayTitle", x + w * 0.5f, y + 40, $"DAY {day}", 32, headCol, "middle");

        // All art shares one box, below the TODAY / BONUS chip
        float cx = x + w * 0.5f, cy = y + 172f;
        Img(card.transform, "DayGlow", (isToday || isBonus) ? "13_rakit_parts/glow_yellow.png" : "13_rakit_parts/glow_red.png",
            cx - 96, cy - 96, 192, 192, false, isToday ? 0.95f : 0.6f);

        Img(card.transform, "RewardArt", artPath, cx - 100, cy - 77, 200, 154);

        if (isBonus)
        {
            // Show the HAZMAT rifle over the Day 7 Mystery Chest so the player sees the exclusive gun prize!
            FitSprite(card.transform, "BonusGunPreview", LoadSprite(GunArtPaths[1]), cx, cy + 18, 180, 80);
        }

        int amtFont = amount.Length < 8 ? 36 : 28;
        TextMeshProUGUI[] amtTxts = SvgTextWithShadowPair(card.transform, "RewardAmount", cx, y + h - 52, amount, amtFont, isClaimed ? ColorFooterVer : ColorGold, "middle");
        SvgText(card.transform, "RewardSub", cx, y + h - 22, sub, 18, ColorMuted, "middle", false);

        // Claimed overlay (Dark dim + green check circle)
        GameObject claimedGrp = CreateGroup("ClaimedOverlay", card.transform);
        ColorRect(claimedGrp.transform, "ClaimedDim", x + 4, y + 58, w - 8, h - 62, new Color(0f, 0f, 0f, 0.55f));
        Img(claimedGrp.transform, "ClaimedCheck", "13_rakit_parts/check_green.png", cx - 38, cy - 38, 76, 76);
        claimedGrp.SetActive(isClaimed);

        // Today highlight border + TODAY chip inside the card
        Image todayBorder = Img(card.transform, "TodayBorder", "13_rakit_parts/day_today_border.png", x - 4, y - 4, w + 8, h + 8);
        todayBorder.gameObject.SetActive(isToday);
        GameObject todayBadge = Btn(card.transform, "Badge_TODAY", cx - 50, y + 68, 100, 32, "TODAY", "yellow", 19);
        todayBadge.SetActive(isToday);

        // Day 7 Bonus border + BONUS chip inside the card
        if (isBonus)
        {
            Img(card.transform, "BonusBorder", "13_rakit_parts/day_bonus_border.png", x - 4, y - 4, w + 8, h + 8);
            Btn(card.transform, "Badge_BONUS", cx - 52, y + 68, 104, 32, "BONUS", "red", 19);
        }

        return new DailyCardUI
        {
            dayNumber = day,
            amountLabel = amount,
            subLabel = sub,
            rewardKind = rewardKind,
            rewardAmount = rewardVal,
            artSprite = LoadSprite(artPath),
            headImage = headImg,
            headClaimedSprite = LoadSprite("13_rakit_parts/day_head_dark.png"),
            headTodaySprite = LoadSprite("13_rakit_parts/day_head_yellow.png"),
            headUpcomingSprite = LoadSprite("13_rakit_parts/day_head_red.png"),
            headBonusSprite = LoadSprite("13_rakit_parts/day_head_gold.png"),
            dayTitleTexts = dayTitleTxts,
            amountTexts = amtTxts,
            claimedOverlay = claimedGrp,
            todayBorder = todayBorder.gameObject,
            todayBadge = todayBadge
        };
    }

    #endregion

    #region 10 - Top Up Cash Screen (build3.py -> layer_topup)

    private static GameObject BuildTopUpScreen(Transform parent, OutbreakUIManager uiManager, List<TextMeshProUGUI> moneyDisplays)
    {
        GameObject s = CreateScreenRoot("10_TopUpScreen", parent);
        BuildMenuBackground(s.transform);
        BuildTabs(s.transform, new[] { "TOP UP" }, 0, null);
        SvgText(s.transform, "Subtitle", 520, 174, "Choose a cash pack", 26, ColorSubText, "start", false);

        var packs = new (int amount, string price, string tag, string bonus, int tier)[]
        {
            (100, "Rp 5.000", null, null, 1),
            (500, "Rp 20.000", null, "+10%", 1),
            (1000, "Rp 35.000", "POPULAR", null, 2),
            (2500, "Rp 80.000", null, "+15%", 2),
            (5000, "Rp 150.000", "BEST VALUE", "+20%", 3),
            (10000, "Rp 280.000", null, "+25%", 3)
        };

        float cw = 520, ch = 290, gap = 44, vgap = 24;
        float x0 = (1920f - (3f * cw + 2f * gap)) * 0.5f; // 136
        GameObject grid = CreateGroup("PackGrid", s.transform);

        for (int i = 0; i < packs.Length; i++)
        {
            var p = packs[i];
            float cx = x0 + (i % 3) * (cw + gap);
            float cy = 248 + (i / 3) * (ch + vgap);
            BuildPackCard(grid.transform, cx, cy, cw, ch, p.amount, p.price, p.tag, p.bonus, p.tier, uiManager);
        }
        uiManager.AssignTopUpArt(LoadSprite("13_shop_komponen/png/artitem_cash_x2.png"));

        // Payment Methods row
        SvgText(s.transform, "PayWithLbl", x0, 916, "PAY WITH", 20, ColorMuted, "start", false);
        Btn(s.transform, "Btn_QRIS", x0 + 122, 890, 102, 36, "QRIS", "dark", 19);
        Btn(s.transform, "Btn_EWALLET", x0 + 238, 890, 154, 36, "E-WALLET", "dark", 19);
        Btn(s.transform, "Btn_BANK", x0 + 406, 890, 218, 36, "BANK TRANSFER", "dark", 19);

        BuildHeader(s.transform, uiManager, moneyDisplays);
        BuildFooter(s.transform, uiManager, true);
        return s;
    }

    private static void BuildPackCard(Transform parent, float x, float y, float w, float h, int amount, string price, string tag, string bonus, int tier, OutbreakUIManager uiManager)
    {
        bool hot = !string.IsNullOrEmpty(tag);
        GameObject card = CreateGroup($"Pack_{amount}", parent);
        float cx = x + w * 0.5f;
        Panel(card.transform, "DarkPanel", x, y, w, h, true);
        Img(card.transform, "PackGlow", hot ? "13_rakit_parts/glow_yellow.png" : "13_rakit_parts/glow_red.png",
            cx - 78, y + 82 - 78, 156, 156, false, 0.8f);

        // Isometric cash stack art (x1 / x2 / x3): stack and shadow end above the amount text
        string cashArtPath = $"13_shop_komponen/png/artitem_cash_x{Mathf.Clamp(tier, 1, 3)}.png";
        float artW = tier == 1 ? 200f : (tier == 2 ? 196f : 190f);
        float artH = artW * (200f / 260f);
        float artCy = tier == 1 ? y + 66f : (tier == 2 ? y + 71f : y + 73f);
        Img(card.transform, "MoneyStackArt", cashArtPath, cx - artW * 0.5f, artCy - artH * 0.5f, artW, artH);

        string amtFormatted = "+" + amount.ToString("N0").Replace(',', '.');
        SvgText(card.transform, "AmountTxt", cx, y + 186, amtFormatted, 52, ColorGold, "middle", true);
        SvgText(card.transform, "CashLbl", cx, y + 208, "CASH", 18, ColorMuted, "middle", false);

        if (!string.IsNullOrEmpty(bonus))
        {
            Btn(card.transform, "BonusBadge", x + w - 20 - 164, y + 16, 164, 38, $"{bonus} BONUS", "green", 19);
        }

        if (hot)
        {
            bool best = tag == "BEST VALUE";
            Btn(card.transform, "TagBadge", x + 20, y + 16, best ? 162 : 134, 38, tag, best ? "red" : "yellow", 20);
        }

        GameObject buyBtn = Btn(card.transform, "Btn_BuyPrice", x + 36, y + h - 68, w - 72, 50, price, "green", 30);
        // Payments are disabled in the test build: the pack only shows a "coming soon" popup
        UnityEventTools.AddPersistentListener(buyBtn.GetComponent<Button>().onClick, uiManager.ShowTopUpUnavailable);
    }

    #endregion

    #region 11 - Gameplay HUD Screen (build2.py -> scene, hud, hint_bar + build6.py alerts + Playable OutbreakGameplayController)

    private static GameObject BuildGameplayHUDScreen(
        Transform parent, OutbreakUIManager uiManager,
        out TextMeshProUGUI[] objTitleTxts,
        out TextMeshProUGUI[] objCountTxts,
        out TextMeshProUGUI[] timerTxts)
    {
        GameObject s = CreateScreenRoot("11_GameplayHUD", parent);
        OutbreakGameplayController gameplayCtrl = s.AddComponent<OutbreakGameplayController>();

        // Scene battlefield world container + hero
        GameObject worldObj = CreateScreenRoot("GameplayWorld", s.transform);
        Sprite defBgSprite = LoadSprite("02_background/bg_game.jpg");
        Sprite m2BgSprite = LoadSprite("02_background/bg_game2.jpg"); // kit 6 map 2 (dusk)
        Image bgImg = ImgSprite(worldObj.transform, "BG_Game", defBgSprite, 0, 0, 1920, 1080);
        Image shadowImg = Img(worldObj.transform, "HeroShadow", "13_rakit_parts/ellipse_black.png", 520 - 150, 910 - 18, 300, 36, false, 0.5f);
        Image heroImg = Img(worldObj.transform, "HeroPlayer", "14_sprites/hero/r0_c0.png", 520 - 140, 803 - 135, 280, 250, false, 1f);

        // Top-Left Player Panel (40, 30, 490, 190)
        GameObject playerHud = CreateGroup("HUD_PlayerPanel", s.transform);
        Panel(playerHud.transform, "DarkPanel", 40, 30, 490, 190, true);
        Img(playerHud.transform, "WeaponBox", "13_rakit_parts/hud_weapon_box.png", 56 - 4, 46 - 4, 158, 166);
        Img(playerHud.transform, "WeaponGlow", "13_rakit_parts/glow_red.png", 131 - 62, 112 - 62, 124, 124, false, 0.8f);
        // Equipped gun icon + name; OutbreakGameplayController swaps both when a mission starts
        Image weaponIconImg = Img(playerHud.transform, "WeaponIcon", GunArtPaths[0], 131 - 62, 106 - 42, 124, 84);
        weaponIconImg.preserveAspect = true;
        TextMeshProUGUI weaponNameTxt = SvgText(playerHud.transform, "WeaponNameTxt", 131, 190, "LUCKY", 22, Hex("#C9C3B5"), "middle", false);

        Img(playerHud.transform, "HpIcon", "07_stats_bars/ikon/ikon_hp_heart_chip.png", 224, 56, 60, 60);
        Img(playerHud.transform, "HpFrame", "13_rakit_parts/hud_hp_frame.png", 292 - 4, 62 - 4, 214, 50);
        Image hpFill = Img(playerHud.transform, "HpFill", "13_rakit_parts/hud_hp_fill.png", 292 - 4, 62 - 4, 214, 50);
        MakeFilled(hpFill);
        TextMeshProUGUI[] hpTxts = SvgTextWithShadowPair(playerHud.transform, "HpValueTxt", 398, 94, "100", 30, ColorWhite, "middle");

        Img(playerHud.transform, "AmmoIcon", "07_stats_bars/ikon/ikon_ammo_chip.png", 224, 130, 60, 60);
        TextMeshProUGUI[] ammoTxts = SvgTextWithShadowPair(playerHud.transform, "AmmoCountTxt", 300, 176, "30", 42, ColorWhite, "start");
        TextMeshProUGUI ammoLbl = SvgText(playerHud.transform, "AmmoLabelTxt", 366, 176, "AMMO", 22, ColorMuted, "start", false);

        // Top-Center Objective Panel (650, 30, 620, 104) - Non-overlapping Title & Progress + Full-Width Track & Fill Bar
        GameObject objHud = CreateGroup("HUD_ObjectivePanel", s.transform);
        Panel(objHud.transform, "DarkPanel", 650, 30, 620, 104, true);
        Img(objHud.transform, "SkullCircle", "13_rakit_parts/circle_red_36.png", 710 - 41, 82 - 41, 82, 82);
        Img(objHud.transform, "SkullIcon", "10_game_art_png/w_skull.png", 692, 64, 36, 36);
        objTitleTxts = SvgTextWithShadowPair(objHud.transform, "ObjTitle", 760, 72, "KILL 20 ZOMBIE", 26, ColorWhite, "start");
        objCountTxts = SvgTextWithShadowPair(objHud.transform, "ObjCount", 1244, 74, "0/20", 32, ColorGold, "end");
        Img(objHud.transform, "ObjProgressTrack", "13_rakit_parts/hud_obj_progress.png", 752 - 4, 92 - 4, 496, 30);
        Image objFill = Img(objHud.transform, "ObjProgressFill", "13_rakit_parts/goal_hp_fill.png", 758, 94, 480, 22);
        MakeFilled(objFill);
        objFill.fillAmount = 0f;

        // Timer Pill (870, 156, 180, 64)
        GameObject timerHud = CreateGroup("HUD_TimerPill", s.transform);
        Img(timerHud.transform, "TimerPillBg", "13_rakit_parts/hud_timer_pill.png", 870 - 4, 156 - 4, 188, 72);
        Img(timerHud.transform, "ClockIcon", "06_icons_ui/png/uiicon_clock.png", 876, 158, 60, 60);
        timerTxts = SvgTextWithShadowPair(timerHud.transform, "TimerTxt", 1030, 203, "90", 40, ColorWhite, "end");
        uiManager.AssignHudCenter(objHud, timerHud);

        // Top-Right Pause Button (1790, 30, 92, 92)
        IconBtn(s.transform, "Btn_Pause", 1790, 30, 92, "red", "06_icons_ui/png/uiicon_pause.png", 48, uiManager.OpenPauseModal);

        // Out of ammo: glow + frame around the ammo box button (drawn first so the glow stays behind the button)
        GameObject ammoHighlight = CreateGroup("HUD_AmmoBoxHighlight", s.transform);
        Img(ammoHighlight.transform, "HighlightGlow", "13_rakit_parts/glow_yellow.png", 250 - 104, 934 - 104, 208, 208, false, 0.9f);
        Img(ammoHighlight.transform, "HighlightFrame", "13_rakit_parts/ammo_highlight_frame.png", 176 - 4, 854 - 4, 156, 214);
        ammoHighlight.SetActive(false);

        // Bottom-Left item buttons: stock badge in the corner, keyboard key below
        TextMeshProUGUI medkitTxt = BuildHudItemButton(s.transform, "Medkit", 46, 868, "13_shop_komponen/png/artitem_medkit_single.png", "2", "E", gameplayCtrl.UseMedkit);
        TextMeshProUGUI ammoBoxTxt = BuildHudItemButton(s.transform, "AmmoBox", 190, 868, "13_shop_komponen/png/artitem_ammobox_single.png", "1", "Q", gameplayCtrl.UseAmmoBox);

        // Bottom-Center Hint Bar (690, 996, 580, 64) - contents centred: W A S D MOVE + CLICK SHOOT
        GameObject hintBar = CreateGroup("HUD_HintBar", s.transform);
        Img(hintBar.transform, "HintBg", "13_rakit_parts/hud_hint_bg.png", 690, 996, 580, 64);
        Btn(hintBar.transform, "Key_W", 713, 1004, 46, 40, "W", "bone", 24);
        Btn(hintBar.transform, "Key_A", 765, 1004, 46, 40, "A", "bone", 24);
        Btn(hintBar.transform, "Key_S", 817, 1004, 46, 40, "S", "bone", 24);
        Btn(hintBar.transform, "Key_D", 869, 1004, 46, 40, "D", "bone", 24);
        SvgText(hintBar.transform, "Lbl_Move", 929, 1036, "MOVE", 24, ColorWhite, "start", false);
        Btn(hintBar.transform, "Key_Click", 1027, 1004, 120, 40, "CLICK", "red", 20, gameplayCtrl.TriggerShootFromButton);
        SvgText(hintBar.transform, "Lbl_Shoot", 1159, 1036, "SHOOT", 24, ColorWhite, "start", false);

        // Boss bar (Mission 5) under the timer
        BuildBossBar(s.transform, 580, 232, 760, out GameObject bossRoot, out Image bossFill, out TextMeshProUGUI[] bossPercentTxts);

        // HP below 25%: red vignette tints the whole screen + chip under the player panel
        Image lowHpVignette = Img(s.transform, "HUD_LowHpVignette", "08_hud_gameplay/png/hud_low_hp_vignette.png", 0, 0, 1920, 1080);
        lowHpVignette.gameObject.SetActive(false);
        GameObject lowHpChip = Img(s.transform, "HUD_LowHpChip", "08_hud_gameplay/png/hud_low_hp_chip.png", 36, 240, 264, 70).gameObject;
        lowHpChip.SetActive(false);

        // Wire sliced sprites for Hero (36 frames), Walker Zombie (24 frames), and Heavy Hard-Hat Zombie (36 frames)
        var heroSet = new CharacterSpriteSet
        {
            idle = LoadSpriteRow("14_sprites/hero", 0, 6),
            walk = LoadSpriteRow("14_sprites/hero", 1, 6),
            shootOrAttack = LoadSpriteRow("14_sprites/hero", 2, 6),
            hurt = LoadSpriteRow("14_sprites/hero", 3, 6),
            run = LoadSpriteRow("14_sprites/hero", 4, 6),
            death = LoadSpriteRow("14_sprites/hero", 5, 6)
        };
        var walkerSet = new CharacterSpriteSet
        {
            idle = LoadSpriteRow("14_sprites/zombie_walker", 0, 4),
            walk = LoadSpriteRow("14_sprites/zombie_walker", 1, 4),
            run = LoadSpriteRow("14_sprites/zombie_walker", 2, 4),
            hurt = LoadSpriteRow("14_sprites/zombie_walker", 3, 4),
            shootOrAttack = LoadSpriteRow("14_sprites/zombie_walker", 4, 4),
            death = LoadSpriteRow("14_sprites/zombie_walker", 5, 4)
        };
        var heavySet = new CharacterSpriteSet
        {
            idle = LoadSpriteRow("14_sprites/zombie_heavy", 0, 6),
            walk = LoadSpriteRow("14_sprites/zombie_heavy", 1, 6),
            run = LoadSpriteRow("14_sprites/zombie_heavy", 2, 6),
            hurt = LoadSpriteRow("14_sprites/zombie_heavy", 3, 6),
            death = LoadSpriteRow("14_sprites/zombie_heavy", 4, 6),
            shootOrAttack = LoadSpriteRow("14_sprites/zombie_heavy", 5, 6)
        };

        gameplayCtrl.Setup(
            heroSet, walkerSet, heavySet,
            worldObj.GetComponent<RectTransform>(),
            bgImg, defBgSprite, m2BgSprite,
            heroImg.rectTransform, heroImg, shadowImg.rectTransform,
            hpFill, hpTxts, new[] { weaponNameTxt }, ammoTxts, ammoLbl, new[] { medkitTxt }, new[] { ammoBoxTxt }, objFill, weaponIconImg
        );
        gameplayCtrl.SetupAlerts(lowHpVignette, lowHpChip, ammoHighlight, bossRoot, bossFill, bossPercentTxts,
            LoadSpriteSet("13_rakit_parts/zombie_hp_bar_{0}.png", 0, 8));

        return s;
    }

    private static TextMeshProUGUI BuildHudItemButton(Transform parent, string name, float x, float y, string artPath, string count, string key, UnityAction onClick)
    {
        const float size = 120f;
        IconBtn(parent, $"Btn_{name}", x, y, size, "dark", artPath, 74, onClick);
        Img(parent, $"{name}Badge", "13_rakit_parts/badge_red_20.png", x + size - 24 - 24, y + 24 - 24, 48, 48);
        TextMeshProUGUI countTxt = SvgText(parent, $"{name}Count", x + size - 24, y + 24 + 9, count, 26, ColorWhite, "middle", false);
        Img(parent, $"{name}Key", $"04_buttons/png/keycap_{key}_small.png", x + size * 0.5f - 23 - 3.5f, y + size + 20 - 3.5f, 53, 53);
        return countTxt;
    }

    private static void BuildBossBar(Transform parent, float x, float y, float w, out GameObject root, out Image fill, out TextMeshProUGUI[] percentTxts)
    {
        root = CreateGroup("HUD_BossBar", parent);
        Panel(root.transform, "BossPanel", x, y, w, 84, true);
        Img(root.transform, "BossCircle", "13_rakit_parts/circle_red_36.png", x + 44 - 41, y + 42 - 41, 82, 82);
        Img(root.transform, "BossSkull", "10_game_art_png/w_skull.png", x + 22, y + 20, 44, 44);
        SvgText(root.transform, "BossName", x + 92, y + 34, "BOSS", 24, Hex("#FF8A8A"), "start", true);
        percentTxts = SvgTextWithShadowPair(root.transform, "BossPercent", x + w - 22, y + 34, "100%", 24, ColorWhite, "end");
        ColorRect(root.transform, "BossBarBg", x + 92, y + 40, w - 118, 34, ColorInk);
        fill = MakeFilled(Img(root.transform, "BossBarFill", "13_rakit_parts/goal_hp_fill.png", x + 98, y + 46, w - 130, 22));
        root.SetActive(false);
    }

    private static Sprite[] LoadSpriteRow(string folderRelPath, int row, int cols)
    {
        var list = new List<Sprite>(cols);
        for (int c = 0; c < cols; c++)
        {
            Sprite sp = LoadSprite($"{folderRelPath}/r{row}_c{c}.png");
            if (sp != null) list.Add(sp);
        }
        return list.ToArray();
    }

    #endregion

    #region 12, 13, 14 - Pause, Win & Lose Modals (build2.py -> modal)

    private static GameObject CreateModalOverlay(Transform parent)
    {
        GameObject ov = CreateScreenRoot("ModalOverlay", parent);
        Image dim = ColorRect(ov.transform, "Dimmer", 0, 0, 1920, 1080, new Color(0f, 0f, 0f, 0.62f));
        dim.raycastTarget = true;
        Img(ov.transform, "Vignette", "02_background/bg_4_vignette.png", 0, 0, 1920, 1080);
        return ov;
    }

    private static GameObject BuildPauseModal(
        Transform parent, OutbreakUIManager uiManager,
        out OutbreakSwitch pauseSoundSw, out OutbreakSwitch pauseMusicSw, out Image pauseSoundImg)
    {
        pauseSoundSw = null;
        pauseMusicSw = null;
        pauseSoundImg = null;
        GameObject m = CreateScreenRoot("12_PauseModal", parent);
        float x = 600, y = 200, w = 720, h = 760, cx = 960;

        // modal_frame_pause_blank.png has the 720x760 modal drawn at (20, 100) inside 780x890
        Img(m.transform, "ModalFrame", "05_panels_cards/png/modal_frame_pause_blank.png", x - 20, y - 100, 780, 890);
        SvgText(m.transform, "ModalTitle", cx, y + 252, "GAME PAUSED", 84, ColorHazard, "middle", true);
        SvgText(m.transform, "PauseSubtitle", cx, y + 316, "Take a breather, survivor.", 28, ColorPauseSub, "middle", false);

        // Two groups (icon + label + switch) laid out symmetrically around the centre
        var audioToggles = new (string lb, string chip, bool on)[]
        {
            ("SOUND", "ikon_sound_on_chip", true),
            ("MUSIC", "ikon_music_chip", true)
        };
        const float groupW = 194f, groupGap = 92f;
        for (int i = 0; i < audioToggles.Length; i++)
        {
            float qx = cx - (2f * groupW + groupGap) * 0.5f + i * (groupW + groupGap);
            float ty = y + 386;
            Image aImg = Img(m.transform, $"AudioIcon_{audioToggles[i].lb}", $"07_stats_bars/ikon/{audioToggles[i].chip}.png", qx, ty, 57.6f, 57.6f);
            if (audioToggles[i].lb == "SOUND") pauseSoundImg = aImg;
            SvgText(m.transform, $"AudioLbl_{audioToggles[i].lb}", qx + 70, ty + 22, audioToggles[i].lb, 22, ColorWhite, "start", false);
            GameObject swObj = BuildModularSwitch(m.transform, $"PauseSwitch_{audioToggles[i].lb}", qx + 70, ty + 32, audioToggles[i].on, 0.62f);
            if (audioToggles[i].lb == "SOUND") pauseSoundSw = swObj.GetComponent<OutbreakSwitch>();
            else pauseMusicSw = swObj.GetComponent<OutbreakSwitch>();
        }

        BuildModalButtons(m.transform, cx, y, h, new (string, string, string, float, UnityAction)[]
        {
            ("HOME", "home", "dark", 112, uiManager.OpenConfirmQuitPopup),
            ("RESTART", "retry", "dark", 112, uiManager.RetryGame),
            ("RESUME", "play", "green", 142, uiManager.ResumeGame)
        });
        return m;
    }

    // Victory: stars, TIME / HP LEFT / KILLS, cash reward, "MISSION n UNLOCKED!" banner
    private static GameObject BuildWinModal(
        Transform parent, OutbreakUIManager uiManager,
        out Image starsImg, out TextMeshProUGUI[] timeTxts, out TextMeshProUGUI[] hpTxts, out TextMeshProUGUI[] killsTxts,
        out TextMeshProUGUI[] rewardTxts, out GameObject unlockBanner, out TextMeshProUGUI unlockTxt)
    {
        GameObject m = CreateScreenRoot("13_WinModal", parent);
        float x = 600, y = 150, w = 720, h = 820, cx = 960;

        Img(m.transform, "ModalFrame", "05_panels_cards/png/modal_frame_win_blank.png", x - 20, y - 100, 780, 950);
        starsImg = Img(m.transform, "Stars", "06_icons_ui/png/stars_3of3.png", cx - 140, y + 184 - 54, 280, 110);
        SvgText(m.transform, "ModalTitle", cx, y + 306, "VICTORY", 80, ColorGold, "middle", true);

        const float chipW = 156f, chipGap = 16f;
        float chipX = cx - (3f * chipW + 2f * chipGap) * 0.5f;
        timeTxts = BuildStatChip(m.transform, "TIME", chipX, y + 328, chipW, "1:04", ColorWhite);
        hpTxts = BuildStatChip(m.transform, "HP LEFT", chipX + chipW + chipGap, y + 328, chipW, "75", ColorWhite);
        killsTxts = BuildStatChip(m.transform, "KILLS", chipX + 2f * (chipW + chipGap), y + 328, chipW, "20/20", ColorToxic);

        Img(m.transform, "RewardBox", "13_rakit_parts/reward_box_blank.png", cx - 250 - 4, y + 410 - 4, 508, 86);
        Img(m.transform, "MoneyGlow", "13_rakit_parts/glow_yellow.png", cx - 77 - 38, y + 449 - 38, 76, 76, false, 0.35f);
        MoneyIcon(m.transform, "MoneyArt", cx - 122, y + 418, 90);
        rewardTxts = SvgTextWithShadowPair(m.transform, "RewardText", cx - 21, y + 470, "+100", 58, ColorGold, "start");

        // The banner sprite has sample text baked in, so its yellow centre is covered and relabelled
        unlockBanner = CreateGroup("UnlockBanner", m.transform);
        Img(unlockBanner.transform, "BannerStripes", "05_panels_cards/png/hazard_banner_unlocked.png", cx - 257.5f, y + 498, 515, 59);
        ColorRect(unlockBanner.transform, "BannerCover", cx - 178, y + 510, 356, 32, ColorHazard);
        unlockTxt = SvgText(unlockBanner.transform, "BannerText", cx, y + 535, "MISSION 2 UNLOCKED!", 25, ColorInk, "middle", false);

        BuildModalButtons(m.transform, cx, y, h, new (string, string, string, float, UnityAction)[]
        {
            ("HOME", "home", "dark", 112, uiManager.NavToMainMenu),
            ("RETRY", "retry", "dark", 112, uiManager.RetryGame),
            ("NEXT", "next", "green", 142, uiManager.NextLevel)
        });
        return m;
    }

    // Defeat: why you lost, objective progress, a tip, and a way to the SHOP
    private static GameObject BuildLoseModal(
        Transform parent, OutbreakUIManager uiManager,
        out TextMeshProUGUI objTitleTxt, out TextMeshProUGUI[] objCountTxts, out TextMeshProUGUI[] reasonTxts, out Image reasonIcon,
        out Image progressFill, out TextMeshProUGUI tipTxt)
    {
        GameObject m = CreateScreenRoot("14_LoseModal", parent);
        float x = 600, y = 150, w = 720, h = 820, cx = 960;

        Img(m.transform, "ModalFrame", "05_panels_cards/png/modal_frame_lose_blank.png", x - 20, y - 100, 780, 950);
        SvgText(m.transform, "ModalTitle", cx, y + 256, "DEFEAT", 80, ColorWhite, "middle", true);

        Img(m.transform, "ReasonBox", "13_rakit_parts/lose_reason_box.png", cx - 150 - 4, y + 278 - 4, 308, 64);
        reasonIcon = Img(m.transform, "ReasonIcon", "06_icons_ui/png/uiicon_clock.png", cx - 108, y + 283, 46, 46);
        reasonTxts = SvgTextWithShadowPair(m.transform, "ReasonText", cx - 48, y + 317, "TIME'S UP!", 30, ColorBroke, "start");
        foreach (var reasonTxt in reasonTxts) FitLeftAlignedText(reasonTxt, 190f, 18f);

        Img(m.transform, "ObjChip", "13_rakit_parts/modal_chip_500x62.png", cx - 250 - 4, y + 350 - 4, 508, 70);
        objTitleTxt = SvgText(m.transform, "ObjChipLbl", cx - 226, y + 391, "KILL 20 ZOMBIE", 26, ColorWhite, "start", false);
        objCountTxts = SvgTextWithShadowPair(m.transform, "ObjChipVal", cx + 226, y + 391, "0/20", 30, ColorBroke, "end");

        Img(m.transform, "ProgressEmpty", "07_stats_bars/bar/bar_kosong.png", cx - 250, y + 422, 500, 36);
        progressFill = MakeFilled(Img(m.transform, "ProgressFill", "07_stats_bars/bar/bar_penuh_merah.png", cx - 250, y + 422, 500, 36));
        progressFill.fillAmount = 0f;

        Img(m.transform, "TipBox", "13_rakit_parts/tip_box_blank.png", cx - 250 - 4, y + 470 - 4, 508, 78);
        Btn(m.transform, "Badge_TIP", cx - 250 + 14, y + 484, 70, 40, "TIP", "yellow", 22);
        tipTxt = SvgText(m.transform, "TipText", cx - 150, y + 513, "Buy a REVIVE to get a second chance.", 23, ColorBodyText, "start", false);
        Place(tipTxt.rectTransform, cx - 150, y + 488, 388, 36);
        tipTxt.enableAutoSizing = true;
        tipTxt.fontSizeMin = 14f;
        tipTxt.fontSizeMax = 23f;

        BuildModalButtons(m.transform, cx, y, h, new (string, string, string, float, UnityAction)[]
        {
            ("HOME", "home", "dark", 112, uiManager.NavToMainMenu),
            ("SHOP", "medkit", "yellow", 112, uiManager.NavToShop),
            ("RETRY", "retry", "red", 142, uiManager.RetryGame)
        });
        return m;
    }

    private static TextMeshProUGUI[] BuildStatChip(Transform parent, string label, float x, float y, float w, string value, Color valueColor)
    {
        Img(parent, $"Chip_{label}", "13_rakit_parts/stat_chip_blank.png", x - 4, y - 4, w + 8, 74);
        SvgText(parent, $"ChipLbl_{label}", x + w * 0.5f, y + 24, label, 16, ColorMuted, "middle", false);
        return SvgTextWithShadowPair(parent, $"ChipVal_{label}", x + w * 0.5f, y + 56, value, 30, valueColor, "middle");
    }

    private static void BuildModalButtons(Transform parent, float cx, float y, float h, (string lb, string ic, string var, float bw, UnityAction act)[] btns)
    {
        float gap = 40f, total = -gap;
        foreach (var b in btns) total += b.bw + gap;
        float bx = cx - total * 0.5f;

        foreach (var b in btns)
        {
            float top = y + h - 56 - b.bw - 8 - 34;
            IconBtn(parent, $"Btn_{b.lb}", bx, top, b.bw, b.var, $"06_icons_ui/png/uiicon_{b.ic}.png", b.bw * 0.5f, b.act);
            SvgText(parent, $"Lbl_{b.lb}", bx + b.bw * 0.5f, top + b.bw + 38, b.lb, 22, ColorWhite, "middle", true);
            bx += b.bw + gap;
        }
    }

    // ===================== 15..22 - Interactive Popups (build5.py -> dialog) =====================

    private static GameObject BuildConfirmBuyPopup(
        Transform parent, OutbreakUIManager uiManager,
        out Image artImg, out TextMeshProUGUI[] nameTxts, out TextMeshProUGUI subTxt, out TextMeshProUGUI[] priceTxts)
    {
        float x = 550, y = 230, w = 820, h = 520;
        GameObject m = CreateScreenRoot("15_ConfirmBuyPopup", parent);
        Img(m.transform, "DialogFrame", "16_popups/png/dialog_frame_info_blank.png", x - 30, y - 100, 880, 650);
        SvgText(m.transform, "DialogTitle", x + w * 0.5f, y + 196, "BUY ITEM?", 54, ColorWhite, "middle", true);

        artImg = Img(m.transform, "ItemArt", "13_shop_komponen/png/artitem_medkit_x1.png", x + 190 - 95, y + 302 - 73, 190, 146);
        nameTxts = SvgTextWithShadowPair(m.transform, "ItemName", x + 330, y + 285, "MEDKIT", 38, ColorWhite, "start");
        subTxt = SvgText(m.transform, "ItemSub", x + 330, y + 316, "x1  •  +25 HP", 22, ColorMuted, "start", false);
        MoneyIcon(m.transform, "PriceMoneyIcon", x + 326, y + 330, 66);
        priceTxts = SvgTextWithShadowPair(m.transform, "PriceValue", x + 410, y + 372, "60", 44, ColorGold, "start");

        BuildDialogButtons(m.transform, x, y, w, h, ("CANCEL", "dark", uiManager.CloseModal), ("BUY", "green", uiManager.ConfirmShopPurchase));
        m.SetActive(false);
        return m;
    }

    private static GameObject BuildNotEnoughCashPopup(
        Transform parent, OutbreakUIManager uiManager,
        out TextMeshProUGUI msgTxt, out Image[] segImgs, out TextMeshProUGUI yourCashTxt, out TextMeshProUGUI priceTxt)
    {
        float x = 550, y = 230, w = 820, h = 520;
        GameObject m = CreateScreenRoot("16_NotEnoughCashPopup", parent);
        Img(m.transform, "DialogFrame", "16_popups/png/dialog_frame_cash_blank.png", x - 30, y - 100, 880, 650);
        SvgText(m.transform, "DialogTitle", x + w * 0.5f, y + 196, "NOT ENOUGH CASH", 54, ColorWhite, "middle", true);

        msgTxt = SvgText(m.transform, "MsgText", x + w * 0.5f, y + 276, "You need 120 more cash for this item.", 28, ColorWhite, "middle", false);

        // 22-Segment Cash Progress Bar (x+160, y+308, w-320, 28)
        float bx = x + 160, byBar = y + 308, bwBar = w - 320, bhBar = 28, gapSeg = 4;
        int nSeg = 22;
        ColorRect(m.transform, "CashBarBg", bx - 6, byBar - 6, bwBar + 12, bhBar + 12, ColorInk);
        float segW = (bwBar - (nSeg - 1) * gapSeg) / nSeg;
        segImgs = new Image[nSeg];
        for (int i = 0; i < nSeg; i++)
        {
            segImgs[i] = ColorRect(m.transform, $"CashSeg_{i + 1}", bx + i * (segW + gapSeg), byBar, segW, bhBar, i < 10 ? ColorGold : Hex("#333337"));
        }

        yourCashTxt = SvgText(m.transform, "YourCashTxt", x + 160, y + 372, "YOUR CASH  100", 20, ColorMuted, "start", false);
        priceTxt = SvgText(m.transform, "TargetPriceTxt", x + w - 160, y + 372, "PRICE  220", 20, ColorMuted, "end", false);

        BuildDialogButtons(m.transform, x, y, w, h, ("CANCEL", "dark", uiManager.CloseModal), ("TOP UP", "green", uiManager.PopupGoToTopUp));
        m.SetActive(false);
        return m;
    }

    private static GameObject BuildPurchaseSuccessPopup(
        Transform parent, OutbreakUIManager uiManager,
        out TextMeshProUGUI[] titleTxts, out Image artImg, out TextMeshProUGUI[] itemTxts, out TextMeshProUGUI subTxt)
    {
        float x = 550, y = 230, w = 820, h = 520;
        GameObject m = CreateScreenRoot("17_PurchaseSuccessPopup", parent);
        Img(m.transform, "DialogFrame", "16_popups/png/dialog_frame_success_blank.png", x - 30, y - 100, 880, 650);
        titleTxts = SvgTextWithShadowPair(m.transform, "DialogTitle", x + w * 0.5f, y + 196, "PURCHASED!", 54, ColorWhite, "middle");

        artImg = Img(m.transform, "ItemArt", "13_shop_komponen/png/artitem_medkit_x1.png", x + 215 - 95, y + 302 - 73, 190, 146);
        itemTxts = SvgTextWithShadowPair(m.transform, "ItemTitle", x + 340, y + 292, "MEDKIT x1", 36, ColorWhite, "start");
        subTxt = SvgText(m.transform, "ItemSub", x + 340, y + 328, "was added to your items.", 24, ColorSubText, "start", false);

        float bw = 380, bh = 76;
        Btn(m.transform, "Btn_OK", x + w * 0.5f - bw * 0.5f, y + h - 112, bw, bh, "OK", "green", 32, uiManager.CloseModal);
        m.SetActive(false);
        return m;
    }

    private static GameObject BuildConfirmQuitPopup(Transform parent, OutbreakUIManager uiManager)
    {
        float x = 550, y = 230, w = 820, h = 520;
        GameObject m = CreateScreenRoot("18_ConfirmQuitPopup", parent);
        Img(m.transform, "DialogFrame", "16_popups/png/dialog_frame_warning_blank.png", x - 30, y - 100, 880, 650);
        SvgText(m.transform, "DialogTitle", x + w * 0.5f, y + 196, "BACK TO MENU?", 54, ColorWhite, "middle", true);

        SvgText(m.transform, "QuitLine1", x + w * 0.5f, y + 292, "Leave the mission?", 34, ColorWhite, "middle", false);
        SvgText(m.transform, "QuitLine2", x + w * 0.5f, y + 336, "Your progress in this mission will be lost.", 26, ColorSubText, "middle", false);

        BuildDialogButtons(m.transform, x, y, w, h, ("STAY", "dark", uiManager.OpenPauseModal), ("LEAVE", "red", uiManager.ConfirmQuitToMainMenu));
        m.SetActive(false);
        return m;
    }

    private static GameObject BuildUnlockSuccessPopup(Transform parent, OutbreakUIManager uiManager, out Image artImg, out TextMeshProUGUI[] nameTxts)
    {
        float x = 550, y = 230, w = 820, h = 520, ax = x + 205;
        GameObject m = CreateScreenRoot("20_UnlockSuccessPopup", parent);
        Img(m.transform, "DialogFrame", "16_popups/png/dialog_frame_success_blank.png", x - 30, y - 100, 880, 650);
        SvgText(m.transform, "DialogTitle", x + w * 0.5f, y + 196, "UNLOCKED!", 54, ColorWhite, "middle", true);

        Img(m.transform, "ArtGlow", "13_rakit_parts/glow_yellow.png", ax - 96, y + 302 - 96, 192, 192, false, 0.45f);
        artImg = FitSprite(m.transform, "ItemArt", LoadSprite(GunArtPaths[2]), ax, y + 302, 250, 110);
        nameTxts = SvgTextWithShadowPair(m.transform, "ItemName", x + 368, y + 292, "BUTCHER", 40, ColorWhite, "start");
        SvgText(m.transform, "ItemSub", x + 368, y + 328, "New gun added to your arsenal.", 24, ColorSubText, "start", false);

        BuildDialogButtons(m.transform, x, y, w, h, ("LATER", "dark", uiManager.CloseModal), ("EQUIP", "green", uiManager.UnlockPopupEquip));
        m.SetActive(false);
        return m;
    }

    private static GameObject BuildRevivePopup(Transform parent, OutbreakUIManager uiManager, out TextMeshProUGUI haveTxt, out TextMeshProUGUI[] countdownTxts, out Image ring)
    {
        float x = 550, y = 230, w = 820, h = 520;
        GameObject m = CreateScreenRoot("21_RevivePopup", parent);
        Img(m.transform, "DialogFrame", "16_popups/png/dialog_frame_revive_blank.png", x - 30, y - 100, 880, 650);
        SvgText(m.transform, "DialogTitle", x + w * 0.5f, y + 196, "YOU'RE DOWN!", 54, ColorWhite, "middle", true);

        Img(m.transform, "ArtGlow", "13_rakit_parts/glow_red.png", x + 160 - 92, y + 296 - 92, 184, 184);
        FitSprite(m.transform, "ItemArt", LoadSprite("13_shop_komponen/png/artitem_revive.png"), x + 160, y + 296, 190, 146);
        SvgText(m.transform, "ReviveLine1", x + 270, y + 280, "Use 1 REVIVE and keep", 30, ColorWhite, "start", false);
        SvgText(m.transform, "ReviveLine2", x + 270, y + 318, "fighting with 100% HP?", 30, ColorWhite, "start", false);
        haveTxt = SvgText(m.transform, "ReviveHave", x + 270, y + 356, "YOU HAVE  x1", 22, ColorGold, "start", false);

        // 5 second ring: the yellow arc empties clockwise from the top
        float rcx = x + w - 132, rcy = y + 300;
        Image disc = Img(m.transform, "RingDisc", "13_rakit_parts/circle_tint.png", rcx - 57, rcy - 57, 114, 114);
        disc.color = Hex("#101012");
        Image track = Img(m.transform, "RingTrack", "13_rakit_parts/ring_tint.png", rcx - 47, rcy - 47, 94, 94);
        track.color = Hex("#2A2A2E");
        ring = Img(m.transform, "RingFill", "13_rakit_parts/ring_tint.png", rcx - 47, rcy - 47, 94, 94);
        ring.color = ColorHazard;
        ring.type = Image.Type.Filled;
        ring.fillMethod = Image.FillMethod.Radial360;
        ring.fillOrigin = (int)Image.Origin360.Top;
        ring.fillClockwise = true;
        countdownTxts = SvgTextWithShadowPair(m.transform, "RingCount", rcx, rcy + 20, "5", 56, ColorWhite, "middle");

        BuildDialogButtons(m.transform, x, y, w, h, ("GIVE UP", "dark", uiManager.ReviveGiveUp), ("REVIVE", "green", uiManager.ReviveAccept));
        m.SetActive(false);
        return m;
    }

    private static GameObject BuildQuitGamePopup(Transform parent, OutbreakUIManager uiManager)
    {
        float x = 550, y = 230, w = 820, h = 520;
        GameObject m = CreateScreenRoot("22_QuitGamePopup", parent);
        Img(m.transform, "DialogFrame", "16_popups/png/dialog_frame_warning_blank.png", x - 30, y - 100, 880, 650);
        SvgText(m.transform, "DialogTitle", x + w * 0.5f, y + 196, "QUIT GAME?", 54, ColorWhite, "middle", true);

        SvgText(m.transform, "QuitLine1", x + w * 0.5f, y + 292, "Close OUTBREAK and go to desktop?", 34, ColorWhite, "middle", false);
        // There is no save system on purpose, so this deliberately differs from the kit's "Your progress is saved."
        SvgText(m.transform, "QuitLine2", x + w * 0.5f, y + 336, "Progress isn't saved in this version.", 26, ColorSubText, "middle", false);

        BuildDialogButtons(m.transform, x, y, w, h, ("STAY", "dark", uiManager.CloseModal), ("QUIT", "red", uiManager.QuitGame));
        m.SetActive(false);
        return m;
    }

    private static void BuildDialogButtons(Transform parent, float x, float y, float w, float h, (string lb, string var, UnityAction act) left, (string lb, string var, UnityAction act) right)
    {
        float bw = 320, bh = 76, gap = 40;
        float bx0 = x + w * 0.5f - (2 * bw + gap) * 0.5f;
        float by = y + h - 112;
        Btn(parent, $"Btn_{left.lb.Replace(' ', '_')}", bx0, by, bw, bh, left.lb, left.var, 32, left.act);
        Btn(parent, $"Btn_{right.lb.Replace(' ', '_')}", bx0 + bw + gap, by, bw, bh, right.lb, right.var, 32, right.act);
    }

    #endregion

    #region 19 - Mission Loading Screen (build7.py -> layer_loading_mission)

    private static GameObject BuildMissionLoadingScreen(Transform parent)
    {
        const float tx = 560f, ty = 440f; // the mission pin lands here in every bg_loading_mission map
        const float rx = 1096f, rw = 768f; // right column
        GameObject s = CreateScreenRoot("19_MissionLoadingScreen", parent);
        OutbreakMissionLoadingScreen loader = s.AddComponent<OutbreakMissionLoadingScreen>();

        string[] difficulties = { "easy", "normal", "hard", "expert", "nightmare" };
        var maps = new Sprite[5];
        var badges = new Sprite[5];
        var plates = new Sprite[5];
        var stamps = new Sprite[5];
        for (int i = 0; i < 5; i++)
        {
            int n = i + 1;
            maps[i] = LoadSprite($"02_background/bg_loading_mission{n}.jpg");
            badges[i] = LoadSprite($"18_loading_misi/png/loading_target_badge_mission{n}_{difficulties[i]}.png");
            plates[i] = LoadSprite($"18_loading_misi/png/loading_zone_plate_mission{n}.png");
            stamps[i] = LoadSprite($"18_loading_misi/png/loading_diff_stamp_{difficulties[i]}.png");
        }
        loader.SetupMissionArt(maps, badges, plates, stamps);

        // Map, darkened and tinted
        Image mapImg = ImgSprite(s.transform, "BG_Map", maps[0], 0, 0, 1920, 1080);
        ColorRect(s.transform, "DarkOverlay", 0, 0, 1920, 1080, new Color(0.02f, 0.024f, 0.039f, 0.38f));
        ColorRect(s.transform, "RedTint", 0, 0, 1920, 1080, new Color(0.165f, 0f, 0f, 0.16f));

        // Target zone: infected glows, zombie blips, reticle, mission badge, zone plate with its pointer line
        GameObject zone = CreateGroup("TargetZone", s.transform);
        Img(zone.transform, "InfectedA", "13_rakit_parts/glow_red.png", tx - 170 - 170, ty + 130 - 170, 340, 340, false, 0.55f);
        Img(zone.transform, "InfectedB", "13_rakit_parts/glow_red.png", tx + 210 - 150, ty - 80 - 150, 300, 300, false, 0.5f);
        Img(zone.transform, "InfectedC", "13_rakit_parts/glow_red.png", tx + 40 - 250, ty + 30 - 250, 500, 500, false, 0.3f);

        GameObject blipGroup = CreateGroup("ZombieBlips", zone.transform);
        Sprite blipSprite = LoadSprite("18_loading_misi/png/loading_zombie_blip.png");
        var blips = new RectTransform[14];
        for (int i = 0; i < blips.Length; i++)
        {
            // Spread evenly for the editor view; the runtime scatters them on every deploy
            float angle = i * Mathf.PI * 2f / blips.Length;
            float dist = 120f + (i % 3) * 100f;
            blips[i] = ImgSprite(blipGroup.transform, $"Blip_{i + 1:00}", blipSprite, tx + Mathf.Cos(angle) * dist * 1.15f - 24, ty + Mathf.Sin(angle) * dist * 0.85f - 24, 48, 48).rectTransform;
        }

        Img(zone.transform, "TargetGlow", "13_rakit_parts/glow_yellow.png", tx - 150, ty - 150, 300, 300, false, 0.25f);
        Image reticle = Img(zone.transform, "Reticle", "18_loading_misi/png/loading_target_reticle.png", tx - 280, ty - 280, 560, 560);
        Image badgeImg = ImgSprite(zone.transform, "TargetBadge", badges[0], tx - 130, ty - 124, 260, 256);

        BuildLine(zone.transform, "PlatePointerA", 726.9f, 273.1f, 742f, 174f);
        BuildLine(zone.transform, "PlatePointerB", 742f, 174f, 768f, 174f);
        Image plateImg = ImgSprite(zone.transform, "ZonePlate", plates[0], 762, 116, 290, 124);
        loader.SetupTargetZone(mapImg, badgeImg, plateImg, reticle.rectTransform, blips);

        // Fades that keep the right column and the bottom row readable
        Img(s.transform, "RightFade", "13_rakit_parts/loading_fade_right.png", 900, 0, 1020, 1080);
        Img(s.transform, "BottomFade", "13_rakit_parts/grad_bottom.png", 0, 700, 1920, 380);
        Img(s.transform, "BG_Vignette", "02_background/bg_4_vignette.png", 0, 0, 1920, 1080);

        // Camera framing + hazard bands (same as the loading screen)
        Img(s.transform, "Viewfinder", "18_loading_misi/png/loading_viewfinder_1000x760.png", 30, 48, 1020, 748);
        Img(s.transform, "LiveTag", "18_loading_misi/png/loading_live_tag.png", 60, 80, 276, 46);
        Img(s.transform, "HazardTop", "13_rakit_parts/hazard_band_top.png", 0, 0, 1920, 32);
        Img(s.transform, "HazardBottom", "13_rakit_parts/hazard_band_bottom.png", 0, 1048, 1920, 32);

        // Right column: title ribbon, difficulty stamp, 3 intel rows, loadout
        GameObject info = CreateGroup("MissionInfo", s.transform);
        ImgSprite(info.transform, "LockedDot", blipSprite, rx + 10 - 24, 92 - 24, 48, 48);
        TextMeshProUGUI lockedTxt = SvgText(info.transform, "TargetLockedText", rx + 32, 101, "TARGET LOCKED  •  ZONE 01", 24, ColorHazard, "start", false);
        lockedTxt.characterSpacing = 12f;

        Img(info.transform, "TitleRibbon", "18_loading_misi/png/loading_title_ribbon_blank.png", 1062, 112, 820, 140);
        TextMeshProUGUI[] missionLabelTxts = SvgTextWithShadowPair(info.transform, "MissionLabel", 1132, 208, "MISSION", 70, ColorWhite, "start");
        TextMeshProUGUI[] missionNumberTxts = SvgTextWithShadowPair(info.transform, "MissionNumber", 1462, 226, "1", 132, ColorGold, "start");
        Sprite firstStamp = stamps[0];
        Image stampImg = ImgSprite(info.transform, "DiffStamp", firstStamp, 1754 - firstStamp.rect.width * 0.5f, 127 - firstStamp.rect.height * 0.5f, firstStamp.rect.width, firstStamp.rect.height);

        TextMeshProUGUI readyTxt = SvgText(info.transform, "GetReadyText", rx, 278, "GET READY, SURVIVOR", 26, Hex("#E8E2D6"), "start", false);
        readyTxt.characterSpacing = 15f;
        ColorRect(info.transform, "GetReadyLine", 1490, 268, rx + rw - 1490, 3, new Color(1f, 1f, 1f, 0.18f));

        TextMeshProUGUI[] objTxts = BuildIntelRow(info.transform, 300, "OBJECTIVE", "KILL 20 ZOMBIE", ColorWhite,
            p => Img(p, "RowIcon_Skull", "10_game_art_png/w_skull.png", rx + 45 - 20, 300 + 32 - 20, 40, 40));
        TextMeshProUGUI[] timeTxts = BuildIntelRow(info.transform, 376, "TIME LIMIT", "90 SEC", ColorWhite,
            p => Img(p, "RowIcon_Clock", "06_icons_ui/png/uiicon_clock.png", rx + 45 - 22, 376 + 32 - 22, 44, 44));
        TextMeshProUGUI[] rewardTxts = BuildIntelRow(info.transform, 452, "REWARD", "+100", ColorGold,
            p => MoneyIcon(p, "RowIcon_Money", rx + 45 - 26, 452 + 32 - 18, 52));

        TextMeshProUGUI loadoutTxt = SvgText(info.transform, "LoadoutLabel", rx, 560, "LOADOUT", 22, ColorMuted, "start", false);
        loadoutTxt.characterSpacing = 13f;
        ColorRect(info.transform, "LoadoutLine", 1244, 551, rx + rw - 1244, 3, new Color(1f, 1f, 1f, 0.18f));

        float tileW = (rw - 18f) * 0.5f;
        BuildLoadoutTile(info.transform, "HeroTile", rx, 576, tileW, "HERO", 70, "ALEKK", "10_game_art_png/hero_run.png", tileW - 100, 122, true, out _, out _, out OutbreakButton heroTag);
        BuildLoadoutTile(info.transform, "GunTile", rx + tileW + 18, 576, tileW, "GUN", 62, "LUCKY", GunArtPaths[0], tileW - 70, 100, false, out Image gunImg, out TextMeshProUGUI[] gunNameTxts, out _);
        loader.SetupInfo(lockedTxt, missionLabelTxts, missionNumberTxts, stampImg, objTxts, timeTxts, rewardTxts, gunImg, gunNameTxts, heroTag);

        // Bottom row: DEPLOYING... [bar] 42%, with the runner above the bar so it never covers the text
        const float barX = 340f, barY = 900f, barH = 64f;
        Img(s.transform, "DeployBarEmpty", "18_loading_misi/png/loading_deploy_bar_empty.png", barX - 6, barY - 6, 1364, 88);
        Image barFill = MakeFilled(Img(s.transform, "DeployBarFull", "18_loading_misi/png/loading_deploy_bar_full.png", barX - 6, barY - 6, 1364, 88));
        barFill.fillAmount = 0f;
        Image runnerShadow = Img(s.transform, "RunnerShadow", "13_rakit_parts/ellipse_black.png", 360 - 16 - 54, barY - 5 - 7, 108, 14, false, 0.5f);
        Image runner = ImgAutoH(s.transform, "RunnerHero", "10_game_art_png/hero_run.png", 360 - 104, barY - 104, 160, false);
        TextMeshProUGUI[] deployTxts = SvgTextWithShadowPair(s.transform, "DeployingText", 64, barY + barH * 0.5f + 12, "DEPLOYING", 34, ColorWhite, "start");
        // Midline-aligned, so the dots sit lower than the label's baseline value to land on its baseline
        TextMeshProUGUI[] dotsTxts = SvgTextWithShadowPair(s.transform, "DeployingDots", 270, barY + barH * 0.5f + 21, "...", 34, ColorHazard, "start");
        TextMeshProUGUI[] percentTxts = SvgTextWithShadowPair(s.transform, "DeployPercent", 1856, barY + barH * 0.5f + 20, "0%", 56, ColorGold, "end");
        loader.SetupBar(barFill, runner.rectTransform, runnerShadow.rectTransform, deployTxts, dotsTxts, percentTxts);

        // One-line tip + version
        Img(s.transform, "TipStrip", "18_loading_misi/png/loading_tip_strip_blank.png", 60, 978, 776, 70);
        Sprite keyQ = LoadSprite("04_buttons/png/keycap_Q_small.png");
        Image tipKey = ImgSprite(s.transform, "TipKeycap", keyQ, 167, 989, 46, 46);
        TextMeshProUGUI tipTxt = SvgText(s.transform, "TipText", 226, 1018, "Out of ammo? Press Q to open an AMMO BOX.", 25, ColorWhite, "start", false);
        loader.SetupTip(tipKey, tipTxt, keyQ, LoadSprite("04_buttons/png/keycap_E_small.png"));
        SvgText(s.transform, "VersionText", 1856, 1022, "OUTBREAK  v0.1", 22, ColorFooterVer, "end", false);

        return s;
    }

    // Ink-outlined white line between two canvas points
    private static void BuildLine(Transform parent, string name, float x1, float y1, float x2, float y2)
    {
        Rotated(ColorRect(parent, $"{name}_Ink", 0, 0, 1, 1, ColorInk), x1, y1, x2, y2, 9f);
        Rotated(ColorRect(parent, name, 0, 0, 1, 1, ColorWhite), x1, y1, x2, y2, 3.5f);
    }

    private static void Rotated(Image img, float x1, float y1, float x2, float y2, float width)
    {
        float dx = x2 - x1, dy = y2 - y1, length = Mathf.Sqrt(dx * dx + dy * dy);
        Place(img.rectTransform, (x1 + x2) * 0.5f - length * 0.5f, (y1 + y2) * 0.5f - width * 0.5f, length, width);
        img.rectTransform.localEulerAngles = new Vector3(0f, 0f, -Mathf.Atan2(dy, dx) * Mathf.Rad2Deg);
    }

    private static TextMeshProUGUI[] BuildIntelRow(Transform parent, float y, string label, string value, Color valueColor, System.Action<Transform> drawIcon)
    {
        const float rx = 1096f, rw = 768f, h = 64f, slant = 16f;
        Img(parent, $"IntelRow_{label}", "18_loading_misi/png/loading_intel_row_blank.png", rx - 6, y - 6, 790, 86);
        drawIcon?.Invoke(parent);
        SvgText(parent, $"IntelLbl_{label}", rx + 98, y + h * 0.5f + 7, label, 18, ColorMuted, "start", false);
        TextMeshProUGUI[] vals = SvgTextWithShadowPair(parent, $"IntelVal_{label}", rx + rw - slant - 22, y + h * 0.5f + 13, value, 36, valueColor, "end");
        // Long objectives shrink instead of running over the label
        const float maxW = 480f, boxH = 58f;
        float cy = y + h * 0.5f + 13f - 36f * 0.36f;
        for (int i = 0; i < vals.Length; i++)
        {
            float ox = i == 0 ? 3f : 0f, oy = i == 0 ? 4f : 0f;
            Place(vals[i].rectTransform, rx + rw - slant - 22 + ox - maxW, cy + oy - boxH * 0.5f, maxW, boxH);
            vals[i].enableAutoSizing = true;
            vals[i].fontSizeMin = 18f;
            vals[i].fontSizeMax = 36f;
        }
        return vals;
    }

    private static void BuildLoadoutTile(Transform parent, string name, float x, float y, float w, string tag, float tagW, string itemName, string artPath, float artW, float artH, bool isHero, out Image art, out TextMeshProUGUI[] nameTxts, out OutbreakButton tagBtn)
    {
        const float h = 192f;
        float cx = x + w * 0.5f, artCy = y + 94f;
        Img(parent, name, "18_loading_misi/png/loading_tile_blank.png", x - 6, y - 6, 396, 214);
        if (isHero) Img(parent, $"{name}Shadow", "13_rakit_parts/ellipse_black.png", cx - 72, artCy + 53, 144, 14, false, 0.5f);
        art = FitSprite(parent, $"{name}Art", LoadSprite(artPath), cx, artCy, artW, artH, false);
        tagBtn = Btn(parent, $"{name}Tag", x + 12, y + 12, tagW, 30, tag, "yellow", 17).GetComponent<OutbreakButton>();
        nameTxts = SvgTextWithShadowPair(parent, $"{name}Name", cx, y + h - 50 + 36, itemName, 30, ColorWhite, "middle");
    }

    #endregion

    #region 23 - Tutorial Overlay (build6.py -> layer_tutorial) & Toast

    private static OutbreakTutorialOverlay BuildTutorialOverlay(Transform parent)
    {
        GameObject s = CreateScreenRoot("23_TutorialOverlay", parent);
        OutbreakTutorialOverlay overlay = s.AddComponent<OutbreakTutorialOverlay>();

        Color shade = new Color(0f, 0f, 0f, 0.74f);
        var shades = new RectTransform[4];
        var frames = new RectTransform[4];
        string[] sides = { "Top", "Bottom", "Left", "Right" };
        for (int i = 0; i < 4; i++)
        {
            Image shadeImg = ColorRect(s.transform, $"Shade_{sides[i]}", 0, 0, 10, 10, shade);
            shadeImg.raycastTarget = true; // the HUD stays unclickable until the tutorial is over
            shades[i] = shadeImg.rectTransform;
        }
        for (int i = 0; i < 4; i++)
        {
            frames[i] = ColorRect(s.transform, $"HoleFrame_{sides[i]}", 0, 0, 10, 10, ColorHazard).rectTransform;
        }

        Image arrow = Img(s.transform, "Arrow", "08_hud_gameplay/png/tutorial_arrow_down.png", 980 - 40, 920 - 4, 84, 60);

        // Callout: children are placed relative to its own top-left corner
        const float w = 800f, h = 300f;
        GameObject callout = new GameObject("Callout", typeof(RectTransform));
        callout.transform.SetParent(s.transform, false);
        Place(callout.GetComponent<RectTransform>(), 760, 600, w, h);
        Panel(callout.transform, "CalloutPanel", 0, 0, w, h, false);
        Head(callout.transform, "CalloutHead", 0, 0, w, 62, "TUTORIAL", 34, true);
        OutbreakButton stepTag = Btn(callout.transform, "StepTag", w - 22 - 90, 10, 90, 42, "1 / 3", "yellow", 24).GetComponent<OutbreakButton>();
        TextMeshProUGUI line1 = SvgText(callout.transform, "Line1", 36, 116, "Use W A S D to move around.", 28, ColorDarkText, "start", false);
        TextMeshProUGUI line2 = SvgText(callout.transform, "Line2", 36, 154, "Click the left mouse button to shoot.", 28, ColorDarkText, "start", false);

        Btn(callout.transform, "Btn_SKIP", 30, h - 84, 190, 60, "SKIP", "dark", 28, overlay.Finish);
        OutbreakButton nextBtn = Btn(callout.transform, "Btn_NEXT", w - 30 - 230, h - 84, 230, 60, "NEXT", "green", 30, overlay.NextStep).GetComponent<OutbreakButton>();

        var dots = new GameObject[3];
        for (int i = 0; i < dots.Length; i++)
        {
            float dotX = w * 0.5f + (i - 1) * 30f, dotY = h - 54f;
            Image off = Img(callout.transform, $"DotOff_{i + 1}", "13_rakit_parts/circle_tint.png", dotX - 11, dotY - 11, 22, 22);
            off.color = Hex("#5A5A60");
            Image on = Img(callout.transform, $"DotOn_{i + 1}", "13_rakit_parts/circle_tint.png", dotX - 13, dotY - 13, 26, 26);
            on.color = ColorHazard;
            dots[i] = on.gameObject;
        }

        overlay.Setup(shades, frames, callout.GetComponent<RectTransform>(), arrow.rectTransform, line1, line2, stepTag, nextBtn, dots);
        overlay.Begin();
        return overlay;
    }

    private static void BuildToast(Transform parent, OutbreakUIManager uiManager)
    {
        const float w = 520f, h = 78f;
        GameObject toast = new GameObject("24_Toast", typeof(RectTransform));
        toast.transform.SetParent(parent, false);
        RectTransform rt = toast.GetComponent<RectTransform>();
        Place(rt, 960f - w * 0.5f, 240f, w, h);

        Img(toast.transform, "ToastBg", "13_rakit_parts/toast_bg.png", -4, -4, w + 8, h + 8);
        Image circle = Img(toast.transform, "ToastCircle", "13_rakit_parts/circle_tint.png", 44 - 29, h * 0.5f - 29, 58, 58);
        GameObject check = Img(toast.transform, "ToastCheck", "06_icons_ui/png/check_badge.png", 44 - 30, h * 0.5f - 30, 60, 60).gameObject;
        check.SetActive(false);
        TextMeshProUGUI glyph = SvgText(toast.transform, "ToastGlyph", 44, h * 0.5f + 12, "!", 34, ColorWhite, "middle", false);
        TextMeshProUGUI[] titleTxts = SvgTextWithShadowPair(toast.transform, "ToastTitle", 86, 34, "OUT OF AMMO!", 24, ColorWhite, "start");
        TextMeshProUGUI lineTxt = SvgText(toast.transform, "ToastLine", 86, 62, "Press Q to open an AMMO BOX.", 20, ColorSubText, "start", false);

        uiManager.AssignToast(rt, circle, glyph, titleTxts, lineTxt, check);
        toast.SetActive(false);
    }

    #endregion

    #region Shared Modular Components (Background, Header, Tabs, Footer)

    private static void BuildMenuBackground(Transform parent)
    {
        GameObject bg = CreateGroup("Background_4Layer", parent);
        Img(bg.transform, "BG_1_DarkPhoto", "02_background/bg_1_foto_gelap.jpg", 0, 0, 1920, 1080);
        Img(bg.transform, "BG_2_Halftone", "02_background/bg_2_bintik_halftone.png", 0, 0, 1920, 1080);
        Img(bg.transform, "BG_3_BloodSplatter", "02_background/bg_3_cipratan_darah.png", 0, 0, 1920, 1080);
        Img(bg.transform, "BG_4_Vignette", "02_background/bg_4_vignette.png", 0, 0, 1920, 1080);
    }

    private static void BuildHeader(Transform parent, OutbreakUIManager uiManager, List<TextMeshProUGUI> moneyDisplays)
    {
        GameObject hdr = CreateGroup("Header_Modular", parent);
        Img(hdr.transform, "HeaderBg", "13_rakit_parts/header_bg.png", 0, 0, 1920, 122);

        // Help (?) Button - Blank yellow + separate '?' TMP
        Btn(hdr.transform, "Btn_Help", 40, 20, 76, 72, "?", "yellow", 52, uiManager.NavToHowToPlay);

        // Logo (clickable to return to Main Menu)
        Image logoImg = ImgAutoH(hdr.transform, "LogoHead", "10_game_art_png/logo_head.png", 146, 20, 384, false);
        logoImg.raycastTarget = true;
        Button logoBtn = logoImg.gameObject.AddComponent<Button>();
        logoBtn.transition = Selectable.Transition.None;
        UnityEventTools.AddPersistentListener(logoBtn.onClick, new UnityAction(uiManager.NavToMainMenu));

        // Money Counter Pill + Icon + Dynamic TMP
        Img(hdr.transform, "MoneyPill", "13_rakit_parts/money_pill.png", 1330 - 4, 28 - 4, 368, 78);
        MoneyIcon(hdr.transform, "MoneyIcon", 1300, 8, 140);
        TextMeshProUGUI[] cashTxts = SvgTextWithShadowPair(hdr.transform, "CashAmount", 1664, 80, "100", 46, ColorGold, "end");
        moneyDisplays.AddRange(cashTxts);

        // Plus (+) Button - Blank green + white plus icon
        Btn(hdr.transform, "Btn_PlusTopUp", 1710, 22, 74, 72, null, "green", 36, uiManager.NavToTopUp);
        Img(hdr.transform, "PlusIcon", "13_rakit_parts/plus_white.png", 1735, 46, 24, 24);

        // Gear Settings Button
        Image gearImg = Img(hdr.transform, "Btn_GearSettings", "04_buttons/png/btn_gear_dark.png", 1804 - 4, 22 - 4, 84, 88);
        gearImg.raycastTarget = true;
        Button gearBtn = gearImg.gameObject.AddComponent<Button>();
        gearImg.gameObject.AddComponent<OutbreakButton>();
        UnityEventTools.AddPersistentListener(gearBtn.onClick, new UnityAction(uiManager.NavToSettings));
    }

    private static void BuildTabs(Transform parent, string[] labels, int activeIdx, UnityAction[] actions)
    {
        GameObject tabs = CreateGroup("Tabs_Modular", parent);
        bool single = labels.Length == 1;

        // 1. Separate dark dotted navbar background (without hazard line baked in)
        Img(tabs.transform, "TabsBg", "13_rakit_parts/tabs_bg_only.png", 0, 120, 1920, 88);

        // 2. Raised Tab Buttons (sitting cleanly at y=122..208 above the hazard rail)
        float x = 24f;
        for (int i = 0; i < labels.Length; i++)
        {
            float tw = single ? 470f : 300f;
            bool on = (i == activeIdx);
            string spPath = single
                ? "13_rakit_parts/tab_on_470.png"
                : (on ? "04_buttons/png/tab_active_blank.png" : "04_buttons/png/tab_inactive_blank.png");

            Image tabImg = Img(tabs.transform, $"Tab_{labels[i]}", spPath, x - 6, 122, single ? 490 : 320, 84);
            SvgText(tabs.transform, $"TabLbl_{labels[i]}", x + tw * 0.5f, 174, labels[i], 40, on ? ColorWhite : ColorMuted, "middle", on);

            if (actions != null && i < actions.Length && actions[i] != null)
            {
                tabImg.raycastTarget = true;
                Button b = tabImg.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                UnityEventTools.AddPersistentListener(b.onClick, actions[i]);
            }

            x += tw + 10f;
        }

        // 3. Separate full-width yellow-black Hazard Line rendered in front at y=206..224 so no tab covers it
        Img(tabs.transform, "TabsHazardLine", "13_rakit_parts/hazard_line_full.png", 0, 206, 1920, 18);
    }

    private static void BuildFooter(Transform parent, OutbreakUIManager uiManager, bool showBack)
    {
        GameObject ftr = CreateGroup("Footer_Modular", parent);
        Img(ftr.transform, "FooterBg", "13_rakit_parts/footer_bg.png", 0, 960, 1920, 120);
        if (showBack)
        {
            // Arrow + label as one group, with room for the longer Indonesian "KEMBALI"
            Btn(ftr.transform, "Btn_BACK", 50, 988, 230, 66, "BACK", "red", 34, uiManager.NavToMainMenu, 20f);
            Img(ftr.transform, "BackArrow", "13_rakit_parts/arrow_back.png", 86, 1004, 24, 34);
        }
        SvgText(ftr.transform, "VersionText", 1860, 1030, "OUTBREAK  v0.1", 22, ColorFooterVer, "end", false);
    }

    #endregion

    #region Core Primitives (1:1 Port of build2.py / build3.py SVG Primitives)

    private static GameObject CreateScreenRoot(string name, Transform parent)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
        return obj;
    }

    private static GameObject CreateGroup(string name, Transform parent)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        Place(obj.GetComponent<RectTransform>(), 0, 0, 1920, 1080);
        return obj;
    }

    /// <summary>
    /// Places a RectTransform using top-left SVG coordinates (x, y, w, h) on a 1920x1080 canvas,
    /// while keeping pivot at (0.5, 0.5) so scale/rotation/flip happen around the element's center.
    /// </summary>
    private static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x + w * 0.5f, -(y + h * 0.5f));
    }

    private static Image ColorRect(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        Place(obj.GetComponent<RectTransform>(), x, y, w, h);
        Image img = obj.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private static Image Img(Transform parent, string name, string relPath, float x, float y, float w, float h, bool flip = false, float opacity = 1f)
    {
        return ImgSprite(parent, name, LoadSprite(relPath), x, y, w, h, flip, opacity);
    }

    /// <summary>
    /// Renders the new isometric vector Cash stack (artitem_cash_single.png) inside the (x, y, w, 0.6875*w) box,
    /// matching IA.money(x, y, w) in items_art.py.
    /// </summary>
    private static Image MoneyIcon(Transform parent, string name, float x, float y, float w)
    {
        float bh = w * 0.6875f;
        float side = w * 0.91f;
        float cx = x + w * 0.5f;
        float cy = y + bh * 0.5f;
        return Img(parent, name, "13_shop_komponen/png/artitem_cash_single.png", cx - side * 0.5f, cy - side * 0.5f, side, side);
    }

    private static Image ImgAutoH(Transform parent, string name, string relPath, float x, float y, float w, bool flip = false, float opacity = 1f)
    {
        Sprite sp = LoadSprite(relPath);
        float h = (sp != null && sp.rect.width > 0) ? (w * sp.rect.height / sp.rect.width) : w;
        return ImgSprite(parent, name, sp, x, y, w, h, flip, opacity);
    }

    // Sprite scaled to fit a maxW x maxH box centred on (cx, cy), never distorted
    private static Image FitSprite(Transform parent, string name, Sprite sp, float cx, float cy, float maxW, float maxH, bool flip = false, float opacity = 1f)
    {
        float k = sp != null ? Mathf.Min(maxW / sp.rect.width, maxH / sp.rect.height) : 1f;
        float w = sp != null ? sp.rect.width * k : maxW;
        float h = sp != null ? sp.rect.height * k : maxH;
        return ImgSprite(parent, name, sp, cx - w * 0.5f, cy - h * 0.5f, w, h, flip, opacity);
    }

    // Long translations shrink instead of running out of their box; the text keeps its left edge
    private static void FitLeftAlignedText(TextMeshProUGUI tmp, float maxWidth, float minSize)
    {
        RectTransform rt = tmp.rectTransform;
        float left = rt.anchoredPosition.x - rt.sizeDelta.x * 0.5f;
        rt.sizeDelta = new Vector2(maxWidth, rt.sizeDelta.y);
        rt.anchoredPosition = new Vector2(left + maxWidth * 0.5f, rt.anchoredPosition.y);
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = minSize;
        tmp.fontSizeMax = tmp.fontSize;
    }

    private static Image MakeFilled(Image img)
    {
        img.type = Image.Type.Filled;
        img.fillMethod = Image.FillMethod.Horizontal;
        img.fillOrigin = (int)Image.OriginHorizontal.Left;
        return img;
    }

    private static Image ImgScaled(Transform parent, string name, string relPath, float x, float y, float scale, bool flip = false, float opacity = 1f)
    {
        Sprite sp = LoadSprite(relPath);
        float w = sp != null ? sp.rect.width * scale : 100f;
        float h = sp != null ? sp.rect.height * scale : 100f;
        return ImgSprite(parent, name, sp, x, y, w, h, flip, opacity);
    }

    private static Image ImgSprite(Transform parent, string name, Sprite sp, float x, float y, float w, float h, bool flip = false, float opacity = 1f)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        Place(rt, x, y, w, h);
        if (flip) rt.localScale = new Vector3(-1f, 1f, 1f);

        Image img = obj.GetComponent<Image>();
        img.sprite = sp;
        img.type = Image.Type.Simple;
        img.color = new Color(1f, 1f, 1f, opacity);
        img.raycastTarget = false;
        return img;
    }

    /// <summary>
    /// Modular 9-sliced blank panel (dark or bone).
    /// Matches build_kit.py where panel(6, 6, w, h) has total PNG size (w + 24, h + 24).
    /// </summary>
    private static Image Panel(Transform parent, string name, float x, float y, float w, float h, bool dark)
    {
        string path = dark ? "05_panels_cards/png/panel_dark_450x642_blank.png" : "05_panels_cards/png/panel_bone_880x640_blank.png";
        Image img = Img(parent, name, path, x - 6f, y - 6f, w + 24f, h + 24f);
        img.type = Image.Type.Sliced;
        return img;
    }

    /// <summary>
    /// Modular text-free red panel header + separate TMP title text.
    /// </summary>
    private static void Head(Transform parent, string name, float x, float y, float w, float h, string title, int fontSize, bool plain = false)
    {
        Img(parent, name, HeadPartPath(w, h, plain), x - 4f, y - 4f, w + 8f, h + 8f);
        SvgText(parent, $"{name}_Title", x + 30f, y + h * 0.5f + fontSize * 0.36f, title, fontSize, ColorWhite, "start", true);
    }

    private static TextMeshProUGUI[] HeadWithPair(Transform parent, string name, float x, float y, float w, float h, string title, int fontSize, bool plain = false)
    {
        Img(parent, name, HeadPartPath(w, h, plain), x - 4f, y - 4f, w + 8f, h + 8f);
        return SvgTextWithShadowPair(parent, $"{name}_Title", x + 30f, y + h * 0.5f + fontSize * 0.36f, title, fontSize, ColorWhite, "start");
    }

    // plain = no diagonal stripes, for headers with a tag or badge on their right side
    private static string HeadPartPath(float w, float h, bool plain)
    {
        return $"13_rakit_parts/head_{(int)w}x{(int)h}{(plain ? "_plain" : "")}.png";
    }

    /// <summary>
    /// Modular 9-sliced blank button + separate TMP label (with optional drop shadow).
    /// Matches build_kit.py where btn(4, 4, w, h) has total PNG size (w + 8, h + 16).
    /// </summary>
    private static GameObject Btn(Transform parent, string name, float x, float y, float w, float h, string label, string variant, int fontSize, UnityAction onClick = null, float labelOffsetX = 0f)
    {
        string sizeKey = (w >= 340f && h >= 76f) ? "L" : ((w >= 220f && h >= 60f) ? "M" : "S");
        string normalPath = $"15_button_states/png/btn_{variant}_{sizeKey}_normal_blank.png";
        Sprite normalSp = LoadSprite(normalPath) ?? LoadSprite($"04_buttons/png/btn_{variant}_{sizeKey}_blank.png");
        Sprite hoverSp = LoadSprite($"15_button_states/png/btn_{variant}_{sizeKey}_hover_blank.png");
        Sprite pressedSp = LoadSprite($"15_button_states/png/btn_{variant}_{sizeKey}_pressed_blank.png");
        Sprite disabledSp = LoadSprite($"15_button_states/png/btn_{variant}_{sizeKey}_disabled_blank.png");

        GameObject btnObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(OutbreakButton));
        btnObj.transform.SetParent(parent, false);
        Place(btnObj.GetComponent<RectTransform>(), x - 4f, y - 4f, w + 8f, h + 16f);

        Image img = btnObj.GetComponent<Image>();
        img.sprite = normalSp;
        img.type = Image.Type.Sliced;
        if (h < 52f || w < 64f) img.pixelsPerUnitMultiplier = 1.6f;
        img.raycastTarget = true;

        Button b = btnObj.GetComponent<Button>();
        b.targetGraphic = img;
        if (hoverSp != null || pressedSp != null || disabledSp != null)
        {
            b.transition = Selectable.Transition.SpriteSwap;
            b.spriteState = new SpriteState
            {
                highlightedSprite = hoverSp,
                selectedSprite = hoverSp,
                pressedSprite = pressedSp,
                disabledSprite = disabledSp
            };
        }
        if (onClick != null)
        {
            UnityEventTools.AddPersistentListener(b.onClick, onClick);
        }

        if (!string.IsNullOrEmpty(label))
        {
            bool darkText = (variant == "yellow" || variant == "bone");
            Color textCol = darkText ? ColorInk : ColorWhite;
            bool shadow = !darkText;

            if (shadow)
            {
                CreateButtonLabelChild(btnObj.transform, "Shadow", label, fontSize, new Color(0f, 0f, 0f, 0.65f), new Vector2(labelOffsetX + 3f, 0f));
            }
            else
            {
                CreateButtonLabelChild(btnObj.transform, "Shadow", label, fontSize, new Color(0f, 0f, 0f, 0.22f), new Vector2(labelOffsetX + 2.5f, 1.5f));
                CreateButtonLabelChild(btnObj.transform, "BoldPass", label, fontSize, textCol, new Vector2(labelOffsetX + 1.1f, 4f));
            }
            CreateButtonLabelChild(btnObj.transform, "Text", label, fontSize, textCol, new Vector2(labelOffsetX, 4f));
        }

        return btnObj;
    }

    private static GameObject BtnCustomSprite(Transform parent, string name, string spriteRelPath, float x, float y, float w, float h, string label, Color textCol, bool shadow, int fontSize, UnityAction onClick = null)
    {
        GameObject btnObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(OutbreakButton));
        btnObj.transform.SetParent(parent, false);
        Place(btnObj.GetComponent<RectTransform>(), x - 4f, y - 4f, w + 8f, h + 14f);

        Image img = btnObj.GetComponent<Image>();
        img.sprite = LoadSprite(spriteRelPath);
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = 1.2f;
        img.raycastTarget = true;

        Button b = btnObj.GetComponent<Button>();
        b.targetGraphic = img;
        if (onClick != null)
        {
            UnityEventTools.AddPersistentListener(b.onClick, onClick);
        }

        if (!string.IsNullOrEmpty(label))
        {
            if (shadow)
            {
                CreateButtonLabelChild(btnObj.transform, "Shadow", label, fontSize, new Color(0f, 0f, 0f, 0.65f), new Vector2(3f, 0f));
            }
            else
            {
                CreateButtonLabelChild(btnObj.transform, "Shadow", label, fontSize, new Color(0f, 0f, 0f, 0.22f), new Vector2(2f, 1f));
                CreateButtonLabelChild(btnObj.transform, "BoldPass", label, fontSize, textCol, new Vector2(1.0f, 3f));
            }
            CreateButtonLabelChild(btnObj.transform, "Text", label, fontSize, textCol, new Vector2(0f, 3f));
        }

        return btnObj;
    }

    private static TextMeshProUGUI CreateButtonLabelChild(Transform btnTransform, string name, string text, int fontSize, Color color, Vector2 offset)
    {
        GameObject txtObj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        txtObj.transform.SetParent(btnTransform, false);
        RectTransform rt = txtObj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = offset;

        TextMeshProUGUI tmp = txtObj.GetComponent<TextMeshProUGUI>();
        if (_defaultFont != null) tmp.font = _defaultFont;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = color;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.raycastTarget = false;
        return tmp;
    }

    /// <summary>
    /// Square blank icon button (btnicon_{var}_blank_112) + separate icon sprite child.
    /// </summary>
    private static GameObject IconBtn(Transform parent, string name, float x, float y, float s, string variant, string iconPath, float iconSize, UnityAction onClick)
    {
        GameObject btnObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(OutbreakButton));
        btnObj.transform.SetParent(parent, false);
        Place(btnObj.GetComponent<RectTransform>(), x - 4f, y - 4f, s + 8f, s + 17f);

        Sprite normalSp = LoadSprite($"15_button_states/png/btnicon_{variant}_112_normal_blank.png") ?? LoadSprite($"04_buttons/png/btnicon_{variant}_blank_112.png");
        Sprite hoverSp = LoadSprite($"15_button_states/png/btnicon_{variant}_112_hover_blank.png");
        Sprite pressedSp = LoadSprite($"15_button_states/png/btnicon_{variant}_112_pressed_blank.png");
        Sprite disabledSp = LoadSprite($"15_button_states/png/btnicon_{variant}_112_disabled_blank.png");

        Image img = btnObj.GetComponent<Image>();
        img.sprite = normalSp;
        img.type = Image.Type.Simple;
        img.raycastTarget = true;

        Button b = btnObj.GetComponent<Button>();
        b.targetGraphic = img;
        if (hoverSp != null || pressedSp != null || disabledSp != null)
        {
            b.transition = Selectable.Transition.SpriteSwap;
            b.spriteState = new SpriteState
            {
                highlightedSprite = hoverSp,
                selectedSprite = hoverSp,
                pressedSprite = pressedSp,
                disabledSprite = disabledSp
            };
        }
        if (onClick != null)
        {
            UnityEventTools.AddPersistentListener(b.onClick, onClick);
        }

        Img(btnObj.transform, "Icon", iconPath, (s + 8f - iconSize) * 0.5f, (s + 8f - iconSize) * 0.5f, iconSize, iconSize).preserveAspect = true;
        return btnObj;
    }

    /// <summary>
    /// Places a TextMeshProUGUI matching build2.py's text(x, y, s, sz, wt, fill, anchor, shadow).
    /// Converts SVG baseline y to vertical center (cy = y - sz * 0.36f).
    /// </summary>
    private static TextMeshProUGUI SvgText(Transform parent, string name, float x, float yBaseline, string content, int fontSize, Color color, string anchor = "start", bool shadow = false)
    {
        if (shadow)
        {
            CreateSvgTextInternal(parent, $"{name}_Shadow", x + 3f, yBaseline + 4f, content, fontSize, new Color(0f, 0f, 0f, 0.65f), anchor);
        }
        return CreateSvgTextInternal(parent, name, x, yBaseline, content, fontSize, color, anchor);
    }

    private static TextMeshProUGUI[] SvgTextWithShadowPair(Transform parent, string name, float x, float yBaseline, string content, int fontSize, Color color, string anchor = "start")
    {
        var sh = CreateSvgTextInternal(parent, $"{name}_Shadow", x + 3f, yBaseline + 4f, content, fontSize, new Color(0f, 0f, 0f, 0.65f), anchor);
        var fg = CreateSvgTextInternal(parent, name, x, yBaseline, content, fontSize, color, anchor);
        return new[] { sh, fg };
    }

    #region Quick Edit-Mode Screen Preview Menu

    [MenuItem("Outbreak UI/Preview Screen/00 - Splash RRBY")] public static void Prev00() => PreviewInEditor(ScreenType.Splash, ModalType.None);
    [MenuItem("Outbreak UI/Preview Screen/01 - Loading Screen")] public static void Prev01() => PreviewInEditor(ScreenType.Loading, ModalType.None);
    [MenuItem("Outbreak UI/Preview Screen/02 - Main Menu")] public static void Prev02() => PreviewInEditor(ScreenType.MainMenu, ModalType.None);
    [MenuItem("Outbreak UI/Preview Screen/03 - Heroes")] public static void Prev03() => PreviewInEditor(ScreenType.Heroes, ModalType.None);
    [MenuItem("Outbreak UI/Preview Screen/04 - Guns")] public static void Prev04() => PreviewInEditor(ScreenType.Guns, ModalType.None);
    [MenuItem("Outbreak UI/Preview Screen/05 - How To Play")] public static void Prev05() => PreviewInEditor(ScreenType.HowToPlay, ModalType.None);
    [MenuItem("Outbreak UI/Preview Screen/06 - About")] public static void Prev06() => PreviewInEditor(ScreenType.About, ModalType.None);
    [MenuItem("Outbreak UI/Preview Screen/07 - Settings")] public static void Prev07() => PreviewInEditor(ScreenType.Settings, ModalType.None);
    [MenuItem("Outbreak UI/Preview Screen/08 - Shop")] public static void Prev08() => PreviewInEditor(ScreenType.Shop, ModalType.None);
    [MenuItem("Outbreak UI/Preview Screen/09 - Daily Reward")] public static void Prev09() => PreviewInEditor(ScreenType.DailyReward, ModalType.None);
    [MenuItem("Outbreak UI/Preview Screen/10 - Top Up Cash")] public static void Prev10() => PreviewInEditor(ScreenType.TopUp, ModalType.None);
    [MenuItem("Outbreak UI/Preview Screen/11 - Gameplay HUD")] public static void Prev11() => PreviewInEditor(ScreenType.GameplayHUD, ModalType.None);
    [MenuItem("Outbreak UI/Preview Screen/12 - Pause Modal")] public static void Prev12() => PreviewInEditor(ScreenType.GameplayHUD, ModalType.Pause);
    [MenuItem("Outbreak UI/Preview Screen/13 - Win Modal (Victory)")] public static void Prev13() => PreviewInEditor(ScreenType.GameplayHUD, ModalType.Win);
    [MenuItem("Outbreak UI/Preview Screen/14 - Lose Modal (Defeat)")] public static void Prev14() => PreviewInEditor(ScreenType.GameplayHUD, ModalType.Lose);
    [MenuItem("Outbreak UI/Preview Screen/15 - Confirm Buy Popup")] public static void Prev15() => PreviewInEditor(ScreenType.Shop, ModalType.ConfirmBuy);
    [MenuItem("Outbreak UI/Preview Screen/16 - Not Enough Cash Popup")] public static void Prev16() => PreviewInEditor(ScreenType.Shop, ModalType.NotEnoughCash);
    [MenuItem("Outbreak UI/Preview Screen/17 - Purchase Success Popup")] public static void Prev17() => PreviewInEditor(ScreenType.Shop, ModalType.PurchaseSuccess);
    [MenuItem("Outbreak UI/Preview Screen/18 - Confirm Quit Popup")] public static void Prev18() => PreviewInEditor(ScreenType.GameplayHUD, ModalType.ConfirmQuit);
    [MenuItem("Outbreak UI/Preview Screen/19 - Mission Loading")] public static void Prev19() => PreviewInEditor(ScreenType.MissionLoading, ModalType.None);
    [MenuItem("Outbreak UI/Preview Screen/20 - Unlock Success Popup")] public static void Prev20() => PreviewInEditor(ScreenType.Guns, ModalType.UnlockSuccess);
    [MenuItem("Outbreak UI/Preview Screen/21 - Revive Popup")] public static void Prev21() => PreviewInEditor(ScreenType.GameplayHUD, ModalType.Revive);
    [MenuItem("Outbreak UI/Preview Screen/22 - Quit Game Popup")] public static void Prev22() => PreviewInEditor(ScreenType.Settings, ModalType.QuitGame);
    [MenuItem("Outbreak UI/Preview Screen/23 - Tutorial Overlay")] public static void Prev23() => PreviewInEditor(ScreenType.GameplayHUD, ModalType.Tutorial);

    private static void PreviewInEditor(ScreenType screen, ModalType modal)
    {
        var mgr = Object.FindFirstObjectByType<OutbreakUIManager>();
        if (mgr == null) return;
        mgr.ShowScreen(screen);
        mgr.ShowModal(modal);
        EditorUtility.SetDirty(mgr.gameObject);
    }

    #endregion

    private static TextMeshProUGUI CreateSvgTextInternal(Transform parent, string name, float x, float yBaseline, string content, int fontSize, Color color, string anchor)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();

        float cy = yBaseline - fontSize * 0.36f;
        float boxW = 1000f, boxH = fontSize * 1.6f;

        TextAlignmentOptions align;
        if (anchor == "middle")
        {
            Place(rt, x - boxW * 0.5f, cy - boxH * 0.5f, boxW, boxH);
            align = TextAlignmentOptions.Center;
        }
        else if (anchor == "end")
        {
            Place(rt, x - boxW, cy - boxH * 0.5f, boxW, boxH);
            align = TextAlignmentOptions.MidlineRight;
        }
        else
        {
            Place(rt, x, cy - boxH * 0.5f, boxW, boxH);
            align = TextAlignmentOptions.MidlineLeft;
        }

        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (_defaultFont != null) tmp.font = _defaultFont;
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = color;
        tmp.alignment = align;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Sprite LoadSprite(string relPath)
    {
        string fullPath = $"{BaseAssetPath}/{relPath}";
        Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(fullPath);
        if (sp == null)
        {
            Debug.LogWarning($"[OutbreakUI] Missing sprite at: {fullPath}");
        }
        return sp;
    }

    // format gets the number, e.g. "06_icons_ui/png/stars_{0}of3.png" for 1..3
    private static Sprite[] LoadSpriteSet(string format, int first, int last)
    {
        var sprites = new Sprite[last - first + 1];
        for (int i = first; i <= last; i++)
        {
            sprites[i - first] = LoadSprite(string.Format(format, i));
        }
        return sprites;
    }

    private static ButtonSkin LoadButtonSkin(string variant, string sizeKey)
    {
        return new ButtonSkin
        {
            normal = LoadSprite($"15_button_states/png/btn_{variant}_{sizeKey}_normal_blank.png"),
            hover = LoadSprite($"15_button_states/png/btn_{variant}_{sizeKey}_hover_blank.png"),
            pressed = LoadSprite($"15_button_states/png/btn_{variant}_{sizeKey}_pressed_blank.png"),
            disabled = LoadSprite($"15_button_states/png/btn_{variant}_{sizeKey}_disabled_blank.png")
        };
    }

    private static void EnsureModularBarParts()
    {
        string partsDir = $"{BaseAssetPath}/13_rakit_parts";
        if (!Directory.Exists(partsDir)) Directory.CreateDirectory(partsDir);

        string hazPath = $"{partsDir}/hazard_line_full.png";
        string tabsBgPath = $"{partsDir}/tabs_bg_only.png";
        string rrbyTopPath = $"{partsDir}/rrby_red_bar_top.png";
        string rrbyBotPath = $"{partsDir}/rrby_red_bar_bottom.png";

        Color32 cInk = new Color32(11, 11, 11, 255);
        Color32 cHaz = new Color32(242, 194, 0, 255);

        // 1. Standalone full-width (1920x18) yellow-and-black hazard line
        if (!File.Exists(hazPath))
        {
            int w = 1920, h = 18;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color32[] px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                bool border = (y < 2 || y >= h - 2);
                int topY = (h - 1) - y;
                for (int x = 0; x < w; x++)
                {
                    if (border)
                    {
                        px[y * w + x] = cInk;
                    }
                    else
                    {
                        int m = ((x + topY) % 36 + 36) % 36;
                        px[y * w + x] = (m < 18) ? cHaz : cInk;
                    }
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            File.WriteAllBytes(hazPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        // 2. Standalone dark dotted navbar background (1920x88, without hazard line)
        if (!File.Exists(tabsBgPath))
        {
            int w = 1920, h = 88;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color32[] px = new Color32[w * h];
            Color32 cBg = new Color32(20, 20, 24, 244);
            Color32 cDot = new Color32(255, 255, 255, 28);
            for (int y = 0; y < h; y++)
            {
                int topY = (h - 1) - y;
                for (int x = 0; x < w; x++)
                {
                    if (topY < 3 || topY >= h - 2)
                    {
                        px[y * w + x] = cInk;
                    }
                    else if ((x % 16 == 8) && (topY % 16 == 8))
                    {
                        px[y * w + x] = cDot;
                    }
                    else
                    {
                        px[y * w + x] = cBg;
                    }
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            File.WriteAllBytes(tabsBgPath, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        // 3. Standalone RRBY Top & Bottom Red Striped Bars (1920x72, without hazard line)
        if (!File.Exists(rrbyTopPath) || !File.Exists(rrbyBotPath))
        {
            int w = 1920, h = 72;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color32[] px = new Color32[w * h];
            Color32 cRed1 = new Color32(130, 0, 0, 255);
            Color32 cRed2 = new Color32(102, 0, 0, 255);
            for (int y = 0; y < h; y++)
            {
                int topY = (h - 1) - y;
                for (int x = 0; x < w; x++)
                {
                    if (topY < 2 || topY >= h - 2)
                    {
                        px[y * w + x] = cInk;
                    }
                    else
                    {
                        int m = ((x + topY) % 28 + 28) % 28;
                        px[y * w + x] = (m < 14) ? cRed1 : cRed2;
                    }
                }
            }
            tex.SetPixels32(px);
            tex.Apply();
            byte[] png = tex.EncodeToPNG();
            File.WriteAllBytes(rrbyTopPath, png);
            File.WriteAllBytes(rrbyBotPath, png);
            Object.DestroyImmediate(tex);
        }

        // 4. Shop & Daily modular chamfered headers, borders, and dark value boxes
        CreateChamferedBoxIfMissing($"{partsDir}/head_550x62.png", 558, 70, 20,
            new Color32(210, 12, 12, 255), new Color32(140, 0, 0, 255), cInk, 5, true, true);
        CreateChamferedBoxIfMissing($"{partsDir}/day_head_dark.png", 253, 64, 18,
            new Color32(42, 42, 48, 255), new Color32(22, 22, 26, 255), cInk, 5, true, true);
        CreateChamferedBoxIfMissing($"{partsDir}/day_head_yellow.png", 253, 64, 18,
            new Color32(255, 222, 40, 255), new Color32(232, 178, 0, 255), cInk, 5, true, true);
        CreateChamferedBoxIfMissing($"{partsDir}/day_head_red.png", 253, 64, 18,
            new Color32(210, 12, 12, 255), new Color32(140, 0, 0, 255), cInk, 5, true, true);
        CreateChamferedBoxIfMissing($"{partsDir}/day_head_gold.png", 253, 64, 18,
            new Color32(255, 232, 80, 255), new Color32(235, 165, 0, 255), cInk, 5, true, true);

        CreateChamferedBoxIfMissing($"{partsDir}/stepper_val_box.png", 98, 68, 10,
            new Color32(16, 16, 18, 255), new Color32(16, 16, 18, 255), cInk, 4, true, false);

        CreateChamferedBoxIfMissing($"{partsDir}/day_today_border.png", 253, 348, 18,
            new Color32(0, 0, 0, 0), new Color32(0, 0, 0, 0), cHaz, 8, false, false);
        CreateChamferedBoxIfMissing($"{partsDir}/day_bonus_border.png", 253, 348, 18,
            new Color32(0, 0, 0, 0), new Color32(0, 0, 0, 0), new Color32(255, 210, 26, 255), 5, false, false);

        // 5. Kit 6/7 blank parts: the kit only ships these with sample text or a fixed price baked in
        Color32 cRedTop = new Color32(212, 26, 26, 255), cRedBot = new Color32(122, 0, 0, 255);
        Color32 cDarkTop = new Color32(69, 69, 74, 255), cDarkBot = new Color32(35, 35, 38, 255);
        Color32 cWell = new Color32(16, 16, 18, 255), cToast = new Color32(20, 20, 22, 255);
        Color32 cNone = new Color32(0, 0, 0, 0);
        CreateChamferedBoxIfMissing($"{partsDir}/head_250x56_plain.png", 258, 64, 18, cRedTop, cRedBot, cInk, 5, true, true);
        CreateChamferedBoxIfMissing($"{partsDir}/head_470x62_plain.png", 478, 70, 18, cRedTop, cRedBot, cInk, 5, true, true);
        CreateChamferedBoxIfMissing($"{partsDir}/head_800x62_plain.png", 808, 70, 20, cRedTop, cRedBot, cInk, 5, true, true);
        CreateChamferedBoxIfMissing($"{partsDir}/name_strip_dark.png", 458, 108, 22, cDarkTop, cDarkBot, cInk, 5, true, false);
        CreateChamferedBoxIfMissing($"{partsDir}/slot_focus_border.png", 478, 214, 16, cNone, cNone, cHaz, 6, false, false);
        CreateChamferedBoxIfMissing($"{partsDir}/shop_sel_border_330.png", 398, 338, 20, cNone, cNone, cHaz, 7, false, false);
        CreateChamferedBoxIfMissing($"{partsDir}/ammo_highlight_frame.png", 156, 214, 24, cNone, cNone, cHaz, 6, false, false);
        CreateChamferedBoxIfMissing($"{partsDir}/price_chip_blank.png", 158, 48, 10, cWell, cWell, cInk, 3, true, false);
        CreateChamferedBoxIfMissing($"{partsDir}/stat_chip_blank.png", 164, 74, 12, cWell, cWell, cInk, 4, true, false);
        CreateChamferedBoxIfMissing($"{partsDir}/reward_box_blank.png", 508, 86, 14, new Color32(14, 14, 16, 255), new Color32(14, 14, 16, 255), cInk, 4, true, false);
        CreateChamferedBoxIfMissing($"{partsDir}/lose_reason_box.png", 308, 64, 12, new Color32(42, 10, 10, 255), new Color32(42, 10, 10, 255), cInk, 4, true, false);
        CreateChamferedBoxIfMissing($"{partsDir}/tip_box_blank.png", 508, 78, 12, cWell, cWell, cInk, 4, true, false);
        CreateChamferedBoxIfMissing($"{partsDir}/toast_bg.png", 528, 86, 14, cToast, cToast, cInk, 4, true, false);
        CreateChamferedBoxIfMissing($"{partsDir}/volume_bar_box.png", 192, 66, 10, cWell, cWell, cInk, 4, true, false);
        CreateChamferedBoxIfMissing($"{partsDir}/stars_plate.png", 132, 46, 10, cToast, cToast, cInk, 3, true, false);
        CreateChamferedBoxIfMissing($"{partsDir}/daily_countdown_bg_304.png", 312, 84, 14, cWell, cWell, cInk, 4, true, false);

        CreateDiscIfMissing($"{partsDir}/circle_tint.png", 64, 0f, 32f, 4f);
        CreateDiscIfMissing($"{partsDir}/ring_tint.png", 94, 37f, 47f, 0f);
        CreateSlantedSegmentIfMissing($"{partsDir}/volume_seg_on.png", 19, 30, 5, cHaz, true);
        CreateSlantedSegmentIfMissing($"{partsDir}/volume_seg_off.png", 19, 30, 5, new Color32(51, 51, 55, 255), false);
        CreateGrayCopyIfMissing($"{partsDir}/pin_hex_3.png", $"{partsDir}/pin_hex_locked.png", 0.9f);
        CreateRightFadeIfMissing($"{partsDir}/loading_fade_right.png", 1020);
        for (int lit = 0; lit <= 8; lit++) CreateZombieBarIfMissing($"{partsDir}/zombie_hp_bar_{lit}.png", lit);
    }

    // Overhead zombie HP bar (build6.py zombie_bar) with any number of the 8 segments lit; the kit only ships it with 6 lit
    private static void CreateZombieBarIfMissing(string path, int lit)
    {
        if (File.Exists(path)) return;
        const int w = 160, h = 32, segments = 8, samples = 4;
        const float bx = 4f, by = 4f, bw = 150f, bh = 22f, chamfer = 6f, gap = 2f, slant = 3f;
        Color ink = new Color32(11, 11, 11, 255), on = new Color32(229, 57, 53, 255), off = new Color32(51, 51, 55, 255);

        var body = new[]
        {
            new Vector2(bx, by), new Vector2(bx + bw - chamfer, by), new Vector2(bx + bw, by + chamfer),
            new Vector2(bx + bw, by + bh), new Vector2(bx + chamfer, by + bh), new Vector2(bx, by + bh - chamfer)
        };
        float segW = (bw - 10f - (segments - 1) * gap) / segments;
        var segs = new Vector2[segments][];
        for (int i = 0; i < segments; i++)
        {
            float sx = bx + 5f + i * (segW + gap);
            segs[i] = new[]
            {
                new Vector2(sx + slant, by + 5f), new Vector2(sx + segW + slant, by + 5f),
                new Vector2(sx + segW, by + 17f), new Vector2(sx, by + 17f)
            };
        }

        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color32[] px = new Color32[w * h];
        for (int topY = 0; topY < h; topY++)
        {
            for (int x = 0; x < w; x++)
            {
                // Supersampled so the slanted edges stay smooth
                Color sum = Color.clear;
                for (int sy = 0; sy < samples; sy++)
                {
                    for (int sx = 0; sx < samples; sx++)
                    {
                        Vector2 p = new Vector2(x + (sx + 0.5f) / samples, topY + (sy + 0.5f) / samples);
                        if (!InPolygon(p, body)) continue;
                        Color c = ink;
                        for (int i = 0; i < segments; i++)
                        {
                            if (InPolygon(p, segs[i])) c = i < lit ? on : off;
                        }
                        sum += c;
                    }
                }
                float coverage = sum.a / (samples * samples);
                px[(h - 1 - topY) * w + x] = coverage > 0f
                    ? (Color32)new Color(sum.r / sum.a, sum.g / sum.a, sum.b / sum.a, coverage)
                    : new Color32(0, 0, 0, 0);
            }
        }
        tex.SetPixels32(px);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static bool InPolygon(Vector2 p, Vector2[] poly)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            if ((poly[i].y > p.y) != (poly[j].y > p.y) && p.x < poly[i].x + (p.y - poly[i].y) * (poly[j].x - poly[i].x) / (poly[j].y - poly[i].y))
            {
                inside = !inside;
            }
        }
        return inside;
    }

    // White disc with an ink edge (or a plain ring when innerRadius > 0), meant to be tinted through Image.color
    private static void CreateDiscIfMissing(string path, int size, float innerRadius, float outerRadius, float inkWidth)
    {
        if (File.Exists(path)) return;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color32[] px = new Color32[size * size];
        float centre = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Mathf.Sqrt((x + 0.5f - centre) * (x + 0.5f - centre) + (y + 0.5f - centre) * (y + 0.5f - centre));
                float alpha = Mathf.Clamp01(outerRadius - dist + 0.5f) * Mathf.Clamp01(dist - innerRadius + 0.5f);
                byte shade = (byte)Mathf.Lerp(11f, 255f, Mathf.Clamp01(outerRadius - inkWidth - dist + 0.5f));
                if (inkWidth <= 0f) shade = 255;
                px[y * size + x] = new Color32(shade, shade, shade, (byte)(alpha * 255f));
            }
        }
        tex.SetPixels32(px);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    // One volume bar segment: a parallelogram leaning right, optionally with the kit's top highlight
    private static void CreateSlantedSegmentIfMissing(string path, int w, int h, int slant, Color32 color, bool highlight)
    {
        if (File.Exists(path)) return;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color32[] px = new Color32[w * h];
        for (int y = 0; y < h; y++)
        {
            int topY = (h - 1) - y;
            float left = slant * (1f - (topY + 0.5f) / h);
            for (int x = 0; x < w; x++)
            {
                float alpha = Mathf.Clamp01(x + 1f - left) * Mathf.Clamp01(left + (w - slant) - x);
                Color32 c = color;
                if (highlight && topY < h * 0.3f) c = Color32.Lerp(color, new Color32(255, 255, 255, 255), 0.3f);
                c.a = (byte)(alpha * 255f);
                px[y * w + x] = c;
            }
        }
        tex.SetPixels32(px);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static void CreateGrayCopyIfMissing(string sourcePath, string path, float brightness)
    {
        if (File.Exists(path) || !File.Exists(sourcePath)) return;
        Texture2D tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(sourcePath));
        Color32[] px = tex.GetPixels32();
        for (int i = 0; i < px.Length; i++)
        {
            byte gray = (byte)Mathf.Min(255f, (px[i].r * 0.299f + px[i].g * 0.587f + px[i].b * 0.114f) * brightness);
            px[i] = new Color32(gray, gray, (byte)Mathf.Min(255f, gray * 1.04f), px[i].a);
        }
        tex.SetPixels32(px);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    // Left-to-right black fade behind the mission loading screen's right column
    private static void CreateRightFadeIfMissing(string path, int w)
    {
        if (File.Exists(path)) return;
        const int h = 4;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color32[] px = new Color32[w * h];
        for (int x = 0; x < w; x++)
        {
            float t = (float)x / (w - 1);
            float alpha = t < 0.45f ? Mathf.Lerp(0f, 0.55f, t / 0.45f) : Mathf.Lerp(0.55f, 0.82f, (t - 0.45f) / 0.55f);
            for (int y = 0; y < h; y++) px[y * w + x] = new Color32(0, 0, 0, (byte)(alpha * 255f));
        }
        tex.SetPixels32(px);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static void CreateChamferedBoxIfMissing(
        string path, int w, int h, int chamfer,
        Color32 fillTop, Color32 fillBot, Color32 borderCol, int borderWidth,
        bool filled, bool topLeftOnlyChamfer)
    {
        if (File.Exists(path)) return;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color32[] px = new Color32[w * h];
        Color32 clear = new Color32(0, 0, 0, 0);
        int pad = 4;
        int minX = pad, maxX = w - 1 - pad;
        int minY = pad, maxY = h - 1 - pad;

        for (int y = 0; y < h; y++)
        {
            int topY = (h - 1) - y;
            float t = Mathf.Clamp01((float)topY / Mathf.Max(1, h - 1));
            Color32 gradFill = Color32.Lerp(fillTop, fillBot, t);

            for (int x = 0; x < w; x++)
            {
                if (x < minX || x > maxX || topY < minY || topY > maxY)
                {
                    px[y * w + x] = clear;
                    continue;
                }

                int dxL = x - minX;
                int dxR = maxX - x;
                int dyT = topY - minY;
                int dyB = maxY - topY;

                int diagTL = (dxL + dyT) - chamfer;
                int diagBR = topLeftOnlyChamfer ? 9999 : ((dxR + dyB) - chamfer);
                if (diagTL < 0 || diagBR < 0)
                {
                    px[y * w + x] = clear;
                    continue;
                }

                int distToEdge = Mathf.Min(Mathf.Min(dxL, dxR), Mathf.Min(dyT, dyB));
                distToEdge = Mathf.Min(distToEdge, Mathf.Min(diagTL, diagBR));

                if (distToEdge < borderWidth)
                {
                    px[y * w + x] = borderCol;
                }
                else
                {
                    px[y * w + x] = filled ? gradFill : clear;
                }
            }
        }
        tex.SetPixels32(px);
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    internal static void EnsureTMPFont()
    {
        if (_defaultFont == null)
        {
            _defaultFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (_defaultFont == null)
            {
                string pkgFullPath = TMP_EditorUtility.packageFullPath;
                string pkgPath = $"{pkgFullPath}/Package Resources/TMP Essential Resources.unitypackage";
                if (File.Exists(pkgPath))
                {
                    Debug.Log("[OutbreakUI] Importing TMP Essential Resources silently...");
                    AssetDatabase.ImportPackage(pkgPath, false);
                    AssetDatabase.Refresh();
                    _defaultFont = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
                }
            }
        }
        if (_defaultFont != null)
        {
            // Tune bold weight & spacing so TMP Bold looks heavy (900 weight) and compact instead of thin & wide-spaced
            _defaultFont.boldStyle = 1.35f;
            _defaultFont.boldSpacing = 1.5f;
            EditorUtility.SetDirty(_defaultFont);
        }
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }

    #endregion
}
