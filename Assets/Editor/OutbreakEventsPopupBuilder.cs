using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;
using Outbreak.Core;
using Outbreak.Gameplay;
using Outbreak.UI;

/// <summary>
/// [Editor Builder — Partial OutbreakV13SceneUpdater]
/// Membangun Popup_EventsHub (OUTBREAK Events Hub v2.2: 3 Minigame + 6 Hadiah Eksklusif Event Shop)
/// dengan standar tema komik survival OUTBREAK &amp; zona aman bebas overflow di semua sudut bevel.
/// </summary>
public static partial class OutbreakV13SceneUpdater
{
    private static void DrawSafePanelTopAccent(Transform parent, string name, float px, float py, float pw, Color col)
    {
        float insetL = Mathf.Max(26f, pw * 0.09f);
        float insetR = Mathf.Max(32f, pw * 0.115f);
        ColorRect(parent, name, px + insetL, py + 6f, pw - insetL - insetR, 5f, col);
    }

    private static void BuildEventsHubPopup(Transform parent, OutbreakUIManager uiManager, OutbreakMenuV13Controller ctrl, SerializedObject v13So)
    {
        GameObject pop = CreateBigPopupFrame(parent, "Popup_EventsHub", "EVENTS", ctrl.CloseActivePopup);
        v13So.FindProperty("battlepassPopupRoot").objectReferenceValue = pop;

        // Attach/reuse dedicated OOP OutbreakEventsController on the same canvas root
        OutbreakEventsController evCtrl = ctrl.GetComponent<OutbreakEventsController>();
        if (evCtrl == null) evCtrl = Undo.AddComponent<OutbreakEventsController>(ctrl.gameObject);
        v13So.FindProperty("eventsController").objectReferenceValue = evCtrl;

        var evSo = new SerializedObject(evCtrl);
        evSo.FindProperty("uiManager").objectReferenceValue = uiManager;
        evSo.FindProperty("eventsPopupRoot").objectReferenceValue = pop;
        evSo.FindProperty("navActiveSprite").objectReferenceValue = Sp("16_popups/png/guide_nav_active_blank.png");
        evSo.FindProperty("navInactiveSprite").objectReferenceValue = Sp("16_popups/png/guide_nav_blank.png");
        evSo.FindProperty("btnGoldSprite").objectReferenceValue = Sp("13_rakit_parts/v2_comic_btn_gold.png");
        evSo.FindProperty("btnDarkSprite").objectReferenceValue = Sp("13_rakit_parts/v2_comic_btn_dark.png");
        evSo.FindProperty("btnGreenSprite").objectReferenceValue = Sp("13_rakit_parts/v2_comic_btn_green.png");
        evSo.FindProperty("walkerSprite").objectReferenceValue = Sp("14_sprites/zombie_walker/r0_c0.png");
        evSo.FindProperty("runnerSprite").objectReferenceValue = Sp("14_sprites/zombie_runner/r0_c0.png");
        evSo.FindProperty("toxicSprite").objectReferenceValue = Sp("14_sprites/zombie_toxic/r0_c0.png");
        evSo.FindProperty("survivorHelmetSprite").objectReferenceValue = Sp("06_icons_ui/png/icon_lobby_heroes_helmet.png");

        // ==================== HEADER CASH & TOKENS PLATES (SAFE SLANT INSET) ====================
        GameObject cashPlate = Group("HeaderCashPlate", pop.transform);
        Img(cashPlate.transform, "Bg", "13_rakit_parts/v2_comic_plate_dark.png", 1214f, 122f, 204f, 52f);
        Image cashIc = Img(cashPlate.transform, "Ic", "10_game_art_png/ic_money.png", 1238f, 130f, 36f, 34f);
        cashIc.preserveAspect = true;
        evSo.FindProperty("headerCashText").objectReferenceValue =
            TextBox(cashPlate.transform, "Val", 1278f, 122f, 118f, 48f, "100", 22, ColGold, TextAlignmentOptions.MidlineRight, 14);

        GameObject tokPlate = Group("HeaderTokensPlate", pop.transform);
        Img(tokPlate.transform, "Bg", "13_rakit_parts/v2_comic_plate_dark.png", 1430f, 122f, 246f, 52f);
        Image tokIc = Img(tokPlate.transform, "Ic", "06_icons_ui/png/art_battlepass_badge.png", 1452f, 129f, 36f, 36f);
        tokIc.preserveAspect = true;
        evSo.FindProperty("headerTokensText").objectReferenceValue =
            TextBox(tokPlate.transform, "Val", 1492f, 122f, 162f, 48f, "2 TOKENS", 20, ColGold, TextAlignmentOptions.MidlineRight, 13);

        // ==================== LEFT CHARCOAL SIDEBAR (CLEAN — NO SUPPLIES CLUTTER!) ====================
        float lx = 176f, ly = 216f, lw = 328f, lh = 744f;
        ColorRect(pop.transform, "EventsSideBorder", lx - 3f, ly - 3f, lw + 6f, lh + 6f, ColInk);
        GameObject sb = new GameObject("EventsSidebar", typeof(RectTransform));
        sb.transform.SetParent(pop.transform, false);
        Place(sb.GetComponent<RectTransform>(), lx, ly, lw, lh);
        ColorRect(sb.transform, "Bg", 0f, 0f, lw, lh, new Color(0.071f, 0.071f, 0.082f, 1f));

        TextBox(sb.transform, "LblMinigames", 20f, 16f, 260f, 24f, "MINIGAMES", 14, ColHazard, TextAlignmentOptions.MidlineLeft, 11);

        var navSpec = new (string title, string sub, string badge, Color badgeCol, UnityAction act)[]
        {
            ("DEADEYE RANGE",  "30s Aim • Zombie Targets",    "LIVE", new Color(0.85f, 0.14f, 0.14f, 1f), evCtrl.SelectTab0),
            ("SIGNAL DECRYPT", "Word Radar • Outbreak Lore",  "LIVE", new Color(0.34f, 0.79f, 0.15f, 1f), evCtrl.SelectTab1),
            ("OUTBREAK GRID",  "3x3 Duel vs Zombie AI",       "Bo3",  ColHazard,                           evCtrl.SelectTab2)
        };
        var tabImgs = new Image[3];
        var tabTitles = new TextMeshProUGUI[3];
        var tabSubs = new TextMeshProUGUI[3];
        var tabBadges = new GameObject[3];

        for (int i = 0; i < 3; i++)
        {
            float ny = 48f + i * 114f;
            float nw = lw - 32f, nh = 98f;
            GameObject btnObj = SpriteBtn(sb.transform, $"EventNav_{i}", Sp(i == 0 ? "16_popups/png/guide_nav_active_blank.png" : "16_popups/png/guide_nav_blank.png"), 16f, ny, nw, nh, navSpec[i].act);
            tabImgs[i] = btnObj.GetComponent<Image>();

            // Safe height above yellow bottom stripe (y+68) so BOTH lines stay 100% clear!
            tabTitles[i] = TextBox(btnObj.transform, "Title", 16f, 10f, nw - 84f, 28f, navSpec[i].title, 19, i == 0 ? Color.white : ColSoft, TextAlignmentOptions.MidlineLeft, 13);
            tabSubs[i]   = TextBox(btnObj.transform, "Sub",   16f, 38f, nw - 32f, 22f, navSpec[i].sub,   13, i == 0 ? new Color(1f, 0.91f, 0.72f, 1f) : ColMuted, TextAlignmentOptions.MidlineLeft, 10);

            GameObject bdg = LocalGroup("Badge", btnObj.transform, nw, nh);
            ColorRect(bdg.transform, "Out", nw - 66f, 14f, 48f, 24f, ColInk);
            ColorRect(bdg.transform, "Bg",  nw - 64f, 16f, 44f, 20f, navSpec[i].badgeCol);
            TextBox(bdg.transform, "Txt",   nw - 64f, 16f, 44f, 20f, navSpec[i].badge, 11, ColInk, TextAlignmentOptions.Center, 8);
            bdg.SetActive(i != 0);
            tabBadges[i] = bdg;
        }
        AssignArray(evSo.FindProperty("sidebarTabImages"), tabImgs);
        AssignArray(evSo.FindProperty("sidebarTabTitleTexts"), tabTitles);
        AssignArray(evSo.FindProperty("sidebarTabSubTexts"), tabSubs);
        AssignArray(evSo.FindProperty("sidebarTabBadges"), tabBadges);

        // Clean bottom-anchored REWARDS section (NO YOUR SUPPLIES box!)
        float botDivY = lh - 208f;
        ColorRect(sb.transform, "BotDiv", 20f, botDivY, lw - 40f, 2f, new Color(0.165f, 0.169f, 0.188f, 1f));
        TextBox(sb.transform, "LblRewards", 20f, botDivY + 14f, 260f, 22f, "REWARDS", 14, ColHazard, TextAlignmentOptions.MidlineLeft, 11);

        GameObject shopBtnObj = SpriteBtn(sb.transform, "Btn_EventShopTab", Sp("13_rakit_parts/v2_comic_btn_gold.png"), 16f, botDivY + 46f, lw - 32f, 98f, evCtrl.SelectTab3);
        evSo.FindProperty("eventShopNavImage").objectReferenceValue = shopBtnObj.GetComponent<Image>();
        Image sPack = Img(shopBtnObj.transform, "Icon", "06_icons_ui/png/icon_lobby_shop_pack.png", 20f, 16f, 52f, 52f);
        sPack.preserveAspect = true;
        evSo.FindProperty("eventShopNavTitleText").objectReferenceValue =
            TextBox(shopBtnObj.transform, "Title", 80f, 14f, 196f, 30f, "EVENT SHOP", 21, ColInk, TextAlignmentOptions.MidlineLeft, 15);
        evSo.FindProperty("eventShopNavSubText").objectReferenceValue =
            TextBox(shopBtnObj.transform, "Sub", 80f, 44f, 196f, 22f, "2 TOKENS READY", 13, new Color(0.17f, 0.12f, 0.02f, 1f), TextAlignmentOptions.MidlineLeft, 10);

        TextBox(sb.transform, "VerLbl", 16f, lh - 36f, lw - 32f, 24f, "OUTBREAK  v0.1", 13, ColMuted, TextAlignmentOptions.Center, 10);

        // ==================== RIGHT CONTENT PANE ====================
        float rx = 524f, ry = 216f, rw = 1216f, rh = 744f;
        ColorRect(pop.transform, "ContentBorder", rx - 3f, ry - 3f, rw + 6f, rh + 6f, ColInk);
        GameObject content = new GameObject("EventsContent", typeof(RectTransform));
        content.transform.SetParent(pop.transform, false);
        Place(content.GetComponent<RectTransform>(), rx, ry, rw, rh);
        ColorRect(content.transform, "Bg", 0f, 0f, rw, rh, new Color(0.082f, 0.086f, 0.102f, 1f));

        ColorRect(content.transform, "TitleBar", 24f, 20f, 9f, 36f, new Color(0.788f, 0.110f, 0.133f, 1f));
        evSo.FindProperty("pageTitleText").objectReferenceValue =
            TextBox(content.transform, "PageTitle", 46f, 18f, 520f, 40f, "DEADEYE RANGE", 28, Color.white, TextAlignmentOptions.MidlineLeft, 18);
        evSo.FindProperty("pageSubText").objectReferenceValue =
            TextBox(content.transform, "PageSub", 460f, 24f, rw - 488f, 28f, "30 sec live zombie shooting range  •  shoot zombies, spare survivors!", 15, ColMuted, TextAlignmentOptions.MidlineRight, 11);
        ColorRect(content.transform, "TitleDiv", 24f, 66f, rw - 48f, 3f, new Color(0.149f, 0.153f, 0.176f, 1f));

        // Build 4 modular tab pages
        var pages = new GameObject[4];
        pages[0] = BuildEventPageDeadeyeRange(content.transform, rw, rh, evCtrl, evSo);
        pages[1] = BuildEventPageSignalDecrypt(content.transform, rw, rh, evCtrl, evSo);
        pages[2] = BuildEventPageOutbreakGrid(content.transform, rw, rh, evCtrl, evSo);
        pages[3] = BuildEventPageEventShop(content.transform, rw, rh, evCtrl, evSo);
        AssignArray(evSo.FindProperty("pageRoots"), pages);

        evSo.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(evCtrl);
    }

