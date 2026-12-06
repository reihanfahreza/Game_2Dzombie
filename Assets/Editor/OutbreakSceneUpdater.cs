using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using Outbreak.UI;

/// <summary>
/// Brings an already-built OutbreakUIScene up to date with the scene builder without rebuilding it,
/// so manual Layer Studio edits are kept. Every step checks the current state first, so it is safe to run again.
/// Covers scenes older than kit 5: AK-47 -> HAZMAT, HUD weapon icon, no demo WIN/LOSE buttons, Top Up without free cash,
/// an AudioListener on the camera, the kit 6 map 2 background, the playable ERIKA / HANK heroes (2026-11-07) and
/// ERIKA's own art with one frame set per gun (2026-11-19).
/// The kit 6/7 layers come from a rebuild (menu 2).
/// (Sounds need no wiring: OutbreakUIManager loads them from Resources/Audio by file name.)
/// </summary>
public static class OutbreakSceneUpdater
{
    private const string KitPath = "Assets/UI/OutbreakUI/";
    private const string PrefabPath = "Assets/UI/Prefabs/OutbreakMasterCanvas.prefab";
    private const string UndoName = "Outbreak Scene Update";

    [MenuItem("Outbreak UI/3. Apply Latest Updates to Open Scene")]
    public static void Apply()
    {
        var uiManager = Object.FindFirstObjectByType<OutbreakUIManager>();
        if (uiManager == null)
        {
            EditorUtility.DisplayDialog(UndoName, "OutbreakUIManager tidak ditemukan. Buka dulu scene OutbreakUIScene.", "OK");
            return;
        }

        var scene = uiManager.gameObject.scene;
        if (scene.isDirty && !EditorUtility.DisplayDialog(UndoName,
                "Scene ini punya perubahan yang belum disimpan, dan perubahan itu akan ikut tersimpan. Lanjut?", "Lanjut", "Batal"))
        {
            return;
        }

        int changes = ApplyAndSave(uiManager);
        EditorUtility.DisplayDialog(UndoName, $"Selesai: {changes} perubahan diterapkan, scene dan prefab sudah disimpan.", "OK");
    }

    /// <summary>Batch mode: Unity.exe -batchmode -quit -projectPath . -executeMethod OutbreakSceneUpdater.ApplyBatch</summary>
    public static void ApplyBatch()
    {
        OutbreakUIImporter.SetupSpritesAndSlicing();
        EditorSceneManager.OpenScene("Assets/Scenes/OutbreakUIScene.unity", OpenSceneMode.Single);
        var uiManager = Object.FindFirstObjectByType<OutbreakUIManager>(FindObjectsInactive.Include);
        if (uiManager == null) throw new System.Exception("[OutbreakUI] OutbreakUIManager not found in OutbreakUIScene");
        ApplyAndSave(uiManager);

        string previewDir = System.Environment.GetEnvironmentVariable("OUTBREAK_V9_PREVIEW");
        if (!string.IsNullOrEmpty(previewDir))
        {
            RenderV9Previews(uiManager, previewDir);
            // Reload saved scene from disk so OutbreakUIScene stays clean and unmodified
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.OpenScene("Assets/Scenes/OutbreakUIScene.unity", OpenSceneMode.Single);
        }
    }

