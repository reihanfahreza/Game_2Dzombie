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
public static partial class OutbreakV13SceneUpdater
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
    private static readonly string[] MissionPinIcons =
    {
        "",
        "19_ikon_misi/png/ikon_misi_1_highway.png",
        "19_ikon_misi/png/ikon_misi_2_bridge.png",
        "19_ikon_misi/png/ikon_misi_3_water_tower.png",
        "19_ikon_misi/png/ikon_misi_4_downtown.png",
        "19_ikon_misi/png/ikon_misi_5_the_nest.png"
    };
    private static readonly string[] MissionGuideObjs = { "", "KILL 20 ZOMBIE", "SURVIVE 150 SEC", "DEFEND BARRICADE", "SURVIVE TOXIC FOG", "SLAY MUTANT BOSS" };
    private static readonly string[] MissionGuideTimes = { "", "90 SEC", "150 SEC", "180 SEC", "240 SEC", "300 SEC" };
    private static readonly string[] MissionGuideRewards = { "", "+100", "+300", "+650", "+1400", "+3000" };

    private static TMP_FontAsset _font;

    public static int Apply(Transform root, OutbreakUIManager uiManager)
    {
        _font = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
        int changes = 0;

        changes += UpdateHeaders(root);
        changes += UpdateSettingsScreen(root, uiManager);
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

    // 2) Settings screen: Comic-Action v2 Dark Gunmetal Panel + Real Graphic Icons + % Readouts + Controls Tray + Reset
    private static int UpdateSettingsScreen(Transform root, OutbreakUIManager uiManager)
    {
        Transform settings = Find(root, "07_SettingsScreen");
        if (settings == null) return 0;
        int changes = 0;

        // Hide ABOUT tab + yellow hazard strip inside Tabs_Modular
        Transform tabs = settings.Find("Tabs_Modular");
        if (tabs != null)
        {
            foreach (string nm in new[] { "Tab_ABOUT", "TabLbl_ABOUT", "TabLbl_ABOUT_Shadow", "HazardStripe", "TabsHazard" })
            {
                Transform tab = tabs.Find(nm);
                if (tab != null && tab.gameObject.activeSelf)
                {
                    Undo.RecordObject(tab.gameObject, UndoName);
                    tab.gameObject.SetActive(false);
                    changes++;
                }
            }
            foreach (Transform ch in tabs)
            {
                if (ch.name.IndexOf("Hazard", System.StringComparison.OrdinalIgnoreCase) >= 0 && ch.gameObject.activeSelf)
                {
                    Undo.RecordObject(ch.gameObject, UndoName);
                    ch.gameObject.SetActive(false);
                    changes++;
                }
            }
        }

        // Clean background: hide legacy hero showcase and faint skulls
        Transform heroShowcase = settings.Find("SettingsHeroShowcase");
        if (heroShowcase != null) { Undo.DestroyObjectImmediate(heroShowcase.gameObject); changes++; }
        foreach (string skName in new[] { "BgSkullLeft", "BgSkullRight" })
        {
            Transform sk = settings.Find(skName);
            if (sk != null && sk.gameObject.activeSelf)
            {
                Undo.RecordObject(sk.gameObject, UndoName);
                sk.gameObject.SetActive(false);
                changes++;
            }
        }

        Transform panel = settings.Find("SettingsPanel");
        if (panel == null) return changes;

        RectTransform panelRt = panel.GetComponent<RectTransform>();
        if (panelRt != null)
        {
            Undo.RecordObject(panelRt, UndoName);
            panelRt.anchorMin = Vector2.zero;
            panelRt.anchorMax = Vector2.one;
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.offsetMin = Vector2.zero;
            panelRt.offsetMax = Vector2.zero;
        }

        // Destroy previous idempotent v2 decoration layers before re-applying
        DestroyChildIfExists(panel, "SettingsComicV2_Back");
        DestroyChildIfExists(panel, "SettingsComicV2_Extras");

        const float px = 390f, py = 212f, pw = 1140f, ph = 736f;
        float RowY(int i) => py + 98f + i * 94f;
        float rx = px + 36f, rw = pw - 72f;

        // Swap legacy flat cream BonePanel -> Dark Gunmetal Comic Panel
        Transform bone = panel.Find("BonePanel");
        if (bone != null)
        {
            Image bi = bone.GetComponent<Image>();
            RectTransform brt = bone.GetComponent<RectTransform>();
            if (bi != null)
            {
                Sprite darkPanel = Sp("13_rakit_parts/v2_comic_panel_dark.png");
                if (darkPanel != null) { bi.sprite = darkPanel; bi.type = Image.Type.Simple; bi.color = Color.white; }
            }
            if (brt != null) Place(brt, px - 2f, py - 2f, pw + 12f, ph + 12f);
        }

        // Hide legacy red header & dashed dividers
        foreach (Transform ch in panel)
        {
            if (ch.name.StartsWith("SettingsHead") || ch.name.StartsWith("Divider_"))
                ch.gameObject.SetActive(false);
        }

        // Build clean back decoration layer (crimson comic header + 5 dark comic row cards) behind existing controls
        GameObject backLayer = Group("SettingsComicV2_Back", panel);
        backLayer.transform.SetSiblingIndex(bone != null ? bone.GetSiblingIndex() + 1 : 0);

        Img(backLayer.transform, "HeaderRedV2", "13_rakit_parts/v2_comic_header_red.png", px + 4f, py + 4f, pw - 8f, 74f);
        Image gearIc = Img(backLayer.transform, "HeaderGearV2", "10_game_art_png/gear.png", px + 26f, py + 17f, 44f, 44f);
        gearIc.preserveAspect = true;
        TextPairBox(backLayer.transform, "HeaderTitleV2", px + 84f, py + 12f, 420f, 56f, "SETTINGS", 42, Color.white, TextAlignmentOptions.MidlineLeft, 28);

        for (int i = 0; i < 5; i++)
            Img(backLayer.transform, $"RowCardV2_{i}", "13_rakit_parts/v2_comic_row_dark.png", rx - 2f, RowY(i) - 4f, rw + 6f, 84f);

        // Restyle existing 5 row icons & labels in-place (keeps OutbreakUIManager references & localization intact!)
        string[] rowKeys = { "SFX VOLUME", "MUSIC VOLUME", "FULLSCREEN", "HD GRAPHIC", "LANGUAGE" };
        string[] rowIcons =
        {
            "13_rakit_parts/v2_ic_sfx_on.png",
            "13_rakit_parts/v2_ic_music.png",
            "13_rakit_parts/v2_ic_fullscreen.png",
            "13_rakit_parts/v2_ic_hd.png",
            "13_rakit_parts/v2_ic_lang.png"
        };
        for (int i = 0; i < 5; i++)
        {
            float ry = RowY(i);
            Transform icT = panel.Find($"Icon_{rowKeys[i]}");
            if (icT != null)
            {
                Image icImg = icT.GetComponent<Image>();
                Sprite icSp = Sp(rowIcons[i]);
                if (icImg != null && icSp != null) { icImg.sprite = icSp; icImg.preserveAspect = true; icImg.color = Color.white; }
                Place(icT.GetComponent<RectTransform>(), rx + 14f, ry + 8f, 58f, 58f);
            }
            Transform lblT = panel.Find($"Lbl_{rowKeys[i]}");
            if (lblT != null)
            {
                TextMeshProUGUI tmp = lblT.GetComponent<TextMeshProUGUI>();
                if (tmp != null)
                {
                    tmp.color = Color.white;
                    tmp.fontSize = 30;
                    tmp.fontStyle = FontStyles.Bold;
                    tmp.alignment = TextAlignmentOptions.MidlineLeft;
                }
                Place(lblT.GetComponent<RectTransform>(), rx + 90f, ry + 10f, 380f, 54f);
            }
        }

        // Reposition & upgrade SFX / MUSIC volume bars + wire live % readouts
        Sprite segAmber = Sp("13_rakit_parts/v2_comic_seg_amber.png");
        Sprite segCyan = Sp("13_rakit_parts/v2_comic_seg_cyan.png");
        Sprite segOff = Sp("13_rakit_parts/v2_comic_seg_off.png");
        Sprite btnDarkSp = Sp("13_rakit_parts/v2_comic_btn_dark.png");
        Sprite btnGreenSp = Sp("13_rakit_parts/v2_comic_btn_green.png");
        Sprite btnRedSp = Sp("13_rakit_parts/v2_comic_btn_red.png");

        float volX = rx + rw - 492f;
        void LayoutVolume(string grpName, float ry, Sprite onSegSp, int initLit)
        {
            Transform grp = panel.Find(grpName);
            if (grp == null) return;
            Transform minus = grp.Find("Btn_Minus");
            Transform minusBar = grp.Find("MinusBar");
            Transform box = grp.Find("VolumeBox");
            Transform plus = grp.Find("Btn_Plus");
            Transform plusIc = grp.Find("PlusIcon");

            if (minus != null)
            {
                Place(minus.GetComponent<RectTransform>(), volX, ry + 11f, 56f, 54f);
                Image mi = minus.GetComponent<Image>();
                if (mi != null && btnDarkSp != null) { mi.sprite = btnDarkSp; mi.type = Image.Type.Simple; }
            }
            if (minusBar != null) Place(minusBar.GetComponent<RectTransform>(), volX + 16f, ry + 33f, 22f, 7f);

            float bx = volX + 66f, bw = 246f;
            if (box != null) Place(box.GetComponent<RectTransform>(), bx - 4f, ry + 9f, bw + 8f, 58f);
            float gap = 3f;
            float segW = (bw - 24f - 9f * gap) / 10f;
            for (int s = 1; s <= 10; s++)
            {
                Transform st = grp.Find($"Seg_{s}");
                if (st == null) continue;
                Place(st.GetComponent<RectTransform>(), bx + 12f + (s - 1) * (segW + gap), ry + 20f, segW + 4f, 34f);
                Image si = st.GetComponent<Image>();
                if (si != null && onSegSp != null && segOff != null) si.sprite = s <= initLit ? onSegSp : segOff;
            }
            if (plus != null)
            {
                Place(plus.GetComponent<RectTransform>(), volX + 322f, ry + 11f, 56f, 54f);
                Image pi = plus.GetComponent<Image>();
                if (pi != null && btnGreenSp != null) { pi.sprite = btnGreenSp; pi.type = Image.Type.Simple; }
            }
            if (plusIc != null) Place(plusIc.GetComponent<RectTransform>(), volX + 339f, ry + 26f, 22f, 22f);
        }

        LayoutVolume("SfxVolume", RowY(0), segAmber, 7);
        LayoutVolume("MusicVolume", RowY(1), segCyan, 5);

        // Upgrade FULLSCREEN & HD GRAPHIC switches to bold comic switches
        Sprite swOn = Sp("13_rakit_parts/v2_comic_switch_on.png");
        Sprite swOff = Sp("13_rakit_parts/v2_comic_switch_off.png");
        float swX = rx + rw - 196f;
        void LayoutSwitch(string swName, float ry)
        {
            Transform swT = panel.Find(swName);
            if (swT != null)
            {
                Place(swT.GetComponent<RectTransform>(), swX, ry + 9f, 178f, 58f);
                Image si = swT.GetComponent<Image>();
                if (si != null && swOn != null) si.sprite = swOn;
                OutbreakSwitch swComp = swT.GetComponent<OutbreakSwitch>();
                if (swComp != null && swOn != null && swOff != null)
                {
                    var swSo = new SerializedObject(swComp);
                    var pOn = swSo.FindProperty("onSprite");
                    var pOff = swSo.FindProperty("offSprite");
                    if (pOn != null) pOn.objectReferenceValue = swOn;
                    if (pOff != null) pOff.objectReferenceValue = swOff;
                    swSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            Transform onL = panel.Find($"{swName}_ON");
            if (onL != null)
            {
                Place(onL.GetComponent<RectTransform>(), swX + 18f, ry + 14f, 84f, 44f);
                TextMeshProUGUI t = onL.GetComponent<TextMeshProUGUI>();
                if (t != null) { t.alignment = TextAlignmentOptions.Center; t.fontSize = 24; t.color = Color.white; }
            }
            Transform offL = panel.Find($"{swName}_OFF");
            if (offL != null)
            {
                Place(offL.GetComponent<RectTransform>(), swX + 76f, ry + 14f, 84f, 44f);
                TextMeshProUGUI t = offL.GetComponent<TextMeshProUGUI>();
                if (t != null) { t.alignment = TextAlignmentOptions.Center; t.fontSize = 24; }
            }
        }
        LayoutSwitch("Switch_FULLSCREEN", RowY(2));
        LayoutSwitch("Switch_HD GRAPHIC", RowY(3));

        // Reposition Language Selector neatly aligned right on Row 4 (including ArrowLeft, LangLabel, ArrowRight!)
        Transform langGrp = panel.Find("LanguageSelector");
        if (langGrp != null)
        {
            float ly = RowY(4);
            float lStart = rx + rw - 332f;
            Transform prevB = langGrp.Find("Btn_LangPrev");
            Transform arrL = langGrp.Find("ArrowLeft");
            Transform valBox = langGrp.Find("LangBox");
            Transform valTxt = langGrp.Find("LangLabel");
            Transform nextB = langGrp.Find("Btn_LangNext");
            Transform arrR = langGrp.Find("ArrowRight");
            if (prevB != null)
            {
                Place(prevB.GetComponent<RectTransform>(), lStart, ly + 11f, 54f, 52f);
                Image i = prevB.GetComponent<Image>(); if (i != null && btnDarkSp != null) { i.sprite = btnDarkSp; i.type = Image.Type.Simple; }
            }
            if (arrL != null) Place(arrL.GetComponent<RectTransform>(), lStart + 15f, ly + 20f, 22f, 32f);
            if (valBox != null) Place(valBox.GetComponent<RectTransform>(), lStart + 60f, ly + 11f, 192f, 52f);
            if (valTxt != null)
            {
                Place(valTxt.GetComponent<RectTransform>(), lStart + 64f, ly + 11f, 184f, 52f);
                TextMeshProUGUI lt = valTxt.GetComponent<TextMeshProUGUI>();
                if (lt != null) { lt.alignment = TextAlignmentOptions.Center; lt.fontSize = 24; }
            }
            if (nextB != null)
            {
                Place(nextB.GetComponent<RectTransform>(), lStart + 258f, ly + 11f, 54f, 52f);
                Image i = nextB.GetComponent<Image>(); if (i != null && btnDarkSp != null) { i.sprite = btnDarkSp; i.type = Image.Type.Simple; }
            }
            if (arrR != null) Place(arrR.GetComponent<RectTransform>(), lStart + 275f, ly + 20f, 22f, 32f);
        }

        // Foreground Extras Layer: Live % Readouts + Compact Controls Bar + RESET Button
        GameObject extras = Group("SettingsComicV2_Extras", panel);
        TextMeshProUGUI sfxPctTxt = TextBox(extras.transform, "SfxPercentV2", rx + rw - 106f, RowY(0) + 12f, 92f, 50f, "70%", 28, ColGold, TextAlignmentOptions.MidlineRight, 18);
        TextMeshProUGUI musPctTxt = TextBox(extras.transform, "MusicPercentV2", rx + rw - 106f, RowY(1) + 12f, 92f, 50f, "50%", 28, new Color(0.24f, 0.78f, 1f, 1f), TextAlignmentOptions.MidlineRight, 18);

        // Compact 6-keybind Visual Controls Strip right below LANGUAGE
        float ctrlY = py + 572f;
        Img(extras.transform, "ControlsTrayV2", "13_rakit_parts/v2_comic_tray_dark.png", rx, ctrlY, rw, 56f);
        string[,] kbs = { { "WASD", "MOVE" }, { "CLICK", "SHOOT" }, { "R", "RELOAD" }, { "E", "MEDKIT" }, { "Q", "AMMO" }, { "ESC", "PAUSE" } };
        float colW = (rw - 36f) / 6f;
        for (int k = 0; k < 6; k++)
        {
            float kx = rx + 20f + k * colW;
            float kw = kbs[k, 0].Length > 2 ? 64f : 34f;
            Image kbg = ColorRect(extras.transform, $"KbBg_{k}", kx, ctrlY + 13f, kw, 30f, k == 1 ? new Color(0.84f, 0.14f, 0.18f, 1f) : new Color(0.22f, 0.25f, 0.32f, 1f));
            TextBox(kbg.transform, "T", 2f, 0f, kw - 4f, 30f, kbs[k, 0], 15, Color.white, TextAlignmentOptions.Center, 10);
            TextBox(extras.transform, $"KbLbl_{k}", kx + kw + 8f, ctrlY + 13f, colW - kw - 12f, 30f, kbs[k, 1], 16, new Color(0.84f, 0.87f, 0.93f, 1f), TextAlignmentOptions.MidlineLeft, 11);
        }

        // Functional RESET Button (bottom-left inside panel)
        float footY = py + 644f;
        GameObject resetBtn = SpriteBtn(extras.transform, "Btn_ResetSettingsV2", btnDarkSp, rx, footY, 240f, 62f, uiManager != null ? (UnityAction)uiManager.ResetSettingsDefaults : null);
        TextPairBox(resetBtn.transform, "ResetLbl", 12f, 6f, 216f, 48f, "RESET", 24, Color.white, TextAlignmentOptions.Center, 16);

        // Functional REPLAY TUTORIAL Button (bottom-center between RESET and QUIT GAME!)
        Sprite btnGoldSp = Sp("13_rakit_parts/v2_comic_btn_gold.png");
        GameObject tutBtn = SpriteBtn(extras.transform, "Btn_ReplayTutorialV2", btnGoldSp ?? btnDarkSp, rx + 264f, footY, 340f, 62f, uiManager != null ? (UnityAction)uiManager.ReplayTutorial : null);
        Image tutIc = Img(tutBtn.transform, "TutPlayIc", "06_icons_ui/png/uiicon_play.png", 24f, 16f, 26f, 28f);
        tutIc.preserveAspect = true;
        tutIc.color = ColInk;
        TextBox(tutBtn.transform, "TutLbl", 56f, 6f, 268f, 48f, "REPLAY TUTORIAL", 22, ColInk, TextAlignmentOptions.Center, 14);

        // Reposition & restyle existing QUIT GAME button cleanly to bottom-right inside panel
        float qx = rx + rw - 324f;
        Transform quitBtn = panel.Find("Btn_QUIT_GAME");
        if (quitBtn != null)
        {
            Place(quitBtn.GetComponent<RectTransform>(), qx, footY - 2f, 324f, 66f);
            Image qi = quitBtn.GetComponent<Image>();
            if (qi != null && btnRedSp != null) { qi.sprite = btnRedSp; qi.type = Image.Type.Simple; }
            Button qb = quitBtn.GetComponent<Button>();
            if (qb != null) qb.transition = Selectable.Transition.ColorTint;
        }
        Transform quitIc = panel.Find("QuitIcon");
        if (quitIc != null)
        {
            Image qii = quitIc.GetComponent<Image>();
            Sprite pwSp = Sp("13_rakit_parts/v2_ic_power.png");
            if (qii != null && pwSp != null) { qii.sprite = pwSp; qii.preserveAspect = true; }
            Place(quitIc.GetComponent<RectTransform>(), qx + 28f, footY + 12f, 36f, 36f);
        }
        foreach (string qn in new[] { "QuitLabel", "QuitLabel_Shadow" })
        {
            Transform qt = panel.Find(qn);
            if (qt == null) continue;
            float off = qn.EndsWith("_Shadow") ? 2.5f : 0f;
            Place(qt.GetComponent<RectTransform>(), qx + 74f + off, footY + 8f + off, 212f, 46f);
            TextMeshProUGUI tmp = qt.GetComponent<TextMeshProUGUI>();
            if (tmp != null) { tmp.fontSize = 25; tmp.alignment = TextAlignmentOptions.MidlineLeft; }
        }

        // Wire new Settings % texts & comic icons onto OutbreakUIManager
        if (uiManager != null)
        {
            var uso = new SerializedObject(uiManager);
            var pSfxOn = uso.FindProperty("volumeSegmentOnSprite");
            var pMusOn = uso.FindProperty("musicVolumeSegmentOnSprite");
            var pSegOff = uso.FindProperty("volumeSegmentOffSprite");
            var pSfxPct = uso.FindProperty("sfxVolumePercentText");
            var pMusPct = uso.FindProperty("musicVolumePercentText");
            var pSndOn = uso.FindProperty("soundOnChipSprite");
            var pSndOff = uso.FindProperty("soundOffChipSprite");
            if (pSfxOn != null && segAmber != null) pSfxOn.objectReferenceValue = segAmber;
            if (pMusOn != null && segCyan != null) pMusOn.objectReferenceValue = segCyan;
            if (pSegOff != null && segOff != null) pSegOff.objectReferenceValue = segOff;
            if (pSfxPct != null) pSfxPct.objectReferenceValue = sfxPctTxt;
            if (pMusPct != null) pMusPct.objectReferenceValue = musPctTxt;
            if (pSndOn != null) pSndOn.objectReferenceValue = Sp("13_rakit_parts/v2_ic_sfx_on.png");
            if (pSndOff != null) pSndOff.objectReferenceValue = Sp("13_rakit_parts/v2_ic_sfx_off.png");
            uso.ApplyModifiedPropertiesWithoutUndo();
        }

        changes++;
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

                // Upgrade map pin weapon icon size to showcase our approved 5 Studio Comic Mission Badges cleanly!
                Transform hexT = pin.Find("PinHex");
                Transform weapT = pin.Find("WeaponIcon");
                if (hexT != null && weapT != null)
                {
                    Image wi = weapT.GetComponent<Image>();
                    Sprite badgeSp = Sp(MissionPinIcons[n]);
                    if (wi != null && badgeSp != null)
                    {
                        wi.sprite = badgeSp;
                        wi.preserveAspect = true;
                        wi.color = Color.white;
                    }
                    RectTransform hrt = hexT.GetComponent<RectTransform>();
                    RectTransform wrt = weapT.GetComponent<RectTransform>();
                    if (hrt != null && wrt != null)
                    {
                        wrt.anchoredPosition = hrt.anchoredPosition + new Vector2(0f, 10f);
                        wrt.sizeDelta = new Vector2(88f, 88f);
                    }

                    // Upgrade PlayGlow on each Mission Pin with live 60fps Sonar Pulse waves!
                    Transform glowT = pin.Find("PlayGlow");
                    if (glowT != null && hrt != null)
                    {
                        glowT.SetSiblingIndex(0);
                        RectTransform grt = glowT.GetComponent<RectTransform>();
                        if (grt != null)
                        {
                            grt.anchoredPosition = hrt.anchoredPosition + new Vector2(0f, 10f);
                            grt.sizeDelta = new Vector2(268f, 268f);
                            grt.localScale = Vector3.one;
                        }
                        Image gImg = glowT.GetComponent<Image>();
                        Sprite sonarGlowSp = Sp("13_rakit_parts/pin_sonar_glow.png");
                        Sprite sonarRingSp = Sp("13_rakit_parts/pin_sonar_ring.png");
                        if (gImg != null && sonarGlowSp != null)
                        {
                            gImg.sprite = sonarGlowSp;
                            gImg.preserveAspect = true;
                            gImg.raycastTarget = false;
                        }

                        var rings = new Image[2];
                        string[] ringNames = { "SonarRing_A", "SonarRing_B" };
                        for (int r = 0; r < ringNames.Length; r++)
                        {
                            Transform oldR = glowT.Find(ringNames[r]);
                            if (oldR != null) Object.DestroyImmediate(oldR.gameObject);
                            GameObject rObj = new GameObject(ringNames[r], typeof(RectTransform), typeof(Image));
                            rObj.transform.SetParent(glowT, false);
                            RectTransform rrt = rObj.GetComponent<RectTransform>();
                            rrt.anchorMin = Vector2.zero;
                            rrt.anchorMax = Vector2.one;
                            rrt.offsetMin = Vector2.zero;
                            rrt.offsetMax = Vector2.zero;
                            rrt.pivot = new Vector2(0.5f, 0.5f);
                            Image rImg = rObj.GetComponent<Image>();
                            if (sonarRingSp != null) rImg.sprite = sonarRingSp;
                            rImg.preserveAspect = true;
                            rImg.raycastTarget = false;
                            rings[r] = rImg;
                        }

                        OutbreakPinSonarAnimator anim = glowT.GetComponent<OutbreakPinSonarAnimator>()
                            ?? glowT.gameObject.AddComponent<OutbreakPinSonarAnimator>();
                        Undo.RecordObject(anim, UndoName);
                        anim.Setup(gImg, rings, MissionColors[n]);
                        EditorUtility.SetDirty(anim);
                    }
                }
            }
            changes++;
        }

        // Fix Mission 1 legacy conditionText ("90 SEC • BRIDGE ZONE" -> "90 SEC • HIGHWAY ZONE")
        if (uiManager != null)
        {
            var uSo = new SerializedObject(uiManager);
            var pinsArr = uSo.FindProperty("missionPins");
            if (pinsArr != null && pinsArr.isArray)
            {
                for (int i = 0; i < pinsArr.arraySize; i++)
                {
                    var el = pinsArr.GetArrayElementAtIndex(i);
                    var numP = el.FindPropertyRelative("missionNumber");
                    var condP = el.FindPropertyRelative("conditionText");
                    if (numP != null && numP.intValue == 1 && condP != null && condP.stringValue.Contains("BRIDGE"))
                    {
                        condP.stringValue = "90 SEC • HIGHWAY ZONE";
                        uSo.ApplyModifiedPropertiesWithoutUndo();
                    }
                }
            }
        }

        // Rebuild V13_LobbyRoot, V13_TopOverlay, and V13_PopupsRoot cleanly (100% idempotent)
        DestroyChildIfExists(menu, "V13_LobbyRoot");
        DestroyChildIfExists(menu, "V13_TopOverlay");
        DestroyChildIfExists(menu, "V13_PopupsRoot");

        GameObject lobbyRoot = Group("V13_LobbyRoot", menu);
        Undo.RegisterCreatedObjectUndo(lobbyRoot, UndoName);

        // Keep Header_Modular above V13_LobbyRoot, V13_TopOverlay above Header_Modular, and V13_PopupsRoot on very top!
        Transform header = menu.Find("Header_Modular");
        if (header != null) header.SetAsLastSibling();

        GameObject topOverlay = Group("V13_TopOverlay", menu);
        Undo.RegisterCreatedObjectUndo(topOverlay, UndoName);
        topOverlay.transform.SetAsLastSibling();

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
        SetSpriteArray(so, "missionMapSprites", new[]
        {
            "02_background/bg_game.jpg",
            "02_background/bg_game2.jpg",
            "02_background/bg_game3.jpg",
            "02_background/bg_game4.jpg",
            "02_background/bg_game5.jpg"
        });
        SetSpriteArray(so, "missionBadgeSprites", new[]
        {
            "19_ikon_misi/png/ikon_misi_1_highway.png",
            "19_ikon_misi/png/ikon_misi_2_bridge.png",
            "19_ikon_misi/png/ikon_misi_3_water_tower.png",
            "19_ikon_misi/png/ikon_misi_4_downtown.png",
            "19_ikon_misi/png/ikon_misi_5_the_nest.png"
        });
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
            "17_senjata/png/sil_lucky.png", "17_senjata/png/sil_hazmat.png", "17_senjata/png/sil_butcher.png",
            "17_senjata/png/sil_viper.png", "17_senjata/png/sil_vulcan.png"
        });
        so.FindProperty("btnGreenNormalSprite").objectReferenceValue = Sp("13_rakit_parts/v2_comic_btn_green.png") ?? Sp("15_button_states/png/btn_green_L_normal_blank.png");
        so.FindProperty("btnDarkDisabledSprite").objectReferenceValue = Sp("13_rakit_parts/v2_comic_btn_dark.png") ?? Sp("15_button_states/png/btn_dark_L_disabled_blank.png");
        so.FindProperty("tabActiveSprite").objectReferenceValue = Sp("04_buttons/png/tab_active_blank.png");
        so.FindProperty("tabInactiveSprite").objectReferenceValue = Sp("04_buttons/png/tab_inactive_blank.png");

        // Build Lobby + Top Star Pill Overlay + all 5 Popups
        BuildLobby(lobbyRoot.transform, topOverlay.transform, uiManager, ctrl, so);

        Image dimmer = ColorRect(popupsRoot.transform, "PopupDimmer", 0f, 0f, 1920f, 1080f, new Color(0f, 0f, 0f, 0.66f));
        dimmer.raycastTarget = true;
        dimmer.gameObject.SetActive(false);
        so.FindProperty("popupDimmer").objectReferenceValue = dimmer.gameObject;

        BuildMissionSelectPopup(popupsRoot.transform, ctrl, so);
        BuildDailyPopup(popupsRoot.transform, ctrl, so);
        BuildProfilePopup(popupsRoot.transform, uiManager, ctrl, so);
        BuildGuidePopup(popupsRoot.transform, uiManager, ctrl, so);
        BuildEventsHubPopup(popupsRoot.transform, uiManager, ctrl, so);

        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(ctrl);

        Undo.RecordObject(uiManager, UndoName);
        uiManager.AssignMenuV13(ctrl);
        EditorUtility.SetDirty(uiManager);
        changes++;

        ctrl.OnEnterMainMenu();
        return changes;
    }

    // ===================== BUILD: COMIC-ACTION V2 LOBBY =====================

    private static void BuildLobby(Transform parent, Transform topOverlay, OutbreakUIManager uiManager, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        // Top header stays clean — Star Progress Bar lives underneath the bottom Loadout Tray (per user request!)
        so.FindProperty("topStarsText").objectReferenceValue = null;

        // --- Left Column: Authentic OUTBREAK Comic-Action v2 Sidebar (PROFILE -> 2x2 v2 Comic Squares HEROES/DAILY/SHOP/GUIDE -> Slim EVENTS Bar!) ---
        GameObject left = Group("MenuLeftV13", parent);
        float lx = 26f, ly = 160f, ts = 152f, tgx = 12f, tgy = 14f, profW = ts * 2f + tgx, profH = 100f;

        // 1) Top PROFILE Comic Card (authentic v2_comic_panel_dark + crimson left stripe)
        GameObject profBtn = SpriteBtn(left.transform, "Btn_ProfileV13", Sp("13_rakit_parts/v2_comic_panel_dark.png"), lx - 2f, ly - 2f, profW + 8f, profH + 8f, ctrl.OpenProfileOverview);
        ColorRect(profBtn.transform, "ProfileRedStripe", 4f, 6f, 8f, profH - 12f, ColDarah);
        ColorRect(profBtn.transform, "ProfileAvFrame", 20f, 14f, 72f, 72f, ColInk);
        Img(profBtn.transform, "ProfileAvatar", "16_popups/png/profile_avatar_emblem.png", 23f, 17f, 66f, 66f);
        TextPairBox(profBtn.transform, "ProfileLabel", 106f, 12f, 152f, 36f, "PROFILE", 28, Color.white, TextAlignmentOptions.MidlineLeft, 18);

        // 8-segment golden campaign progress bar inside Profile card
        var profSegs = new Image[8];
        for (int s = 0; s < 8; s++)
            profSegs[s] = ColorRect(profBtn.transform, $"ProfSeg_{s}", 108f + s * 16f, 56f, 13f, 18f, ColSegOff);
        AssignArray(so.FindProperty("profileStarSegs"), profSegs);

        TextMeshProUGUI profStarsTxt = TextBox(profBtn.transform, "ProfileStarsVal", 240f, 50f, 68f, 28f, "0/15", 17, ColGold, TextAlignmentOptions.MidlineLeft, 12);
        so.FindProperty("profileBtnStarsText").objectReferenceValue = profStarsTxt;
        Image pKeyBg = ColorRect(profBtn.transform, "Key_P", profW - 38f, 10f, 28f, 24f, ColDarah);
        TextBox(pKeyBg.transform, "T", 0f, 0f, 28f, 24f, "P", 14, Color.white, TextAlignmentOptions.Center, 10);

        float gy = ly + profH + 16f;
        float ColX(int c) => lx + c * (ts + tgx);
        float RowY(int r) => gy + r * (ts + tgy);

        // 2) Authentic OUTBREAK Comic-Action v2 2x2 Square Tiles (sharp black ink frames + solid colored bottom ribbons + Flat 2D Comic Icons!)
        // (0,0) HEROES (red, H) — Iconic Flat 2D Tactical Red Helmet!
        GameObject tHeroes = BuildMenuTile(left.transform, "Tile_HEROES", ColX(0), RowY(0), ts, "red", "HEROES", "H", 21, uiManager.NavToHeroes);
        Image hArt = Img(tHeroes.transform, "TileHeroIconV3", "06_icons_ui/png/icon_lobby_heroes_helmet.png", (ts + 8f) * 0.5f - 46f, 12f, 92f, 92f);
        hArt.preserveAspect = true;
        so.FindProperty("tileGunArt").objectReferenceValue = null;

        // (1,0) DAILY (green, R + yellow NEW badge) — Flat 2D Glowing Military Supply Crate!
        GameObject tDaily = BuildMenuTile(left.transform, "Tile_DAILY", ColX(1), RowY(0), ts, "green", "DAILY", "R", 21, ctrl.OpenDailyPopup);
        Image dArt = Img(tDaily.transform, "TileDailyArt", "06_icons_ui/png/art_daily_supply_crate.png", (ts + 8f) * 0.5f - 46f, 12f, 92f, 92f);
        dArt.preserveAspect = true;
        GameObject dailyBadge = Group("TileDailyAlertBadge", left.transform);
        ColorRect(dailyBadge.transform, "DotOut", ColX(1) + ts - 60f, RowY(0) + 6f, 54f, 24f, ColInk);
        ColorRect(dailyBadge.transform, "Dot", ColX(1) + ts - 58f, RowY(0) + 8f, 50f, 20f, ColGold);
        TextBox(dailyBadge.transform, "Excl", ColX(1) + ts - 58f, RowY(0) + 8f, 50f, 20f, "NEW", 13, ColInk, TextAlignmentOptions.Center, 9);
        so.FindProperty("tileDailyAlertBadge").objectReferenceValue = dailyBadge;

        // (0,1) SHOP (gold, B) — Flat 2D Tactical Supply Backpack (Medkit + Cash)!
        GameObject tShop = BuildMenuTile(left.transform, "Tile_SHOP", ColX(0), RowY(1), ts, "gold", "SHOP", "B", 21, uiManager.NavToShop);
        Image sPack = Img(tShop.transform, "TileShopPackV3", "06_icons_ui/png/icon_lobby_shop_pack.png", (ts + 8f) * 0.5f - 46f, 12f, 92f, 92f);
        sPack.preserveAspect = true;

        // (1,1) GUIDE (blue, F1) — Flat 2D Blue Biohazard Survival Manual!
        GameObject tGuide = BuildMenuTile(left.transform, "Tile_GUIDE", ColX(1), RowY(1), ts, "blue", "GUIDE", "F1", 21, ctrl.OpenGuideHome);
        Image gdArt = Img(tGuide.transform, "TileGuideArt", "06_icons_ui/png/art_guide_book.png", (ts + 8f) * 0.5f - 44f, 14f, 88f, 88f);
        gdArt.preserveAspect = true;

        // 3) Bottom Slim Wide EVENTS Bar (replaces BATTLEPASS SOON with live interactive 3-Minigame Events Hub + [V] hotkey!)
        float passY = RowY(2);
        float passH = 78f;
        GameObject tPass = SpriteBtn(left.transform, "Tile_EVENTS", Sp("13_rakit_parts/v2_comic_panel_dark.png"), lx - 2f, passY - 2f, profW + 8f, passH + 8f, ctrl.OpenEventsPopup);
        ColorRect(tPass.transform, "PassGoldStripe", 6f, 8f, 7f, passH - 16f, ColGold);
        Image bpArt = Img(tPass.transform, "TileEventsArt", "06_icons_ui/png/art_battlepass_badge.png", 24f, 16f, 50f, 50f);
        bpArt.preserveAspect = true;
        TextPairBox(tPass.transform, "TileLabel", 84f, 10f, 148f, 32f, "EVENTS", 24, Color.white, TextAlignmentOptions.MidlineLeft, 16);
        TextBox(tPass.transform, "TileSub", 84f, 42f, 148f, 22f, "3 MINIGAMES", 12, ColGold, TextAlignmentOptions.MidlineLeft, 9);
        ColorRect(tPass.transform, "Tag_LIVE_Out", profW - 80f, 24f, 68f, 30f, ColInk);
        ColorRect(tPass.transform, "Tag_LIVE",     profW - 78f, 26f, 64f, 26f, new Color(0.34f, 0.79f, 0.15f, 1f));
        TextBox(tPass.transform,   "Tag_LIVE_Txt", profW - 78f, 26f, 64f, 26f, "LIVE!", 14, ColInk, TextAlignmentOptions.Center, 10);
        Image vKeyBg = ColorRect(tPass.transform, "Key_V", 18f, 6f, 20f, 18f, new Color(0.10f, 0.12f, 0.17f, 0.92f));
        TextBox(vKeyBg.transform, "T", 0f, 0f, 20f, 18f, "V", 11, Color.white, TextAlignmentOptions.Center, 8);

        // --- Bottom Center: Floating 4-Slot Comic Loadout Tray + Classic Star Progress Bar underneath! ---
        GameObject bot = Group("BottomCenterV13", parent);
        float trayX = 486f, trayY = 890f, trayW = 796f, trayH = 122f;
        Img(bot.transform, "LoadoutTrayBgV2", "13_rakit_parts/v2_comic_panel_dark.png", trayX - 2f, trayY - 2f, trayW + 10f, trayH + 10f);

        float sw = 180f, sh = 98f, sgap = 14f;
        float x0 = trayX + 16f;
        float sy = trayY + 12f;

        // Slot 0: HERO
        GameObject s0 = BuildHotbarSlot(bot.transform, "Slot_Hero", x0, sy, sw, sh, "HERO", new Color(0.89f, 0.15f, 0.19f, 1f), "ALEKK", uiManager.NavToHeroes, out TextMeshProUGUI hbHeroNm, out TextMeshProUGUI hbHeroTag);
        Image hbHeroArt = Img(s0.transform, "HotbarHeroArt", "10_game_art_png/hero_run.png", 10f, 28f, 70f, 64f, false);
        hbHeroArt.preserveAspect = true;
        so.FindProperty("hotbarHeroTagText").objectReferenceValue = hbHeroTag;
        so.FindProperty("hotbarHeroNameText").objectReferenceValue = hbHeroNm;

        // Slot 1: SIGNATURE WEAPON (opens unified HEROES screen!)
        GameObject s1 = BuildHotbarSlot(bot.transform, "Slot_Gun", x0 + (sw + sgap), sy, sw, sh, "WEAPON", new Color(0.96f, 0.70f, 0.14f, 1f), "CRIMSON AXE", uiManager.NavToHeroes, out TextMeshProUGUI hbGunNm, out _);
        Image hbGunArt = FitImg(s1.transform, "HotbarGunArt", Sp("17_senjata/png/gun_lucky.png"), 50f, 62f, 80f, 50f);
        so.FindProperty("hotbarGunArt").objectReferenceValue = hbGunArt;
        so.FindProperty("hotbarGunNameText").objectReferenceValue = hbGunNm;

        // Slot 2: MEDKIT (E)
        GameObject s2 = BuildHotbarSlot(bot.transform, "Slot_Medkit", x0 + 2f * (sw + sgap), sy, sw, sh, "MEDKIT", new Color(0.91f, 0.21f, 0.24f, 1f), "x10", uiManager.NavToShop, out TextMeshProUGUI hbMedCnt, out _);
        Image hbMedArt = Img(s2.transform, "HotbarMedArt", "13_shop_komponen/png/artitem_medkit_single.png", 12f, 30f, 62f, 60f);
        hbMedArt.preserveAspect = true;
        so.FindProperty("hotbarMedkitCountText").objectReferenceValue = hbMedCnt;
        Image keyE = ColorRect(s2.transform, "HotbarKey_E", sw - 32f, sh - 26f, 24f, 22f, ColInk);
        TextBox(keyE.transform, "T", 0f, 0f, 24f, 22f, "E", 13, Color.white, TextAlignmentOptions.Center, 9);

        // Slot 3: AMMO (Q)
        GameObject s3 = BuildHotbarSlot(bot.transform, "Slot_Ammo", x0 + 3f * (sw + sgap), sy, sw, sh, "AMMO", new Color(0.97f, 0.73f, 0.14f, 1f), "x10", uiManager.NavToShop, out TextMeshProUGUI hbAmmoCnt, out _);
        Image hbAmmoArt = Img(s3.transform, "HotbarAmmoArt", "13_shop_komponen/png/artitem_ammobox_single.png", 12f, 30f, 62f, 60f);
        hbAmmoArt.preserveAspect = true;
        so.FindProperty("hotbarAmmoCountText").objectReferenceValue = hbAmmoCnt;
        Image keyQ = ColorRect(s3.transform, "HotbarKey_Q", sw - 32f, sh - 26f, 24f, 22f, ColInk);
        TextBox(keyQ.transform, "T", 0f, 0f, 24f, 22f, "Q", 13, Color.white, TextAlignmentOptions.Center, 9);

        // Star Progress Bar directly underneath ALEKK · LUCKY · MEDKIT · AMMO!
        float sbX = trayX, sbY = 1020f, sbW = trayW, sbH = 42f;
        Img(bot.transform, "StarBarEmptyV2", "13_rakit_parts/v2_comic_starbar_empty.png", sbX, sbY, sbW, sbH);
        Image starFill = Img(bot.transform, "StarBarFillV2", "13_rakit_parts/v2_comic_starbar_full.png", sbX, sbY, sbW, sbH);
        starFill.type = Image.Type.Filled;
        starFill.fillMethod = Image.FillMethod.Horizontal;
        starFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        starFill.fillAmount = 0f;
        so.FindProperty("starBarFillImage").objectReferenceValue = starFill;
        Image sbStarIc = Img(bot.transform, "StarBarIconV2", "06_icons_ui/png/star_filled.png", sbX + sbW * 0.5f - 66f, sbY + 6f, 28f, 28f);
        sbStarIc.preserveAspect = true;
        so.FindProperty("starBarText").objectReferenceValue = TextBox(bot.transform, "StarBarTxtV2", sbX + sbW * 0.5f - 32f, sbY + 2f, 118f, 36f, "0 / 15", 22, Color.white, TextAlignmentOptions.MidlineLeft, 14);

        // --- Bottom Right: Compact Live-Map Mission Strip + Heroic Slanted PLAY CTA (flush bottom with StarBar!) ---
        GameObject playGrp = Group("PlayButtonV13", parent);
        float px = 1364f, pw = 516f;

        // Compact 80px Live Mission Strip (tapping also opens Select Mission Popup!)
        GameObject stripBtn = SpriteBtn(playGrp.transform, "MissionStripV2", Sp("13_rakit_parts/v2_comic_panel_dark.png"), px - 2f, 844f, pw + 8f, 80f, ctrl.OpenMissionSelectDefault);
        Image pBar = ColorRect(stripBtn.transform, "PlayPlateBar", 4f, 6f, 8f, 64f, MissionColors[1]);
        so.FindProperty("playPlateColorBar").objectReferenceValue = pBar;

        // Live Stage Map Thumbnail inside Mission Strip
        ColorRect(stripBtn.transform, "ThumbOut", 18f, 10f, 106f, 58f, ColInk);
        GameObject thumbMask = new GameObject("ThumbMask", typeof(RectTransform), typeof(RectMask2D));
        thumbMask.transform.SetParent(stripBtn.transform, false);
        Place(thumbMask.GetComponent<RectTransform>(), 21f, 13f, 100f, 52f);
        Image stripMapThumb = Img(thumbMask.transform, "StripMapThumb", "02_background/bg_game.jpg", 0f, 0f, 100f, 54f);
        so.FindProperty("playPlateMapThumbImage").objectReferenceValue = stripMapThumb;

        so.FindProperty("playPlateMissionText").objectReferenceValue = TextBox(stripBtn.transform, "PlayPlateMission", 132f, 9f, 276f, 32f, "M1 · HIGHWAY", 22, Color.white, TextAlignmentOptions.MidlineLeft, 14);
        so.FindProperty("playPlateSubtitleText").objectReferenceValue = TextBox(stripBtn.transform, "PlayPlateSub", 132f, 41f, 286f, 26f, "KILL 20 ZOMBIE • +$100", 15, ColGreen, TextAlignmentOptions.MidlineLeft, 10);

        Image diffPill = ColorRect(stripBtn.transform, "PlayDiffBg", pw - 104f, 21f, 90f, 32f, MissionColors[1]);
        so.FindProperty("playPlateDiffBg").objectReferenceValue = diffPill;
        so.FindProperty("playPlateDiffText").objectReferenceValue = TextBox(diffPill.transform, "PlayPlateDiff", 4f, 2f, 82f, 28f, "EASY", 16, ColInk, TextAlignmentOptions.Center, 10);

        // Heroic Slanted Lime-Green PLAY Button
        Sprite playNorm = Sp("13_rakit_parts/v2_comic_btn_green.png");
        Sprite playHov = Sp("13_rakit_parts/v2_comic_btn_green_hover.png");
        GameObject playBtn = SpriteBtn(playGrp.transform, "Btn_PlayV13", playNorm, px - 2f, 930f, pw + 8f, 132f, ctrl.OpenMissionSelectDefault);
        if (playHov != null)
        {
            Button pb = playBtn.GetComponent<Button>();
            pb.transition = Selectable.Transition.SpriteSwap;
            pb.spriteState = new SpriteState { highlightedSprite = playHov, selectedSprite = playHov, pressedSprite = playNorm, disabledSprite = playNorm };
        }
        Image pIcon = Img(playBtn.transform, "PlayIcon", "06_icons_ui/png/uiicon_play.png", 134f, 32f, 56f, 56f);
        pIcon.preserveAspect = true;
        TextPairBox(playBtn.transform, "PlayText", 204f, 18f, 240f, 84f, "PLAY", 58, Color.white, TextAlignmentOptions.MidlineLeft, 36);
    }

    private static GameObject BuildMenuTile(Transform parent, string name, float x, float y, float s, string variant, string label, string hotkey, int fontSize, UnityAction onClick, bool dimmed = false)
    {
        Sprite norm = Sp($"13_rakit_parts/v2_comic_tile_{variant}.png") ?? Sp($"05_panels_cards/png/menu_tile_{variant}_blank.png");
        Sprite hov = Sp($"13_rakit_parts/v2_comic_tile_{variant}_hover.png");
        GameObject obj = SpriteBtn(parent, name, norm, x - 2f, y - 2f, s + 8f, s + 10f, onClick);
        if (hov != null)
        {
            Button b = obj.GetComponent<Button>();
            b.transition = Selectable.Transition.SpriteSwap;
            b.spriteState = new SpriteState { highlightedSprite = hov, selectedSprite = hov, pressedSprite = norm, disabledSprite = norm };
        }
        Color lblCol = dimmed ? new Color(0.84f, 0.86f, 0.90f, 1f) : Color.white;
        // Centered cleanly inside the solid colored bottom ribbon of v2_comic_tile_*.png!
        TextPairBox(obj.transform, "TileLabel", 8f, s - 36f, s - 12f, 32f, label, fontSize, lblCol, TextAlignmentOptions.Center, 13);
        if (!string.IsNullOrEmpty(hotkey))
        {
            float kw = hotkey.Length > 1 ? 34f : 26f;
            Image kb = ColorRect(obj.transform, $"Key_{hotkey}", 8f, 8f, kw, 22f, new Color(0.10f, 0.12f, 0.17f, 0.95f));
            TextBox(kb.transform, "KeyTxt", 0f, 0f, kw, 22f, hotkey, 13, Color.white, TextAlignmentOptions.Center, 9);
        }
        return obj;
    }

    private static GameObject BuildHotbarSlot(Transform parent, string name, float x, float y, float w, float h, string tagLabel, Color topRibbonCol, string itemLabel, UnityAction onClick, out TextMeshProUGUI nameTxt, out TextMeshProUGUI tagTxt)
    {
        GameObject obj = SpriteBtn(parent, name, Sp("13_rakit_parts/v2_comic_panel_dark.png"), x, y, w, h, onClick);
        ColorRect(obj.transform, "TopRibbon", 4f, 4f, w - 10f, 22f, topRibbonCol);
        ColorRect(obj.transform, "TopDiv", 4f, 26f, w - 10f, 2f, ColInk);
        bool darkTag = topRibbonCol.r > 0.85f && topRibbonCol.g > 0.60f;
        tagTxt = TextBox(obj.transform, "TagTxt", 10f, 4f, w - 20f, 22f, tagLabel, 13, darkTag ? ColInk : Color.white, TextAlignmentOptions.MidlineLeft, 9);
        nameTxt = TextBox(obj.transform, "SlotName", 80f, 42f, w - 92f, 34f, itemLabel, 19, Color.white, TextAlignmentOptions.MidlineRight, 12);
        return obj;
    }

    private static void Keycap(Transform parent, string name, float x, float y, float w, float h, string key, int sz)
    {
        GameObject g = TagBox(parent, name, x, y, w, h, null, "bone", sz);
        TextBox(g.transform, "KeyTxt", 2f, 2f, w + 2f, h, key, sz, ColInk, TextAlignmentOptions.Center, 14);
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
            string[] mapThumbFiles =
            {
                "", "02_background/bg_game.jpg", "02_background/bg_game2.jpg",
                "02_background/bg_game3.jpg", "02_background/bg_game4.jpg", "02_background/bg_game5.jpg"
            };
            Image thumbImg = Img(thumbMask.transform, "MapThumb", mapThumbFiles[n], lw - thumbW, (110f - thumbH) * 0.5f - 8f, thumbW, thumbH, false, 0.85f);
            Img(thumbMask.transform, "ThumbFade", "16_popups/png/mission_row_fade.png", 0f, 0f, lw, 110f);

            Image accent = ColorRect(rowObj.transform, "AccentBar", 0f, 6f, 8f, 98f, MissionColors[n]);
            Image pinHex = Img(rowObj.transform, "PinHex", $"13_rakit_parts/pin_hex_{n}.png", 20f, 10f, 84f, 92f);
            pinHex.preserveAspect = true;
            Image pinIc = Img(rowObj.transform, "PinIcon", MissionPinIcons[n], 31f, 20f, 62f, 62f);
            pinIc.preserveAspect = true;
            Image pinLk = Img(rowObj.transform, "PinLock", "13_rakit_parts/lock_icon.png", 49f, 32f, 28f, 34f);
            pinLk.gameObject.SetActive(n > 1);

            TextMeshProUGUI titleT = TextBox(rowObj.transform, "Title", 118f, 16f, 240f, 38f, $"MISSION {n}", 28, Color.white, TextAlignmentOptions.MidlineLeft, 20);
            TextMeshProUGUI diffT = TextBox(rowObj.transform, "Diff", 118f, 56f, 140f, 28f, MissionDiffs[n], 18, MissionColors[n], TextAlignmentOptions.MidlineLeft, 13);
            TextMeshProUGUI mapT = TextBox(rowObj.transform, "MapLbl", 246f, 56f, 110f, 28f, $"•  MAP {n}", 17, ColMuted, TextAlignmentOptions.MidlineLeft, 12);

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
        Image diffStamp = Img(prevMask.transform, "DiffStamp", "20_main_menu/png/tag_kesulitan_easy_blank.png", rw - 218f, 26f, 188f, 44f);
        diffStamp.rectTransform.localEulerAngles = new Vector3(0f, 0f, 4f);
        so.FindProperty("previewDiffStampImage").objectReferenceValue = diffStamp;
        so.FindProperty("previewDiffStampText").objectReferenceValue = TextBox(diffStamp.transform, "DiffStampTxt", 10f, 4f, 168f, 36f, "EASY", 22, ColInk, TextAlignmentOptions.Center, 14);

        // Live Comic Mission Badge Icon + Title + Objective bottom-left
        Image prevBadge = Img(prevMask.transform, "PreviewMissionIcon", MissionPinIcons[1], 22f, 212f, 96f, 96f);
        prevBadge.preserveAspect = true;
        so.FindProperty("previewMissionIconImage").objectReferenceValue = prevBadge;
        AssignArray(so.FindProperty("previewTitleTexts"), TextPairBox(prevMask.transform, "PreviewTitle", 128f, 222f, 640f, 56f, "MISSION 1 · HIGHWAY", 42, Color.white, TextAlignmentOptions.MidlineLeft, 24));
        so.FindProperty("previewObjText").objectReferenceValue = TextBox(prevMask.transform, "PreviewObj", 130f, 282f, 640f, 30f, "KILL 20 ZOMBIE", 21, ColSoft, TextAlignmentOptions.MidlineLeft, 15);

        // Locked overlay inside preview
        GameObject prevLock = LocalGroup("PreviewLockedOverlay", prevMask.transform, rw, 330f);
        ColorRect(prevLock.transform, "Dim", 0f, 0f, rw, 330f, new Color(0f, 0f, 0f, 0.62f));
        Img(prevLock.transform, "LockIc", "13_rakit_parts/lock_icon.png", rw * 0.5f - 36f, 74f, 72f, 86f);
        so.FindProperty("previewLockedText").objectReferenceValue = TextBox(prevLock.transform, "LockTxt", 60f, 174f, rw - 120f, 40f, "CLEAR MISSION 1 TO UNLOCK", 24, ColBody, TextAlignmentOptions.Center, 16);
        prevLock.SetActive(false);
        so.FindProperty("previewLockedOverlay").objectReferenceValue = prevLock;

        // Right Middle: INTEL box & STARS box
        float my = top + 354f, mh = 246f, bw = (rw - 24f) * 0.5f;
        GameObject intelBox = SectionBox(pop.transform, "IntelBox", rx, my, bw, mh, "MISSION INTEL", null);
        ColorRect(intelBox.transform, "IntelTopStripe", 4f, 4f, bw - 8f, 6f, new Color(0.698f, 0.376f, 1f, 1f));
        so.FindProperty("intelObjText").objectReferenceValue = BuildIntelMiniRow(intelBox.transform, 16f, 52f, bw - 32f, "10_game_art_png/w_skull.png", "OBJECTIVE", "KILL 20 ZOMBIE", Color.white);
        so.FindProperty("intelTimeText").objectReferenceValue = BuildIntelMiniRow(intelBox.transform, 16f, 114f, bw - 32f, "06_icons_ui/png/uiicon_clock.png", "TIME", "90 SEC • HIGHWAY ZONE", Color.white);
        so.FindProperty("intelRewardText").objectReferenceValue = BuildIntelMiniRow(intelBox.transform, 16f, 176f, bw - 32f, "13_shop_komponen/png/artitem_cash_single.png", "REWARD", "+100", ColGold);
        Image intelDim = ColorRect(intelBox.transform, "LockedDim", 4f, 44f, bw - 8f, mh - 48f, new Color(0f, 0f, 0f, 0.45f));
        intelDim.gameObject.SetActive(false);
        so.FindProperty("intelLockedDim").objectReferenceValue = intelDim.gameObject;

        GameObject starsBox = SectionBox(pop.transform, "StarsBox", rx + bw + 24f, my, bw, mh, "STAR CHALLENGES", "0 / 3", out TextMeshProUGUI starsHdr);
        ColorRect(starsBox.transform, "StarsTopStripe", 4f, 4f, bw - 8f, 6f, ColGold);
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

        GameObject depBtn = SpriteBtn(pop.transform, "Btn_Deploy", Sp("13_rakit_parts/v2_comic_btn_green.png"), rx + rw - dw, fy - 4f, dw + 6f, 84f, ctrl.DeploySelectedMission);
        Sprite depHov = Sp("13_rakit_parts/v2_comic_btn_green_hover.png");
        if (depHov != null)
        {
            Button db = depBtn.GetComponent<Button>();
            db.transition = Selectable.Transition.SpriteSwap;
            db.spriteState = new SpriteState { highlightedSprite = depHov, selectedSprite = depHov, pressedSprite = Sp("13_rakit_parts/v2_comic_btn_green.png"), disabledSprite = Sp("13_rakit_parts/v2_comic_btn_dark.png") };
        }
        so.FindProperty("deployButton").objectReferenceValue = depBtn.GetComponent<Button>();
        so.FindProperty("deployButtonImage").objectReferenceValue = depBtn.GetComponent<Image>();
        Image depPlayIc = Img(depBtn.transform, "DeployPlayIcon", "06_icons_ui/png/uiicon_play.png", 58f, 18f, 46f, 46f);
        depPlayIc.preserveAspect = true;
        Image depLockIc = Img(depBtn.transform, "DeployLockIcon", "13_rakit_parts/lock_icon.png", 60f, 16f, 38f, 46f);
        depLockIc.gameObject.SetActive(false);
        so.FindProperty("deployPlayIcon").objectReferenceValue = depPlayIc.gameObject;
        so.FindProperty("deployLockIcon").objectReferenceValue = depLockIc.gameObject;
        AssignArray(so.FindProperty("deployLabelTexts"), TextPairBox(depBtn.transform, "DeployLabel", 112f, 10f, dw - 134f, 60f, "DEPLOY", 40, Color.white, TextAlignmentOptions.Center, 24));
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
        TextBox(info.transform, "DescDaily", 30f, 370f, iw - 60f, 64f, "Log in every day to claim free supplies.\nDay 7 unlocks Hero VEX + HAZMAT!", 19, ColBody, TextAlignmentOptions.TopLeft, 14, true);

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

        // Big Slanted Comic Claim button
        GameObject claimBtn = ComicBtn(info.transform, "Btn_ClaimDailyMain", 30f, h - 106f, iw - 60f, 78f, null, "green", 34, ctrl.ClaimDailyFromV13);
        so.FindProperty("dailyMainClaimBtn").objectReferenceValue = claimBtn.GetComponent<Button>();
        so.FindProperty("dailyMainClaimBtnImage").objectReferenceValue = claimBtn.GetComponent<Image>();
        AssignArray(so.FindProperty("dailyMainClaimTexts"), TextPairBox(claimBtn.transform, "ClaimLbl", 14f, 10f, iw - 88f, 56f, "CLAIM DAY 1", 34, Color.white, TextAlignmentOptions.Center, 20));

        // Right 4x2 Grid (Day 1-4 top, Day 5-6 + wide Day 7 bottom)
        float gx = ix + iw + 24f, gw = (150f + 1620f - 32f) - gx;
        float cw = (gw - 3f * 18f) / 4f, ch = (h - 18f) * 0.5f;

        var daysData = new (int d, string amt, string sub, string art, Color accent)[]
        {
            (1, "+50", "CASH", "13_shop_komponen/png/artitem_cash_x1.png", ColGold),
            (2, "+100", "CASH", "13_shop_komponen/png/artitem_cash_x1.png", ColGold),
            (3, "x1", "MEDKIT", "13_shop_komponen/png/artitem_medkit_x1.png", new Color(0.91f, 0.21f, 0.24f, 1f)),
            (4, "+150", "CASH", "13_shop_komponen/png/artitem_cash_x2.png", ColGold),
            (5, "x30", "AMMO", "13_shop_komponen/png/artitem_ammo_x1.png", new Color(0.28f, 0.76f, 1f, 1f)),
            (6, "x2", "MEDKIT", "13_shop_komponen/png/artitem_medkit_x3.png", new Color(0.91f, 0.21f, 0.24f, 1f)),
            (7, "VEX + HAZMAT", "DAY 7 HERO CHEST", "10_game_art_png/hero_cutout_vex.png", ColGold)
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
            ColorRect(card.transform, "Bg", 0f, 0f, w, ch, new Color(0.09f, 0.11f, 0.16f, 1f));
            ColorRect(card.transform, "TopAccent", 0f, 0f, w, 6f, dd.accent);
            Image tint = ColorRect(card.transform, "Tint", 0f, 6f, w, ch - 6f, new Color(1f, 0.82f, 0.1f, 0.15f));

            TextMeshProUGUI dayTxt = TextBox(card.transform, "DayTitle", 16f, 16f, 130f, 34f, $"DAY {dd.d}", 27, Color.white, TextAlignmentOptions.MidlineLeft, 18);
            Image lockIc = Img(card.transform, "LockIc", "13_rakit_parts/lock_icon.png", w - 42f, 16f, 26f, 32f);

            GameObject todayTag = TagBox(card.transform, "TagToday", w - 98f, 14f, 82f, 28f, "TODAY", "yellow", 15);
            todayTag.SetActive(false);

            GameObject bonusTag = TagBox(card.transform, "TagBonus", w - 144f, 14f, 94f, 28f, "EXCLUSIVE", "red", 14);
            bonusTag.SetActive(wide);

            Image artImg;
            TextMeshProUGUI amtTxt, subTxt;
            if (wide)
            {
                // Showcase Day 7 Exclusive Hero VEX + HAZMAT Bio-Rifle cleanly inside wide card!
                Img(card.transform, "ChestGlow", "13_rakit_parts/glow_yellow.png", 6f, 54f, 210f, 210f, false, 0.45f);
                artImg = Img(card.transform, "Art", dd.art, 20f, 56f, 180f, 224f);
                artImg.preserveAspect = true;
                FitImg(card.transform, "BonusGunArt", Sp("17_senjata/png/gun_hazmat.png"), w * 0.72f, 102f, 214f, 72f);
                amtTxt = TextBox(card.transform, "Amount", w * 0.45f, 146f, w * 0.52f, 42f, dd.amt, 32, ColGold, TextAlignmentOptions.MidlineLeft, 20);
                subTxt = TextBox(card.transform, "Sub", w * 0.45f, 186f, w * 0.52f, 24f, dd.sub, 16, Color.white, TextAlignmentOptions.MidlineLeft, 12);
                TextBox(card.transform, "BonusDesc", w * 0.45f, 216f, w * 0.52f, 56f, "Unlocks Hero VEX (HAZMAT Rifle)\n+ 300 Cash  •  +1 Revive", 15, ColGreen, TextAlignmentOptions.TopLeft, 11, true);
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

            // CLAIM slanted comic button (clickable on today's card)
            GameObject cBtn = ComicBtn(card.transform, "BtnCardClaim", pillX, pillY - 3f, pillW, 44f, "CLAIM", "green", 22, ctrl.ClaimDailyFromV13);
            cBtn.SetActive(false);

            Image dim = ColorRect(card.transform, "Dim", 0f, 0f, w, ch, new Color(0f, 0f, 0f, wide ? 0.12f : 0.28f));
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

        TextBox(collBox.transform, "LblHeroes", 18f, 88f, 126f, 34f, "HEROES", 22, Color.white, TextAlignmentOptions.MidlineLeft, 15);
        so.FindProperty("collectionHeroesCountText").objectReferenceValue = TextBox(collBox.transform, "CntHeroes", 18f, 122f, 126f, 28f, "1 / 7", 19, ColMuted, TextAlignmentOptions.MidlineLeft, 13);
        TextBox(collBox.transform, "LblGuns", 18f, 264f, 126f, 34f, "GUNS", 22, Color.white, TextAlignmentOptions.MidlineLeft, 15);
        so.FindProperty("collectionGunsCountText").objectReferenceValue = TextBox(collBox.transform, "CntGuns", 18f, 298f, 126f, 28f, "1 / 7", 19, ColMuted, TextAlignmentOptions.MidlineLeft, 13);

        // Clean 7-slot horizontal grid for ALL 7 Heroes & ALL 7 Signature Weapons (7*96 + 6*10 = 732px, neatly inside collW=900!)
        float slotW = 96f, slotH = 158f, slotGap = 10f;
        float sx0 = collW - 18f - 7f * slotW - 6f * slotGap;

        UnityAction[] heroClicks =
        {
            ctrl.ProfileClickHero0, ctrl.ProfileClickHero1, ctrl.ProfileClickHero2, ctrl.ProfileClickHero3,
            ctrl.ProfileClickHero4, ctrl.ProfileClickHero5, ctrl.ProfileClickHero6
        };
        UnityAction[] gunClicks =
        {
            ctrl.ProfileClickGun0, ctrl.ProfileClickGun1, ctrl.ProfileClickGun2, ctrl.ProfileClickGun3,
            ctrl.ProfileClickGun4, ctrl.ProfileClickGun5, ctrl.ProfileClickGun6
        };
        string[] heroArtPaths =
        {
            "10_game_art_png/hero_slot_cutout_alekk.png", "10_game_art_png/hero_slot_cutout_erika.png",
            "10_game_art_png/hero_slot_cutout_rex.png",   "10_game_art_png/hero_slot_cutout_vex.png",
            "10_game_art_png/hero_slot_cutout_luna.png",  "10_game_art_png/hero_slot_cutout_nova.png",
            "10_game_art_png/hero_slot_cutout_hank.png"
        };
        string[] gunArtPaths =
        {
            "17_senjata/png/gun_lucky.png", "17_senjata/png/gun_hazmat.png", "17_senjata/png/gun_butcher.png",
            "17_senjata/png/gun_viper.png", "17_senjata/png/gun_vulcan.png", "17_senjata/png/gun_phantom.png",
            "17_senjata/png/gun_inferno.png"
        };

        BuildCollectionSlots(collBox.transform, sx0, 48f, slotW, slotH, slotGap, true,
            new[] { "ALEKK", "ERIKA", "REX", "VEX", "LUNA", "NOVA", "HANK" }, heroArtPaths, heroClicks, so.FindProperty("collectionHeroSlots"));
        BuildCollectionSlots(collBox.transform, sx0, 48f + slotH + 16f, slotW, slotH, slotGap, false,
            new[] { "CRIMSON AXE", "HAZMAT", "BUTCHER", "CYBER KATANA", "VULCAN", "PHANTOM", "INFERNO" }, gunArtPaths, gunClicks, so.FindProperty("collectionGunSlots"));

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
        string[] memberPhotos =
        {
            "16_popups/png/member_reihan.png",
            "16_popups/png/member_arroyan.png",
            "16_popups/png/member_zahara.png",
            "16_popups/png/member_bintang.png"
        };
        SetSpriteArray(so, "memberPhotoSprites", memberPhotos);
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

            // Square cover-cropped real team photo inside RectMask2D (zero stretch!)
            float pw = mcw - 16f, ph = mch - 82f;
            float sq = Mathf.Max(pw, ph);
            GameObject pMask = new GameObject("PhotoMask", typeof(RectTransform), typeof(RectMask2D));
            pMask.transform.SetParent(mc.transform, false);
            Place(pMask.GetComponent<RectTransform>(), 8f, 8f, pw, ph);
            Img(pMask.transform, "PhotoPlaceholder", memberPhotos[i], (pw - sq) * 0.5f, (ph - sq) * 0.35f, sq, sq);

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
        float dpw = 186f, dph = dh - 70f, dsq = Mathf.Max(dpw, dph);
        GameObject dpMask = new GameObject("DetailPhotoMask", typeof(RectTransform), typeof(RectMask2D));
        dpMask.transform.SetParent(mDet.transform, false);
        Place(dpMask.GetComponent<RectTransform>(), 20f, 50f, dpw, dph);
        Image detPhoto = Img(dpMask.transform, "DetailPhoto", memberPhotos[0], (dpw - dsq) * 0.5f, (dph - dsq) * 0.35f, dsq, dsq);
        so.FindProperty("memberDetailPhotoImage").objectReferenceValue = detPhoto;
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
        int count = names.Length;
        prop.arraySize = count;
        for (int i = 0; i < count; i++)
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

            Image art;
            if (isHero)
            {
                art = Img(slot.transform, "Art", arts[i], 6f, 6f, w - 12f, 82f, false);
                art.preserveAspect = true;
            }
            else
            {
                art = FitImg(slot.transform, "Art", Sp(arts[i]), w * 0.5f, 48f, Mathf.Min(82f, w - 14f), 42f);
                art.preserveAspect = true;
            }

            Image lockIc = Img(slot.transform, "Lock", "13_rakit_parts/lock_icon.png", w * 0.5f - 13f, 24f, 26f, 32f);
            lockIc.gameObject.SetActive(false);
            TextMeshProUGUI nmTxt = TextBox(slot.transform, "Name", 4f, h - 68f, w - 8f, 24f, names[i], w < 120f ? 13 : 19, Color.white, TextAlignmentOptions.Center, 10);

            Image chk = Img(slot.transform, "Check", "06_icons_ui/png/check_badge.png", w - 24f, 4f, 20f, 20f);
            GameObject eqTag = TagBox(slot.transform, "TagEquipped", 5f, h - 36f, w - 10f, 26f, "EQUIPPED", "green", w < 120f ? 10 : 14);
            GameObject eqBtn = Btn(slot.transform, "BtnEquip", 5f, h - 36f, w - 10f, 26f, "EQUIP", "yellow", "S", w < 120f ? 11 : 14, clicks[i]);

            GameObject pChip = LocalGroup("PriceChip", slot.transform, w, h);
            ColorRect(pChip.transform, "Bg", 6f, h - 36f, w - 12f, 26f, ColDarkBox);
            TextMeshProUGUI pTxt = TextBox(pChip.transform, "PriceTxt", 6f, h - 36f, w - 12f, 26f, "1.000", w < 120f ? 10 : 14, ColGold, TextAlignmentOptions.Center, 8);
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
        ColorRect(panel.transform, "HeaderBg", 0f, 0f, bw, 72f, new Color(0.12f, 0.14f, 0.19f, 1f));
        ColorRect(panel.transform, "HeaderLine", 0f, 66f, bw, 6f, ColDarah);
        TextPairBox(panel.transform, "Title", 28f, 12f, 560f, 48f, "PROFILE BACKGROUND", 34, Color.white, TextAlignmentOptions.MidlineLeft, 22);
        Image pStar = Img(panel.transform, "StarIc", "06_icons_ui/png/star_filled.png", bw - 156f, 22f, 28f, 28f);
        pStar.preserveAspect = true;
        so.FindProperty("bgPickerStarsText").objectReferenceValue = TextBox(panel.transform, "StarsTxt", bw - 122f, 18f, 104f, 36f, "0 / 15", 24, ColGold, TextAlignmentOptions.MidlineLeft, 16);

        // ALL 5 real Stage Maps + City Map (zero fake tinted duplicates!)
        string[] bgNames = { "CITY STREETS", "DUSK BRIDGE", "TOXIC TOWER", "DOWNTOWN RAIN", "RED ZONE", "CITY MAP" };
        string[] bgPaths =
        {
            "02_background/bg_game.jpg", "02_background/bg_game2.jpg", "02_background/bg_game3.jpg",
            "02_background/bg_game4.jpg", "02_background/bg_game5.jpg", "02_background/bg_map.jpg"
        };
        Color[] bgTints = { Color.clear, Color.clear, Color.clear, Color.clear, Color.clear, Color.clear };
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
        ComicBtn(panel.transform, "Btn_BgCancel", bw * 0.5f - 316f, bh - 104f, 296f, 70f, "CANCEL", "dark", 28, ctrl.CloseProfileBgPicker);
        ComicBtn(panel.transform, "Btn_BgApply", bw * 0.5f + 20f, bh - 104f, 296f, 70f, "APPLY", "green", 30, ctrl.ApplyProfileBgPicker);

        root.SetActive(false);
        so.FindProperty("bgPickerPopupRoot").objectReferenceValue = root;
    }

    // ===================== POPUP 4: SURVIVAL GUIDE (ALL 9 VIEWS, REAL GAME DATA!) =====================

    private static void BuildGuidePopup(Transform parent, OutbreakUIManager uiManager, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject pop = CreateBigPopupFrame(parent, "Popup_Guide", "SURVIVAL GUIDE", ctrl.CloseActivePopup);
        so.FindProperty("guidePopupRoot").objectReferenceValue = pop;

        float sbx = 182f, sbw = 286f, top = 216f, bot = 112f + 880f - 30f, sbh = bot - top;
        float gx0 = sbx + sbw + 24f, gw = (150f + 1620f - 32f) - gx0;

        // Sidebar (8 navigation pages including ZOMBIES bestiary!)
        GameObject sb = SectionBox(pop.transform, "GuideSidebar", sbx, top, sbw, sbh, "", null);
        var navSpec = new (string lbl, bool isHeader, UnityAction act)[]
        {
            ("HOME", false, ctrl.OpenGuideHome),
            ("BASICS", true, null),
            ("HOW TO PLAY", false, ctrl.OpenGuideHowToPlay),
            ("MISSIONS", false, ctrl.OpenGuideMissions),
            ("ENEMIES", true, null),
            ("ZOMBIES", false, ctrl.OpenGuideZombies),
            ("GEAR", true, null),
            ("HEROES", false, ctrl.OpenGuideHeroes),
            ("GUNS", false, ctrl.OpenGuideGuns),
            ("ITEMS", true, null),
            ("MEDKIT", false, ctrl.OpenGuideMedkit),
            ("AMMO BOX", false, ctrl.OpenGuideAmmoBox)
        };
        var navImgs = new Image[8];
        var navTxts = new TextMeshProUGUI[8];
        var navStrips = new GameObject[8];
        so.FindProperty("guideNavActiveSprite").objectReferenceValue = Sp("16_popups/png/guide_nav_active_blank.png");
        so.FindProperty("guideNavInactiveSprite").objectReferenceValue = Sp("16_popups/png/guide_nav_blank.png");
        float ny = 14f;
        int ni = 0;
        foreach (var item in navSpec)
        {
            if (item.isHeader)
            {
                TextBox(sb.transform, $"Cat_{item.lbl}", 20f, ny, sbw - 40f, 24f, item.lbl, 15, ColGold, TextAlignmentOptions.MidlineLeft, 11);
                ny += 25f;
            }
            else
            {
                GameObject nb = new GameObject($"Nav_{item.lbl}", typeof(RectTransform));
                nb.transform.SetParent(sb.transform, false);
                Place(nb.GetComponent<RectTransform>(), 14f, ny, sbw - 28f, 46f);
                Image bg = Img(nb.transform, "Bg", ni == 0 ? "16_popups/png/guide_nav_active_blank.png" : "16_popups/png/guide_nav_blank.png", 0f, 0f, sbw - 28f, 46f);
                bg.raycastTarget = true;
                Button b = bg.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                UnityEventTools.AddPersistentListener(b.onClick, item.act);
                Image strip = ColorRect(nb.transform, "ActiveStrip", 0f, 40f, sbw - 28f, 4f, ColHazard);
                strip.gameObject.SetActive(false);
                TextMeshProUGUI txt = TextBox(nb.transform, "Lbl", 20f, 0f, sbw - 56f, 40f, item.lbl, 19, ni == 0 ? Color.white : ColSoft, TextAlignmentOptions.MidlineLeft, 13);
                navImgs[ni] = bg;
                navTxts[ni] = txt;
                navStrips[ni] = strip.gameObject;
                ni++;
                ny += 51f;
            }
        }
        TextBox(sb.transform, "VerLbl", 10f, sbh - 30f, sbw - 20f, 22f, "OUTBREAK  v0.1", 14, ColMuted, TextAlignmentOptions.Center, 11);
        AssignArray(so.FindProperty("guideNavImages"), navImgs);
        AssignArray(so.FindProperty("guideNavTexts"), navTxts);
        AssignArray(so.FindProperty("guideNavActiveStrips"), navStrips);

        // Right Page Title Bar (Comic-Action v2 dark gunmetal bar + slanted crimson accent + Comic BACK button)
        Img(pop.transform, "PageTitleBgV2", "13_rakit_parts/v2_comic_row_dark.png", gx0 - 2f, top - 2f, gw + 4f, 66f);
        ColorRect(pop.transform, "PageTitleBar", gx0 + 6f, top + 9f, 8f, 44f, ColDarah);
        AssignArray(so.FindProperty("guidePageTitleTexts"), TextPairBox(pop.transform, "GuidePageTitle", gx0 + 28f, top + 6f, 420f, 48f, "SURVIVAL GUIDE", 30, Color.white, TextAlignmentOptions.MidlineLeft, 20));
        so.FindProperty("guidePageSubText").objectReferenceValue = TextBox(pop.transform, "GuidePageSub", gx0 + 360f, top + 10f, gw - 540f, 42f, "Everything you need to stay alive", 19, ColSoft, TextAlignmentOptions.MidlineLeft, 13);

        GameObject backBtn = ComicBtn(pop.transform, "Btn_GuideBack", gx0 + gw - 160f, top + 8f, 146f, 44f, null, "dark", 20, ctrl.GuideBackButton);
        so.FindProperty("guideBackBtnObj").objectReferenceValue = backBtn;
        Image bArrow = Img(backBtn.transform, "BackArrow", "06_icons_ui/png/uiicon_play.png", 20f, 14f, 16f, 18f, true);
        bArrow.preserveAspect = true;
        so.FindProperty("guideBackBtnText").objectReferenceValue = TextBox(backBtn.transform, "Lbl", 38f, 0f, 102f, 46f, "HOME", 20, Color.white, TextAlignmentOptions.Center, 14);

        // Content area bounds: gx0, ct=top+78, gw, ch=bot-ct
        float ct = top + 78f, ch = bot - ct;
        var pages = new GameObject[11];
        pages[0] = BuildGuidePageHome(pop.transform, gx0, ct, gw, ch, ctrl);
        pages[1] = BuildGuidePageHowToPlay(pop.transform, gx0, ct, gw, ch, uiManager);
        pages[2] = BuildGuidePageMissions(pop.transform, gx0, ct, gw, ch);
        pages[3] = BuildGuidePageHeroesGrid(pop.transform, gx0, ct, gw, ch, ctrl, so);
        pages[4] = BuildGuidePageGunsGrid(pop.transform, gx0, ct, gw, ch, ctrl, so);
        pages[5] = BuildGuidePageItem(pop.transform, gx0, ct, gw, ch, true);
        pages[6] = BuildGuidePageItem(pop.transform, gx0, ct, gw, ch, false);
        pages[7] = BuildGuidePageGearDetail(pop.transform, gx0, ct, gw, ch, true, ctrl, so);
        pages[8] = BuildGuidePageGearDetail(pop.transform, gx0, ct, gw, ch, false, ctrl, so);
        pages[9] = BuildGuidePageZombiesGrid(pop.transform, gx0, ct, gw, ch, ctrl, so);
        pages[10] = BuildGuidePageZombieDetail(pop.transform, gx0, ct, gw, ch, ctrl, so);
        AssignArray(so.FindProperty("guidePagePanels"), pages);
    }

    private static GameObject BuildGuidePageHome(Transform parent, float x, float y, float w, float h, OutbreakMenuV13Controller ctrl)
    {
        GameObject p = Group("GuidePage_Home", parent);
        float ch = (h - 18f) * 0.5f;
        float topCw = (w - 36f) / 3f;
        float botCw = (w - 54f) / 4f;

        // Top Row (3 big cards): HOW TO PLAY, MISSIONS, ZOMBIES (6 Enemies with clean high-res Mutant Boss!)
        var topCards = new (int bgIdx, Color col, string chip, string cat, string title, string art, float aw, float ah, float ay, bool flip, bool shadow, UnityAction act)[]
        {
            (0, new Color(1f, 0.596f, 0.102f, 1f), "4 CONTROLS", "BASICS", "HOW TO PLAY", "16_popups/png/guide_art_mouse_wasd.png", 268f, 128f, 68f, false, false, ctrl.OpenGuideHowToPlay),
            (1, new Color(0.698f, 0.40f, 0.949f, 1f), "5 MISSIONS", "BASICS", "MISSIONS", "16_popups/png/guide_art_missions_hex.png", 256f, 150f, 54f, false, false, ctrl.OpenGuideMissions),
            (4, new Color(0.486f, 0.85f, 0.24f, 1f), "6 ZOMBIES", "ENEMIES", "ZOMBIES", "10_game_art_png/zombie_boss_clean.png", 206f, 182f, 34f, false, true, ctrl.OpenGuideZombies)
        };
        for (int i = 0; i < topCards.Length; i++)
        {
            var c = topCards[i];
            BuildGuideHomeCard(p.transform, x + i * (topCw + 18f), y, topCw, ch, c.bgIdx, c.col, c.chip, c.cat, c.title, c.art, c.aw, c.ah, c.ay, c.flip, c.shadow, c.act);
        }

        // Bottom Row (4 cards): HEROES, GUNS, MEDKIT, AMMO BOX
        var botCards = new (int bgIdx, Color col, string chip, string cat, string title, string art, float aw, float ah, float ay, bool flip, bool shadow, UnityAction act)[]
        {
            (2, new Color(0.937f, 0.231f, 0.212f, 1f), "7 HEROES", "GEAR", "HEROES", "10_game_art_png/hero_run.png", 178f, 134f, 60f, true, true, ctrl.OpenGuideHeroes),
            (3, ColGold, "7 GUNS", "GEAR", "GUNS", "16_popups/png/guide_art_guns_pair.png", 224f, 126f, 66f, false, false, ctrl.OpenGuideGuns),
            (4, new Color(0.486f, 0.788f, 0.231f, 1f), "+25 HP", "ITEMS", "MEDKIT", "13_shop_komponen/png/artitem_medkit_x1.png", 190f, 150f, 48f, false, true, ctrl.OpenGuideMedkit),
            (5, new Color(0.306f, 0.761f, 1f, 1f), "+30 AMMO", "ITEMS", "AMMO BOX", "13_shop_komponen/png/artitem_ammo_x1.png", 190f, 150f, 48f, false, true, ctrl.OpenGuideAmmoBox)
        };
        for (int i = 0; i < botCards.Length; i++)
        {
            var c = botCards[i];
            BuildGuideHomeCard(p.transform, x + i * (botCw + 18f), y + ch + 18f, botCw, ch, c.bgIdx, c.col, c.chip, c.cat, c.title, c.art, c.aw, c.ah, c.ay, c.flip, c.shadow, c.act);
        }
        return p;
    }

    private static void BuildGuideHomeCard(Transform parent, float cx, float cy, float cw, float ch, int bgIdx, Color col, string chip, string cat, string title, string artPath, float aw, float ah, float ay, bool flip, bool shadow, UnityAction act)
    {
        GameObject card = new GameObject($"GuideCat_{title}", typeof(RectTransform));
        card.transform.SetParent(parent, false);
        Place(card.GetComponent<RectTransform>(), cx, cy, cw, ch);

        Image bg = Img(card.transform, "CardBg", $"16_popups/png/guide_home_card_bg_{bgIdx}.png", 0f, 0f, cw, ch);
        bg.raycastTarget = true;
        Button b = bg.gameObject.AddComponent<Button>();
        b.transition = Selectable.Transition.ColorTint;
        b.targetGraphic = bg;
        UnityEventTools.AddPersistentListener(b.onClick, act);

        TextBox(card.transform, "ChipTxt", 12f, 16f, Mathf.Min(134f, cw * 0.56f), 32f, chip, 15, col, TextAlignmentOptions.Center, 11);

        if (shadow)
            Img(card.transform, "ArtShadow", "13_rakit_parts/ellipse_black.png", cw * 0.5f - 66f, ay + ah - 24f, 132f, 22f, false, 0.55f);

        Image art = Img(card.transform, "Art", artPath, cw * 0.5f - aw * 0.5f, ay, aw, ah, flip);
        art.preserveAspect = true;

        ColorRect(card.transform, "Divider", cw * 0.14f, ch - 84f, cw * 0.72f, 2f, new Color(col.r, col.g, col.b, 0.65f));
        TextBox(card.transform, "Cat", 10f, ch - 76f, cw - 20f, 22f, cat, 15, col, TextAlignmentOptions.Center, 11);
        TextPairBox(card.transform, "Title", 10f, ch - 52f, cw - 20f, 40f, title, cw < 300f ? 28 : 34, Color.white, TextAlignmentOptions.Center, 18);
    }

    // Complete 6-Zombie Collectible Card Grid (styled JUST LIKE HEROES — click any card for Dossier Detail!)
    private static GameObject BuildGuidePageZombiesGrid(Transform parent, float x, float y, float w, float h, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject p = Group("GuidePage_Zombies", parent);

        BuildFilterRow(p.transform, x, y,
            new[] { "ALL ROLES", "NORMAL", "FAST", "TANK", "ARMORED", "HAZARD", "BOSS" },
            new UnityAction[]
            {
                ctrl.GuideZombieFilterRole0, ctrl.GuideZombieFilterRole1, ctrl.GuideZombieFilterRole2,
                ctrl.GuideZombieFilterRole3, ctrl.GuideZombieFilterRole4, ctrl.GuideZombieFilterRole5, ctrl.GuideZombieFilterRole6
            },
            so, "zombieFilterRoleImages", "zombieFilterRoleTexts");
        ColorRect(p.transform, "Line", x, y + 50f, w, 3f, new Color(0.20f, 0.24f, 0.32f, 1f));

        var zombies = new (string name, string role, string mis, Color col, string cardArt, UnityAction open)[]
        {
            ("WALKER",      "NORMAL",  "M1–M5",   new Color(0.58f, 0.80f, 0.34f, 1f), "10_game_art_png/zombie_slot_walker.png", ctrl.OpenGuideZombieDetail0),
            ("RUNNER",      "FAST",    "M2–M5",   new Color(1.00f, 0.54f, 0.14f, 1f), "10_game_art_png/zombie_slot_runner.png", ctrl.OpenGuideZombieDetail1),
            ("HEAVY",       "TANK",    "M1–M5",   new Color(0.95f, 0.75f, 0.16f, 1f), "10_game_art_png/zombie_slot_heavy.png",  ctrl.OpenGuideZombieDetail2),
            ("RIOT",        "ARMORED", "M3–M5",   new Color(0.28f, 0.70f, 1.00f, 1f), "10_game_art_png/zombie_slot_riot.png",   ctrl.OpenGuideZombieDetail3),
            ("TOXIC",       "HAZARD",  "M4–M5",   new Color(0.46f, 0.94f, 0.20f, 1f), "10_game_art_png/zombie_slot_toxic.png",  ctrl.OpenGuideZombieDetail4),
            ("MUTANT BOSS", "BOSS",    "M5 BOSS", new Color(0.94f, 0.20f, 0.22f, 1f), "10_game_art_png/zombie_slot_boss.png",   ctrl.OpenGuideZombieDetail5)
        };

        float gridY = y + 66f;
        float gapX = 20f, gapY = 18f;
        float cw = (w - 2f * gapX) / 3f;
        float ch = (h - 104f - gapY) * 0.5f;

        var cardObjs = new GameObject[6];
        for (int i = 0; i < 6; i++)
        {
            var z = zombies[i];
            float cx = x + (i % 3) * (cw + gapX);
            float cy = gridY + (i / 3) * (ch + gapY);

            GameObject card = new GameObject($"ZombieGridCard_{z.name}", typeof(RectTransform));
            card.transform.SetParent(p.transform, false);
            Place(card.GetComponent<RectTransform>(), cx, cy, cw, ch);
            cardObjs[i] = card;

            // Bold colored Hero-style comic portrait card frame!
            ColorRect(card.transform, "InkOut", -4f, -4f, cw + 8f, ch + 8f, ColInk);
            ColorRect(card.transform, "Frame", 0f, 0f, cw, ch, z.col);
            Image inner = ColorRect(card.transform, "Inner", 7f, 7f, cw - 14f, ch - 14f, new Color(0.08f, 0.09f, 0.13f, 1f));
            inner.raycastTarget = true;
            Button btn = inner.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.ColorTint;
            btn.targetGraphic = inner;
            UnityEventTools.AddPersistentListener(btn.onClick, z.open);

            // Full-bleed styled comic portrait art (440x500 cropped neatly inside mask!)
            float artH = ch - 68f;
            GameObject mask = new GameObject("ArtMask", typeof(RectTransform), typeof(RectMask2D));
            mask.transform.SetParent(card.transform, false);
            Place(mask.GetComponent<RectTransform>(), 7f, 7f, cw - 14f, artH);
            Image art = Img(mask.transform, "Art", z.cardArt, 0f, -14f, cw - 14f, (cw - 14f) * (500f / 440f) * 0.72f);
            art.preserveAspect = true;
            // Center-fill portrait cleanly inside the art bay
            Place(art.rectTransform, 0f, 0f, cw - 14f, artH);
            art.preserveAspect = false;

            // Top-left Role tag + Top-right Spawn Mission pill
            bool darkRole = (z.col.r * 0.3f + z.col.g * 0.6f + z.col.b * 0.1f) > 0.55f;
            ColorRect(card.transform, "RoleBg", 14f, 14f, 92f, 24f, z.col);
            TextBox(card.transform, "RoleTxt", 14f, 14f, 92f, 24f, z.role, 12, darkRole ? ColInk : Color.white, TextAlignmentOptions.Center, 9);

            ColorRect(card.transform, "MisBg", cw - 92f, 14f, 78f, 24f, new Color(0.06f, 0.07f, 0.10f, 0.88f));
            TextBox(card.transform, "MisTxt", cw - 92f, 14f, 78f, 24f, z.mis, 12, ColGold, TextAlignmentOptions.Center, 9);

            // Bottom bold comic nameplate + INTEL hint
            ColorRect(card.transform, "NameDiv", 7f, ch - 61f, cw - 14f, 3f, z.col);
            TextPairBox(card.transform, "Name", 16f, ch - 54f, cw - 96f, 40f, z.name, 26, Color.white, TextAlignmentOptions.MidlineLeft, 16);
            TextBox(card.transform, "IntelHint", cw - 86f, ch - 48f, 72f, 30f, "INTEL ►", 13, z.col, TextAlignmentOptions.MidlineRight, 10);
        }
        AssignArray(so.FindProperty("zombieGridCards"), cardObjs);

        TextBox(p.transform, "LegTxt", x, y + h - 32f, w, 26f, "Click any zombie card to view full combat stats, special abilities & best weapon counter.", 16, ColMuted, TextAlignmentOptions.MidlineLeft, 11);
        return p;
    }

    // Full Comic Zombie Dossier Detail Page (mirrors GuidePage_HeroesDetail!)
    private static GameObject BuildGuidePageZombieDetail(Transform parent, float x, float y, float w, float h, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject p = Group("GuidePage_ZombieDetail", parent);
        float lw = 424f, rx = x + lw + 20f, rw = w - lw - 20f;

        SetSpriteArray(so, "zombieSlotSprites", new[]
        {
            "10_game_art_png/zombie_slot_walker.png",
            "10_game_art_png/zombie_slot_runner.png",
            "10_game_art_png/zombie_slot_heavy.png",
            "10_game_art_png/zombie_slot_riot.png",
            "10_game_art_png/zombie_slot_toxic.png",
            "10_game_art_png/zombie_slot_boss.png"
        });

        // Left Dossier Card: Framed Comic Portrait + Name + Pills + 16-Segment HP/DMG/SPD Bars
        GameObject leftBox = SectionBox(p.transform, "DetailLeft", x, y, lw, h, "", null);
        Image artBorder = ColorRect(leftBox.transform, "ArtBorder", 14f, 14f, lw - 28f, 254f, ColDarah);
        so.FindProperty("zombieDetailArtBorder").objectReferenceValue = artBorder;
        Image dArt = Img(leftBox.transform, "DetailArt", "10_game_art_png/zombie_slot_walker.png", 18f, 18f, lw - 36f, 246f);
        dArt.preserveAspect = false;
        so.FindProperty("zombieDetailArtImage").objectReferenceValue = dArt;

        AssignArray(so.FindProperty("zombieDetailNameTexts"),
            TextPairBox(leftBox.transform, "DetailName", 16f, 278f, lw - 32f, 48f, "WALKER", 38, Color.white, TextAlignmentOptions.Center, 22));

        Image roleBg = ColorRect(leftBox.transform, "RoleBg", lw * 0.5f - 134f, 332f, 126f, 30f, ColToxic);
        so.FindProperty("zombieDetailRoleBg").objectReferenceValue = roleBg;
        so.FindProperty("zombieDetailRoleText").objectReferenceValue = TextBox(leftBox.transform, "RoleTxt", lw * 0.5f - 134f, 332f, 126f, 30f, "NORMAL", 15, ColInk, TextAlignmentOptions.Center, 11);

        ColorRect(leftBox.transform, "MisBg", lw * 0.5f + 8f, 332f, 126f, 30f, ColWell);
        so.FindProperty("zombieDetailMissionText").objectReferenceValue = TextBox(leftBox.transform, "MisTxt", lw * 0.5f + 8f, 332f, 126f, 30f, "M1 – M5", 15, ColGold, TextAlignmentOptions.Center, 11);

        string[] statLbls = { "HP", "DMG", "SPD" };
        SerializedProperty statsProp = so.FindProperty("zombieDetailStatRows");
        statsProp.arraySize = 3;
        for (int r = 0; r < 3; r++)
        {
            float sy = 384f + r * 58f;
            Img(leftBox.transform, $"SRowBg_{r}", "13_rakit_parts/v2_comic_row_dark.png", 14f, sy - 2f, lw - 28f, 52f);
            TextBox(leftBox.transform, $"SLbl_{r}", 26f, sy, 68f, 48f, statLbls[r], 16, ColMuted, TextAlignmentOptions.MidlineLeft, 12);
            var segs = new Image[16];
            float sx0 = 96f, segW = 11f, sgap = 3f;
            for (int s = 0; s < 16; s++)
                segs[s] = ColorRect(leftBox.transform, $"Seg_{r}_{s}", sx0 + s * (segW + sgap), sy + 13f, segW, 22f, ColSegOff);
            TextMeshProUGUI vTxt = TextBox(leftBox.transform, $"SVal_{r}", lw - 102f, sy, 82f, 48f, "90", 20, Color.white, TextAlignmentOptions.MidlineRight, 13);
            SerializedProperty el = statsProp.GetArrayElementAtIndex(r);
            AssignArray(el.FindPropertyRelative("segments"), segs);
            el.FindPropertyRelative("valueText").objectReferenceValue = vTxt;
        }

        // Right Column: 1) INTEL & BEHAVIOR, 2) RECOMMENDED COUNTER (with gun icon!), 3) ALL ZOMBIES (6 quick-switch)
        GameObject abBox = SectionBox(p.transform, "IntelBox", rx, y, rw, 130f, "INTEL & BEHAVIOR", null);
        so.FindProperty("zombieDetailAboutText").objectReferenceValue = TextBox(abBox.transform, "IntelTxt", 20f, 44f, rw - 40f, 78f, "", 18, ColBody, TextAlignmentOptions.TopLeft, 13, true);

        GameObject cntBox = SectionBox(p.transform, "CounterBox", rx, y + 144f, rw, 148f, "RECOMMENDED COUNTER", null);
        ColorRect(cntBox.transform, "GunWell", 18f, 48f, 136f, 84f, ColWell);
        Image cntGun = FitImg(cntBox.transform, "CounterGunArt", Sp("17_senjata/png/gun_hazmat.png"), 86f, 90f, 112f, 58f);
        so.FindProperty("zombieDetailCounterGunImage").objectReferenceValue = cntGun;
        so.FindProperty("zombieDetailCounterTitleText").objectReferenceValue = TextBox(cntBox.transform, "CounterTitle", 170f, 48f, rw - 190f, 30f, "RAPID FIRE • HAZMAT RIFLE", 19, ColGold, TextAlignmentOptions.MidlineLeft, 13);
        so.FindProperty("zombieDetailCounterDescText").objectReferenceValue = TextBox(cntBox.transform, "CounterDesc", 170f, 80f, rw - 190f, 58f, "", 16, ColBody, TextAlignmentOptions.TopLeft, 12, true);

        float ry0 = y + 306f, rh = h - 306f;
        GameObject listBox = SectionBox(p.transform, "ZombieRosterBox", rx, ry0, rw, rh, "ALL ZOMBIES", "Click to switch dossier");
        string[] zNames = { "WALKER", "RUNNER", "HEAVY", "RIOT", "TOXIC", "MUTANT BOSS" };
        string[] zRoles = { "NORMAL", "FAST", "TANK", "ARMORED", "HAZARD", "BOSS" };
        Color[] zCols =
        {
            new Color(0.58f, 0.80f, 0.34f, 1f), new Color(1.00f, 0.54f, 0.14f, 1f), new Color(0.95f, 0.75f, 0.16f, 1f),
            new Color(0.28f, 0.70f, 1.00f, 1f), new Color(0.46f, 0.94f, 0.20f, 1f), new Color(0.94f, 0.20f, 0.22f, 1f)
        };
        string[] zIcons =
        {
            "14_sprites/zombie_walker/r0_c0.png", "14_sprites/zombie_runner/r4_c1.png", "14_sprites/zombie_heavy/r0_c0.png",
            "14_sprites/zombie_riot/r0_c0.png", "14_sprites/zombie_toxic/r0_c0.png", "10_game_art_png/zombie_boss_clean.png"
        };
        UnityAction[] zClicks =
        {
            ctrl.OpenGuideZombieDetail0, ctrl.OpenGuideZombieDetail1, ctrl.OpenGuideZombieDetail2,
            ctrl.OpenGuideZombieDetail3, ctrl.OpenGuideZombieDetail4, ctrl.OpenGuideZombieDetail5
        };

        var rBorders = new Image[6];
        float itemW = (rw - 48f) * 0.5f, itemH = 62f;
        for (int i = 0; i < 6; i++)
        {
            int col = i % 2, row = i / 2;
            float ix = 16f + col * (itemW + 16f);
            float iy = 48f + row * (itemH + 12f);

            GameObject it = new GameObject($"ZRow_{i}", typeof(RectTransform));
            it.transform.SetParent(listBox.transform, false);
            Place(it.GetComponent<RectTransform>(), ix, iy, itemW, itemH);

            rBorders[i] = ColorRect(it.transform, "Bdr", -3f, -3f, itemW + 6f, itemH + 6f, ColInk);
            Image bg = ColorRect(it.transform, "Bg", 0f, 0f, itemW, itemH, ColWell);
            bg.raycastTarget = true;
            Button rb = bg.gameObject.AddComponent<Button>();
            rb.transition = Selectable.Transition.None;
            UnityEventTools.AddPersistentListener(rb.onClick, zClicks[i]);

            ColorRect(it.transform, "Accent", 0f, 0f, 6f, itemH, zCols[i]);
            Image ic = Img(it.transform, "Ic", zIcons[i], 14f, 6f, 52f, 50f, i == 2);
            ic.preserveAspect = true;
            TextBox(it.transform, "Nm", 74f, 6f, itemW - 84f, 28f, zNames[i], 19, Color.white, TextAlignmentOptions.MidlineLeft, 13);
            TextBox(it.transform, "Rl", 74f, 34f, itemW - 84f, 22f, zRoles[i], 13, zCols[i], TextAlignmentOptions.MidlineLeft, 10);
        }
        AssignArray(so.FindProperty("zombieDetailRosterBorders"), rBorders);
        return p;
    }

    private static GameObject BuildGuidePageHowToPlay(Transform parent, float x, float y, float w, float h, OutbreakUIManager uiManager)
    {
        GameObject p = Group("GuidePage_HowToPlay", parent);
        float gh = 104f;
        GameObject goal = SectionBox(p.transform, "GoalBox", x, y, w, gh, "GOAL", null);
        Image hpIc = Img(goal.transform, "GoalIcon", "07_stats_bars/ikon/ikon_hp_heart_chip.png", 20f, 44f, 46f, 46f);
        hpIc.preserveAspect = true;
        TextBox(goal.transform, "GoalTxt", 82f, 42f, w - 380f, 52f, "Complete the mission objective before time runs out. Keep HP above 0 (and above 50% in Mission 3).", 18, Color.white, TextAlignmentOptions.MidlineLeft, 13, true);
        ComicBtn(goal.transform, "Btn_GuideReplayTutorial", w - 284f, 38f, 266f, 54f, "REPLAY TUTORIAL", "green", 20, uiManager != null ? (UnityAction)uiManager.ReplayTutorial : null);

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
        float th = 426f;
        GameObject tbl = SectionBox(p.transform, "AllMissionsBox", x, y, w, th, "", null);

        // Bold electric-blue slanted comic ribbon header (matching approved v2 Missions Guide!)
        Img(tbl.transform, "HeaderBlueV2", "13_rakit_parts/v2_comic_header_blue.png", 12f, 8f, 460f, 44f);
        TextPairBox(tbl.transform, "HeaderBlueTxt", 32f, 10f, 420f, 40f, "SURVIVAL GUIDE  •  5 MISSIONS", 22, Color.white, TextAlignmentOptions.MidlineLeft, 15);
        TextBox(tbl.transform, "ColObj", 488f, 14f, 300f, 28f, "OBJECTIVE", 15, ColMuted, TextAlignmentOptions.MidlineLeft, 11);
        TextBox(tbl.transform, "ColTime", 830f, 14f, 140f, 28f, "TIME", 15, ColMuted, TextAlignmentOptions.MidlineLeft, 11);
        TextBox(tbl.transform, "ColRew", w - 168f, 14f, 140f, 28f, "REWARD", 15, ColMuted, TextAlignmentOptions.MidlineRight, 11);

        string[] zoneNames = { "", "M1 · HIGHWAY", "M2 · OLD BRIDGE", "M3 · TOXIC TOWER", "M4 · DOWNTOWN", "M5 · RED ZONE" };
        string[] mapTags = { "", "MAP 1 • CITY  •  EASY", "MAP 2 • DUSK  •  NORMAL", "MAP 3 • TOXIC  •  HARD", "MAP 4 • RAIN  •  EXPERT", "MAP 5 • RED ZONE  •  NIGHTMARE" };
        string[] badgeFiles =
        {
            "",
            "18_loading_misi/png/loading_target_badge_mission1_easy.png",
            "18_loading_misi/png/loading_target_badge_mission2_normal.png",
            "18_loading_misi/png/loading_target_badge_mission3_hard.png",
            "18_loading_misi/png/loading_target_badge_mission4_expert.png",
            "18_loading_misi/png/loading_target_badge_mission5_nightmare.png"
        };

        for (int i = 0; i < 5; i++)
        {
            int n = i + 1;
            float ry = 60f + i * 71f;
            Img(tbl.transform, $"RowBg_{n}", "13_rakit_parts/v2_comic_row_dark.png", 14f, ry, w - 28f, 64f);
            ColorRect(tbl.transform, $"RowBar_{n}", 18f, ry + 5f, 7f, 52f, MissionColors[n]);
            Img(tbl.transform, $"Badge_{n}", badgeFiles[n], 34f, ry + 5f, 52f, 52f).preserveAspect = true;
            TextPairBox(tbl.transform, $"M_{n}", 98f, ry + 5f, 360f, 30f, zoneNames[n], 22, Color.white, TextAlignmentOptions.MidlineLeft, 15);
            TextBox(tbl.transform, $"Map_{n}", 98f, ry + 34f, 360f, 22f, mapTags[n], 14, MissionColors[n], TextAlignmentOptions.MidlineLeft, 10);
            TextBox(tbl.transform, $"Obj_{n}", 488f, ry, 326f, 62f, MissionGuideObjs[n], 20, Color.white, TextAlignmentOptions.MidlineLeft, 13);
            ColorRect(tbl.transform, $"TmBg_{n}", 822f, ry + 15f, 118f, 32f, new Color(0.06f, 0.08f, 0.12f, 0.9f));
            TextBox(tbl.transform, $"Tm_{n}", 824f, ry + 15f, 114f, 32f, MissionGuideTimes[n], 17, ColSoft, TextAlignmentOptions.Center, 12);
            TextPairBox(tbl.transform, $"Rw_{n}", w - 188f, ry, 158f, 62f, "+" + MissionGuideRewards[n].Replace("+", "$"), 25, ColGold, TextAlignmentOptions.MidlineRight, 16);
        }

        float by = y + th + 16f, bh = h - th - 16f, bw = (w - 20f) * 0.5f;
        GameObject stBox = SectionBox(p.transform, "StarsInfoBox", x, by, bw, bh, "STARS", "max 3 per mission");
        ColorRect(stBox.transform, "TopBarGold", 0f, 0f, bw, 4f, ColGold);
        string[] sRules = { "Clear the mission", "Clear with HP above 50%", "Clear with 30+ sec left" };
        for (int i = 0; i < 3; i++)
        {
            float ry = 46f + i * 52f;
            Img(stBox.transform, $"SR_{i}", "13_rakit_parts/v2_comic_row_dark.png", 14f, ry, bw - 28f, 46f);
            for (int s = 0; s < 3; s++)
                Img(stBox.transform, $"S_{i}_{s}", s <= i ? "06_icons_ui/png/star_filled.png" : "06_icons_ui/png/star_empty.png", 26f + s * 24f, ry + 11f, 22f, 22f).preserveAspect = true;
            TextBox(stBox.transform, $"ST_{i}", 108f, ry, bw - 134f, 44f, sRules[i], 18, Color.white, TextAlignmentOptions.MidlineLeft, 13);
        }

        GameObject gkBox = SectionBox(p.transform, "GoodToKnowBox", x + bw + 20f, by, bw, bh, "GOOD TO KNOW", null);
        ColorRect(gkBox.transform, "TopBarRed", 0f, 0f, bw, 4f, ColDarah);
        string[] tips =
        {
            "Clear a mission to unlock the next one.",
            "Replay cleared missions for more stars (30% cash).",
            "Earn 3–15 stars to unlock Profile stage backgrounds."
        };
        for (int i = 0; i < 3; i++)
        {
            float ry = 46f + i * 52f;
            Img(gkBox.transform, $"GK_{i}", "13_rakit_parts/v2_comic_row_dark.png", 14f, ry, bw - 28f, 46f);
            ColorRect(gkBox.transform, $"GKB_{i}", 24f, ry + 14f, 7f, 16f, ColDarah);
            TextBox(gkBox.transform, $"GKT_{i}", 42f, ry, bw - 68f, 44f, tips[i], 17, ColBody, TextAlignmentOptions.MidlineLeft, 12);
        }
        return p;
    }

    private static GameObject BuildGuidePageHeroesGrid(Transform parent, float x, float y, float w, float h, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject p = Group("GuidePage_HeroesGrid", parent);
        BuildFilterRow(p.transform, x, y, new[] { "ALL", "OWNED", "LOCKED" }, new UnityAction[] { ctrl.GuideHeroFilterOwn0, ctrl.GuideHeroFilterOwn1, ctrl.GuideHeroFilterOwn2 }, so, "heroFilter1Images", "heroFilter1Texts");
        BuildFilterRow(p.transform, x, y + 50f, new[] { "ALL ROLES", "ASSAULT", "SPECIALIST", "TANK" }, new UnityAction[] { ctrl.GuideHeroFilterRole0, ctrl.GuideHeroFilterRole1, ctrl.GuideHeroFilterRole2, ctrl.GuideHeroFilterRole3 }, so, "heroFilter2Images", "heroFilter2Texts");
        ColorRect(p.transform, "Line", x, y + 104f, w, 3f, new Color(0.18f, 0.18f, 0.20f, 1f));

        string[] names = { "ALEKK", "ERIKA", "REX", "VEX", "LUNA", "NOVA", "HANK" };
        string[] arts =
        {
            "10_game_art_png/hero_card_alekk.png", "10_game_art_png/hero_card_erika.png",
            "10_game_art_png/hero_card_rex.png",   "10_game_art_png/hero_card_vex.png",
            "10_game_art_png/hero_card_luna.png",  "10_game_art_png/hero_card_nova.png",
            "10_game_art_png/hero_card_hank.png"
        };
        UnityAction[] opens =
        {
            ctrl.OpenGuideHeroDetail0, ctrl.OpenGuideHeroDetail1, ctrl.OpenGuideHeroDetail2, ctrl.OpenGuideHeroDetail3,
            ctrl.OpenGuideHeroDetail4, ctrl.OpenGuideHeroDetail5, ctrl.OpenGuideHeroDetail6
        };
        BuildGuideGearCards(p.transform, x, y + 116f, w, h - 160f, true, names, arts, opens, so.FindProperty("heroGridCards"));

        Img(p.transform, "LegChk", "06_icons_ui/png/check_badge.png", x, y + h - 34f, 22f, 22f);
        TextBox(p.transform, "LegTxt", x + 30f, y + h - 36f, w - 40f, 26f, "7 Heroes — each brings a unique signature weapon & LV.1–5 upgrades! Click any Hero for stats.", 15, ColMuted, TextAlignmentOptions.MidlineLeft, 11);
        return p;
    }

    private static GameObject BuildGuidePageGunsGrid(Transform parent, float x, float y, float w, float h, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject p = Group("GuidePage_GunsGrid", parent);
        BuildFilterRow(p.transform, x, y, new[] { "ALL", "OWNED", "LOCKED" }, new UnityAction[] { ctrl.GuideGunFilterOwn0, ctrl.GuideGunFilterOwn1, ctrl.GuideGunFilterOwn2 }, so, "gunFilter1Images", "gunFilter1Texts");
        BuildFilterRow(p.transform, x, y + 50f, new[] { "ALL TYPES", "AXE", "RIFLE", "SHOTGUN", "KATANA", "LMG", "SNIPER", "PYRO" }, new UnityAction[] { ctrl.GuideGunFilterType0, ctrl.GuideGunFilterType1, ctrl.GuideGunFilterType2, ctrl.GuideGunFilterType3, ctrl.GuideGunFilterType4, ctrl.GuideGunFilterType5, ctrl.GuideGunFilterType6, ctrl.GuideGunFilterType7 }, so, "gunFilter2Images", "gunFilter2Texts");
        ColorRect(p.transform, "Line", x, y + 104f, w, 3f, new Color(0.18f, 0.18f, 0.20f, 1f));

        string[] names = { "CRIMSON AXE", "HAZMAT", "BUTCHER", "CYBER KATANA", "VULCAN", "PHANTOM", "INFERNO" };
        string[] arts =
        {
            "17_senjata/png/gun_lucky.png", "17_senjata/png/gun_hazmat.png", "17_senjata/png/gun_butcher.png",
            "17_senjata/png/gun_viper.png", "17_senjata/png/gun_vulcan.png", "17_senjata/png/gun_phantom.png",
            "17_senjata/png/gun_inferno.png"
        };
        UnityAction[] opens =
        {
            ctrl.OpenGuideGunDetail0, ctrl.OpenGuideGunDetail1, ctrl.OpenGuideGunDetail2, ctrl.OpenGuideGunDetail3,
            ctrl.OpenGuideGunDetail4, ctrl.OpenGuideGunDetail5, ctrl.OpenGuideGunDetail6
        };
        BuildGuideGearCards(p.transform, x, y + 116f, w, h - 160f, false, names, arts, opens, so.FindProperty("gunGridCards"));

        Img(p.transform, "LegChk", "06_icons_ui/png/check_badge.png", x, y + h - 34f, 22f, 22f);
        TextBox(p.transform, "LegTxt", x + 30f, y + h - 36f, w - 40f, 26f, "7 Signature Weapons bound to each Hero — unlock & upgrade your squad in HEROES.", 15, ColMuted, TextAlignmentOptions.MidlineLeft, 11);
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

    private static void BuildGuideGearCards(Transform parent, float x, float y, float areaW, float areaH, bool isHero, string[] names, string[] arts, UnityAction[] opens, SerializedProperty prop)
    {
        int count = names.Length;
        prop.arraySize = count;
        int cols = 4;
        float gapX = 16f, gapY = 14f;
        float cw = (areaW - (cols - 1) * gapX) / cols;
        float ch = (areaH - gapY) * 0.5f;
        for (int i = 0; i < count; i++)
        {
            int col = i % cols;
            int row = i / cols;
            GameObject card = new GameObject($"GuideCard_{names[i]}", typeof(RectTransform));
            card.transform.SetParent(parent, false);
            Place(card.GetComponent<RectTransform>(), x + col * (cw + gapX), y + row * (ch + gapY), cw, ch);

            Image frame = ColorRect(card.transform, "Frame", 0f, 0f, cw, ch, ColDarah);
            Image inner = ColorRect(card.transform, "Inner", 6f, 6f, cw - 12f, ch - 12f, ColDarkBox);
            inner.raycastTarget = true;
            Button b = inner.gameObject.AddComponent<Button>();
            b.transition = Selectable.Transition.None;
            UnityEventTools.AddPersistentListener(b.onClick, opens[i]);

            Image art;
            if (isHero)
            {
                GameObject mask = new GameObject("ArtMask", typeof(RectTransform), typeof(RectMask2D));
                mask.transform.SetParent(card.transform, false);
                Place(mask.GetComponent<RectTransform>(), 6f, 6f, cw - 12f, ch - 52f);
                art = Img(mask.transform, "Art", arts[i], 0f, 0f, cw - 12f, ch - 52f, false);
                art.preserveAspect = true;
            }
            else
            {
                art = FitImg(card.transform, "Art", Sp(arts[i]), cw * 0.5f, (ch - 52f) * 0.5f + 6f, cw - 40f, ch - 84f);
                art.preserveAspect = true;
            }

            Image lockIc = Img(card.transform, "Lock", "13_rakit_parts/lock_icon.png", cw * 0.5f - 18f, (ch - 52f) * 0.5f - 20f, 36f, 44f);
            lockIc.gameObject.SetActive(false);

            Image chk = Img(card.transform, "Check", "06_icons_ui/png/check_badge.png", cw - 34f, 10f, 24f, 24f);
            GameObject pChip = LocalGroup("PriceChip", card.transform, cw, ch);
            ColorRect(pChip.transform, "Bg", 28f, ch - 76f, cw - 56f, 26f, ColWell);
            TextMeshProUGUI pTxt = TextBox(pChip.transform, "Txt", 32f, ch - 76f, cw - 64f, 26f, "1.000", 14, ColGold, TextAlignmentOptions.Center, 10);
            pChip.SetActive(false);

            TextMeshProUGUI nm = TextBox(card.transform, "Name", 10f, ch - 44f, cw - 20f, 34f, names[i], 22, Color.white, TextAlignmentOptions.Center, 14);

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
        Image dArt;
        if (isHero)
        {
            dArt = Img(leftBox.transform, "DetailArt", "10_game_art_png/hero_slot_alekk.png", 16f, 16f, lw - 32f, 250f, false);
            dArt.preserveAspect = false;
        }
        else
        {
            dArt = FitImg(leftBox.transform, "DetailArt", Sp("17_senjata/png/gun_lucky.png"), lw * 0.5f, 140f, 320f, 180f);
            dArt.preserveAspect = true;
        }
        so.FindProperty(isHero ? "heroDetailArtImage" : "gunDetailArtImage").objectReferenceValue = dArt;

        AssignArray(so.FindProperty(isHero ? "heroDetailNameTexts" : "gunDetailNameTexts"),
            TextPairBox(leftBox.transform, "DetailName", 16f, 276f, lw - 32f, 48f, isHero ? "ALEKK" : "CRIMSON AXE", 40, Color.white, TextAlignmentOptions.Center, 24));

        // 2 status tags
        ColorRect(leftBox.transform, "Tag1Bg", lw * 0.5f - 134f, 330f, 126f, 30f, ColHazard);
        so.FindProperty(isHero ? "heroDetailTag1Text" : "gunDetailTag1Text").objectReferenceValue = TextBox(leftBox.transform, "Tag1Txt", lw * 0.5f - 134f, 330f, 126f, 30f, isHero ? "BALANCED" : "MELEE", 15, ColInk, TextAlignmentOptions.Center, 11);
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
        GameObject listBox = SectionBox(p.transform, "RosterBox", rx, ry0, rw, rh, isHero ? "ALL HEROES" : "ALL GUNS", isHero ? "7 Heroes — unlock & upgrade LV.1–5" : "7 Signature Weapons bound to Heroes");
        string[] rNames = isHero
            ? new[] { "ALEKK", "ERIKA", "REX", "VEX", "LUNA", "NOVA", "HANK" }
            : new[] { "CRIMSON AXE", "HAZMAT", "BUTCHER", "CYBER KATANA", "VULCAN", "PHANTOM", "INFERNO" };
        string[] rSubs = isHero
            ? new[]
            {
                "Axe Fighter (CRIMSON AXE • [F] Axe Storm)",
                "Katana Assassin (CYBER KATANA • 600 Cash)",
                "SWAT Breacher (BUTCHER Shotgun • 1.000)",
                "Bio-Hazmat (HAZMAT Rifle • Day 7 Chest)",
                "Marksman Sniper (PHANTOM • 1.600 Cash)",
                "Pyro-Engineer (INFERNO AoE • 2.200 Cash)",
                "Heavy Tank (VULCAN Minigun • 2.800 Cash)"
            }
            : new[]
            {
                "ALEKK tactical fire axe (38 DMG, 2x pierce)",
                "VEX bio-rifle (Day 7 Daily Chest)",
                "REX 7-pellet shotgun (1.000 Cash)",
                "ERIKA cyan cyber katana (3x cleave • 600 Cash)",
                "HANK 80-round LMG (2.800 Cash)",
                "LUNA 3x piercing sniper (1.600 Cash)",
                "NOVA explosive flame cannon (2.200 Cash)"
            };
        string[] rArts = isHero
            ? new[]
            {
                "10_game_art_png/hero_slot_cutout_alekk.png", "10_game_art_png/hero_slot_cutout_erika.png",
                "10_game_art_png/hero_slot_cutout_rex.png",   "10_game_art_png/hero_slot_cutout_vex.png",
                "10_game_art_png/hero_slot_cutout_luna.png",  "10_game_art_png/hero_slot_cutout_nova.png",
                "10_game_art_png/hero_slot_cutout_hank.png"
            }
            : new[]
            {
                "17_senjata/png/gun_lucky.png", "17_senjata/png/gun_hazmat.png", "17_senjata/png/gun_butcher.png",
                "17_senjata/png/gun_viper.png", "17_senjata/png/gun_vulcan.png", "17_senjata/png/gun_phantom.png",
                "17_senjata/png/gun_inferno.png"
            };
        UnityAction[] rClicks = isHero
            ? new UnityAction[] { ctrl.OpenGuideHeroDetail0, ctrl.OpenGuideHeroDetail1, ctrl.OpenGuideHeroDetail2, ctrl.OpenGuideHeroDetail3, ctrl.OpenGuideHeroDetail4, ctrl.OpenGuideHeroDetail5, ctrl.OpenGuideHeroDetail6 }
            : new UnityAction[] { ctrl.OpenGuideGunDetail0, ctrl.OpenGuideGunDetail1, ctrl.OpenGuideGunDetail2, ctrl.OpenGuideGunDetail3, ctrl.OpenGuideGunDetail4, ctrl.OpenGuideGunDetail5, ctrl.OpenGuideGunDetail6 };

        int rCount = rNames.Length;
        var rBorders = new Image[rCount];
        var rStTxts = new TextMeshProUGUI[rCount];
        var rStBgs = new Image[rCount];
        float rowH = 34f;
        float rowStep = 38f;
        for (int i = 0; i < rCount; i++)
        {
            float ly = 42f + i * rowStep;
            GameObject row = new GameObject($"RRow_{i}", typeof(RectTransform));
            row.transform.SetParent(listBox.transform, false);
            Place(row.GetComponent<RectTransform>(), 16f, ly, rw - 32f, rowH);
            rBorders[i] = ColorRect(row.transform, "Bdr", -2f, -2f, rw - 28f, rowH + 4f, ColInk);
            Image rbg = ColorRect(row.transform, "Bg", 0f, 0f, rw - 32f, rowH, ColWell);
            rbg.raycastTarget = true;
            Button rb = rbg.gameObject.AddComponent<Button>();
            rb.transition = Selectable.Transition.None;
            UnityEventTools.AddPersistentListener(rb.onClick, rClicks[i]);

            Image ic = Img(row.transform, "Ic", rArts[i], 8f, 3f, 56f, rowH - 6f, false);
            ic.preserveAspect = true;
            TextBox(row.transform, "Nm", 72f, 0f, 114f, rowH, rNames[i], 17, Color.white, TextAlignmentOptions.MidlineLeft, 12);
            TextBox(row.transform, "Sub", 188f, 0f, rw - 364f, rowH, rSubs[i], 13, ColSoft, TextAlignmentOptions.MidlineLeft, 10);
            rStBgs[i] = ColorRect(row.transform, "StBg", rw - 170f, (rowH - 24f) * 0.5f, 128f, 24f, ColToxic);
            rStTxts[i] = TextBox(row.transform, "StTxt", rw - 168f, (rowH - 24f) * 0.5f, 124f, 24f, "OWNED", 12, Color.white, TextAlignmentOptions.Center, 9);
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

    // ===================== POPUP 5: BATTLEPASS COMING SOON (COMIC-ACTION V2 REDESIGN) =====================

    private static void BuildBattlepassPopup(Transform parent, OutbreakMenuV13Controller ctrl, SerializedObject so)
    {
        GameObject pop = Group("Popup_Battlepass", parent);
        float bx = 300f, by = 180f, bw = 1320f, bh = 710f;
        GameObject panel = new GameObject("BattlepassPanel", typeof(RectTransform));
        panel.transform.SetParent(pop.transform, false);
        Place(panel.GetComponent<RectTransform>(), bx, by, bw, bh);

        // Bold Chamfered Dark Gunmetal Comic Panel Frame
        Img(panel.transform, "PanelFrameV2", "13_rakit_parts/v2_comic_panel_dark.png", -4f, -4f, bw + 14f, bh + 14f);

        // Season 1 Crimson-Gold Banner Header
        Img(panel.transform, "HeaderRedV2", "13_rakit_parts/v2_comic_header_red.png", 4f, 4f, bw - 8f, 84f);
        ColorRect(panel.transform, "HeaderGoldLine", 4f, 84f, bw - 8f, 4f, ColGold);
        Img(panel.transform, "PassGlow", "13_rakit_parts/glow_yellow.png", 6f, -6f, 102f, 102f, false, 0.45f);
        Img(panel.transform, "PassIcon", "06_icons_ui/png/art_battlepass_badge.png", 24f, 14f, 62f, 62f).preserveAspect = true;
        TextPairBox(panel.transform, "Title", 100f, 10f, 420f, 46f, "BATTLEPASS", 40, Color.white, TextAlignmentOptions.MidlineLeft, 24);
        TextBox(panel.transform, "SeasonTag", 102f, 52f, 460f, 26f, "SEASON 1  •  OUTBREAK RISING", 16, ColGold, TextAlignmentOptions.MidlineLeft, 12);

        // FREE & PREMIUM Track Chip inside header
        ColorRect(panel.transform, "TrackPillOut", bw - 344f, 22f, 244f, 40f, ColInk);
        ColorRect(panel.transform, "TrackPillBg", bw - 341f, 25f, 238f, 34f, new Color(0.11f, 0.13f, 0.19f, 1f));
        ColorRect(panel.transform, "TrackPillBar", bw - 341f, 25f, 6f, 34f, ColGold);
        TextBox(panel.transform, "TrackPillTxt", bw - 332f, 25f, 222f, 34f, "FREE + PREMIUM TRACKS", 14, ColGold, TextAlignmentOptions.Center, 10);

        SpriteBtn(panel.transform, "Btn_CloseBP", Sp("04_buttons/png/btn_close_red.png"), bw - 72f, -26f, 92f, 100f, ctrl.CloseActivePopup);

        // Horizontal Comic XP Milestone Progress Track connecting LVL 1 -> LVL 6!
        float cw = (bw - 72f - 5f * 16f) / 6f;
        float trackY = 122f;
        float firstCx = 36f + cw * 0.5f;
        float lastCx = 36f + 5f * (cw + 16f) + cw * 0.5f;
        ColorRect(panel.transform, "XPTrackInk", firstCx, trackY - 7f, lastCx - firstCx, 14f, ColInk);
        ColorRect(panel.transform, "XPTrackBg", firstCx + 2f, trackY - 4f, lastCx - firstCx - 4f, 8f, new Color(0.18f, 0.21f, 0.29f, 1f));
        ColorRect(panel.transform, "XPTrackPreviewFill", firstCx + 2f, trackY - 4f, (lastCx - firstCx) * 0.24f, 8f, ColGold);

        // 6 Rarity-Coded Comic Reward Tier Cards (with Grand Tier Gold LVL 6!)
        var track = new (string lvl, string rarity, Color col, string art, string amt, string label, bool grand)[]
        {
            ("LVL 1", "COMMON",   new Color(0.45f, 0.84f, 0.22f, 1f), "13_shop_komponen/png/artitem_cash_x1.png",   "+100", "CASH",       false),
            ("LVL 2", "UNCOMMON", new Color(0.91f, 0.22f, 0.24f, 1f), "13_shop_komponen/png/artitem_medkit_x1.png", "x2",   "MEDKIT",     false),
            ("LVL 3", "UNCOMMON", new Color(0.28f, 0.76f, 1.00f, 1f), "13_shop_komponen/png/artitem_ammo_x1.png",   "x2",   "AMMO BOX",   false),
            ("LVL 4", "RARE",     new Color(0.91f, 0.22f, 0.24f, 1f), "13_shop_komponen/png/artitem_medkit_x3.png", "x3",   "MED PACK",   false),
            ("LVL 5", "RARE",     new Color(0.70f, 0.40f, 0.95f, 1f), "13_shop_komponen/png/artitem_cash_x2.png",   "+300", "CASH",       false),
            ("LVL 6", "EPIC",     ColGold,                            "13_shop_komponen/png/artitem_revive.png",    "x1",   "REVIVE + SKIN", true)
        };

        float cardY = 160f, ch = 264f;
        for (int i = 0; i < 6; i++)
        {
            var t = track[i];
            float cx = 36f + i * (cw + 16f);
            float midX = cx + cw * 0.5f;

            // Hex milestone node on the XP track above each card (use real star sprite for Grand Tier 6 so TMP never renders a missing box!)
            Img(panel.transform, $"XPNode_{i}", t.grand ? "13_rakit_parts/v2_comic_bp_track_node_gold.png" : "13_rakit_parts/v2_comic_bp_track_node.png", midX - 20f, trackY - 20f, 40f, 40f);
            if (t.grand)
                Img(panel.transform, "XPNodeStar_5", "06_icons_ui/png/star_filled.png", midX - 10f, trackY - 10f, 20f, 20f).preserveAspect = true;
            else
                TextBox(panel.transform, $"XPNodeTxt_{i}", midX - 16f, trackY - 14f, 32f, 28f, (i + 1).ToString(), 17, Color.white, TextAlignmentOptions.Center, 12);

            // Chamfered Comic Reward Card (Grand Gold frame for LVL 6!)
            Img(panel.transform, $"BPCard_{i}", t.grand ? "13_rakit_parts/v2_comic_bp_card_gold.png" : "13_rakit_parts/v2_comic_panel_dark.png", cx - 3f, cardY - 3f, cw + 8f, ch + 8f);
            ColorRect(panel.transform, $"BPAccent_{i}", cx + 12f, cardY + 5f, cw - 26f, 5f, t.col);

            // Level & Rarity Header
            TextBox(panel.transform, $"BPLvl_{i}", cx + 12f, cardY + 14f, cw - 48f, 26f, t.lvl, 20, t.grand ? ColGold : Color.white, TextAlignmentOptions.MidlineLeft, 13);
            ColorRect(panel.transform, $"BPRarBg_{i}", cx + 12f, cardY + 42f, 84f, 18f, t.col);
            bool darkRar = (t.col.r * 0.3f + t.col.g * 0.6f + t.col.b * 0.1f) > 0.55f;
            TextBox(panel.transform, $"BPRarTxt_{i}", cx + 12f, cardY + 42f, 84f, 18f, t.rarity, 10, darkRar ? ColInk : Color.white, TextAlignmentOptions.Center, 8);
            Img(panel.transform, $"BPLock_{i}", "13_rakit_parts/lock_icon.png", cx + cw - 34f, cardY + 14f, 20f, 24f, false, 0.85f);

            // Radiant glow + vivid item art
            Image gl = Img(panel.transform, $"BPGlow_{i}", t.grand ? "13_rakit_parts/glow_yellow.png" : "13_rakit_parts/glow_red.png", midX - 64f, cardY + 66f, 128f, 128f, false, t.grand ? 0.55f : 0.38f);
            if (!t.grand) gl.color = new Color(t.col.r, t.col.g, t.col.b, 0.38f);
            Img(panel.transform, $"BPArt_{i}", t.art, midX - 50f, cardY + 80f, 100f, 100f, false, 0.92f).preserveAspect = true;

            // Bold Amount + Item Label footer
            ColorRect(panel.transform, $"BPFoot_{i}", cx + 6f, cardY + ch - 68f, cw - 14f, 60f, new Color(0.05f, 0.06f, 0.10f, 0.90f));
            TextPairBox(panel.transform, $"BPAmt_{i}", cx + 8f, cardY + ch - 66f, cw - 18f, 34f, t.amt, 26, t.grand ? ColGold : Color.white, TextAlignmentOptions.Center, 16);
            TextBox(panel.transform, $"BPLbl_{i}", cx + 8f, cardY + ch - 32f, cw - 18f, 22f, t.label, 12, t.col, TextAlignmentOptions.Center, 9);
        }

        // KEEP APPROVED Bold Tilted Crimson-Gold COMING SOON Comic Stamp!
        Image stamp = Img(panel.transform, "ComingSoonStamp", "13_rakit_parts/v2_comic_coming_soon.png", bw * 0.5f - 320f, 214f, 640f, 160f);
        stamp.preserveAspect = true;

        // Styled Dark Comic Info Strip + Bold Slanted Green GOT IT Button
        Img(panel.transform, "InfoStripBg", "13_rakit_parts/v2_comic_row_dark.png", 36f, 450f, bw - 72f, 108f);
        ColorRect(panel.transform, "InfoStripBar", 42f, 458f, 7f, 90f, ColDarah);
        TextPairBox(panel.transform, "Msg1", 66f, 464f, bw - 132f, 36f, "Season 1 rewards are on the way. Check back after the next update!", 24, Color.white, TextAlignmentOptions.MidlineLeft, 15);
        TextBox(panel.transform, "Msg2", 66f, 504f, bw - 132f, 34f, "Complete campaign missions & earn stars to collect XP and unlock Cash, Medkits, Ammo, and Exclusive Gear!", 18, ColSoft, TextAlignmentOptions.MidlineLeft, 12);

        ComicBtn(panel.transform, "Btn_GotIt", bw * 0.5f - 185f, bh - 114f, 370f, 82f, "GOT IT", "green", 36, ctrl.CloseActivePopup);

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
        ColorRect(obj.transform, "Rim", -1f, -1f, w + 2f, h + 2f, new Color(0.20f, 0.24f, 0.33f, 1f));
        ColorRect(obj.transform, "Bg", 1f, 1f, w - 2f, h - 2f, new Color(0.085f, 0.100f, 0.145f, 1f));
        if (!string.IsNullOrEmpty(title))
        {
            ColorRect(obj.transform, "TitleAccent", 1f, 1f, w - 2f, 3f, ColDarah);
            TextBox(obj.transform, "BoxTitle", 18f, 10f, w * 0.6f, 32f, title, 19, ColGold, TextAlignmentOptions.MidlineLeft, 14);
        }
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

    private static GameObject ComicBtn(Transform parent, string name, float x, float y, float w, float h, string label, string variant, int fontSize, UnityAction onClick)
    {
        Sprite norm = Sp($"13_rakit_parts/v2_comic_btn_{variant}.png") ?? Sp("13_rakit_parts/v2_comic_btn_dark.png");
        Sprite hov = variant == "green" ? Sp("13_rakit_parts/v2_comic_btn_green_hover.png") : null;
        GameObject obj = SpriteBtn(parent, name, norm, x - 2f, y - 2f, w + 4f, h + 6f, onClick);
        Image img = obj.GetComponent<Image>();
        img.type = Image.Type.Simple;
        if (hov != null)
        {
            Button b = obj.GetComponent<Button>();
            b.transition = Selectable.Transition.SpriteSwap;
            b.spriteState = new SpriteState { highlightedSprite = hov, selectedSprite = hov, pressedSprite = norm, disabledSprite = Sp("13_rakit_parts/v2_comic_btn_dark.png") };
        }
        if (!string.IsNullOrEmpty(label))
        {
            bool darkTxt = variant == "gold";
            Color tc = darkTxt ? ColInk : Color.white;
            if (darkTxt) TextBox(obj.transform, "Lbl", 8f, 2f, w - 12f, h, label, fontSize, tc, TextAlignmentOptions.Center, Mathf.Max(12, fontSize - 8));
            else TextPairBox(obj.transform, "Lbl", 8f, 2f, w - 12f, h, label, fontSize, tc, TextAlignmentOptions.Center, Mathf.Max(12, fontSize - 8));
        }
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