    // ==================== PAGE 0: DEADEYE RANGE ====================
    private static GameObject BuildEventPageDeadeyeRange(Transform parent, float rw, float rh, OutbreakEventsController evCtrl, SerializedObject evSo)
    {
        GameObject page = LocalGroup("Page_DeadeyeRange", parent, rw, rh);
        float ax = 24f, ay = 84f, aw = 824f, ah = 434f;

        // Street Arena Backdrop
        ColorRect(page.transform, "ArenaOut", ax - 4f, ay - 4f, aw + 8f, ah + 8f, ColInk);
        GameObject arena = new GameObject("RangeArena", typeof(RectTransform), typeof(RectMask2D));
        arena.transform.SetParent(page.transform, false);
        RectTransform arenaRt = arena.GetComponent<RectTransform>();
        Place(arenaRt, ax, ay, aw, ah);
        evSo.FindProperty("rangeArenaRect").objectReferenceValue = arenaRt;

        Image street = Img(arena.transform, "StreetBg", "02_background/bg_map_hires.jpg", 0f, 0f, aw, ah);
        street.raycastTarget = true;
        Button missBtn = street.gameObject.AddComponent<Button>();
        missBtn.transition = Selectable.Transition.None;
        UnityEventTools.AddPersistentListener(missBtn.onClick, evCtrl.OnRangeArenaMissedClick);
        ColorRect(arena.transform, "DarkTint", 0f, 0f, aw, ah, new Color(0.04f, 0.045f, 0.055f, 0.42f));

        // Top 3 HUD chips inside arena
        void RangeChip(string name, float cx, float cw, Color barCol, string initTxt, Color txtCol, string propName)
        {
            ColorRect(arena.transform, name + "Out", cx - 2f, 12f, cw + 4f, 46f, ColInk);
            ColorRect(arena.transform, name + "Bg",  cx,      14f, cw,      42f, new Color(0.055f, 0.059f, 0.075f, 0.93f));
            ColorRect(arena.transform, name + "Bar", cx,      14f, 6f,      42f, barCol);
            evSo.FindProperty(propName).objectReferenceValue =
                TextBox(arena.transform, name + "Txt", cx + 12f, 14f, cw - 18f, 42f, initTxt, 16, txtCol, TextAlignmentOptions.Center, 11);
        }
        RangeChip("TimeChip",  14f,              168f, ColHazard,                             "TIME  00:30",      ColGold,                                "rangeTimerText");
        RangeChip("ScoreChip", aw * 0.5f - 118f, 236f, new Color(0.79f, 0.11f, 0.13f, 1f),    "SCORE  0",         Color.white,                            "rangeScoreText");
        RangeChip("ComboChip", aw - 214f,        200f, new Color(0.34f, 0.79f, 0.15f, 1f),    "COMBO x0 • 100%",  new Color(0.49f, 0.94f, 0.34f, 1f),     "rangeComboText");

        // 4 Interactive Pop-Up Target Slots
        UnityAction[] slotClicks = { evCtrl.OnRangeTargetClicked0, evCtrl.OnRangeTargetClicked1, evCtrl.OnRangeTargetClicked2, evCtrl.OnRangeTargetClicked3 };
        SerializedProperty slotsProp = evSo.FindProperty("rangeTargetSlots");
        slotsProp.arraySize = DeadeyeRangeEvent.MaxSlots;

        for (int i = 0; i < DeadeyeRangeEvent.MaxSlots; i++)
        {
            GameObject slotGo = new GameObject($"RangeTarget_{i}", typeof(RectTransform));
            slotGo.transform.SetParent(arena.transform, false);
            RectTransform srt = slotGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0f, 1f);
            srt.anchorMax = new Vector2(0f, 1f);
            srt.pivot = new Vector2(0.5f, 0.5f);
            srt.sizeDelta = new Vector2(124f, 124f);
            srt.anchoredPosition = new Vector2(160f + i * 160f, -220f);

            Image ring = Img(slotGo.transform, "ReticleRing", "13_rakit_parts/event_sniper_reticle.png", 0f, 0f, 124f, 124f);
            ring.color = new Color(0.85f, 0.14f, 0.14f, 0.95f);

            Image art = Img(slotGo.transform, "Art", "14_sprites/zombie_walker/r0_c0.png", 6f, 6f, 112f, 112f);
            art.preserveAspect = true;
            art.raycastTarget = true;
            Button tBtn = art.gameObject.AddComponent<Button>();
            tBtn.transition = Selectable.Transition.ColorTint;
            tBtn.targetGraphic = art;
            UnityEventTools.AddPersistentListener(tBtn.onClick, slotClicks[i]);

            GameObject tagGo = new GameObject("Tag", typeof(RectTransform));
            tagGo.transform.SetParent(slotGo.transform, false);
            Place(tagGo.GetComponent<RectTransform>(), -4f, -26f, 132f, 24f);
            Image tagBdr = ColorRect(tagGo.transform, "Bdr", 0f, 0f, 132f, 24f, ColGold);
            ColorRect(tagGo.transform, "Bg", 2f, 2f, 128f, 20f, new Color(0.043f, 0.043f, 0.055f, 0.95f));
            TextMeshProUGUI tagTxt = TextBox(tagGo.transform, "Txt", 4f, 0f, 124f, 24f, "+100 KILL!", 12, ColGold, TextAlignmentOptions.Center, 9);

            SerializedProperty el = slotsProp.GetArrayElementAtIndex(i);
            el.FindPropertyRelative("root").objectReferenceValue = slotGo;
            el.FindPropertyRelative("rectTransform").objectReferenceValue = srt;
            el.FindPropertyRelative("ringImage").objectReferenceValue = ring;
            el.FindPropertyRelative("artImage").objectReferenceValue = art;
            el.FindPropertyRelative("tagRoot").objectReferenceValue = tagGo;
            el.FindPropertyRelative("tagBorder").objectReferenceValue = tagBdr;
            el.FindPropertyRelative("tagText").objectReferenceValue = tagTxt;
        }

