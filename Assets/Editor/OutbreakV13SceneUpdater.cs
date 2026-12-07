using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using Outbreak.UI;

/// <summary>
/// Idempotent editor updater that applies OUTBREAK UI Kit v13 to the open OutbreakUIScene without rebuilding it:
///   1. Removes the header "?" button across all screens and shifts the OUTBREAK logo left (x = 40).
///   2. Settings screen: hides the ABOUT tab (moved to Profile) and keeps SETTINGS centered cleanly.
///   3. Main Menu: hides v9.2 carousel & old detail card, exposes the clean open map + 5 pins (Mission 1 moved up 88 px),
///      and builds the v13 Lobby (PROFILE + 2x3 tiles: HEROES/GUNS/DAILY/SHOP/GUIDE/BATTLEPASS + Loadout Hotbar + Star Bar + PLAY).
///   4. Builds all 5 interactive v13 popups (Select Mission, Daily Reward, Profile + Bg Picker + About Team,
///      Survival Guide with 9 views & real gameplay data/controls, and Battlepass Coming Soon).
/// </summary>
public static class OutbreakV13SceneUpdater
{
    private const string Kit = "Assets/UI/OutbreakUI/";
    private const string UndoName = "Outbreak UI Kit v13 Update";

    private static readonly Color ColInk = new Color(0.043f, 0.043f, 0.043f, 1f);
    private static readonly Color ColGold = new Color(1f, 0.824f, 0.102f, 1f);
    private static readonly Color ColHazard = new Color(0.949f, 0.761f, 0f, 1f);
    private static readonly Color ColGreen = new Color(0.545f, 0.878f, 0.306f, 1f);
    private static readonly Color ColToxic = new Color(0.353f, 0.627f, 0f, 1f);
    private static readonly Color ColDarah = new Color(0.702f, 0f, 0f, 1f);
    private static readonly Color ColDarkBox = new Color(0.078f, 0.078f, 0.086f, 1f);
    private static readonly Color ColWell = new Color(0.063f, 0.063f, 0.071f, 1f);
    private static readonly Color ColMuted = new Color(0.604f, 0.604f, 0.627f, 1f);
    private static readonly Color ColBody = new Color(0.902f, 0.882f, 0.839f, 1f);
    private static readonly Color ColSoft = new Color(0.788f, 0.765f, 0.710f, 1f);
    private static readonly Color ColSegOff = new Color(0.20f, 0.20f, 0.22f, 1f);

    private static readonly Color[] MissionColors =
    {
        Color.white,
        new Color(1f, 0.796f, 0.420f, 1f),
        new Color(0.659f, 0.902f, 0.204f, 1f),
        new Color(0.698f, 0.400f, 0.949f, 1f),
        new Color(0.435f, 0.776f, 1f, 1f),
        new Color(1f, 0.353f, 0.353f, 1f)
    };

    private static readonly string[] MissionDiffs = { "", "EASY", "NORMAL", "HARD", "EXPERT", "NIGHTMARE" };
    private static readonly string[] MissionPinIcons = { "", "10_game_art_png/w_knife.png", "10_game_art_png/w_rifle.png", "10_game_art_png/w_katana.png", "10_game_art_png/w_scythe.png", "10_game_art_png/w_skull.png" };
    private static readonly string[] MissionGuideObjs = { "", "KILL 20 ZOMBIE", "SURVIVE 150 SEC", "DEFEND BARRICADE", "SURVIVE TOXIC FOG", "SLAY MUTANT BOSS" };
    private static readonly string[] MissionGuideTimes = { "", "90 SEC", "150 SEC", "180 SEC", "240 SEC", "300 SEC" };
    private static readonly string[] MissionGuideRewards = { "", "+100", "+300", "+650", "+1400", "+3000" };

    private static TMP_FontAsset _font;

    public static int Apply(Transform root, OutbreakUIManager uiManager)
    {
        _font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        int changes = 0;

        changes += UpdateHeaders(root);
        changes += UpdateSettingsScreen(root);
        changes += UpdateMainMenuV13(root, uiManager);

        return changes;
    }