    private static void RenderV9Previews(OutbreakUIManager ui, string outDir)
    {
        System.IO.Directory.CreateDirectory(outDir);
        Canvas canvas = ui.GetComponentInParent<Canvas>(true) ?? ui.GetComponentInChildren<Canvas>(true);
        if (canvas == null) return;
        Transform root = canvas.transform;

        var camGo = new GameObject("V9PreviewCam");
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.orthographic = true;
        var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        cam.targetTexture = rt;
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 10f;

        void ShowOnlyScreen(Transform scr)
        {
            foreach (Transform ch in root)
                if (ch.GetComponent<RectTransform>() != null) ch.gameObject.SetActive(ch == scr);
            if (scr != null) scr.gameObject.SetActive(true);
        }
        void Capture(string file)
        {
            Canvas.ForceUpdateCanvases();
            cam.Render();
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            System.IO.File.WriteAllBytes(System.IO.Path.Combine(outDir, file), tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
        }

        Transform menu = Find(root, "02_MainMenu");
        if (menu != null)
        {
            ShowOnlyScreen(menu);
            var v13 = menu.GetComponent<OutbreakMenuV13Controller>();
            if (v13 != null)
            {
                v13.OnEnterMainMenu();
                Capture("v13_lobby.png");

                v13.OpenMissionSelectFor(1);
                Capture("v13_mission_select.png");

                v13.OpenDailyPopup();
                Capture("v13_daily.png");

                v13.OpenProfileOverview();
                Capture("v13_profile_overview.png");

                v13.OpenProfileBgPicker();
                Capture("v13_profile_bg.png");

                v13.OpenProfileAbout();
                Capture("v13_profile_about.png");

                v13.OpenGuideHome();
                Capture("v13_guide_home.png");

                v13.OpenGuideHowToPlay();
                Capture("v13_guide_how.png");

                v13.OpenGuideMissions();
                Capture("v13_guide_missions.png");

                v13.OpenGuideHeroes();
                Capture("v13_guide_heroes.png");

                v13.OpenGuideHeroDetail1();
                Capture("v13_guide_heroes_detail.png");

                v13.OpenGuideGuns();
                Capture("v13_guide_guns.png");

                v13.OpenGuideMedkit();
                Capture("v13_guide_medkit.png");

                v13.OpenBattlepassPopup();
                Capture("v13_battlepass.png");

                v13.OnEnterMainMenu();
            }
        }

        Transform settings = Find(root, "07_SettingsScreen");
        if (settings != null)
        {
            ShowOnlyScreen(settings);
            Capture("v13_settings.png");
        }

        canvas.worldCamera = null;
        cam.targetTexture = null;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(camGo);
        Debug.Log($"[OutbreakUI] Rendered v9.2 verification previews to {outDir}");
    }

    private static int ApplyAndSave(OutbreakUIManager uiManager)
    {
        if (AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "20_main_menu/png/kartu_misi_panel_blank.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "05_panels_cards/png/menu_profile_button_blank.png") == null)
        {
            OutbreakUIImporter.SetupSpritesAndSlicing();
        }

        var scene = uiManager.gameObject.scene;
        Undo.SetCurrentGroupName(UndoName);
        int undoGroup = Undo.GetCurrentGroup();
        Transform root = uiManager.transform;
        Undo.RecordObject(uiManager, UndoName);
        OutbreakSceneBuilder.EnsureTMPFont();
        int changes = 0;

        changes += ApplyGunRename(root, uiManager);
        changes += ApplyHudWeaponIcon(root);
        changes += RemoveDemoButtons(root);
        changes += ApplyTopUpPacks(root, uiManager);
        changes += EnsureAudioListener(uiManager);
        changes += ApplyMission2Background(root);
        changes += ApplyUiKitV9(root, uiManager);
        changes += OutbreakV13SceneUpdater.Apply(root, uiManager);
        changes += ApplyHeroRoster(root, uiManager);
        uiManager.SelectMission(1);

        Undo.CollapseUndoOperations(undoGroup);

        // Save the same way Layer Studio does: scene + master prefab
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        PrefabUtility.SaveAsPrefabAsset(uiManager.gameObject, PrefabPath);
        AssetDatabase.SaveAssets();

        Debug.Log($"[OutbreakUI] Scene updates applied ({changes} changes) and saved to scene + prefab.");
        return changes;
    }

    // AK-47 -> HAZMAT texts and Daily Chest label
    private static int ApplyGunRename(Transform root, OutbreakUIManager uiManager)
    {
        int changes = 0;
        foreach (var tmp in root.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (!tmp.text.Contains("AK-47")) continue;
            Undo.RecordObject(tmp, UndoName);
            tmp.text = tmp.text.Replace("AK-47", "HAZMAT");
            changes++;
        }

        var so = new SerializedObject(uiManager);
        var cards = so.FindProperty("dailyCards");
        for (int i = 0; cards != null && i < cards.arraySize; i++)
        {
            var label = cards.GetArrayElementAtIndex(i).FindPropertyRelative("amountLabel");
            if (label.stringValue != "AK-47") continue;
            label.stringValue = "HAZMAT";
            changes++;
        }
        so.ApplyModifiedProperties();
        return changes;
    }

    // HUD weapon icon follows the equipped gun. Search inside the HUD panel: mission pins also have "WeaponIcon" children.
    private static int ApplyHudWeaponIcon(Transform root)
    {
        Transform hudPanel = Find(root, "HUD_PlayerPanel");
        Transform weapon = Find(hudPanel, "WeaponAK") ?? Find(hudPanel, "WeaponIcon");
        Image weaponImg = weapon != null ? weapon.GetComponent<Image>() : null;
        if (weaponImg == null) return 0;

        int changes = Rename(weapon, "WeaponIcon");
        Sprite lucky = AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + OutbreakSceneBuilder.GunArtPaths[0]);
        if (weaponImg.sprite != lucky || !weaponImg.preserveAspect)
        {
            Undo.RecordObject(weaponImg, UndoName);
            weaponImg.sprite = lucky;
            weaponImg.preserveAspect = true;
            changes++;
        }

        var ctrl = root.GetComponentInChildren<OutbreakGameplayController>(true);
        if (ctrl != null)
        {
            var ctrlSo = new SerializedObject(ctrl);
            var prop = ctrlSo.FindProperty("hudWeaponImage");
            if (prop.objectReferenceValue != weaponImg)
            {
                prop.objectReferenceValue = weaponImg;
                ctrlSo.ApplyModifiedProperties();
                changes++;
            }
        }
        return changes;
    }

    private static int RemoveDemoButtons(Transform root)
    {
        int changes = 0;
        foreach (string name in new[] { "Btn_DemoWin", "Btn_DemoLose" })
        {
            Transform t = Find(Find(root, "11_GameplayHUD"), name);
            if (t == null) continue;
            Undo.DestroyObjectImmediate(t.gameObject);
            changes++;
        }
        return changes;
    }

    // Pack buttons stop granting free cash and show the "coming soon" popup instead
    private static int ApplyTopUpPacks(Transform root, OutbreakUIManager uiManager)
    {
        int changes = 0;
        Transform topUp = Find(root, "10_TopUpScreen");
        if (topUp == null) return 0;

        foreach (var button in topUp.GetComponentsInChildren<Button>(true))
        {
            if (button.name != "Btn_BuyPrice") continue;
            Undo.RecordObject(button, UndoName);
            for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            {
                if (button.onClick.GetPersistentMethodName(i) != nameof(OutbreakUIManager.AddCash)) continue;
                UnityEventTools.RemovePersistentListener(button.onClick, i);
                changes++;
            }
            if (!HasListener(button, nameof(OutbreakUIManager.ShowTopUpUnavailable)))
            {
                UnityEventTools.AddPersistentListener(button.onClick, uiManager.ShowTopUpUnavailable);
                changes++;
            }
        }

        uiManager.AssignTopUpArt(AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_shop_komponen/png/artitem_cash_x2.png"));
        return changes;
    }

    // Unity plays no sound at all without an AudioListener, and the original scene builder never added one
    private static int EnsureAudioListener(OutbreakUIManager uiManager)
    {
        if (Object.FindFirstObjectByType<AudioListener>() != null) return 0;
        Camera cam = Object.FindFirstObjectByType<Camera>();
        Undo.AddComponent<AudioListener>(cam != null ? cam.gameObject : uiManager.gameObject);
        return 1;
    }

    // Kit 6 map 2 (dusk, 1920x1080) replaces the old 1024x576 mission 2 background
    private static int ApplyMission2Background(Transform root)
    {
        var ctrl = root.GetComponentInChildren<OutbreakGameplayController>(true);
        Sprite bg2 = AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "02_background/bg_game2.jpg");
        if (ctrl == null || bg2 == null) return 0;

        var so = new SerializedObject(ctrl);
        var prop = so.FindProperty("mission2BgSprite");
        if (prop == null || prop.objectReferenceValue == bg2) return 0;
        prop.objectReferenceValue = bg2;
        so.ApplyModifiedProperties();
        return 1;
    }

    // ---- OUTBREAK UI KIT v9.2 (Main Menu Carousel + Bottom Bar + Map Toggle + Settings Hero + Bigger Heroes Preview) ----
    private static readonly string[] V9ZoneSlugs = { "", "highway", "bridge", "water_tower", "downtown", "the_nest" };
    private static readonly string[] V9ZoneNames = { "", "HIGHWAY", "BRIDGE", "WATER TOWER", "DOWNTOWN", "THE NEST" };
    private static readonly string[] V9DiffSlugs = { "", "easy", "normal", "hard", "expert", "nightmare" };
    private static readonly string[] V9DiffNames = { "", "EASY", "NORMAL", "HARD", "EXPERT", "NIGHTMARE" };
    private static readonly string[] V9DefaultObj = { "", "KILL 20 ZOMBIE", "SURVIVE 150 SEC", "DEFEND BARRICADE", "SURVIVE TOXIC FOG", "SLAY MUTANT BOSS" };
    private static readonly int[] V9DefaultTime = { 0, 90, 150, 180, 240, 300 };
    private static readonly int[] V9DefaultReward = { 0, 100, 300, 650, 1400, 3000 };
    private static readonly Color[] V9MissionColors =
    {
        Color.white,
        new Color(1f, 0.796f, 0.420f, 1f),     // #FFCB6B
        new Color(0.659f, 0.902f, 0.204f, 1f), // #A8E634
        new Color(0.698f, 0.400f, 0.949f, 1f), // #B266F2
        new Color(0.435f, 0.776f, 1f, 1f),     // #6FC6FF
        new Color(1f, 0.353f, 0.353f, 1f)      // #FF5A5A
    };

    private static TMP_FontAsset _v9Font;

    private static int ApplyUiKitV9(Transform root, OutbreakUIManager uiManager)
    {
        _v9Font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        int changes = 0;

        changes += ApplyUiKitV9MainMenu(root, uiManager);
        changes += ApplyUiKitV9Settings(root);
        changes += ApplyUiKitV9HeroesPreview(root);

        return changes;
    }

    private static int ApplyUiKitV9MainMenu(Transform root, OutbreakUIManager uiManager)
    {
        Transform menu = Find(root, "02_MainMenu");
        if (menu == null) return 0;

        int changes = 0;

        // 1) Group existing map-based main menu layers into MainMenuMapView (toggled by the MAP button)
        Transform mapViewT = menu.Find("MainMenuMapView");
        GameObject mapView;
        if (mapViewT == null)
        {
            mapView = V9Group("MainMenuMapView", menu);
            Undo.RegisterCreatedObjectUndo(mapView, UndoName);
            changes++;
        }
        else
        {
            mapView = mapViewT.gameObject;
        }

        string[] mapChildren = { "BG_Map", "TopFade", "BottomFade", "MapRoute", "MissionPins", "MissionDetailCard" };
        foreach (string childName in mapChildren)
        {
            Transform child = menu.Find(childName);
            if (child != null)
            {
                Undo.SetTransformParent(child, mapView.transform, UndoName);
                changes++;
            }
        }

        // Update the 5 Mission Pin icons to the v9.2 themed mission icons (19_ikon_misi)
        Transform pinsRoot = mapView.transform.Find("MissionPins");
        if (pinsRoot != null)
        {
            for (int n = 1; n <= 5; n++)
            {
                Transform pin = FindPrefix(pinsRoot, $"Pin_Mission_{n}_");
                Transform iconT = pin != null ? pin.Find("WeaponIcon") : null;
                Image iconImg = iconT != null ? iconT.GetComponent<Image>() : null;
                Sprite themedSp = V9Sprite($"19_ikon_misi/png/ikon_misi_{n}_{V9ZoneSlugs[n]}.png");
                if (iconImg != null && themedSp != null && iconImg.sprite != themedSp)
                {
                    Undo.RecordObject(iconImg, UndoName);
                    iconImg.sprite = themedSp;
                    iconImg.preserveAspect = true;
                    iconImg.rectTransform.sizeDelta = new Vector2(78f, 78f);
                    changes++;
                }
            }
        }

        // Map view header title + BACK button (rebuilt cleanly for idempotency)
        V9DestroyChildIfExists(mapView.transform, "MapHeaderGroup");
        V9DestroyChildIfExists(mapView.transform, "Btn_MapBack");
        GameObject mapHeader = V9Group("MapHeaderGroup", mapView.transform);
        V9TextPair(mapHeader.transform, "MapTitle", 60f, 200f, "MISSION MAP", 44, Color.white, "start");
        V9Text(mapHeader.transform, "MapSubtitle", 62f, 238f, "Tap a mission pin to see its details", 22, V9Hex("#DAD5CA"), "start");
        V9Button(mapView.transform, "Btn_MapBack", 50f, 978f, 224f, 68f, "BACK", "red", "M", 34, uiManager.CloseMainMenuMap);
        changes++;

        // Hide legacy v7 duplicate cards (keep them so existing serialized references remain valid)
        string[] legacyToHide = { "DailyCard", "Btn_SHOP", "ShopMedkitIcon", "GunsCard", "HeroesCard" };
        foreach (string leg in legacyToHide)
        {
            Transform t = menu.Find(leg);
            if (t != null && t.gameObject.activeSelf)
            {
                Undo.RecordObject(t.gameObject, UndoName);
                t.gameObject.SetActive(false);
                changes++;
            }
        }

        // 2) Build v9.2 MainMenuCarouselView cleanly from scratch (idempotent)
        V9DestroyChildIfExists(menu, "MainMenuCarouselView");
        GameObject carousel = V9Group("MainMenuCarouselView", menu);
        Undo.RegisterCreatedObjectUndo(carousel, UndoName);

        var v9 = new MainMenuV9UI
        {
            carouselView = carousel,
            mapView = mapView,
            arrowLeftSprite = V9Sprite("20_main_menu/png/btn_geser_kiri.png"),
            arrowRightSprite = V9Sprite("20_main_menu/png/btn_geser_kanan.png"),
            arrowDisabledSprite = V9Sprite("20_main_menu/png/btn_geser_mati.png"),
            starFilledSprite = V9Sprite("06_icons_ui/png/star_filled.png"),
            starEmptySprite = V9Sprite("06_icons_ui/png/star_empty.png"),
            statSegOnSprite = V9Sprite("20_main_menu/png/bar_stat_segmen_isi.png"),
            statSegOffSprite = V9Sprite("20_main_menu/png/bar_stat_segmen_kosong.png")
        };

        // Background layers
        GameObject bgGrp = V9Group("BG_Carousel", carousel.transform);
        V9Img(bgGrp.transform, "BG_MapArt", "02_background/bg_map.jpg", 0f, 0f, 1920f, 1080f);
        V9ColorRect(bgGrp.transform, "DarkOverlay", 0f, 0f, 1920f, 1080f, new Color(0.027f, 0.027f, 0.039f, 0.74f));
        Sprite dotsSp = V9Sprite("03_navbar_garis/bintik_overlay_1920x1080.png") ?? V9Sprite("02_background/bg_2_bintik_halftone.png");
        V9ImgSp(bgGrp.transform, "HalftoneDots", dotsSp, 0f, 0f, 1920f, 1080f, false, 0.40f);
        V9Img(bgGrp.transform, "CenterRedGlow", "13_rakit_parts/glow_red.png", 960f - 520f, 500f - 520f, 1040f, 1040f, false, 0.80f);
        V9Img(bgGrp.transform, "Vignette", "02_background/bg_4_vignette.png", 0f, 0f, 1920f, 1080f);

        // Header title + progress + hazard stripe + MAP button
        GameObject hdrGrp = V9Group("CarouselHeader", carousel.transform);
        v9.headerTitleTexts = V9TextPair(hdrGrp.transform, "HeaderTitle", 70f, 196f, "SELECT MISSION", 44, Color.white, "start");
        v9.headerProgressText = V9Text(hdrGrp.transform, "HeaderProgress", 468f, 194f, "0 OF 5 CLEARED", 24, V9Hex("#9A9AA0"), "start");
        V9Img(hdrGrp.transform, "HeaderHazard", "20_main_menu/png/garis_hazard_judul.png", 70f, 214f, 560f, 10f);
        V9Button(hdrGrp.transform, "Btn_OpenMap", 1650f, 150f, 200f, 58f, "MAP", "dark", "M", 26, uiManager.OpenMainMenuMap);

        // 5 Mission Carousel Cards + AllCleared summary card
        GameObject cardsGrp = V9Group("CardsContainer", carousel.transform);
        UnityAction[] selectActions =
        {
            null,
            uiManager.SelectMission1,
            uiManager.SelectMission2,
            uiManager.SelectMission3,
            uiManager.SelectMission4,
            uiManager.SelectMission5
        };
        v9.cards = new MissionCarouselCardUI[5];
        for (int n = 1; n <= 5; n++)
        {
            v9.cards[n - 1] = BuildV9MissionCard(cardsGrp.transform, n, selectActions[n]);
        }

        v9.allClearedCard = BuildV9AllClearedCard(cardsGrp.transform, out TextMeshProUGUI allClearedStars);
        v9.allClearedStarsText = allClearedStars;

        // Left & Right Carousel Arrows
        GameObject arrowsGrp = V9Group("CarouselArrows", carousel.transform);
        v9.prevButton = V9SpriteBtn(arrowsGrp.transform, "Btn_CarouselPrev", v9.arrowLeftSprite, 22f, 464f, 60f, 104f, uiManager.PrevMissionCarousel, out Image prevImg);
        v9.prevButtonImage = prevImg;
        v9.nextButton = V9SpriteBtn(arrowsGrp.transform, "Btn_CarouselNext", v9.arrowRightSprite, 1838f, 464f, 60f, 104f, uiManager.NextMissionCarousel, out Image nextImg);
        v9.nextButtonImage = nextImg;

        // Bottom Loadout Bar (y = 830..1080)
        BuildV9BottomBar(carousel.transform, uiManager, v9);

        // Keep carousel visible and map view hidden by default; keep Header_Modular on top of both
        carousel.SetActive(true);
        mapView.SetActive(false);
        Transform topHeader = menu.Find("Header_Modular");
        if (topHeader != null) topHeader.SetAsLastSibling();

        Undo.RecordObject(uiManager, UndoName);
        uiManager.AssignMainMenuV9(v9);
        EditorUtility.SetDirty(uiManager);
        changes++;

        return changes;
    }

    private static MissionCarouselCardUI BuildV9MissionCard(Transform parent, int n, UnityAction onSelect)
    {
        const float cw = 364f, ch = 476f, mapH = 216f;
        GameObject cardObj = new GameObject($"Card_Mission_{n}", typeof(RectTransform));
        cardObj.transform.SetParent(parent, false);
        RectTransform rt = cardObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(cw, ch);
        rt.anchoredPosition = new Vector2(960f, -516f);

        // Yellow selection frame behind card
        Image selFrame = V9Img(cardObj.transform, "SelectedFrame", "20_main_menu/png/kartu_misi_bingkai_dipilih.png", -12f, -12f, cw + 24f, ch + 24f);
        selFrame.type = Image.Type.Sliced;

        // Main card panel (clickable to focus this mission)
        Image panelImg = V9Img(cardObj.transform, "CardPanel", "20_main_menu/png/kartu_misi_panel_blank.png", -4f, -4f, cw + 12f, ch + 12f);
        panelImg.type = Image.Type.Sliced;
        panelImg.raycastTarget = true;
        Button cardBtn = panelImg.gameObject.AddComponent<Button>();
        cardBtn.transition = Selectable.Transition.None;
        cardBtn.targetGraphic = panelImg;
        if (onSelect != null) UnityEventTools.AddPersistentListener(cardBtn.onClick, onSelect);

        // Clipped mission map thumbnail (800x500 -> 346x216 inside 340x216 mask, zero distortion)
        GameObject maskObj = new GameObject("MapMask", typeof(RectTransform), typeof(RectMask2D));
        maskObj.transform.SetParent(cardObj.transform, false);
        V9Place(maskObj.GetComponent<RectTransform>(), 12f, 12f, cw - 24f, mapH);
        Image mapImg = V9Img(maskObj.transform, "MapImage", $"20_main_menu/gambar/peta_misi_{n}_kartu.jpg", -3f, 0f, 346f, mapH);

        // Mission accent stripe
        V9ColorRect(cardObj.transform, "ColorBar", 12f, 12f + mapH, cw - 24f, 9f, V9MissionColors[n]);

        // Zone tag top-left
        string zoneName = V9ZoneNames[n];
        float tagW = Mathf.Clamp(zoneName.Length * 13f + 46f, 126f, 224f);
        Image zoneBg = V9Img(cardObj.transform, "ZoneTagBg", "20_main_menu/png/tag_zona_blank.png", 20f, 20f, tagW, 30f);
        zoneBg.type = Image.Type.Sliced;
        Image zoneDot = V9Img(cardObj.transform, "ZoneDot", "13_rakit_parts/circle_tint.png", 30f, 30f, 10f, 10f);
        zoneDot.color = V9MissionColors[n];
        TextMeshProUGUI zoneTxt = V9TextBox(cardObj.transform, "ZoneText", 46f, 20f, tagW - 32f, 30f, zoneName, 16, V9Hex("#F2EEE6"), TextAlignmentOptions.MidlineLeft, 11);

        // Tilted CLEARED stamp (hidden until mission cleared)
        Image clearedStamp = V9Img(cardObj.transform, "ClearedStamp", "20_main_menu/png/cap_CLEARED.png", cw - 134f, 12f + mapH - 64f, 114f, 36f);
        clearedStamp.rectTransform.localEulerAngles = new Vector3(0f, 0f, 8f);
        clearedStamp.gameObject.SetActive(false);

        // Centered themed circular badge straddling the accent stripe
        Image badgeImg = V9Img(cardObj.transform, "MissionBadge", $"20_main_menu/png/lencana_misi_{n}_{V9ZoneSlugs[n]}.png", cw * 0.5f - 48f, 12f + mapH - 48f, 96f, 96f);

        // Mission Title
        TextMeshProUGUI[] titleTxts = V9TextPair(cardObj.transform, "MissionTitle", cw * 0.5f, 302f, $"MISSION {n}", 33, Color.white, "middle");

        // Difficulty pill
        Sprite diffSp = V9Sprite($"20_main_menu/png/tag_kesulitan_{V9DiffSlugs[n]}_blank.png");
        Sprite diffLockSp = V9Sprite("20_main_menu/png/tag_kesulitan_terkunci_blank.png");
        Image diffTagImg = V9ImgSp(cardObj.transform, "DiffTag", diffSp, cw * 0.5f - 78f, 314f, 156f, 34f);
        diffTagImg.type = Image.Type.Sliced;
        TextMeshProUGUI diffTxt = V9TextBox(cardObj.transform, "DiffText", cw * 0.5f - 72f, 314f, 144f, 34f, V9DiffNames[n], 19, Color.white, TextAlignmentOptions.Center, 12);

        // Locked state overlay (padlock on map + requirement text at bottom)
        GameObject lockedGrp = V9LocalGroup("LockedGroup", cardObj.transform, cw, ch);
        V9Img(lockedGrp.transform, "LockIcon", "20_main_menu/png/ikon_gembok_kartu.png", cw * 0.5f - 38f, 70f, 76f, 87f);
        TextMeshProUGUI lockReqTxt = V9TextBox(lockedGrp.transform, "LockedReqText", 18f, ch - 60f, cw - 36f, 34f, $"CLEAR MISSION {Mathf.Max(1, n - 1)} FIRST", 16, V9Hex("#9A9AA0"), TextAlignmentOptions.Center, 11);

        // Unlocked state info rows + time limit + stars
        GameObject unlockedGrp = V9LocalGroup("UnlockedGroup", cardObj.transform, cw, ch);
        TextMeshProUGUI objLbl = V9TextBox(unlockedGrp.transform, "ObjLabel", 24f, 362f, 118f, 28f, "OBJECTIVE", 15, V9Hex("#9A9AA0"), TextAlignmentOptions.MidlineLeft, 11);
        TextMeshProUGUI objVal = V9TextBox(unlockedGrp.transform, "ObjValue", 142f, 360f, cw - 166f, 32f, V9DefaultObj[n], 19, Color.white, TextAlignmentOptions.MidlineRight, 12);
        V9TextBox(unlockedGrp.transform, "RewardLabel", 24f, 396f, 118f, 28f, "REWARD", 15, V9Hex("#9A9AA0"), TextAlignmentOptions.MidlineLeft, 11);
        TextMeshProUGUI rewVal = V9TextBox(unlockedGrp.transform, "RewardValue", 142f, 394f, cw - 166f, 32f, $"+{V9DefaultReward[n]}", 22, V9Hex("#FFD21A"), TextAlignmentOptions.MidlineRight, 14);
        TextMeshProUGUI timeTxt = V9TextBox(unlockedGrp.transform, "TimeLimitText", 18f, 434f, cw - 36f, 28f, $"TIME LIMIT  {V9DefaultTime[n]} SEC", 17, V9Hex("#DAD5CA"), TextAlignmentOptions.Center, 12);

        GameObject starsGrp = V9LocalGroup("StarsGroup", unlockedGrp.transform, cw, ch);
        var stars = new Image[3];
        Sprite starOff = V9Sprite("06_icons_ui/png/star_empty.png");
        for (int s = 0; s < 3; s++)
        {
            stars[s] = V9ImgSp(starsGrp.transform, $"Star_{s + 1}", starOff, cw * 0.5f - 63f + s * 46f, 428f, 34f, 34f);
            stars[s].preserveAspect = true;
        }
        starsGrp.SetActive(false);

        // Top floating NEXT / REPLAY badges
        Image nextTag = V9Img(cardObj.transform, "TagNext", "20_main_menu/png/tag_NEXT.png", cw * 0.5f - 64f, -26f, 128f, 42f);
        Image replayTag = V9Img(cardObj.transform, "TagReplay", "20_main_menu/png/tag_REPLAY.png", cw * 0.5f - 74f, -26f, 148f, 42f);
        nextTag.gameObject.SetActive(n == 1);
        replayTag.gameObject.SetActive(false);

        return new MissionCarouselCardUI
        {
            missionNumber = n,
            root = rt,
            selectedFrame = selFrame.gameObject,
            mapImage = mapImg,
            badgeImage = badgeImg,
            diffTagImage = diffTagImg,
            diffSprite = diffSp,
            diffLockedSprite = diffLockSp,
            titleTexts = titleTxts,
            diffText = diffTxt,
            zoneText = zoneTxt,
            lockedGroup = lockedGrp,
            lockedReqText = lockReqTxt,
            unlockedGroup = unlockedGrp,
            objLabelText = objLbl,
            objValueText = objVal,
            rewardValueText = rewVal,
            clearedStamp = clearedStamp.gameObject,
            starsGroup = starsGrp,
            starImages = stars,
            timeLimitText = timeTxt,
            nextTag = nextTag.gameObject,
            replayTag = replayTag.gameObject
        };
    }

    private static RectTransform BuildV9AllClearedCard(Transform parent, out TextMeshProUGUI starsText)
    {
        const float cw = 309f, ch = 405f;
        GameObject obj = new GameObject("AllClearedCard", typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(cw, ch);
        rt.anchoredPosition = new Vector2(1354f, -515f);

        Image border = V9Img(obj.transform, "GreenBorder", "20_main_menu/png/kartu_misi_bingkai_dipilih.png", -8f, -8f, cw + 16f, ch + 16f);
        border.type = Image.Type.Sliced;
        border.color = new Color(0.486f, 0.831f, 0f, 0.85f);

        Image panel = V9Img(obj.transform, "CardPanel", "20_main_menu/png/kartu_misi_panel_blank.png", -4f, -4f, cw + 10f, ch + 10f);
        panel.type = Image.Type.Sliced;

        V9Img(obj.transform, "TrophyGlow", "13_rakit_parts/glow_yellow.png", cw * 0.5f - 105f, 22f, 210f, 210f, false, 0.85f);
        Image trophy = V9Img(obj.transform, "TrophyIcon", "06_icons_ui/png/uiicon_trophy.png", cw * 0.5f - 54f, 64f, 108f, 108f);
        trophy.preserveAspect = true;

        V9TextPair(obj.transform, "AllMissionsTxt", cw * 0.5f, 236f, "ALL MISSIONS", 26, Color.white, "middle");
        V9TextPair(obj.transform, "ClearedTxt", cw * 0.5f, 272f, "CLEARED!", 32, V9Hex("#7CD400"), "middle");

        Image star = V9Img(obj.transform, "TotalStarIcon", "06_icons_ui/png/star_filled.png", 68f, 304f, 34f, 34f);
        star.preserveAspect = true;
        starsText = V9TextBox(obj.transform, "TotalStarsVal", 110f, 304f, 140f, 34f, "15 / 15", 28, V9Hex("#FFD21A"), TextAlignmentOptions.MidlineLeft, 18);
        V9TextBox(obj.transform, "ReplayHintTxt", 16f, ch - 44f, cw - 32f, 26f, "REPLAY FOR 3 STARS", 15, V9Hex("#9A9AA0"), TextAlignmentOptions.Center, 11);

        obj.SetActive(false);
        return rt;
    }

    private static void BuildV9BottomBar(Transform parent, OutbreakUIManager uiManager, MainMenuV9UI v9)
    {
        GameObject bar = V9Group("BottomBar", parent);
        V9Img(bar.transform, "BarBase", "20_main_menu/png/bar_bawah_dasar.png", 0f, 830f, 1920f, 250f);

        // 1) Hero showcase + stat plate
        GameObject heroGrp = V9Group("BarHeroGroup", bar.transform);
        V9Img(heroGrp.transform, "HeroFloorSpot", "20_main_menu/png/sorot_lantai_hero.png", 30f, 1016f, 280f, 52f);
        V9Img(heroGrp.transform, "HeroGlow", "13_rakit_parts/glow_red.png", 35f, 815f, 280f, 280f);
        Image heroArt = V9Img(heroGrp.transform, "BarHeroArt", "10_game_art_png/hero_run.png", 162f - 190f, 925f - 119f, 380f, 238f, true);
        heroArt.preserveAspect = true;

        Image heroPlate = V9Img(heroGrp.transform, "HeroPlate", "20_main_menu/png/plat_hero_blank.png", 358f, 888f, 276f, 180f);
        heroPlate.type = Image.Type.Sliced;
        v9.barHeroNameTexts = V9TextPair(heroGrp.transform, "BarHeroName", 378f, 928f, "ALEKK", 32, Color.white, "start");
        V9SpriteBtn(heroGrp.transform, "Btn_ChangeHero", V9Sprite("20_main_menu/png/btn_ganti_hero.png"), 556f, 895f, 64f, 46f, uiManager.NavToHeroes, out _);

        v9.barHeroHpSegs = BuildV9MiniStatRow(heroGrp.transform, "HP", 955f, "100", V9Hex("#E53935"), 5, v9.statSegOnSprite, v9.statSegOffSprite, out TextMeshProUGUI hpVal);
        v9.barHeroAtkSegs = BuildV9MiniStatRow(heroGrp.transform, "ATK", 985f, "40", V9Hex("#FF8F00"), 4, v9.statSegOnSprite, v9.statSegOffSprite, out TextMeshProUGUI atkVal);
        v9.barHeroSpdSegs = BuildV9MiniStatRow(heroGrp.transform, "SPD", 1015f, "235", V9Hex("#F2C200"), 8, v9.statSegOnSprite, v9.statSegOffSprite, out TextMeshProUGUI spdVal);
        v9.barHeroHpVal = hpVal;
        v9.barHeroAtkVal = atkVal;
        v9.barHeroSpdVal = spdVal;

        // 2) Equipped Gun slanted plate
        GameObject gunGrp = V9Group("BarGunGroup", bar.transform);
        V9Img(gunGrp.transform, "GunPlate", "20_main_menu/png/plat_senjata_miring_blank.png", 650f, 900f, 412f, 168f);
        Sprite luckySp = V9Sprite("17_senjata/png/gun_lucky.png");
        v9.barGunArt = V9FitImg(gunGrp.transform, "BarGunArt", luckySp, 766f, 984f, 174f, 108f);
        V9Text(gunGrp.transform, "Lbl_Equipped", 874f, 940f, "EQUIPPED", 14, V9Hex("#9A9AA0"), "start");
        v9.barGunNameTexts = V9TextPairBox(gunGrp.transform, "BarGunName", 872f, 946f, 170f, 38f, "LUCKY", 32, Color.white, TextAlignmentOptions.MidlineLeft, 20);

        v9.barGunDmgVal = BuildV9StatChip(gunGrp.transform, "Chip_DMG", 848f, 990f, 92f, "DMG", "25", V9Hex("#FF8F00"));
        v9.barGunAmmoVal = BuildV9StatChip(gunGrp.transform, "Chip_AMMO", 944f, 990f, 92f, "AMMO", "30", V9Hex("#F2C200"));
        V9Button(gunGrp.transform, "Btn_BarGuns", 868f, 1020f, 144f, 34f, "GUNS", "red", "S", 18, uiManager.NavToGuns);

        // 3) Quick DAILY & SHOP illustrated cards (card_daily.png already includes its red "!" corner badge)
        GameObject quickGrp = V9Group("BarQuickCards", bar.transform);
        V9SpriteBtn(quickGrp.transform, "Btn_BarDaily", V9Sprite("05_panels_cards/png/card_daily.png"), 1078f, 892f, 118f, 164f, uiManager.NavToDailyReward, out Image dailyImg);
        dailyImg.preserveAspect = true;
        v9.barDailyAlertBadge = null;

        V9SpriteBtn(quickGrp.transform, "Btn_BarShop", V9Sprite("05_panels_cards/png/card_shop.png"), 1208f, 892f, 118f, 164f, uiManager.NavToShop, out Image shopImg);
        shopImg.preserveAspect = true;

        // 4) Selected Mission tab + Slanted PLAY button
        GameObject playGrp = V9Group("BarPlayGroup", bar.transform);
        V9Img(playGrp.transform, "PlayTabBg", "20_main_menu/png/panel_tab_misi_dipilih_blank.png", 1406f, 845f, 430f, 50f);
        v9.playTabMissionText = V9TextBox(playGrp.transform, "PlayTabMission", 1432f, 853f, 126f, 34f, "MISSION 1", 21, Color.white, TextAlignmentOptions.MidlineLeft, 14);

        V9ColorRect(playGrp.transform, "PlayTabDiffOutline", 1560f, 854f, 122f, 32f, V9Hex("#0B0B0B"));
        v9.playTabDiffBg = V9ColorRect(playGrp.transform, "PlayTabDiffBg", 1563f, 857f, 116f, 26f, V9MissionColors[1]);
        v9.playTabDiffText = V9TextBox(playGrp.transform, "PlayTabDiffText", 1564f, 856f, 114f, 28f, "EASY", 15, Color.white, TextAlignmentOptions.Center, 10);
        v9.playTabStatusText = V9TextBox(playGrp.transform, "PlayTabStatus", 1686f, 853f, 130f, 34f, "KILL 20 ZOMBIE", 16, V9Hex("#9A9AA0"), TextAlignmentOptions.MidlineRight, 10);

        GameObject playBtnObj = new GameObject("Btn_PlaySlanted", typeof(RectTransform), typeof(Image), typeof(Button));
        playBtnObj.transform.SetParent(playGrp.transform, false);
        V9Place(playBtnObj.GetComponent<RectTransform>(), 1366f, 894f, 536f, 170f);
        Image playImg = playBtnObj.GetComponent<Image>();
        playImg.sprite = V9Sprite("20_main_menu/png/btn_play_miring_normal_blank.png");
        playImg.raycastTarget = true;
        Button playBtn = playBtnObj.GetComponent<Button>();
        playBtn.targetGraphic = playImg;
        playBtn.transition = Selectable.Transition.SpriteSwap;
        playBtn.spriteState = new SpriteState
        {
            highlightedSprite = V9Sprite("20_main_menu/png/btn_play_miring_hover_blank.png"),
            selectedSprite = V9Sprite("20_main_menu/png/btn_play_miring_hover_blank.png"),
            pressedSprite = V9Sprite("20_main_menu/png/btn_play_miring_pressed_blank.png"),
            disabledSprite = V9Sprite("20_main_menu/png/btn_play_miring_disabled_blank.png")
        };
        UnityEventTools.AddPersistentListener(playBtn.onClick, uiManager.NavToGameplay);
        v9.playButton = playBtn;

        v9.playIconObj = V9Img(playBtnObj.transform, "PlayCircleIcon", "20_main_menu/png/ikon_play_lingkaran.png", 46f, 25f, 112f, 112f).gameObject;
        v9.playButtonTexts = V9TextPairBox(playBtnObj.transform, "PlayLabel", 168f, 32f, 248f, 96f, "PLAY", 76, Color.white, TextAlignmentOptions.MidlineLeft, 44);
        v9.playChevronObj = V9Img(playBtnObj.transform, "PlayChevron", "20_main_menu/png/panah_chevron_play.png", 418f, 56f, 90f, 50f).gameObject;
    }

    private static Image[] BuildV9MiniStatRow(Transform parent, string label, float ry, string valStr, Color fillCol, int litCount, Sprite segOn, Sprite segOff, out TextMeshProUGUI valTxt)
    {
        V9TextBox(parent, $"StatLbl_{label}", 374f, ry, 44f, 24f, label, 16, V9Hex("#9A9AA0"), TextAlignmentOptions.MidlineLeft, 12);
        Image barBase = V9Img(parent, $"StatBase_{label}", "20_main_menu/png/bar_stat_dasar_blank.png", 420f, ry, 140f, 22f);
        barBase.type = Image.Type.Sliced;

        var segs = new Image[10];
        for (int i = 0; i < segs.Length; i++)
        {
            bool on = i < litCount;
            segs[i] = V9ImgSp(parent, $"Seg_{label}_{i + 1}", on ? segOn : segOff, 424f + i * 13f, ry + 3f, 13f, 16f);
            segs[i].color = on ? fillCol : Color.white;
        }
        valTxt = V9TextBox(parent, $"StatVal_{label}", 564f, ry, 50f, 24f, valStr, 18, Color.white, TextAlignmentOptions.MidlineRight, 13);
        return segs;
    }

    private static TextMeshProUGUI BuildV9StatChip(Transform parent, string name, float x, float y, float w, string label, string val, Color accentCol)
    {
        Image bg = V9Img(parent, name, "20_main_menu/png/chip_stat_blank.png", x, y, w, 26f);
        bg.type = Image.Type.Sliced;
        V9ColorRect(parent, $"{name}_Bar", x + 6f, y + 6f, 5f, 14f, accentCol);
        V9TextBox(parent, $"{name}_Lbl", x + 14f, y, 42f, 26f, label, 11, V9Hex("#9A9AA0"), TextAlignmentOptions.MidlineLeft, 9);
        return V9TextBox(parent, $"{name}_Val", x + 46f, y, w - 52f, 26f, val, 14, Color.white, TextAlignmentOptions.MidlineRight, 10);
    }

    // Settings v9.2: hide faint skulls, shift SettingsPanel right +250 px, showcase selected hero on the left
    private static int ApplyUiKitV9Settings(Transform root)
    {
        Transform settings = Find(root, "07_SettingsScreen");
        if (settings == null) return 0;

        int changes = 0;
        foreach (string skullName in new[] { "BgSkullLeft", "BgSkullRight" })
        {
            Transform sk = settings.Find(skullName);
            if (sk != null && sk.gameObject.activeSelf)
            {
                Undo.RecordObject(sk.gameObject, UndoName);
                sk.gameObject.SetActive(false);
                changes++;
            }
        }

        Transform panel = settings.Find("SettingsPanel");
        if (panel != null)
        {
            RectTransform prt = panel.GetComponent<RectTransform>();
            if (prt != null && prt.anchoredPosition.x < 1050f)
            {
                Undo.RecordObject(prt, UndoName);
                prt.anchoredPosition = new Vector2(prt.anchoredPosition.x + 250f, prt.anchoredPosition.y);
                changes++;
            }
        }

        V9DestroyChildIfExists(settings, "SettingsHeroShowcase");
        GameObject showcase = V9Group("SettingsHeroShowcase", settings);
        Undo.RegisterCreatedObjectUndo(showcase, UndoName);
        if (panel != null) showcase.transform.SetSiblingIndex(panel.GetSiblingIndex());

        V9Img(showcase.transform, "SettingsHeroGlow", "13_rakit_parts/glow_red.png", 380f - 300f, 670f - 300f, 600f, 600f);
        V9Img(showcase.transform, "SettingsHeroShadow", "13_rakit_parts/ellipse_black.png", 370f - 200f, 896f - 24f, 400f, 48f, false, 0.55f);
        Image heroArt = V9Img(showcase.transform, "SettingsHeroArt", "10_game_art_png/hero_run.png", 350f - 372f, 667f - 233f, 744f, 466f, true);
        heroArt.preserveAspect = true;
        changes++;

        return changes;
    }

    // Heroes v9.2: larger hero preview with floor shadow directly under the feet (y = 784)
    private static int ApplyUiKitV9HeroesPreview(Transform root)
    {
        Transform previewPanel = Find(Find(root, "03_HeroesScreen"), "PreviewPanel");
        if (previewPanel == null) return 0;

        int changes = 0;
        Transform artT = previewPanel.Find("PreviewArt");
        if (artT != null)
        {
            RectTransform rt = artT.GetComponent<RectTransform>();
            Vector2 wantPos = new Vector2(279f, -621f);
            Vector2 wantSize = new Vector2(372f * 1.40f, 233f * 1.40f);
            if (rt != null && ((rt.anchoredPosition - wantPos).sqrMagnitude > 1f || (rt.sizeDelta - wantSize).sqrMagnitude > 1f))
            {
                Undo.RecordObject(rt, UndoName);
                rt.anchoredPosition = wantPos;
                rt.sizeDelta = wantSize;
                changes++;
            }
        }

        Transform shadowT = previewPanel.Find("FloorShadow");
        if (shadowT != null)
        {
            RectTransform rt = shadowT.GetComponent<RectTransform>();
            Vector2 wantPos = new Vector2(295f, -780f);
            Vector2 wantSize = new Vector2(290f, 38f);
            if (rt != null && ((rt.anchoredPosition - wantPos).sqrMagnitude > 1f || (rt.sizeDelta - wantSize).sqrMagnitude > 1f))
            {
                Undo.RecordObject(rt, UndoName);
                rt.anchoredPosition = wantPos;
                rt.sizeDelta = wantSize;
                changes++;
            }
        }
        return changes;
    }

    // ---- UI Kit v9.2 Editor Helpers ----
    private static Sprite V9Sprite(string relPath) => AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + relPath);

    private static Color V9Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }

    private static void V9DestroyChildIfExists(Transform parent, string name)
    {
        Transform existing = parent.Find(name);
        if (existing != null) Undo.DestroyObjectImmediate(existing.gameObject);
    }

    private static void V9Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x + w * 0.5f, -(y + h * 0.5f));
    }

    private static GameObject V9Group(string name, Transform parent)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        V9Place(obj.GetComponent<RectTransform>(), 0f, 0f, 1920f, 1080f);
        return obj;
    }

    private static GameObject V9LocalGroup(string name, Transform parent, float w, float h)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        V9Place(obj.GetComponent<RectTransform>(), 0f, 0f, w, h);
        return obj;
    }

    private static Image V9ColorRect(Transform parent, string name, float x, float y, float w, float h, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        V9Place(obj.GetComponent<RectTransform>(), x, y, w, h);
        Image img = obj.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private static Image V9Img(Transform parent, string name, string relPath, float x, float y, float w, float h, bool flip = false, float alpha = 1f)
    {
        return V9ImgSp(parent, name, V9Sprite(relPath), x, y, w, h, flip, alpha);
    }

    private static Image V9ImgSp(Transform parent, string name, Sprite sp, float x, float y, float w, float h, bool flip = false, float alpha = 1f)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        V9Place(rt, x, y, w, h);
        if (flip) rt.localScale = new Vector3(-1f, 1f, 1f);
        Image img = obj.GetComponent<Image>();
        img.sprite = sp;
        img.type = Image.Type.Simple;
        img.color = new Color(1f, 1f, 1f, alpha);
        img.raycastTarget = false;
        return img;
    }

    private static Image V9FitImg(Transform parent, string name, Sprite sp, float cx, float cy, float maxW, float maxH)
    {
        float k = sp != null ? Mathf.Min(maxW / sp.rect.width, maxH / sp.rect.height) : 1f;
        float w = sp != null ? sp.rect.width * k : maxW;
        float h = sp != null ? sp.rect.height * k : maxH;
        return V9ImgSp(parent, name, sp, cx - w * 0.5f, cy - h * 0.5f, w, h);
    }

    private static Button V9SpriteBtn(Transform parent, string name, Sprite sp, float x, float y, float w, float h, UnityAction onClick, out Image img)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        V9Place(obj.GetComponent<RectTransform>(), x, y, w, h);
        img = obj.GetComponent<Image>();
        img.sprite = sp;
        img.raycastTarget = true;
        Button btn = obj.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.ColorTint;
        if (onClick != null) UnityEventTools.AddPersistentListener(btn.onClick, onClick);
        return btn;
    }

    private static GameObject V9Button(Transform parent, string name, float x, float y, float w, float h, string label, string variant, string sizeKey, int fontSize, UnityAction onClick)
    {
        GameObject btnObj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(OutbreakButton));
        btnObj.transform.SetParent(parent, false);
        V9Place(btnObj.GetComponent<RectTransform>(), x - 4f, y - 4f, w + 8f, h + 14f);

        Sprite normalSp = V9Sprite($"15_button_states/png/btn_{variant}_{sizeKey}_normal_blank.png") ?? V9Sprite($"04_buttons/png/btn_{variant}_{sizeKey}_blank.png");
        Sprite hoverSp = V9Sprite($"15_button_states/png/btn_{variant}_{sizeKey}_hover_blank.png");
        Sprite pressedSp = V9Sprite($"15_button_states/png/btn_{variant}_{sizeKey}_pressed_blank.png");
        Sprite disabledSp = V9Sprite($"15_button_states/png/btn_{variant}_{sizeKey}_disabled_blank.png");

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
        if (onClick != null) UnityEventTools.AddPersistentListener(b.onClick, onClick);

        if (!string.IsNullOrEmpty(label))
        {
            V9BtnLabel(btnObj.transform, "Shadow", label, fontSize, new Color(0f, 0f, 0f, 0.65f), new Vector2(2.5f, 0f));
            V9BtnLabel(btnObj.transform, "Text", label, fontSize, Color.white, new Vector2(0f, 3f));
        }
        return btnObj;
    }

    private static void V9BtnLabel(Transform parent, string name, string text, int fontSize, Color col, Vector2 offset)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = offset;
        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (_v9Font != null) tmp.font = _v9Font;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = col;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.raycastTarget = false;
    }

    private static TextMeshProUGUI V9Text(Transform parent, string name, float x, float yBaseline, string content, int fontSize, Color color, string anchor)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        float cy = yBaseline - fontSize * 0.36f;
        float boxW = 900f, boxH = fontSize * 1.6f;

        TextAlignmentOptions align;
        if (anchor == "middle")
        {
            V9Place(rt, x - boxW * 0.5f, cy - boxH * 0.5f, boxW, boxH);
            align = TextAlignmentOptions.Center;
        }
        else if (anchor == "end")
        {
            V9Place(rt, x - boxW, cy - boxH * 0.5f, boxW, boxH);
            align = TextAlignmentOptions.MidlineRight;
        }
        else
        {
            V9Place(rt, x, cy - boxH * 0.5f, boxW, boxH);
            align = TextAlignmentOptions.MidlineLeft;
        }

        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (_v9Font != null) tmp.font = _v9Font;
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

    private static TextMeshProUGUI[] V9TextPair(Transform parent, string name, float x, float yBaseline, string content, int fontSize, Color color, string anchor)
    {
        var sh = V9Text(parent, $"{name}_Shadow", x + 3f, yBaseline + 4f, content, fontSize, new Color(0f, 0f, 0f, 0.65f), anchor);
        var fg = V9Text(parent, name, x, yBaseline, content, fontSize, color, anchor);
        return new[] { sh, fg };
    }

    private static TextMeshProUGUI V9TextBox(Transform parent, string name, float x, float y, float w, float h, string content, int fontSize, Color color, TextAlignmentOptions align, int minSize)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        V9Place(obj.GetComponent<RectTransform>(), x, y, w, h);
        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (_v9Font != null) tmp.font = _v9Font;
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = color;
        tmp.alignment = align;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = minSize;
        tmp.fontSizeMax = fontSize;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.overflowMode = TextOverflowModes.Ellipsis;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static TextMeshProUGUI[] V9TextPairBox(Transform parent, string name, float x, float y, float w, float h, string content, int fontSize, Color color, TextAlignmentOptions align, int minSize)
    {
        var sh = V9TextBox(parent, $"{name}_Shadow", x + 3f, y + 4f, w, h, content, fontSize, new Color(0f, 0f, 0f, 0.65f), align, minSize);
        var fg = V9TextBox(parent, name, x, y, w, h, content, fontSize, color, align, minSize);
        return new[] { sh, fg };
    }

    // ---- Heroes: ERIKA and HANK become playable ----
    public static readonly string[] HeroSpriteFolders = { "14_sprites/hero", "14_sprites/hero_erika", "14_sprites/hero_hank" };
    public static readonly string[] HeroArtPaths = { "10_game_art_png/hero_run.png", "10_game_art_png/erika_run.png", "10_game_art_png/hank_run.png" };
    private static readonly string[] HeroSlotNames = { "ALEKK", "ERIKA", "HANK" };

    // Frames for one gun: "<hero folder>_<gun>" (e.g. 14_sprites/hero_erika_butcher), played when that gun is equipped.
    // A hero without one for the equipped gun plays its own folder. Same order as OutbreakUIManager's guns.
    public static readonly string[] GunFolderSuffixes = { "lucky", "hazmat", "butcher" };

    // Muzzle point (shoot-frame pixels from the top-left) for frame sets whose gun is not at ALEKK's pistol height.
    // From build_report.json of Downloads\OUTBREAK_sprite_tools\erika_art\build.js (ERIKA's art, 2026-11-19).
    private static readonly Dictionary<string, Vector2> HeroMuzzles = new Dictionary<string, Vector2>
    {
        { "14_sprites/hero_erika", new Vector2(289f, 133f) },         // HAZMAT rifle
        { "14_sprites/hero_erika_butcher", new Vector2(281f, 126.5f) } // BUTCHER shotgun
    };

    public static string HeroGunSpriteFolder(int hero, int gun) => $"{HeroSpriteFolders[hero]}_{GunFolderSuffixes[gun]}";

    public static bool HasHeroGunSprites(int hero, int gun) => AssetDatabase.IsValidFolder(KitPath + HeroGunSpriteFolder(hero, gun));

    // Same row layout as Alekk: 0 idle, 1 walk, 2 shoot, 3 hurt, 4 run, 5 death (6 frames each; 137x131, or 2x and wider)
    public static CharacterSpriteSet LoadHeroSpriteSet(string folder)
    {
        Sprite[] Row(int r)
        {
            var list = new List<Sprite>(6);
            for (int c = 0; c < 6; c++)
            {
                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{KitPath}{folder}/r{r}_c{c}.png");
                if (sp != null) list.Add(sp);
            }
            return list.ToArray();
        }
        HeroMuzzles.TryGetValue(folder, out Vector2 muzzle);
        return new CharacterSpriteSet { idle = Row(0), walk = Row(1), shootOrAttack = Row(2), hurt = Row(3), run = Row(4), death = Row(5), muzzle = muzzle };
    }

    // Index hero * 3 + gun; an empty set where the hero has no frames for that gun
    public static CharacterSpriteSet[] LoadHeroGunSpriteSets()
    {
        var sets = new CharacterSpriteSet[HeroSpriteFolders.Length * GunFolderSuffixes.Length];
        for (int h = 0; h < HeroSpriteFolders.Length; h++)
            for (int g = 0; g < GunFolderSuffixes.Length; g++)
                sets[h * GunFolderSuffixes.Length + g] = HasHeroGunSprites(h, g)
                    ? LoadHeroSpriteSet(HeroGunSpriteFolder(h, g))
                    : new CharacterSpriteSet { idle = new Sprite[0], walk = new Sprite[0], run = new Sprite[0], shootOrAttack = new Sprite[0], hurt = new Sprite[0], death = new Sprite[0] };
        return sets;
    }

    // True if the serialized set array already holds these sets (first idle frame, frame count and muzzle per set)
    private static bool SameSets(SerializedProperty prop, CharacterSpriteSet[] sets)
    {
        if (prop == null || prop.arraySize != sets.Length) return false;
        for (int i = 0; i < sets.Length; i++)
        {
            var el = prop.GetArrayElementAtIndex(i);
            var idle = el.FindPropertyRelative("idle");
            var muzzle = el.FindPropertyRelative("muzzle");
            int want = sets[i].idle.Length;
            if (idle.arraySize != want) return false;
            if (want > 0 && idle.GetArrayElementAtIndex(0).objectReferenceValue != sets[i].idle[0]) return false;
            if (muzzle == null || muzzle.vector2Value != sets[i].muzzle) return false;
        }
        return true;
    }

    // Wires the hero roster (frames + art) and turns the ERIKA / HANK slots into real, selectable heroes.
    // Public so the scene builder runs the same step after a rebuild.
    public static int ApplyHeroRoster(Transform root, OutbreakUIManager uiManager)
    {
        int changes = 0;
        var arts = new Sprite[HeroArtPaths.Length];
        for (int i = 0; i < arts.Length; i++) arts[i] = AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + HeroArtPaths[i]);

        // 1) Gameplay frames per hero, and per hero and gun (ERIKA holds the gun that is equipped)
        var ctrl = root.GetComponentInChildren<OutbreakGameplayController>(true);
        if (ctrl != null)
        {
            var roster = new CharacterSpriteSet[HeroSpriteFolders.Length];
            for (int i = 0; i < roster.Length; i++) roster[i] = LoadHeroSpriteSet(HeroSpriteFolders[i]);
            var gunRoster = LoadHeroGunSpriteSets();
            var so = new SerializedObject(ctrl);
            if (!SameSets(so.FindProperty("heroRoster"), roster))
            {
                Undo.RecordObject(ctrl, UndoName);
                ctrl.SetupHeroRoster(roster);
                EditorUtility.SetDirty(ctrl);
                changes++;
            }
            if (!SameSets(so.FindProperty("heroGunRoster"), gunRoster))
            {
                Undo.RecordObject(ctrl, UndoName);
                ctrl.SetupHeroGunRoster(gunRoster);
                EditorUtility.SetDirty(ctrl);
                changes++;
            }
        }

        // 2) Heroes screen slots: give ERIKA / HANK their art (a copy of ALEKK's slot art, moved down to their row)
        Transform heroesScreen = Find(root, "03_HeroesScreen");
        Transform alekkSlot = FindPrefix(heroesScreen, "Slot_ALEKK_");
        Transform alekkArt = Find(Find(alekkSlot, "UnlockedVisuals"), "SlotArt");
        for (int i = 1; i < HeroSlotNames.Length && alekkArt != null; i++)
        {
            Transform slot = FindPrefix(heroesScreen, $"Slot_{HeroSlotNames[i]}_");
            Transform unlocked = Find(slot, "UnlockedVisuals");
            if (unlocked == null || arts[i] == null) continue;
            Transform art = Find(unlocked, "SlotArt");
            if (art == null)
            {
                GameObject copy = Object.Instantiate(alekkArt.gameObject, unlocked);
                copy.name = "SlotArt";
                Undo.RegisterCreatedObjectUndo(copy, UndoName);
                Vector3 rowOffset = Find(slot, "SlotFrame").position - Find(alekkSlot, "SlotFrame").position;
                copy.transform.position = alekkArt.position + rowOffset;
                art = copy.transform;
                changes++;
            }
            Image img = art.GetComponent<Image>();
            if (img != null && img.sprite != arts[i])
            {
                Undo.RecordObject(img, UndoName);
                img.sprite = arts[i];
                changes++;
            }
        }

        // 3) The Heroes action button selects the previewed hero
        Transform actionT = Find(heroesScreen, "Btn_SELECTED");
        Button action = actionT != null ? actionT.GetComponent<Button>() : null;
        if (action != null && !HasListener(action, nameof(OutbreakUIManager.OnHeroActionButton)))
        {
            Undo.RecordObject(action, UndoName);
            UnityEventTools.AddPersistentListener(action.onClick, uiManager.OnHeroActionButton);
            changes++;
        }

        // 4) Hero art + names outside the Heroes screen follow the selected hero
        //    (skip per-hero catalog/guide icons inside V13_PopupsRoot except the live ProfileHeroArt banner)
        Transform v13Popups = Find(root, "V13_PopupsRoot");
        var displays = new List<Image>();
        foreach (var img in root.GetComponentsInChildren<Image>(true))
        {
            if (img.sprite == null || System.Array.IndexOf(arts, img.sprite) < 0) continue;
            if (heroesScreen != null && img.transform.IsChildOf(heroesScreen)) continue;
            if (v13Popups != null && img.transform.IsChildOf(v13Popups) && img.name != "ProfileHeroArt") continue;
            displays.Add(img);
        }
        // The mission loading tile's name label and its shadow (HeroTileName, HeroTileName_Shadow) are siblings of the
        // HeroTile frame, not children of it (OutbreakSceneBuilder.BuildLoadoutTile), so search the tile's parent.
        var names = new List<TextMeshProUGUI>();
        Transform heroTile = Find(root, "HeroTile");
        if (heroTile != null && heroTile.parent != null)
        {
            foreach (var tmp in heroTile.parent.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (tmp.name.StartsWith("HeroTileName")) names.Add(tmp);
            }
        }
        var uiSo = new SerializedObject(uiManager);
        var artProp = uiSo.FindProperty("heroArtSprites");
        var dispProp = uiSo.FindProperty("heroDisplayImages");
        var nameProp = uiSo.FindProperty("heroDisplayNameTexts");
        bool uiSame = artProp.arraySize == arts.Length && dispProp.arraySize == displays.Count && nameProp.arraySize == names.Count;
        for (int i = 0; uiSame && i < arts.Length; i++) uiSame = artProp.GetArrayElementAtIndex(i).objectReferenceValue == arts[i];
        for (int i = 0; uiSame && i < displays.Count; i++) uiSame = dispProp.GetArrayElementAtIndex(i).objectReferenceValue == displays[i];
        for (int i = 0; uiSame && i < names.Count; i++) uiSame = nameProp.GetArrayElementAtIndex(i).objectReferenceValue == names[i];
        if (!uiSame)
        {
            Undo.RecordObject(uiManager, UndoName);
            uiManager.AssignHeroRoster(arts, displays.ToArray(), names.ToArray());
            EditorUtility.SetDirty(uiManager);
            changes++;
        }
        Debug.Log($"[OutbreakUI] Hero roster: {displays.Count} hero display images, {names.Count} hero name texts, {changes} changes.");
        uiManager.RefreshHeroesUI();
        return changes;
    }

    private static Transform FindPrefix(Transform root, string prefix)
    {
        if (root == null) return null;
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name.StartsWith(prefix)) return t;
        }
        return null;
    }

    private static bool HasListener(Button button, string methodName)
    {
        for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
        {
            if (button.onClick.GetPersistentMethodName(i) == methodName) return true;
        }
        return false;
    }

    private static Transform Find(Transform root, string name)
    {
        if (root == null) return null;
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == name) return t;
        }
        return null;
    }

    private static int Rename(Transform t, string newName)
    {
        if (t.name == newName) return 0;
        Undo.RecordObject(t.gameObject, UndoName);
        t.name = newName;
        return 1;
    }
}