        // Bottom rule bar inside street arena
        ColorRect(arena.transform, "RuleBar", 0f, ah - 34f, aw, 34f, new Color(0.043f, 0.047f, 0.059f, 0.94f));
        TextBox(arena.transform, "RuleTxt", 10f, ah - 34f, aw - 20f, 34f, "ZOMBIE: +100   •   TOXIC BONUS: +200   •   SURVIVOR HELMET: -50 PENALTY", 14, new Color(0.84f, 0.84f, 0.85f, 1f), TextAlignmentOptions.Center, 10);

        // Right Column: LUNA Instructor Card (with safe-inset crimson top bar!)
        float hx = ax + aw + 22f, hw = rw - ax - aw - 46f;
        Img(page.transform, "LunaCardBg", "13_rakit_parts/v2_comic_panel_dark.png", hx, ay, hw, ah);
        DrawSafePanelTopAccent(page.transform, "LunaTopAccent", hx, ay, hw, new Color(0.79f, 0.11f, 0.13f, 1f));
        TextBox(page.transform, "LunaRoleHdr", hx + 18f, ay + 18f, hw - 42f, 22f, "RANGE INSTRUCTOR", 13, ColHazard, TextAlignmentOptions.Center, 10);
        Image lunaArt = Img(page.transform, "LunaArt", "10_game_art_png/hero_cutout_luna.png", hx + 26f, ay + 42f, hw - 58f, 266f);
        lunaArt.preserveAspect = true;
        TextBox(page.transform, "LunaName", hx + 18f, ay + 312f, hw - 42f, 30f, "LUNA", 25, Color.white, TextAlignmentOptions.Center, 16);
        TextBox(page.transform, "LunaSub",  hx + 18f, ay + 342f, hw - 42f, 20f, "MARKSMAN SNIPER", 13, ColMuted, TextAlignmentOptions.Center, 10);
        ColorRect(page.transform, "BestBdr", hx + 24f, ay + 370f, hw - 54f, 32f, new Color(0.22f, 0.224f, 0.259f, 1f));
        ColorRect(page.transform, "BestBg",  hx + 26f, ay + 372f, hw - 58f, 28f, new Color(0.043f, 0.047f, 0.059f, 1f));
        evSo.FindProperty("rangeBestText").objectReferenceValue =
            TextBox(page.transform, "BestTxt", hx + 26f, ay + 372f, hw - 58f, 28f, "BEST: 0  •  RANK C", 13, ColGold, TextAlignmentOptions.Center, 10);