    // 1) Remove "?" help button from every Header_Modular and shift LogoHead left to x = 40
    private static int UpdateHeaders(Transform root)
    {
        int changes = 0;
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name != "Header_Modular") continue;
            Transform help = t.Find("Btn_Help");
            if (help != null && help.gameObject.activeSelf)
            {
                Undo.RecordObject(help.gameObject, UndoName);
                help.gameObject.SetActive(false);
                changes++;
            }
            Transform logo = t.Find("LogoHead");
            if (logo != null)
            {
                RectTransform rt = logo.GetComponent<RectTransform>();
                float targetX = 40f + rt.sizeDelta.x * 0.5f;
                if (rt != null && Mathf.Abs(rt.anchoredPosition.x - targetX) > 2f)
                {
                    Undo.RecordObject(rt, UndoName);
                    rt.anchoredPosition = new Vector2(targetX, rt.anchoredPosition.y);
                    changes++;
                }
            }
        }
        return changes;
    }

    // 2) Settings screen: hide ABOUT tab (now inside Profile -> About), restore centered SettingsPanel (v13 layer_setting)
    private static int UpdateSettingsScreen(Transform root)
    {
        Transform settings = Find(root, "07_SettingsScreen");
        if (settings == null) return 0;
        int changes = 0;

        Transform tabs = settings.Find("Tabs_Modular");
        if (tabs != null)
        {
            foreach (string nm in new[] { "Tab_ABOUT", "TabLbl_ABOUT", "TabLbl_ABOUT_Shadow" })
            {
                Transform tab = tabs.Find(nm);
                if (tab != null && tab.gameObject.activeSelf)
                {
                    Undo.RecordObject(tab.gameObject, UndoName);
                    tab.gameObject.SetActive(false);
                    changes++;
                }
            }
        }

        // Restore centered panel & faint skulls matching v13 layer_setting.png
        Transform heroShowcase = settings.Find("SettingsHeroShowcase");
        if (heroShowcase != null)
        {
            Undo.DestroyObjectImmediate(heroShowcase.gameObject);
            changes++;
        }
        foreach (string skName in new[] { "BgSkullLeft", "BgSkullRight" })
        {
            Transform sk = settings.Find(skName);
            if (sk != null && !sk.gameObject.activeSelf)
            {
                Undo.RecordObject(sk.gameObject, UndoName);
                sk.gameObject.SetActive(true);
                changes++;
            }
        }
        Transform panel = settings.Find("SettingsPanel");
        if (panel != null)
        {
            RectTransform prt = panel.GetComponent<RectTransform>();
            if (prt != null && prt.anchoredPosition.x > 1050f)
            {
                Undo.RecordObject(prt, UndoName);
                prt.anchoredPosition = new Vector2(960f, prt.anchoredPosition.y);
                changes++;
            }
        }
        return changes;
    }

    // 3) Main Menu v13 Lobby + 5 Popups
    private static int UpdateMainMenuV13(Transform root, OutbreakUIManager uiManager)
    {
        Transform menu = Find(root, "02_MainMenu");
        if (menu == null) return 0;
        int changes = 0;

        // Hide v9.2 Carousel so the v13 open map + left tiles + hotbar + PLAY show cleanly
        Transform v9Carousel = menu.Find("MainMenuCarouselView");
        if (v9Carousel != null && v9Carousel.gameObject.activeSelf)
        {
            Undo.RecordObject(v9Carousel.gameObject, UndoName);
            v9Carousel.gameObject.SetActive(false);
            changes++;
        }

        Transform mapView = menu.Find("MainMenuMapView");
        if (mapView != null)
        {
            if (!mapView.gameObject.activeSelf)
            {
                Undo.RecordObject(mapView.gameObject, UndoName);
                mapView.gameObject.SetActive(true);
                changes++;
            }
            // Hide legacy MissionDetailCard + v9.2 map title & back button
            foreach (string hideName in new[] { "MissionDetailCard", "MapHeaderGroup", "Btn_MapBack" })
            {
                Transform h = mapView.Find(hideName);
                if (h != null && h.gameObject.activeSelf)
                {
                    Undo.RecordObject(h.gameObject, UndoName);
                    h.gameObject.SetActive(false);
                    changes++;
                }
            }
        }

        // Attach or reuse OutbreakMenuV13Controller on 02_MainMenu
        var ctrl = menu.GetComponent<OutbreakMenuV13Controller>();
        if (ctrl == null)
        {
            ctrl = Undo.AddComponent<OutbreakMenuV13Controller>(menu.gameObject);
            changes++;
        }

        // Move Pin_Mission_1_EASY up 88 px (from y=810 -> y=722) so its stars stay clear of the bottom Loadout Hotbar
        Transform pinsRoot = Find(menu, "MissionPins");
        if (pinsRoot != null)
        {
            Transform pin1 = FindPrefix(pinsRoot, "Pin_Mission_1_");
            Transform hex1 = pin1 != null ? pin1.Find("PinHex") : null;
            if (hex1 != null)
            {
                RectTransform hexRt = hex1.GetComponent<RectTransform>();
                if (hexRt != null && hexRt.anchoredPosition.y < -770f)
                {
                    foreach (Transform ch in pin1)
                    {
                        RectTransform rt = ch.GetComponent<RectTransform>();
                        if (rt == null) continue;
                        Undo.RecordObject(rt, UndoName);
                        rt.anchoredPosition += new Vector2(14f, 88f);
                    }
                    changes++;
                }
            }

            // Rewire mission pins so tapping any pin opens the v13 Select Mission Popup on that mission
            UnityAction[] openPinActions =
            {
                null,
                ctrl.OpenMissionSelect1,
                ctrl.OpenMissionSelect2,
                ctrl.OpenMissionSelect3,
                ctrl.OpenMissionSelect4,
                ctrl.OpenMissionSelect5
            };
            for (int n = 1; n <= 5; n++)
            {
                Transform pin = FindPrefix(pinsRoot, $"Pin_Mission_{n}_");
                if (pin == null) continue;
                foreach (string btnName in new[] { "PinHex", "PinPlate" })
                {
                    Transform bt = pin.Find(btnName);
                    Button b = bt != null ? bt.GetComponent<Button>() : null;
                    if (b == null) continue;
                    Undo.RecordObject(b, UndoName);
                    while (b.onClick.GetPersistentEventCount() > 0) UnityEventTools.RemovePersistentListener(b.onClick, 0);
                    UnityEventTools.AddPersistentListener(b.onClick, openPinActions[n]);
                }
            }
            changes++;
        }

        // Rebuild V13_LobbyRoot and V13_PopupsRoot cleanly (100% idempotent)
        DestroyChildIfExists(menu, "V13_LobbyRoot");
        DestroyChildIfExists(menu, "V13_PopupsRoot");

        GameObject lobbyRoot = Group("V13_LobbyRoot", menu);
        Undo.RegisterCreatedObjectUndo(lobbyRoot, UndoName);

        // Keep Header_Modular above V13_LobbyRoot, and V13_PopupsRoot above Header_Modular (so popups dim header cleanly)
        Transform header = menu.Find("Header_Modular");
        if (header != null) header.SetAsLastSibling();

        GameObject popupsRoot = Group("V13_PopupsRoot", menu);
        Undo.RegisterCreatedObjectUndo(popupsRoot, UndoName);
        popupsRoot.transform.SetAsLastSibling();

        var so = new SerializedObject(ctrl);
        so.FindProperty("uiManager").objectReferenceValue = uiManager;

        // Assign shared sprites
        so.FindProperty("starFilledSprite").objectReferenceValue = Sp("06_icons_ui/png/star_filled.png");
        so.FindProperty("starEmptySprite").objectReferenceValue = Sp("06_icons_ui/png/star_empty.png");
        so.FindProperty("mapCitySprite").objectReferenceValue = Sp("02_background/bg_game.jpg");
        so.FindProperty("mapDuskSprite").objectReferenceValue = Sp("02_background/bg_game2.jpg");
        SetSpriteArray(so, "pinHexUnlockedSprites", new[]
        {
            "13_rakit_parts/pin_hex_1.png", "13_rakit_parts/pin_hex_2.png", "13_rakit_parts/pin_hex_3.png",
            "13_rakit_parts/pin_hex_4.png", "13_rakit_parts/pin_hex_5.png"
        });
        so.FindProperty("pinHexLockedSprite").objectReferenceValue = Sp("13_rakit_parts/pin_hex_locked.png");
        SetSpriteArray(so, "diffStampSprites", new[]
        {
            "20_main_menu/png/tag_kesulitan_easy_blank.png",
            "20_main_menu/png/tag_kesulitan_normal_blank.png",
            "20_main_menu/png/tag_kesulitan_hard_blank.png",
            "20_main_menu/png/tag_kesulitan_expert_blank.png",
            "20_main_menu/png/tag_kesulitan_nightmare_blank.png"
        });
        SetSpriteArray(so, "gunSilhouetteSprites", new[]
        {
            "17_senjata/png/sil_lucky.png", "17_senjata/png/sil_hazmat.png", "17_senjata/png/sil_butcher.png"
        });
        so.FindProperty("btnGreenNormalSprite").objectReferenceValue = Sp("15_button_states/png/btn_green_L_normal_blank.png");
        so.FindProperty("btnDarkDisabledSprite").objectReferenceValue = Sp("15_button_states/png/btn_dark_L_disabled_blank.png");
        so.FindProperty("tabActiveSprite").objectReferenceValue = Sp("04_buttons/png/tab_active_blank.png");
        so.FindProperty("tabInactiveSprite").objectReferenceValue = Sp("04_buttons/png/tab_inactive_blank.png");

        // Build Lobby + all 5 Popups
        BuildLobby(lobbyRoot.transform, uiManager, ctrl, so);

        Image dimmer = ColorRect(popupsRoot.transform, "PopupDimmer", 0f, 0f, 1920f, 1080f, new Color(0f, 0f, 0f, 0.66f));
        dimmer.raycastTarget = true;
        dimmer.gameObject.SetActive(false);
        so.FindProperty("popupDimmer").objectReferenceValue = dimmer.gameObject;

        BuildMissionSelectPopup(popupsRoot.transform, ctrl, so);
        BuildDailyPopup(popupsRoot.transform, ctrl, so);
        BuildProfilePopup(popupsRoot.transform, uiManager, ctrl, so);
        BuildGuidePopup(popupsRoot.transform, ctrl, so);
        BuildBattlepassPopup(popupsRoot.transform, ctrl, so);

        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(ctrl);

        Undo.RecordObject(uiManager, UndoName);
        uiManager.AssignMenuV13(ctrl);
        EditorUtility.SetDirty(uiManager);
        changes++;

        ctrl.OnEnterMainMenu();
        return changes;
    }

    // ===================== BUILD: V13 LOBBY =====================

    private static void BuildLobby(Transform parent, OutbreakUIManager uiManager, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        // --- Left Column: PROFILE (340x112) + 2x3 Tile Grid (158x158) ---
        GameObject left = Group("MenuLeftV13", parent);
        float lx = 52f, ly = 166f, ts = 158f, tgx = 24f, tgy = 34f, profW = ts * 2f + tgx, profH = 112f;

        // PROFILE button
        GameObject profBtn = SpriteBtn(left.transform, "Btn_ProfileV13", Sp("05_panels_cards/png/menu_profile_button_blank.png"), lx - 6f, ly - 6f, profW + 24f, profH + 24f, ctrl.OpenProfileOverview);
        // Survivor Skull Emblem avatar cleanly covering the baked hero inside the left octagonal frame
        Img(profBtn.transform, "ProfileAvatar", "16_popups/png/profile_avatar_emblem.png", 33f, 28f, 65f, 62f);
        TextPairBox(profBtn.transform, "ProfileLabel", 122f, 24f, 210f, 44f, "PROFILE", 36, Color.white, TextAlignmentOptions.MidlineLeft, 22);
        // Cover baked "★ 5 / 15" in menu_profile_button_blank.png so only live star counter renders
        ColorRect(profBtn.transform, "ProfileStarsCover", 120f, 68f, 114f, 36f, new Color(0.125f, 0.125f, 0.137f, 1f));
        Image pStar = Img(profBtn.transform, "ProfileStarIcon", "06_icons_ui/png/star_filled.png", 124f, 70f, 24f, 24f);
        pStar.preserveAspect = true;
        TextMeshProUGUI profStarsTxt = TextBox(profBtn.transform, "ProfileStarsVal", 154f, 68f, 160f, 28f, "0 / 15", 22, ColGold, TextAlignmentOptions.MidlineLeft, 16);
        so.FindProperty("profileBtnStarsText").objectReferenceValue = profStarsTxt;
        Keycap(left.transform, "Key_P", lx - 12f, ly - 14f, 44f, 42f, "P", 24);

        float gy = ly + profH + tgy;
        float ColX(int c) => lx + c * (ts + tgx);
        float RowY(int r) => gy + r * (ts + tgy);

        // (0,0) HEROES (red, H) — uses hero_run.png flipped so ApplyHeroRoster keeps it synced!
        GameObject tHeroes = BuildMenuTile(left.transform, "Tile_HEROES", ColX(0), RowY(0), ts, "red", "HEROES", "H", 28, uiManager.NavToHeroes);
        Image hArt = Img(tHeroes.transform, "TileHeroArt", "10_game_art_png/hero_run.png", 16f, 18f, ts - 12f, 96f, true);
        hArt.preserveAspect = true;

        // (1,0) GUNS (red, G)
        GameObject tGuns = BuildMenuTile(left.transform, "Tile_GUNS", ColX(1), RowY(0), ts, "red", "GUNS", "G", 28, uiManager.NavToGuns);
        Image gArt = FitImg(tGuns.transform, "TileGunArt", Sp("17_senjata/png/gun_lucky.png"), (ts + 22f) * 0.5f, 74f, 122f, 76f);
        so.FindProperty("tileGunArt").objectReferenceValue = gArt;

        // (0,1) DAILY (green, R, military supply crate + red "!" badge)
        GameObject tDaily = BuildMenuTile(left.transform, "Tile_DAILY", ColX(0), RowY(1), ts, "green", "DAILY", "R", 28, ctrl.OpenDailyPopup);
        Image dArt = Img(tDaily.transform, "TileDailyArt", "06_icons_ui/png/art_daily_supply_crate.png", (ts + 22f) * 0.5f - 48f, 22f, 96f, 96f);
        dArt.preserveAspect = true;
        GameObject dailyBadge = Group("TileDailyAlertBadge", left.transform);
        Img(dailyBadge.transform, "Dot", "13_rakit_parts/badge_red_20.png", ColX(0) + ts - 22f, RowY(1) - 14f, 40f, 40f);
        TextBox(dailyBadge.transform, "Excl", ColX(0) + ts - 22f, RowY(1) - 14f, 40f, 40f, "!", 24, Color.white, TextAlignmentOptions.Center, 18);
        so.FindProperty("tileDailyAlertBadge").objectReferenceValue = dailyBadge;

        // (1,1) SHOP (yellow, B) — big bold medkit + ammo matching menu_tile_shop_158.png (compensating 260x200 sprite padding)
        GameObject tShop = BuildMenuTile(left.transform, "Tile_SHOP", ColX(1), RowY(1), ts, "yellow", "SHOP", "B", 28, uiManager.NavToShop);
        Img(tShop.transform, "TileShopShadow", "13_rakit_parts/ellipse_black.png", 20f, 96f, 140f, 24f, false, 0.55f);
        Image sAmmo = Img(tShop.transform, "TileShopAmmo", "13_shop_komponen/png/artitem_ammo_x1.png", 60f, 14f, 126f, 98f);
        sAmmo.preserveAspect = true;
        Image sMed = Img(tShop.transform, "TileShopMedkit", "13_shop_komponen/png/artitem_medkit_x1.png", -8f, 20f, 144f, 112f);
        sMed.preserveAspect = true;

        // (0,2) GUIDE (blue, F1)
        GameObject tGuide = BuildMenuTile(left.transform, "Tile_GUIDE", ColX(0), RowY(2), ts, "blue", "GUIDE", "F1", 28, ctrl.OpenGuideHome);
        Image gdArt = Img(tGuide.transform, "TileGuideArt", "06_icons_ui/png/art_guide_book.png", (ts + 22f) * 0.5f - 46f, 24f, 92f, 92f);
        gdArt.preserveAspect = true;

        // (1,2) BATTLE PASS (dark dimmed + SOON tag)
        GameObject tPass = BuildMenuTile(left.transform, "Tile_BATTLEPASS", ColX(1), RowY(2), ts, "dark", "BATTLE\nPASS", null, 22, ctrl.OpenBattlepassPopup, true);
        Image bpArt = Img(tPass.transform, "TilePassArt", "06_icons_ui/png/art_battlepass_badge.png", (ts + 22f) * 0.5f - 39f, 22f, 78f, 78f, false, 0.48f);
        bpArt.preserveAspect = true;
        // Yellow SOON tag top-right
        TagBox(left.transform, "Tag_SOON", ColX(1) + ts - 74f, RowY(2) - 12f, 82f, 30f, "SOON", "yellow", 16);

        // --- Bottom Center: 4 Loadout Hotbar Slots + Star Progress Bar ---
        GameObject bot = Group("BottomCenterV13", parent);
        float sw = 136f, sh = 118f, sgap = 22f;
        float x0 = 960f - (4f * sw + 3f * sgap) * 0.5f;
        float sy = 904f;

        // Slot 0: HERO (hero_run.png flipped -> synced by ApplyHeroRoster!)
        GameObject s0 = BuildHotbarSlot(bot.transform, "Slot_Hero", x0, sy, sw, sh, "HERO", true, "ALEKK", uiManager.NavToHeroes, out TextMeshProUGUI hbHeroNm);
        Image hbHeroArt = Img(s0.transform, "HotbarHeroArt", "10_game_art_png/hero_run.png", 14f, 16f, sw - 12f, 68f, true);
        hbHeroArt.preserveAspect = true;
        so.FindProperty("hotbarHeroNameText").objectReferenceValue = hbHeroNm;

        // Slot 1: GUN
        GameObject s1 = BuildHotbarSlot(bot.transform, "Slot_Gun", x0 + (sw + sgap), sy, sw, sh, "GUN", true, "LUCKY", uiManager.NavToGuns, out TextMeshProUGUI hbGunNm);
        Image hbGunArt = FitImg(s1.transform, "HotbarGunArt", Sp("17_senjata/png/gun_lucky.png"), (sw + 20f) * 0.5f, 54f, 108f, 56f);
        so.FindProperty("hotbarGunArt").objectReferenceValue = hbGunArt;
        so.FindProperty("hotbarGunNameText").objectReferenceValue = hbGunNm;

        // Slot 2: MEDKIT (E)
        GameObject s2 = BuildHotbarSlot(bot.transform, "Slot_Medkit", x0 + 2f * (sw + sgap), sy, sw, sh, "ITEM", false, "MEDKIT", uiManager.NavToShop, out _);
        Image hbMedArt = Img(s2.transform, "HotbarMedArt", "13_shop_komponen/png/artitem_medkit_x1.png", (sw + 20f) * 0.5f - 34f, 18f, 68f, 68f);
        hbMedArt.preserveAspect = true;
        Img(bot.transform, "MedCountDot", "13_rakit_parts/badge_red_20.png", x0 + 2f * (sw + sgap) + sw - 22f, sy - 10f, 36f, 36f);
        so.FindProperty("hotbarMedkitCountText").objectReferenceValue = TextBox(bot.transform, "MedCountTxt", x0 + 2f * (sw + sgap) + sw - 22f, sy - 10f, 36f, 36f, "2", 20, Color.white, TextAlignmentOptions.Center, 14);
        Keycap(bot.transform, "HotbarKey_E", x0 + 2f * (sw + sgap) + sw - 28f, sy + sh - 26f, 36f, 34f, "E", 19);

        // Slot 3: AMMO (Q)
        GameObject s3 = BuildHotbarSlot(bot.transform, "Slot_Ammo", x0 + 3f * (sw + sgap), sy, sw, sh, "ITEM", false, "AMMO", uiManager.NavToShop, out _);
        Image hbAmmoArt = Img(s3.transform, "HotbarAmmoArt", "13_shop_komponen/png/artitem_ammo_x1.png", (sw + 20f) * 0.5f - 34f, 18f, 68f, 68f);
        hbAmmoArt.preserveAspect = true;
        Img(bot.transform, "AmmoCountDot", "13_rakit_parts/badge_red_20.png", x0 + 3f * (sw + sgap) + sw - 22f, sy - 10f, 36f, 36f);
        so.FindProperty("hotbarAmmoCountText").objectReferenceValue = TextBox(bot.transform, "AmmoCountTxt", x0 + 3f * (sw + sgap) + sw - 22f, sy - 10f, 36f, 36f, "1", 20, Color.white, TextAlignmentOptions.Center, 14);
        Keycap(bot.transform, "HotbarKey_Q", x0 + 3f * (sw + sgap) + sw - 28f, sy + sh - 26f, 36f, 34f, "Q", 19);

        // Total Star Progress Bar (560, 1034, 800x36)
        Image sbEmpty = Img(bot.transform, "StarBarEmpty", "05_panels_cards/png/star_bar_empty.png", 554f, 1030f, 812f, 44f);
        sbEmpty.type = Image.Type.Sliced;
        Image sbFull = Img(bot.transform, "StarBarFull", "05_panels_cards/png/star_bar_full.png", 554f, 1030f, 812f, 44f);
        sbFull.type = Image.Type.Filled;
        sbFull.fillMethod = Image.FillMethod.Horizontal;
        sbFull.fillOrigin = (int)Image.OriginHorizontal.Left;
        sbFull.fillAmount = 0f;
        so.FindProperty("starBarFillImage").objectReferenceValue = sbFull;
        Image sbStar = Img(bot.transform, "StarBarIcon", "06_icons_ui/png/star_filled.png", 910f, 1037f, 26f, 26f);
        sbStar.preserveAspect = true;
        so.FindProperty("starBarText").objectReferenceValue = TextBox(bot.transform, "StarBarVal", 942f, 1034f, 140f, 32f, "0 / 15", 22, Color.white, TextAlignmentOptions.MidlineLeft, 16);

        // --- Bottom Right: Mission Plate + Big Green PLAY Button (1494, 884, 380x112) ---
        GameObject playGrp = Group("PlayButtonV13", parent);
        float px = 1494f, py = 884f, pw = 380f, ph = 112f;

        ColorRect(playGrp.transform, "PlayPlateOutline", px - 3f, py - 52f, 286f, 46f, ColInk);
        ColorRect(playGrp.transform, "PlayPlateBg", px, py - 49f, 280f, 40f, ColDarkBox);
        Image pBar = ColorRect(playGrp.transform, "PlayPlateBar", px, py - 49f, 8f, 40f, MissionColors[1]);
        so.FindProperty("playPlateColorBar").objectReferenceValue = pBar;
        so.FindProperty("playPlateMissionText").objectReferenceValue = TextBox(playGrp.transform, "PlayPlateMission", px + 18f, py - 49f, 134f, 40f, "MISSION 1", 21, Color.white, TextAlignmentOptions.MidlineLeft, 14);
        so.FindProperty("playPlateDiffText").objectReferenceValue = TextBox(playGrp.transform, "PlayPlateDiff", px + 150f, py - 49f, 118f, 40f, "EASY", 20, MissionColors[1], TextAlignmentOptions.MidlineRight, 13);

        GameObject playBtn = Btn(playGrp.transform, "Btn_PlayV13", px, py, pw, ph, null, "green", "L", 64, ctrl.OpenMissionSelectDefault);
        Image pIcon = Img(playBtn.transform, "PlayIcon", "06_icons_ui/png/uiicon_play.png", 44f, 22f, 64f, 64f);
        pIcon.preserveAspect = true;
        TextPairBox(playBtn.transform, "PlayText", 122f, 14f, 240f, 80f, "PLAY", 62, Color.white, TextAlignmentOptions.MidlineLeft, 40);
    }

    private static GameObject BuildMenuTile(Transform parent, string name, float x, float y, float s, string variant, string label, string hotkey, int fontSize, UnityAction onClick, bool dimmed = false)
    {
        Sprite norm = Sp($"05_panels_cards/png/menu_tile_{variant}_blank.png");
        Sprite hov = Sp($"15_button_states/png/menu_tile_{variant}_hover_blank.png");
        GameObject obj = SpriteBtn(parent, name, norm, x - 6f, y - 6f, s + 22f, s + 22f, onClick);
        if (hov != null)
        {
            Button b = obj.GetComponent<Button>();
            b.transition = Selectable.Transition.SpriteSwap;
            b.spriteState = new SpriteState { highlightedSprite = hov, selectedSprite = hov, pressedSprite = norm, disabledSprite = norm };
        }
        Color lblCol = dimmed ? new Color(0.71f, 0.71f, 0.73f, 1f) : Color.white;
        float lblH = label.Contains("\n") ? 56f : 38f;
        float lblY = s + 22f - lblH - 14f;
        TextPairBox(obj.transform, "TileLabel", 10f, lblY, s + 2f, lblH, label, fontSize, lblCol, TextAlignmentOptions.Center, 16, true);
        if (!string.IsNullOrEmpty(hotkey))
        {
            float kw = hotkey.Length > 1 ? 52f : 44f;
            Keycap(parent, $"Key_{hotkey}", x - 12f, y - 14f, kw, 42f, hotkey, hotkey.Length > 1 ? 20 : 24);
        }
        return obj;
    }

    private static GameObject BuildHotbarSlot(Transform parent, string name, float x, float y, float w, float h, string tagLabel, bool redTag, string itemLabel, UnityAction onClick, out TextMeshProUGUI nameTxt)
    {
        GameObject obj = SpriteBtn(parent, name, Sp("05_panels_cards/png/loadout_slot_blank.png"), x - 6f, y - 6f, w + 20f, h + 20f, onClick);
        // Bottom name plate
        ColorRect(obj.transform, "NamePlate", 14f, h - 26f, w - 16f, 24f, ColWell);
        nameTxt = TextBox(obj.transform, "SlotName", 16f, h - 26f, w - 20f, 24f, itemLabel, 16, redTag ? Color.white : ColSoft, TextAlignmentOptions.Center, 11);
        // Top tag pill
        float tw = tagLabel.Length * 11f + 22f;
        ColorRect(obj.transform, "TagOutline", 12f, -4f, tw + 4f, 24f, ColInk);
        ColorRect(obj.transform, "TagBg", 14f, -2f, tw, 20f, redTag ? ColDarah : new Color(0.22f, 0.22f, 0.24f, 1f));
        TextBox(obj.transform, "TagTxt", 14f, -2f, tw, 20f, tagLabel, 13, Color.white, TextAlignmentOptions.Center, 10);
        return obj;
    }

    private static void Keycap(Transform parent, string name, float x, float y, float w, float h, string key, int sz)
    {
        GameObject g = TagBox(parent, name, x, y, w, h, null, "bone", sz);
        TextBox(g.transform, "KeyTxt", 0f, 0f, w + 8f, h + 6f, key, sz, ColInk, TextAlignmentOptions.Center, 14);
    }

    // ===================== POPUP FRAME HELPER (1620x880 at 150, 112) =====================

    private static GameObject CreateBigPopupFrame(Transform parent, string name, string title, UnityAction onClose)
    {
        GameObject root = Group(name, parent);
        Img(root.transform, "FrameBg", "16_popups/png/popup_mission_frame_blank.png", 140f, 82f, 1660f, 940f);
        TextPairBox(root.transform, "PopupTitle", 192f, 118f, 620f, 66f, title, 42, Color.white, TextAlignmentOptions.MidlineLeft, 26);
        SpriteBtn(root.transform, "Btn_CloseX", Sp("04_buttons/png/btn_close_red.png"), 1696f, 84f, 96f, 106f, onClose);
        root.SetActive(false);
        return root;
    }

    // ===================== POPUP 1: SELECT MISSION =====================

    private static void BuildMissionSelectPopup(Transform parent, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject pop = CreateBigPopupFrame(parent, "Popup_MissionSelect", "SELECT MISSION", ctrl.CloseActivePopup);
        so.FindProperty("missionPopupRoot").objectReferenceValue = pop;

        float lx = 182f, lw = 540f, top = 224f;
        float rx = lx + lw + 34f, rw = 150f + 1620f - 32f - rx; // 982

        UnityAction[] rowClicks = { null, ctrl.SelectMissionRow1, ctrl.SelectMissionRow2, ctrl.SelectMissionRow3, ctrl.SelectMissionRow4, ctrl.SelectMissionRow5 };
        SerializedProperty rowsProp = so.FindProperty("missionRows");
        rowsProp.arraySize = 5;

        for (int i = 0; i < 5; i++)
        {
            int n = i + 1;
            float ry = top + i * 124f;
            GameObject rowObj = new GameObject($"MissionRow_{n}", typeof(RectTransform));
            rowObj.transform.SetParent(pop.transform, false);
            Place(rowObj.GetComponent<RectTransform>(), lx, ry, lw, 110f);

            Image border = ColorRect(rowObj.transform, "Border", -4f, -4f, lw + 8f, 118f, ColInk);
            Image bg = ColorRect(rowObj.transform, "Bg", 0f, 0f, lw, 110f, ColDarkBox);
            bg.raycastTarget = true;
            Button rb = bg.gameObject.AddComponent<Button>();
            rb.transition = Selectable.Transition.None;
            UnityEventTools.AddPersistentListener(rb.onClick, rowClicks[n]);

            // Full-frame masked map thumb with silky smooth horizontal gradient fade (no hard vertical cut!)
            GameObject thumbMask = new GameObject("MapThumbMask", typeof(RectTransform), typeof(RectMask2D));
            thumbMask.transform.SetParent(rowObj.transform, false);
            Place(thumbMask.GetComponent<RectTransform>(), 0f, 0f, lw, 110f);
            float thumbW = lw * 0.72f;
            float thumbH = thumbW * 9f / 16f;
            Image thumbImg = Img(thumbMask.transform, "MapThumb", OutbreakUIManager.IsDuskMission(n) ? "02_background/bg_game2.jpg" : "02_background/bg_game.jpg", lw - thumbW, (110f - thumbH) * 0.5f - 8f, thumbW, thumbH, false, 0.85f);
            Img(thumbMask.transform, "ThumbFade", "16_popups/png/mission_row_fade.png", 0f, 0f, lw, 110f);

            Image accent = ColorRect(rowObj.transform, "AccentBar", 0f, 6f, 8f, 98f, MissionColors[n]);
            Image pinHex = Img(rowObj.transform, "PinHex", $"13_rakit_parts/pin_hex_{n}.png", 26f, 14f, 76f, 84f);
            pinHex.preserveAspect = true;
            Image pinIc = Img(rowObj.transform, "PinIcon", MissionPinIcons[n], 42f, 34f, 44f, 44f);
            pinIc.preserveAspect = true;
            Image pinLk = Img(rowObj.transform, "PinLock", "13_rakit_parts/lock_icon.png", 48f, 34f, 32f, 38f);
            pinLk.gameObject.SetActive(n > 1);

            TextMeshProUGUI titleT = TextBox(rowObj.transform, "Title", 118f, 16f, 240f, 38f, $"MISSION {n}", 28, Color.white, TextAlignmentOptions.MidlineLeft, 20);
            TextMeshProUGUI diffT = TextBox(rowObj.transform, "Diff", 118f, 56f, 140f, 28f, MissionDiffs[n], 18, MissionColors[n], TextAlignmentOptions.MidlineLeft, 13);
            TextMeshProUGUI mapT = TextBox(rowObj.transform, "MapLbl", 246f, 56f, 110f, 28f, OutbreakUIManager.IsDuskMission(n) ? "•  MAP 2" : "•  MAP 1", 17, ColMuted, TextAlignmentOptions.MidlineLeft, 12);

            GameObject stGrp = LocalGroup("Stars", rowObj.transform, lw, 110f);
            var stImgs = new Image[3];
            for (int s = 0; s < 3; s++)
            {
                stImgs[s] = Img(stGrp.transform, $"Star_{s + 1}", "06_icons_ui/png/star_empty.png", lw - 108f + s * 30f, 20f, 26f, 26f);
                stImgs[s].preserveAspect = true;
            }
            stGrp.SetActive(false);

            GameObject nextTag = TagBox(rowObj.transform, "TagNext", lw - 106f, 16f, 86f, 28f, "NEXT", "yellow", 16);
            nextTag.SetActive(n == 1);

            Image lockIc = Img(rowObj.transform, "LockIcon", "13_rakit_parts/lock_icon.png", lw - 52f, 16f, 28f, 34f);
            lockIc.gameObject.SetActive(n > 1);

            TextMeshProUGUI statusT = TextBox(rowObj.transform, "Status", lw - 140f, 62f, 120f, 28f, n == 1 ? "OPEN" : "LOCKED", 17, n == 1 ? ColGold : new Color(1f, 0.35f, 0.35f, 1f), TextAlignmentOptions.MidlineRight, 12);

            SerializedProperty el = rowsProp.GetArrayElementAtIndex(i);
            el.FindPropertyRelative("missionNumber").intValue = n;
            el.FindPropertyRelative("borderImage").objectReferenceValue = border;
            el.FindPropertyRelative("accentBar").objectReferenceValue = accent;
            el.FindPropertyRelative("mapThumbImage").objectReferenceValue = thumbImg;
            el.FindPropertyRelative("pinHexImage").objectReferenceValue = pinHex;
            el.FindPropertyRelative("pinIconImage").objectReferenceValue = pinIc;
            el.FindPropertyRelative("pinLockObj").objectReferenceValue = pinLk.gameObject;
            el.FindPropertyRelative("titleText").objectReferenceValue = titleT;
            el.FindPropertyRelative("diffText").objectReferenceValue = diffT;
            el.FindPropertyRelative("mapText").objectReferenceValue = mapT;
            el.FindPropertyRelative("starsGroup").objectReferenceValue = stGrp;
            AssignArray(el.FindPropertyRelative("starImages"), stImgs);
            el.FindPropertyRelative("nextTag").objectReferenceValue = nextTag;
            el.FindPropertyRelative("lockIcon").objectReferenceValue = lockIc.gameObject;
            el.FindPropertyRelative("statusText").objectReferenceValue = statusT;
        }

        // Right Top: Map Preview (rx, top, rw, 330)
        ColorRect(pop.transform, "PreviewOutline", rx - 4f, top - 4f, rw + 8f, 338f, ColInk);
        GameObject prevMask = new GameObject("PreviewMask", typeof(RectTransform), typeof(RectMask2D));
        prevMask.transform.SetParent(pop.transform, false);
        Place(prevMask.GetComponent<RectTransform>(), rx, top, rw, 330f);
        Image prevMap = Img(prevMask.transform, "PreviewMap", "02_background/bg_game.jpg", 0f, -110f, rw, rw * 9f / 16f);
        so.FindProperty("previewMapImage").objectReferenceValue = prevMap;
        ColorRect(prevMask.transform, "PreviewBottomFade", 0f, 175f, rw, 155f, new Color(0f, 0f, 0f, 0.65f));

        // Map tag top-left
        ColorRect(prevMask.transform, "MapTagBg", 18f, 18f, 200f, 38f, ColWell);
        Image redDot = Img(prevMask.transform, "MapTagDot", "13_rakit_parts/circle_tint.png", 30f, 31f, 12f, 12f);
        redDot.color = new Color(1f, 0.23f, 0.23f, 1f);
        so.FindProperty("previewMapTagText").objectReferenceValue = TextBox(prevMask.transform, "MapTagTxt", 50f, 18f, 160f, 38f, "MAP 1 • CITY", 18, Color.white, TextAlignmentOptions.MidlineLeft, 13);

        // Difficulty stamp top-right (blank chamfered badge so localized text never doubles over baked text)
        Image diffStamp = Img(prevMask.transform, "DiffStamp", "20_main_menu/png/tag_kesulitan_easy_blank.png", rw - 210f, 20f, 188f, 44f);
        diffStamp.rectTransform.localEulerAngles = new Vector3(0f, 0f, 4f);
        so.FindProperty("previewDiffStampImage").objectReferenceValue = diffStamp;
        so.FindProperty("previewDiffStampText").objectReferenceValue = TextBox(diffStamp.transform, "DiffStampTxt", 10f, 4f, 168f, 36f, "EASY", 22, ColInk, TextAlignmentOptions.Center, 14);

        // Title + Objective bottom-left
        AssignArray(so.FindProperty("previewTitleTexts"), TextPairBox(prevMask.transform, "PreviewTitle", 28f, 224f, 500f, 58f, "MISSION 1", 48, Color.white, TextAlignmentOptions.MidlineLeft, 30));
        so.FindProperty("previewObjText").objectReferenceValue = TextBox(prevMask.transform, "PreviewObj", 30f, 286f, 600f, 30f, "KILL 20 ZOMBIE", 21, ColSoft, TextAlignmentOptions.MidlineLeft, 15);

        // Locked overlay inside preview
        GameObject prevLock = LocalGroup("PreviewLockedOverlay", prevMask.transform, rw, 330f);
        ColorRect(prevLock.transform, "Dim", 0f, 0f, rw, 330f, new Color(0f, 0f, 0f, 0.62f));
        Img(prevLock.transform, "LockIc", "13_rakit_parts/lock_icon.png", rw * 0.5f - 36f, 74f, 72f, 86f);
        so.FindProperty("previewLockedText").objectReferenceValue = TextBox(prevLock.transform, "LockTxt", 60f, 174f, rw - 120f, 40f, "CLEAR MISSION 1 TO UNLOCK", 24, ColBody, TextAlignmentOptions.Center, 16);
        prevLock.SetActive(false);
        so.FindProperty("previewLockedOverlay").objectReferenceValue = prevLock;

        // Right Middle: INTEL box & STARS box
        float my = top + 354f, mh = 246f, bw = (rw - 24f) * 0.5f;
        GameObject intelBox = SectionBox(pop.transform, "IntelBox", rx, my, bw, mh, "INTEL", null);
        so.FindProperty("intelObjText").objectReferenceValue = BuildIntelMiniRow(intelBox.transform, 16f, 52f, bw - 32f, "10_game_art_png/w_skull.png", "OBJECTIVE", "KILL 20 ZOMBIE", Color.white);
        so.FindProperty("intelTimeText").objectReferenceValue = BuildIntelMiniRow(intelBox.transform, 16f, 114f, bw - 32f, "06_icons_ui/png/uiicon_clock.png", "TIME", "90 SEC • BRIDGE ZONE", Color.white);
        so.FindProperty("intelRewardText").objectReferenceValue = BuildIntelMiniRow(intelBox.transform, 16f, 176f, bw - 32f, "13_shop_komponen/png/artitem_cash_single.png", "REWARD", "+100", ColGold);
        Image intelDim = ColorRect(intelBox.transform, "LockedDim", 4f, 44f, bw - 8f, mh - 48f, new Color(0f, 0f, 0f, 0.45f));
        intelDim.gameObject.SetActive(false);
        so.FindProperty("intelLockedDim").objectReferenceValue = intelDim.gameObject;

        GameObject starsBox = SectionBox(pop.transform, "StarsBox", rx + bw + 24f, my, bw, mh, "STARS", "0 / 3", out TextMeshProUGUI starsHdr);
        so.FindProperty("starsHeaderCountText").objectReferenceValue = starsHdr;
        var ruleStars = new Image[3];
        var ruleTxts = new TextMeshProUGUI[3];
        var ruleChecks = new GameObject[3];
        string[] defRules = { "Clear the mission", "Clear with HP above 50%", "Clear with 30+ sec left" };
        for (int i = 0; i < 3; i++)
        {
            float sy = 52f + i * 62f;
            ColorRect(starsBox.transform, $"RuleBg_{i}", 16f, sy, bw - 32f, 52f, ColWell);
            ruleStars[i] = Img(starsBox.transform, $"RuleStar_{i}", "06_icons_ui/png/star_empty.png", 32f, sy + 11f, 30f, 30f);
            ruleStars[i].preserveAspect = true;
            ruleTxts[i] = TextBox(starsBox.transform, $"RuleTxt_{i}", 74f, sy, bw - 140f, 52f, defRules[i], 19, ColBody, TextAlignmentOptions.MidlineLeft, 13);
            Image chk = Img(starsBox.transform, $"RuleChk_{i}", "06_icons_ui/png/check_badge.png", bw - 58f, sy + 11f, 30f, 30f);
            chk.gameObject.SetActive(false);
            ruleChecks[i] = chk.gameObject;
        }
        AssignArray(so.FindProperty("starRuleStarImages"), ruleStars);
        AssignArray(so.FindProperty("starRuleTexts"), ruleTxts);
        AssignArray(so.FindProperty("starRuleChecks"), ruleChecks);
        Image starsDim = ColorRect(starsBox.transform, "LockedDim", 4f, 44f, bw - 8f, mh - 48f, new Color(0f, 0f, 0f, 0.45f));
        starsDim.gameObject.SetActive(false);
        so.FindProperty("starsLockedDim").objectReferenceValue = starsDim.gameObject;

        // Bottom Footer Row
        float fy = 112f + 880f - 104f;
        Btn(pop.transform, "Btn_MissionBack", lx, fy, 224f, 72f, "BACK", "red", "M", 32, ctrl.CloseActivePopup);
        TextBox(pop.transform, "HintPick", lx + 244f, fy + 16f, 320f, 40f, "Pick a mission, then deploy.", 20, ColMuted, TextAlignmentOptions.MidlineLeft, 14);

        float dw = 430f, chipW = (rw - dw - 48f) * 0.5f;
        so.FindProperty("bestTimeText").objectReferenceValue = BuildStatChip(pop.transform, "ChipBestTime", rx, fy + 2f, chipW, 72f, "BEST TIME", "--", new Color(0.435f, 0.776f, 1f, 1f));
        so.FindProperty("clearsText").objectReferenceValue = BuildStatChip(pop.transform, "ChipClears", rx + chipW + 24f, fy + 2f, chipW, 72f, "CLEARS", "0", ColGreen);

        GameObject depBtn = Btn(pop.transform, "Btn_Deploy", rx + rw - dw, fy - 2f, dw, 78f, null, "green", "L", 44, ctrl.DeploySelectedMission);
        so.FindProperty("deployButton").objectReferenceValue = depBtn.GetComponent<Button>();
        so.FindProperty("deployButtonImage").objectReferenceValue = depBtn.GetComponent<Image>();
        Image depPlayIc = Img(depBtn.transform, "DeployPlayIcon", "06_icons_ui/png/uiicon_play.png", 44f, 14f, 52f, 52f);
        depPlayIc.preserveAspect = true;
        Image depLockIc = Img(depBtn.transform, "DeployLockIcon", "13_rakit_parts/lock_icon.png", 50f, 16f, 40f, 48f);
        depLockIc.gameObject.SetActive(false);
        so.FindProperty("deployPlayIcon").objectReferenceValue = depPlayIc.gameObject;
        so.FindProperty("deployLockIcon").objectReferenceValue = depLockIc.gameObject;
        AssignArray(so.FindProperty("deployLabelTexts"), TextPairBox(depBtn.transform, "DeployLabel", 110f, 10f, dw - 130f, 60f, "DEPLOY", 44, Color.white, TextAlignmentOptions.Center, 26));
    }

    private static TextMeshProUGUI BuildIntelMiniRow(Transform parent, float x, float y, float w, string iconPath, string label, string val, Color valCol)
    {
        ColorRect(parent, $"IntelRow_{label}", x, y, w, 52f, ColWell);
        Image ic = Img(parent, $"Ic_{label}", iconPath, x + 12f, y + 8f, 36f, 36f);
        ic.preserveAspect = true;
        TextBox(parent, $"Lbl_{label}", x + 56f, y, 118f, 52f, label, 15, ColMuted, TextAlignmentOptions.MidlineLeft, 11);
        return TextBox(parent, $"Val_{label}", x + 166f, y, w - 180f, 52f, val, 20, valCol, TextAlignmentOptions.MidlineRight, 13);
    }

    private static TextMeshProUGUI BuildStatChip(Transform parent, string name, float x, float y, float w, float h, string label, string val, Color valCol)
    {
        ColorRect(parent, $"{name}_Out", x - 3f, y - 3f, w + 6f, h + 6f, ColInk);
        ColorRect(parent, name, x, y, w, h, ColWell);
        TextBox(parent, $"{name}_Lbl", x + 10f, y + 6f, w - 20f, 22f, label, 14, ColMuted, TextAlignmentOptions.Center, 10);
        return TextBox(parent, $"{name}_Val", x + 10f, y + 28f, w - 20f, 38f, val, 28, valCol, TextAlignmentOptions.Center, 18);
    }

    // ===================== POPUP 2: DAILY REWARD (v13) =====================

    private static void BuildDailyPopup(Transform parent, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject pop = CreateBigPopupFrame(parent, "Popup_DailyV13", "DAILY REWARD", ctrl.CloseActivePopup);
        so.FindProperty("dailyPopupRoot").objectReferenceValue = pop;

        float top = 224f, bot = 112f + 880f - 30f, h = bot - top; // 738
        float ix = 182f, iw = 500f;

        // Left Info Panel
        GameObject info = SectionBox(pop.transform, "DailyInfoPanel", ix, top, iw, h, "", null);
        Img(info.transform, "CrateGlow", "13_rakit_parts/glow_yellow.png", iw * 0.5f - 130f, 16f, 260f, 260f, false, 0.55f);
        Image crate = Img(info.transform, "SupplyCrate", "06_icons_ui/png/art_daily_supply_crate.png", iw * 0.5f - 90f, 44f, 180f, 180f);
        crate.preserveAspect = true;

        TextPairBox(info.transform, "TitleDaily", 30f, 240f, iw - 60f, 64f, "DAILY", 58, Color.white, TextAlignmentOptions.MidlineLeft, 36);
        TextPairBox(info.transform, "TitleRewards", 30f, 300f, iw - 60f, 64f, "REWARDS", 58, ColGold, TextAlignmentOptions.MidlineLeft, 36);
        TextBox(info.transform, "DescDaily", 30f, 370f, iw - 60f, 64f, "Log in every day to claim free supplies.\nDay 7 unlocks the HAZMAT Rifle + bonus!", 19, ColBody, TextAlignmentOptions.TopLeft, 14, true);

        // Countdown chip
        ColorRect(info.transform, "CountdownBg", 30f, 452f, iw - 60f, 48f, ColWell);
        Image clk = Img(info.transform, "ClockIc", "06_icons_ui/png/uiicon_clock.png", 40f, 458f, 36f, 36f);
        clk.preserveAspect = true;
        so.FindProperty("dailyCountdownText").objectReferenceValue = TextBox(info.transform, "CountdownTxt", 86f, 452f, iw - 126f, 48f, "Day 1 ready to claim!", 19, Color.white, TextAlignmentOptions.MidlineLeft, 13);

        // Login Streak bar (7 segments)
        TextBox(info.transform, "StreakLbl", 30f, 524f, 220f, 28f, "LOGIN STREAK", 19, ColGold, TextAlignmentOptions.MidlineLeft, 14);
        so.FindProperty("dailyStreakCountText").objectReferenceValue = TextBox(info.transform, "StreakVal", 250f, 524f, iw - 280f, 28f, "0 / 7 claimed", 19, Color.white, TextAlignmentOptions.MidlineRight, 14);
        ColorRect(info.transform, "StreakBarBg", 30f, 558f, iw - 60f, 34f, ColInk);
        float segGap = 6f, segW = (iw - 72f - 6f * segGap) / 7f;
        var segs = new Image[7];
        for (int i = 0; i < 7; i++)
            segs[i] = ColorRect(info.transform, $"StreakSeg_{i + 1}", 36f + i * (segW + segGap), 564f, segW, 22f, ColSegOff);
        AssignArray(so.FindProperty("dailyStreakSegs"), segs);

        // Big Claim button
        GameObject claimBtn = Btn(info.transform, "Btn_ClaimDailyMain", 30f, h - 106f, iw - 60f, 76f, null, "green", "L", 34, ctrl.ClaimDailyFromV13);
        so.FindProperty("dailyMainClaimBtn").objectReferenceValue = claimBtn.GetComponent<Button>();
        so.FindProperty("dailyMainClaimBtnImage").objectReferenceValue = claimBtn.GetComponent<Image>();
        AssignArray(so.FindProperty("dailyMainClaimTexts"), TextPairBox(claimBtn.transform, "ClaimLbl", 14f, 10f, iw - 88f, 56f, "CLAIM DAY 1", 34, Color.white, TextAlignmentOptions.Center, 20));

        // Right 4x2 Grid (Day 1-4 top, Day 5-6 + wide Day 7 bottom)
        float gx = ix + iw + 24f, gw = (150f + 1620f - 32f) - gx;
        float cw = (gw - 3f * 18f) / 4f, ch = (h - 18f) * 0.5f;

        var daysData = new (int d, string amt, string sub, string art)[]
        {
            (1, "+50", "CASH", "13_shop_komponen/png/artitem_cash_x1.png"),
            (2, "+100", "CASH", "13_shop_komponen/png/artitem_cash_x1.png"),
            (3, "x1", "MEDKIT", "13_shop_komponen/png/artitem_medkit_x1.png"),
            (4, "+150", "CASH", "13_shop_komponen/png/artitem_cash_x2.png"),
            (5, "x30", "AMMO", "13_shop_komponen/png/artitem_ammo_x1.png"),
            (6, "x2", "MEDKIT", "13_shop_komponen/png/artitem_medkit_x3.png"),
            (7, "HAZMAT", "MYSTERY CHEST", "06_icons_ui/png/art_daily_bonus_chest.png")
        };

        SerializedProperty cardsProp = so.FindProperty("dailyCardsV13");
        cardsProp.arraySize = 7;

        for (int i = 0; i < 7; i++)
        {
            var dd = daysData[i];
            bool wide = dd.d == 7;
            float cx = wide ? gx + 2f * (cw + 18f) : gx + (i % 4) * (cw + 18f);
            float cy = wide ? top + ch + 18f : top + (i / 4) * (ch + 18f);
            float w = wide ? 2f * cw + 18f : cw;

            GameObject card = new GameObject($"DailyCard_{dd.d}", typeof(RectTransform));
            card.transform.SetParent(pop.transform, false);
            Place(card.GetComponent<RectTransform>(), cx, cy, w, ch);

            Image border = ColorRect(card.transform, "Border", -4f, -4f, w + 8f, ch + 8f, ColInk);
            ColorRect(card.transform, "Bg", 0f, 0f, w, ch, ColDarkBox);
            Image tint = ColorRect(card.transform, "Tint", 0f, 0f, w, ch, new Color(1f, 0.82f, 0.1f, 0.15f));

            TextMeshProUGUI dayTxt = TextBox(card.transform, "DayTitle", 18f, 14f, 130f, 36f, $"DAY {dd.d}", 28, Color.white, TextAlignmentOptions.MidlineLeft, 18);
            Image lockIc = Img(card.transform, "LockIc", "13_rakit_parts/lock_icon.png", w - 42f, 14f, 26f, 32f);

            GameObject todayTag = TagBox(card.transform, "TagToday", w - 98f, 12f, 82f, 28f, "TODAY", "yellow", 15);
            todayTag.SetActive(false);

            GameObject bonusTag = TagBox(card.transform, "TagBonus", w - 134f, 12f, 84f, 28f, "BONUS", "red", 15);
            bonusTag.SetActive(wide);

            Image artImg;
            TextMeshProUGUI amtTxt, subTxt;
            if (wide)
            {
                artImg = Img(card.transform, "Art", dd.art, 28f, 84f, 190f, 190f);
                artImg.preserveAspect = true;
                amtTxt = TextBox(card.transform, "Amount", w * 0.48f, 96f, w * 0.48f, 48f, dd.amt, 40, ColGold, TextAlignmentOptions.MidlineLeft, 24);
                subTxt = TextBox(card.transform, "Sub", w * 0.48f, 148f, w * 0.48f, 30f, dd.sub, 20, ColBody, TextAlignmentOptions.MidlineLeft, 14);
                TextBox(card.transform, "BonusDesc", w * 0.48f, 184f, w * 0.48f, 64f, "Unlocks HAZMAT Rifle\n+ 300 Cash + 1 Revive", 17, ColMuted, TextAlignmentOptions.TopLeft, 12, true);
            }
            else
            {
                artImg = Img(card.transform, "Art", dd.art, w * 0.5f - 62f, 68f, 124f, 124f);
                artImg.preserveAspect = true;
                amtTxt = TextBox(card.transform, "Amount", 12f, ch - 134f, w - 24f, 44f, dd.amt, 36, ColGold, TextAlignmentOptions.Center, 22);
                subTxt = TextBox(card.transform, "Sub", 12f, ch - 92f, w - 24f, 26f, dd.sub, 16, ColSoft, TextAlignmentOptions.Center, 12);
            }

            float pillW = Mathf.Min(w - 32f, 196f);
            float pillX = wide ? w - pillW - 20f : (w - pillW) * 0.5f;
            float pillY = ch - 56f;

            // CLAIMED pill
            GameObject claimedPill = LocalGroup("PillClaimed", card.transform, w, ch);
            ColorRect(claimedPill.transform, "Bg", pillX, pillY, pillW, 40f, new Color(0.118f, 0.227f, 0.063f, 1f));
            Img(claimedPill.transform, "Chk", "06_icons_ui/png/check_badge.png", pillX + 12f, pillY + 8f, 24f, 24f);
            TextBox(claimedPill.transform, "Txt", pillX + 34f, pillY, pillW - 42f, 40f, "CLAIMED", 19, ColGreen, TextAlignmentOptions.Center, 13);
            claimedPill.SetActive(false);

            // TOMORROW pill
            GameObject tomorrowPill = LocalGroup("PillTomorrow", card.transform, w, ch);
            ColorRect(tomorrowPill.transform, "Bg", pillX, pillY, pillW, 40f, new Color(0.165f, 0.141f, 0.063f, 1f));
            TextBox(tomorrowPill.transform, "Txt", pillX + 6f, pillY, pillW - 12f, 40f, "TOMORROW", 18, ColGold, TextAlignmentOptions.Center, 12);
            tomorrowPill.SetActive(false);

            // CLAIM button (clickable on today's card)
            GameObject cBtn = Btn(card.transform, "BtnCardClaim", pillX, pillY - 2f, pillW, 42f, "CLAIM", "green", "S", 22, ctrl.ClaimDailyFromV13);
            cBtn.SetActive(false);

            Image dim = ColorRect(card.transform, "Dim", 0f, 0f, w, ch, new Color(0f, 0f, 0f, 0.30f));
            dim.gameObject.SetActive(false);

            SerializedProperty el = cardsProp.GetArrayElementAtIndex(i);
            el.FindPropertyRelative("dayNumber").intValue = dd.d;
            el.FindPropertyRelative("borderImage").objectReferenceValue = border;
            el.FindPropertyRelative("tintImage").objectReferenceValue = tint;
            el.FindPropertyRelative("dimOverlay").objectReferenceValue = dim.gameObject;
            el.FindPropertyRelative("dayTitleText").objectReferenceValue = dayTxt;
            el.FindPropertyRelative("lockIcon").objectReferenceValue = lockIc.gameObject;
            el.FindPropertyRelative("todayTag").objectReferenceValue = todayTag;
            el.FindPropertyRelative("bonusTag").objectReferenceValue = bonusTag;
            el.FindPropertyRelative("artImage").objectReferenceValue = artImg;
            el.FindPropertyRelative("amountText").objectReferenceValue = amtTxt;
            el.FindPropertyRelative("subText").objectReferenceValue = subTxt;
            el.FindPropertyRelative("claimedPill").objectReferenceValue = claimedPill;
            el.FindPropertyRelative("tomorrowPill").objectReferenceValue = tomorrowPill;
            el.FindPropertyRelative("claimButtonObj").objectReferenceValue = cBtn;
        }
    }

    // ===================== POPUP 3: PROFILE (OVERVIEW + BG PICKER + ABOUT) =====================

    private static void BuildProfilePopup(Transform parent, OutbreakUIManager uiManager, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject pop = CreateBigPopupFrame(parent, "Popup_Profile", "PROFILE", ctrl.CloseActivePopup);
        so.FindProperty("profilePopupRoot").objectReferenceValue = pop;

        float cx0 = 182f, cx1 = 150f + 1620f - 32f, cw = cx1 - cx0;

        // 2 Tabs: OVERVIEW & ABOUT
        GameObject tabOv = SpriteBtn(pop.transform, "Tab_Overview", Sp("04_buttons/png/tab_active_blank.png"), cx0, 212f, 250f, 62f, ctrl.SelectProfileTabOverview);
        so.FindProperty("tabOverviewImage").objectReferenceValue = tabOv.GetComponent<Image>();
        so.FindProperty("tabOverviewText").objectReferenceValue = TextBox(tabOv.transform, "Txt", 10f, 4f, 230f, 54f, "OVERVIEW", 26, Color.white, TextAlignmentOptions.Center, 16);

        GameObject tabAb = SpriteBtn(pop.transform, "Tab_About", Sp("04_buttons/png/tab_inactive_blank.png"), cx0 + 260f, 212f, 250f, 62f, ctrl.SelectProfileTabAbout);
        so.FindProperty("tabAboutImage").objectReferenceValue = tabAb.GetComponent<Image>();
        so.FindProperty("tabAboutText").objectReferenceValue = TextBox(tabAb.transform, "Txt", 10f, 4f, 230f, 54f, "ABOUT", 26, ColMuted, TextAlignmentOptions.Center, 16);

        float top = 290f, bot = 112f + 880f - 30f;

        // ---- TAB 0: OVERVIEW ----
        GameObject ov = Group("ProfileOverviewGroup", pop.transform);
        so.FindProperty("profileOverviewGroup").objectReferenceValue = ov;

        // Profile Banner Card (cx0, top, cw, 244)
        ColorRect(ov.transform, "CardOut", cx0 - 4f, top - 4f, cw + 8f, 252f, ColInk);
        GameObject cardMask = new GameObject("ProfileCardMask", typeof(RectTransform), typeof(RectMask2D));
        cardMask.transform.SetParent(ov.transform, false);
        Place(cardMask.GetComponent<RectTransform>(), cx0, top, cw, 244f);
        Image pBg = Img(cardMask.transform, "ProfileBg", "02_background/bg_game.jpg", 0f, -200f, cw, cw * 9f / 16f);
        Image pTint = ColorRect(cardMask.transform, "ProfileBgTint", 0f, 0f, cw, 244f, Color.clear);
        Img(cardMask.transform, "ProfileFade", "16_popups/png/mission_row_fade.png", 0f, 0f, cw, 244f);
        so.FindProperty("profileCardBgImage").objectReferenceValue = pBg;
        so.FindProperty("profileCardBgTint").objectReferenceValue = pTint;

        // Tactical OUTBREAK Skull Survivor Avatar Emblem (replaces hero portrait)
        ColorRect(cardMask.transform, "AvBorder", 28f, 28f, 188f, 188f, ColGold);
        ColorRect(cardMask.transform, "AvBg", 34f, 34f, 176f, 176f, ColDarkBox);
        Img(cardMask.transform, "AvImg", "16_popups/png/profile_avatar_emblem.png", 34f, 34f, 176f, 176f);

        TextPairBox(cardMask.transform, "PlayerName", 244f, 34f, 420f, 64f, "PLAYER 01", 52, Color.white, TextAlignmentOptions.MidlineLeft, 30);
        TextBox(cardMask.transform, "PlayerSub", 246f, 100f, 360f, 30f, "Survivor since v0.1", 21, ColSoft, TextAlignmentOptions.MidlineLeft, 14);

        // Star & Mission chips
        ColorRect(cardMask.transform, "ChipStars", 246f, 146f, 210f, 46f, ColWell);
        Image cStar = Img(cardMask.transform, "ChipStarIc", "06_icons_ui/png/star_filled.png", 260f, 156f, 26f, 26f);
        cStar.preserveAspect = true;
        so.FindProperty("profileCardStarsText").objectReferenceValue = TextBox(cardMask.transform, "ChipStarTxt", 294f, 146f, 156f, 46f, "0 / 15 STARS", 20, ColGold, TextAlignmentOptions.MidlineLeft, 13);

        ColorRect(cardMask.transform, "ChipMissions", 470f, 146f, 216f, 46f, ColWell);
        so.FindProperty("profileCardMissionsText").objectReferenceValue = TextBox(cardMask.transform, "ChipMisTxt", 482f, 146f, 192f, 46f, "0 / 5 MISSIONS", 20, ColGreen, TextAlignmentOptions.Center, 13);

        Btn(cardMask.transform, "Btn_ChangeBg", cw - 368f, 20f, 344f, 56f, "CHANGE BACKGROUND", "yellow", "L", 22, ctrl.OpenProfileBgPicker);

        // Bottom Split: COLLECTION (left, w=900) & STATS (right)
        float by = top + 266f, bh = bot - by, collW = 900f;
        GameObject collBox = SectionBox(ov.transform, "CollectionBox", cx0, by, collW, bh, "COLLECTION", "Click an item you own to equip it");

        TextBox(collBox.transform, "LblHeroes", 22f, 88f, 140f, 34f, "HEROES", 24, Color.white, TextAlignmentOptions.MidlineLeft, 16);
        so.FindProperty("collectionHeroesCountText").objectReferenceValue = TextBox(collBox.transform, "CntHeroes", 22f, 122f, 140f, 28f, "3 / 3", 20, ColMuted, TextAlignmentOptions.MidlineLeft, 14);
        TextBox(collBox.transform, "LblGuns", 22f, 264f, 140f, 34f, "GUNS", 24, Color.white, TextAlignmentOptions.MidlineLeft, 16);
        so.FindProperty("collectionGunsCountText").objectReferenceValue = TextBox(collBox.transform, "CntGuns", 22f, 298f, 140f, 28f, "1 / 3", 20, ColMuted, TextAlignmentOptions.MidlineLeft, 14);

        float slotW = 220f, slotH = 158f, slotGap = 16f;
        float sx0 = collW - 20f - 3f * slotW - 2f * slotGap;

        UnityAction[] heroClicks = { ctrl.ProfileClickHero0, ctrl.ProfileClickHero1, ctrl.ProfileClickHero2 };
        UnityAction[] gunClicks = { ctrl.ProfileClickGun0, ctrl.ProfileClickGun1, ctrl.ProfileClickGun2 };
        string[] heroArtPaths = { "10_game_art_png/hero_run.png", "10_game_art_png/erika_run.png", "10_game_art_png/hank_run.png" };
        string[] gunArtPaths = { "17_senjata/png/gun_lucky.png", "17_senjata/png/gun_hazmat.png", "17_senjata/png/gun_butcher.png" };

        BuildCollectionSlots(collBox.transform, sx0, 48f, slotW, slotH, slotGap, true, new[] { "ALEKK", "ERIKA", "HANK" }, heroArtPaths, heroClicks, so.FindProperty("collectionHeroSlots"));
        BuildCollectionSlots(collBox.transform, sx0, 48f + slotH + 16f, slotW, slotH, slotGap, false, new[] { "LUCKY", "HAZMAT", "BUTCHER" }, gunArtPaths, gunClicks, so.FindProperty("collectionGunSlots"));

        // STATS box
        float stX = cx0 + collW + 24f, stW = cw - collW - 24f;
        GameObject statsBox = SectionBox(ov.transform, "StatsBox", stX, by, stW, bh, "STATS", null);
        so.FindProperty("statStarsText").objectReferenceValue = BuildProfileStatRow(statsBox.transform, 16f, 52f, stW - 32f, "STARS", "0 / 15", ColGold);
        so.FindProperty("statMissionsText").objectReferenceValue = BuildProfileStatRow(statsBox.transform, 16f, 118f, stW - 32f, "MISSIONS CLEARED", "0 / 5", ColGreen);
        so.FindProperty("statKillsText").objectReferenceValue = BuildProfileStatRow(statsBox.transform, 16f, 184f, stW - 32f, "ZOMBIES KILLED", "0", new Color(1f, 0.353f, 0.353f, 1f));
        so.FindProperty("statCashText").objectReferenceValue = BuildProfileStatRow(statsBox.transform, 16f, 250f, stW - 32f, "CASH EARNED", "0", ColGold);
        so.FindProperty("statTimeText").objectReferenceValue = BuildProfileStatRow(statsBox.transform, 16f, 316f, stW - 32f, "TIME PLAYED", "0s", new Color(0.435f, 0.776f, 1f, 1f));

        // ---- SUB-POPUP: BACKGROUND PICKER ----
        BuildProfileBgPicker(pop.transform, ctrl, so);

        // ---- TAB 1: ABOUT (OUTBREAK Info + TIM RRBY 4 Members) ----
        GameObject ab = Group("ProfileAboutGroup", pop.transform);
        so.FindProperty("profileAboutGroup").objectReferenceValue = ab;
        float abH = bot - top, gw = 440f;

        GameObject gInfo = SectionBox(ab.transform, "GameInfoBox", cx0, top, gw, abH, "OUTBREAK", "Version 0.1");
        Img(gInfo.transform, "Glow", "13_rakit_parts/glow_red.png", gw * 0.5f - 105f, 44f, 210f, 210f);
        Image sk = Img(gInfo.transform, "Skull", "10_game_art_png/skull_big.png", gw * 0.5f - 54f, 64f, 108f, 116f);
        sk.preserveAspect = true;
        Image lwImg = Img(gInfo.transform, "LogoWord", "10_game_art_png/logo_word.png", gw * 0.5f - 156f, 198f, 312f, 58f);
        lwImg.preserveAspect = true;
        TextBox(gInfo.transform, "Desc", 26f, 274f, gw - 52f, 100f, "Survive in a city that fell apart.\nComplete 5 missions, earn money,\nand unlock new weapons.", 20, ColSoft, TextAlignmentOptions.Top, 14, true);
        TextBox(gInfo.transform, "MadeBy", 26f, 392f, gw - 52f, 26f, "MADE BY", 15, ColMuted, TextAlignmentOptions.Center, 12);
        Image rrby = Img(gInfo.transform, "RRBYLogo", "10_game_art_png/rrby_logo.png", gw * 0.5f - 95f, 422f, 190f, 92f);
        rrby.preserveAspect = true;
        TextBox(gInfo.transform, "UnityVer", 26f, 520f, gw - 52f, 26f, "Made with Unity 6", 17, ColMuted, TextAlignmentOptions.Center, 13);

        string[] socials = { "soc_fb", "soc_dc", "soc_mail" };
        for (int s = 0; s < 3; s++)
        {
            float sx = gw * 0.5f - 38f + (s - 1) * 92f;
            Btn(gInfo.transform, $"SocBtn_{s}", sx, abH - 96f, 76f, 68f, null, "dark", "S", 16, null);
            Img(gInfo.transform, $"SocIc_{s}", $"10_game_art_png/{socials[s]}.png", sx + 14f, abH - 86f, 48f, 48f).preserveAspect = true;
        }

        // Right: TIM RRBY
        float tx = cx0 + gw + 24f, tw = cw - gw - 24f;
        SectionBox(ab.transform, "TimTitleBox", tx, top, tw, 48f, "TIM RRBY", "Click a member to see their job");

        string[] nicks = { "REIHAN", "ARROYAN", "ZAHARA", "BINTANG" };
        string[] leadRoles = { "UI/UX • GAME FLOW", "2D ARTIST • HERO", "2D ARTIST • ZOMBIE", "SOUND DESIGNER" };
        UnityAction[] memClicks = { ctrl.SelectTeamMember0, ctrl.SelectTeamMember1, ctrl.SelectTeamMember2, ctrl.SelectTeamMember3 };
        float mcw = (tw - 3f * 20f) / 4f, mch = 248f;
        SerializedProperty memProp = so.FindProperty("teamMemberCards");
        memProp.arraySize = 4;

        for (int i = 0; i < 4; i++)
        {
            float mx = tx + i * (mcw + 20f), my = top + 62f;
            GameObject mc = new GameObject($"MemberCard_{nicks[i]}", typeof(RectTransform));
            mc.transform.SetParent(ab.transform, false);
            Place(mc.GetComponent<RectTransform>(), mx, my, mcw, mch);

            Image mb = ColorRect(mc.transform, "Border", -4f, -4f, mcw + 8f, mch + 8f, i == 0 ? ColGold : ColInk);
            Image mbg = ColorRect(mc.transform, "Bg", 0f, 0f, mcw, mch, ColDarkBox);
            mbg.raycastTarget = true;
            Button mbtn = mbg.gameObject.AddComponent<Button>();
            mbtn.transition = Selectable.Transition.None;
            UnityEventTools.AddPersistentListener(mbtn.onClick, memClicks[i]);

            Img(mc.transform, "PhotoPlaceholder", "16_popups/png/member_photo_placeholder.png", 8f, 8f, mcw - 16f, mch - 82f);
            TextBox(mc.transform, "Nick", 8f, mch - 68f, mcw - 16f, 34f, nicks[i], 26, Color.white, TextAlignmentOptions.Center, 16);
            TextBox(mc.transform, "Role", 8f, mch - 32f, mcw - 16f, 24f, leadRoles[i], 14, ColSoft, TextAlignmentOptions.Center, 10);
            Image ptr = ColorRect(mc.transform, "Pointer", mcw * 0.5f - 10f, mch + 4f, 20f, 10f, ColGold);
            ptr.gameObject.SetActive(i == 0);

            SerializedProperty el = memProp.GetArrayElementAtIndex(i);
            el.FindPropertyRelative("borderImage").objectReferenceValue = mb;
            el.FindPropertyRelative("pointerTriangle").objectReferenceValue = ptr.gameObject;
        }

        // Member Detail Panel
        float dy = top + 62f + mch + 24f, dh = bot - dy;
        GameObject mDet = SectionBox(ab.transform, "MemberDetailBox", tx, dy, tw, dh, "MEMBER INFO", "1 / 4", out TextMeshProUGUI memIdxTxt);
        so.FindProperty("memberIndexText").objectReferenceValue = memIdxTxt;
        Img(mDet.transform, "DetailPhoto", "16_popups/png/member_photo_placeholder.png", 20f, 50f, 186f, dh - 70f);
        so.FindProperty("memberFullNameText").objectReferenceValue = TextBox(mDet.transform, "FullName", 228f, 54f, tw - 250f, 48f, "M. Reihan Fahreza", 38, Color.white, TextAlignmentOptions.MidlineLeft, 24);

        var rObjs = new GameObject[3];
        var rImgs = new Image[3];
        var rTxts = new TextMeshProUGUI[3];
        for (int r = 0; r < 3; r++)
        {
            GameObject rObj = new GameObject($"RoleTag_{r}", typeof(RectTransform));
            rObj.transform.SetParent(mDet.transform, false);
            Place(rObj.GetComponent<RectTransform>(), 228f + r * 224f, 110f, 212f, 34f);
            ColorRect(rObj.transform, "Out", -2f, -2f, 216f, 38f, ColInk);
            rImgs[r] = ColorRect(rObj.transform, "Bg", 0f, 0f, 212f, 34f, ColDarah);
            rTxts[r] = TextBox(rObj.transform, "Txt", 6f, 0f, 200f, 34f, "ROLE", 16, Color.white, TextAlignmentOptions.Center, 11);
            rObjs[r] = rObj;
        }
        AssignArray(so.FindProperty("memberRoleTagObjs"), rObjs);
        AssignArray(so.FindProperty("memberRoleTagImages"), rImgs);
        AssignArray(so.FindProperty("memberRoleTagTexts"), rTxts);

        TextBox(mDet.transform, "JobdeskLbl", 228f, 158f, 200f, 26f, "JOBDESK", 17, ColGold, TextAlignmentOptions.MidlineLeft, 13);
        var jobTxts = new TextMeshProUGUI[3];
        for (int j = 0; j < 3; j++)
        {
            GameObject jRow = new GameObject($"JobRow_{j}", typeof(RectTransform));
            jRow.transform.SetParent(mDet.transform, false);
            Place(jRow.GetComponent<RectTransform>(), 228f, 188f + j * 40f, tw - 252f, 34f);
            ColorRect(jRow.transform, "Bg", 0f, 0f, tw - 252f, 34f, ColWell);
            ColorRect(jRow.transform, "Bullet", 12f, 11f, 8f, 12f, ColDarah);
            jobTxts[j] = TextBox(jRow.transform, "Txt", 32f, 0f, tw - 294f, 34f, "", 19, ColBody, TextAlignmentOptions.MidlineLeft, 13);
        }
        AssignArray(so.FindProperty("memberJobTexts"), jobTxts);
        ab.SetActive(false);
    }

    private static void BuildCollectionSlots(Transform parent, float x0, float y, float w, float h, float gap, bool isHero, string[] names, string[] arts, UnityAction[] clicks, SerializedProperty prop)
    {
        prop.arraySize = 3;
        for (int i = 0; i < 3; i++)
        {
            float sx = x0 + i * (w + gap);
            GameObject slot = new GameObject($"CollSlot_{(isHero ? "Hero" : "Gun")}_{names[i]}", typeof(RectTransform));
            slot.transform.SetParent(parent, false);
            Place(slot.GetComponent<RectTransform>(), sx, y, w, h);

            Image border = ColorRect(slot.transform, "Border", -3f, -3f, w + 6f, h + 6f, ColInk);
            Image bg = ColorRect(slot.transform, "Bg", 0f, 0f, w, h, ColWell);
            bg.raycastTarget = true;
            Button btn = bg.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            UnityEventTools.AddPersistentListener(btn.onClick, clicks[i]);

            Image art = isHero
                ? Img(slot.transform, "Art", arts[i], w * 0.5f - 62f, 8f, 124f, 76f, true)
                : FitImg(slot.transform, "Art", Sp(arts[i]), w * 0.5f, 46f, 168f, 64f);
            art.preserveAspect = true;

            Image lockIc = Img(slot.transform, "Lock", "13_rakit_parts/lock_icon.png", w * 0.5f - 18f, 24f, 36f, 42f);
            lockIc.gameObject.SetActive(false);
            TextMeshProUGUI nmTxt = TextBox(slot.transform, "Name", 8f, h - 70f, w - 16f, 28f, names[i], 21, Color.white, TextAlignmentOptions.Center, 14);

            Image chk = Img(slot.transform, "Check", "06_icons_ui/png/check_badge.png", w - 34f, 6f, 28f, 28f);
            GameObject eqTag = TagBox(slot.transform, "TagEquipped", 12f, h - 38f, w - 24f, 28f, "EQUIPPED", "green", 15);
            GameObject eqBtn = Btn(slot.transform, "BtnEquip", 12f, h - 38f, w - 24f, 28f, "EQUIP", "yellow", "S", 15, clicks[i]);

            GameObject pChip = LocalGroup("PriceChip", slot.transform, w, h);
            ColorRect(pChip.transform, "Bg", 22f, h - 38f, w - 44f, 28f, ColDarkBox);
            TextMeshProUGUI pTxt = TextBox(pChip.transform, "PriceTxt", 26f, h - 38f, w - 52f, 28f, "1.500", 15, ColGold, TextAlignmentOptions.Center, 11);
            pChip.SetActive(false);

            SerializedProperty el = prop.GetArrayElementAtIndex(i);
            el.FindPropertyRelative("borderImage").objectReferenceValue = border;
            el.FindPropertyRelative("artImage").objectReferenceValue = art;
            el.FindPropertyRelative("lockIcon").objectReferenceValue = lockIc.gameObject;
            el.FindPropertyRelative("nameText").objectReferenceValue = nmTxt;
            el.FindPropertyRelative("checkBadge").objectReferenceValue = chk.gameObject;
            el.FindPropertyRelative("equippedTag").objectReferenceValue = eqTag;
            el.FindPropertyRelative("equipButtonObj").objectReferenceValue = eqBtn;
            el.FindPropertyRelative("priceChip").objectReferenceValue = pChip;
            el.FindPropertyRelative("priceText").objectReferenceValue = pTxt;
        }
    }

    private static TextMeshProUGUI BuildProfileStatRow(Transform parent, float x, float y, float w, string label, string val, Color col)
    {
        ColorRect(parent, $"StatRow_{label}", x, y, w, 54f, ColWell);
        TextBox(parent, $"Lbl_{label}", x + 18f, y, w * 0.62f, 54f, label, 19, ColBody, TextAlignmentOptions.MidlineLeft, 13);
        return TextBox(parent, $"Val_{label}", x + w * 0.55f, y, w * 0.45f - 18f, 54f, val, 26, col, TextAlignmentOptions.MidlineRight, 16);
    }

    private static void BuildProfileBgPicker(Transform parent, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject root = Group("Popup_ProfileBg", parent);
        ColorRect(root.transform, "SubDim", 0f, 0f, 1920f, 1080f, new Color(0f, 0f, 0f, 0.58f)).raycastTarget = true;

        float bx = 420f, by = 160f, bw = 1080f, bh = 760f;
        GameObject panel = SectionBox(root.transform, "BgPickerPanel", bx, by, bw, bh, "", null);
        ColorRect(panel.transform, "HeaderBg", 0f, 0f, bw, 72f, new Color(0.16f, 0.16f, 0.18f, 1f));
        ColorRect(panel.transform, "HeaderLine", 0f, 66f, bw, 6f, ColHazard);
        TextPairBox(panel.transform, "Title", 28f, 12f, 560f, 48f, "PROFILE BACKGROUND", 34, Color.white, TextAlignmentOptions.MidlineLeft, 22);
        Image pStar = Img(panel.transform, "StarIc", "06_icons_ui/png/star_filled.png", bw - 156f, 22f, 28f, 28f);
        pStar.preserveAspect = true;
        so.FindProperty("bgPickerStarsText").objectReferenceValue = TextBox(panel.transform, "StarsTxt", bw - 122f, 18f, 104f, 36f, "0 / 15", 24, ColGold, TextAlignmentOptions.MidlineLeft, 16);

        string[] bgNames = { "CITY STREETS", "DUSK DISTRICT", "CITY MAP", "SAFEHOUSE", "RED ZONE", "GOLDEN HOUR" };
        string[] bgPaths =
        {
            "02_background/bg_game.jpg", "02_background/bg_game2.jpg", "02_background/bg_map.jpg",
            "02_background/bg_1_foto_gelap.jpg", "02_background/bg_game.jpg", "02_background/bg_game2.jpg"
        };
        Color[] bgTints = { Color.clear, Color.clear, Color.clear, Color.clear, new Color(0.702f, 0f, 0f, 0.42f), new Color(1f, 0.690f, 0f, 0.36f) };
        UnityAction[] bgClicks = { ctrl.SelectBgOption0, ctrl.SelectBgOption1, ctrl.SelectBgOption2, ctrl.SelectBgOption3, ctrl.SelectBgOption4, ctrl.SelectBgOption5 };

        SetSpriteArray(so, "profileBgSprites", bgPaths);
        SerializedProperty optProp = so.FindProperty("bgOptions");
        optProp.arraySize = 6;

        float ow = 316f, oh = 226f, ogx = 24f, ogy = 22f;
        float ox0 = (bw - 3f * ow - 2f * ogx) * 0.5f, oy0 = 100f;

        for (int i = 0; i < 6; i++)
        {
            float ox = ox0 + (i % 3) * (ow + ogx), oy = oy0 + (i / 3) * (oh + ogy);
            GameObject o = new GameObject($"BgOpt_{i}", typeof(RectTransform));
            o.transform.SetParent(panel.transform, false);
            Place(o.GetComponent<RectTransform>(), ox, oy, ow, oh);

            Image bdr = ColorRect(o.transform, "Border", -4f, -4f, ow + 8f, oh + 8f, ColInk);
            Image cardBg = ColorRect(o.transform, "Bg", 0f, 0f, ow, oh, ColWell);
            cardBg.raycastTarget = true;
            Button ob = cardBg.gameObject.AddComponent<Button>();
            ob.transition = Selectable.Transition.None;
            UnityEventTools.AddPersistentListener(ob.onClick, bgClicks[i]);

            GameObject mask = new GameObject("ThumbMask", typeof(RectTransform), typeof(RectMask2D));
            mask.transform.SetParent(o.transform, false);
            Place(mask.GetComponent<RectTransform>(), 0f, 0f, ow, oh - 50f);
            Img(mask.transform, "Art", bgPaths[i], 0f, 0f, ow, oh - 50f);
            if (bgTints[i].a > 0f) ColorRect(mask.transform, "Tint", 0f, 0f, ow, oh - 50f, bgTints[i]);

            GameObject lockOv = LocalGroup("LockedOv", mask.transform, ow, oh - 50f);
            ColorRect(lockOv.transform, "Dim", 0f, 0f, ow, oh - 50f, new Color(0f, 0f, 0f, 0.62f));
            Img(lockOv.transform, "LockIc", "13_rakit_parts/lock_icon.png", ow * 0.5f - 24f, (oh - 50f) * 0.5f - 28f, 48f, 56f);

            GameObject selTag = TagBox(o.transform, "TagSelected", 10f, 10f, 114f, 28f, "SELECTED", "yellow", 15);

            TextMeshProUGUI nm = TextBox(o.transform, "Name", 14f, oh - 46f, 200f, 42f, bgNames[i], 19, Color.white, TextAlignmentOptions.MidlineLeft, 13);
            ColorRect(o.transform, "NeedBg", ow - 82f, oh - 40f, 70f, 30f, ColDarkBox);
            Image nStar = Img(o.transform, "NeedStar", "06_icons_ui/png/star_filled.png", ow - 76f, oh - 35f, 20f, 20f);
            nStar.preserveAspect = true;
            TextMeshProUGUI nTxt = TextBox(o.transform, "NeedTxt", ow - 76f, oh - 40f, 58f, 30f, "FREE", 17, ColGreen, TextAlignmentOptions.MidlineRight, 12);

            SerializedProperty el = optProp.GetArrayElementAtIndex(i);
            el.FindPropertyRelative("borderImage").objectReferenceValue = bdr;
            el.FindPropertyRelative("selectedTag").objectReferenceValue = selTag;
            el.FindPropertyRelative("lockedOverlay").objectReferenceValue = lockOv;
            el.FindPropertyRelative("nameText").objectReferenceValue = nm;
            el.FindPropertyRelative("needText").objectReferenceValue = nTxt;
            el.FindPropertyRelative("needStarIcon").objectReferenceValue = nStar;
        }

        TextBox(panel.transform, "Hint", 40f, bh - 144f, bw - 80f, 30f, "Earn stars in missions to unlock more backgrounds.", 20, ColMuted, TextAlignmentOptions.Center, 14);
        Btn(panel.transform, "Btn_BgCancel", bw * 0.5f - 316f, bh - 104f, 296f, 70f, "CANCEL", "dark", "M", 28, ctrl.CloseProfileBgPicker);
        Btn(panel.transform, "Btn_BgApply", bw * 0.5f + 20f, bh - 104f, 296f, 70f, "APPLY", "green", "M", 30, ctrl.ApplyProfileBgPicker);

        root.SetActive(false);
        so.FindProperty("bgPickerPopupRoot").objectReferenceValue = root;
    }

    // ===================== POPUP 4: SURVIVAL GUIDE (ALL 9 VIEWS, REAL GAME DATA!) =====================

    private static void BuildGuidePopup(Transform parent, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject pop = CreateBigPopupFrame(parent, "Popup_Guide", "SURVIVAL GUIDE", ctrl.CloseActivePopup);
        so.FindProperty("guidePopupRoot").objectReferenceValue = pop;

        float sbx = 182f, sbw = 286f, top = 216f, bot = 112f + 880f - 30f, sbh = bot - top;
        float gx0 = sbx + sbw + 24f, gw = (150f + 1620f - 32f) - gx0;

        // Sidebar
        GameObject sb = SectionBox(pop.transform, "GuideSidebar", sbx, top, sbw, sbh, "", null);
        var navSpec = new (string lbl, bool isHeader, UnityAction act)[]
        {
            ("HOME", false, ctrl.OpenGuideHome),
            ("BASICS", true, null),
            ("HOW TO PLAY", false, ctrl.OpenGuideHowToPlay),
            ("MISSIONS", false, ctrl.OpenGuideMissions),
            ("GEAR", true, null),
            ("HEROES", false, ctrl.OpenGuideHeroes),
            ("GUNS", false, ctrl.OpenGuideGuns),
            ("ITEMS", true, null),
            ("MEDKIT", false, ctrl.OpenGuideMedkit),
            ("AMMO BOX", false, ctrl.OpenGuideAmmoBox)
        };
        var navImgs = new Image[7];
        var navTxts = new TextMeshProUGUI[7];
        var navStrips = new GameObject[7];
        so.FindProperty("guideNavActiveSprite").objectReferenceValue = Sp("16_popups/png/guide_nav_active_blank.png");
        so.FindProperty("guideNavInactiveSprite").objectReferenceValue = Sp("16_popups/png/guide_nav_blank.png");
        float ny = 18f;
        int ni = 0;
        foreach (var item in navSpec)
        {
            if (item.isHeader)
            {
                TextBox(sb.transform, $"Cat_{item.lbl}", 20f, ny, sbw - 40f, 30f, item.lbl, 16, ColGold, TextAlignmentOptions.MidlineLeft, 12);
                ny += 32f;
            }
            else
            {
                GameObject nb = new GameObject($"Nav_{item.lbl}", typeof(RectTransform));
                nb.transform.SetParent(sb.transform, false);
                Place(nb.GetComponent<RectTransform>(), 14f, ny, sbw - 28f, 52f);
                Image bg = Img(nb.transform, "Bg", ni == 0 ? "16_popups/png/guide_nav_active_blank.png" : "16_popups/png/guide_nav_blank.png", 0f, 0f, sbw - 28f, 52f);
                bg.raycastTarget = true;
                Button b = bg.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                UnityEventTools.AddPersistentListener(b.onClick, item.act);
                Image strip = ColorRect(nb.transform, "ActiveStrip", 0f, 44f, sbw - 28f, 4f, ColHazard);
                strip.gameObject.SetActive(false);
                TextMeshProUGUI txt = TextBox(nb.transform, "Lbl", 20f, 0f, sbw - 56f, 44f, item.lbl, 20, ni == 0 ? Color.white : ColSoft, TextAlignmentOptions.MidlineLeft, 14);
                navImgs[ni] = bg;
                navTxts[ni] = txt;
                navStrips[ni] = strip.gameObject;
                ni++;
                ny += 58f;
            }
        }
        TextBox(sb.transform, "VerLbl", 10f, sbh - 34f, sbw - 20f, 24f, "OUTBREAK  v0.1", 15, ColMuted, TextAlignmentOptions.Center, 12);
        AssignArray(so.FindProperty("guideNavImages"), navImgs);
        AssignArray(so.FindProperty("guideNavTexts"), navTxts);
        AssignArray(so.FindProperty("guideNavActiveStrips"), navStrips);

        // Right Page Title Bar
        ColorRect(pop.transform, "PageTitleOut", gx0 - 3f, top - 3f, gw + 6f, 66f, ColInk);
        ColorRect(pop.transform, "PageTitleBg", gx0, top, gw, 60f, ColDarkBox);
        ColorRect(pop.transform, "PageTitleBar", gx0 + 4f, top + 10f, 8f, 40f, ColDarah);
        AssignArray(so.FindProperty("guidePageTitleTexts"), TextPairBox(pop.transform, "GuidePageTitle", gx0 + 26f, top + 6f, 420f, 48f, "SURVIVAL GUIDE", 30, Color.white, TextAlignmentOptions.MidlineLeft, 20));
        so.FindProperty("guidePageSubText").objectReferenceValue = TextBox(pop.transform, "GuidePageSub", gx0 + 380f, top + 10f, gw - 550f, 42f, "Everything you need to stay alive", 19, ColMuted, TextAlignmentOptions.MidlineLeft, 13);

        GameObject backBtn = Btn(pop.transform, "Btn_GuideBack", gx0 + gw - 156f, top + 8f, 144f, 42f, null, "dark", "S", 20, ctrl.GuideBackButton);
        so.FindProperty("guideBackBtnObj").objectReferenceValue = backBtn;
        Image bArrow = Img(backBtn.transform, "BackArrow", "06_icons_ui/png/uiicon_play.png", 20f, 14f, 16f, 18f, true);
        bArrow.preserveAspect = true;
        so.FindProperty("guideBackBtnText").objectReferenceValue = TextBox(backBtn.transform, "Lbl", 38f, 0f, 102f, 46f, "HOME", 20, Color.white, TextAlignmentOptions.Center, 14);

        // Content area bounds: gx0, ct=top+78, gw, ch=bot-ct
        float ct = top + 78f, ch = bot - ct;
        var pages = new GameObject[9];
        pages[0] = BuildGuidePageHome(pop.transform, gx0, ct, gw, ch, ctrl);
        pages[1] = BuildGuidePageHowToPlay(pop.transform, gx0, ct, gw, ch);
        pages[2] = BuildGuidePageMissions(pop.transform, gx0, ct, gw, ch);
        pages[3] = BuildGuidePageHeroesGrid(pop.transform, gx0, ct, gw, ch, ctrl, so);
        pages[4] = BuildGuidePageGunsGrid(pop.transform, gx0, ct, gw, ch, ctrl, so);
        pages[5] = BuildGuidePageItem(pop.transform, gx0, ct, gw, ch, true);
        pages[6] = BuildGuidePageItem(pop.transform, gx0, ct, gw, ch, false);
        pages[7] = BuildGuidePageGearDetail(pop.transform, gx0, ct, gw, ch, true, ctrl, so);
        pages[8] = BuildGuidePageGearDetail(pop.transform, gx0, ct, gw, ch, false, ctrl, so);
        AssignArray(so.FindProperty("guidePagePanels"), pages);
    }

    private static GameObject BuildGuidePageHome(Transform parent, float x, float y, float w, float h, OutbreakMenuV13Controller ctrl)
    {
        GameObject p = Group("GuidePage_Home", parent);
        float cw = (w - 36f) / 3f, ch = (h - 18f) * 0.5f;
        var cards = new (Color col, string chip, string cat, string title, string art, float aw, float ah, float ay, bool flip, bool shadow, UnityAction act)[]
        {
            (new Color(1f, 0.596f, 0.102f, 1f), "4 CONTROLS", "BASICS", "HOW TO PLAY", "16_popups/png/guide_art_mouse_wasd.png", 268f, 128f, 70f, false, false, ctrl.OpenGuideHowToPlay),
            (new Color(0.698f, 0.40f, 0.949f, 1f), "5 MISSIONS", "BASICS", "MISSIONS", "16_popups/png/guide_art_missions_hex.png", 256f, 150f, 56f, false, false, ctrl.OpenGuideMissions),
            (new Color(0.937f, 0.231f, 0.212f, 1f), "3 HEROES", "GEAR", "HEROES", "10_game_art_png/hero_run.png", 224f, 148f, 54f, true, true, ctrl.OpenGuideHeroes),
            (ColGold, "3 GUNS", "GEAR", "GUNS", "16_popups/png/guide_art_guns_pair.png", 274f, 144f, 60f, false, false, ctrl.OpenGuideGuns),
            (new Color(0.486f, 0.788f, 0.231f, 1f), "+25 HP", "ITEMS", "MEDKIT", "13_shop_komponen/png/artitem_medkit_x1.png", 238f, 184f, 38f, false, true, ctrl.OpenGuideMedkit),
            (new Color(0.306f, 0.761f, 1f, 1f), "+30 AMMO", "ITEMS", "AMMO BOX", "13_shop_komponen/png/artitem_ammo_x1.png", 238f, 184f, 38f, false, true, ctrl.OpenGuideAmmoBox)
        };
        for (int i = 0; i < 6; i++)
        {
            var c = cards[i];
            float cx = x + (i % 3) * (cw + 18f), cy = y + (i / 3) * (ch + 18f);
            GameObject card = new GameObject($"GuideCat_{c.title}", typeof(RectTransform));
            card.transform.SetParent(p.transform, false);
            Place(card.GetComponent<RectTransform>(), cx, cy, cw, ch);

            // Chamfered radial-glow card background matching popup_guide_home.png 1:1
            Image bg = Img(card.transform, "CardBg", $"16_popups/png/guide_home_card_bg_{i}.png", 0f, 0f, cw, ch);
            bg.raycastTarget = true;
            Button b = bg.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.ColorTint;
            b.targetGraphic = bg;
            UnityEventTools.AddPersistentListener(b.onClick, c.act);

            // Top-left chip text sitting inside the dark chamfered chip well
            TextBox(card.transform, "ChipTxt", 16f, 18f, 134f, 34f, c.chip, 16, c.col, TextAlignmentOptions.Center, 12);

            if (c.shadow)
                Img(card.transform, "ArtShadow", "13_rakit_parts/ellipse_black.png", cw * 0.5f - 78f, c.ay + c.ah - 26f, 156f, 24f, false, 0.55f);

            Image art = Img(card.transform, "Art", c.art, cw * 0.5f - c.aw * 0.5f, c.ay, c.aw, c.ah, c.flip);
            art.preserveAspect = true;

            ColorRect(card.transform, "Divider", cw * 0.14f, ch - 88f, cw * 0.72f, 2f, new Color(c.col.r, c.col.g, c.col.b, 0.65f));
            TextBox(card.transform, "Cat", 12f, ch - 80f, cw - 24f, 24f, c.cat, 16, c.col, TextAlignmentOptions.Center, 12);
            TextPairBox(card.transform, "Title", 12f, ch - 56f, cw - 24f, 44f, c.title, 34, Color.white, TextAlignmentOptions.Center, 22);
        }
        return p;
    }

    private static GameObject BuildGuidePageHowToPlay(Transform parent, float x, float y, float w, float h)
    {
        GameObject p = Group("GuidePage_HowToPlay", parent);
        float gh = 104f;
        GameObject goal = SectionBox(p.transform, "GoalBox", x, y, w, gh, "GOAL", null);
        Image hpIc = Img(goal.transform, "GoalIcon", "07_stats_bars/ikon/ikon_hp_heart_chip.png", 20f, 44f, 46f, 46f);
        hpIc.preserveAspect = true;
        TextBox(goal.transform, "GoalTxt", 82f, 42f, w - 102f, 52f, "Complete the mission objective before time runs out. Keep HP above 0 (and above 50% in Mission 3).", 19, Color.white, TextAlignmentOptions.MidlineLeft, 14, true);

        float cy0 = y + gh + 18f, cw = (w - 20f) * 0.5f, ch = (h - gh - 38f) * 0.5f;
        BuildHowControlCard(p.transform, x, cy0, cw, ch, "MOVE", null, "Press W, A, S, D (or Arrows)\nto move up, down, left,\nand right across the road.", "WASD", null);
        BuildHowControlCard(p.transform, x + cw + 20f, cy0, cw, ch, "SHOOT", "16_popups/png/guide_art_mouse_shoot.png", "Hold Left Click or Spacebar\nto shoot zombies ahead.\nAim left/right with cursor.", "SHOOT", null);
        BuildHowControlCard(p.transform, x, cy0 + ch + 20f, cw, ch, "HEAL", "13_shop_komponen/png/artitem_medkit_x1.png", "Press E (or H) to use a\nMedkit and restore +25 HP\n(1.5s cooldown; off in M4).", "ITEM", "E");
        BuildHowControlCard(p.transform, x + cw + 20f, cy0 + ch + 20f, cw, ch, "RELOAD & AMMO", "13_shop_komponen/png/artitem_ammo_x1.png", "Press R to reload magazine.\nPress Q to open an Ammo Box\nfor +30 reserve bullets.", "ITEM", "Q");
        return p;
    }

    private static void BuildHowControlCard(Transform parent, float x, float y, float w, float h, string title, string iconPath, string body, string mode, string keyBadge)
    {
        GameObject box = SectionBox(parent, $"HowCard_{title}", x, y, w, h, title, null);
        ColorRect(box.transform, "VisualBox", 18f, 48f, 224f, h - 66f, ColWell);
        Img(box.transform, "Glow", "13_rakit_parts/glow_red.png", 30f, 54f, 200f, h - 78f, false, 0.5f);
        if (mode == "WASD")
        {
            Keycap(box.transform, "W", 104f, 68f, 48f, 46f, "W", 22);
            Keycap(box.transform, "A", 48f, 122f, 48f, 46f, "A", 22);
            Keycap(box.transform, "S", 104f, 122f, 48f, 46f, "S", 22);
            Keycap(box.transform, "D", 160f, 122f, 48f, 46f, "D", 22);
        }
        else if (mode == "SHOOT")
        {
            Image ic = Img(box.transform, "Icon", iconPath, 32f, 62f, 196f, h - 94f);
            ic.preserveAspect = true;
        }
        else
        {
            Image ic = Img(box.transform, "Icon", iconPath, 38f, 38f, 184f, 140f);
            ic.preserveAspect = true;
            if (!string.IsNullOrEmpty(keyBadge))
            {
                Keycap(box.transform, $"Key_{keyBadge}", 64f, h - 62f, 38f, 34f, keyBadge, 19);
                TagBox(box.transform, "ShopTag", 112f, h - 60f, 84f, 30f, "SHOP", "yellow", 15);
            }
        }
        TextBox(box.transform, "Body", 260f, 54f, w - 280f, h - 76f, body, 20, ColBody, TextAlignmentOptions.MidlineLeft, 14, true);
    }

    private static GameObject BuildGuidePageMissions(Transform parent, float x, float y, float w, float h)
    {
        GameObject p = Group("GuidePage_Missions", parent);
        float th = 418f;
        GameObject tbl = SectionBox(p.transform, "AllMissionsBox", x, y, w, th, "ALL MISSIONS", null);
        TextBox(tbl.transform, "ColMap", 360f, 14f, 150f, 26f, "MAP", 15, ColMuted, TextAlignmentOptions.MidlineLeft, 11);
        TextBox(tbl.transform, "ColObj", 550f, 14f, 260f, 26f, "OBJECTIVE", 15, ColMuted, TextAlignmentOptions.MidlineLeft, 11);
        TextBox(tbl.transform, "ColTime", 860f, 14f, 140f, 26f, "TIME", 15, ColMuted, TextAlignmentOptions.MidlineLeft, 11);
        TextBox(tbl.transform, "ColRew", w - 160f, 14f, 136f, 26f, "REWARD", 15, ColMuted, TextAlignmentOptions.MidlineRight, 11);

        for (int i = 0; i < 5; i++)
        {
            int n = i + 1;
            float ry = 48f + i * 72f;
            ColorRect(tbl.transform, $"Row_{n}", 16f, ry, w - 32f, 62f, ColWell);
            Img(tbl.transform, $"Hex_{n}", $"13_rakit_parts/pin_hex_{n}.png", 30f, ry + 6f, 46f, 50f).preserveAspect = true;
            Img(tbl.transform, $"Ic_{n}", MissionPinIcons[n], 40f, ry + 16f, 26f, 26f).preserveAspect = true;
            TextBox(tbl.transform, $"M_{n}", 94f, ry + 4f, 220f, 30f, $"MISSION {n}", 22, Color.white, TextAlignmentOptions.MidlineLeft, 15);
            TextBox(tbl.transform, $"D_{n}", 94f, ry + 34f, 220f, 22f, MissionDiffs[n], 15, MissionColors[n], TextAlignmentOptions.MidlineLeft, 11);
            TextBox(tbl.transform, $"Map_{n}", 360f, ry, 180f, 62f, OutbreakUIManager.IsDuskMission(n) ? "MAP 2 • DUSK" : "MAP 1 • CITY", 18, ColSoft, TextAlignmentOptions.MidlineLeft, 13);
            TextBox(tbl.transform, $"Obj_{n}", 550f, ry, 300f, 62f, MissionGuideObjs[n], 20, Color.white, TextAlignmentOptions.MidlineLeft, 13);
            TextBox(tbl.transform, $"Tm_{n}", 860f, ry, 140f, 62f, MissionGuideTimes[n], 20, Color.white, TextAlignmentOptions.MidlineLeft, 13);
            TextBox(tbl.transform, $"Rw_{n}", w - 180f, ry, 154f, 62f, MissionGuideRewards[n], 24, ColGold, TextAlignmentOptions.MidlineRight, 16);
        }

        float by = y + th + 16f, bh = h - th - 16f, bw = (w - 20f) * 0.5f;
        GameObject stBox = SectionBox(p.transform, "StarsInfoBox", x, by, bw, bh, "STARS", "max 3 per mission");
        string[] sRules = { "Clear the mission", "Clear with HP above 50%", "Clear with 30+ sec left" };
        for (int i = 0; i < 3; i++)
        {
            float ry = 48f + i * 54f;
            ColorRect(stBox.transform, $"SR_{i}", 16f, ry, bw - 32f, 46f, ColWell);
            for (int s = 0; s < 3; s++)
                Img(stBox.transform, $"S_{i}_{s}", s <= i ? "06_icons_ui/png/star_filled.png" : "06_icons_ui/png/star_empty.png", 26f + s * 24f, ry + 12f, 22f, 22f).preserveAspect = true;
            TextBox(stBox.transform, $"ST_{i}", 108f, ry, bw - 134f, 46f, sRules[i], 18, Color.white, TextAlignmentOptions.MidlineLeft, 13);
        }

        GameObject gkBox = SectionBox(p.transform, "GoodToKnowBox", x + bw + 20f, by, bw, bh, "GOOD TO KNOW", null);
        string[] tips =
        {
            "Clear a mission to unlock the next one.",
            "Replay cleared missions for more stars (30% cash).",
            "Stars unlock new profile backgrounds."
        };
        for (int i = 0; i < 3; i++)
        {
            float ry = 48f + i * 54f;
            ColorRect(gkBox.transform, $"GK_{i}", 16f, ry, bw - 32f, 46f, ColWell);
            ColorRect(gkBox.transform, $"GKB_{i}", 26f, ry + 17f, 8f, 12f, ColDarah);
            TextBox(gkBox.transform, $"GKT_{i}", 46f, ry, bw - 74f, 46f, tips[i], 17, ColBody, TextAlignmentOptions.MidlineLeft, 12);
        }
        return p;
    }

    private static GameObject BuildGuidePageHeroesGrid(Transform parent, float x, float y, float w, float h, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject p = Group("GuidePage_HeroesGrid", parent);
        BuildFilterRow(p.transform, x, y, new[] { "ALL", "OWNED", "LOCKED" }, new UnityAction[] { ctrl.GuideHeroFilterOwn0, ctrl.GuideHeroFilterOwn1, ctrl.GuideHeroFilterOwn2 }, so, "heroFilter1Images", "heroFilter1Texts");
        BuildFilterRow(p.transform, x, y + 50f, new[] { "ALL ROLES", "BALANCED", "FAST", "TANK" }, new UnityAction[] { ctrl.GuideHeroFilterRole0, ctrl.GuideHeroFilterRole1, ctrl.GuideHeroFilterRole2, ctrl.GuideHeroFilterRole3 }, so, "heroFilter2Images", "heroFilter2Texts");
        ColorRect(p.transform, "Line", x, y + 104f, w, 3f, new Color(0.18f, 0.18f, 0.20f, 1f));

        string[] names = { "ALEKK", "ERIKA", "HANK" };
        string[] arts = { "10_game_art_png/hero_run.png", "10_game_art_png/erika_run.png", "10_game_art_png/hank_run.png" };
        UnityAction[] opens = { ctrl.OpenGuideHeroDetail0, ctrl.OpenGuideHeroDetail1, ctrl.OpenGuideHeroDetail2 };
        BuildGuideGearCards(p.transform, x, y + 124f, true, names, arts, opens, so.FindProperty("heroGridCards"));

        Img(p.transform, "LegChk", "06_icons_ui/png/check_badge.png", x, y + h - 38f, 24f, 24f);
        TextBox(p.transform, "LegTxt", x + 32f, y + h - 40f, w - 40f, 28f, "Equipped  •  All 3 heroes are playable! Click any hero for stats & details.", 17, ColMuted, TextAlignmentOptions.MidlineLeft, 12);
        return p;
    }

    private static GameObject BuildGuidePageGunsGrid(Transform parent, float x, float y, float w, float h, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject p = Group("GuidePage_GunsGrid", parent);
        BuildFilterRow(p.transform, x, y, new[] { "ALL", "OWNED", "LOCKED" }, new UnityAction[] { ctrl.GuideGunFilterOwn0, ctrl.GuideGunFilterOwn1, ctrl.GuideGunFilterOwn2 }, so, "gunFilter1Images", "gunFilter1Texts");
        BuildFilterRow(p.transform, x, y + 50f, new[] { "ALL TYPES", "REVOLVER", "RIFLE", "SHOTGUN" }, new UnityAction[] { ctrl.GuideGunFilterType0, ctrl.GuideGunFilterType1, ctrl.GuideGunFilterType2, ctrl.GuideGunFilterType3 }, so, "gunFilter2Images", "gunFilter2Texts");
        ColorRect(p.transform, "Line", x, y + 104f, w, 3f, new Color(0.18f, 0.18f, 0.20f, 1f));

        string[] names = { "LUCKY", "HAZMAT", "BUTCHER" };
        string[] arts = { "17_senjata/png/gun_lucky.png", "17_senjata/png/gun_hazmat.png", "17_senjata/png/gun_butcher.png" };
        UnityAction[] opens = { ctrl.OpenGuideGunDetail0, ctrl.OpenGuideGunDetail1, ctrl.OpenGuideGunDetail2 };
        BuildGuideGearCards(p.transform, x, y + 124f, false, names, arts, opens, so.FindProperty("gunGridCards"));

        Img(p.transform, "LegChk", "06_icons_ui/png/check_badge.png", x, y + h - 38f, 24f, 24f);
        TextBox(p.transform, "LegTxt", x + 32f, y + h - 40f, w - 40f, 28f, "Equipped  •  HAZMAT unlocks on Day 7 Daily Chest, BUTCHER costs 1.500 Cash.", 17, ColMuted, TextAlignmentOptions.MidlineLeft, 12);
        return p;
    }

    private static void BuildFilterRow(Transform parent, float x, float y, string[] labels, UnityAction[] actions, SerializedObject so, string imgsProp, string txtsProp)
    {
        var imgs = new Image[labels.Length];
        var txts = new TextMeshProUGUI[labels.Length];
        float cx = x;
        for (int i = 0; i < labels.Length; i++)
        {
            float w = Mathf.Max(82f, labels[i].Length * 13f + 34f);
            ColorRect(parent, $"FOut_{labels[i]}", cx - 2f, y - 2f, w + 4f, 42f, ColInk);
            Image bg = ColorRect(parent, $"FBg_{labels[i]}", cx, y, w, 38f, i == 0 ? new Color(0.82f, 0.12f, 0.12f, 1f) : new Color(0.11f, 0.11f, 0.125f, 1f));
            bg.raycastTarget = true;
            Button b = bg.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            UnityEventTools.AddPersistentListener(b.onClick, actions[i]);
            imgs[i] = bg;
            txts[i] = TextBox(parent, $"FTxt_{labels[i]}", cx + 4f, y, w - 8f, 38f, labels[i], 18, i == 0 ? Color.white : ColSoft, TextAlignmentOptions.Center, 12);
            cx += w + 12f;
        }
        AssignArray(so.FindProperty(imgsProp), imgs);
        AssignArray(so.FindProperty(txtsProp), txts);
    }

    private static void BuildGuideGearCards(Transform parent, float x, float y, bool isHero, string[] names, string[] arts, UnityAction[] opens, SerializedProperty prop)
    {
        prop.arraySize = 3;
        float cw = 236f, ch = 292f, gap = 22f;
        for (int i = 0; i < 3; i++)
        {
            GameObject card = new GameObject($"GuideCard_{names[i]}", typeof(RectTransform));
            card.transform.SetParent(parent, false);
            Place(card.GetComponent<RectTransform>(), x + i * (cw + gap), y, cw, ch);

            Image frame = ColorRect(card.transform, "Frame", 0f, 0f, cw, ch, ColDarah);
            Image inner = ColorRect(card.transform, "Inner", 8f, 8f, cw - 16f, ch - 16f, ColDarkBox);
            inner.raycastTarget = true;
            Button b = inner.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            UnityEventTools.AddPersistentListener(b.onClick, opens[i]);

            Image art = isHero
                ? Img(card.transform, "Art", arts[i], 16f, 44f, cw - 32f, 148f, true)
                : FitImg(card.transform, "Art", Sp(arts[i]), cw * 0.5f, 118f, 184f, 130f);
            art.preserveAspect = true;

            Image lockIc = Img(card.transform, "Lock", "13_rakit_parts/lock_icon.png", cw * 0.5f - 24f, 88f, 48f, 56f);
            lockIc.gameObject.SetActive(false);

            Image chk = Img(card.transform, "Check", "06_icons_ui/png/check_badge.png", cw - 36f, 8f, 28f, 28f);
            GameObject pChip = LocalGroup("PriceChip", card.transform, cw, ch);
            ColorRect(pChip.transform, "Bg", 38f, ch - 94f, cw - 76f, 32f, ColWell);
            TextMeshProUGUI pTxt = TextBox(pChip.transform, "Txt", 42f, ch - 94f, cw - 84f, 32f, "1.500", 16, ColGold, TextAlignmentOptions.Center, 11);
            pChip.SetActive(false);

            TextMeshProUGUI nm = TextBox(card.transform, "Name", 12f, ch - 54f, cw - 24f, 40f, names[i], 28, Color.white, TextAlignmentOptions.Center, 18);

            SerializedProperty el = prop.GetArrayElementAtIndex(i);
            el.FindPropertyRelative("root").objectReferenceValue = card;
            el.FindPropertyRelative("frameImage").objectReferenceValue = frame;
            el.FindPropertyRelative("artImage").objectReferenceValue = art;
            el.FindPropertyRelative("lockIcon").objectReferenceValue = lockIc.gameObject;
            el.FindPropertyRelative("nameText").objectReferenceValue = nm;
            el.FindPropertyRelative("checkBadge").objectReferenceValue = chk.gameObject;
            el.FindPropertyRelative("priceChip").objectReferenceValue = pChip;
            el.FindPropertyRelative("priceText").objectReferenceValue = pTxt;
        }
    }

    private static GameObject BuildGuidePageGearDetail(Transform parent, float x, float y, float w, float h, bool isHero, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject p = Group(isHero ? "GuidePage_HeroesDetail" : "GuidePage_GunsDetail", parent);
        float lw = 420f, rx = x + lw + 20f, rw = w - lw - 20f;

        GameObject leftBox = SectionBox(p.transform, "DetailLeft", x, y, lw, h, "", null);
        ColorRect(leftBox.transform, "ArtWell", 16f, 16f, lw - 32f, 250f, ColWell);
        Img(leftBox.transform, "Glow", "13_rakit_parts/glow_red.png", lw * 0.5f - 110f, 30f, 220f, 220f, false, 0.55f);
        Image dArt = isHero
            ? Img(leftBox.transform, "DetailArt", "10_game_art_png/hero_run.png", 40f, 44f, lw - 80f, 200f, true)
            : FitImg(leftBox.transform, "DetailArt", Sp("17_senjata/png/gun_lucky.png"), lw * 0.5f, 140f, 320f, 180f);
        dArt.preserveAspect = true;
        so.FindProperty(isHero ? "heroDetailArtImage" : "gunDetailArtImage").objectReferenceValue = dArt;

        AssignArray(so.FindProperty(isHero ? "heroDetailNameTexts" : "gunDetailNameTexts"),
            TextPairBox(leftBox.transform, "DetailName", 16f, 276f, lw - 32f, 48f, isHero ? "ALEKK" : "LUCKY", 40, Color.white, TextAlignmentOptions.Center, 24));

        // 2 status tags
        ColorRect(leftBox.transform, "Tag1Bg", lw * 0.5f - 134f, 330f, 126f, 30f, ColHazard);
        so.FindProperty(isHero ? "heroDetailTag1Text" : "gunDetailTag1Text").objectReferenceValue = TextBox(leftBox.transform, "Tag1Txt", lw * 0.5f - 134f, 330f, 126f, 30f, isHero ? "BALANCED" : "REVOLVER", 15, ColInk, TextAlignmentOptions.Center, 11);
        Image t2Bg = ColorRect(leftBox.transform, "Tag2Bg", lw * 0.5f + 8f, 330f, 126f, 30f, ColToxic);
        so.FindProperty(isHero ? "heroDetailTag2Bg" : "gunDetailTag2Bg").objectReferenceValue = t2Bg;
        so.FindProperty(isHero ? "heroDetailTag2Text" : "gunDetailTag2Text").objectReferenceValue = TextBox(leftBox.transform, "Tag2Txt", lw * 0.5f + 8f, 330f, 126f, 30f, "EQUIPPED", 15, Color.white, TextAlignmentOptions.Center, 11);

        // 3 stat bar rows (16 segments each)
        string[] statLbls = isHero ? new[] { "HP", "ATK", "SPD" } : new[] { "DMG", "AMMO", "F.RATE" };
        SerializedProperty statsProp = so.FindProperty(isHero ? "heroDetailStatRows" : "gunDetailStatRows");
        statsProp.arraySize = 3;
        for (int r = 0; r < 3; r++)
        {
            float sy = 382f + r * 58f;
            ColorRect(leftBox.transform, $"SRow_{r}", 16f, sy, lw - 32f, 48f, ColWell);
            TextBox(leftBox.transform, $"SLbl_{r}", 26f, sy, 74f, 48f, statLbls[r], 16, ColMuted, TextAlignmentOptions.MidlineLeft, 12);
            var segs = new Image[16];
            float sx0 = 104f, segW = 11f, sgap = 3f;
            for (int s = 0; s < 16; s++)
                segs[s] = ColorRect(leftBox.transform, $"Seg_{r}_{s}", sx0 + s * (segW + sgap), sy + 13f, segW, 22f, ColSegOff);
            TextMeshProUGUI vTxt = TextBox(leftBox.transform, $"SVal_{r}", lw - 96f, sy, 74f, 48f, "100", 22, Color.white, TextAlignmentOptions.MidlineRight, 14);
            SerializedProperty el = statsProp.GetArrayElementAtIndex(r);
            AssignArray(el.FindPropertyRelative("segments"), segs);
            el.FindPropertyRelative("valueText").objectReferenceValue = vTxt;
        }

        // Right column: ABOUT + STATS EXPLAINED + ALL HEROES/GUNS roster
        GameObject abBox = SectionBox(p.transform, "AboutBox", rx, y, rw, 126f, "ABOUT", null);
        so.FindProperty(isHero ? "heroDetailAboutText" : "gunDetailAboutText").objectReferenceValue = TextBox(abBox.transform, "AboutTxt", 20f, 44f, rw - 40f, 74f, "", 18, ColBody, TextAlignmentOptions.TopLeft, 13, true);

        GameObject exBox = SectionBox(p.transform, "ExplainBox", rx, y + 140f, rw, 174f, "STATS EXPLAINED", null);
        string[] expls = isHero
            ? new[] { "HP  -  Max health in missions (also sets 50% star threshold)", "ATK  -  Scales all weapon bullet damage", "SPD  -  Movement speed across the street lanes" }
            : new[] { "DMG  -  Base damage per shot (multiplied by Hero ATK)", "AMMO  -  Magazine capacity before reloading (press R)", "F.RATE  -  Shots per minute while firing" };
        for (int e = 0; e < 3; e++)
        {
            float ey = 46f + e * 40f;
            ColorRect(exBox.transform, $"ERow_{e}", 16f, ey, rw - 32f, 34f, ColWell);
            ColorRect(exBox.transform, $"EB_{e}", 26f, ey + 11f, 8f, 12f, ColDarah);
            TextBox(exBox.transform, $"ET_{e}", 44f, ey, rw - 72f, 34f, expls[e], 17, ColBody, TextAlignmentOptions.MidlineLeft, 12);
        }

        float ry0 = y + 328f, rh = h - 328f;
        GameObject listBox = SectionBox(p.transform, "RosterBox", rx, ry0, rw, rh, isHero ? "ALL HEROES" : "ALL GUNS", isHero ? "All 3 heroes playable from start" : "Unlock HAZMAT on Day 7 or buy BUTCHER");
        string[] rNames = isHero ? new[] { "ALEKK", "ERIKA", "HANK" } : new[] { "LUCKY", "HAZMAT", "BUTCHER" };
        string[] rSubs = isHero ? new[] { "Balanced all-rounder (100 HP)", "Fast specialist + custom rifle/shotgun sprites", "Heavy tank (160 HP, highest damage)" }
                                : new[] { "Starter revolver (25 DMG, 30 mag)", "Rapid assault rifle (Day 7 Daily Chest)", "7-pellet shotgun (1.500 Cash)" };
        string[] rArts = isHero ? new[] { "10_game_art_png/hero_run.png", "10_game_art_png/erika_run.png", "10_game_art_png/hank_run.png" }
                                : new[] { "17_senjata/png/gun_lucky.png", "17_senjata/png/gun_hazmat.png", "17_senjata/png/gun_butcher.png" };
        UnityAction[] rClicks = isHero
            ? new UnityAction[] { ctrl.OpenGuideHeroDetail0, ctrl.OpenGuideHeroDetail1, ctrl.OpenGuideHeroDetail2 }
            : new UnityAction[] { ctrl.OpenGuideGunDetail0, ctrl.OpenGuideGunDetail1, ctrl.OpenGuideGunDetail2 };

        var rBorders = new Image[3];
        var rStTxts = new TextMeshProUGUI[3];
        var rStBgs = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            float ly = 46f + i * 74f;
            GameObject row = new GameObject($"RRow_{i}", typeof(RectTransform));
            row.transform.SetParent(listBox.transform, false);
            Place(row.GetComponent<RectTransform>(), 16f, ly, rw - 32f, 66f);
            rBorders[i] = ColorRect(row.transform, "Bdr", -3f, -3f, rw - 26f, 72f, ColInk);
            Image rbg = ColorRect(row.transform, "Bg", 0f, 0f, rw - 32f, 66f, ColWell);
            rbg.raycastTarget = true;
            Button rb = rbg.gameObject.AddComponent<Button>();
            rb.transition = Selectable.Transition.None;
            UnityEventTools.AddPersistentListener(rb.onClick, rClicks[i]);

            Image ic = Img(row.transform, "Ic", rArts[i], 10f, 8f, 78f, 50f, isHero);
            ic.preserveAspect = true;
            TextBox(row.transform, "Nm", 102f, 6f, 240f, 28f, rNames[i], 21, Color.white, TextAlignmentOptions.MidlineLeft, 15);
            TextBox(row.transform, "Sub", 102f, 34f, rw - 290f, 24f, rSubs[i], 15, ColSoft, TextAlignmentOptions.MidlineLeft, 11);
            rStBgs[i] = ColorRect(row.transform, "StBg", rw - 178f, 18f, 134f, 30f, ColToxic);
            rStTxts[i] = TextBox(row.transform, "StTxt", rw - 176f, 18f, 130f, 30f, "OWNED", 14, Color.white, TextAlignmentOptions.Center, 10);
        }
        AssignArray(so.FindProperty(isHero ? "heroDetailRosterBorders" : "gunDetailRosterBorders"), rBorders);
        AssignArray(so.FindProperty(isHero ? "heroDetailRosterStatusTexts" : "gunDetailRosterStatusTexts"), rStTxts);
        AssignArray(so.FindProperty(isHero ? "heroDetailRosterStatusBgs" : "gunDetailRosterStatusBgs"), rStBgs);
        return p;
    }

    private static GameObject BuildGuidePageItem(Transform parent, float x, float y, float w, float h, bool isMedkit)
    {
        GameObject p = Group(isMedkit ? "GuidePage_Medkit" : "GuidePage_AmmoBox", parent);
        float lw = 420f, rx = x + lw + 20f, rw = w - lw - 20f;

        GameObject leftBox = SectionBox(p.transform, "ItemLeft", x, y, lw, h, "", null);
        ColorRect(leftBox.transform, "ArtWell", 16f, 16f, lw - 32f, 250f, ColWell);
        Img(leftBox.transform, "Glow", isMedkit ? "13_rakit_parts/glow_yellow.png" : "13_rakit_parts/glow_red.png", lw * 0.5f - 100f, 38f, 200f, 200f, false, 0.5f);
        Img(leftBox.transform, "Art", isMedkit ? "13_shop_komponen/png/artitem_medkit_x1.png" : "13_shop_komponen/png/artitem_ammo_x1.png", lw * 0.5f - 85f, 54f, 170f, 170f).preserveAspect = true;
        TextPairBox(leftBox.transform, "Name", 16f, 276f, lw - 32f, 48f, isMedkit ? "MEDKIT" : "AMMO BOX", 40, Color.white, TextAlignmentOptions.Center, 24);
        ColorRect(leftBox.transform, "Tag1", lw * 0.5f - 110f, 330f, 96f, 30f, new Color(0.20f, 0.20f, 0.22f, 1f));
        TextBox(leftBox.transform, "Tag1T", lw * 0.5f - 110f, 330f, 96f, 30f, "ITEM", 15, Color.white, TextAlignmentOptions.Center, 11);
        ColorRect(leftBox.transform, "Tag2", lw * 0.5f + 4f, 330f, 108f, 30f, ColHazard);
        TextBox(leftBox.transform, "Tag2T", lw * 0.5f + 4f, 330f, 108f, 30f, isMedkit ? "KEY E / H" : "KEY Q", 15, ColInk, TextAlignmentOptions.Center, 11);

        var facts = isMedkit
            ? new[] { ("EFFECT", "+25 HP", ColGreen), ("KEY", "E / H", Color.white), ("PRICE", "60", ColGold), ("PACK x5", "220", ColGold) }
            : new[] { ("EFFECT", "+30 AMMO", new Color(0.435f, 0.776f, 1f, 1f)), ("KEY", "Q", Color.white), ("PRICE", "40", ColGold), ("PACK +120", "120", ColGold) };
        for (int i = 0; i < facts.Length; i++)
        {
            float fy = 382f + i * 54f;
            ColorRect(leftBox.transform, $"Fact_{i}", 16f, fy, lw - 32f, 46f, ColWell);
            TextBox(leftBox.transform, $"FL_{i}", 28f, fy, 150f, 46f, facts[i].Item1, 16, ColMuted, TextAlignmentOptions.MidlineLeft, 12);
            TextBox(leftBox.transform, $"FV_{i}", 180f, fy, lw - 208f, 46f, facts[i].Item2, 22, facts[i].Item3, TextAlignmentOptions.MidlineRight, 14);
        }

        GameObject abBox = SectionBox(p.transform, "AboutBox", rx, y, rw, 124f, "ABOUT", null);
        TextBox(abBox.transform, "Txt", 20f, 44f, rw - 40f, 70f,
            isMedkit ? "A first-aid kit for the road.\nRestores +25 HP instantly during a mission (1.5s cooldown)."
                     : "A steel box packed with 30 reserve bullets.\nPress Q to unpack +30 ammo into your reserve, then reload with R.",
            19, ColBody, TextAlignmentOptions.TopLeft, 14, true);

        GameObject howBox = SectionBox(p.transform, "HowBox", rx, y + 138f, rw, 186f, "HOW TO USE", null);
        string[] steps = isMedkit
            ? new[] { "Buy it in the SHOP or claim it from Daily Rewards.", "During a mission, press E (or H) to heal immediately.", "Restores +25 HP up to your hero's max HP (disabled in Mission 4)." }
            : new[] { "Buy boxes in the SHOP or claim one on Day 5 Daily Reward.", "During a mission, press Q to open a box (+30 reserve ammo).", "Press R (or empty the mag) to reload from reserve." };
        for (int i = 0; i < 3; i++)
        {
            float sy = 46f + i * 44f;
            ColorRect(howBox.transform, $"S_{i}", 16f, sy, rw - 32f, 38f, ColWell);
            ColorRect(howBox.transform, $"NumBg_{i}", 26f, sy + 7f, 24f, 24f, ColDarah);
            TextBox(howBox.transform, $"Num_{i}", 26f, sy + 7f, 24f, 24f, (i + 1).ToString(), 15, Color.white, TextAlignmentOptions.Center, 11);
            TextBox(howBox.transform, $"Step_{i}", 60f, sy, rw - 88f, 38f, steps[i], 17, ColBody, TextAlignmentOptions.MidlineLeft, 12);
        }

        GameObject whereBox = SectionBox(p.transform, "WhereBox", rx, y + 338f, rw, 186f, "WHERE TO GET", null);
        var sources = isMedkit
            ? new[] { ("SHOP", "MEDKIT x1  •  x3 (140)", "60"), ("SHOP", "MEDKIT PACK x5", "220"), ("DAILY", "Day 3  •  Day 6", "FREE") }
            : new[] { ("SHOP", "AMMO BOX (+30)", "40"), ("SHOP", "AMMO PACK (+120)", "120"), ("DAILY", "Day 5", "FREE") };
        for (int i = 0; i < 3; i++)
        {
            float wy = 46f + i * 44f;
            ColorRect(whereBox.transform, $"W_{i}", 16f, wy, rw - 32f, 38f, ColWell);
            bool isShop = sources[i].Item1 == "SHOP";
            ColorRect(whereBox.transform, $"TagBg_{i}", 24f, wy + 6f, 80f, 26f, isShop ? ColHazard : ColToxic);
            TextBox(whereBox.transform, $"Tag_{i}", 24f, wy + 6f, 80f, 26f, sources[i].Item1, 14, isShop ? ColInk : Color.white, TextAlignmentOptions.Center, 10);
            TextBox(whereBox.transform, $"What_{i}", 116f, wy, rw - 240f, 38f, sources[i].Item2, 18, ColBody, TextAlignmentOptions.MidlineLeft, 12);
            TextBox(whereBox.transform, $"Price_{i}", rw - 130f, wy, 102f, 38f, sources[i].Item3, 21, sources[i].Item3 == "FREE" ? ColGreen : ColGold, TextAlignmentOptions.MidlineRight, 14);
        }

        float tipY = y + 538f;
        GameObject tipBox = SectionBox(p.transform, "TipBox", rx, tipY, rw, h - 538f, "TIP", null);
        TextBox(tipBox.transform, "TipTxt", 20f, 42f, rw - 40f, h - 586f,
            isMedkit ? "Use a Medkit before dropping below 50% HP so you keep your 2-star & 3-star rating!"
                     : "Watch your ammo counter in the top-left HUD and press Q before running dry!",
            18, Color.white, TextAlignmentOptions.MidlineLeft, 13, true);
        return p;
    }

    // ===================== POPUP 5: BATTLEPASS COMING SOON =====================

    private static void BuildBattlepassPopup(Transform parent, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject pop = Group("Popup_Battlepass", parent);
        float bx = 330f, by = 210f, bw = 1260f, bh = 650f;
        GameObject panel = SectionBox(pop.transform, "BattlepassPanel", bx, by, bw, bh, "", null);

        // Gold angled header bar
        ColorRect(panel.transform, "HeaderBg", 0f, 0f, 560f, 74f, ColHazard);
        ColorRect(panel.transform, "HeaderBot", 0f, 70f, bw, 5f, ColInk);
        Img(panel.transform, "PassIcon", "06_icons_ui/png/art_battlepass_badge.png", 18f, 10f, 54f, 54f).preserveAspect = true;
        TextBox(panel.transform, "Title", 84f, 12f, 440f, 52f, "BATTLEPASS", 38, ColInk, TextAlignmentOptions.MidlineLeft, 24);
        SpriteBtn(panel.transform, "Btn_CloseBP", Sp("04_buttons/png/btn_close_red.png"), bw - 68f, -24f, 88f, 96f, ctrl.CloseActivePopup);

        TextBox(panel.transform, "Sub", 32f, 94f, bw - 64f, 28f, "SEASON 1  •  REWARD TRACK PREVIEW", 19, ColMuted, TextAlignmentOptions.MidlineLeft, 14);

        // 6 locked reward preview slots
        var track = new (string lvl, string art, string amt)[]
        {
            ("LVL 1", "13_shop_komponen/png/artitem_cash_x1.png", "+100"),
            ("LVL 2", "13_shop_komponen/png/artitem_medkit_x1.png", "x2"),
            ("LVL 3", "13_shop_komponen/png/artitem_ammo_x1.png", "x2"),
            ("LVL 4", "13_shop_komponen/png/artitem_medkit_x3.png", "x1"),
            ("LVL 5", "13_shop_komponen/png/artitem_cash_x2.png", "+300"),
            ("LVL 6", "13_shop_komponen/png/artitem_revive.png", "x1")
        };
        float cw = (bw - 64f - 5f * 16f) / 6f, ch = 224f;
        for (int i = 0; i < 6; i++)
        {
            float cx = 32f + i * (cw + 16f), cy = 136f;
            ColorRect(panel.transform, $"BPOut_{i}", cx - 3f, cy - 3f, cw + 6f, ch + 6f, ColInk);
            ColorRect(panel.transform, $"BPBg_{i}", cx, cy, cw, ch, ColWell);
            ColorRect(panel.transform, $"BPHdr_{i}", cx, cy, cw, 38f, new Color(0.18f, 0.18f, 0.20f, 1f));
            TextBox(panel.transform, $"BPLvl_{i}", cx, cy, cw, 38f, track[i].lvl, 19, ColSoft, TextAlignmentOptions.Center, 13);
            Img(panel.transform, $"BPArt_{i}", track[i].art, cx + cw * 0.5f - 48f, cy + 56f, 96f, 96f, false, 0.55f).preserveAspect = true;
            Img(panel.transform, $"BPLock_{i}", "13_rakit_parts/lock_icon.png", cx + cw - 34f, cy + 44f, 22f, 26f);
            TextBox(panel.transform, $"BPAmt_{i}", cx, cy + ch - 44f, cw, 34f, track[i].amt, 22, ColBody, TextAlignmentOptions.Center, 15);
        }

        // Diagonal COMING SOON hazard stamp
        Image stamp = Img(panel.transform, "ComingSoonStamp", "16_popups/png/coming_soon_stamp.png", bw * 0.5f - 310f, 176f, 620f, 146f);
        stamp.preserveAspect = true;

        TextBox(panel.transform, "Msg1", 40f, 408f, bw - 80f, 34f, "Season rewards are on the way. Check back after the next update!", 23, Color.white, TextAlignmentOptions.Center, 15);
        TextBox(panel.transform, "Msg2", 40f, 448f, bw - 80f, 28f, "Complete missions to earn XP and unlock rewards level by level.", 19, ColMuted, TextAlignmentOptions.Center, 13);
        Btn(panel.transform, "Btn_GotIt", bw * 0.5f - 170f, bh - 110f, 340f, 76f, "GOT IT", "green", "L", 36, ctrl.CloseActivePopup);

        pop.SetActive(false);
        so.FindProperty("battlepassPopupRoot").objectReferenceValue = pop;
    }

    // ===================== SHARED EDITOR BUILDER HELPERS =====================

    private static Sprite Sp(string relPath) => AssetDatabase.LoadAssetAtPath<Sprite>(Kit + relPath);

    private static void SetSpriteArray(SerializedObject so, string propName, string[] relPaths)
    {
        SerializedProperty p = so.FindProperty(propName);
        p.arraySize = relPaths.Length;
        for (int i = 0; i < relPaths.Length; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = Sp(relPaths[i]);
    }

    private static void AssignArray<T>(SerializedProperty prop, T[] items) where T : Object
    {
        prop.arraySize = items.Length;
        for (int i = 0; i < items.Length; i++) prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
    }

    private static Transform Find(Transform root, string name)
    {
        if (root == null) return null;
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
    }

    private static Transform FindPrefix(Transform root, string prefix)
    {
        if (root == null) return null;
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            if (t.name.StartsWith(prefix)) return t;
        return null;
    }

    private static void DestroyChildIfExists(Transform parent, string name)
    {
        Transform t = parent.Find(name);
        if (t != null) Undo.DestroyObjectImmediate(t.gameObject);
    }

    private static void Place(RectTransform rt, float x, float y, float w, float h)
    {
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x + w * 0.5f, -(y + h * 0.5f));
    }

    private static GameObject Group(string name, Transform parent)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        Place(obj.GetComponent<RectTransform>(), 0f, 0f, 1920f, 1080f);
        return obj;
    }

    private static GameObject LocalGroup(string name, Transform parent, float w, float h)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        Place(obj.GetComponent<RectTransform>(), 0f, 0f, w, h);
        return obj;
    }

    private static GameObject SectionBox(Transform parent, string name, float x, float y, float w, float h, string title, string rightLabel)
    {
        return SectionBox(parent, name, x, y, w, h, title, rightLabel, out _);
    }

    private static GameObject SectionBox(Transform parent, string name, float x, float y, float w, float h, string title, string rightLabel, out TextMeshProUGUI rightText)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform));
        obj.transform.SetParent(parent, false);
        Place(obj.GetComponent<RectTransform>(), x, y, w, h);
        ColorRect(obj.transform, "Outline", -4f, -4f, w + 8f, h + 8f, ColInk);
        ColorRect(obj.transform, "Bg", 0f, 0f, w, h, ColDarkBox);
        if (!string.IsNullOrEmpty(title))
            TextBox(obj.transform, "BoxTitle", 18f, 10f, w * 0.6f, 32f, title, 19, ColGold, TextAlignmentOptions.MidlineLeft, 14);
        rightText = !string.IsNullOrEmpty(rightLabel)
            ? TextBox(obj.transform, "BoxRight", w * 0.45f, 10f, w * 0.55f - 18f, 32f, rightLabel, 17, ColMuted, TextAlignmentOptions.MidlineRight, 12)
            : null;
        return obj;
    }

    private static Image ColorRect(Transform parent, string name, float x, float y, float w, float h, Color col)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        Place(obj.GetComponent<RectTransform>(), x, y, w, h);
        Image img = obj.GetComponent<Image>();
        img.color = col;
        img.raycastTarget = false;
        return img;
    }

    private static Image Img(Transform parent, string name, string relPath, float x, float y, float w, float h, bool flip = false, float alpha = 1f)
    {
        return ImgSp(parent, name, Sp(relPath), x, y, w, h, flip, alpha);
    }

    private static Image ImgSp(Transform parent, string name, Sprite sp, float x, float y, float w, float h, bool flip = false, float alpha = 1f)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        Place(rt, x, y, w, h);
        if (flip) rt.localScale = new Vector3(-1f, 1f, 1f);
        Image img = obj.GetComponent<Image>();
        img.sprite = sp;
        img.color = new Color(1f, 1f, 1f, alpha);
        img.raycastTarget = false;
        return img;
    }

    private static Image FitImg(Transform parent, string name, Sprite sp, float cx, float cy, float maxW, float maxH)
    {
        float k = sp != null ? Mathf.Min(maxW / sp.rect.width, maxH / sp.rect.height) : 1f;
        float w = sp != null ? sp.rect.width * k : maxW;
        float h = sp != null ? sp.rect.height * k : maxH;
        return ImgSp(parent, name, sp, cx - w * 0.5f, cy - h * 0.5f, w, h);
    }

    private static GameObject SpriteBtn(Transform parent, string name, Sprite sp, float x, float y, float w, float h, UnityAction onClick)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        Place(obj.GetComponent<RectTransform>(), x, y, w, h);
        Image img = obj.GetComponent<Image>();
        img.sprite = sp;
        img.raycastTarget = true;
        Button b = obj.GetComponent<Button>();
        b.targetGraphic = img;
        b.transition = Selectable.Transition.ColorTint;
        if (onClick != null) UnityEventTools.AddPersistentListener(b.onClick, onClick);
        return obj;
    }

    private static GameObject Btn(Transform parent, string name, float x, float y, float w, float h, string label, string variant, string sizeKey, int fontSize, UnityAction onClick)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button), typeof(OutbreakButton));
        obj.transform.SetParent(parent, false);
        Place(obj.GetComponent<RectTransform>(), x - 4f, y - 4f, w + 8f, h + 14f);

        Sprite norm = Sp($"15_button_states/png/btn_{variant}_{sizeKey}_normal_blank.png") ?? Sp($"04_buttons/png/btn_{variant}_{sizeKey}_blank.png");
        Sprite hov = Sp($"15_button_states/png/btn_{variant}_{sizeKey}_hover_blank.png");
        Sprite prs = Sp($"15_button_states/png/btn_{variant}_{sizeKey}_pressed_blank.png");
        Sprite dis = Sp($"15_button_states/png/btn_{variant}_{sizeKey}_disabled_blank.png");

        Image img = obj.GetComponent<Image>();
        img.sprite = norm;
        img.type = Image.Type.Sliced;
        if (h < 52f || w < 64f) img.pixelsPerUnitMultiplier = 1.6f;
        img.raycastTarget = true;

        Button b = obj.GetComponent<Button>();
        b.targetGraphic = img;
        if (hov != null || prs != null || dis != null)
        {
            b.transition = Selectable.Transition.SpriteSwap;
            b.spriteState = new SpriteState { highlightedSprite = hov, selectedSprite = hov, pressedSprite = prs, disabledSprite = dis };
        }
        if (onClick != null) UnityEventTools.AddPersistentListener(b.onClick, onClick);

        if (!string.IsNullOrEmpty(label))
        {
            bool darkTxt = variant == "yellow" || variant == "bone";
            Color tc = darkTxt ? ColInk : Color.white;
            if (!darkTxt) CreateBtnLbl(obj.transform, "Shadow", label, fontSize, new Color(0f, 0f, 0f, 0.65f), new Vector2(2.5f, 0f));
            CreateBtnLbl(obj.transform, "Text", label, fontSize, tc, new Vector2(0f, 3f));
        }
        return obj;
    }

    private static GameObject TagBox(Transform parent, string name, float x, float y, float w, float h, string label, string variant, int fontSize)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        obj.transform.SetParent(parent, false);
        Place(obj.GetComponent<RectTransform>(), x - 4f, y - 4f, w + 8f, h + 14f);

        Sprite norm = Sp($"15_button_states/png/btn_{variant}_S_normal_blank.png") ?? Sp($"04_buttons/png/btn_{variant}_S_blank.png");
        Image img = obj.GetComponent<Image>();
        img.sprite = norm;
        img.type = Image.Type.Sliced;
        if (h < 52f || w < 64f) img.pixelsPerUnitMultiplier = 1.6f;
        img.raycastTarget = false;

        if (!string.IsNullOrEmpty(label))
        {
            bool darkTxt = variant == "yellow" || variant == "bone";
            Color tc = darkTxt ? ColInk : Color.white;
            if (!darkTxt) CreateBtnLbl(obj.transform, "Shadow", label, fontSize, new Color(0f, 0f, 0f, 0.65f), new Vector2(2.5f, 0f));
            CreateBtnLbl(obj.transform, "Text", label, fontSize, tc, new Vector2(0f, 3f));
        }
        return obj;
    }

    private static void CreateBtnLbl(Transform parent, string name, string text, int fontSize, Color col, Vector2 offset)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(-12f, 0f);
        rt.anchoredPosition = offset;
        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (_font != null) tmp.font = _font;
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = Mathf.Max(10, fontSize - 10);
        tmp.fontSizeMax = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = col;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;
    }

    private static TextMeshProUGUI TextBox(Transform parent, string name, float x, float y, float w, float h, string content, int fontSize, Color col, TextAlignmentOptions align, int minSize, bool wrap = false)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        Place(obj.GetComponent<RectTransform>(), x, y, w, h);
        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (_font != null) tmp.font = _font;
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = col;
        tmp.alignment = align;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = minSize;
        tmp.fontSizeMax = fontSize;
        tmp.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        tmp.overflowMode = wrap ? TextOverflowModes.Overflow : TextOverflowModes.Ellipsis;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static TextMeshProUGUI[] TextPairBox(Transform parent, string name, float x, float y, float w, float h, string content, int fontSize, Color col, TextAlignmentOptions align, int minSize, bool wrap = false)
    {
        var sh = TextBox(parent, $"{name}_Shadow", x + 3f, y + 4f, w, h, content, fontSize, new Color(0f, 0f, 0f, 0.72f), align, minSize, wrap);
        var fg = TextBox(parent, name, x, y, w, h, content, fontSize, col, align, minSize, wrap);
        return new[] { sh, fg };
    }
}
