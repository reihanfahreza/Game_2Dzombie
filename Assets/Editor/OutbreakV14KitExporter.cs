using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Outbreak.UI;

/// <summary>
/// Exports every redesigned OUTBREAK v14 UI screen directly from OutbreakUIScene.unity
/// into 1920x1080 Figma-ready NAMED-LAYER .svg files (every panel, button, character, weapon,
/// icon, and live editable text node becomes its own named layer group) alongside 1:1 PNG captures.
///
/// Batch mode:
///   Unity.exe -batchmode -quit -projectPath . -executeMethod OutbreakV14KitExporter.ExportBatch
/// </summary>
public static class OutbreakV14KitExporter
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    private static readonly Dictionary<string, string> B64Cache = new Dictionary<string, string>();
    private static int _clipSeq;

    [MenuItem("Outbreak UI/Export v14 Layered SVG Kit")]
    public static void ExportMenu()
    {
        string outDir = Path.GetFullPath("OUTBREAK_UI_KIT_v14/01_screens");
        ExportAll(outDir);
        EditorUtility.DisplayDialog("OUTBREAK v14 Kit Exporter",
            $"Layered SVG + PNG screens exported to:\n{outDir}", "OK");
    }

    public static void ExportBatch()
    {
        string outDir = Environment.GetEnvironmentVariable("OUTBREAK_V14_OUT");
        if (string.IsNullOrEmpty(outDir))
            outDir = Path.GetFullPath("OUTBREAK_UI_KIT_v14/01_screens");

        EditorSceneManager.OpenScene("Assets/Scenes/OutbreakUIScene.unity", OpenSceneMode.Single);
        ExportAll(outDir);

        // Reload clean scene so nothing is left dirtied
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        EditorSceneManager.OpenScene("Assets/Scenes/OutbreakUIScene.unity", OpenSceneMode.Single);
    }

    private static void ExportAll(string outRoot)
    {
        string svgDir = Path.Combine(outRoot, "svg_layers");
        string pngDir = Path.Combine(outRoot, "png");
        Directory.CreateDirectory(svgDir);
        Directory.CreateDirectory(pngDir);
        B64Cache.Clear();

        var ui = UnityEngine.Object.FindFirstObjectByType<OutbreakUIManager>(FindObjectsInactive.Include);
        if (ui == null) throw new Exception("[OutbreakV14] OutbreakUIManager not found.");

        Canvas canvas = ui.GetComponentInParent<Canvas>(true) ?? ui.GetComponentInChildren<Canvas>(true);
        if (canvas == null) throw new Exception("[OutbreakV14] Canvas not found.");
        RectTransform canvasRt = canvas.GetComponent<RectTransform>();
        Transform root = canvas.transform;

        // Setup crisp 1920x1080 orthographic capture camera (24-bit depth/stencil for Mask)
        var camGo = new GameObject("V14ExportCam");
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.orthographic = true;
        var rtTex = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        cam.targetTexture = rtTex;
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 10f;

        Transform FindNode(string name)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (t.name == name) return t;
            return null;
        }

        void ShowOnly(params Transform[] show)
        {
            var set = new HashSet<Transform>();
            foreach (var s in show) if (s != null) set.Add(s);
            foreach (Transform ch in root)
                if (ch.GetComponent<RectTransform>() != null)
                    ch.gameObject.SetActive(set.Contains(ch));
            foreach (var s in set) s.gameObject.SetActive(true);
        }

        int exportedCount = 0;

        void ExportScreen(string baseName)
        {
            Canvas.ForceUpdateCanvases();
            // Force TMP auto-size / mesh update on all active texts so fontSize is accurate
            foreach (var tmp in root.GetComponentsInChildren<TextMeshProUGUI>(false))
            {
                if (tmp.gameObject.activeInHierarchy) tmp.ForceMeshUpdate(true, true);
            }
            Canvas.ForceUpdateCanvases();

            // 1) Render 1920x1080 PNG
            cam.Render();
            var prev = RenderTexture.active;
            RenderTexture.active = rtTex;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGBA32, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            File.WriteAllBytes(Path.Combine(pngDir, baseName + ".png"), tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);

            // 2) Export named-layer SVG walking active Canvas hierarchy
            string svg = BuildLayeredSvg(canvasRt);
            File.WriteAllText(Path.Combine(svgDir, baseName + ".svg"), svg, new UTF8Encoding(false));
            exportedCount++;
            Debug.Log($"[OutbreakV14] Exported {baseName} (.png + layered .svg)");
        }

        try
        {
            ui.SetLanguage(GameLanguage.English);

            Transform scrMenu     = FindNode("02_MainMenu");
            Transform scrHeroes   = FindNode("03_HeroesScreen");
            Transform scrGuns     = FindNode("04_GunsScreen");
            Transform scrSettings = FindNode("07_SettingsScreen");
            Transform scrShop     = FindNode("08_ShopScreen");
            Transform scrTopUp    = FindNode("10_TopUpScreen");
            Transform scrHud      = FindNode("11_GameplayHUD");
            Transform modalOv     = FindNode("ModalOverlay");
            Transform scrTutorial = FindNode("23_TutorialOverlay");

            var menuCtrl = scrMenu != null ? scrMenu.GetComponent<OutbreakMenuV13Controller>() : null;
            var tutCtrl  = scrTutorial != null ? scrTutorial.GetComponent<OutbreakTutorialOverlay>() : null;
            var loaderComp  = root.GetComponentInChildren<OutbreakLoadingScreen>(true);
            var mLoaderComp = root.GetComponentInChildren<OutbreakMissionLoadingScreen>(true);

            // 01 Loading Screen
            if (loaderComp != null)
            {
                ShowOnly(loaderComp.transform);
                loaderComp.SetProgress(0.45f);
                ExportScreen("01_loading_screen");
            }

            // 02 Main Menu Lobby & All Lobby Popups (Select Mission, Daily, Profile, Guide, Battlepass)
            if (scrMenu != null && menuCtrl != null)
            {
                ShowOnly(scrMenu);
                menuCtrl.OnEnterMainMenu();
                ExportScreen("02_main_menu_lobby");

                menuCtrl.OpenMissionSelectFor(1);
                ExportScreen("03_popup_select_mission_m1");

                menuCtrl.OpenMissionSelectFor(3);
                ExportScreen("04_popup_select_mission_m3");

                menuCtrl.OpenDailyPopup();
                ExportScreen("05_popup_daily_rewards");

                menuCtrl.OpenProfileOverview();
                ExportScreen("06_popup_profile_overview");

                menuCtrl.OpenProfileBgPicker();
                ExportScreen("07_popup_profile_backgrounds");

                menuCtrl.OpenProfileAbout();
                ExportScreen("08_popup_profile_about");

                menuCtrl.OpenGuideHome();
                ExportScreen("09_guide_home");

                menuCtrl.OpenGuideHowToPlay();
                ExportScreen("10_guide_how_to_play");

                menuCtrl.OpenGuideMissions();
                ExportScreen("11_guide_missions");

                menuCtrl.OpenGuideZombies();
                ExportScreen("12_guide_zombies");

                menuCtrl.OpenGuideZombieDetail5();
                ExportScreen("13_guide_zombie_detail_boss");

                menuCtrl.OpenGuideHeroes();
                ExportScreen("14_guide_heroes");

                menuCtrl.OpenGuideHeroDetail1();
                ExportScreen("15_guide_hero_detail_erika");

                menuCtrl.OpenGuideGuns();
                ExportScreen("16_guide_guns");

                menuCtrl.OpenGuideGunDetail3();
                ExportScreen("17_guide_gun_detail_viper");

                menuCtrl.OpenGuideMedkit();
                ExportScreen("18_guide_medkit");

                menuCtrl.OpenBattlepassPopup();
                ExportScreen("19_popup_battlepass");

                // 45-48 NEW Events Hub (all 4 live tabs: Deadeye Range, Signal Decrypt 4-Arah, Outbreak Grid Bo3, Event Shop)
                var evCtrl = scrMenu.GetComponent<OutbreakEventsController>();
                if (evCtrl != null)
                {
                    ui.Inventory.AddEventTokens(3);
                    menuCtrl.OpenEventsPopup();
                    evCtrl.SelectTab(0);
                    ExportScreen("45_events_01_deadeye_range");
                    evCtrl.SelectTab(1);
                    ExportScreen("46_events_02_signal_decrypt");
                    evCtrl.SelectTab(2);
                    ExportScreen("47_events_03_outbreak_grid");
                    evCtrl.SelectTab(3);
                    ExportScreen("48_events_04_event_shop");
                    menuCtrl.CloseActivePopup();
                }

                menuCtrl.OnEnterMainMenu();
            }

            // 20-26 ALL 7 Unified Heroes (ALEKK Axe, ERIKA Katana, REX, VEX, LUNA, NOVA, HANK)
            if (scrHeroes != null)
            {
                ShowOnly(scrHeroes);
                ui.Inventory.AddCash(2500);
                ui.Inventory.UnlockHero(1); // ERIKA
                ui.Inventory.UnlockHero(2); // REX
                ui.Inventory.UnlockHero(3); // VEX
                ui.Inventory.UnlockHero(4); // LUNA
                ui.Inventory.UnlockHero(5); // NOVA
                ui.Inventory.UnlockHero(6); // HANK

                string[] heroFiles =
                {
                    "20_heroes_01_alekk",
                    "21_heroes_02_erika",
                    "22_heroes_03_rex",
                    "23_heroes_04_vex",
                    "24_heroes_05_luna",
                    "25_heroes_06_nova",
                    "26_heroes_07_hank"
                };
                for (int h = 0; h < heroFiles.Length; h++)
                {
                    ui.SetPreviewHeroForTest(h);
                    ui.SetHeroScrollNormalizedForTest(h <= 2 ? 1f : (h == 3 ? 0.5f : 0f));
                    ui.RefreshHeroesUI();
                    ExportScreen(heroFiles[h]);
                }
                ui.SetPreviewHeroForTest(0);
                ui.SetHeroScrollNormalizedForTest(1f);
                ui.RefreshHeroesUI();
            }

            // 28 Shop, 29 Settings, 30 TopUp, 31 Mission Loading / Deploy
            if (scrShop != null)
            {
                ShowOnly(scrShop);
                ui.SelectShopItem0();
                ExportScreen("28_shop_screen");
            }
            if (scrSettings != null)
            {
                ShowOnly(scrSettings);
                ExportScreen("29_settings_screen");
            }
            if (scrTopUp != null)
            {
                ShowOnly(scrTopUp);
                ExportScreen("30_topup_screen");
            }
            if (mLoaderComp != null)
            {
                ShowOnly(mLoaderComp.transform);
                foreach (var tmp in mLoaderComp.GetComponentsInChildren<TextMeshProUGUI>(true))
                    if (tmp.name.StartsWith("GunTileName")) tmp.text = "CRIMSON AXE";
                mLoaderComp.SetProgress(0.48f);
                ExportScreen("31_mission_loading_deploy");
            }

            // 32 Gameplay HUD (Smooth HP + Energy Bar + Octagonal [F] Button) + 32b Persona Cut-In Banner + Modals
            if (scrHud != null)
            {
                ShowOnly(scrHud);
                ExportScreen("32_gameplay_hud");

                Transform cutIn = scrHud.Find("HUD_UltCutInV4");
                if (cutIn != null)
                {
                    cutIn.gameObject.SetActive(true);
                    ExportScreen("32b_gameplay_hud_cutin");
                    cutIn.gameObject.SetActive(false);
                }

                string[] allModalNames =
                {
                    "12_PauseModal", "13_WinModal", "14_LoseModal", "15_ConfirmBuyPopup",
                    "16_NotEnoughCashPopup", "17_PurchaseSuccessPopup", "18_ConfirmQuitPopup",
                    "20_UnlockSuccessPopup", "21_RevivePopup", "22_QuitGamePopup"
                };
                void ExportModal(Transform bg, string modalName, string fileName)
                {
                    Transform m = FindNode(modalName);
                    if (m == null) return;
                    ShowOnly(bg);
                    foreach (string mn in allModalNames)
                    {
                        Transform ot = FindNode(mn);
                        if (ot != null) ot.gameObject.SetActive(false);
                    }
                    if (modalOv != null) modalOv.gameObject.SetActive(true);
                    m.gameObject.SetActive(true);
                    ExportScreen(fileName);
                    m.gameObject.SetActive(false);
                    if (modalOv != null) modalOv.gameObject.SetActive(false);
                }

                ExportModal(scrHud, "12_PauseModal", "33_modal_pause");
                ExportModal(scrHud, "13_WinModal", "34_modal_victory");
                ExportModal(scrHud, "14_LoseModal", "35_modal_defeat");
                ExportModal(scrHud, "21_RevivePopup", "36_modal_revive");
                ExportModal(scrShop ?? scrHud, "15_ConfirmBuyPopup", "37_popup_confirm_buy");
                ExportModal(scrHud, "18_ConfirmQuitPopup", "38_popup_confirm_quit");
            }

            // 39-44 Tutorial Cinematic Comic Cut-In (Welcome EN/ID/ZH, Base Tour, Combat Training HUD)
            if (tutCtrl != null && scrMenu != null)
            {
                ShowOnly(scrMenu, scrTutorial);
                if (menuCtrl != null) menuCtrl.OnEnterMainMenu();

                tutCtrl.ShowWelcome();
                ExportScreen("39_tutorial_cutin_welcome_en");

                ui.SetLanguage(GameLanguage.Indonesian);
                ExportScreen("40_tutorial_cutin_welcome_id");

                ui.SetLanguage(GameLanguage.Chinese);
                ExportScreen("41_tutorial_cutin_welcome_zh");

                ui.SetLanguage(GameLanguage.English);
                tutCtrl.BeginLobbyTour();
                ExportScreen("42_tutorial_base_tour_step1");
                tutCtrl.NextStep();
                tutCtrl.NextStep();
                ExportScreen("43_tutorial_base_tour_step3");
                tutCtrl.HideAll();
            }

            if (tutCtrl != null && scrHud != null)
            {
                ShowOnly(scrHud, scrTutorial);
                ui.UpdateLiveHUDTraining("STEP 2 / 4");
                tutCtrl.ShowTrainingHud();
                tutCtrl.UpdateTrainingProgress(1, 0.34f, "1 / 3", false, false);
                ExportScreen("44_tutorial_combat_training_hud");
                tutCtrl.HideAll();
            }

            Debug.Log($"[OutbreakV14] COMPLETE: Exported {exportedCount} screens (PNG + Layered Figma SVG) to {outRoot}");
        }
        finally
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.worldCamera = null;
            UnityEngine.Object.DestroyImmediate(camGo);
            rtTex.Release();
            UnityEngine.Object.DestroyImmediate(rtTex);
        }
    }

    private static string BuildLayeredSvg(RectTransform canvasRt)
    {
        _clipSeq = 0;
        var defs = new StringBuilder(2048);
        defs.AppendLine("    <filter id=\"tint_black\"><feColorMatrix type=\"matrix\" values=\"0 0 0 0 0  0 0 0 0 0  0 0 0 0 0  0 0 0 1 0\"/></filter>");
        var body = new StringBuilder(65536);

        body.AppendLine("  <rect id=\"CANVAS_BG\" x=\"0\" y=\"0\" width=\"1920\" height=\"1080\" fill=\"#0B0D12\"/>");

        foreach (Transform ch in canvasRt)
        {
            if (!ch.gameObject.activeSelf) continue;
            EmitNode(ch, canvasRt, 1f, "  ", defs, body);
        }

        var sb = new StringBuilder(defs.Length + body.Length + 512);
        sb.AppendLine("<svg xmlns=\"http://www.w3.org/2000/svg\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" width=\"1920\" height=\"1080\" viewBox=\"0 0 1920 1080\">");
        if (defs.Length > 0)
        {
            sb.AppendLine("  <defs>");
            sb.Append(defs);
            sb.AppendLine("  </defs>");
        }
        sb.Append(body);
        sb.AppendLine("</svg>");
        return sb.ToString();
    }

    private static bool HasVisibleContent(Transform t)
    {
        if (!t.gameObject.activeSelf) return false;
        var cg = t.GetComponent<CanvasGroup>();
        if (cg != null && cg.alpha <= 0.005f) return false;
        var g = t.GetComponent<Graphic>();
        if (g != null && g.enabled && g.color.a > 0.005f) return true;
        foreach (Transform c in t)
            if (HasVisibleContent(c)) return true;
        return false;
    }

    private static void EmitNode(Transform t, RectTransform canvasRt, float parentAlpha, string indent, StringBuilder defs, StringBuilder body)
    {
        if (!t.gameObject.activeSelf) return;
        var rt = t.GetComponent<RectTransform>();
        if (rt == null) return;

        var cg = t.GetComponent<CanvasGroup>();
        float alpha = parentAlpha * (cg != null ? cg.alpha : 1f);
        if (alpha <= 0.005f) return;

        bool hasKids = false;
        foreach (Transform c in t) { if (HasVisibleContent(c)) { hasKids = true; break; } }

        var graphic = t.GetComponent<Graphic>();
        bool hasSelf = graphic != null && graphic.enabled && graphic.color.a > 0.005f;
        if (!hasSelf && !hasKids) return;

        string id = SanitizeId(t.name);

        // Compute SVG bounding geometry from world corners
        var corners = new Vector3[4];
        rt.GetWorldCorners(corners); // 0=BL, 1=TL, 2=TR, 3=BR
        Vector2 ToSvg(Vector3 w)
        {
            Vector3 loc = canvasRt.InverseTransformPoint(w);
            return new Vector2(loc.x - canvasRt.rect.xMin, canvasRt.rect.yMax - loc.y);
        }
        Vector2 bl = ToSvg(corners[0]);
        Vector2 tl = ToSvg(corners[1]);
        Vector2 tr = ToSvg(corners[2]);
        Vector2 br = ToSvg(corners[3]);

        float bw = Vector2.Distance(tl, tr);
        float bh = Vector2.Distance(tl, bl);
        Vector2 center = (tl + tr + bl + br) * 0.25f;
        float angleDeg = Mathf.Atan2(tr.y - tl.y, tr.x - tl.x) * Mathf.Rad2Deg;
        // Detect horizontal flip via 2D cross product of (TR-TL) x (BL-TL)
        Vector2 ex = tr - tl;
        Vector2 ey = bl - tl;
        float cross = ex.x * ey.y - ex.y * ey.x;
        bool flipX = cross < 0f;
        bool isAxisAligned = Mathf.Abs(angleDeg) < 0.08f && !flipX;
        float minX = tl.x;
        float minY = tl.y;

        // Check Mask / RectMask2D for clipping children
        var rectMask = t.GetComponent<RectMask2D>();
        var uiMask = t.GetComponent<Mask>();
        bool clipsKids = hasKids && ((rectMask != null && rectMask.enabled) || (uiMask != null && uiMask.enabled));
        string clipId = null;
        if (clipsKids && bw > 0.5f && bh > 0.5f)
        {
            clipId = $"clip_{++_clipSeq}";
            if (uiMask != null && uiMask.enabled && t.name == "WedgeMask")
            {
                // Exact angled crimson wedge polygon (0,0 -> 568,0 -> 486,316 -> 0,316 scaled to rect)
                float p1x = minX + bw * (568f / 580f);
                float p2x = minX + bw * (486f / 580f);
                defs.AppendLine($"    <clipPath id=\"{clipId}\"><polygon points=\"{F(minX)},{F(minY)} {F(p1x)},{F(minY)} {F(p2x)},{F(minY + bh)} {F(minX)},{F(minY + bh)}\"/></clipPath>");
            }
            else if (uiMask != null && uiMask.enabled && t.name == "TourWedgeMask")
            {
                float p1x = minX + bw * (166f / 172f);
                float p2x = minX + bw * (144f / 172f);
                defs.AppendLine($"    <clipPath id=\"{clipId}\"><polygon points=\"{F(minX)},{F(minY)} {F(p1x)},{F(minY)} {F(p2x)},{F(minY + bh)} {F(minX)},{F(minY + bh)}\"/></clipPath>");
            }
            else if (uiMask != null && uiMask.enabled && t.name == "SlotContentMask")
            {
                float ch = bh < 160f ? 12f : 14f;
                defs.AppendLine($"    <clipPath id=\"{clipId}\"><polygon points=\"{F(minX + ch)},{F(minY)} {F(minX + bw)},{F(minY)} {F(minX + bw)},{F(minY + bh - ch)} {F(minX + bw - ch)},{F(minY + bh)} {F(minX)},{F(minY + bh)} {F(minX)},{F(minY + ch)}\"/></clipPath>");
            }
            else
            {
                defs.AppendLine($"    <clipPath id=\"{clipId}\"><rect x=\"{F(minX)}\" y=\"{F(minY)}\" width=\"{F(bw)}\" height=\"{F(bh)}\"/></clipPath>");
            }
        }

        if (hasKids)
        {
            body.AppendLine($"{indent}<g id=\"{id}\">");
            string childIndent = indent + "  ";
            if (hasSelf && !(uiMask != null && uiMask.enabled && !uiMask.showMaskGraphic))
                EmitGraphic(graphic, id + "_bg", minX, minY, bw, bh, center, angleDeg, flipX, isAxisAligned, alpha, childIndent, defs, body);

            if (clipId != null)
            {
                body.AppendLine($"{childIndent}<g id=\"{id}_clipped\" clip-path=\"url(#{clipId})\">");
                foreach (Transform c in t) EmitNode(c, canvasRt, alpha, childIndent + "  ", defs, body);
                body.AppendLine($"{childIndent}</g>");
            }
            else
            {
                foreach (Transform c in t) EmitNode(c, canvasRt, alpha, childIndent, defs, body);
            }
            body.AppendLine($"{indent}</g>");
        }
        else if (hasSelf)
        {
            EmitGraphic(graphic, id, minX, minY, bw, bh, center, angleDeg, flipX, isAxisAligned, alpha, indent, defs, body);
        }
    }

    private static void EmitGraphic(
        Graphic g, string id, float x, float y, float w, float h, Vector2 center,
        float angleDeg, bool flipX, bool axisAligned, float parentAlpha, string indent, StringBuilder defs, StringBuilder body)
    {
        if (w <= 0.2f || h <= 0.2f) return;
        float a = Mathf.Clamp01(g.color.a * parentAlpha);
        if (a <= 0.005f) return;

        string tfAttr = "";
        float drawX = x, drawY = y;
        if (!axisAligned)
        {
            string flipStr = flipX ? " scale(-1,1)" : "";
            tfAttr = $" transform=\"translate({F(center.x)},{F(center.y)}) rotate({F(angleDeg)}){flipStr}\"";
            drawX = -w * 0.5f;
            drawY = -h * 0.5f;
        }
        string opAttr = a < 0.995f ? $" opacity=\"{F(a)}\"" : "";

        // 1) TextMeshProUGUI -> Real Editable SVG <text> Layer!
        if (g is TextMeshProUGUI tmp)
        {
            if (string.IsNullOrWhiteSpace(tmp.text)) return;
            EmitText(tmp, id, drawX, drawY, w, h, tfAttr, a, indent, body);
            return;
        }

        // 2) Image
        if (g is Image img)
        {
            if (img.sprite == null)
            {
                string hex = HexRgb(img.color);
                body.AppendLine($"{indent}<rect id=\"{id}\" x=\"{F(drawX)}\" y=\"{F(drawY)}\" width=\"{F(w)}\" height=\"{F(h)}\" fill=\"{hex}\"{opAttr}{tfAttr}/>");
                return;
            }

            // Crisp vector circle for circle_tint / ring_tint so Figma gets editable shapes!
            string spName = img.sprite.name;
            if (spName == "circle_tint")
            {
                string hex = HexRgb(img.color);
                body.AppendLine($"{indent}<ellipse id=\"{id}\" cx=\"{F(drawX + w * 0.5f)}\" cy=\"{F(drawY + h * 0.5f)}\" rx=\"{F(w * 0.5f)}\" ry=\"{F(h * 0.5f)}\" fill=\"{hex}\"{opAttr}{tfAttr}/>");
                return;
            }
            if (spName == "v5_smooth_bar_fill")
            {
                bool isHoriz = img.type == Image.Type.Filled && img.fillMethod == Image.FillMethod.Horizontal;
                float fw = isHoriz ? w * Mathf.Clamp01(img.fillAmount) : w;
                if (fw <= 0.2f) return;
                string hex = HexRgb(img.color);
                body.AppendLine($"{indent}<g id=\"{id}\"{opAttr}{tfAttr}>");
                body.AppendLine($"{indent}  <rect x=\"{F(drawX)}\" y=\"{F(drawY)}\" width=\"{F(fw)}\" height=\"{F(h)}\" fill=\"{hex}\"/>");
                body.AppendLine($"{indent}  <rect x=\"{F(drawX)}\" y=\"{F(drawY)}\" width=\"{F(fw)}\" height=\"{F(h * 0.30f)}\" fill=\"#FFFFFF\" opacity=\"0.22\"/>");
                body.AppendLine($"{indent}</g>");
                return;
            }
            if (spName == "ui_ult_btn_inner")
            {
                string hex = HexRgb(img.color);
                float c = Mathf.Min(w, h) * 0.22f;
                string pts = $"{F(drawX + c)},{F(drawY + 4f)} {F(drawX + w - c)},{F(drawY + 4f)} {F(drawX + w - 4f)},{F(drawY + c)} {F(drawX + w - 4f)},{F(drawY + h - c)} {F(drawX + w - c)},{F(drawY + h - 4f)} {F(drawX + c)},{F(drawY + h - 4f)} {F(drawX + 4f)},{F(drawY + h - c)} {F(drawX + 4f)},{F(drawY + c)}";
                body.AppendLine($"{indent}<polygon id=\"{id}\" points=\"{pts}\" fill=\"{hex}\"{opAttr}{tfAttr}/>");
                return;
            }
            if (spName == "tut_cutin_wedge_mask" || spName == "tut_tour_wedge_mask")
            {
                // Solid crimson vector polygon matching the exact mask!
                string hex = HexRgb(img.color);
                float ratioTop = spName == "tut_cutin_wedge_mask" ? (568f / 580f) : (166f / 172f);
                float ratioBot = spName == "tut_cutin_wedge_mask" ? (486f / 580f) : (144f / 172f);
                body.AppendLine($"{indent}<polygon id=\"{id}\" points=\"{F(drawX)},{F(drawY)} {F(drawX + w * ratioTop)},{F(drawY)} {F(drawX + w * ratioBot)},{F(drawY + h)} {F(drawX)},{F(drawY + h)}\" fill=\"{hex}\"{opAttr}{tfAttr}/>");
                return;
            }

            // Embedded PNG/JPG sprite
            string assetPath = AssetDatabase.GetAssetPath(img.sprite.texture);
            string dataUri = GetDataUri(assetPath);
            if (string.IsNullOrEmpty(dataUri)) return;

            // Handle horizontal filled images (e.g. HP/objective/loading bars) by CLIPPING
            // the full-width sprite instead of squishing its width!
            bool isHorizFilled = img.type == Image.Type.Filled && img.fillMethod == Image.FillMethod.Horizontal;
            float fillRatio = isHorizFilled ? Mathf.Clamp01(img.fillAmount) : 1f;
            float drawW = w * fillRatio;
            if (drawW <= 0.2f) return;

            // Detect pure-black silhouette shadows (e.g. AlekkShadow) so SVG renders a real shadow instead of full-color duplicate
            bool isBlackShadow = img.color.r < 0.08f && img.color.g < 0.08f && img.color.b < 0.08f;
            string fltAttr = isBlackShadow ? " filter=\"url(#tint_black)\"" : "";

            string par = img.preserveAspect ? "xMidYMid meet" : "none";
            if (isHorizFilled && fillRatio < 0.999f)
            {
                string fillClipId = $"clip_{++_clipSeq}";
                defs.AppendLine($"    <clipPath id=\"{fillClipId}\"><rect x=\"{F(drawX)}\" y=\"{F(drawY)}\" width=\"{F(drawW)}\" height=\"{F(h)}\"/></clipPath>");
                body.AppendLine($"{indent}<g id=\"{id}_fillclip\" clip-path=\"url(#{fillClipId})\">");
                body.AppendLine($"{indent}  <image id=\"{id}\" x=\"{F(drawX)}\" y=\"{F(drawY)}\" width=\"{F(w)}\" height=\"{F(h)}\" preserveAspectRatio=\"{par}\"{opAttr}{fltAttr}{tfAttr} href=\"{dataUri}\"/>");
                body.AppendLine($"{indent}</g>");
            }
            else
            {
                body.AppendLine($"{indent}<image id=\"{id}\" x=\"{F(drawX)}\" y=\"{F(drawY)}\" width=\"{F(w)}\" height=\"{F(h)}\" preserveAspectRatio=\"{par}\"{opAttr}{fltAttr}{tfAttr} href=\"{dataUri}\"/>");
            }
            return;
        }

        // 3) RawImage (e.g. scrolling crimson stripes tile)
        if (g is RawImage raw && raw.texture != null)
        {
            string assetPath = AssetDatabase.GetAssetPath(raw.texture);
            string dataUri = GetDataUri(assetPath);
            if (string.IsNullOrEmpty(dataUri)) return;
            body.AppendLine($"{indent}<image id=\"{id}\" x=\"{F(drawX)}\" y=\"{F(drawY)}\" width=\"{F(w)}\" height=\"{F(h)}\" preserveAspectRatio=\"none\"{opAttr}{tfAttr} href=\"{dataUri}\"/>");
        }
    }

    private static void EmitText(
        TextMeshProUGUI tmp, string id, float x, float y, float w, float h,
        string tfAttr, float alpha, string indent, StringBuilder body)
    {
        float fSize = tmp.fontSize;
        if (fSize <= 1f) fSize = 16f;
        bool isBold = (tmp.fontStyle & FontStyles.Bold) != 0 || tmp.fontWeight >= FontWeight.Bold;
        string weight = isBold ? "900" : "600";
        string hex = HexRgb(tmp.color);
        string opAttr = alpha < 0.995f ? $" opacity=\"{F(alpha)}\"" : "";

        // Horizontal alignment
        string anchor = "start";
        float tx = x;
        var al = tmp.alignment;
        if (al == TextAlignmentOptions.Center || al == TextAlignmentOptions.Top || al == TextAlignmentOptions.Bottom ||
            al == TextAlignmentOptions.Midline || al == TextAlignmentOptions.Baseline || al == TextAlignmentOptions.Capline)
        {
            anchor = "middle";
            tx = x + w * 0.5f;
        }
        else if (al == TextAlignmentOptions.Right || al == TextAlignmentOptions.TopRight || al == TextAlignmentOptions.BottomRight ||
                 al == TextAlignmentOptions.MidlineRight || al == TextAlignmentOptions.BaselineRight)
        {
            anchor = "end";
            tx = x + w;
        }

        // Split lines cleanly (preserve TMP <color=#HEX> spans!)
        string raw = tmp.text.Replace("\r\n", "\n").Replace("\r", "\n");
        string[] lines = raw.Split('\n');
        float lineH = fSize * 1.18f;
        float totalH = lines.Length * lineH;

        float startY;
        if (al == TextAlignmentOptions.TopLeft || al == TextAlignmentOptions.Top || al == TextAlignmentOptions.TopRight)
            startY = y + fSize * 0.92f;
        else if (al == TextAlignmentOptions.BottomLeft || al == TextAlignmentOptions.Bottom || al == TextAlignmentOptions.BottomRight)
            startY = y + h - totalH + fSize * 0.92f;
        else
            startY = y + (h - totalH) * 0.5f + fSize * 0.88f;

        body.Append($"{indent}<text id=\"{id}\" x=\"{F(tx)}\" y=\"{F(startY)}\" font-family=\"Inter, Arial Black, Segoe UI, sans-serif\" font-size=\"{F(fSize)}\" font-weight=\"{weight}\" fill=\"{hex}\" text-anchor=\"{anchor}\"{opAttr}{tfAttr}>");
        for (int i = 0; i < lines.Length; i++)
        {
            string lineContent = ConvertTmpRichTextToTspans(lines[i], hex);
            if (lines.Length == 1)
                body.Append(lineContent);
            else
                body.Append($"<tspan x=\"{F(tx)}\" dy=\"{(i == 0 ? "0" : F(lineH))}\">{lineContent}</tspan>");
        }
        body.AppendLine("</text>");
    }

    private static readonly Regex ColorTagRe = new Regex(@"<color=(#[0-9A-Fa-f]{6,8})>(.*?)</color>", RegexOptions.Singleline);
    private static readonly Regex StripTagRe = new Regex(@"<[^>]+>");

    private static string ConvertTmpRichTextToTspans(string line, string defaultHex)
    {
        if (!line.Contains("<")) return XmlEsc(line);
        var sb = new StringBuilder(line.Length + 64);
        int last = 0;
        foreach (Match m in ColorTagRe.Matches(line))
        {
            if (m.Index > last)
                sb.Append(XmlEsc(StripTagRe.Replace(line.Substring(last, m.Index - last), "")));
            string col = m.Groups[1].Value;
            if (col.Length == 9) col = col.Substring(0, 7);
            string inner = StripTagRe.Replace(m.Groups[2].Value, "");
            sb.Append($"<tspan fill=\"{col}\">{XmlEsc(inner)}</tspan>");
            last = m.Index + m.Length;
        }
        if (last < line.Length)
            sb.Append(XmlEsc(StripTagRe.Replace(line.Substring(last), "")));
        return sb.ToString();
    }

    private static string GetDataUri(string assetPath)
    {
        if (string.IsNullOrEmpty(assetPath)) return null;
        if (B64Cache.TryGetValue(assetPath, out string cached)) return cached;
        string full = Path.GetFullPath(assetPath);
        if (!File.Exists(full)) return null;
        byte[] bytes = File.ReadAllBytes(full);
        string ext = Path.GetExtension(full).ToLowerInvariant();
        string mime = (ext == ".jpg" || ext == ".jpeg") ? "image/jpeg" : "image/png";
        string uri = $"data:{mime};base64,{Convert.ToBase64String(bytes)}";
        B64Cache[assetPath] = uri;
        return uri;
    }

    private static string HexRgb(Color c)
    {
        Color32 c32 = c;
        return $"#{c32.r:X2}{c32.g:X2}{c32.b:X2}";
    }

    private static string SanitizeId(string s)
    {
        if (string.IsNullOrEmpty(s)) return "Layer";
        var sb = new StringBuilder(s.Length);
        foreach (char c in s)
            sb.Append((char.IsLetterOrDigit(c) || c == '_' || c == '-') ? c : '_');
        if (sb.Length == 0 || char.IsDigit(sb[0])) sb.Insert(0, "L_");
        return sb.ToString();
    }

    private static string XmlEsc(string s)
    {
        return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
    }

    private static string F(float v) => v.ToString("0.##", Inv);
}