        // Bottom 4 Aligned Slanted Buttons (EASY / NORMAL / HARD / PLAY RANGE)
        float dy = ay + ah + 22f, dw = 264f;
        var diffs = new (string nm, string sub, UnityAction act)[]
        {
            ("EASY",   "+$150  •  1 TOKEN",  evCtrl.SetRangeDiff0),
            ("NORMAL", "+$250  •  2 TOKENS", evCtrl.SetRangeDiff1),
            ("HARD",   "+$400  •  3 TOKENS", evCtrl.SetRangeDiff2)
        };
        var dImgs = new Image[3];
        var dNms = new TextMeshProUGUI[3];
        var dSubs = new TextMeshProUGUI[3];
        for (int k = 0; k < 3; k++)
        {
            float dx = ax + k * (dw + 16f);
            bool act = (k == 1);
            GameObject db = SpriteBtn(page.transform, $"Btn_RangeDiff_{k}", Sp(act ? "13_rakit_parts/v2_comic_btn_gold.png" : "13_rakit_parts/v2_comic_btn_dark.png"), dx, dy, dw, 84f, diffs[k].act);
            dImgs[k] = db.GetComponent<Image>();
            dNms[k]  = TextBox(db.transform, "Name", 16f, 10f, dw - 38f, 32f, diffs[k].nm,  22, act ? ColInk : Color.white, TextAlignmentOptions.Center, 14);
            dSubs[k] = TextBox(db.transform, "Sub",  16f, 44f, dw - 38f, 24f, diffs[k].sub, 14, act ? new Color(0.16f, 0.11f, 0.02f, 1f) : new Color(0.69f, 0.71f, 0.75f, 1f), TextAlignmentOptions.Center, 10);
        }
        AssignArray(evSo.FindProperty("rangeDiffBtnImages"), dImgs);
        AssignArray(evSo.FindProperty("rangeDiffNameTexts"), dNms);
        AssignArray(evSo.FindProperty("rangeDiffSubTexts"), dSubs);

        GameObject playBtn = SpriteBtn(page.transform, "Btn_PlayRange", Sp("13_rakit_parts/v2_comic_btn_green.png"), hx, dy, hw, 84f, evCtrl.OnRangePlayClicked);
        evSo.FindProperty("rangePlayBtnText").objectReferenceValue =
            TextBox(playBtn.transform, "Txt", 16f, 12f, hw - 38f, 54f, "PLAY RANGE", 26, Color.white, TextAlignmentOptions.Center, 16);

        // Bottom Tip Strip
        ColorRect(page.transform, "TipBdr", ax, dy + 102f, rw - 48f, 46f, new Color(0.149f, 0.153f, 0.176f, 1f));
        ColorRect(page.transform, "TipBg",  ax + 2f, dy + 104f, rw - 52f, 42f, new Color(0.055f, 0.059f, 0.071f, 1f));
        ColorRect(page.transform, "TipTagOut", ax + 10f, dy + 111f, 54f, 28f, ColInk);
        ColorRect(page.transform, "TipTag",    ax + 12f, dy + 113f, 50f, 24f, ColHazard);
        TextBox(page.transform, "TipTagTxt", ax + 12f, dy + 113f, 50f, 24f, "TIP", 13, ColInk, TextAlignmentOptions.Center, 10);
        evSo.FindProperty("rangeTipText").objectReferenceValue =
            TextBox(page.transform, "TipTxt", ax + 76f, dy + 102f, rw - 136f, 46f, "Score 600+ to earn Cash & Event Tokens! Spend Tokens in EVENT SHOP for Crates, Upgrades & Heroes.", 15, new Color(0.784f, 0.784f, 0.80f, 1f), TextAlignmentOptions.MidlineLeft, 11);

        return page;
    }

    // ==================== PAGE 1: SIGNAL DECRYPT (FULL 9x9 WORD RADAR) ====================
    private static GameObject BuildEventPageSignalDecrypt(Transform parent, float rw, float rh, OutbreakEventsController evCtrl, SerializedObject evSo)
    {
        GameObject page = LocalGroup("Page_SignalDecrypt", parent, rw, rh);
        float px = 24f, py = 84f, pw = rw - 48f, ph = rh - 106f; // 1168 x 638

        // Left Board Panel (640 x 638)
        float lw = 640f;
        Img(page.transform, "WordBoardPanel", "13_rakit_parts/v2_comic_panel_dark.png", px, py, lw, ph);
        DrawSafePanelTopAccent(page.transform, "WordBoardAccent", px, py, lw, new Color(0.34f, 0.79f, 0.15f, 1f));

        // 9x9 Grid strictly centered inside Left Board Panel! (54px cells + 5px gap = 526px)
        int n = SignalDecryptEvent.GridSize;
        float cs = 54f, cg = 5f;
        float span = n * cs + (n - 1) * cg; // 526
        float gx0 = px + (lw - 10f - span) * 0.5f;
        float gy0 = py + 32f;

        ColorRect(page.transform, "GridWellOut", gx0 - 8f, gy0 - 8f, span + 16f, span + 16f, ColInk);
        ColorRect(page.transform, "GridWellBg",  gx0 - 5f, gy0 - 5f, span + 10f, span + 10f, new Color(0.043f, 0.047f, 0.055f, 1f));

        var cellBgs = new Image[n * n];
        var cellBdrs = new Image[n * n];
        var cellTxts = new TextMeshProUGUI[n * n];
        for (int r = 0; r < n; r++)
        {
            for (int c = 0; c < n; c++)
            {
                int idx = r * n + c;
                float cx = gx0 + c * (cs + cg);
                float cy = gy0 + r * (cs + cg);
                GameObject cell = new GameObject($"WCell_{r}_{c}", typeof(RectTransform));
                cell.transform.SetParent(page.transform, false);
                Place(cell.GetComponent<RectTransform>(), cx, cy, cs, cs);

                cellBdrs[idx] = ColorRect(cell.transform, "Bdr", 0f, 0f, cs, cs, new Color(0.18f, 0.185f, 0.21f, 1f));
                cellBgs[idx]  = ColorRect(cell.transform, "Bg",  2f, 2f, cs - 4f, cs - 4f, new Color(0.106f, 0.11f, 0.125f, 1f));
                cellBgs[idx].raycastTarget = true;
                var trig = cellBgs[idx].gameObject.AddComponent<OutbreakWordCellTrigger>();
                trig.Init(evCtrl, r, c);
                cellTxts[idx] = TextBox(cell.transform, "Txt", 0f, 0f, cs, cs, "A", 24, Color.white, TextAlignmentOptions.Center, 14);
            }
        }
        AssignArray(evSo.FindProperty("wordCellBgImages"), cellBgs);
        AssignArray(evSo.FindProperty("wordCellBorderImages"), cellBdrs);
        AssignArray(evSo.FindProperty("wordCellTexts"), cellTxts);

        // Status strip cleanly below 9x9 grid inside left board panel
        ColorRect(page.transform, "WStatBg", gx0 - 5f, gy0 + span + 16f, span + 10f, 38f, new Color(0.055f, 0.063f, 0.078f, 1f));
        evSo.FindProperty("wordStatusText").objectReferenceValue =
            TextBox(page.transform, "WStatTxt", gx0 + 4f, gy0 + span + 16f, span - 8f, 38f, "Drag across letters to decrypt all 6 OUTBREAK codes!", 14, ColSoft, TextAlignmentOptions.Center, 10);

        // Right Column Panel: VEX Host + 6 Codes + HINT / NEW PUZZLE
        float rpx = px + lw + 22f, rpw = pw - lw - 22f; // 506 x 638
        Img(page.transform, "VexPanelBg", "13_rakit_parts/v2_comic_panel_dark.png", rpx, py, rpw, ph);
        DrawSafePanelTopAccent(page.transform, "VexTopAccent", rpx, py, rpw, ColHazard);

        // VEX Bio-Hazmat Host + Reward Header
        Image vexArt = Img(page.transform, "VexArt", "10_game_art_png/hero_cutout_vex.png", rpx + 26f, py + 24f, 166f, 186f);
        vexArt.preserveAspect = true;
        TextBox(page.transform, "VexRole", rpx + 204f, py + 34f, rpw - 242f, 24f, "DECRYPT SPECIALIST", 13, ColHazard, TextAlignmentOptions.MidlineLeft, 10);
        TextBox(page.transform, "VexName", rpx + 204f, py + 60f, rpw - 242f, 38f, "VEX", 32, Color.white, TextAlignmentOptions.MidlineLeft, 20);
        TextBox(page.transform, "VexSub",  rpx + 204f, py + 100f, rpw - 242f, 24f, "BIO-HAZMAT INTEL", 14, ColMuted, TextAlignmentOptions.MidlineLeft, 10);
        ColorRect(page.transform, "WRewBg", rpx + 204f, py + 136f, rpw - 244f, 36f, new Color(0.055f, 0.063f, 0.078f, 1f));
        TextBox(page.transform, "WRewTxt", rpx + 214f, py + 136f, rpw - 264f, 36f, "REWARD: +$200  •  +2 TOKENS", 14, ColGold, TextAlignmentOptions.MidlineLeft, 10);
        evSo.FindProperty("wordFoundCountText").objectReferenceValue =
            TextBox(page.transform, "FoundCnt", rpx + 204f, py + 180f, rpw - 244f, 28f, "0 / 6 FOUND", 18, new Color(0.49f, 0.94f, 0.34f, 1f), TextAlignmentOptions.MidlineLeft, 13);

        // 2x3 Word Code Pills cleanly inside safe inner bounds
        var wBgs = new Image[6];
        var wBdrs = new Image[6];
        var wTxts = new TextMeshProUGUI[6];
        float pillW = (rpw - 68f - 14f) * 0.5f; // ~212
        for (int i = 0; i < 6; i++)
        {
            int col = i % 2, row = i / 2;
            float bx = rpx + 28f + col * (pillW + 14f);
            float by = py + 232f + row * 72f;
            wBdrs[i] = ColorRect(page.transform, $"WordBdr_{i}", bx, by, pillW, 56f, new Color(0.188f, 0.192f, 0.220f, 1f));
            wBgs[i]  = ColorRect(page.transform, $"WordBg_{i}",  bx + 2f, by + 2f, pillW - 4f, 52f, new Color(0.106f, 0.110f, 0.125f, 1f));
            wTxts[i] = TextBox(page.transform,   $"WordTxt_{i}", bx + 14f, by, pillW - 28f, 56f, "CODE", 20, Color.white, TextAlignmentOptions.MidlineLeft, 13);
        }
        AssignArray(evSo.FindProperty("wordListBgImages"), wBgs);
        AssignArray(evSo.FindProperty("wordListBorderImages"), wBdrs);
        AssignArray(evSo.FindProperty("wordListTexts"), wTxts);

        // Bottom Slanted HINT & NEW PUZZLE Buttons (strictly inside safe bottom padding!)
        float wBtnY = py + ph - 104f;
        GameObject hintBtn = SpriteBtn(page.transform, "Btn_WordHint", Sp("13_rakit_parts/v2_comic_btn_dark.png"), rpx + 28f, wBtnY, 174f, 68f, evCtrl.OnWordHintClicked);
        TextBox(hintBtn.transform, "Txt", 14f, 4f, 140f, 56f, "HINT", 22, ColGold, TextAlignmentOptions.Center, 14);

        GameObject newPuzBtn = SpriteBtn(page.transform, "Btn_WordNew", Sp("13_rakit_parts/v2_comic_btn_green.png"), rpx + 214f, wBtnY, rpw - 252f, 68f, evCtrl.OnWordNewPuzzleClicked);
        TextBox(newPuzBtn.transform, "Txt", 14f, 4f, rpw - 286f, 56f, "NEW PUZZLE", 22, Color.white, TextAlignmentOptions.Center, 14);

        page.SetActive(false);
        return page;
    }

    // ==================== PAGE 2: OUTBREAK GRID (Bo3 3x3 VS ZOMBIE AI) ====================
    private static GameObject BuildEventPageOutbreakGrid(Transform parent, float rw, float rh, OutbreakEventsController evCtrl, SerializedObject evSo)
    {
        GameObject page = LocalGroup("Page_OutbreakGrid", parent, rw, rh);
        float px = 24f, py = 84f, pw = rw - 48f, ph = rh - 106f;

        // Left Board Panel (640 x 638)
        float lw = 640f;
        Img(page.transform, "GridBoardPanel", "13_rakit_parts/v2_comic_panel_dark.png", px, py, lw, ph);
        DrawSafePanelTopAccent(page.transform, "GridBoardAccent", px, py, lw, new Color(0.79f, 0.11f, 0.13f, 1f));

        // 3x3 Chunky Concrete Cells (158px + 14px gap = 502px centered!)
        float cs = 158f, cg = 14f;
        float span = 3f * cs + 2f * cg; // 502
        float tx0 = px + (lw - 10f - span) * 0.5f;
        float ty0 = py + 38f;
        ColorRect(page.transform, "TTTWellOut", tx0 - 10f, ty0 - 10f, span + 20f, span + 20f, ColInk);
        ColorRect(page.transform, "TTTWellBg",  tx0 - 6f,  ty0 - 6f,  span + 12f, span + 12f, new Color(0.039f, 0.043f, 0.051f, 1f));

        UnityAction[] cellClicks =
        {
            evCtrl.OnGridCell0, evCtrl.OnGridCell1, evCtrl.OnGridCell2,
            evCtrl.OnGridCell3, evCtrl.OnGridCell4, evCtrl.OnGridCell5,
            evCtrl.OnGridCell6, evCtrl.OnGridCell7, evCtrl.OnGridCell8
        };
        var gBgs = new Image[9];
        var gBdrs = new Image[9];
        var gArts = new Image[9];
        for (int k = 0; k < 9; k++)
        {
            int rr = k / 3, cc = k % 3;
            float bx = tx0 + cc * (cs + cg);
            float by = ty0 + rr * (cs + cg);
            GameObject cell = new GameObject($"GridCell_{k}", typeof(RectTransform));
            cell.transform.SetParent(page.transform, false);
            Place(cell.GetComponent<RectTransform>(), bx, by, cs, cs);

            gBdrs[k] = ColorRect(cell.transform, "Bdr", 0f, 0f, cs, cs, new Color(0.188f, 0.192f, 0.220f, 1f));
            gBgs[k]  = ColorRect(cell.transform, "Bg",  3f, 3f, cs - 6f, cs - 6f, new Color(0.106f, 0.110f, 0.125f, 1f));
            gBgs[k].raycastTarget = true;
            Button btn = gBgs[k].gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;
            UnityEventTools.AddPersistentListener(btn.onClick, cellClicks[k]);

            gArts[k] = Img(cell.transform, "MarkArt", "06_icons_ui/png/icon_lobby_heroes_helmet.png", 20f, 18f, cs - 40f, cs - 36f);
            gArts[k].preserveAspect = true;
            gArts[k].enabled = false;
        }
        AssignArray(evSo.FindProperty("gridCellBgImages"), gBgs);
        AssignArray(evSo.FindProperty("gridCellBorderImages"), gBdrs);
        AssignArray(evSo.FindProperty("gridCellArtImages"), gArts);

        // Status banner cleanly below 3x3 board
        Image stBdr = ColorRect(page.transform, "GStatBdr", tx0 - 6f, ty0 + span + 18f, span + 12f, 44f, new Color(0.188f, 0.192f, 0.220f, 1f));
        Image stBg  = ColorRect(page.transform, "GStatBg",  tx0 - 4f, ty0 + span + 20f, span + 8f,  40f, new Color(0.055f, 0.063f, 0.078f, 1f));
        evSo.FindProperty("gridStatusBorder").objectReferenceValue = stBdr;
        evSo.FindProperty("gridStatusBg").objectReferenceValue = stBg;
        evSo.FindProperty("gridStatusText").objectReferenceValue =
            TextBox(page.transform, "GStatTxt", tx0 + 4f, ty0 + span + 20f, span - 8f, 40f, "ROUND 1 (Bo3) — YOUR TURN!", 16, ColGold, TextAlignmentOptions.Center, 11);

        // Right Column Panel: ALEKK Host + Scoreboard + PLAY NEW MATCH
        float rpx = px + lw + 22f, rpw = pw - lw - 22f;
        Img(page.transform, "AlekkPanelBg", "13_rakit_parts/v2_comic_panel_dark.png", rpx, py, rpw, ph);
        DrawSafePanelTopAccent(page.transform, "AlekkTopAccent", rpx, py, rpw, new Color(0.79f, 0.11f, 0.13f, 1f));

        Image alekkArt = Img(page.transform, "AlekkArt", "10_game_art_png/hero_cutout_alekk.png", rpx + 26f, py + 24f, 166f, 186f);
        alekkArt.preserveAspect = true;
        TextBox(page.transform, "AlekkRole", rpx + 204f, py + 34f, rpw - 242f, 24f, "TACTICAL COMMANDER", 13, ColHazard, TextAlignmentOptions.MidlineLeft, 10);
        TextBox(page.transform, "AlekkName", rpx + 204f, py + 60f, rpw - 242f, 38f, "ALEKK", 32, Color.white, TextAlignmentOptions.MidlineLeft, 20);
        TextBox(page.transform, "AlekkSub",  rpx + 204f, py + 100f, rpw - 242f, 24f, "BEST OF 3  •  FIRST TO 2", 14, ColMuted, TextAlignmentOptions.MidlineLeft, 10);
        ColorRect(page.transform, "GRewBg", rpx + 204f, py + 136f, rpw - 244f, 36f, new Color(0.055f, 0.063f, 0.078f, 1f));
        TextBox(page.transform, "GRewTxt", rpx + 214f, py + 136f, rpw - 264f, 36f, "WIN Bo3: +$150  •  +1 TOKEN", 14, ColGold, TextAlignmentOptions.MidlineLeft, 10);

        // Scoreboard Cards (SURVIVOR vs ZOMBIE AI side-by-side)
        float scW = (rpw - 68f - 18f) * 0.5f;
        float scY = py + 242f, scH = 196f;

        // Survivor Card
        ColorRect(page.transform, "SurvOut", rpx + 28f, scY, scW, scH, new Color(0.79f, 0.11f, 0.13f, 1f));
        ColorRect(page.transform, "SurvBg",  rpx + 31f, scY + 3f, scW - 6f, scH - 6f, new Color(0.149f, 0.071f, 0.078f, 1f));
        Img(page.transform, "SurvIc", "06_icons_ui/png/icon_lobby_heroes_helmet.png", rpx + 28f + scW * 0.5f - 30f, scY + 14f, 60f, 60f).preserveAspect = true;
        TextBox(page.transform, "SurvLbl", rpx + 34f, scY + 80f, scW - 12f, 24f, "SURVIVOR", 15, new Color(1f, 0.53f, 0.53f, 1f), TextAlignmentOptions.Center, 11);
        evSo.FindProperty("gridSurvivorScoreText").objectReferenceValue =
            TextBox(page.transform, "SurvVal", rpx + 34f, scY + 108f, scW - 12f, 70f, "0", 54, Color.white, TextAlignmentOptions.Center, 32);

        // Zombie AI Card
        float zbx = rpx + 28f + scW + 18f;
        ColorRect(page.transform, "AiOut", zbx, scY, scW, scH, new Color(0.34f, 0.79f, 0.15f, 1f));
        ColorRect(page.transform, "AiBg",  zbx + 3f, scY + 3f, scW - 6f, scH - 6f, new Color(0.086f, 0.141f, 0.075f, 1f));
        Img(page.transform, "AiIc", "14_sprites/zombie_walker/r0_c0.png", zbx + scW * 0.5f - 32f, scY + 12f, 64f, 64f).preserveAspect = true;
        TextBox(page.transform, "AiLbl", zbx + 6f, scY + 80f, scW - 12f, 24f, "ZOMBIE AI", 15, new Color(0.55f, 1f, 0.44f, 1f), TextAlignmentOptions.Center, 11);
        evSo.FindProperty("gridAiScoreText").objectReferenceValue =
            TextBox(page.transform, "AiVal", zbx + 6f, scY + 108f, scW - 12f, 70f, "0", 54, Color.white, TextAlignmentOptions.Center, 32);

        // PLAY NEW MATCH Button cleanly inside bottom margin
        float gBtnY = py + ph - 104f;
        GameObject newMatchBtn = SpriteBtn(page.transform, "Btn_GridNewMatch", Sp("13_rakit_parts/v2_comic_btn_green.png"), rpx + 28f, gBtnY, rpw - 66f, 68f, evCtrl.OnGridNewMatchClicked);
        TextBox(newMatchBtn.transform, "Txt", 16f, 4f, rpw - 104f, 56f, "PLAY NEW MATCH", 24, Color.white, TextAlignmentOptions.Center, 16);

        page.SetActive(false);
        return page;
    }

    // ==================== PAGE 3: EVENT SHOP (6 EXCLUSIVE REWARDS — ZERO OVERFLOW!) ====================
    private static GameObject BuildEventPageEventShop(Transform parent, float rw, float rh, OutbreakEventsController evCtrl, SerializedObject evSo)
    {
        GameObject page = LocalGroup("Page_EventShop", parent, rw, rh);
        UnityAction[] buyClicks =
        {
            evCtrl.BuyEventOffer0, evCtrl.BuyEventOffer1, evCtrl.BuyEventOffer2,
            evCtrl.BuyEventOffer3, evCtrl.BuyEventOffer4, evCtrl.BuyEventOffer5
        };

        SerializedProperty cardsProp = evSo.FindProperty("shopOfferCards");
        cardsProp.arraySize = EventShopCatalog.Count;

        float cw3 = 374f, ch3 = 304f, gx3 = 23f, gy3 = 22f;
        for (int i = 0; i < EventShopCatalog.Count; i++)
        {
            EventShopOffer offer = EventShopCatalog.Get(i);
            int cc = i % 3, rr = i / 3;
            float cx = 24f + cc * (cw3 + gx3);
            float cy = 86f + rr * (ch3 + gy3);

            GameObject card = new GameObject($"EventShopCard_{i}", typeof(RectTransform));
            card.transform.SetParent(page.transform, false);
            Place(card.GetComponent<RectTransform>(), cx, cy, cw3, ch3);

            Img(card.transform, "PanelBg", "13_rakit_parts/v2_comic_panel_dark.png", 0f, 0f, cw3, ch3);

            // Safe top accent bar strictly inside chamfered top bevel
            float insetL = Mathf.Max(26f, cw3 * 0.09f);
            float insetR = Mathf.Max(32f, cw3 * 0.115f);
            Image topAcc = ColorRect(card.transform, "TopAccent", insetL, 6f, cw3 - insetL - insetR, 5f, offer.TopAccentColor);
            topAcc.gameObject.SetActive(i != 0);

            // Flush gold selection border matching Shop screen
            Image selBorder = Img(card.transform, "SelBorder", "13_rakit_parts/v2_comic_shop_sel_border.png", -2f, -2f, cw3 - 2f, ch3 - 2f);
            selBorder.gameObject.SetActive(i == 0);

            // Tag ribbon cleanly inset inside chamfered corner
            if (!string.IsNullOrEmpty(offer.TagLabel))
            {
                float tW = offer.TagLabel.Length >= 10 ? 132f : 112f;
                Img(card.transform, "TagBg", offer.TagIsRed ? "13_rakit_parts/v2_comic_btn_red.png" : "13_rakit_parts/v2_comic_btn_gold.png", 24f, 20f, tW, 30f);
                TextBox(card.transform, "TagTxt", 24f, 18f, tW - 6f, 28f, offer.TagLabel, 12, offer.TagIsRed ? Color.white : ColInk, TextAlignmentOptions.Center, 9);
            }

            // Artwork strictly below top accent & clear of tags
            float innerCenterW = cw3 - 12f;
            Image art = Img(card.transform, "Art", offer.ArtSpritePath, (innerCenterW - 154f) * 0.5f, 42f, 154f, 108f);
            art.preserveAspect = true;

            if (offer.ShowLevelBadge)
            {
                ColorRect(card.transform, "LvOut", cw3 - 102f, 22f, 70f, 28f, ColInk);
                ColorRect(card.transform, "LvBg",  cw3 - 100f, 24f, 66f, 24f, new Color(0.34f, 0.79f, 0.15f, 1f));
                TextBox(card.transform, "LvTxt",   cw3 - 100f, 24f, 66f, 24f, "+1 LV", 15, Color.white, TextAlignmentOptions.Center, 11);
            }

            TextBox(card.transform, "Title", 20f, 156f, cw3 - 48f, 28f, offer.Title, 19, Color.white, TextAlignmentOptions.Center, 13);
            TextMeshProUGUI subTxt = TextBox(card.transform, "Sub", 20f, 184f, cw3 - 48f, 22f, offer.Subtitle, 13, new Color(0.651f, 0.655f, 0.682f, 1f), TextAlignmentOptions.Center, 10);

            // Price Button cleanly above bottom shadow with centered Token icon + text
            float bw = cw3 - 64f, bh = 56f;
            GameObject buyBtn = SpriteBtn(card.transform, "Btn_BuyOffer", Sp(offer.TokenCost <= 2 ? "13_rakit_parts/v2_comic_btn_green.png" : "13_rakit_parts/v2_comic_btn_dark.png"), 28f, 216f, bw, bh, buyClicks[i]);
            Image bImg = buyBtn.GetComponent<Image>();
            Image bTokIc = Img(buyBtn.transform, "TokIc", "06_icons_ui/png/art_battlepass_badge.png", bw * 0.5f - 82f, 10f, 32f, 32f);
            bTokIc.preserveAspect = true;
            TextMeshProUGUI costTxt = TextBox(buyBtn.transform, "CostTxt", bw * 0.5f - 44f, 0f, 146f, bh - 4f, offer.TokenCost == 1 ? "1 TOKEN" : $"{offer.TokenCost} TOKENS", 21, offer.TokenCost <= 2 ? Color.white : ColGold, TextAlignmentOptions.MidlineLeft, 14);

            SerializedProperty el = cardsProp.GetArrayElementAtIndex(i);
            el.FindPropertyRelative("selectedBorder").objectReferenceValue = selBorder.gameObject;
            el.FindPropertyRelative("topAccent").objectReferenceValue = topAcc;
            el.FindPropertyRelative("subText").objectReferenceValue = subTxt;
            el.FindPropertyRelative("buyBtnImage").objectReferenceValue = bImg;
            el.FindPropertyRelative("costText").objectReferenceValue = costTxt;
        }

        page.SetActive(false);
        return page;
    }
}
