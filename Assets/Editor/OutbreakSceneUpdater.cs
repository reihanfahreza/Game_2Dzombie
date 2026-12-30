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

                // Preview all 5 pins unlocked (matching Demo Mode) so we visually verify every pin icon + route!
                Transform pinsRootPrev = Find(menu, "MissionPins");
                if (pinsRootPrev != null)
                {
                    for (int pn = 1; pn <= 5; pn++)
                    {
                        Transform p = FindPrefix(pinsRootPrev, $"Pin_Mission_{pn}_");
                        if (p == null) continue;
                        Image hImg = p.Find("PinHex")?.GetComponent<Image>();
                        Sprite uSp = V9Sprite($"13_rakit_parts/pin_hex_{pn}.png");
                        if (hImg != null && uSp != null) hImg.sprite = uSp;
                        Transform wi = p.Find("WeaponIcon");
                        if (wi != null) wi.gameObject.SetActive(true);
                        Transform lo = p.Find("LockOverlay");
                        if (lo != null) lo.gameObject.SetActive(false);
                    }
                    Capture("v13_lobby_allpins.png");
                }

                v13.OpenMissionSelectFor(1);
                Capture("v13_mission_select.png");

                v13.OpenMissionSelectFor(3);
                Capture("v13_mission_select_m3.png");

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

                v13.OpenGuideZombies();
                Capture("v13_guide_zombies.png");

                v13.OpenGuideZombieDetail5();
                Capture("v13_guide_zombie_detail.png");

                v13.OpenGuideHeroes();
                Capture("v13_guide_heroes.png");

                v13.OpenGuideHeroDetail1();
                Capture("v13_guide_heroes_detail.png");

                v13.OpenGuideGuns();
                Capture("v13_guide_guns.png");

                v13.OpenGuideGunDetail3();
                Capture("v13_guide_guns_detail.png");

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

        Transform shopScr = Find(root, "08_ShopScreen");
        if (shopScr != null)
        {
            ShowOnlyScreen(shopScr);
            ui.SelectShopItem0();
            Capture("v13_shop.png");
        }

        Transform topUpScr = Find(root, "10_TopUpScreen");
        if (topUpScr != null)
        {
            ShowOnlyScreen(topUpScr);
            Capture("v13_topup.png");
        }

        // Capture live gameplay modals & popups over 11_GameplayHUD + ModalOverlay
        Transform hudBg = Find(root, "11_GameplayHUD");
        Transform modalOv = Find(root, "ModalOverlay");
        string[] allModalNames =
        {
            "12_PauseModal", "13_WinModal", "14_LoseModal", "15_ConfirmBuyPopup",
            "16_NotEnoughCashPopup", "17_PurchaseSuccessPopup", "18_ConfirmQuitPopup",
            "20_UnlockSuccessPopup", "21_RevivePopup", "22_QuitGamePopup"
        };
        void CaptureModalOverHud(string modalName, string fileName)
        {
            Transform m = Find(root, modalName);
            if (m == null) return;
            ShowOnlyScreen(hudBg);
            foreach (string mn in allModalNames)
            {
                Transform ot = Find(root, mn);
                if (ot != null) ot.gameObject.SetActive(false);
            }
            if (modalOv != null) modalOv.gameObject.SetActive(true);
            m.gameObject.SetActive(true);
            Capture(fileName);
            m.gameObject.SetActive(false);
            if (modalOv != null) modalOv.gameObject.SetActive(false);
        }
        CaptureModalOverHud("12_PauseModal", "v13_pause.png");
        CaptureModalOverHud("13_WinModal", "v13_win.png");
        CaptureModalOverHud("14_LoseModal", "v13_lose.png");
        CaptureModalOverHud("21_RevivePopup", "v13_revive.png");
        CaptureModalOverHud("15_ConfirmBuyPopup", "v13_confirm_buy.png");

        Transform heroesScr = Find(root, "03_HeroesScreen");
        if (heroesScr != null)
        {
            ShowOnlyScreen(heroesScr);
            ui.SelectHero0();
            Capture("v13_heroes_alekk.png");
            ui.SelectHero1();
            Capture("v13_heroes_erika.png");
            ui.SelectHero2();
            Capture("v13_heroes_hank.png");
            ui.SelectHero0();
        }

        Transform gunsScr = Find(root, "04_GunsScreen");
        if (gunsScr != null)
        {
            ShowOnlyScreen(gunsScr);
            ui.SelectGun0();
            Capture("v13_guns_lucky.png");
            ui.SelectGun1();
            Capture("v13_guns_hazmat.png");
            ui.SelectGun2();
            Capture("v13_guns_butcher.png");
            ui.SelectGun3();
            Capture("v13_guns_viper.png");
            ui.SelectGun4();
            Capture("v13_guns_vulcan.png");

            // Also verify all 5 gun slots in unlocked state (matches Player unlocked-all-guns showcase)
            ui.SelectGun0();
            Transform gunSlotsList = gunsScr.Find("SlotsList");
            if (gunSlotsList != null)
            {
                var prevLockState = new List<(GameObject l, GameObject u, bool la, bool ua)>();
                foreach (Transform sl in gunSlotsList)
                {
                    Transform lk = Find(sl, "LockedVisuals");
                    Transform unl = Find(sl, "UnlockedVisuals");
                    if (lk != null && unl != null)
                    {
                        prevLockState.Add((lk.gameObject, unl.gameObject, lk.gameObject.activeSelf, unl.gameObject.activeSelf));
                        lk.gameObject.SetActive(false);
                        unl.gameObject.SetActive(true);
                    }
                }
                Capture("v13_guns_all_unlocked.png");
                foreach (var st in prevLockState) { st.l.SetActive(st.la); st.u.SetActive(st.ua); }
            }
        }

        // Capture live Simplified Chinese (中文) verification screens + Tutorial Onboarding previews!
        Transform tutObj = Find(root, "23_TutorialOverlay");
        var tutOverlay = tutObj != null ? tutObj.GetComponent<OutbreakTutorialOverlay>() : null;
        if (tutOverlay != null && menu != null)
        {
            ShowOnlyScreen(menu);
            var v13 = menu.GetComponent<OutbreakMenuV13Controller>();
            if (v13 != null) v13.OnEnterMainMenu();

            // Welcome Popup (EN)
            tutOverlay.ShowWelcome();
            Capture("v13_tutorial_welcome.png");

            // Welcome Popup (ID)
            ui.SetLanguage(GameLanguage.Indonesian);
            Capture("v13_tutorial_welcome_id.png");

            // Welcome Popup (中文)
            ui.SetLanguage(GameLanguage.Chinese);
            Capture("v13_tutorial_welcome_zh.png");
            ui.SetLanguage(GameLanguage.English);

            // Lobby Spotlight Tour Step 1 (HEROES & GUNS) + Step 3 (PLAY)
            tutOverlay.BeginLobbyTour();
            Capture("v13_tutorial_tour1.png");
            tutOverlay.NextStep();
            tutOverlay.NextStep();
            Capture("v13_tutorial_tour3.png");
            tutOverlay.HideAll();
        }
        if (tutOverlay != null && hudBg != null)
        {
            ShowOnlyScreen(hudBg);
            ui.UpdateLiveHUDTraining("STEP 2 / 4");
            tutOverlay.ShowTrainingHud();
            tutOverlay.UpdateTrainingProgress(1, 0.34f, "1 / 3", false, false);
            Capture("v13_tutorial_training.png");
            tutOverlay.HideAll();
        }

        // Capture live Simplified Chinese (中文) verification screens to verify zero missing CJK glyphs!
        ui.SetLanguage(GameLanguage.Chinese);
        if (menu != null)
        {
            ShowOnlyScreen(menu);
            var v13 = menu.GetComponent<OutbreakMenuV13Controller>();
            if (v13 != null) v13.OnEnterMainMenu();
            Capture("v13_lobby_zh.png");
        }
        if (settings != null)
        {
            ShowOnlyScreen(settings);
            Capture("v13_settings_zh.png");
        }
        if (gunsScr != null)
        {
            ShowOnlyScreen(gunsScr);
            ui.SelectGun3();
            Capture("v13_guns_zh.png");
            ui.SelectGun0();
        }
        ui.SetLanguage(GameLanguage.English);

        var loaderComp = root.GetComponentInChildren<OutbreakLoadingScreen>(true);
        if (loaderComp != null)
        {
            ShowOnlyScreen(loaderComp.transform);
            loaderComp.SetProgress(0.45f);
            Capture("v13_loading.png");
        }

        var mLoaderComp = root.GetComponentInChildren<OutbreakMissionLoadingScreen>(true);
        if (mLoaderComp != null)
        {
            ShowOnlyScreen(mLoaderComp.transform);
            mLoaderComp.SetProgress(0.48f);
            Capture("v13_mission_loading.png");
        }

        // Render live street lineup of all 3 redesigned Heroes + all 6 Zombies on 11_GameplayHUD!
        Transform hud = Find(root, "11_GameplayHUD");
        var gpCtrl = root.GetComponentInChildren<OutbreakGameplayController>(true);
        var gpSo = gpCtrl != null ? new SerializedObject(gpCtrl) : null;
        RectTransform worldRt = gpSo != null ? gpSo.FindProperty("gameplayWorld")?.objectReferenceValue as RectTransform : null;
        RectTransform heroRt = gpSo != null ? gpSo.FindProperty("heroRect")?.objectReferenceValue as RectTransform : null;
        Transform world = worldRt != null ? worldRt.transform : null;
        Transform defHero = heroRt != null ? heroRt.transform : null;
        if (hud != null && world != null)
        {
            ShowOnlyScreen(hud);
            var tempObjs = new List<GameObject>();
            void PlaceUnit(string folder, int row, int col, float x, float y, float w, float h, bool flipX)
            {
                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{KitPath}14_sprites/{folder}/r{row}_c{col}.png");
                if (sp == null) return;
                var go = new GameObject("Preview_" + folder, typeof(RectTransform), typeof(Image));
                go.transform.SetParent(world, false);
                var grt = go.GetComponent<RectTransform>();
                grt.anchorMin = new Vector2(0f, 1f);
                grt.anchorMax = new Vector2(0f, 1f);
                grt.pivot = new Vector2(0.5f, 0.5f);
                grt.sizeDelta = new Vector2(w, h);
                grt.anchoredPosition = new Vector2(x, -y);
                grt.localScale = new Vector3(flipX ? -1f : 1f, 1f, 1f);
                var gimg = go.GetComponent<Image>();
                gimg.sprite = sp;
                gimg.preserveAspect = true;
                tempObjs.Add(go);
            }
            // Hide default HeroPlayer so all 3 heroes stand neatly on the left side facing right
            if (defHero != null) defHero.gameObject.SetActive(false);

            // 3 Heroes on the left (shooting/ready poses — ALEKK LUCKY, ERIKA VIPER SMG, HANK VULCAN LMG!)
            PlaceUnit("hero", 2, 1, 210f, 770f, 240f, 230f, false);
            PlaceUnit("hero_erika_viper", 2, 1, 415f, 845f, 330f, 230f, false);
            PlaceUnit("hero_hank_vulcan", 2, 1, 610f, 770f, 330f, 230f, false);

            // 6 Zombies on the right (facing left toward the heroes!)
            PlaceUnit("zombie_walker", 1, 0, 910f, 745f, 215f, 200f, false);
            PlaceUnit("zombie_runner", 4, 1, 1070f, 870f, 230f, 220f, false);
            PlaceUnit("zombie_heavy", 1, 0, 1215f, 740f, 255f, 240f, true);
            PlaceUnit("zombie_riot", 2, 2, 1365f, 865f, 250f, 240f, false);
            PlaceUnit("zombie_toxic", 2, 2, 1525f, 745f, 245f, 235f, false);
            PlaceUnit("zombie_boss", 2, 2, 1735f, 820f, 410f, 360f, false);

            Capture("v13_lineup_heroes_zombies.png");
            foreach (var t in tempObjs) Object.DestroyImmediate(t);
            if (defHero != null) defHero.gameObject.SetActive(true);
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
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "05_panels_cards/png/menu_profile_button_blank.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "10_game_art_png/hero_card_alekk.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "10_game_art_png/hero_cutout_alekk.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "10_game_art_png/hero_slot_cutout_alekk.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/dossier_city_sil.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_comic_panel_dark.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_ic_sfx_on.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_comic_coming_soon.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_comic_unlock_banner.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_comic_starbar_empty.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_comic_iconbtn_green.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_comic_quickslot_medkit.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_comic_header_blue.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_comic_bp_card_gold.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_comic_gun_slot_frame.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_comic_hero_slot_frame.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_comic_deploy_dock.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_deploy_seg_red.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "13_rakit_parts/v2_deploy_seg_head.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "10_game_art_png/zombie_card_boss.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "14_sprites/hero_hazmat/r0_c0.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "14_sprites/hero_butcher/r0_c0.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "14_sprites/hero_erika_lucky/r0_c0.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "14_sprites/hero_hank_lucky/r0_c0.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "14_sprites/hero_hank_hazmat/r0_c0.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "14_sprites/hero_viper/r0_c0.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "14_sprites/hero_hank_vulcan/r0_c0.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "17_senjata/png/gun_viper.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "17_senjata/png/gun_vulcan.png") == null
            || AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + "16_popups/png/member_reihan.png") == null)
        {
            OutbreakUIImporter.SetupSpritesAndSlicing();
        }

        var scene = uiManager.gameObject.scene;
        Undo.SetCurrentGroupName(UndoName);
        int undoGroup = Undo.GetCurrentGroup();
        Transform root = uiManager.transform;
        Undo.RecordObject(uiManager, UndoName);
        OutbreakSceneBuilder.EnsureTMPFont();
        EnsureChineseFallbackFont();
        EnsureAll7HeroAndHudV3SpritesImported();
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
        changes += ApplyHeroesAndGunsRedesignV2(root, uiManager);
        changes += ApplyGameplayHudComicV2(root, uiManager);
        changes += ApplyRemainingScreensComicV2(root, uiManager);
        changes += ApplyTutorialOnboardingV2(root, uiManager);
        changes += ApplyZombieRoster(root);
        changes += ApplyLoadingRunners(root);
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

    private const string CjkFallbackAssetPath = "Assets/TextMesh Pro/Resources/Fonts & Materials/OutbreakCJKFallback SDF.asset";

    /// <summary>
    /// Creates or updates a standalone pre-baked Static SDF CJK TMP_FontAsset containing every Chinese character
    /// used in OutbreakLocalization, and wires it as a fallback on both LiberationSans SDF and TMP Settings.
    /// Because all glyphs are baked into the saved SDF atlas, Simplified Chinese renders cleanly on every machine!
    /// </summary>
    private static void EnsureChineseFallbackFont()
    {
        string allChars = OutbreakLocalization.GetAllChineseCharacters();
        TMP_FontAsset cjk = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(CjkFallbackAssetPath);

        bool needsBake = cjk == null || cjk.atlasTextures == null || cjk.atlasTextures.Length == 0 || cjk.atlasTextures[0] == null;
        if (!needsBake)
        {
            if (!cjk.HasCharacters(allChars, out List<char> missingChars) && missingChars != null && missingChars.Count > 0)
                needsBake = true;
        }

        if (needsBake)
        {
            TMP_FontAsset baked = TMP_FontAsset.CreateFontAsset("Microsoft YaHei", "Bold", 42);
            if (baked == null) baked = TMP_FontAsset.CreateFontAsset("Microsoft YaHei", "Regular", 42);
            if (baked == null) baked = TMP_FontAsset.CreateFontAsset("SimHei", "Regular", 42);

            if (baked == null)
            {
                Debug.LogWarning("[OutbreakUI] Could not find an OS CJK font (Microsoft YaHei / SimHei) to bake CJK fallback.");
                return;
            }

            baked.isMultiAtlasTexturesEnabled = true;
            baked.TryAddCharacters(allChars, out string missing);
            baked.atlasPopulationMode = AtlasPopulationMode.Static;
            baked.name = "OutbreakCJKFallback SDF";

            if (cjk != null)
            {
                AssetDatabase.DeleteAsset(CjkFallbackAssetPath);
            }

            AssetDatabase.CreateAsset(baked, CjkFallbackAssetPath);
            if (baked.material != null)
            {
                baked.material.name = "OutbreakCJKFallback Material";
                if (baked.atlasTextures != null && baked.atlasTextures.Length > 0 && baked.atlasTextures[0] != null)
                    baked.material.mainTexture = baked.atlasTextures[0];
                AssetDatabase.AddObjectToAsset(baked.material, baked);
            }
            if (baked.atlasTextures != null)
            {
                for (int i = 0; i < baked.atlasTextures.Length; i++)
                {
                    if (baked.atlasTextures[i] == null) continue;
                    baked.atlasTextures[i].name = $"OutbreakCJKFallback Atlas {i}";
                    AssetDatabase.AddObjectToAsset(baked.atlasTextures[i], baked);
                }
            }
            EditorUtility.SetDirty(baked);
            AssetDatabase.SaveAssets();
            AssetDatabase.ImportAsset(CjkFallbackAssetPath, ImportAssetOptions.ForceUpdate);
            cjk = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(CjkFallbackAssetPath);
            Debug.Log($"[OutbreakUI] Baked CJK fallback SDF font ({allChars.Length} chars, missing={(missing != null ? missing.Length : 0)}, atlases={(cjk?.atlasTextures?.Length ?? 0)}).");
        }

        if (cjk == null) return;

        // 1) Attach to LiberationSans SDF fallbackFontAssetTable
        TMP_FontAsset baseFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if (baseFont != null)
        {
            if (baseFont.fallbackFontAssetTable == null) baseFont.fallbackFontAssetTable = new List<TMP_FontAsset>();
            baseFont.fallbackFontAssetTable.RemoveAll(f => f == null);
            if (!baseFont.fallbackFontAssetTable.Contains(cjk))
            {
                baseFont.fallbackFontAssetTable.Add(cjk);
                EditorUtility.SetDirty(baseFont);
            }
        }

        // 2) Attach to TMP Settings global fallbackFontAssets
        TMP_Settings tmpSettings = AssetDatabase.LoadAssetAtPath<TMP_Settings>("Assets/TextMesh Pro/Resources/TMP Settings.asset");
        if (tmpSettings != null)
        {
            var sSo = new SerializedObject(tmpSettings);
            var fbProp = sSo.FindProperty("m_fallbackFontAssets");
            if (fbProp != null && fbProp.isArray)
            {
                bool found = false;
                for (int i = 0; i < fbProp.arraySize; i++)
                    if (fbProp.GetArrayElementAtIndex(i).objectReferenceValue == cjk) { found = true; break; }
                if (!found)
                {
                    int idx = fbProp.arraySize;
                    fbProp.InsertArrayElementAtIndex(idx);
                    fbProp.GetArrayElementAtIndex(idx).objectReferenceValue = cjk;
                    sSo.ApplyModifiedPropertiesWithoutUndo();
                    EditorUtility.SetDirty(tmpSettings);
                }
            }
        }
        AssetDatabase.SaveAssets();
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

    // Wire all 5 stage backgrounds (Map 1..5, 1920x1080) onto gameplay controller and v13 menu previews
    private static int ApplyMission2Background(Transform root)
    {
        int changes = 0;
        string[] bgFiles =
        {
            "02_background/bg_game.jpg",
            "02_background/bg_game2.jpg",
            "02_background/bg_game3.jpg",
            "02_background/bg_game4.jpg",
            "02_background/bg_game5.jpg"
        };

        var sprites = new Sprite[bgFiles.Length];
        for (int i = 0; i < bgFiles.Length; i++)
            sprites[i] = AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + bgFiles[i]);

        var ctrl = root.GetComponentInChildren<OutbreakGameplayController>(true);
        if (ctrl != null)
        {
            var so = new SerializedObject(ctrl);
            var prop2 = so.FindProperty("mission2BgSprite");
            if (prop2 != null && sprites[1] != null && prop2.objectReferenceValue != sprites[1])
            {
                prop2.objectReferenceValue = sprites[1];
                changes++;
            }

            var arr = so.FindProperty("missionBgSprites");
            if (arr != null)
            {
                bool diff = arr.arraySize != sprites.Length;
                if (!diff)
                {
                    for (int i = 0; i < sprites.Length; i++)
                        if (arr.GetArrayElementAtIndex(i).objectReferenceValue != sprites[i]) { diff = true; break; }
                }
                if (diff)
                {
                    arr.arraySize = sprites.Length;
                    for (int i = 0; i < sprites.Length; i++)
                        arr.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
                    changes++;
                }
            }
            if (changes > 0) so.ApplyModifiedProperties();
        }

        var v13 = root.GetComponentInChildren<OutbreakMenuV13Controller>(true);
        if (v13 != null)
        {
            var so = new SerializedObject(v13);
            var arr = so.FindProperty("missionMapSprites");
            if (arr != null)
            {
                bool diff = arr.arraySize != sprites.Length;
                if (!diff)
                {
                    for (int i = 0; i < sprites.Length; i++)
                        if (arr.GetArrayElementAtIndex(i).objectReferenceValue != sprites[i]) { diff = true; break; }
                }
                if (diff)
                {
                    arr.arraySize = sprites.Length;
                    for (int i = 0; i < sprites.Length; i++)
                        arr.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
                    so.ApplyModifiedProperties();
                    changes++;
                }
            }
        }

        return changes;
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

        // Update the 5 Mission Pin icons to the v9.2 themed mission icons (19_ikon_misi) & center inside PinHex!
        Transform pinsRoot = mapView.transform.Find("MissionPins");
        if (pinsRoot != null)
        {
            for (int n = 1; n <= 5; n++)
            {
                Transform pin = FindPrefix(pinsRoot, $"Pin_Mission_{n}_");
                Transform hexT = pin != null ? pin.Find("PinHex") : null;
                RectTransform hexRt = hexT != null ? hexT.GetComponent<RectTransform>() : null;
                Transform iconT = pin != null ? pin.Find("WeaponIcon") : null;
                Image iconImg = iconT != null ? iconT.GetComponent<Image>() : null;
                Sprite themedSp = V9Sprite($"19_ikon_misi/png/ikon_misi_{n}_{V9ZoneSlugs[n]}.png");
                if (iconImg != null && themedSp != null)
                {
                    Vector2 targetSize = new Vector2(70f, 70f);
                    Vector2 targetPos = hexRt != null
                        ? new Vector2(hexRt.anchoredPosition.x - 2f, hexRt.anchoredPosition.y + 15f)
                        : iconImg.rectTransform.anchoredPosition;
                    if (iconImg.sprite != themedSp
                        || !iconImg.preserveAspect
                        || (iconImg.rectTransform.sizeDelta - targetSize).sqrMagnitude > 0.5f
                        || (iconImg.rectTransform.anchoredPosition - targetPos).sqrMagnitude > 0.5f)
                    {
                        Undo.RecordObject(iconImg, UndoName);
                        Undo.RecordObject(iconImg.rectTransform, UndoName);
                        iconImg.sprite = themedSp;
                        iconImg.preserveAspect = true;
                        iconImg.rectTransform.sizeDelta = targetSize;
                        iconImg.rectTransform.anchoredPosition = targetPos;
                        changes++;
                    }
                }
                Transform lockT = pin != null ? pin.Find("LockOverlay") : null;
                RectTransform lockRt = lockT != null ? lockT.GetComponent<RectTransform>() : null;
                if (lockRt != null && hexRt != null)
                {
                    Vector2 lockPos = new Vector2(hexRt.anchoredPosition.x - 2f, hexRt.anchoredPosition.y + 15f);
                    if ((lockRt.anchoredPosition - lockPos).sqrMagnitude > 0.5f)
                    {
                        Undo.RecordObject(lockRt, UndoName);
                        lockRt.anchoredPosition = lockPos;
                        changes++;
                    }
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
        Image heroArt = V9Img(heroGrp.transform, "BarHeroArt", "10_game_art_png/hero_run.png", 162f - 190f, 925f - 119f, 380f, 238f, false);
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
        v9.barGunNameTexts = V9TextPairBox(gunGrp.transform, "BarGunName", 872f, 946f, 170f, 38f, "CRIMSON AXE", 26, Color.white, TextAlignmentOptions.MidlineLeft, 18);

        v9.barGunDmgVal = BuildV9StatChip(gunGrp.transform, "Chip_DMG", 848f, 990f, 92f, "DMG", "38", V9Hex("#FF8F00"));
        v9.barGunAmmoVal = BuildV9StatChip(gunGrp.transform, "Chip_AMMO", 944f, 990f, 92f, "AMMO", "24", V9Hex("#F2C200"));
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
        Image heroArt = V9Img(showcase.transform, "SettingsHeroArt", "10_game_art_png/hero_run.png", 350f - 372f, 667f - 233f, 744f, 466f, false);
        heroArt.preserveAspect = true;
        changes++;

        return changes;
    }

    // Builds an idempotent live-animated card FX layer strictly BEHIND charRt (RectMask2D + tinted bg + optional city skyline & floor ring + pulsing aura + drifting streaks + rising embers + gloss sweep)!
    private static OutbreakHeroCardAnimator BuildAnimatedCardFx(Transform parent, string fxName, float x, float y, float w, float h, RectTransform charRt, int initialTheme, bool floatChar, int streakCount, int emberCount, bool includeDossierLayers = false)
    {
        V9DestroyChildIfExists(parent, fxName);
        GameObject fx = new GameObject(fxName, typeof(RectTransform), typeof(RectMask2D), typeof(OutbreakHeroCardAnimator));
        fx.transform.SetParent(parent, false);
        Undo.RegisterCreatedObjectUndo(fx, UndoName);
        V9Place(fx.GetComponent<RectTransform>(), x, y, w, h);
        // Compute target index AFTER destroying any previous fx so repeated ApplyBatch runs stay strictly behind charRt!
        if (charRt != null && charRt.parent == parent)
        {
            fx.transform.SetSiblingIndex(charRt.GetSiblingIndex());
        }

        Image bgTint = V9ColorRect(fx.transform, "BgTint", 0f, 0f, w, h, new Color(0.14f, 0.055f, 0.065f, 1f));
        if (includeDossierLayers)
        {
            Sprite citySp = V9Sprite("13_rakit_parts/dossier_city_sil.png");
            if (citySp != null)
            {
                V9ImgSp(fx.transform, "CitySilhouette", citySp, 0f, h - 350f, w, 240f, false, 0.90f);
            }
        }
        float auraSz = Mathf.Max(w, h) * 1.15f;
        Image auraImg = V9Img(fx.transform, "AuraGlow", "13_rakit_parts/glow_red.png", (w - auraSz) * 0.5f, (h - auraSz) * 0.45f, auraSz, auraSz, false, 0.72f);

        // Diagonal energy streaks drifting cleanly across the card
        var streakRts = new RectTransform[streakCount];
        var streakImgs = new Image[streakCount];
        float sh = Mathf.Sqrt(w * w + h * h) * 1.15f;
        for (int i = 0; i < streakCount; i++)
        {
            float sw = (i % 2 == 0) ? 14f : 7f;
            float sx = ((float)i / Mathf.Max(1, streakCount)) * (w + 160f) - 80f;
            Image st = V9ColorRect(fx.transform, $"Streak_{i}", sx, (h - sh) * 0.5f, sw, sh, new Color(1f, 0.35f, 0.35f, 0.14f));
            st.rectTransform.localEulerAngles = new Vector3(0f, 0f, -24f);
            streakRts[i] = st.rectTransform;
            streakImgs[i] = st;
        }

        // Rising glowing embers / sparks
        var emberRts = new RectTransform[emberCount];
        var emberImgs = new Image[emberCount];
        Sprite dotSp = V9Sprite("13_rakit_parts/circle_tint.png");
        for (int i = 0; i < emberCount; i++)
        {
            float sz = (i % 3 == 0) ? 8f : ((i % 3 == 1) ? 5.5f : 4f);
            float ex = ((i * 67 + 29) % 100) * 0.01f * (w - 32f) + 16f;
            float ey = ((i * 43 + 17) % 100) * 0.01f * (h - 24f) + 12f;
            Image em = dotSp != null
                ? V9ImgSp(fx.transform, $"Ember_{i}", dotSp, ex, ey, sz, sz, false, 0.72f)
                : V9ColorRect(fx.transform, $"Ember_{i}", ex, ey, sz, sz, new Color(1f, 0.6f, 0.25f, 0.72f));
            emberRts[i] = em.rectTransform;
            emberImgs[i] = em;
        }

        Image floorRing = null;
        if (includeDossierLayers)
        {
            Sprite ringSp = V9Sprite("13_rakit_parts/dossier_floor_ring.png");
            if (ringSp != null)
            {
                floorRing = V9ImgSp(fx.transform, "FloorRing", ringSp, (w - 300f) * 0.5f, h - 182f, 300f, 54f, false, 0.72f);
            }
        }

        // Subtle dark top/bottom vignettes + thin inner border glow
        V9ColorRect(fx.transform, "TopFade", 0f, 0f, w, h * 0.14f, new Color(0.02f, 0.02f, 0.03f, 0.38f));
        V9ColorRect(fx.transform, "BotFade", 0f, h * 0.80f, w, h * 0.20f, new Color(0.02f, 0.02f, 0.03f, 0.55f));
        Image rim = V9ColorRect(fx.transform, "RimBottom", 0f, h - 4f, w, 4f, new Color(1f, 0.3f, 0.3f, 0.45f));

        // Holographic diagonal gloss sweep bar
        Image sheen = V9ColorRect(fx.transform, "GlossSheen", -w * 0.35f, (h - sh) * 0.5f, 44f, sh, new Color(1f, 1f, 1f, 0.11f));
        sheen.rectTransform.localEulerAngles = new Vector3(0f, 0f, -24f);
        sheen.gameObject.SetActive(false);

        var anim = fx.GetComponent<OutbreakHeroCardAnimator>();
        anim.Setup(new Vector2(w, h), bgTint, auraImg, rim, charRt, sheen.rectTransform, streakRts, streakImgs, emberRts, emberImgs, initialTheme, floatChar);
        if (floorRing != null) anim.SetupDossierAccents(floorRing, null);
        EditorUtility.SetDirty(anim);
        return anim;
    }

    // Heroes card preview: LIVE animated card background + transparent full-body hero cutout floating cleanly inside!
    private static int ApplyUiKitV9HeroesPreview(Transform root)
    {
        Transform previewPanel = Find(Find(root, "03_HeroesScreen"), "PreviewPanel");
        if (previewPanel == null) return 0;

        int changes = 0;
        Transform artT = previewPanel.Find("PreviewArt");
        RectTransform artRt = artT != null ? artT.GetComponent<RectTransform>() : null;
        if (artRt != null)
        {
            Image img = artT.GetComponent<Image>();
            // DarkPanel interior above NameStrip: x=74..516 (w=442), y=270..824 (h=554) -> center (295, -547)
            Vector2 wantPos = new Vector2(295f, -547f);
            Vector2 wantSize = new Vector2(442f, 554f);
            Sprite alekkCut = AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + HeroCardCutoutPaths[0])
                              ?? AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + HeroCardPaths[0]);
            Undo.RecordObject(artRt, UndoName);
            artRt.anchoredPosition = wantPos;
            artRt.sizeDelta = wantSize;
            artRt.localScale = Vector3.one;
            if (img != null)
            {
                Undo.RecordObject(img, UndoName);
                if (alekkCut != null) img.sprite = alekkCut;
                img.preserveAspect = false;
            }
            changes++;

            // Hide legacy static RedGlow & FloorShadow (replaced by AnimatedCardFx!)
            foreach (string legacy in new[] { "RedGlow", "FloorShadow" })
            {
                Transform lt = previewPanel.Find(legacy);
                if (lt != null && lt.gameObject.activeSelf)
                {
                    Undo.RecordObject(lt.gameObject, UndoName);
                    lt.gameObject.SetActive(false);
                    changes++;
                }
            }

            // Build live animated background strictly BEHIND PreviewArt (idempotent across repeated runs!)
            BuildAnimatedCardFx(previewPanel, "AnimatedCardFx", 74f, 270f, 442f, 554f, artRt, 0, true, 7, 14);
            changes++;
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

    // ---- Heroes: ALL 7 Signature-Weapon Heroes (ALEKK, ERIKA, REX, VEX, LUNA, NOVA, HANK) ----
    public static readonly string[] HeroSpriteFolders =
    {
        "14_sprites/hero",
        "14_sprites/hero_erika",
        "14_sprites/hero_rex",
        "14_sprites/hero_vex",
        "14_sprites/hero_luna",
        "14_sprites/hero_nova",
        "14_sprites/hero_hank"
    };
    public static readonly string[] HeroArtPaths =
    {
        "10_game_art_png/hero_run.png",
        "10_game_art_png/erika_run.png",
        "10_game_art_png/rex_run.png",
        "10_game_art_png/vex_run.png",
        "10_game_art_png/luna_run.png",
        "10_game_art_png/nova_run.png",
        "10_game_art_png/hank_run.png"
    };
    public static readonly string[] HeroCardPaths =
    {
        "10_game_art_png/hero_card_alekk.png",
        "10_game_art_png/hero_card_erika.png",
        "10_game_art_png/hero_card_rex.png",
        "10_game_art_png/hero_card_vex.png",
        "10_game_art_png/hero_card_luna.png",
        "10_game_art_png/hero_card_nova.png",
        "10_game_art_png/hero_card_hank.png"
    };
    public static readonly string[] HeroCardCutoutPaths =
    {
        "10_game_art_png/hero_cutout_alekk.png",
        "10_game_art_png/hero_cutout_erika.png",
        "10_game_art_png/hero_cutout_rex.png",
        "10_game_art_png/hero_cutout_vex.png",
        "10_game_art_png/hero_cutout_luna.png",
        "10_game_art_png/hero_cutout_nova.png",
        "10_game_art_png/hero_cutout_hank.png"
    };
    public static readonly string[] HeroSlotPaths =
    {
        "10_game_art_png/hero_slot_alekk.png",
        "10_game_art_png/hero_slot_cutout_erika.png",
        "10_game_art_png/hero_slot_cutout_rex.png",
        "10_game_art_png/hero_slot_cutout_vex.png",
        "10_game_art_png/hero_slot_cutout_luna.png",
        "10_game_art_png/hero_slot_cutout_nova.png",
        "10_game_art_png/hero_slot_cutout_hank.png"
    };
    public static readonly string[] HeroSlotCutoutPaths =
    {
        "10_game_art_png/hero_slot_cutout_alekk.png",
        "10_game_art_png/hero_slot_cutout_erika.png",
        "10_game_art_png/hero_slot_cutout_rex.png",
        "10_game_art_png/hero_slot_cutout_vex.png",
        "10_game_art_png/hero_slot_cutout_luna.png",
        "10_game_art_png/hero_slot_cutout_nova.png",
        "10_game_art_png/hero_slot_cutout_hank.png"
    };
    private static readonly string[] HeroSlotNames = { "ALEKK", "ERIKA", "REX", "VEX", "LUNA", "NOVA", "HANK" };
    private static readonly string[] HeroSlotWeaponSubs = { "CRIMSON AXE", "CYBER KATANA", "BUTCHER", "HAZMAT", "PHANTOM", "INFERNO", "VULCAN" };

    // 7 Signature Weapons order (matches WeaponCatalog 0..6)
    public static readonly string[] GunFolderSuffixes = { "lucky", "hazmat", "butcher", "viper", "vulcan", "phantom", "inferno" };

    // Exact measured muzzle/release coordinates (pixels from top-left) for all 7 Signature-Weapon Heroes
    private static readonly Dictionary<string, Vector2> HeroMuzzles = new Dictionary<string, Vector2>
    {
        { "14_sprites/hero", new Vector2(215.0f, 138.0f) },               // 0 ALEKK + CRIMSON FIRE AXE
        { "14_sprites/hero_erika", new Vector2(292.0f, 132.0f) },         // 1 ERIKA + CYBER KATANA
        { "14_sprites/hero_rex", new Vector2(273.0f, 159.1f) },           // 2 REX + BUTCHER shotgun
        { "14_sprites/hero_vex", new Vector2(263.0f, 152.0f) },           // 3 VEX + HAZMAT bio-rifle
        { "14_sprites/hero_luna", new Vector2(284.0f, 165.8f) },          // 4 LUNA + PHANTOM sniper
        { "14_sprites/hero_nova", new Vector2(274.0f, 161.6f) },          // 5 NOVA + INFERNO launcher
        { "14_sprites/hero_hank", new Vector2(268.0f, 150.3f) }           // 6 HANK + VULCAN minigun
    };

    private static void EnsureSpriteImported(string relPath)
    {
        var imp = AssetImporter.GetAtPath(KitPath + relPath) as TextureImporter;
        if (imp == null) return;
        if (imp.textureType != TextureImporterType.Sprite
            || imp.spriteImportMode != SpriteImportMode.Single
            || !imp.alphaIsTransparency
            || imp.mipmapEnabled
            || imp.npotScale != TextureImporterNPOTScale.None
            || imp.textureCompression != TextureImporterCompression.Uncompressed)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            imp.alphaIsTransparency = true;
            imp.mipmapEnabled = false;
            imp.npotScale = TextureImporterNPOTScale.None;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.SaveAndReimport();
        }
    }

    private static void EnsureAll7HeroAndHudV3SpritesImported()
    {
        string[] extra =
        {
            "17_senjata/png/gun_lucky.png",
            "17_senjata/png/sil_lucky.png",
            "17_senjata/png/gun_viper.png",
            "17_senjata/png/sil_viper.png",
            "17_senjata/png/gun_phantom.png",
            "17_senjata/png/sil_phantom.png",
            "17_senjata/png/gun_inferno.png",
            "17_senjata/png/sil_inferno.png",
            "22_ultimates_vfx/ult_fire_axe.png",
            "22_ultimates_vfx/ult_cyber_katana.png",
            "22_ultimates_vfx/ult_breach_charge.png",
            "22_ultimates_vfx/ult_bio_canister.png",
            "22_ultimates_vfx/ult_napalm_missile.png",
            "22_ultimates_vfx/vfx_axe_vortex.png",
            "22_ultimates_vfx/vfx_katana_slash.png",
            "22_ultimates_vfx/vfx_cross_slash.png",
            "22_ultimates_vfx/vfx_muzzle_flash.png",
            "22_ultimates_vfx/vfx_kinetic_hit.png",
            "22_ultimates_vfx/vfx_slam_shockwave.png",
            "22_ultimates_vfx/vfx_toxic_skull.png",
            "22_ultimates_vfx/vfx_napalm_boom.png",
            "22_ultimates_vfx/vfx_railgun_beam.png",
            "22_ultimates_vfx/vfx_railgun_ring.png",
            "22_ultimates_vfx/vfx_hex_shield.png",
            "22_ultimates_vfx/vfx_overdrive_aura.png",
            "22_ultimates_vfx/ui_cutin_banner.png",
            "22_ultimates_vfx/ui_ult_btn_frame.png",
            "22_ultimates_vfx/ui_ult_btn_inner.png",
            "22_ultimates_vfx/ui_ult_ready_ring.png",
            "13_rakit_parts/v5_smooth_bar_fill.png",
            "22_ultimates_vfx/ult_pose_alekk.png",
            "22_ultimates_vfx/ult_pose_erika.png",
            "22_ultimates_vfx/ult_pose_rex.png",
            "22_ultimates_vfx/ult_pose_vex.png",
            "22_ultimates_vfx/ult_pose_luna.png",
            "22_ultimates_vfx/ult_pose_nova.png",
            "22_ultimates_vfx/ult_pose_hank.png",
            "13_rakit_parts/v3_hud_chip_wave.png",
            "13_rakit_parts/v3_hud_chip_enemy.png",
            "13_rakit_parts/v3_hud_chip_time.png",
            "13_rakit_parts/v3_hud_lv_badge.png",
            "06_icons_ui/png/icon_lobby_heroes_helmet.png",
            "06_icons_ui/png/icon_lobby_heroes_head.png",
            "06_icons_ui/png/icon_lobby_shop_pack.png",
            "13_rakit_parts/v3_lobby_tile_red.png",
            "13_rakit_parts/v3_lobby_tile_red_hover.png",
            "13_rakit_parts/v3_lobby_tile_green.png",
            "13_rakit_parts/v3_lobby_tile_green_hover.png",
            "13_rakit_parts/v3_lobby_tile_gold.png",
            "13_rakit_parts/v3_lobby_tile_gold_hover.png",
            "13_rakit_parts/v3_lobby_tile_blue.png",
            "13_rakit_parts/v3_lobby_tile_blue_hover.png",
            "13_rakit_parts/v3_lobby_bar_profile.png",
            "13_rakit_parts/v3_lobby_bar_profile_hover.png",
            "13_rakit_parts/v3_lobby_bar_pass.png",
            "13_rakit_parts/v3_lobby_bar_pass_hover.png",
            "13_rakit_parts/pin_sonar_glow.png",
            "13_rakit_parts/pin_sonar_ring.png",
            "13_rakit_parts/event_sniper_reticle.png",
            "14_sprites/zombie_walker/r0_c0.png",
            "14_sprites/zombie_runner/r0_c0.png",
            "14_sprites/zombie_toxic/r0_c0.png",
            "02_background/bg_map_hires.jpg"
        };
        foreach (string p in extra) EnsureSpriteImported(p);
        for (int i = 0; i < HeroArtPaths.Length; i++)
        {
            EnsureSpriteImported(HeroArtPaths[i]);
            EnsureSpriteImported(HeroCardPaths[i]);
            EnsureSpriteImported(HeroCardCutoutPaths[i]);
            EnsureSpriteImported(HeroSlotCutoutPaths[i]);
        }
        EnsureSpriteImported("10_game_art_png/hero_slot_alekk.png");
        for (int h = 0; h < HeroSpriteFolders.Length; h++)
        {
            for (int r = 0; r < 6; r++)
                for (int c = 0; c < 6; c++)
                    EnsureSpriteImported($"{HeroSpriteFolders[h]}/r{r}_c{c}.png");
        }
    }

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

    private static bool SameSet(SerializedProperty el, CharacterSpriteSet set)
    {
        if (el == null || set == null) return false;
        var idle = el.FindPropertyRelative("idle");
        var muzzle = el.FindPropertyRelative("muzzle");
        int want = set.idle != null ? set.idle.Length : 0;
        if (idle == null || idle.arraySize != want) return false;
        if (want > 0 && idle.GetArrayElementAtIndex(0).objectReferenceValue != set.idle[0]) return false;
        if (muzzle == null || muzzle.vector2Value != set.muzzle) return false;
        return true;
    }

    // True if the serialized set array already holds these sets (first idle frame, frame count and muzzle per set)
    private static bool SameSets(SerializedProperty prop, CharacterSpriteSet[] sets)
    {
        if (prop == null || prop.arraySize != sets.Length) return false;
        for (int i = 0; i < sets.Length; i++)
            if (!SameSet(prop.GetArrayElementAtIndex(i), sets[i])) return false;
        return true;
    }

    // Wires all 6 zombie sprite sets (Walker, Runner, Heavy, Riot, Toxic, Mutant Boss) onto OutbreakGameplayController.
    public static int ApplyZombieRoster(Transform root)
    {
        var ctrl = root.GetComponentInChildren<OutbreakGameplayController>(true);
        if (ctrl == null) return 0;

        CharacterSpriteSet walker = LoadHeroSpriteSet("14_sprites/zombie_walker");
        CharacterSpriteSet runner = LoadHeroSpriteSet("14_sprites/zombie_runner");
        CharacterSpriteSet heavy  = LoadHeroSpriteSet("14_sprites/zombie_heavy");
        CharacterSpriteSet riot   = LoadHeroSpriteSet("14_sprites/zombie_riot");
        CharacterSpriteSet toxic  = LoadHeroSpriteSet("14_sprites/zombie_toxic");
        CharacterSpriteSet boss   = LoadHeroSpriteSet("14_sprites/zombie_boss");

        var so = new SerializedObject(ctrl);
        bool same = SameSet(so.FindProperty("walkerSprites"), walker)
                 && SameSet(so.FindProperty("runnerSprites"), runner)
                 && SameSet(so.FindProperty("heavySprites"), heavy)
                 && SameSet(so.FindProperty("riotSprites"), riot)
                 && SameSet(so.FindProperty("toxicSprites"), toxic)
                 && SameSet(so.FindProperty("bossSprites"), boss);
        if (same) return 0;

        Undo.RecordObject(ctrl, UndoName);
        ctrl.SetupZombieRoster(walker, runner, heavy, riot, toxic, boss);
        EditorUtility.SetDirty(ctrl);
        Debug.Log($"[OutbreakUI] 6-Zombie roster wired: Walker({walker.walk.Length}), Runner({runner.walk.Length}), Heavy({heavy.walk.Length}), Riot({riot.walk.Length}), Toxic({toxic.walk.Length}), Boss({boss.walk.Length}).");
        return 1;
    }

    // Wires the hero roster (frames + art) and turns the ERIKA / HANK slots into real, selectable heroes.
    // Public so the scene builder runs the same step after a rebuild.
    public static int ApplyHeroRoster(Transform root, OutbreakUIManager uiManager)
    {
        EnsureAll7HeroAndHudV3SpritesImported();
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
            if (!SameSet(so.FindProperty("heroSprites"), roster[0]))
            {
                Undo.RecordObject(ctrl, UndoName);
                ctrl.SetupHeroDefault(roster[0]);
                EditorUtility.SetDirty(ctrl);
                changes++;
            }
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

        // 2) Heroes screen slots: LIVE animated background + transparent close-up hero cutout on ALL 3 slots!
        var cardArts = new Sprite[HeroCardPaths.Length];
        var cutoutArts = new Sprite[HeroCardCutoutPaths.Length];
        var slotArts = new Sprite[HeroSlotPaths.Length];
        var slotCutoutArts = new Sprite[HeroSlotCutoutPaths.Length];
        for (int i = 0; i < cardArts.Length; i++) cardArts[i] = AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + HeroCardPaths[i]);
        for (int i = 0; i < cutoutArts.Length; i++) cutoutArts[i] = AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + HeroCardCutoutPaths[i]);
        for (int i = 0; i < slotArts.Length; i++) slotArts[i] = AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + HeroSlotPaths[i]);
        for (int i = 0; i < slotCutoutArts.Length; i++) slotCutoutArts[i] = AssetDatabase.LoadAssetAtPath<Sprite>(KitPath + HeroSlotCutoutPaths[i]);

        Transform heroesScreen = Find(root, "03_HeroesScreen");
        Transform alekkSlot = FindPrefix(heroesScreen, "Slot_ALEKK_");
        Transform alekkArt = Find(Find(alekkSlot, "UnlockedVisuals"), "SlotArt");
        var slotAnims = new OutbreakHeroCardAnimator[HeroSlotNames.Length];
        for (int i = 0; i < HeroSlotNames.Length && alekkArt != null; i++)
        {
            Transform slot = FindPrefix(heroesScreen, $"Slot_{HeroSlotNames[i]}_");
            Transform unlocked = Find(slot, "UnlockedVisuals");
            if (unlocked == null) continue;
            Transform art = Find(unlocked, "SlotArt");
            if (art == null && i > 0)
            {
                GameObject copy = Object.Instantiate(alekkArt.gameObject, unlocked);
                copy.name = "SlotArt";
                Undo.RegisterCreatedObjectUndo(copy, UndoName);
                art = copy.transform;
                changes++;
            }
            // Hide legacy static SlotGlow (replaced by AnimatedSlotFx!)
            Transform sg = unlocked.Find("SlotGlow");
            if (sg != null && sg.gameObject.activeSelf)
            {
                Undo.RecordObject(sg.gameObject, UndoName);
                sg.gameObject.SetActive(false);
                changes++;
            }
            Sprite targetSlotSp = slotCutoutArts[i] ?? slotArts[i] ?? arts[i];
            if (art != null && targetSlotSp != null)
            {
                RectTransform artRt = art.GetComponent<RectTransform>();
                Image img = art.GetComponent<Image>();
                float slotY = 266f + i * 226f;
                // Left art window inside SlotFrame (x=1426..1796, w=370; y=slotY+6..slotY+200, h=194)
                Vector2 wantPos = new Vector2(1426f + 185f, -(slotY + 6f + 97f));
                Vector2 wantSize = new Vector2(370f, 194f);
                Undo.RecordObject(img, UndoName);
                Undo.RecordObject(artRt, UndoName);
                img.sprite = targetSlotSp;
                img.preserveAspect = false;
                artRt.anchorMin = new Vector2(0f, 1f);
                artRt.anchorMax = new Vector2(0f, 1f);
                artRt.pivot = new Vector2(0.5f, 0.5f);
                artRt.localScale = Vector3.one;
                artRt.anchoredPosition = wantPos;
                artRt.sizeDelta = wantSize;
                changes++;

                // Build live animated background inside each Roster Slot strictly BEHIND SlotArt!
                slotAnims[i] = BuildAnimatedCardFx(unlocked, "AnimatedSlotFx", 1426f, slotY + 6f, 370f, 194f, artRt, i, false, 5, 9);
                changes++;
            }
        }

        // Wire static card + transparent cutout + slot sprites AND live card animators onto OutbreakUIManager
        {
            Undo.RecordObject(uiManager, UndoName);
            uiManager.AssignHeroCardSprites(cardArts, cutoutArts, slotArts);
            Transform prevPanel = Find(heroesScreen, "PreviewPanel");
            OutbreakHeroCardAnimator prevAnim = prevPanel != null ? prevPanel.Find("AnimatedCardFx")?.GetComponent<OutbreakHeroCardAnimator>() : null;
            uiManager.AssignHeroCardAnimators(prevAnim, slotAnims);
            EditorUtility.SetDirty(uiManager);
            changes++;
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
            if (img.name == "RunnerHero") continue; // animated by OutbreakLoadingScreen / OutbreakMissionLoadingScreen!
            if (v13Popups != null && img.transform.IsChildOf(v13Popups) && img.name != "ProfileHeroArt") continue;
            // All 7 Hero sprites natively face RIGHT — clear any legacy scale.x = -1 flip in Menu/Loading/HowToPlay!
            if (img.rectTransform.localScale.x < 0f)
            {
                Undo.RecordObject(img.rectTransform, UndoName);
                img.rectTransform.localScale = Vector3.one;
                changes++;
            }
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

    private static TextMeshProUGUI V9TextBox(Transform parent, string name, float x, float y, float w, float h, string content, int fontSize, Color color, TextAlignmentOptions align, bool bold = true, bool italic = false, bool wrap = false)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        V9Place(obj.GetComponent<RectTransform>(), x, y, w, h);
        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (_v9Font != null) tmp.font = _v9Font;
        tmp.text = content;
        tmp.fontSize = fontSize;
        tmp.fontStyle = (bold ? FontStyles.Bold : FontStyles.Normal) | (italic ? FontStyles.Italic : FontStyles.Normal);
        tmp.color = color;
        tmp.alignment = align;
        tmp.textWrappingMode = wrap ? TextWrappingModes.Normal : TextWrappingModes.NoWrap;
        tmp.overflowMode = wrap ? TextOverflowModes.Truncate : TextOverflowModes.Overflow;
        tmp.raycastTarget = false;
        return tmp;
    }

    // Upgrades BOTH 03_HeroesScreen & 04_GunsScreen to the approved Revised Model 2 Comic Poster Dossier Card + Dark Tactical Stats + Trait & Clickable Recommended Gun/Hero Strip!
    private static int ApplyHeroesAndGunsRedesignV2(Transform root, OutbreakUIManager uiManager)
    {
        // Ensure pixel-aligned Comic-Action v2 slot & card border sprites are imported cleanly at 1:1 uncompressed quality
        string[] v2SlotSprites =
        {
            "13_rakit_parts/slot_strip_red.png",
            "13_rakit_parts/slot_strip_dark.png",
            "13_rakit_parts/slot_focus_border.png",
            "13_rakit_parts/v2_comic_gun_slot_frame.png",
            "13_rakit_parts/v2_comic_gun_slot_full_mask.png",
            "13_rakit_parts/v2_comic_gun_slot_rim.png",
            "13_rakit_parts/v2_comic_gun_slot_focus.png",
            "13_rakit_parts/v2_comic_hero_slot_frame.png",
            "13_rakit_parts/v2_comic_hero_slot_full_mask.png",
            "13_rakit_parts/v2_comic_hero_slot_rim.png",
            "13_rakit_parts/v2_comic_shop_sel_border.png",
            "13_rakit_parts/v2_comic_deploy_dock.png",
            "13_rakit_parts/v2_deploy_seg_red.png",
            "13_rakit_parts/v2_deploy_seg_head.png"
        };
        foreach (string rel in v2SlotSprites)
        {
            var imp = AssetImporter.GetAtPath(KitPath + rel) as TextureImporter;
            if (imp == null) continue;
            if (imp.textureType != TextureImporterType.Sprite
                || imp.spriteImportMode != SpriteImportMode.Single
                || !imp.alphaIsTransparency
                || imp.mipmapEnabled
                || imp.npotScale != TextureImporterNPOTScale.None
                || imp.textureCompression != TextureImporterCompression.Uncompressed)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.alphaIsTransparency = true;
                imp.mipmapEnabled = false;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.SaveAndReimport();
            }
        }

        int changes = 0;
        OutbreakHeroCardAnimator heroPrevAnim = null;
        OutbreakHeroCardAnimator gunPrevAnim = null;

        changes += UpgradeItemScreenToDossierV2(root, Find(root, "03_HeroesScreen"), uiManager, true, out heroPrevAnim);
        changes += UpgradeItemScreenToDossierV2(root, Find(root, "04_GunsScreen"), uiManager, false, out gunPrevAnim);

        // Re-wire hero & gun preview animators + rebuilt hero slot animators + crisp slot strip sprites onto OutbreakUIManager
        Transform heroesScr = Find(root, "03_HeroesScreen");
        var slotAnims = new OutbreakHeroCardAnimator[HeroSlotNames.Length];
        for (int i = 0; i < HeroSlotNames.Length; i++)
        {
            Transform sl = FindPrefix(heroesScr, $"Slot_{HeroSlotNames[i]}_");
            Transform unl = Find(sl, "UnlockedVisuals");
            if (unl != null) slotAnims[i] = unl.Find("AnimatedSlotFx")?.GetComponent<OutbreakHeroCardAnimator>();
        }
        Undo.RecordObject(uiManager, UndoName);
        uiManager.AssignHeroCardAnimators(heroPrevAnim, slotAnims, gunPrevAnim);
        var uSo = new SerializedObject(uiManager);
        Sprite spRed = V9Sprite("13_rakit_parts/slot_strip_red.png");
        Sprite spDark = V9Sprite("13_rakit_parts/slot_strip_dark.png");
        if (spRed != null && uSo.FindProperty("slotStripRedSprite") != null) uSo.FindProperty("slotStripRedSprite").objectReferenceValue = spRed;
        if (spDark != null && uSo.FindProperty("slotStripDarkSprite") != null) uSo.FindProperty("slotStripDarkSprite").objectReferenceValue = spDark;
        uSo.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(uiManager);

        uiManager.RefreshHeroesUI();
        uiManager.RefreshGunsUI();
        return changes;
    }

    private static int UpgradeItemScreenToDossierV2(Transform root, Transform screen, OutbreakUIManager uiManager, bool isHero, out OutbreakHeroCardAnimator previewAnim)
    {
        previewAnim = null;
        if (screen == null) return 0;
        int changes = 0;
        var accents = new List<Image>();

        // 0) UNIFIED HEROES SCREEN: Hide obsolete GUNS tab inside 03_HeroesScreen/Tabs_Modular!
        if (isHero)
        {
            Transform tabs = screen.Find("Tabs_Modular");
            if (tabs != null)
            {
                foreach (Transform ch in tabs)
                {
                    if (ch.name.IndexOf("GUN", System.StringComparison.OrdinalIgnoreCase) >= 0 && ch.gameObject.activeSelf)
                    {
                        Undo.RecordObject(ch.gameObject, UndoName);
                        ch.gameObject.SetActive(false);
                        changes++;
                    }
                }
            }
        }

        // =========================================================================
        // 1) LEFT CARD — REVISED MODEL 2 COMIC POSTER DOSSIER (NO HAZARD, CITY SILHOUETTE + BACKLIT GLOW!)
        // =========================================================================
        Transform previewPanel = Find(screen, "PreviewPanel");
        if (previewPanel != null)
        {
            Transform artT = previewPanel.Find("PreviewArt");
            RectTransform artRt = artT != null ? artT.GetComponent<RectTransform>() : null;

            // Hide old DarkPanel, TagBadge, RedGlow, FloorShadow
            foreach (string hideName in new[] { "DarkPanel", "TagBadge", "RedGlow", "FloorShadow" })
            {
                Transform ht = previewPanel.Find(hideName);
                if (ht != null && ht.gameObject.activeSelf)
                {
                    Undo.RecordObject(ht.gameObject, UndoName);
                    ht.gameObject.SetActive(false);
                    changes++;
                }
            }

            // Crisp comic cover double border (thick ink shadow + black outer + crisp off-white inner rim) strictly at bottom!
            V9DestroyChildIfExists(previewPanel, "DossierFrameBack");
            GameObject frameBack = V9Group("DossierFrameBack", previewPanel);
            Undo.RegisterCreatedObjectUndo(frameBack, UndoName);
            frameBack.transform.SetSiblingIndex(0);
            V9ColorRect(frameBack.transform, "DropShadow", 76f, 272f, 462f, 670f, new Color(0.02f, 0.02f, 0.03f, 0.85f));
            V9ColorRect(frameBack.transform, "OuterInk",   64f, 260f, 462f, 670f, new Color(0.04f, 0.04f, 0.05f, 1f));
            V9ColorRect(frameBack.transform, "WhiteRim",   69f, 265f, 452f, 660f, new Color(0.96f, 0.95f, 0.92f, 1f));

            // Rebuild live AnimatedCardFx with CitySilhouette + FloorRing strictly behind PreviewArt!
            if (artRt != null)
            {
                Undo.RecordObject(artRt, UndoName);
                if (isHero)
                {
                    artRt.anchoredPosition = new Vector2(295f, -569f);
                    artRt.sizeDelta = new Vector2(436f, 514f);
                    artRt.localScale = Vector3.one;
                }
                else
                {
                    artRt.anchoredPosition = new Vector2(295f, -562f);
                    artRt.sizeDelta = new Vector2(385f, 250f);
                    artRt.localScale = Vector3.one;
                    Image gImg = artT.GetComponent<Image>();
                    if (gImg != null) { Undo.RecordObject(gImg, UndoName); gImg.preserveAspect = true; }
                }
                previewAnim = BuildAnimatedCardFx(previewPanel, "AnimatedCardFx", 73f, 269f, 444f, 652f, artRt, 0, true, 6, 14, true);
                changes++;
            }

            // Comic Dossier Top Issue Banner ("#01 | SURVIVOR // SPEC-OPS | LV.1/5")
            V9DestroyChildIfExists(previewPanel, "DossierTopBar");
            GameObject topBar = V9Group("DossierTopBar", previewPanel);
            Undo.RegisterCreatedObjectUndo(topBar, UndoName);
            V9ColorRect(topBar.transform, "TopBg", 73f, 269f, 444f, 46f, new Color(0.06f, 0.065f, 0.085f, 0.96f));
            Image numBox = V9ColorRect(topBar.transform, "NumBox", 73f, 269f, 74f, 46f, new Color(0.85f, 0.16f, 0.20f, 1f));
            accents.Add(numBox);
            Image topLine = V9ColorRect(topBar.transform, "TopLine", 73f, 314f, 444f, 2.5f, new Color(0.95f, 0.26f, 0.24f, 0.90f));
            accents.Add(topLine);
            TextMeshProUGUI numTxt = V9TextBox(topBar.transform, "DossierNum", 73f, 269f, 74f, 46f, "#01", 25, Color.white, TextAlignmentOptions.Center, true, false);
            TextMeshProUGUI roleTxt = V9TextBox(topBar.transform, "DossierRole", 156f, 269f, isHero ? 268f : 352f, 46f, isHero ? "SURVIVOR  //  SPEC-OPS" : "SIGNATURE  //  ALEKK", 15, new Color(0.95f, 0.96f, 0.98f, 1f), TextAlignmentOptions.MidlineLeft, true, false);

            TextMeshProUGUI heroLvBadgeTxt = null;
            if (isHero)
            {
                Image lvBg = V9ColorRect(topBar.transform, "HeroLvBg", 428f, 275f, 82f, 34f, new Color(0.96f, 0.74f, 0.12f, 1f));
                heroLvBadgeTxt = V9TextBox(lvBg.transform, "HeroLvTxt", 0f, 0f, 82f, 34f, "LV.1 / 5", 15, new Color(0.06f, 0.06f, 0.08f, 1f), TextAlignmentOptions.Center, true, false);
            }

            // Slanted Dark Comic Nameplate at bottom (replaces flat red NameStrip!)
            Transform nameStrip = previewPanel.Find("NameStrip");
            Sprite slashSp = V9Sprite("13_rakit_parts/dossier_comic_slash.png");
            if (nameStrip != null && slashSp != null)
            {
                Image nsImg = nameStrip.GetComponent<Image>();
                RectTransform nsRt = nameStrip.GetComponent<RectTransform>();
                Undo.RecordObject(nsImg, UndoName);
                Undo.RecordObject(nsRt, UndoName);
                nsImg.sprite = slashSp;
                nsImg.type = Image.Type.Simple;
                nsImg.color = Color.white;
                V9Place(nsRt, 72f, 804f, 446f, 118f);
                changes++;
            }

            // Angled hero-themed glowing comic slash line + right callsign subtitle!
            V9DestroyChildIfExists(previewPanel, "DossierNameExtras");
            GameObject nameEx = V9Group("DossierNameExtras", previewPanel);
            Undo.RegisterCreatedObjectUndo(nameEx, UndoName);
            if (nameStrip != null) nameEx.transform.SetSiblingIndex(nameStrip.GetSiblingIndex() + 1);
            Image slashLine = V9ColorRect(nameEx.transform, "SlashAccentLine", 72f, 811f, 446f, 4.5f, new Color(0.95f, 0.26f, 0.24f, 1f));
            slashLine.rectTransform.localEulerAngles = new Vector3(0f, 0f, 2.3f);
            accents.Add(slashLine);
            TextMeshProUGUI cardSubTxt = V9TextBox(nameEx.transform, "DossierSubtitle", 336f, 834f, 166f, 68f, isHero ? "CRIMSON\nPOINTMAN" : "STARTER\nSIDEARM", 16, new Color(1f, 0.78f, 0.34f, 1f), TextAlignmentOptions.MidlineRight, true, false, true);

            // Restyle existing ItemName + ItemName_Shadow to bold italic comic impact aligned left!
            foreach (string nName in new[] { "ItemName_Shadow", "ItemName" })
            {
                Transform nt = previewPanel.Find(nName);
                if (nt == null) continue;
                bool isSh = nName.EndsWith("_Shadow");
                TextMeshProUGUI tmp = nt.GetComponent<TextMeshProUGUI>();
                RectTransform rt = nt.GetComponent<RectTransform>();
                Undo.RecordObject(tmp, UndoName);
                Undo.RecordObject(rt, UndoName);
                V9Place(rt, 94f + (isSh ? 4f : 0f), 832f + (isSh ? 3f : 0f), 255f, 70f);
                tmp.fontSize = 52;
                tmp.fontStyle = FontStyles.Bold | FontStyles.Italic;
                tmp.alignment = TextAlignmentOptions.MidlineLeft;
                tmp.color = isSh ? new Color(0.04f, 0.04f, 0.06f, 0.95f) : Color.white;
                changes++;
            }

            // Ensure LockedTag sits cleanly BELOW DossierTopBar (y=326) so the top banner text is 100% readable!
            Transform lockTag = previewPanel.Find("LockedTag");
            if (lockTag != null)
            {
                lockTag.SetAsLastSibling();
                float lxL = 338f, lyL = 326f;
                Transform lBg = lockTag.Find("LockedTagBg");
                Transform lIc = lockTag.Find("LockedTagIcon");
                Transform lTx = lockTag.Find("LockedTagText");
                if (lBg != null) { Undo.RecordObject(lBg, UndoName); V9Place(lBg.GetComponent<RectTransform>(), lxL, lyL, 164f, 46f); }
                if (lIc != null) { Undo.RecordObject(lIc, UndoName); V9Place(lIc.GetComponent<RectTransform>(), lxL + 21f, lyL + 9f, 24f, 29f); }
                if (lTx != null) { Undo.RecordObject(lTx, UndoName); V9Place(lTx.GetComponent<RectTransform>(), lxL + 54f, lyL + 4f, 100f, 38f); }
            }

            // =========================================================================
            // 2) CENTER DARK TACTICAL STATS CHASSIS + HERO TRAIT + CLICKABLE RECOMMENDED GUN!
            // =========================================================================
            Transform statsPanel = Find(screen, "StatsPanel");
            TextMeshProUGUI statsSubTxt = null, roleDescTxt = null, perkTitleTxt = null, perkDescTxt = null, recNameTxt = null, recNoteTxt = null;
            Image recIconImg = null;

            if (statsPanel != null)
            {
                // Hide old cream BonePanel & ALL legacy StatsHead* children (Bg, Title, Shadow) so ZERO old "STATS" bleeds through!
                for (int ci = 0; ci < statsPanel.childCount; ci++)
                {
                    Transform ch = statsPanel.GetChild(ci);
                    if ((ch.name == "BonePanel" || ch.name.StartsWith("StatsHead")) && ch.gameObject.activeSelf)
                    {
                        Undo.RecordObject(ch.gameObject, UndoName);
                        ch.gameObject.SetActive(false);
                        changes++;
                    }
                }

                // Build Dark Tactical Chassis at index 0 behind all existing stat bars!
                V9DestroyChildIfExists(statsPanel, "DarkStatsChassis");
                GameObject chassis = V9Group("DarkStatsChassis", statsPanel);
                Undo.RegisterCreatedObjectUndo(chassis, UndoName);
                chassis.transform.SetSiblingIndex(0);

                float px = 578f, py = 266f, pw = 776f, ph = 520f;
                V9ColorRect(chassis.transform, "ChassisShadow", px + 7f, py + 9f, pw, ph, new Color(0f, 0f, 0f, 0.55f));
                V9ColorRect(chassis.transform, "ChassisBorder", px - 2f, py - 2f, pw + 4f, ph + 4f, new Color(0.28f, 0.31f, 0.39f, 0.90f));
                V9ColorRect(chassis.transform, "ChassisBody",   px,      py,      pw,      ph,      new Color(0.075f, 0.086f, 0.118f, 0.97f));

                // Accent Header Ribbon ("COMBAT STATS // SPEC-OPS" + hazard slashes)
                Image hdrBar = V9ColorRect(chassis.transform, "HeaderRibbon", px, py, pw, 54f, new Color(0.85f, 0.16f, 0.20f, 1f));
                accents.Add(hdrBar);
                V9ColorRect(chassis.transform, "HeaderFadeRight", px + pw * 0.45f, py, pw * 0.55f, 54f, new Color(0.06f, 0.07f, 0.10f, 0.52f));
                for (int s = 0; s < 4; s++)
                {
                    Image sl = V9ColorRect(chassis.transform, $"Slash_{s}", px + pw - 96f + s * 20f, py + 10f, 9f, 34f, new Color(0.05f, 0.06f, 0.08f, 0.65f));
                    sl.rectTransform.localEulerAngles = new Vector3(0f, 0f, -18f);
                }
                V9TextBox(chassis.transform, "HeaderTitle", px + 24f, py + 4f, 260f, 46f, isHero ? "COMBAT STATS" : "WEAPON STATS", 27, Color.white, TextAlignmentOptions.MidlineLeft, true, false);
                statsSubTxt = V9TextBox(chassis.transform, "HeaderSub", px + 278f, py + 6f, 320f, 42f, isHero ? "// SPEC-OPS" : "// REVOLVER", 17, new Color(1f, 0.90f, 0.58f, 0.95f), TextAlignmentOptions.MidlineLeft, true, false);

                // Role Tagline Strip
                V9ColorRect(chassis.transform, "TaglineStrip", px, py + 54f, pw, 42f, new Color(0.045f, 0.052f, 0.072f, 0.90f));
                roleDescTxt = V9TextBox(chassis.transform, "RoleDesc", px + 24f, py + 56f, pw - 48f, 38f, isHero ? "Versatile tactical field operator — reliable firepower & nimble footing." : "Reliable steel revolver wrapped in crimson cloth.", 17, new Color(0.82f, 0.85f, 0.91f, 0.95f), TextAlignmentOptions.MidlineLeft, false, false);

                // Reposition & brighten the 3 existing Stat Rows cleanly into y = 374..604 (step = 76px)!
                string[] rowKeys = isHero ? new[] { "HP", "ATK", "SPD" } : new[] { "DMG", "AMMO", "F.RATE" };
                for (int r = 0; r < rowKeys.Length; r++)
                {
                    string rk = rowKeys[r];
                    float ry = py + 110f + r * 76f;

                    Transform icT = statsPanel.Find($"StatIcon_{rk}");
                    if (icT != null) { Undo.RecordObject(icT, UndoName); V9Place(icT.GetComponent<RectTransform>(), px + 26f, ry + 4f, 56f, 56f); }

                    Transform lblT = statsPanel.Find($"StatLbl_{rk}");
                    if (lblT != null)
                    {
                        var tmp = lblT.GetComponent<TextMeshProUGUI>();
                        Undo.RecordObject(tmp, UndoName);
                        Undo.RecordObject(tmp.rectTransform, UndoName);
                        V9Place(tmp.rectTransform, px + 98f, ry + 6f, 160f, 52f);
                        tmp.color = new Color(0.95f, 0.96f, 0.98f, 1f);
                        tmp.fontSize = 30;
                        tmp.alignment = TextAlignmentOptions.MidlineLeft;
                    }

                    foreach (string barPrefix in new[] { "StatBarEmpty_", "StatBar_" })
                    {
                        Transform bt = statsPanel.Find(barPrefix + rk);
                        if (bt != null)
                        {
                            Undo.RecordObject(bt, UndoName);
                            V9Place(bt.GetComponent<RectTransform>(), px + 258f, ry + 10f, 366f, 44f);
                        }
                    }

                    Transform valT = statsPanel.Find($"StatVal_{rk}");
                    if (valT != null)
                    {
                        var tmp = valT.GetComponent<TextMeshProUGUI>();
                        Undo.RecordObject(tmp, UndoName);
                        Undo.RecordObject(tmp.rectTransform, UndoName);
                        V9Place(tmp.rectTransform, px + 634f, ry + 6f, 118f, 52f);
                        tmp.color = Color.white;
                        tmp.fontSize = 36;
                        tmp.alignment = TextAlignmentOptions.MidlineRight;
                    }

                    if (r < 2)
                    {
                        Transform divT = statsPanel.Find($"Divider_{r}");
                        if (divT != null)
                        {
                            Image dImg = divT.GetComponent<Image>();
                            Undo.RecordObject(dImg, UndoName);
                            Undo.RecordObject(dImg.rectTransform, UndoName);
                            V9Place(dImg.rectTransform, px + 26f, ry + 69f, pw - 52f, 2f);
                            dImg.color = new Color(1f, 1f, 1f, 0.16f);
                        }
                    }
                }

                // =========================================================================
                // 2 SUB-CARDS INSIDE DARK STATS CHASSIS (y = 630..762):
                //   Left  : HERO TRAIT / WEAPON PERK
                //   Right : ★ RECOMMENDED GUN / ★ BEST FOR HERO (CLICKABLE!)
                // =========================================================================
                V9DestroyChildIfExists(statsPanel, "TacticalSubCards");
                GameObject subGrp = V9Group("TacticalSubCards", statsPanel);
                Undo.RegisterCreatedObjectUndo(subGrp, UndoName);

                float sy = py + 354f, sh = 148f, sw = (pw - 68f) * 0.5f;
                float lx = px + 24f, rx2 = lx + sw + 20f;

                // Left Card: HERO TRAIT / WEAPON PERK
                V9ColorRect(subGrp.transform, "TraitBorder", lx - 1.5f, sy - 1.5f, sw + 3f, sh + 3f, new Color(0.32f, 0.36f, 0.46f, 0.85f));
                V9ColorRect(subGrp.transform, "TraitBg",     lx,        sy,        sw,      sh,      new Color(0.105f, 0.122f, 0.165f, 1f));
                Image traitStripe = V9ColorRect(subGrp.transform, "TraitStripe", lx, sy + 12f, 5f, sh - 24f, new Color(0.85f, 0.16f, 0.20f, 1f));
                accents.Add(traitStripe);
                V9TextBox(subGrp.transform, "TraitLabel", lx + 18f, sy + 12f, sw - 28f, 24f, isHero ? "HERO TRAIT" : "WEAPON PERK", 14, new Color(1f, 0.72f, 0.34f, 1f), TextAlignmentOptions.MidlineLeft, true, false);
                perkTitleTxt = V9TextBox(subGrp.transform, "TraitTitle", lx + 18f, sy + 38f, sw - 28f, 34f, isHero ? "SURVIVOR INSTINCT" : "QUICK DRAW", 22, Color.white, TextAlignmentOptions.MidlineLeft, true, false);
                perkDescTxt  = V9TextBox(subGrp.transform, "TraitDesc",  lx + 18f, sy + 76f, sw - 30f, 60f, isHero ? "Balanced 100 HP & agile 235 field speed." : "25 DMG · 30-round mag · zero-cost starter.", 16, new Color(0.78f, 0.82f, 0.90f, 0.95f), TextAlignmentOptions.TopLeft, false, false, true);

                // Right Card: SIGNATURE WEAPON SHOWCASE (merged right inside unified HEROES screen!)
                V9ColorRect(subGrp.transform, "RecBorder", rx2 - 2f, sy - 2f, sw + 4f, sh + 4f, new Color(0.92f, 0.74f, 0.22f, 0.92f));
                GameObject recBtnObj = new GameObject("RecommendedCardBtn", typeof(RectTransform), typeof(Image), typeof(Button));
                recBtnObj.transform.SetParent(subGrp.transform, false);
                V9Place(recBtnObj.GetComponent<RectTransform>(), rx2, sy, sw, sh);
                Image recBg = recBtnObj.GetComponent<Image>();
                recBg.color = new Color(0.11f, 0.128f, 0.175f, 1f);
                recBg.raycastTarget = true;
                Button recBtn = recBtnObj.GetComponent<Button>();
                recBtn.targetGraphic = recBg;
                var cb = recBtn.colors;
                cb.highlightedColor = new Color(1.18f, 1.18f, 1.24f, 1f);
                cb.pressedColor = new Color(0.88f, 0.88f, 0.92f, 1f);
                recBtn.colors = cb;
                UnityAction recAction = isHero ? (UnityAction)uiManager.OpenRecommendedGunForPreviewHero : (UnityAction)uiManager.OpenRecommendedHeroForPreviewGun;
                UnityEventTools.AddPersistentListener(recBtn.onClick, recAction);

                V9ColorRect(recBtnObj.transform, "RecStripe", 0f, 12f, 5f, sh - 24f, new Color(1f, 0.80f, 0.24f, 1f));
                V9TextBox(recBtnObj.transform, "RecLabel", 18f, 12f, sw - 134f, 24f, isHero ? "SIGNATURE WEAPON" : "SIGNATURE HERO", 14, new Color(1f, 0.84f, 0.30f, 1f), TextAlignmentOptions.MidlineLeft, true, false);
                recNameTxt = V9TextBox(recBtnObj.transform, "RecName", 18f, 38f, sw - 134f, 34f, isHero ? "LUCKY REVOLVER" : "SIGNATURE: ALEKK", 21, Color.white, TextAlignmentOptions.MidlineLeft, true, false);
                recNoteTxt = V9TextBox(recBtnObj.transform, "RecNote", 18f, 76f, sw - 134f, 62f, isHero ? "25 DMG · 30 MAG · 250 RPM\nQUICK DRAW" : "Signature Hero · Upgrade in HEROES >>", 14, new Color(0.60f, 0.84f, 1f, 1f), TextAlignmentOptions.TopLeft, true, false, true);

                // Bigger crisp weapon artwork on right side of Signature Weapon Card
                GameObject icObj = new GameObject("RecItemIcon", typeof(RectTransform), typeof(Image));
                icObj.transform.SetParent(recBtnObj.transform, false);
                V9Place(icObj.GetComponent<RectTransform>(), sw - 124f, 24f, 114f, 96f);
                recIconImg = icObj.GetComponent<Image>();
                recIconImg.preserveAspect = true;
                recIconImg.raycastTarget = false;
                Sprite initRecSp = V9Sprite(isHero ? "17_senjata/png/gun_lucky.png" : "10_game_art_png/hero_run.png");
                if (initRecSp != null) recIconImg.sprite = initRecSp;

                changes++;
            }

            // =========================================================================
            // 3) BOTTOM ACTION BAR:
            //    - Heroes screen: BOLD UPGRADE BUTTON (LV 1->5) on Left + SELECT/UNLOCK Button on Right!
            //    - Guns screen  : Dark Status Pill on Left + USE/UNLOCK HERO Button on Right!
            // =========================================================================
            V9DestroyChildIfExists(screen, "DarkStatusPill");
            V9DestroyChildIfExists(screen, "Btn_HeroUpgradeV3");
            GameObject statusPill = V9Group("DarkStatusPill", screen);
            Undo.RegisterCreatedObjectUndo(statusPill, UndoName);
            Transform hintT = screen.Find("HintText");
            if (hintT != null) statusPill.transform.SetSiblingIndex(hintT.GetSiblingIndex());

            TextMeshProUGUI statusHdrTxt;
            Button heroUpgBtn = null;
            Image heroUpgImg = null;
            TextMeshProUGUI heroUpgTitle = null;
            TextMeshProUGUI heroUpgCost = null;

            if (isHero)
            {
                // Sleek status line sitting right above the 2 action buttons (y=788..810)
                statusHdrTxt = V9TextBox(statusPill.transform, "StatusHeader", 578f, 788f, 776f, 24f, "STATUS: ACTIVE  •  LV.1 / 5", 14, new Color(0.48f, 0.92f, 0.45f, 1f), TextAlignmentOptions.MidlineLeft, true, false);

                // Bold Gold Tactical UPGRADE Button (x=578, y=814, w=372, h=98)
                GameObject upgRoot = V9Group("Btn_HeroUpgradeV3", screen);
                Undo.RegisterCreatedObjectUndo(upgRoot, UndoName);
                V9ColorRect(upgRoot.transform, "UpgShadow", 582f, 820f, 372f, 98f, new Color(0f, 0f, 0f, 0.72f));
                V9ColorRect(upgRoot.transform, "UpgBorder", 575f, 811f, 378f, 104f, new Color(0.04f, 0.04f, 0.06f, 1f));

                GameObject upgBtnObj = new GameObject("UpgradeBtn", typeof(RectTransform), typeof(Image), typeof(Button));
                upgBtnObj.transform.SetParent(upgRoot.transform, false);
                V9Place(upgBtnObj.GetComponent<RectTransform>(), 578f, 814f, 372f, 98f);
                heroUpgImg = upgBtnObj.GetComponent<Image>();
                heroUpgImg.color = new Color(0.95f, 0.68f, 0.08f, 1f);
                heroUpgImg.raycastTarget = true;
                heroUpgBtn = upgBtnObj.GetComponent<Button>();
                heroUpgBtn.targetGraphic = heroUpgImg;
                var ucb = heroUpgBtn.colors;
                ucb.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
                ucb.pressedColor = new Color(0.85f, 0.85f, 0.85f, 1f);
                heroUpgBtn.colors = ucb;
                UnityEventTools.AddPersistentListener(heroUpgBtn.onClick, uiManager.OnHeroUpgradeButton);

                V9ColorRect(upgBtnObj.transform, "TopGloss", 0f, 0f, 372f, 8f, new Color(1f, 1f, 1f, 0.25f));
                heroUpgTitle = V9TextBox(upgBtnObj.transform, "UpgTitle", 12f, 14f, 348f, 38f, "UPGRADE TO LV.2", 25, new Color(0.08f, 0.07f, 0.05f, 1f), TextAlignmentOptions.Center, true, false);
                heroUpgCost  = V9TextBox(upgBtnObj.transform, "UpgCost",  12f, 54f, 348f, 30f, "$250   •   +15% HP / ATK / MAG", 15, new Color(0.12f, 0.10f, 0.06f, 1f), TextAlignmentOptions.Center, true, false);

                if (hintT != null)
                {
                    var hTmp = hintT.GetComponent<TextMeshProUGUI>();
                    Undo.RecordObject(hTmp, UndoName);
                    Undo.RecordObject(hTmp.rectTransform, UndoName);
                    V9Place(hTmp.rectTransform, 578f, 920f, 776f, 26f);
                    hTmp.fontSize = 14;
                    hTmp.color = new Color(0.76f, 0.80f, 0.88f, 0.90f);
                    hTmp.alignment = TextAlignmentOptions.MidlineLeft;
                    hTmp.textWrappingMode = TextWrappingModes.NoWrap;
                }
            }
            else
            {
                V9ColorRect(statusPill.transform, "PillBorder", 576f, 816f, 372f, 92f, new Color(0.28f, 0.31f, 0.40f, 0.85f));
                V9ColorRect(statusPill.transform, "PillBg",     578f, 818f, 368f, 88f, new Color(0.075f, 0.086f, 0.118f, 0.94f));
                statusHdrTxt = V9TextBox(statusPill.transform, "StatusHeader", 596f, 828f, 336f, 28f, "ACTIVE  •  ALEKK LV.1", 15, new Color(0.48f, 0.92f, 0.45f, 1f), TextAlignmentOptions.MidlineLeft, true, false);

                if (hintT != null)
                {
                    var hTmp = hintT.GetComponent<TextMeshProUGUI>();
                    Undo.RecordObject(hTmp, UndoName);
                    Undo.RecordObject(hTmp.rectTransform, UndoName);
                    V9Place(hTmp.rectTransform, 596f, 856f, 336f, 44f);
                    hTmp.fontSize = 16;
                    hTmp.color = new Color(0.76f, 0.80f, 0.88f, 0.95f);
                    hTmp.alignment = TextAlignmentOptions.TopLeft;
                    hTmp.textWrappingMode = TextWrappingModes.Normal;
                }
            }

            // Align action button cleanly at y=812 so bottom edges match PreviewPanel (y=924)!
            Transform btnT = screen.Find(isHero ? "Btn_SELECTED" : "Btn_EQUIPPED");
            Transform chkT = screen.Find("CheckWhite");
            Transform unlT = screen.Find("UnlockContent");
            if (btnT != null)
            {
                var brt = btnT.GetComponent<RectTransform>();
                Undo.RecordObject(brt, UndoName);
                V9Place(brt, 966f, 812f, 388f, 100f);
                if (chkT != null)
                {
                    Undo.RecordObject(chkT, UndoName);
                    V9Place(chkT.GetComponent<RectTransform>(), 966f + 64f - 28f, 812f + 50f - 28f, 56f, 56f);
                }
                if (unlT != null)
                {
                    // Reposition ALL UnlockContent children (including UnlockLabel_Shadow!) cleanly on the aligned button
                    foreach (string ln in new[] { "UnlockLabel_Shadow", "UnlockLabel" })
                    {
                        Transform uLbl = unlT.Find(ln);
                        if (uLbl != null)
                        {
                            Undo.RecordObject(uLbl, UndoName);
                            bool shL = ln.EndsWith("_Shadow");
                            V9Place(uLbl.GetComponent<RectTransform>(), 984f + (shL ? 2f : 0f), 836f + (shL ? 2f : 0f), 160f, 52f);
                        }
                    }
                    Transform uMon = unlT.Find("UnlockMoney");
                    if (uMon != null) { Undo.RecordObject(uMon, UndoName); V9Place(uMon.GetComponent<RectTransform>(), 1148f, 840f, 56f, 44f); }
                    foreach (string pn in new[] { "UnlockPrice_Shadow", "UnlockPrice" })
                    {
                        Transform up = unlT.Find(pn);
                        if (up != null)
                        {
                            Undo.RecordObject(up, UndoName);
                            bool shP = pn.EndsWith("_Shadow");
                            V9Place(up.GetComponent<RectTransform>(), 1212f + (shP ? 2f : 0f), 836f + (shP ? 2f : 0f), 132f, 52f);
                        }
                    }
                }
                changes++;
            }

            // Upgrade 03_HeroesScreen right-hand SlotsList into a BIG-CARD SCROLLABLE ROSTER!
            // Shows 3 HUGE, legible Hero cards (h=186) + ~40% of the 4th card peeking at the bottom + vertical tactical scrollbar!
            TextMeshProUGUI[] heroSlotLvTxts = null;
            if (isHero)
            {
                UnityAction[] heroActions =
                {
                    uiManager.SelectHero0, uiManager.SelectHero1, uiManager.SelectHero2,
                    uiManager.SelectHero3, uiManager.SelectHero4, uiManager.SelectHero5, uiManager.SelectHero6
                };
                V9DestroyChildIfExists(screen, "SlotsList");
                V9DestroyChildIfExists(screen, "SlotsScrollView");
                V9DestroyChildIfExists(screen, "HeroScrollHint");

                float viewX = 1404f, viewY = 246f, viewOuterW = 486f, viewH = 678f;
                float viewportW = 468f;
                float cardX = 4f, cardW = 456f, cardH = 186f, gap = 14f, topPad = 4f, bottomPad = 16f;
                float contentH = topPad + HeroSlotNames.Length * cardH + (HeroSlotNames.Length - 1) * gap + bottomPad;

                // ScrollRect root container (aligned flush top & bottom with Left Poster Card y=246..924!)
                GameObject scrollObj = new GameObject("SlotsScrollView", typeof(RectTransform), typeof(ScrollRect));
                scrollObj.transform.SetParent(screen, false);
                Undo.RegisterCreatedObjectUndo(scrollObj, UndoName);
                V9Place(scrollObj.GetComponent<RectTransform>(), viewX, viewY, viewOuterW, viewH);

                // Viewport with RectMask2D (clean clipping + avoids nested Mask stencil conflict with SlotContentMask!)
                GameObject vpObj = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
                vpObj.transform.SetParent(scrollObj.transform, false);
                RectTransform vpRt = vpObj.GetComponent<RectTransform>();
                V9Place(vpRt, 0f, 0f, viewportW, viewH);
                Image vpImg = vpObj.GetComponent<Image>();
                vpImg.color = new Color(0f, 0f, 0f, 0f);
                vpImg.raycastTarget = true;
                vpObj.GetComponent<RectMask2D>().softness = new Vector2Int(0, 6);

                // Scrollable Content (Top-Left pivot so y grows smoothly downward!)
                GameObject contentObj = new GameObject("Content", typeof(RectTransform));
                contentObj.transform.SetParent(vpObj.transform, false);
                RectTransform contentRt = contentObj.GetComponent<RectTransform>();
                contentRt.anchorMin = new Vector2(0f, 1f);
                contentRt.anchorMax = new Vector2(0f, 1f);
                contentRt.pivot = new Vector2(0f, 1f);
                contentRt.sizeDelta = new Vector2(viewportW, contentH);
                contentRt.anchoredPosition = Vector2.zero;

                var uiSo = new SerializedObject(uiManager);
                SerializedProperty slotsProp = uiSo.FindProperty("heroesUI").FindPropertyRelative("slots");
                slotsProp.arraySize = HeroSlotNames.Length;
                heroSlotLvTxts = new TextMeshProUGUI[HeroSlotNames.Length];

                Sprite slotFrameSp = V9Sprite("13_rakit_parts/v2_comic_gun_slot_frame.png") ?? V9Sprite("13_rakit_parts/slot_frame_lock.png");
                Sprite slotMaskSp  = V9Sprite("13_rakit_parts/v2_comic_gun_slot_full_mask.png");
                Sprite slotRimSp   = V9Sprite("13_rakit_parts/v2_comic_gun_slot_rim.png");
                Sprite slotFocSp   = V9Sprite("13_rakit_parts/v2_comic_gun_slot_focus.png") ?? V9Sprite("13_rakit_parts/slot_focus_border.png");

                for (int i = 0; i < HeroSlotNames.Length; i++)
                {
                    float slotY = topPad + i * (cardH + gap);
                    Sprite slotArtSp = V9Sprite(HeroSlotCutoutPaths[i]) ?? V9Sprite(HeroArtPaths[i]);

                    GameObject slotObj = new GameObject($"Slot_{HeroSlotNames[i]}_{i}", typeof(RectTransform));
                    slotObj.transform.SetParent(contentObj.transform, false);
                    V9Place(slotObj.GetComponent<RectTransform>(), cardX, slotY, cardW, cardH);

                    // 1) Clickable dark chamfered base frame
                    GameObject frameObj = new GameObject("SlotFrame", typeof(RectTransform), typeof(Image), typeof(Button));
                    frameObj.transform.SetParent(slotObj.transform, false);
                    V9Place(frameObj.GetComponent<RectTransform>(), -3f, -3f, cardW + 12f, cardH + 10f);
                    Image frameImg = frameObj.GetComponent<Image>();
                    frameImg.sprite = slotFrameSp;
                    frameImg.raycastTarget = true;
                    Button btn = frameObj.GetComponent<Button>();
                    btn.transition = Selectable.Transition.None;
                    UnityEventTools.AddPersistentListener(btn.onClick, heroActions[i]);

                    // 2) Full-slot Mask
                    GameObject maskObj = new GameObject("SlotContentMask", typeof(RectTransform), typeof(Image), typeof(Mask));
                    maskObj.transform.SetParent(slotObj.transform, false);
                    V9Place(maskObj.GetComponent<RectTransform>(), 0f, 0f, cardW, cardH);
                    Image maskImg = maskObj.GetComponent<Image>();
                    maskImg.sprite = slotMaskSp;
                    maskImg.color = Color.white;
                    maskImg.raycastTarget = false;
                    maskObj.GetComponent<Mask>().showMaskGraphic = false;

                    // Unlocked visuals (live animated background + HUGE crisp Hero portrait cutout!)
                    GameObject unlGrp = V9LocalGroup("UnlockedVisuals", maskObj.transform, cardW, cardH);
                    GameObject artObj = new GameObject("SlotArt", typeof(RectTransform), typeof(Image));
                    artObj.transform.SetParent(unlGrp.transform, false);
                    RectTransform slotArtRt = artObj.GetComponent<RectTransform>();
                    V9Place(slotArtRt, 20f, 6f, 258f, cardH - 12f);
                    Image artImg = artObj.GetComponent<Image>();
                    artImg.sprite = slotArtSp;
                    artImg.preserveAspect = true;
                    artImg.raycastTarget = false;
                    BuildAnimatedCardFx(unlGrp.transform, "AnimatedSlotFx", 0f, 0f, 298f, cardH, slotArtRt, i, false, 3, 6, false);

                    // Locked visuals (dimmed hero preview + bold padlock icon)
                    GameObject lockGrp = V9LocalGroup("LockedVisuals", maskObj.transform, cardW, cardH);
                    GameObject silObj = new GameObject("SlotSil", typeof(RectTransform), typeof(Image));
                    silObj.transform.SetParent(lockGrp.transform, false);
                    V9Place(silObj.GetComponent<RectTransform>(), 20f, 6f, 258f, cardH - 12f);
                    Image silImg = silObj.GetComponent<Image>();
                    silImg.sprite = slotArtSp;
                    silImg.preserveAspect = true;
                    silImg.color = new Color(0.32f, 0.35f, 0.42f, 0.85f);
                    silImg.raycastTarget = false;

                    GameObject lkObj = new GameObject("LockIcon", typeof(RectTransform), typeof(Image));
                    lkObj.transform.SetParent(lockGrp.transform, false);
                    V9Place(lkObj.GetComponent<RectTransform>(), 16f, 68f, 40f, 48f);
                    Image lkImg = lkObj.GetComponent<Image>();
                    lkImg.sprite = V9Sprite("13_rakit_parts/lock_icon.png");
                    lkImg.preserveAspect = true;
                    lkImg.raycastTarget = false;
                    lockGrp.SetActive(i > 0);

                    // Equipped green checkmark
                    GameObject chkObj = new GameObject("CheckGreen", typeof(RectTransform), typeof(Image));
                    chkObj.transform.SetParent(maskObj.transform, false);
                    V9Place(chkObj.GetComponent<RectTransform>(), 14f, 14f, 34f, 34f);
                    Image chkImg = chkObj.GetComponent<Image>();
                    chkImg.sprite = V9Sprite("13_rakit_parts/check_green.png");
                    chkImg.preserveAspect = true;
                    chkImg.raycastTarget = false;
                    chkObj.SetActive(i == 0);

                    // Right nameplate strip: BIG Hero Name + Signature Weapon + Bold Level/Price Badge!
                    float sx = 292f, sw2 = 164f;
                    GameObject stripObj = new GameObject("SlotStrip", typeof(RectTransform), typeof(Image));
                    stripObj.transform.SetParent(maskObj.transform, false);
                    V9Place(stripObj.GetComponent<RectTransform>(), sx, 0f, sw2, cardH);
                    Image stripImg = stripObj.GetComponent<Image>();
                    stripImg.sprite = V9Sprite(i == 0 ? "13_rakit_parts/slot_strip_red.png" : "13_rakit_parts/slot_strip_dark.png");
                    stripImg.raycastTarget = false;

                    V9TextBox(maskObj.transform, "SlotName", sx + 8f, 22f, sw2 - 16f, 42f, HeroSlotNames[i], 28, Color.white, TextAlignmentOptions.Center, true, false);
                    V9TextBox(maskObj.transform, "SlotSub",  sx + 8f, 68f, sw2 - 16f, 26f, HeroSlotWeaponSubs[i], 15, new Color(0.80f, 0.88f, 0.98f, 0.95f), TextAlignmentOptions.Center, true, false);
                    V9ColorRect(maskObj.transform, "SlotLvBorder", sx + 20f, 108f, sw2 - 40f, 40f, new Color(1f, 1f, 1f, 0.16f));
                    V9ColorRect(maskObj.transform, "SlotLvBg",     sx + 22f, 110f, sw2 - 44f, 36f, new Color(0.05f, 0.06f, 0.09f, 0.84f));
                    heroSlotLvTxts[i] = V9TextBox(maskObj.transform, "SlotLv", sx + 22f, 110f, sw2 - 44f, 36f, i == 0 ? "LV.1" : "LOCKED", 18, new Color(1f, 0.86f, 0.28f, 1f), TextAlignmentOptions.Center, true, false);

                    // 3) Outer rim + golden yellow focus border
                    if (slotRimSp != null)
                        V9ImgSp(slotObj.transform, "SlotRim", slotRimSp, -3f, -3f, cardW + 6f, cardH + 6f);

                    GameObject focObj = new GameObject("SlotFocus", typeof(RectTransform), typeof(Image));
                    focObj.transform.SetParent(slotObj.transform, false);
                    V9Place(focObj.GetComponent<RectTransform>(), -3f, -3f, cardW + 6f, cardH + 6f);
                    Image focImg = focObj.GetComponent<Image>();
                    focImg.sprite = slotFocSp;
                    focImg.raycastTarget = false;
                    focObj.SetActive(i == 0);

                    SerializedProperty el = slotsProp.GetArrayElementAtIndex(i);
                    el.FindPropertyRelative("lockedVisuals").objectReferenceValue = lockGrp;
                    el.FindPropertyRelative("unlockedVisuals").objectReferenceValue = unlGrp;
                    el.FindPropertyRelative("strip").objectReferenceValue = stripImg;
                    el.FindPropertyRelative("check").objectReferenceValue = chkObj;
                    el.FindPropertyRelative("focusBorder").objectReferenceValue = focObj;
                }

                // Vertical Tactical Scrollbar on right edge so scrollability is instantly obvious!
                GameObject sbObj = new GameObject("HeroScrollbar", typeof(RectTransform), typeof(Image), typeof(Scrollbar));
                sbObj.transform.SetParent(scrollObj.transform, false);
                V9Place(sbObj.GetComponent<RectTransform>(), 474f, 6f, 10f, viewH - 12f);
                Image sbBg = sbObj.GetComponent<Image>();
                sbBg.color = new Color(0.11f, 0.13f, 0.18f, 0.90f);
                sbBg.raycastTarget = true;

                GameObject slideArea = new GameObject("SlidingArea", typeof(RectTransform));
                slideArea.transform.SetParent(sbObj.transform, false);
                RectTransform slideRt = slideArea.GetComponent<RectTransform>();
                slideRt.anchorMin = Vector2.zero; slideRt.anchorMax = Vector2.one;
                slideRt.offsetMin = new Vector2(0f, 3f); slideRt.offsetMax = new Vector2(0f, -3f);

                GameObject handleObj = new GameObject("Handle", typeof(RectTransform), typeof(Image));
                handleObj.transform.SetParent(slideArea.transform, false);
                RectTransform handleRt = handleObj.GetComponent<RectTransform>();
                handleRt.anchorMin = Vector2.zero; handleRt.anchorMax = Vector2.one;
                handleRt.offsetMin = Vector2.zero; handleRt.offsetMax = Vector2.zero;
                Image handleImg = handleObj.GetComponent<Image>();
                handleImg.color = new Color(0.95f, 0.72f, 0.14f, 1f);
                handleImg.raycastTarget = true;

                Scrollbar sb = sbObj.GetComponent<Scrollbar>();
                sb.direction = Scrollbar.Direction.BottomToTop;
                sb.handleRect = handleRt;
                sb.targetGraphic = handleImg;
                sb.size = Mathf.Clamp01(viewH / contentH);
                sb.value = 1f;

                // Configure ScrollRect
                ScrollRect sr = scrollObj.GetComponent<ScrollRect>();
                sr.viewport = vpRt;
                sr.content = contentRt;
                sr.horizontal = false;
                sr.vertical = true;
                sr.movementType = ScrollRect.MovementType.Elastic;
                sr.elasticity = 0.08f;
                sr.inertia = true;
                sr.decelerationRate = 0.135f;
                sr.scrollSensitivity = 48f;
                sr.verticalScrollbar = sb;
                sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
                sr.verticalNormalizedPosition = 1f;

                // Subtle scroll hint pill directly below viewport (never obscures the peeking 4th card!)
                GameObject hintPill = V9Group("HeroScrollHint", screen);
                Undo.RegisterCreatedObjectUndo(hintPill, UndoName);
                V9ColorRect(hintPill.transform, "HintBg", viewX + 4f, viewY + viewH + 8f, viewportW - 8f, 26f, new Color(0.08f, 0.10f, 0.14f, 0.86f));
                V9TextBox(hintPill.transform, "HintTxt", viewX + 4f, viewY + viewH + 8f, viewportW - 8f, 26f, "▼  SCROLL FOR MORE HEROES  (7 TOTAL)  ▼", 13, new Color(0.95f, 0.80f, 0.30f, 0.96f), TextAlignmentOptions.Center, true, false);

                SerializedProperty srProp = uiSo.FindProperty("heroSlotsScrollRect");
                if (srProp != null) srProp.objectReferenceValue = sr;

                uiSo.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(uiManager);
                changes++;
            }

            // Upgrade 04_GunsScreen right-hand SlotsList cleanly to ALL 7 SIGNATURE WEAPONS (LUCKY, HAZMAT, BUTCHER, VIPER, VULCAN, PHANTOM, INFERNO)!
            if (!isHero)
            {
                string[] gunNames = { "CRIMSON AXE", "HAZMAT", "BUTCHER", "CYBER KATANA", "VULCAN", "PHANTOM", "INFERNO" };
                string[] gunSubTypes = { "ALEKK  •  FIRE AXE", "VEX  •  BIO-RIFLE", "REX  •  SHOTGUN", "ERIKA  •  KATANA", "HANK  •  MINIGUN", "LUNA  •  SNIPER", "NOVA  •  PYRO" };
                string[] gunPaths =
                {
                    "17_senjata/png/gun_lucky.png", "17_senjata/png/gun_hazmat.png", "17_senjata/png/gun_butcher.png",
                    "17_senjata/png/gun_viper.png", "17_senjata/png/gun_vulcan.png",
                    "17_senjata/png/gun_phantom.png", "17_senjata/png/gun_inferno.png"
                };
                string[] silPaths =
                {
                    "17_senjata/png/sil_lucky.png", "17_senjata/png/sil_hazmat.png", "17_senjata/png/sil_butcher.png",
                    "17_senjata/png/sil_viper.png", "17_senjata/png/sil_vulcan.png",
                    "17_senjata/png/sil_phantom.png", "17_senjata/png/sil_inferno.png"
                };
                int[] gunThemeHero = { 0, 3, 2, 1, 6, 4, 5 };
                UnityAction[] gunActions =
                {
                    uiManager.SelectGun0, uiManager.SelectGun1, uiManager.SelectGun2, uiManager.SelectGun3,
                    uiManager.SelectGun4, uiManager.SelectGun5, uiManager.SelectGun6
                };

                V9DestroyChildIfExists(screen, "SlotsList");
                GameObject slotsGrp = V9Group("SlotsList", screen);
                Undo.RegisterCreatedObjectUndo(slotsGrp, UndoName);

                var gunSpritesArr = new Sprite[gunNames.Length];
                var uiSo = new SerializedObject(uiManager);
                SerializedProperty slotsProp = uiSo.FindProperty("gunsUI").FindPropertyRelative("slots");
                slotsProp.arraySize = gunNames.Length;

                Sprite gunFrameSp = V9Sprite("13_rakit_parts/v2_comic_gun_slot_frame.png") ?? V9Sprite("13_rakit_parts/slot_frame_lock.png");
                Sprite gunMaskSp  = V9Sprite("13_rakit_parts/v2_comic_gun_slot_full_mask.png");
                Sprite gunRimSp   = V9Sprite("13_rakit_parts/v2_comic_gun_slot_rim.png");
                Sprite gunFocSp   = V9Sprite("13_rakit_parts/v2_comic_gun_slot_focus.png") ?? V9Sprite("13_rakit_parts/slot_focus_border.png");

                float x = 1420f, w = 470f, h = 88f, step = 96f, y0 = 248f;
                for (int i = 0; i < gunNames.Length; i++)
                {
                    float slotY = y0 + i * step;
                    Sprite gsp = V9Sprite(gunPaths[i]);
                    Sprite ssp = V9Sprite(silPaths[i]);
                    gunSpritesArr[i] = gsp;

                    GameObject slotObj = V9Group($"Slot_{gunNames[i]}_{i}", slotsGrp.transform);

                    GameObject frameObj = new GameObject("SlotFrame", typeof(RectTransform), typeof(Image), typeof(Button));
                    frameObj.transform.SetParent(slotObj.transform, false);
                    V9Place(frameObj.GetComponent<RectTransform>(), x - 3f, slotY - 3f, w + 12f, h + 10f);
                    Image frameImg = frameObj.GetComponent<Image>();
                    frameImg.sprite = gunFrameSp;
                    frameImg.raycastTarget = true;
                    Button btn = frameObj.GetComponent<Button>();
                    btn.transition = Selectable.Transition.None;
                    UnityEventTools.AddPersistentListener(btn.onClick, gunActions[i]);

                    GameObject maskObj = new GameObject("SlotContentMask", typeof(RectTransform), typeof(Image), typeof(Mask));
                    maskObj.transform.SetParent(slotObj.transform, false);
                    V9Place(maskObj.GetComponent<RectTransform>(), x, slotY, w, h);
                    Image maskImg = maskObj.GetComponent<Image>();
                    maskImg.sprite = gunMaskSp;
                    maskImg.color = Color.white;
                    maskImg.raycastTarget = false;
                    maskObj.GetComponent<Mask>().showMaskGraphic = false;

                    GameObject unlGrp = V9LocalGroup("UnlockedVisuals", maskObj.transform, w, h);
                    GameObject artObj = new GameObject("SlotArt", typeof(RectTransform), typeof(Image));
                    artObj.transform.SetParent(unlGrp.transform, false);
                    RectTransform slotArtRt = artObj.GetComponent<RectTransform>();
                    V9Place(slotArtRt, 42f, 10f, 250f, 66f);
                    Image artImg = artObj.GetComponent<Image>();
                    artImg.sprite = gsp;
                    artImg.preserveAspect = true;
                    artImg.raycastTarget = false;
                    BuildAnimatedCardFx(unlGrp.transform, "AnimatedSlotFx", 0f, 0f, 316f, h, slotArtRt, gunThemeHero[i], false, 3, 5, false);

                    GameObject lockGrp = V9LocalGroup("LockedVisuals", maskObj.transform, w, h);
                    GameObject silObj = new GameObject("SlotSil", typeof(RectTransform), typeof(Image));
                    silObj.transform.SetParent(lockGrp.transform, false);
                    V9Place(silObj.GetComponent<RectTransform>(), 54f, 12f, 224f, 62f);
                    Image silImg = silObj.GetComponent<Image>();
                    silImg.sprite = ssp ?? gsp;
                    silImg.preserveAspect = true;
                    silImg.color = new Color(1f, 1f, 1f, 0.55f);
                    silImg.raycastTarget = false;

                    GameObject lkObj = new GameObject("LockIcon", typeof(RectTransform), typeof(Image));
                    lkObj.transform.SetParent(lockGrp.transform, false);
                    V9Place(lkObj.GetComponent<RectTransform>(), 14f, 24f, 30f, 36f);
                    Image lkImg = lkObj.GetComponent<Image>();
                    lkImg.sprite = V9Sprite("13_rakit_parts/lock_icon.png");
                    lkImg.preserveAspect = true;
                    lkImg.raycastTarget = false;
                    lockGrp.SetActive(i > 0);

                    GameObject chkObj = new GameObject("CheckGreen", typeof(RectTransform), typeof(Image));
                    chkObj.transform.SetParent(maskObj.transform, false);
                    V9Place(chkObj.GetComponent<RectTransform>(), 10f, 8f, 28f, 28f);
                    Image chkImg = chkObj.GetComponent<Image>();
                    chkImg.sprite = V9Sprite("13_rakit_parts/check_green.png");
                    chkImg.preserveAspect = true;
                    chkImg.raycastTarget = false;
                    chkObj.SetActive(i == 0);

                    float sx = 316f, sw2 = 154f;
                    GameObject stripObj = new GameObject("SlotStrip", typeof(RectTransform), typeof(Image));
                    stripObj.transform.SetParent(maskObj.transform, false);
                    V9Place(stripObj.GetComponent<RectTransform>(), sx, 0f, sw2, h);
                    Image stripImg = stripObj.GetComponent<Image>();
                    stripImg.sprite = V9Sprite(i == 0 ? "13_rakit_parts/slot_strip_red.png" : "13_rakit_parts/slot_strip_dark.png");
                    stripImg.raycastTarget = false;

                    V9TextBox(maskObj.transform, "SlotName", sx + 4f, 16f, sw2 - 8f, 32f, gunNames[i], 21, Color.white, TextAlignmentOptions.Center, true, false);
                    V9TextBox(maskObj.transform, "SlotSub",  sx + 4f, 50f, sw2 - 8f, 22f, gunSubTypes[i], 11, new Color(1f, 0.84f, 0.34f, 0.95f), TextAlignmentOptions.Center, true, false);

                    if (gunRimSp != null)
                        V9ImgSp(slotObj.transform, "SlotRim", gunRimSp, x - 3f, slotY - 3f, w + 6f, h + 6f);

                    GameObject focObj = new GameObject("SlotFocus", typeof(RectTransform), typeof(Image));
                    focObj.transform.SetParent(slotObj.transform, false);
                    V9Place(focObj.GetComponent<RectTransform>(), x - 3f, slotY - 3f, w + 6f, h + 6f);
                    Image focImg = focObj.GetComponent<Image>();
                    focImg.sprite = gunFocSp;
                    focImg.raycastTarget = false;
                    focObj.SetActive(i == 0);

                    SerializedProperty el = slotsProp.GetArrayElementAtIndex(i);
                    el.FindPropertyRelative("lockedVisuals").objectReferenceValue = lockGrp;
                    el.FindPropertyRelative("unlockedVisuals").objectReferenceValue = unlGrp;
                    el.FindPropertyRelative("strip").objectReferenceValue = stripImg;
                    el.FindPropertyRelative("check").objectReferenceValue = chkObj;
                    el.FindPropertyRelative("focusBorder").objectReferenceValue = focObj;
                    el.FindPropertyRelative("priceTexts").arraySize = 0;
                }

                // Wire ALL 7 gunSprites onto OutbreakUIManager!
                SerializedProperty gsProp = uiSo.FindProperty("gunSprites");
                gsProp.arraySize = gunSpritesArr.Length;
                for (int i = 0; i < gunSpritesArr.Length; i++) gsProp.GetArrayElementAtIndex(i).objectReferenceValue = gunSpritesArr[i];
                uiSo.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(uiManager);
                changes++;
            }

            // Wire all Dossier v2 + Hero Upgrade UI references onto OutbreakUIManager!
            Undo.RecordObject(uiManager, UndoName);
            if (isHero)
            {
                uiManager.AssignHeroDossierUI(numTxt, roleTxt, cardSubTxt, statsSubTxt, roleDescTxt, perkTitleTxt, perkDescTxt, recNameTxt, recNoteTxt, recIconImg, statusHdrTxt, accents.ToArray());
                uiManager.AssignHeroUpgradeUI(heroUpgBtn, heroUpgImg, heroUpgTitle, heroUpgCost, heroLvBadgeTxt, heroSlotLvTxts);
            }
            else
                uiManager.AssignGunDossierUI(numTxt, roleTxt, cardSubTxt, statsSubTxt, roleDescTxt, perkTitleTxt, perkDescTxt, recNameTxt, recNoteTxt, recIconImg, statusHdrTxt, accents.ToArray());
            EditorUtility.SetDirty(uiManager);
        }

        return changes;
    }

    // Wires real 6-frame run cycles (r4_c0..c5) onto 01_LoadingScreen & 19_MissionLoadingScreen and fixes clipping/alignment!
    private static int ApplyLoadingRunners(Transform root)
    {
        int changes = 0;
        Sprite[] aRun = LoadHeroSpriteSet(HeroSpriteFolders[0]).run;
        Sprite[] eRun = LoadHeroSpriteSet(HeroSpriteFolders[1]).run;
        Sprite[] rRun = LoadHeroSpriteSet(HeroSpriteFolders[2]).run;
        Sprite[] vRun = LoadHeroSpriteSet(HeroSpriteFolders[3]).run;
        Sprite[] lRun = LoadHeroSpriteSet(HeroSpriteFolders[4]).run;
        Sprite[] nRun = LoadHeroSpriteSet(HeroSpriteFolders[5]).run;
        Sprite[] hRun = LoadHeroSpriteSet(HeroSpriteFolders[6]).run;
        Sprite firstFrame = (aRun != null && aRun.Length > 1) ? aRun[1] : ((aRun != null && aRun.Length > 0) ? aRun[0] : null);

        // 1) 01_LoadingScreen (barY = 700, tipx = 360 + 20 + 27*29 = 1163)
        var loader = root.GetComponentInChildren<OutbreakLoadingScreen>(true);
        if (loader != null)
        {
            Transform loadScr = loader.transform;
            Undo.RecordObject(loader, UndoName);
            loader.SetupAllHeroRunFrames(aRun, eRun, rRun, vRun, lRun, nRun, hRun);
            EditorUtility.SetDirty(loader);
            changes++;

            Transform rT = loadScr.Find("RunnerHero");
            if (rT != null)
            {
                RectTransform rt = rT.GetComponent<RectTransform>();
                Image img = rT.GetComponent<Image>();
                Undo.RecordObject(rt, UndoName);
                rt.sizeDelta = new Vector2(158f, 152f);
                rt.anchoredPosition = new Vector2(1152f, -(700f - 65f)); // boots planted right on top of loading bar, zero head clip!
                rt.localScale = Vector3.one;
                rt.localEulerAngles = Vector3.zero;
                if (img != null)
                {
                    Undo.RecordObject(img, UndoName);
                    if (firstFrame != null) img.sprite = firstFrame;
                    img.preserveAspect = true;
                }
                changes++;
            }
            Transform shT = loadScr.Find("RunnerShadow");
            if (shT != null)
            {
                RectTransform srt = shT.GetComponent<RectTransform>();
                Undo.RecordObject(srt, UndoName);
                srt.sizeDelta = new Vector2(106f, 14f);
                srt.anchoredPosition = new Vector2(1148f, -696f);
                srt.localScale = Vector3.one;
                changes++;
            }
        }

        // 2) 19_MissionLoadingScreen (barY = 900, BarStartX = 360; bottom of Viewfinder & HeroTile = y=796)
        var mLoader = root.GetComponentInChildren<OutbreakMissionLoadingScreen>(true);
        if (mLoader != null)
        {
            Transform mLoadScr = mLoader.transform;
            Undo.RecordObject(mLoader, UndoName);
            mLoader.SetupAllHeroRunFrames(aRun, eRun, rRun, vRun, lRun, nRun, hRun);
            EditorUtility.SetDirty(mLoader);
            changes++;

            Transform rT = mLoadScr.Find("RunnerHero");
            if (rT != null)
            {
                RectTransform rt = rT.GetComponent<RectTransform>();
                Image img = rT.GetComponent<Image>();
                Undo.RecordObject(rt, UndoName);
                rt.sizeDelta = new Vector2(132f, 126f);
                rt.anchoredPosition = new Vector2(354f, -(900f - 55f)); // boots on y=899, head at y=797 -> cleanly below Viewfinder/HeroTile, zero clip!
                rt.localScale = Vector3.one;
                rt.localEulerAngles = Vector3.zero;
                if (img != null)
                {
                    Undo.RecordObject(img, UndoName);
                    if (firstFrame != null) img.sprite = firstFrame;
                    img.preserveAspect = true;
                }
                changes++;
            }
            Transform shT = mLoadScr.Find("RunnerShadow");
            if (shT != null)
            {
                RectTransform srt = shT.GetComponent<RectTransform>();
                Undo.RecordObject(srt, UndoName);
                srt.sizeDelta = new Vector2(88f, 12f);
                srt.anchoredPosition = new Vector2(352f, -897f);
                srt.localScale = Vector3.one;
                changes++;
            }

            // Ensure Mission Loading Screen HeroTileArt also faces RIGHT (clear legacy flip=-1)
            Transform tileArt = Find(mLoadScr, "HeroTileArt");
            if (tileArt != null && tileArt.localScale.x < 0f)
            {
                Undo.RecordObject(tileArt, UndoName);
                tileArt.localScale = Vector3.one;
                changes++;
            }
        }
        // Clear any remaining legacy -1 X-flip on GoalHero / HeroesCardArt / HotbarHeroArt
        foreach (string unflipNm in new[] { "GoalHero", "HeroesCardArt", "HotbarHeroArt", "BarHeroArt", "SettingsHeroArt" })
        {
            Transform ut = Find(root, unflipNm);
            if (ut != null && ut.localScale.x < 0f)
            {
                Undo.RecordObject(ut, UndoName);
                ut.localScale = Vector3.one;
                changes++;
            }
        }
        return changes;
    }

    // ---- COMIC-ACTION IN-GAME HUD V2 (11_GameplayHUD) ----
    private static int ApplyGameplayHudComicV2(Transform root, OutbreakUIManager uiManager)
    {
        Transform hud = Find(root, "11_GameplayHUD");
        if (hud == null) return 0;
        var gameplayCtrl = hud.GetComponent<OutbreakGameplayController>();
        if (gameplayCtrl == null) return 0;
        int changes = 0;

        // 1) TOP-LEFT OPERATOR VISOR: Slanted Dark Comic Plate + Overlapping Crimson Hero Portrait + Smooth HP Bar + Sleek ENERGY Bar + Ammo
        Transform playerHud = hud.Find("HUD_PlayerPanel");
        Image portraitImg = null;
        TextMeshProUGUI heroNameTxt = null;
        TextMeshProUGUI heroLevelTxt = null;
        TextMeshProUGUI ammoMaxTxt = null;
        Image hudEnergyFillImg = null;
        TextMeshProUGUI hudEnergyValueTxt = null;
        if (playerHud != null)
        {
            V9DestroyChildIfExists(playerHud, "HUD_HeroPortraitV2");
            V9DestroyChildIfExists(playerHud, "HUD_AmmoExtrasV2");
            V9DestroyChildIfExists(playerHud, "HUD_EnergyBarV5");

            Transform darkP = playerHud.Find("DarkPanel");
            if (darkP != null)
            {
                Image dpi = darkP.GetComponent<Image>();
                Sprite sp = V9Sprite("13_rakit_parts/v2_comic_hud_left.png");
                if (dpi != null && sp != null) { dpi.sprite = sp; dpi.type = Image.Type.Simple; dpi.color = Color.white; }
                V9Place(darkP.GetComponent<RectTransform>(), 86f, 18f, 442f, 130f);
            }

            // Hide bulky legacy weapon box / icons replaced by sleek slanted visor
            foreach (string hideNm in new[] { "WeaponBox", "WeaponGlow", "HpIcon", "AmmoIcon" })
            {
                Transform ht = playerHud.Find(hideNm);
                if (ht != null) ht.gameObject.SetActive(false);
            }

            Sprite smoothBarSp = V9Sprite("13_rakit_parts/v5_smooth_bar_fill.png");

            // Row 1: Smooth Clean Crimson HP Bar (NO segmented boxes!)
            Transform hpFrame = playerHud.Find("HpFrame");
            Transform hpFill = playerHud.Find("HpFill");
            if (hpFrame != null)
            {
                V9Place(hpFrame.GetComponent<RectTransform>(), 148f, 26f, 342f, 32f);
                Image fi = hpFrame.GetComponent<Image>();
                if (fi != null) { fi.sprite = null; fi.color = new Color(0.05f, 0.06f, 0.09f, 1f); }
            }
            if (hpFill != null)
            {
                V9Place(hpFill.GetComponent<RectTransform>(), 151f, 29f, 336f, 26f);
                Image fi = hpFill.GetComponent<Image>();
                if (fi != null)
                {
                    if (smoothBarSp != null) fi.sprite = smoothBarSp;
                    fi.type = Image.Type.Filled;
                    fi.fillMethod = Image.FillMethod.Horizontal;
                    fi.fillOrigin = (int)Image.OriginHorizontal.Left;
                    fi.fillAmount = 1f;
                    fi.color = new Color(0.89f, 0.16f, 0.18f, 1f);
                }
            }
            foreach (string hn in new[] { "HpValueTxt", "HpValueTxt_Shadow" })
            {
                Transform t = playerHud.Find(hn);
                if (t == null) continue;
                float off = hn.EndsWith("_Shadow") ? 2f : 0f;
                V9Place(t.GetComponent<RectTransform>(), 151f + off, 27f + off, 336f, 30f);
                TextMeshProUGUI tmp = t.GetComponent<TextMeshProUGUI>();
                if (tmp != null) { tmp.fontSize = 20; tmp.alignment = TextAlignmentOptions.Center; tmp.text = "110 / 110"; }
            }

            // Row 2: Dedicated Sleek Skill ENERGY Bar (0..100 — fills on zombie kills & Boss hits, glows Gold at 100% READY!)
            GameObject enGrp = V9Group("HUD_EnergyBarV5", playerHud);
            V9ColorRect(enGrp.transform, "EnergyBorder", 148f, 62f, 342f, 23f, new Color(0.04f, 0.05f, 0.08f, 1f));
            V9ColorRect(enGrp.transform, "EnergyTrack",  151f, 65f, 336f, 17f, new Color(0.09f, 0.11f, 0.16f, 1f));
            hudEnergyFillImg = V9ImgSp(enGrp.transform, "EnergyFill", smoothBarSp, 151f, 65f, 336f, 17f);
            hudEnergyFillImg.type = Image.Type.Filled;
            hudEnergyFillImg.fillMethod = Image.FillMethod.Horizontal;
            hudEnergyFillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
            hudEnergyFillImg.fillAmount = 1f;
            hudEnergyFillImg.color = new Color(1f, 0.82f, 0.16f, 1f);
            hudEnergyFillImg.raycastTarget = false;
            TextMeshProUGUI enLbl = V9TextBox(enGrp.transform, "EnergyLbl", 157f, 64f, 76f, 19f, "ENERGY", 11, new Color(0.95f, 0.97f, 1f, 1f), TextAlignmentOptions.MidlineLeft, true, false);
            enLbl.outlineWidth = 0.24f; enLbl.outlineColor = Color.black;
            hudEnergyValueTxt = V9TextBox(enGrp.transform, "EnergyVal", 232f, 64f, 250f, 19f, "100 / 100  •  [F] READY!", 11, new Color(1f, 0.94f, 0.48f, 1f), TextAlignmentOptions.MidlineRight, true, false);
            hudEnergyValueTxt.outlineWidth = 0.24f; hudEnergyValueTxt.outlineColor = Color.black;

            // Row 3 inside Visor: Unified Weapon Icon + Name + Big Gold Ammo + / 24 + [R]
            Transform wIcon = playerHud.Find("WeaponIcon");
            if (wIcon != null) V9Place(wIcon.GetComponent<RectTransform>(), 148f, 92f, 64f, 40f);
            Transform wName = playerHud.Find("WeaponNameTxt");
            if (wName != null)
            {
                V9Place(wName.GetComponent<RectTransform>(), 216f, 98f, 122f, 28f);
                TextMeshProUGUI tmp = wName.GetComponent<TextMeshProUGUI>();
                if (tmp != null)
                {
                    tmp.text = "CRIMSON AXE";
                    tmp.fontSize = 15;
                    tmp.enableAutoSizing = true;
                    tmp.fontSizeMin = 11;
                    tmp.fontSizeMax = 15;
                    tmp.textWrappingMode = TextWrappingModes.NoWrap;
                    tmp.alignment = TextAlignmentOptions.MidlineLeft;
                    tmp.color = new Color(0.86f, 0.90f, 0.96f, 1f);
                }
            }
            foreach (string an in new[] { "AmmoCountTxt", "AmmoCountTxt_Shadow" })
            {
                Transform t = playerHud.Find(an);
                if (t == null) continue;
                float off = an.EndsWith("_Shadow") ? 2f : 0f;
                V9Place(t.GetComponent<RectTransform>(), 338f + off, 93f + off, 50f, 38f);
                TextMeshProUGUI tmp = t.GetComponent<TextMeshProUGUI>();
                if (tmp != null)
                {
                    tmp.text = "24";
                    tmp.fontSize = 26;
                    tmp.alignment = TextAlignmentOptions.MidlineRight;
                    if (!an.EndsWith("_Shadow")) tmp.color = new Color(1f, 0.855f, 0.22f, 1f);
                }
            }
            Transform ammoLbl = playerHud.Find("AmmoLabelTxt");
            if (ammoLbl != null)
            {
                V9Place(ammoLbl.GetComponent<RectTransform>(), 152f, 152f, 220f, 22f);
                TextMeshProUGUI tmp = ammoLbl.GetComponent<TextMeshProUGUI>();
                if (tmp != null) { tmp.fontSize = 14; tmp.alignment = TextAlignmentOptions.MidlineLeft; tmp.text = string.Empty; }
            }

            // Ammo Extras: "/ 24" + red "[R]" keycap
            GameObject ammoEx = V9Group("HUD_AmmoExtrasV2", playerHud);
            ammoMaxTxt = V9TextBox(ammoEx.transform, "AmmoMaxV2", 392f, 99f, 54f, 28f, "/ 24", 16, new Color(0.70f, 0.74f, 0.82f, 1f), TextAlignmentOptions.MidlineLeft, true, false);
            Image rKey = V9ColorRect(ammoEx.transform, "ReloadKeyV2", 452f, 100f, 30f, 26f, new Color(0.86f, 0.14f, 0.18f, 1f));
            V9TextBox(rKey.transform, "T", 0f, 0f, 30f, 26f, "R", 14, Color.white, TextAlignmentOptions.Center, true, false);

            // Overlapping Bold Crimson Hero Portrait Frame on the left + Gold LV.X Badge!
            GameObject portGrp = V9Group("HUD_HeroPortraitV2", playerHud);
            portGrp.transform.SetAsLastSibling();
            V9Img(portGrp.transform, "PortraitFrame", "13_rakit_parts/v2_comic_portrait_frame.png", 20f, 16f, 122f, 132f);
            portraitImg = V9Img(portGrp.transform, "PortraitArt", "10_game_art_png/hero_slot_cutout_alekk.png", 22f, 14f, 112f, 102f);
            portraitImg.preserveAspect = true;
            V9ColorRect(portGrp.transform, "PortraitNameBg", 25f, 110f, 108f, 26f, new Color(0.055f, 0.063f, 0.086f, 0.96f));
            heroNameTxt = V9TextBox(portGrp.transform, "PortraitNameTxt", 25f, 110f, 108f, 26f, "ALEKK", 16, Color.white, TextAlignmentOptions.Center, true, false);
            Image lvBadgeImg = V9Img(portGrp.transform, "HeroLvBadgeV3", "13_rakit_parts/v3_hud_lv_badge.png", 26f, 20f, 52f, 22f);
            heroLevelTxt = V9TextBox(lvBadgeImg.transform, "HeroLvTxtV3", 0f, 0f, 52f, 22f, "LV.1", 12, new Color(0.07f, 0.06f, 0.04f, 1f), TextAlignmentOptions.Center, true, false);
            changes++;
        }

        // 2) TOP-CENTER TACTICAL OUTBREAK 3-CHIP BAR: [WAVE] | [ENEMY w_skull.png] | [TIME Stopwatch]
        TextMeshProUGUI hudWaveValueTxt = null;
        Transform objHud = hud.Find("HUD_ObjectivePanel");
        if (objHud != null)
        {
            V9DestroyChildIfExists(objHud, "HUD_WaveChipV3");

            // Chip 1: WAVE (cyan compass/star chip at x=592, y=18, w=236, h=76)
            GameObject waveChip = V9Group("HUD_WaveChipV3", objHud);
            V9Img(waveChip.transform, "WaveChipBg", "13_rakit_parts/v3_hud_chip_wave.png", 592f, 18f, 236f, 76f);
            hudWaveValueTxt = V9TextBox(waveChip.transform, "WaveValueTxtV3", 656f, 28f, 96f, 48f, "1 / 3", 25, Color.white, TextAlignmentOptions.Center, true, false);

            // Chip 2: ENEMY (crimson native w_skull.png chip at x=834, y=18, w=270, h=76)
            Transform dp = objHud.Find("DarkPanel");
            if (dp != null)
            {
                Image dpi = dp.GetComponent<Image>();
                Sprite sp = V9Sprite("13_rakit_parts/v3_hud_chip_enemy.png");
                if (dpi != null && sp != null) { dpi.sprite = sp; dpi.type = Image.Type.Simple; dpi.color = Color.white; }
                V9Place(dp.GetComponent<RectTransform>(), 834f, 18f, 270f, 76f);
            }
            // Hide legacy red circle & long objective title replaced by the crisp 3-chip layout
            foreach (string legacyNm in new[] { "SkullCircle", "SkullIcon", "ObjTitle", "ObjTitle_Shadow" })
            {
                Transform lt = objHud.Find(legacyNm);
                if (lt != null) lt.gameObject.SetActive(false);
            }
            foreach (string cn in new[] { "ObjCount", "ObjCount_Shadow" })
            {
                Transform t = objHud.Find(cn);
                if (t == null) continue;
                float off = cn.EndsWith("_Shadow") ? 2f : 0f;
                V9Place(t.GetComponent<RectTransform>(), 898f + off, 28f + off, 128f, 44f);
                TextMeshProUGUI tmp = t.GetComponent<TextMeshProUGUI>();
                if (tmp != null)
                {
                    tmp.text = "0 / 20";
                    tmp.fontSize = 25;
                    tmp.enableAutoSizing = true;
                    tmp.fontSizeMin = 17;
                    tmp.fontSizeMax = 25;
                    tmp.alignment = TextAlignmentOptions.Center;
                    if (!cn.EndsWith("_Shadow")) tmp.color = Color.white;
                }
            }
            Transform track = objHud.Find("ObjProgressTrack");
            Transform fill = objHud.Find("ObjProgressFill");
            if (track != null) V9Place(track.GetComponent<RectTransform>(), 844f, 78f, 238f, 7f);
            if (fill != null)
            {
                V9Place(fill.GetComponent<RectTransform>(), 844f, 78f, 238f, 7f);
                Image fi = fill.GetComponent<Image>();
                Sprite objSp = V9Sprite("13_rakit_parts/v2_comic_obj_fill.png");
                if (fi != null && objSp != null) { fi.sprite = objSp; fi.type = Image.Type.Filled; fi.fillMethod = Image.FillMethod.Horizontal; }
            }
            changes++;
        }

        // Chip 3: TIME (amber Tactical Stopwatch chip at x=1110, y=18, w=234, h=76)
        Transform timerHud = hud.Find("HUD_TimerPill");
        if (timerHud != null)
        {
            Transform tbg = timerHud.Find("TimerPillBg");
            if (tbg != null)
            {
                Image ti = tbg.GetComponent<Image>();
                Sprite sp = V9Sprite("13_rakit_parts/v3_hud_chip_time.png");
                if (ti != null && sp != null) { ti.sprite = sp; ti.type = Image.Type.Simple; ti.color = Color.white; }
                V9Place(tbg.GetComponent<RectTransform>(), 1110f, 18f, 234f, 76f);
            }
            Transform clk = timerHud.Find("ClockIcon");
            if (clk != null) clk.gameObject.SetActive(false); // Stopwatch is cleanly baked on v3_hud_chip_time.png!
            foreach (string tn in new[] { "TimerTxt", "TimerTxt_Shadow" })
            {
                Transform t = timerHud.Find(tn);
                if (t == null) continue;
                float off = tn.EndsWith("_Shadow") ? 2f : 0f;
                V9Place(t.GetComponent<RectTransform>(), 1172f + off, 28f + off, 96f, 48f);
                TextMeshProUGUI tmp = t.GetComponent<TextMeshProUGUI>();
                if (tmp != null)
                {
                    tmp.text = "01:30";
                    tmp.fontSize = 25;
                    tmp.enableAutoSizing = true;
                    tmp.fontSizeMin = 17;
                    tmp.fontSizeMax = 25;
                    tmp.alignment = TextAlignmentOptions.Center;
                    if (!tn.EndsWith("_Shadow")) tmp.color = Color.white;
                }
            }
            changes++;
        }

        // Pull Boss Bar cleanly up to y=120 under unified wave ribbon
        Transform bossBar = hud.Find("HUD_BossBar");
        if (bossBar != null)
        {
            RectTransform brt = bossBar.GetComponent<RectTransform>();
            if (brt != null) brt.anchoredPosition = new Vector2(0f, 108f);
        }

        // 3) TOP-RIGHT UTILITY CLUSTER: Run Cash Loot + Audio Mute Comic Button + Crisp Crimson Pause Button
        V9DestroyChildIfExists(hud, "HUD_TopRightExtrasV2");
        GameObject topRight = V9Group("HUD_TopRightExtrasV2", hud);
        V9Img(topRight.transform, "LootBg", "13_rakit_parts/v2_comic_plate_dark.png", 1546f, 20f, 192f, 68f);
        Image cashIc = V9Img(topRight.transform, "LootCashIcon", "10_game_art_png/ic_money.png", 1554f, 24f, 56f, 52f);
        cashIc.preserveAspect = true;
        TextMeshProUGUI runCashTxt = V9TextBox(topRight.transform, "LootCashTxt", 1612f, 26f, 112f, 50f, "+$0", 24, new Color(0.45f, 0.95f, 0.41f, 1f), TextAlignmentOptions.MidlineRight, true, false);

        // Functional Audio Mute Comic Button
        GameObject muteGo = new GameObject("Btn_HudMuteV2", typeof(RectTransform), typeof(Image), typeof(Button));
        muteGo.transform.SetParent(topRight.transform, false);
        V9Place(muteGo.GetComponent<RectTransform>(), 1744f, 20f, 74f, 68f);
        Image muteBg = muteGo.GetComponent<Image>();
        muteBg.sprite = V9Sprite("13_rakit_parts/v2_comic_btn_dark.png");
        muteBg.raycastTarget = true;
        Button muteBtn = muteGo.GetComponent<Button>();
        muteBtn.targetGraphic = muteBg;
        if (uiManager != null) UnityEventTools.AddPersistentListener(muteBtn.onClick, uiManager.ToggleGameplayMute);
        Image muteIc = V9Img(muteGo.transform, "MuteIcon", "13_rakit_parts/v2_ic_mute_on.png", 16f, 14f, 38f, 38f);
        muteIc.preserveAspect = true;

        Transform pauseBtn = hud.Find("Btn_Pause");
        if (pauseBtn != null)
        {
            V9Place(pauseBtn.GetComponent<RectTransform>(), 1824f, 20f, 74f, 68f);
            Image pi = pauseBtn.GetComponent<Image>();
            Sprite pSp = V9Sprite("13_rakit_parts/v2_comic_btn_red.png");
            if (pi != null && pSp != null) { pi.sprite = pSp; pi.type = Image.Type.Simple; }
            Button pb = pauseBtn.GetComponent<Button>();
            if (pb != null) pb.transition = Selectable.Transition.ColorTint;
            Transform pIcon = pauseBtn.Find("Icon");
            if (pIcon != null) V9Place(pIcon.GetComponent<RectTransform>(), 20f, 15f, 32f, 32f);
        }

        // 4) BOTTOM-LEFT BOLD COMIC-ACTION V2 TACTICAL QUICK-SLOTS (100% OFF THE HERO'S ROAD!)
        void LayoutSupplySlot(string prefix, float sx, float sy, string slotSprite, string badgeSprite, string iconSpritePath, string headerLbl, string effectLbl, Color effectCol, bool darkHeaderAndBadge)
        {
            Transform btn = hud.Find($"Btn_{prefix}");
            Transform badge = hud.Find($"{prefix}Badge");
            Transform cnt = hud.Find($"{prefix}Count");
            Transform key = hud.Find($"{prefix}Key");
            float sw = 136f, sh = 130f;
            if (btn != null)
            {
                V9Place(btn.GetComponent<RectTransform>(), sx, sy, sw, sh);
                Image bi = btn.GetComponent<Image>();
                Sprite slotSp = V9Sprite(slotSprite);
                if (bi != null && slotSp != null) { bi.sprite = slotSp; bi.type = Image.Type.Simple; bi.color = Color.white; }
                Button bComp = btn.GetComponent<Button>();
                if (bComp != null) bComp.transition = Selectable.Transition.ColorTint;
                V9DestroyChildIfExists(btn, "TopAccentV2");
                V9DestroyChildIfExists(btn, "SlotHeaderLblV2");
                V9DestroyChildIfExists(btn, "SlotEffectLblV2");

                // Header label inside glossy slanted top ribbon
                V9TextBox(btn, "SlotHeaderLblV2", 12f, 5f, sw - 26f, 22f, headerLbl, 13,
                    darkHeaderAndBadge ? new Color(0.05f, 0.06f, 0.08f, 1f) : Color.white, TextAlignmentOptions.MidlineLeft, true, false);
                // Effect tag inside dark tactical footer bar (right of keycap)
                V9TextBox(btn, "SlotEffectLblV2", 42f, sh - 32f, sw - 54f, 22f, effectLbl, 13, effectCol, TextAlignmentOptions.MidlineRight, true, false);

                Transform ic = btn.Find("Icon");
                if (ic != null)
                {
                    V9Place(ic.GetComponent<RectTransform>(), (sw - 64f) * 0.5f - 2f, 32f, 64f, 62f);
                    Image ici = ic.GetComponent<Image>();
                    if (ici != null)
                    {
                        Sprite icSp = V9Sprite(iconSpritePath);
                        if (icSp != null) ici.sprite = icSp;
                        ici.preserveAspect = true;
                        ici.color = Color.white;
                    }
                }
            }
            if (badge != null)
            {
                V9Place(badge.GetComponent<RectTransform>(), sx + sw - 34f, sy - 8f, 40f, 40f);
                Image bdi = badge.GetComponent<Image>();
                Sprite bdSp = V9Sprite(badgeSprite);
                if (bdi != null && bdSp != null) { bdi.sprite = bdSp; bdi.type = Image.Type.Simple; bdi.color = Color.white; }
            }
            if (cnt != null)
            {
                V9Place(cnt.GetComponent<RectTransform>(), sx + sw - 34f, sy - 9f, 40f, 40f);
                TextMeshProUGUI ct = cnt.GetComponent<TextMeshProUGUI>();
                if (ct != null)
                {
                    ct.fontSize = 19;
                    ct.alignment = TextAlignmentOptions.Center;
                    ct.color = darkHeaderAndBadge ? new Color(0.05f, 0.06f, 0.08f, 1f) : Color.white;
                }
            }
            if (key != null) V9Place(key.GetComponent<RectTransform>(), sx + 10f, sy + sh - 34f, 28f, 26f);
        }
        LayoutSupplySlot("Medkit",  20f,  934f, "13_rakit_parts/v2_comic_quickslot_medkit.png", "13_rakit_parts/v2_comic_badge_count_red.png",  "13_shop_komponen/png/artitem_medkit_single.png",  "MEDKIT", "+25 HP", new Color(0.48f, 0.96f, 0.40f, 1f), false);
        LayoutSupplySlot("AmmoBox", 170f, 934f, "13_rakit_parts/v2_comic_quickslot_ammo.png",   "13_rakit_parts/v2_comic_badge_count_gold.png", "13_shop_komponen/png/artitem_ammobox_single.png", "AMMO",   "+30",    new Color(1.00f, 0.84f, 0.22f, 1f), true);

        // 4b) REDESIGNED OCTAGONAL [F] ULTIMATE SKILL BUTTON — exact match to approved reference!
        //     Spiky burst ring BEHIND crisp octagonal frame + exact octagonal inner backing (zero square corner bleed!)
        //     + top bordered black/red [READY 100%] pill + bottom centered yellow [F] keycap with thick ink outline!
        V9DestroyChildIfExists(hud, "HUD_UltimateSlotV4");
        GameObject ultSlot = V9Group("HUD_UltimateSlotV4", hud);
        float ux = 338f, uy = 918f, us = 116f;
        Sprite ultInnerSp = V9Sprite("22_ultimates_vfx/ui_ult_btn_inner.png");

        Image ultReadyRing = V9Img(ultSlot.transform, "UltReadyRing", "22_ultimates_vfx/ui_ult_ready_ring.png", ux - 42f, uy - 42f, us + 84f, us + 84f);
        ultReadyRing.preserveAspect = true;
        ultReadyRing.raycastTarget = false;

        GameObject ultBtnGo = new GameObject("Btn_UltimateF", typeof(RectTransform), typeof(Image), typeof(Button));
        ultBtnGo.transform.SetParent(ultSlot.transform, false);
        V9Place(ultBtnGo.GetComponent<RectTransform>(), ux, uy, us, us);
        Image ultBtnPlate = ultBtnGo.GetComponent<Image>();
        if (ultInnerSp != null) ultBtnPlate.sprite = ultInnerSp;
        ultBtnPlate.color = new Color(0.09f, 0.10f, 0.14f, 0.96f);
        ultBtnPlate.raycastTarget = true;
        Button ultBtn = ultBtnGo.GetComponent<Button>();
        ultBtn.targetGraphic = ultBtnPlate;
        UnityEventTools.AddPersistentListener(ultBtn.onClick, gameplayCtrl.TriggerUltimateFromHud);

        Image ultFillImg = V9ImgSp(ultBtnGo.transform, "UltChargeFill", ultInnerSp, 0f, 0f, us, us);
        ultFillImg.color = new Color(1f, 0.34f, 0.20f, 0.18f);
        ultFillImg.type = Image.Type.Filled;
        ultFillImg.fillMethod = Image.FillMethod.Vertical;
        ultFillImg.fillOrigin = (int)Image.OriginVertical.Bottom;
        ultFillImg.fillAmount = 1f;
        ultFillImg.raycastTarget = false;

        Image ultIconImg = V9Img(ultBtnGo.transform, "UltIcon", "22_ultimates_vfx/ult_fire_axe.png", 20f, 18f, us - 40f, us - 38f);
        ultIconImg.preserveAspect = true;
        ultIconImg.raycastTarget = false;

        Image ultFrameImg = V9Img(ultBtnGo.transform, "UltArmoredFrame", "22_ultimates_vfx/ui_ult_btn_frame.png", 0f, 0f, us, us);
        ultFrameImg.raycastTarget = false;

        // Top bordered pill: vivid crimson border + pitch-black box + bold "READY 100%"
        Image ultStatusBorder = V9ColorRect(ultSlot.transform, "UltStatusBorder", ux - 10f, uy - 24f, us + 20f, 26f, new Color(0.95f, 0.22f, 0.18f, 1f));
        ultStatusBorder.raycastTarget = false;
        Image ultStatusBg = V9ColorRect(ultStatusBorder.transform, "UltStatusPill", 3f, 3f, us + 14f, 20f, new Color(0.04f, 0.05f, 0.08f, 0.98f));
        ultStatusBg.raycastTarget = false;
        TextMeshProUGUI ultStatusTxt = V9TextBox(ultStatusBg.transform, "UltStatusTxt", 0f, 0f, us + 14f, 20f, "READY 100%", 13, new Color(1f, 0.30f, 0.24f, 1f), TextAlignmentOptions.Center, true, false);

        // Bottom centered [F] keycap with thick black ink outline directly beneath the octagon!
        Image ultKeyBorder = V9ColorRect(ultSlot.transform, "UltKeyFBorder", ux + us * 0.5f - 19f, uy + us - 3f, 38f, 34f, new Color(0.04f, 0.04f, 0.05f, 1f));
        ultKeyBorder.raycastTarget = false;
        Image ultKeyBg = V9ColorRect(ultKeyBorder.transform, "UltKeyF", 3f, 3f, 32f, 28f, new Color(1f, 0.84f, 0.20f, 1f));
        ultKeyBg.raycastTarget = false;
        V9TextBox(ultKeyBg.transform, "T", 0f, 0f, 32f, 28f, "F", 18, new Color(0.04f, 0.04f, 0.06f, 1f), TextAlignmentOptions.Center, true, false);

        // 4c) PERSONA 5 STYLE NON-BLOCKING COMIC CUT-IN BANNER (HUD_UltCutInV4 — activates 0.72s on [F]!)
        V9DestroyChildIfExists(hud, "HUD_UltCutInV4");
        GameObject cutGo = new GameObject("HUD_UltCutInV4", typeof(RectTransform), typeof(CanvasGroup));
        cutGo.transform.SetParent(hud, false);
        RectTransform cutRt = cutGo.GetComponent<RectTransform>();
        cutRt.anchorMin = new Vector2(0f, 1f);
        cutRt.anchorMax = new Vector2(0f, 1f);
        cutRt.pivot = new Vector2(0.5f, 0.5f);
        cutRt.sizeDelta = new Vector2(1120f, 240f);
        cutRt.anchoredPosition = new Vector2(960f, -310f);
        CanvasGroup cutCg = cutGo.GetComponent<CanvasGroup>();
        cutCg.blocksRaycasts = false;
        cutCg.interactable = false;

        Image cutBannerImg = V9Img(cutGo.transform, "CutInBannerBg", "22_ultimates_vfx/ui_cutin_banner.png", 0f, 10f, 1120f, 224f);
        cutBannerImg.raycastTarget = false;
        Image cutPortImg = V9Img(cutGo.transform, "CutInHeroPose", "22_ultimates_vfx/ult_pose_alekk.png", 110f, -24f, 260f, 275f);
        cutPortImg.preserveAspect = true;
        cutPortImg.raycastTarget = false;
        TextMeshProUGUI cutSubTxt = V9TextBox(cutGo.transform, "CutInSubTxt", 386f, 54f, 680f, 38f, "ALEKK // ULTIMATE ACTIVATED!", 22, new Color(1f, 0.85f, 0.25f, 1f), TextAlignmentOptions.MidlineLeft, true, false);
        cutSubTxt.fontStyle = FontStyles.Bold | FontStyles.Italic;
        cutSubTxt.rectTransform.localEulerAngles = new Vector3(0f, 0f, 3.2f);
        TextMeshProUGUI cutTitleTxt = V9TextBox(cutGo.transform, "CutInTitleTxt", 380f, 94f, 700f, 76f, "CRIMSON AXE STORM!", 54, Color.white, TextAlignmentOptions.MidlineLeft, true, false);
        cutTitleTxt.fontStyle = FontStyles.Bold | FontStyles.Italic;
        cutTitleTxt.outlineWidth = 0.26f;
        cutTitleTxt.outlineColor = Color.black;
        cutTitleTxt.rectTransform.localEulerAngles = new Vector3(0f, 0f, 3.2f);
        cutGo.SetActive(false);
        changes++;

        Transform ammoHl = hud.Find("HUD_AmmoBoxHighlight");
        if (ammoHl != null)
        {
            Transform gT = ammoHl.Find("HighlightGlow");
            Transform fT = ammoHl.Find("HighlightFrame");
            if (gT != null) V9Place(gT.GetComponent<RectTransform>(), 146f, 908f, 186f, 178f);
            if (fT != null) V9Place(fT.GetComponent<RectTransform>(), 162f, 926f, 152f, 144f);
        }

        // 5) BOTTOM-RIGHT COMPACT COMIC CONTROLS MICRO-STRIP (LEAVES ROAD 100% OPEN!)
        Transform hintBar = hud.Find("HUD_HintBar");
        if (hintBar != null)
        {
            V9DestroyChildIfExists(hintBar, "HintStripV2");
            // Hide oversized legacy WASD buttons in center road (keep Key_Click clickable if needed, restyled cleanly!)
            foreach (Transform ch in hintBar) ch.gameObject.SetActive(false);

            GameObject hs = V9Group("HintStripV2", hintBar);
            V9Img(hs.transform, "Bg", "13_rakit_parts/v2_comic_plate_dark.png", 1372f, 1000f, 530f, 52f);
            Image k1 = V9ColorRect(hs.transform, "K_WASD", 1390f, 1011f, 56f, 26f, new Color(0.24f, 0.27f, 0.34f, 1f));
            V9TextBox(k1.transform, "T", 0f, 0f, 56f, 26f, "WASD", 13, Color.white, TextAlignmentOptions.Center, true, false);
            V9TextBox(hs.transform, "L_Move", 1450f, 1011f, 56f, 26f, "MOVE", 14, Color.white, TextAlignmentOptions.MidlineLeft, true, false);

            Image k2 = V9ColorRect(hs.transform, "K_Click", 1512f, 1011f, 58f, 26f, new Color(0.86f, 0.14f, 0.18f, 1f));
            V9TextBox(k2.transform, "T", 0f, 0f, 58f, 26f, "CLICK", 13, Color.white, TextAlignmentOptions.Center, true, false);
            V9TextBox(hs.transform, "L_Shoot", 1574f, 1011f, 70f, 26f, "ATTACK", 14, Color.white, TextAlignmentOptions.MidlineLeft, true, false);

            Image k3 = V9ColorRect(hs.transform, "K_R", 1650f, 1011f, 28f, 26f, new Color(0.24f, 0.27f, 0.34f, 1f));
            V9TextBox(k3.transform, "T", 0f, 0f, 28f, 26f, "R", 13, Color.white, TextAlignmentOptions.Center, true, false);
            V9TextBox(hs.transform, "L_Rel", 1682f, 1011f, 76f, 26f, "RELOAD", 14, Color.white, TextAlignmentOptions.MidlineLeft, true, false);

            Image k4 = V9ColorRect(hs.transform, "K_F", 1766f, 1011f, 28f, 26f, new Color(1f, 0.84f, 0.20f, 1f));
            V9TextBox(k4.transform, "T", 0f, 0f, 28f, 26f, "F", 14, new Color(0.05f, 0.06f, 0.08f, 1f), TextAlignmentOptions.Center, true, false);
            V9TextBox(hs.transform, "L_Ult", 1798f, 1011f, 88f, 26f, "ULTIMATE", 14, new Color(1f, 0.86f, 0.22f, 1f), TextAlignmentOptions.MidlineLeft, true, false);
            changes++;
        }

        // Wire new HUD v3 references (incl. ALL 7 Hero portraits + LV badge + Wave chip!) onto OutbreakGameplayController & OutbreakUIManager
        var gSo = new SerializedObject(gameplayCtrl);
        gSo.FindProperty("hudHeroPortraitImage").objectReferenceValue = portraitImg;
        gSo.FindProperty("hudHeroNameText").objectReferenceValue = heroNameTxt;
        if (gSo.FindProperty("hudHeroLevelText") != null) gSo.FindProperty("hudHeroLevelText").objectReferenceValue = heroLevelTxt;
        if (gSo.FindProperty("hudWaveValueText") != null) gSo.FindProperty("hudWaveValueText").objectReferenceValue = hudWaveValueTxt;
        gSo.FindProperty("hudAmmoMaxText").objectReferenceValue = ammoMaxTxt;
        gSo.FindProperty("hudRunCashText").objectReferenceValue = runCashTxt;
        var pArr = gSo.FindProperty("hudHeroPortraits");
        if (pArr != null)
        {
            Sprite[] portraits = new Sprite[HeroSlotCutoutPaths.Length];
            for (int i = 0; i < HeroSlotCutoutPaths.Length; i++)
                portraits[i] = V9Sprite(HeroSlotCutoutPaths[i]);
            pArr.arraySize = portraits.Length;
            for (int i = 0; i < portraits.Length; i++)
                pArr.GetArrayElementAtIndex(i).objectReferenceValue = portraits[i];
        }

        // Wire ALL 27 Ultimate 2D Comic Sprites + Smooth ENERGY Bar + Redesigned [F] Button + Persona Cut-In Banner!
        if (gSo.FindProperty("hudEnergyBarFillImage") != null) gSo.FindProperty("hudEnergyBarFillImage").objectReferenceValue = hudEnergyFillImg;
        if (gSo.FindProperty("hudEnergyValueText") != null) gSo.FindProperty("hudEnergyValueText").objectReferenceValue = hudEnergyValueTxt;
        gSo.FindProperty("ultHudButton").objectReferenceValue = ultBtn;
        gSo.FindProperty("ultHudIconImage").objectReferenceValue = ultIconImg;
        gSo.FindProperty("ultHudReadyRingImage").objectReferenceValue = ultReadyRing;
        gSo.FindProperty("ultHudChargeFillImage").objectReferenceValue = ultFillImg;
        if (gSo.FindProperty("ultHudStatusBorderImage") != null) gSo.FindProperty("ultHudStatusBorderImage").objectReferenceValue = ultStatusBorder;
        gSo.FindProperty("ultHudStatusText").objectReferenceValue = ultStatusTxt;
        gSo.FindProperty("ultCutInRoot").objectReferenceValue = cutRt;
        gSo.FindProperty("ultCutInBannerImage").objectReferenceValue = cutBannerImg;
        gSo.FindProperty("ultCutInPortraitImage").objectReferenceValue = cutPortImg;
        gSo.FindProperty("ultCutInSubText").objectReferenceValue = cutSubTxt;
        gSo.FindProperty("ultCutInTitleText").objectReferenceValue = cutTitleTxt;

        var vb = gSo.FindProperty("ultimateVisuals");
        if (vb != null)
        {
            vb.FindPropertyRelative("FireAxe").objectReferenceValue       = V9Sprite("22_ultimates_vfx/ult_fire_axe.png");
            vb.FindPropertyRelative("CyberKatana").objectReferenceValue   = V9Sprite("22_ultimates_vfx/ult_cyber_katana.png");
            vb.FindPropertyRelative("BreachCharge").objectReferenceValue  = V9Sprite("22_ultimates_vfx/ult_breach_charge.png");
            vb.FindPropertyRelative("BioCanister").objectReferenceValue   = V9Sprite("22_ultimates_vfx/ult_bio_canister.png");
            vb.FindPropertyRelative("NapalmMissile").objectReferenceValue = V9Sprite("22_ultimates_vfx/ult_napalm_missile.png");
            vb.FindPropertyRelative("AxeVortex").objectReferenceValue     = V9Sprite("22_ultimates_vfx/vfx_axe_vortex.png");
            vb.FindPropertyRelative("KatanaSlash").objectReferenceValue   = V9Sprite("22_ultimates_vfx/vfx_katana_slash.png");
            vb.FindPropertyRelative("CrossSlash").objectReferenceValue    = V9Sprite("22_ultimates_vfx/vfx_cross_slash.png");
            vb.FindPropertyRelative("MuzzleFlash").objectReferenceValue   = V9Sprite("22_ultimates_vfx/vfx_muzzle_flash.png");
            vb.FindPropertyRelative("KineticHit").objectReferenceValue    = V9Sprite("22_ultimates_vfx/vfx_kinetic_hit.png");
            vb.FindPropertyRelative("SlamShockwave").objectReferenceValue = V9Sprite("22_ultimates_vfx/vfx_slam_shockwave.png");
            vb.FindPropertyRelative("ToxicSkull").objectReferenceValue    = V9Sprite("22_ultimates_vfx/vfx_toxic_skull.png");
            vb.FindPropertyRelative("NapalmBoom").objectReferenceValue    = V9Sprite("22_ultimates_vfx/vfx_napalm_boom.png");
            vb.FindPropertyRelative("RailgunBeam").objectReferenceValue   = V9Sprite("22_ultimates_vfx/vfx_railgun_beam.png");
            vb.FindPropertyRelative("RailgunRing").objectReferenceValue   = V9Sprite("22_ultimates_vfx/vfx_railgun_ring.png");
            vb.FindPropertyRelative("HexShield").objectReferenceValue     = V9Sprite("22_ultimates_vfx/vfx_hex_shield.png");
            vb.FindPropertyRelative("OverdriveAura").objectReferenceValue = V9Sprite("22_ultimates_vfx/vfx_overdrive_aura.png");
            vb.FindPropertyRelative("CutInBanner").objectReferenceValue   = V9Sprite("22_ultimates_vfx/ui_cutin_banner.png");
            vb.FindPropertyRelative("UltBtnFrame").objectReferenceValue   = V9Sprite("22_ultimates_vfx/ui_ult_btn_frame.png");
            vb.FindPropertyRelative("UltReadyRing").objectReferenceValue  = V9Sprite("22_ultimates_vfx/ui_ult_ready_ring.png");
            var poses = vb.FindPropertyRelative("HeroUltimatePoses");
            string[] posePaths =
            {
                "22_ultimates_vfx/ult_pose_alekk.png",
                "22_ultimates_vfx/ult_pose_erika.png",
                "22_ultimates_vfx/ult_pose_rex.png",
                "22_ultimates_vfx/ult_pose_vex.png",
                "22_ultimates_vfx/ult_pose_luna.png",
                "22_ultimates_vfx/ult_pose_nova.png",
                "22_ultimates_vfx/ult_pose_hank.png"
            };
            poses.arraySize = posePaths.Length;
            for (int i = 0; i < posePaths.Length; i++)
                poses.GetArrayElementAtIndex(i).objectReferenceValue = V9Sprite(posePaths[i]);
        }
        gSo.ApplyModifiedPropertiesWithoutUndo();

        if (uiManager != null)
        {
            var uSo = new SerializedObject(uiManager);
            uSo.FindProperty("hudMuteIconImage").objectReferenceValue = muteIc;
            uSo.FindProperty("hudMuteOnSprite").objectReferenceValue = V9Sprite("13_rakit_parts/v2_ic_mute_on.png");
            uSo.FindProperty("hudMuteOffSprite").objectReferenceValue = V9Sprite("13_rakit_parts/v2_ic_mute_off.png");
            uSo.ApplyModifiedPropertiesWithoutUndo();
        }

        return changes;
    }

    // Comic-Action UI v2 for ALL Remaining Screens & Popups:
    // 08_ShopScreen, 10_TopUpScreen, 12_PauseModal, 13_WinModal, 14_LoseModal, 15..22 Popups, and 19_MissionLoadingScreen hazard cleanup.
    private static int ApplyRemainingScreensComicV2(Transform root, OutbreakUIManager uiManager)
    {
        int changes = 0;

        Sprite spPanel = V9Sprite("13_rakit_parts/v2_comic_panel_dark.png");
        Sprite spRow = V9Sprite("13_rakit_parts/v2_comic_row_dark.png");
        Sprite spPlate = V9Sprite("13_rakit_parts/v2_comic_plate_dark.png");
        Sprite spHdrRed = V9Sprite("13_rakit_parts/v2_comic_header_red.png");
        Sprite spBtnGreen = V9Sprite("13_rakit_parts/v2_comic_btn_green.png");
        Sprite spBtnGreenHov = V9Sprite("13_rakit_parts/v2_comic_btn_green_hover.png");
        Sprite spBtnRed = V9Sprite("13_rakit_parts/v2_comic_btn_red.png");
        Sprite spBtnDark = V9Sprite("13_rakit_parts/v2_comic_btn_dark.png");
        Sprite spBtnGold = V9Sprite("13_rakit_parts/v2_comic_btn_gold.png");
        Sprite spIcDark = V9Sprite("13_rakit_parts/v2_comic_iconbtn_dark.png");
        Sprite spIcGreen = V9Sprite("13_rakit_parts/v2_comic_iconbtn_green.png");
        Sprite spIcGold = V9Sprite("13_rakit_parts/v2_comic_iconbtn_gold.png");
        Sprite spIcRed = V9Sprite("13_rakit_parts/v2_comic_iconbtn_red.png");
        Sprite spSwOn = V9Sprite("13_rakit_parts/v2_comic_switch_on.png");
        Sprite spSwOff = V9Sprite("13_rakit_parts/v2_comic_switch_off.png");
        Sprite spShopSel = V9Sprite("13_rakit_parts/v2_comic_shop_sel_border.png");
        Sprite spUnlockBanner = V9Sprite("13_rakit_parts/v2_comic_unlock_banner.png");
        Sprite spHpBg = V9Sprite("13_rakit_parts/v2_comic_hp_bg.png");
        Sprite spHpFill = V9Sprite("13_rakit_parts/v2_comic_hp_fill.png");
        Sprite spSfxOn = V9Sprite("13_rakit_parts/v2_ic_sfx_on.png");
        Sprite spSfxOff = V9Sprite("13_rakit_parts/v2_ic_sfx_off.png");
        Sprite spMusic = V9Sprite("13_rakit_parts/v2_ic_music.png");

        void SwapImg(Transform t, Sprite sp, bool keepFilled = false)
        {
            if (t == null || sp == null) return;
            Image img = t.GetComponent<Image>();
            if (img == null) return;
            Undo.RecordObject(img, UndoName);
            img.sprite = sp;
            if (!keepFilled) img.type = Image.Type.Simple;
            img.color = Color.white;
            changes++;
        }

        void RestyleBtn(Transform t, Sprite norm, Sprite hov = null)
        {
            if (t == null || norm == null) return;
            SwapImg(t, norm);
            Button b = t.GetComponent<Button>();
            if (b != null)
            {
                Undo.RecordObject(b, UndoName);
                if (hov != null)
                {
                    b.transition = Selectable.Transition.SpriteSwap;
                    b.spriteState = new SpriteState { highlightedSprite = hov, selectedSprite = hov, pressedSprite = norm, disabledSprite = spBtnDark ?? norm };
                }
                else
                {
                    b.transition = Selectable.Transition.ColorTint;
                }
            }
        }

        void CleanScreenChrome(Transform scr)
        {
            if (scr == null) return;
            Transform tabs = scr.Find("Tabs_Modular");
            if (tabs != null)
            {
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
            foreach (string sk in new[] { "BgSkullLeft", "BgSkullRight" })
            {
                Transform st = scr.Find(sk);
                if (st != null && st.gameObject.activeSelf)
                {
                    Undo.RecordObject(st.gameObject, UndoName);
                    st.gameObject.SetActive(false);
                    changes++;
                }
            }
        }

        void AddCardTopAccent(Transform card, Transform darkPanel, Color col)
        {
            if (card == null || darkPanel == null) return;
            V9DestroyChildIfExists(card, "TopAccentV2");
            RectTransform drt = darkPanel.GetComponent<RectTransform>();
            if (drt == null) return;
            // Place thin colored accent bar cleanly INSIDE the chamfered top rim of DarkPanel
            float left = drt.anchoredPosition.x - drt.sizeDelta.x * 0.5f + 20f;
            float top = -drt.anchoredPosition.y - drt.sizeDelta.y * 0.5f + 6f;
            float w = drt.sizeDelta.x - 46f;
            Image bar = V9ColorRect(card, "TopAccentV2", left, top, w, 5f, col);
            bar.transform.SetSiblingIndex(darkPanel.GetSiblingIndex() + 1);
        }

        // --- 1) 08_ShopScreen ---
        Transform shop = Find(root, "08_ShopScreen");
        if (shop != null)
        {
            CleanScreenChrome(shop);
            Transform grid = shop.Find("ShopGrid");
            if (grid != null)
            {
                Color[] cardAccents =
                {
                    new Color(0.91f, 0.21f, 0.24f, 1f), // MEDKIT x1
                    new Color(0.91f, 0.21f, 0.24f, 1f), // MEDKIT x3
                    new Color(0.91f, 0.21f, 0.24f, 1f), // MEDKIT x5
                    new Color(0.28f, 0.76f, 1.00f, 1f), // AMMO x1
                    new Color(0.28f, 0.76f, 1.00f, 1f), // AMMO x4
                    new Color(0.97f, 0.77f, 0.14f, 1f)  // REVIVE
                };
                int idx = 0;
                foreach (Transform card in grid)
                {
                    if (!card.name.StartsWith("ShopCard_")) continue;
                    // Normalize DarkPanel & SelectedBorder cleanly to canonical card bounds (eliminates old +24px panel overhang!)
                    float cx = 40f + (idx % 3) * (390f + 34f);
                    float cy = 250f + (idx / 3) * (330f + 30f);
                    Transform dp = card.Find("DarkPanel");
                    SwapImg(dp, spPanel);
                    if (dp != null) { Undo.RecordObject(dp, UndoName); V9Place(dp.GetComponent<RectTransform>(), cx - 2f, cy - 2f, 390f + 12f, 330f + 12f); }
                    V9DestroyChildIfExists(card, "TopAccentV2");
                    if (dp != null)
                    {
                        Image bar = V9ColorRect(card, "TopAccentV2", cx + 24f, cy + 4f, 390f - 48f, 5f, cardAccents[Mathf.Clamp(idx, 0, cardAccents.Length - 1)]);
                        bar.transform.SetSiblingIndex(dp.GetSiblingIndex() + 1);
                    }
                    Transform selB = card.Find("SelectedBorder");
                    SwapImg(selB, spShopSel);
                    if (selB != null) { Undo.RecordObject(selB, UndoName); V9Place(selB.GetComponent<RectTransform>(), cx - 5f, cy - 5f, 390f + 8f, 330f + 8f); }
                    RestyleBtn(card.Find("Btn_Price"), idx < 2 || idx == 3 ? spBtnGreen : spBtnDark, spBtnGreenHov);

                    Transform tagT = card.Find("TagBadge");
                    if (tagT != null)
                    {
                        bool redTag = idx == 2 || idx == 5;
                        RestyleBtn(tagT, redTag ? spBtnRed : spBtnGold);
                    }
                    idx++;
                }
            }

            Transform det = shop.Find("ShopDetailPanel");
            if (det != null)
            {
                Transform detDp = det.Find("DarkPanel");
                SwapImg(detDp, spPanel);
                if (detDp != null) { Undo.RecordObject(detDp, UndoName); V9Place(detDp.GetComponent<RectTransform>(), 1326f, 246f, 566f, 706f); }
                SwapImg(det.Find("DetailHead"), spHdrRed);
                SwapImg(det.Find("Row_EFFECT"), spRow);
                Transform rowOwned = det.Find("Row_OWNED");
                SwapImg(rowOwned, spRow);
                if (rowOwned != null)
                {
                    V9DestroyChildIfExists(rowOwned, "OwnedBagIconV4");
                    Image ownIc = V9Img(rowOwned, "OwnedBagIconV4", "06_icons_ui/png/icon_lobby_shop_pack.png", 14f, 11f, 32f, 32f);
                    if (ownIc != null) ownIc.preserveAspect = true;
                }
                SwapImg(det.Find("QtyBox"), spPlate);
                RestyleBtn(det.Find("Btn_QtyMinus"), spIcDark);
                RestyleBtn(det.Find("Btn_QtyPlus"), spIcGreen);
                RestyleBtn(det.Find("Btn_BUY_Detail"), spBtnGreen, spBtnGreenHov);
            }

            if (uiManager != null && spBtnGreen != null && spBtnDark != null)
            {
                var uSo = new SerializedObject(uiManager);
                var gProp = uSo.FindProperty("shopGreenBtnSprite");
                var dProp = uSo.FindProperty("shopDarkBtnSprite");
                if (gProp != null) gProp.objectReferenceValue = spBtnGreen;
                if (dProp != null) dProp.objectReferenceValue = spBtnDark;
                var cardsArr = uSo.FindProperty("shopCards");
                if (cardsArr != null && cardsArr.isArray)
                {
                    for (int i = 0; i < cardsArr.arraySize; i++)
                    {
                        var el = cardsArr.GetArrayElementAtIndex(i);
                        var cg = el.FindPropertyRelative("greenBtnSprite");
                        var cd = el.FindPropertyRelative("darkBtnSprite");
                        if (cg != null) cg.objectReferenceValue = spBtnGreen;
                        if (cd != null) cd.objectReferenceValue = spBtnDark;
                    }
                }
                uSo.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        // --- 2) 10_TopUpScreen ---
        Transform topUp = Find(root, "10_TopUpScreen");
        if (topUp != null)
        {
            CleanScreenChrome(topUp);
            Transform grid = topUp.Find("PackGrid");
            if (grid != null)
            {
                Color[] packAccents =
                {
                    new Color(0.45f, 0.84f, 0.22f, 1f),
                    new Color(0.45f, 0.84f, 0.22f, 1f),
                    new Color(0.97f, 0.77f, 0.14f, 1f),
                    new Color(0.97f, 0.77f, 0.14f, 1f),
                    new Color(0.91f, 0.21f, 0.24f, 1f),
                    new Color(0.70f, 0.40f, 0.95f, 1f)
                };
                int idx = 0;
                foreach (Transform card in grid)
                {
                    if (!card.name.StartsWith("Pack_")) continue;
                    float cx = 136f + (idx % 3) * (520f + 44f);
                    float cy = 248f + (idx / 3) * (290f + 24f);
                    Transform dp = card.Find("DarkPanel");
                    SwapImg(dp, spPanel);
                    if (dp != null) { Undo.RecordObject(dp, UndoName); V9Place(dp.GetComponent<RectTransform>(), cx - 2f, cy - 2f, 520f + 12f, 290f + 12f); }
                    V9DestroyChildIfExists(card, "TopAccentV2");
                    if (dp != null)
                    {
                        Image bar = V9ColorRect(card, "TopAccentV2", cx + 26f, cy + 4f, 520f - 52f, 5f, packAccents[Mathf.Clamp(idx, 0, packAccents.Length - 1)]);
                        bar.transform.SetSiblingIndex(dp.GetSiblingIndex() + 1);
                    }
                    RestyleBtn(card.Find("Btn_BuyPrice"), spBtnGreen, spBtnGreenHov);
                    RestyleBtn(card.Find("BonusBadge"), spBtnGreen);
                    Transform tagT = card.Find("TagBadge");
                    if (tagT != null)
                    {
                        bool best = card.name == "Pack_5000";
                        RestyleBtn(tagT, best ? spBtnRed : spBtnGold);
                    }
                    idx++;
                }
            }
            RestyleBtn(topUp.Find("Btn_QRIS"), spPlate);
            RestyleBtn(topUp.Find("Btn_EWALLET"), spPlate);
            RestyleBtn(topUp.Find("Btn_BANK"), spPlate);
        }

        // --- 3) 12_PauseModal ---
        Transform pause = Find(root, "12_PauseModal");
        if (pause != null)
        {
            SwapImg(pause.Find("AudioIcon_SOUND"), spSfxOn);
            SwapImg(pause.Find("AudioIcon_MUSIC"), spMusic);
            foreach (string swName in new[] { "PauseSwitch_SOUND", "PauseSwitch_MUSIC" })
            {
                Transform swT = pause.Find(swName);
                if (swT == null) continue;
                SwapImg(swT, spSwOn);
                OutbreakSwitch osw = swT.GetComponent<OutbreakSwitch>();
                if (osw != null && spSwOn != null && spSwOff != null)
                {
                    var swSo = new SerializedObject(osw);
                    var onP = swSo.FindProperty("spriteOn");
                    var offP = swSo.FindProperty("spriteOff");
                    if (onP != null) onP.objectReferenceValue = spSwOn;
                    if (offP != null) offP.objectReferenceValue = spSwOff;
                    swSo.ApplyModifiedPropertiesWithoutUndo();
                }
            }
            RestyleBtn(pause.Find("Btn_HOME"), spIcDark);
            RestyleBtn(pause.Find("Btn_RESTART"), spIcGold);
            RestyleBtn(pause.Find("Btn_RESUME"), spIcGreen);

            if (uiManager != null && spSfxOn != null && spSfxOff != null)
            {
                var uSo = new SerializedObject(uiManager);
                var sOn = uSo.FindProperty("soundOnChipSprite");
                var sOff = uSo.FindProperty("soundOffChipSprite");
                if (sOn != null) sOn.objectReferenceValue = spSfxOn;
                if (sOff != null) sOff.objectReferenceValue = spSfxOff;
                uSo.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        // --- 4) 13_WinModal ---
        Transform win = Find(root, "13_WinModal");
        if (win != null)
        {
            SwapImg(win.Find("Chip_TIME"), spRow);
            SwapImg(win.Find("Chip_HP LEFT"), spRow);
            SwapImg(win.Find("Chip_KILLS"), spRow);
            SwapImg(win.Find("RewardBox"), spPlate);

            // Replace yellow/black hazard UnlockBanner with clean Comic-Action v2 electric-blue ribbon!
            Transform uBanner = win.Find("UnlockBanner");
            if (uBanner != null)
            {
                SwapImg(uBanner.Find("BannerStripes"), spUnlockBanner);
                Transform cov = uBanner.Find("BannerCover");
                if (cov != null && cov.gameObject.activeSelf)
                {
                    Undo.RecordObject(cov.gameObject, UndoName);
                    cov.gameObject.SetActive(false);
                    changes++;
                }
                Transform bTxtT = uBanner.Find("BannerText");
                if (bTxtT != null)
                {
                    TextMeshProUGUI tmp = bTxtT.GetComponent<TextMeshProUGUI>();
                    if (tmp != null) { Undo.RecordObject(tmp, UndoName); tmp.color = Color.white; changes++; }
                }
            }

            RestyleBtn(win.Find("Btn_HOME"), spIcDark);
            RestyleBtn(win.Find("Btn_RETRY"), spIcDark);
            RestyleBtn(win.Find("Btn_NEXT"), spIcGreen);
        }

        // --- 5) 14_LoseModal ---
        Transform lose = Find(root, "14_LoseModal");
        if (lose != null)
        {
            SwapImg(lose.Find("ReasonBox"), spPlate);
            SwapImg(lose.Find("ObjChip"), spRow);
            SwapImg(lose.Find("TipBox"), spRow);
            RestyleBtn(lose.Find("Badge_TIP"), spBtnGold);
            SwapImg(lose.Find("ProgressEmpty"), spHpBg);
            SwapImg(lose.Find("ProgressFill"), spHpFill, true);
            RestyleBtn(lose.Find("Btn_HOME"), spIcDark);
            RestyleBtn(lose.Find("Btn_SHOP"), spIcGold);
            RestyleBtn(lose.Find("Btn_RETRY"), spIcRed);
        }

        // --- 6) 15..22 Confirmation Popups ---
        var dialogButtons = new (string popup, string btn, string style)[]
        {
            ("15_ConfirmBuyPopup", "Btn_CANCEL", "dark"),
            ("15_ConfirmBuyPopup", "Btn_BUY", "green"),
            ("16_NotEnoughCashPopup", "Btn_CANCEL", "dark"),
            ("16_NotEnoughCashPopup", "Btn_TOP_UP", "green"),
            ("17_PurchaseSuccessPopup", "Btn_OK", "green"),
            ("18_ConfirmQuitPopup", "Btn_STAY", "dark"),
            ("18_ConfirmQuitPopup", "Btn_LEAVE", "red"),
            ("20_UnlockSuccessPopup", "Btn_LATER", "dark"),
            ("20_UnlockSuccessPopup", "Btn_EQUIP", "green"),
            ("21_RevivePopup", "Btn_GIVE_UP", "dark"),
            ("21_RevivePopup", "Btn_REVIVE", "green"),
            ("22_QuitGamePopup", "Btn_STAY", "dark"),
            ("22_QuitGamePopup", "Btn_QUIT", "red")
        };
        foreach (var db in dialogButtons)
        {
            Transform pop = Find(root, db.popup);
            if (pop == null) continue;
            Transform btn = pop.Find(db.btn);
            if (db.style == "green") RestyleBtn(btn, spBtnGreen, spBtnGreenHov);
            else if (db.style == "red") RestyleBtn(btn, spBtnRed);
            else RestyleBtn(btn, spBtnDark);
        }

        // --- 7) 03_HeroesScreen & 04_GunsScreen: remove remaining yellow/black hazard strip ---
        CleanScreenChrome(Find(root, "03_HeroesScreen"));
        CleanScreenChrome(Find(root, "04_GunsScreen"));

        // --- 8) 19_MissionLoadingScreen: Full Comic-Action v2 Tactical Briefing Redesign! ---
        Transform mLoad = Find(root, "19_MissionLoadingScreen");
        if (mLoad != null)
        {
            foreach (string hz in new[] { "HazardTop", "HazardBottom" })
            {
                Transform ht = mLoad.Find(hz);
                if (ht != null && ht.gameObject.activeSelf)
                {
                    Undo.RecordObject(ht.gameObject, UndoName);
                    ht.gameObject.SetActive(false);
                    changes++;
                }
            }

            // Sleek crimson top & bottom frame accents (zero hazard stripes)
            V9DestroyChildIfExists(mLoad, "ComicFrameAccentsV2");
            GameObject accents = V9Group("ComicFrameAccentsV2", mLoad);
            V9ColorRect(accents.transform, "TopLine", 0f, 0f, 1920f, 6f, new Color(0.88f, 0.14f, 0.19f, 1f));
            V9ColorRect(accents.transform, "BotLine", 0f, 1074f, 1920f, 6f, new Color(0.88f, 0.14f, 0.19f, 1f));

            // Add bold dark-comic Tactical Briefing Panel behind MissionInfo right column!
            Transform mInfo = mLoad.Find("MissionInfo");
            if (mInfo != null)
            {
                V9DestroyChildIfExists(mInfo, "BriefingPanelV2");
                GameObject bp = V9Group("BriefingPanelV2", mInfo);
                bp.transform.SetAsFirstSibling();
                V9Img(bp.transform, "Bg", "13_rakit_parts/v2_comic_panel_dark.png", 1054f, 54f, 846f, 748f);
                V9ColorRect(bp.transform, "TopRedAccent", 1072f, 60f, 804f, 5f, new Color(0.90f, 0.16f, 0.21f, 1f));

                // Restyle HERO & GUN tags on loadout tiles to Comic-Action v2 buttons
                RestyleBtn(mInfo.Find("HeroTileTag"), spBtnRed);
                RestyleBtn(mInfo.Find("GunTileTag"), spBtnGold);
                Transform hTagT = mInfo.Find("HeroTileTag");
                if (hTagT != null)
                {
                    foreach (var tmp in hTagT.GetComponentsInChildren<TextMeshProUGUI>(true))
                        tmp.color = Color.white;
                }
            }

            // Add dedicated 1:1 non-stretched Deploy Dock behind bottom DEPLOYING bar & TIP strip!
            V9DestroyChildIfExists(mLoad, "DeployDockBgV2");
            V9DestroyChildIfExists(mLoad, "DeployBarSegments");
            Transform deployBarT = mLoad.Find("DeployBarEmpty");
            if (deployBarT != null)
            {
                Sprite spDock = V9Sprite("13_rakit_parts/v2_comic_deploy_dock.png") ?? spPanel;
                Image dock = V9ImgSp(mLoad, "DeployDockBgV2", spDock, 34f, 874f, 1852f, 188f);
                dock.color = new Color(1f, 1f, 1f, 0.96f);
                dock.transform.SetSiblingIndex(deployBarT.GetSiblingIndex());

                // Hide legacy stretched-fill bar & replace with 28 discrete slanted battery cells
                // aligned 1:1 with the 28 cavities of loading_deploy_bar_empty.png (matching 01_LoadingScreen!)
                Transform legacyFillT = mLoad.Find("DeployBarFull");
                if (legacyFillT != null)
                {
                    Undo.RecordObject(legacyFillT.gameObject, UndoName);
                    legacyFillT.gameObject.SetActive(false);
                }

                Sprite spSegRed = V9Sprite("13_rakit_parts/v2_deploy_seg_red.png");
                Sprite spSegHead = V9Sprite("13_rakit_parts/v2_deploy_seg_head.png");
                GameObject segsGroup = V9Group("DeployBarSegments", mLoad);
                segsGroup.transform.SetSiblingIndex(deployBarT.GetSiblingIndex() + 1);

                const int segCount = 28;
                const float barLeft = 334f; // DeployBarEmpty x = 340 - 6
                const float barTop = 894f;  // DeployBarEmpty y = 900 - 6
                const float firstCellX = barLeft + 26f;
                const float cellY = barTop + 21f;
                const float cellStep = 1271f / 27f; // 47.074074px exact cavity pitch
                var segImgs = new Image[segCount];
                for (int i = 0; i < segCount; i++)
                {
                    float sx = firstCellX + i * cellStep;
                    Image seg = V9ImgSp(segsGroup.transform, $"Seg_{i:00}", spSegRed, sx, cellY, 48f, 40f);
                    seg.enabled = false;
                    segImgs[i] = seg;
                }

                var mLoader = mLoad.GetComponent<OutbreakMissionLoadingScreen>();
                if (mLoader != null)
                {
                    Undo.RecordObject(mLoader, UndoName);
                    mLoader.SetupSegments(segImgs, spSegRed, spSegHead);
                    EditorUtility.SetDirty(mLoader);
                }

                // Keep DEPLOYING..., percent, tip strip, and version comfortably INSIDE the crisp dock margins!
                void SetTextLeftX(string childName, float x)
                {
                    Transform t = mLoad.Find(childName);
                    if (t == null) return;
                    RectTransform rt = t.GetComponent<RectTransform>();
                    Undo.RecordObject(rt, UndoName);
                    rt.anchoredPosition = new Vector2(x + rt.sizeDelta.x * 0.5f, rt.anchoredPosition.y);
                }
                void SetTextRightX(string childName, float x)
                {
                    Transform t = mLoad.Find(childName);
                    if (t == null) return;
                    RectTransform rt = t.GetComponent<RectTransform>();
                    Undo.RecordObject(rt, UndoName);
                    rt.anchoredPosition = new Vector2(x - rt.sizeDelta.x * 0.5f, rt.anchoredPosition.y);
                }

                SetTextLeftX("DeployingText_Shadow", 73f);
                SetTextLeftX("DeployingText", 70f);
                SetTextLeftX("DeployingDots_Shadow", 279f);
                SetTextLeftX("DeployingDots", 276f);
                SetTextRightX("DeployPercent_Shadow", 1851f);
                SetTextRightX("DeployPercent", 1848f);
                SetTextRightX("VersionText", 1848f);

                Transform tipStripT = mLoad.Find("TipStrip");
                if (tipStripT != null) V9Place(tipStripT.GetComponent<RectTransform>(), 66f, 980f, 776f, 70f);
                Transform tipKeyT = mLoad.Find("TipKeycap");
                if (tipKeyT != null) V9Place(tipKeyT.GetComponent<RectTransform>(), 173f, 991f, 46f, 46f);
                SetTextLeftX("TipText", 232f);
            }
            changes++;
        }

        return changes;
    }

    // Upgrades 23_TutorialOverlay into the full Comic-Action v2 3-Mode Onboarding system:
    //   1) WelcomePopup (2 clear choices: START TUTORIAL / SKIP TUTORIAL)
    //   2) TrainingHudPanel (non-blocking live Combat Training banner + progress bar + SKIP button)
    //   3) SpotlightTourPanel (3-step Comic Spotlight Tour over the Lobby with bouncing arrow)
    private static int ApplyTutorialOnboardingV2(Transform root, OutbreakUIManager uiManager)
    {
        Transform tutRoot = Find(root, "23_TutorialOverlay");
        if (tutRoot == null) return 0;

        OutbreakTutorialOverlay overlay = tutRoot.GetComponent<OutbreakTutorialOverlay>();
        if (overlay == null) overlay = tutRoot.gameObject.AddComponent<OutbreakTutorialOverlay>();

        // Ensure 23_TutorialOverlay sits ABOVE every screen and popup (just below 24_Toast)
        Transform toastT = Find(root, "24_Toast");
        if (toastT != null) tutRoot.SetSiblingIndex(Mathf.Max(0, toastT.GetSiblingIndex() - 1));
        else tutRoot.SetAsLastSibling();

        // Clear legacy kit-6 children idempotently
        for (int i = tutRoot.childCount - 1; i >= 0; i--)
            Object.DestroyImmediate(tutRoot.GetChild(i).gameObject);

        Sprite spPanel = V9Sprite("13_rakit_parts/v2_comic_panel_dark.png");
        Sprite spBtnDark = V9Sprite("13_rakit_parts/v2_comic_btn_dark.png");
        Sprite spCircle = V9Sprite("13_rakit_parts/circle_tint.png");

        // Ensure all Cinematic Cut-In 2D vector sprites are imported cleanly at 1:1 uncompressed quality
        string[] cutInSprites =
        {
            "16_popups/png/tut_cutin_dimmer.png",
            "16_popups/png/tut_cutin_top_pill.png",
            "16_popups/png/tut_cutin_back_red.png",
            "16_popups/png/tut_cutin_body_dark.png",
            "16_popups/png/tut_cutin_wedge_mask.png",
            "16_popups/png/tut_cutin_wedge_border.png",
            "16_popups/png/tut_cutin_stripes_tile.png",
            "16_popups/png/tut_cutin_burst_rays.png",
            "16_popups/png/tut_cutin_nameplate.png",
            "16_popups/png/tut_cutin_badge_red.png",
            "16_popups/png/tut_cutin_kbox.png",
            "16_popups/png/tut_cutin_kcap.png",
            "16_popups/png/tut_cutin_btn_skip.png",
            "16_popups/png/tut_cutin_btn_skip_hover.png",
            "16_popups/png/tut_cutin_btn_start.png",
            "16_popups/png/tut_cutin_btn_start_hover.png",
            "16_popups/png/tut_tour_callout_bg.png",
            "16_popups/png/tut_tour_wedge_mask.png",
            "16_popups/png/tut_tour_wedge_border.png"
        };
        foreach (string rel in cutInSprites)
        {
            var imp = AssetImporter.GetAtPath(KitPath + rel) as TextureImporter;
            if (imp == null) continue;
            bool wantRepeat = rel.EndsWith("tut_cutin_stripes_tile.png");
            TextureWrapMode targetWrap = wantRepeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            if (imp.textureType != TextureImporterType.Sprite
                || imp.spriteImportMode != SpriteImportMode.Single
                || !imp.alphaIsTransparency
                || imp.mipmapEnabled
                || imp.wrapMode != targetWrap
                || imp.npotScale != TextureImporterNPOTScale.None
                || imp.textureCompression != TextureImporterCompression.Uncompressed)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Single;
                imp.alphaIsTransparency = true;
                imp.mipmapEnabled = false;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.wrapMode = targetWrap;
                imp.textureCompression = TextureImporterCompression.Uncompressed;
                imp.SaveAndReimport();
            }
        }

        Sprite spDimmer      = V9Sprite("16_popups/png/tut_cutin_dimmer.png");
        Sprite spTopPill     = V9Sprite("16_popups/png/tut_cutin_top_pill.png");
        Sprite spBackRed     = V9Sprite("16_popups/png/tut_cutin_back_red.png");
        Sprite spBodyDark    = V9Sprite("16_popups/png/tut_cutin_body_dark.png");
        Sprite spWedgeMask   = V9Sprite("16_popups/png/tut_cutin_wedge_mask.png");
        Sprite spWedgeBorder = V9Sprite("16_popups/png/tut_cutin_wedge_border.png");
        Texture2D texStripes = AssetDatabase.LoadAssetAtPath<Texture2D>(KitPath + "16_popups/png/tut_cutin_stripes_tile.png");
        Sprite spBurstRays   = V9Sprite("16_popups/png/tut_cutin_burst_rays.png");
        Sprite spNameplate   = V9Sprite("16_popups/png/tut_cutin_nameplate.png");
        Sprite spBadgeRed    = V9Sprite("16_popups/png/tut_cutin_badge_red.png");
        Sprite spKBox        = V9Sprite("16_popups/png/tut_cutin_kbox.png");
        Sprite spKCap        = V9Sprite("16_popups/png/tut_cutin_kcap.png");
        Sprite spSkip        = V9Sprite("16_popups/png/tut_cutin_btn_skip.png");
        Sprite spSkipHov     = V9Sprite("16_popups/png/tut_cutin_btn_skip_hover.png");
        Sprite spStart       = V9Sprite("16_popups/png/tut_cutin_btn_start.png");
        Sprite spStartHov    = V9Sprite("16_popups/png/tut_cutin_btn_start_hover.png");
        Sprite spTourBg      = V9Sprite("16_popups/png/tut_tour_callout_bg.png");
        Sprite spTourMask    = V9Sprite("16_popups/png/tut_tour_wedge_mask.png");
        Sprite spTourBorder  = V9Sprite("16_popups/png/tut_tour_wedge_border.png");

        Color colInk  = new Color(0.043f, 0.051f, 0.071f, 1f);
        Color colGold = new Color(1f, 0.824f, 0.102f, 1f);
        Color colRed  = new Color(0.90f, 0.13f, 0.18f, 1f);
        Color colSoft = new Color(0.82f, 0.85f, 0.90f, 1f);
        Color colMeta = new Color(0.60f, 0.64f, 0.71f, 1f);

        GameObject MakeComicBtn(Transform p, string name, float x, float y, float w, float h, Sprite sp, Sprite hov, UnityAction act)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(p, false);
            V9Place(go.GetComponent<RectTransform>(), x, y, w, h);
            Image img = go.GetComponent<Image>();
            img.sprite = sp;
            img.raycastTarget = true;
            Button btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            if (hov != null)
            {
                btn.transition = Selectable.Transition.SpriteSwap;
                btn.spriteState = new SpriteState { highlightedSprite = hov, selectedSprite = hov, pressedSprite = sp, disabledSprite = spSkip ?? sp };
            }
            if (act != null) UnityEventTools.AddPersistentListener(btn.onClick, act);
            return go;
        }

        // =========================================================================
        // 1) WELCOME CINEMATIC COMIC CUT-IN (Persona 5 / Metal Slug full-width strip
        //    with LIVE animated crimson comic backdrop behind ALEKK!)
        // =========================================================================
        GameObject welcomePanel = V9Group("WelcomePanel", tutRoot);
        Image wDim = V9ImgSp(welcomePanel.transform, "Dimmer", spDimmer, 0f, 0f, 1920f, 1080f);
        wDim.raycastTarget = true;

        // Top floating skewed briefing pill with live pulsing red dot
        GameObject topPillObj = new GameObject("TopBriefingPill", typeof(RectTransform));
        topPillObj.transform.SetParent(welcomePanel.transform, false);
        RectTransform topPillRt = topPillObj.GetComponent<RectTransform>();
        V9Place(topPillRt, 690f, 104f, 540f, 62f);
        V9ImgSp(topPillObj.transform, "PillBg", spTopPill, 0f, 0f, 540f, 62f);
        Image topDotImg = V9ImgSp(topPillObj.transform, "PillDot", spCircle, 58f, 21f, 14f, 14f);
        topDotImg.color = colRed;
        TextMeshProUGUI topPillTxt = V9TextBox(topPillObj.transform, "PillTxt", 80f, 10f, 430f, 36f, "FIRST-TIME SURVIVOR BRIEFING", 17, colGold, TextAlignmentOptions.Center, true, false);
        topPillTxt.enableAutoSizing = true; topPillTxt.fontSizeMin = 12; topPillTxt.fontSizeMax = 17;

        // Lower full-width Cinematic Cut-In Strip container (animated slide-in)
        GameObject cutInObj = new GameObject("CutInGroup", typeof(RectTransform));
        cutInObj.transform.SetParent(welcomePanel.transform, false);
        RectTransform cutInRt = cutInObj.GetComponent<RectTransform>();
        V9Place(cutInRt, 0f, 612f, 1920f, 408f);

        V9ImgSp(cutInObj.transform, "RedSlashBack", spBackRed, 0f, 6f, 1920f, 396f);
        V9ImgSp(cutInObj.transform, "DarkMainStrip", spBodyDark, 0f, 40f, 1920f, 328f);

        // Angled Left Crimson Wedge with Unity Alpha Mask -> clips LIVE 60 FPS animated layers!
        GameObject wedgeObj = new GameObject("WedgeMask", typeof(RectTransform), typeof(Image), typeof(Mask));
        wedgeObj.transform.SetParent(cutInObj.transform, false);
        V9Place(wedgeObj.GetComponent<RectTransform>(), 0f, 46f, 580f, 316f);
        Image wedgeMaskImg = wedgeObj.GetComponent<Image>();
        wedgeMaskImg.sprite = spWedgeMask;
        wedgeMaskImg.color = new Color(0.76f, 0.10f, 0.14f, 1f);
        wedgeMaskImg.raycastTarget = false;
        wedgeObj.GetComponent<Mask>().showMaskGraphic = true;

        // Animated Layer A: Seamless scrolling diagonal crimson comic stripes (RawImage)
        GameObject stripesObj = new GameObject("StripesScroll", typeof(RectTransform), typeof(RawImage));
        stripesObj.transform.SetParent(wedgeObj.transform, false);
        V9Place(stripesObj.GetComponent<RectTransform>(), -16f, -16f, 612f, 348f);
        RawImage stripesRaw = stripesObj.GetComponent<RawImage>();
        stripesRaw.texture = texStripes;
        stripesRaw.uvRect = new Rect(0f, 0f, 3.0f, 1.75f);
        stripesRaw.raycastTarget = false;

        // Animated Layer B: Rotating crisp flat comic sunburst rays behind ALEKK
        Image burstImg = V9ImgSp(wedgeObj.transform, "BurstRays", spBurstRays, -48f, -158f, 640f, 640f);
        burstImg.color = new Color(1f, 0.92f, 0.85f, 0.36f);
        RectTransform burstRt = burstImg.rectTransform;

        // Animated Layer C: 4 zipping diagonal comic action speed streaks
        var streakRts = new RectTransform[4];
        var streakImgs = new Image[4];
        float[] stX = { 90f, 240f, 380f, 160f };
        float[] stY = { 58f, 134f, 212f, 266f };
        float[] stW = { 210f, 165f, 225f, 150f };
        float[] stH = { 12f, 8f, 11f, 7f };
        for (int i = 0; i < 4; i++)
        {
            Image si = V9ColorRect(wedgeObj.transform, $"SpeedStreak_{i}", stX[i], stY[i], stW[i], stH[i],
                (i % 2 == 0) ? new Color(1f, 0.82f, 0.14f, 0.40f) : new Color(1f, 0.95f, 0.92f, 0.28f));
            si.rectTransform.localEulerAngles = new Vector3(0f, 0f, 26.5f);
            streakRts[i] = si.rectTransform;
            streakImgs[i] = si;
        }

        // Animated Layer D: 10 rising crisp flat comic diamond sparks/embers
        var emberRts = new RectTransform[10];
        var emberImgs = new Image[10];
        for (int i = 0; i < 10; i++)
        {
            float ex = 38f + ((i * 113f) % 420f);
            float ey = 26f + ((i * 71f) % 264f);
            float sz = (i % 3 == 0) ? 14f : ((i % 2 == 0) ? 11f : 9f);
            Color ec = (i % 3 == 0) ? new Color(1f, 0.85f, 0.16f, 0.86f) : new Color(1f, 0.48f, 0.18f, 0.78f);
            Image ei = V9ColorRect(wedgeObj.transform, $"ComicSpark_{i}", ex, ey, sz, sz, ec);
            ei.rectTransform.localEulerAngles = new Vector3(0f, 0f, 45f);
            emberRts[i] = ei.rectTransform;
            emberImgs[i] = ei;
        }

        // Angled Yellow & Black Comic Divider right along wedge edge
        V9ImgSp(cutInObj.transform, "WedgeGoldDivider", spWedgeBorder, 464f, 36f, 120f, 336f);

        // Giant REAL ALEKK Cutout breaking high above the strip + crisp comic hard shadow
        Image heroShadow = V9Img(cutInObj.transform, "AlekkShadow", "10_game_art_png/hero_cutout_alekk.png", 68f, -158f, 468f, 556f);
        heroShadow.preserveAspect = true;
        heroShadow.color = new Color(0f, 0f, 0f, 0.88f);
        Image heroImg = V9Img(cutInObj.transform, "AlekkCutout", "10_game_art_png/hero_cutout_alekk.png", 58f, -168f, 468f, 556f);
        heroImg.preserveAspect = true;

        // Tilted Yellow & Black Comic Speaker Nameplate
        GameObject nameObj = new GameObject("SpeakerPlate", typeof(RectTransform));
        nameObj.transform.SetParent(cutInObj.transform, false);
        RectTransform nameRt = nameObj.GetComponent<RectTransform>();
        V9Place(nameRt, 74f, 330f, 360f, 72f);
        V9ImgSp(nameObj.transform, "PlateBg", spNameplate, 0f, 0f, 360f, 72f);
        TextMeshProUGUI nameTxt = V9TextBox(nameObj.transform, "PlateTxt", 24f, 14f, 304f, 40f, "ALEKK // SPEC-OPS", 22, colInk, TextAlignmentOptions.Center, true, false);
        nameTxt.rectTransform.localEulerAngles = new Vector3(0f, 0f, 1.5f);

        // Right Dialogue Content (crisp, bold, spacious!)
        GameObject badgeObj = new GameObject("NewHereBadge", typeof(RectTransform));
        badgeObj.transform.SetParent(cutInObj.transform, false);
        V9Place(badgeObj.GetComponent<RectTransform>(), 562f, 68f, 190f, 46f);
        V9ImgSp(badgeObj.transform, "BadgeBg", spBadgeRed, 0f, 0f, 190f, 46f);
        TextMeshProUGUI badgeTxt = V9TextBox(badgeObj.transform, "BadgeTxt", 12f, 4f, 164f, 34f, "NEW HERE?", 17, Color.white, TextAlignmentOptions.Center, true, false);
        badgeTxt.enableAutoSizing = true; badgeTxt.fontSizeMin = 12; badgeTxt.fontSizeMax = 17;

        TextMeshProUGUI metaTxt = V9TextBox(cutInObj.transform, "MetaNote", 768f, 68f, 1080f, 42f,
            "60 SEC LIVE DRILL  •  SAFE PRACTICE  •  BASE TOUR", 17, colMeta, TextAlignmentOptions.MidlineLeft, true, false);
        metaTxt.enableAutoSizing = true; metaTxt.fontSizeMin = 13; metaTxt.fontSizeMax = 17;

        TextMeshProUGUI hlShadow = V9TextBox(cutInObj.transform, "Headline_Shadow", 567f, 121f, 1290f, 62f,
            "READY FOR COMBAT TRAINING?", 48, Color.black, TextAlignmentOptions.MidlineLeft, true, false);
        hlShadow.enableAutoSizing = true; hlShadow.fontSizeMin = 28; hlShadow.fontSizeMax = 48;

        TextMeshProUGUI hlMain = V9TextBox(cutInObj.transform, "Headline_Main", 562f, 116f, 1290f, 62f,
            "READY FOR <color=#FFD21A>COMBAT TRAINING</color>?", 48, Color.white, TextAlignmentOptions.MidlineLeft, true, false);
        hlMain.enableAutoSizing = true; hlMain.fontSizeMin = 28; hlMain.fontSizeMax = 48;

        TextMeshProUGUI dlgTxt = V9TextBox(cutInObj.transform, "DialogueLine", 562f, 182f, 1290f, 38f,
            "\"Before hitting the streets, let's warm up your aim, reload & gear — or jump straight in!\"", 21, colSoft, TextAlignmentOptions.MidlineLeft, false, false);
        dlgTxt.enableAutoSizing = true; dlgTxt.fontSizeMin = 15; dlgTxt.fontSizeMax = 21;

        // 4 Crisp Flat PC Keyboard Keycap Badges
        (float kx, float kw, float capW, string keyStr, string lblStr)[] keySpecs =
        {
            (562f, 152f, 68f, "WASD",  "MOVE"),
            (724f, 166f, 72f, "CLICK", "SHOOT"),
            (900f, 148f, 40f, "R",     "RELOAD"),
            (1058f, 224f, 68f, "E / Q", "HEAL & AMMO")
        };
        for (int i = 0; i < keySpecs.Length; i++)
        {
            var ks = keySpecs[i];
            GameObject kObj = new GameObject($"KeyBadge_{i}", typeof(RectTransform));
            kObj.transform.SetParent(cutInObj.transform, false);
            V9Place(kObj.GetComponent<RectTransform>(), ks.kx, 256f, ks.kw, 56f);
            V9ImgSp(kObj.transform, "KBoxBg", spKBox, 0f, 0f, ks.kw, 56f);
            V9ImgSp(kObj.transform, "KCapBg", spKCap, 11f, 9f, ks.capW, 34f);
            TextMeshProUGUI kKey = V9TextBox(kObj.transform, "KKey", 12f, 8f, ks.capW - 2f, 28f, ks.keyStr, 14, colInk, TextAlignmentOptions.Center, true, false);
            kKey.enableAutoSizing = true; kKey.fontSizeMin = 10; kKey.fontSizeMax = 14;
            TextMeshProUGUI kLbl = V9TextBox(kObj.transform, "KLbl", 16f + ks.capW, 8f, ks.kw - ks.capW - 30f, 36f, ks.lblStr, 14, colSoft, TextAlignmentOptions.MidlineLeft, true, false);
            kLbl.enableAutoSizing = true; kLbl.fontSizeMin = 10; kLbl.fontSizeMax = 14;
        }

        // Bottom-Right 2 Bold Skewed Comic Choice Buttons: SKIP vs START TUTORIAL!
        GameObject skipBtn = MakeComicBtn(cutInObj.transform, "Btn_WelcomeSkip", 1304f, 244f, 206f, 84f, spSkip, spSkipHov, overlay.OnClickSkipTutorial);
        TextMeshProUGUI skipLbl = V9TextBox(skipBtn.transform, "SkipLbl", 18f, 12f, 168f, 52f, "SKIP", 24, new Color(0.82f, 0.86f, 0.92f, 1f), TextAlignmentOptions.Center, true, false);
        skipLbl.enableAutoSizing = true; skipLbl.fontSizeMin = 16; skipLbl.fontSizeMax = 24;

        GameObject startBtn = MakeComicBtn(cutInObj.transform, "Btn_WelcomeStart", 1522f, 242f, 356f, 88f, spStart, spStartHov, overlay.OnClickStartTutorial);
        // Periodic comic gloss sheen clipped cleanly inside the green button
        GameObject sheenMaskObj = new GameObject("SheenMask", typeof(RectTransform), typeof(RectMask2D));
        sheenMaskObj.transform.SetParent(startBtn.transform, false);
        V9Place(sheenMaskObj.GetComponent<RectTransform>(), 16f, 6f, 322f, 70f);
        Image sheenImg = V9ColorRect(sheenMaskObj.transform, "SheenBar", -120f, -34f, 54f, 140f, new Color(1f, 1f, 1f, 0.30f));
        sheenImg.rectTransform.localEulerAngles = new Vector3(0f, 0f, -18f);
        sheenImg.gameObject.SetActive(false);

        Image playIc = V9Img(startBtn.transform, "PlayIc", "06_icons_ui/png/uiicon_play.png", 34f, 23f, 32f, 32f);
        playIc.preserveAspect = true;
        TextMeshProUGUI stSh = V9TextBox(startBtn.transform, "StartLbl_Shadow", 75f, 15f, 250f, 52f, "START TUTORIAL", 26, new Color(0f, 0f, 0f, 0.78f), TextAlignmentOptions.Center, true, false);
        TextMeshProUGUI stMn = V9TextBox(startBtn.transform, "StartLbl",        72f, 12f, 250f, 52f, "START TUTORIAL", 26, Color.white, TextAlignmentOptions.Center, true, false);
        stSh.enableAutoSizing = true; stSh.fontSizeMin = 18; stSh.fontSizeMax = 26;
        stMn.enableAutoSizing = true; stMn.fontSizeMin = 18; stMn.fontSizeMax = 26;
        welcomePanel.SetActive(false);

        // =========================================================================
        // 2) INTERACTIVE COMBAT TRAINING HUD (Non-blocking live objective banner!)
        // =========================================================================
        GameObject trainPanel = V9Group("TrainingHudPanel", tutRoot);

        float tx = 570f, ty = 114f, tw = 780f, th = 152f;
        GameObject tCard = new GameObject("TrainingBanner", typeof(RectTransform));
        tCard.transform.SetParent(trainPanel.transform, false);
        V9Place(tCard.GetComponent<RectTransform>(), tx, ty, tw, th);

        Image tBg = V9ImgSp(tCard.transform, "BannerBg", spPanel, -4f, -4f, tw + 8f, th + 10f);
        tBg.color = new Color(1f, 1f, 1f, 0.94f);
        Image tAccent = V9ColorRect(tCard.transform, "AccentBar", 6f, 8f, 10f, th - 18f, colGold);

        // Left Keycap Box
        V9ColorRect(tCard.transform, "KeyOut", 26f, 18f, 114f, 110f, colGold);
        V9ColorRect(tCard.transform, "KeyBg",  30f, 22f, 106f, 102f, new Color(0.08f, 0.10f, 0.15f, 1f));
        TextMeshProUGUI tKeyTxt = V9TextBox(tCard.transform, "KeyTxt", 32f, 26f, 102f, 94f, "WASD", 28, colGold, TextAlignmentOptions.Center, true, false);

        // Step pill + Title + Counter
        V9ColorRect(tCard.transform, "StepPillBg", 156f, 16f, 140f, 28f, colRed);
        TextMeshProUGUI tStepBadge = V9TextBox(tCard.transform, "StepPillTxt", 158f, 16f, 136f, 28f, "STEP 1 / 4", 15, Color.white, TextAlignmentOptions.Center, true, false);
        TextMeshProUGUI tTitle = V9TextBox(tCard.transform, "TrainTitle", 308f, 12f, 360f, 34f, "MOVE AROUND", 25, Color.white, TextAlignmentOptions.MidlineLeft, true, false);
        TextMeshProUGUI tCounter = V9TextBox(tCard.transform, "TrainCounter", tw - 116f, 12f, 96f, 34f, "0%", 24, colGold, TextAlignmentOptions.MidlineRight, true, false);

        // Instruction text
        TextMeshProUGUI tDesc = V9TextBox(tCard.transform, "TrainDesc", 156f, 48f, tw - 178f, 36f, "Use W, A, S, D (or Arrow keys) to move across the street lanes.", 17, colSoft, TextAlignmentOptions.MidlineLeft, false, false);

        // Progress bar (left-pivoted so localScale.x fills cleanly 0% -> 100% without needing a sliced sprite!)
        V9ColorRect(tCard.transform, "ProgBg", 156f, 88f, tw - 178f, 18f, new Color(0.05f, 0.06f, 0.09f, 1f));
        Image tProgFill = V9ColorRect(tCard.transform, "ProgFill", 158f, 90f, tw - 182f, 14f, colGold);
        RectTransform pfRt = tProgFill.rectTransform;
        pfRt.pivot = new Vector2(0f, 0.5f);
        pfRt.anchoredPosition = new Vector2(158f, -(90f + 7f));
        pfRt.localScale = new Vector3(0f, 1f, 1f);

        // Step 4 dual checklist chips ([E • MEDKIT] & [Q • AMMO BOX])
        GameObject supRow = new GameObject("SuppliesCheckRow", typeof(RectTransform));
        supRow.transform.SetParent(tCard.transform, false);
        V9Place(supRow.GetComponent<RectTransform>(), 156f, 112f, tw - 178f, 28f);
        Image chipEBg = V9ColorRect(supRow.transform, "ChipE", 0f, 0f, 286f, 28f, new Color(0.14f, 0.16f, 0.22f, 1f));
        TextMeshProUGUI chipETxt = V9TextBox(supRow.transform, "ChipETxt", 8f, 0f, 270f, 28f, "E  •  MEDKIT", 15, Color.white, TextAlignmentOptions.Center, true, false);
        Image chipQBg = V9ColorRect(supRow.transform, "ChipQ", 302f, 0f, 296f, 28f, new Color(0.14f, 0.16f, 0.22f, 1f));
        TextMeshProUGUI chipQTxt = V9TextBox(supRow.transform, "ChipQTxt", 310f, 0f, 280f, 28f, "Q  •  AMMO BOX", 15, Color.white, TextAlignmentOptions.Center, true, false);
        supRow.SetActive(false);

        // Top-right floating clickable SKIP TUTORIAL button during training!
        GameObject trainSkipBtn = MakeComicBtn(trainPanel.transform, "Btn_TrainingSkip", 1648f, 108f, 244f, 54f, spBtnDark, null, overlay.OnClickSkipTutorial);
        V9ColorRect(trainSkipBtn.transform, "Accent", 8f, 10f, 6f, 32f, colRed);
        V9TextBox(trainSkipBtn.transform, "SkipTxt", 22f, 6f, 210f, 40f, "SKIP TUTORIAL", 18, Color.white, TextAlignmentOptions.Center, true, false);
        trainPanel.SetActive(false);

        // =========================================================================
        // 3) LOBBY SPOTLIGHT TOUR PANEL (Cohesive Cut-In Comic Callout + Animated Mini-Wedge!)
        // =========================================================================
        GameObject spotRoot = V9Group("SpotlightTourPanel", tutRoot);
        Color shadeCol = new Color(0f, 0f, 0f, 0.74f);
        var shades = new RectTransform[4];
        var frames = new RectTransform[4];
        string[] sides = { "Top", "Bottom", "Left", "Right" };
        for (int i = 0; i < 4; i++)
        {
            Image sh = V9ColorRect(spotRoot.transform, $"Shade_{sides[i]}", 0f, 0f, 10f, 10f, shadeCol);
            sh.raycastTarget = true;
            shades[i] = sh.rectTransform;
        }
        for (int i = 0; i < 4; i++)
            frames[i] = V9ColorRect(spotRoot.transform, $"HoleFrame_{sides[i]}", 0f, 0f, 10f, 10f, colGold).rectTransform;

        Image arrowImg = V9Img(spotRoot.transform, "Arrow", "08_hud_gameplay/png/tutorial_arrow_down.png", 960f, 540f, 84f, 60f);

        float cw = 812f, ch = 304f;
        GameObject callout = new GameObject("Callout", typeof(RectTransform));
        callout.transform.SetParent(spotRoot.transform, false);
        V9Place(callout.GetComponent<RectTransform>(), 416f, 218f, cw, ch);

        V9ImgSp(callout.transform, "CalloutBg", spTourBg, 0f, 0f, cw, ch);
        V9TextBox(callout.transform, "CalloutHdrTxt_Shadow", 30f, 16f, 420f, 42f, "BASE TOUR", 28, Color.black, TextAlignmentOptions.MidlineLeft, true, false);
        V9TextBox(callout.transform, "CalloutHdrTxt",        27f, 13f, 420f, 42f, "BASE TOUR", 28, Color.white, TextAlignmentOptions.MidlineLeft, true, false);

        V9ColorRect(callout.transform, "StepTagOut", cw - 122f, 14f, 98f, 40f, Color.black);
        V9ColorRect(callout.transform, "StepTagBg",  cw - 119f, 17f, 92f, 34f, colGold);
        TextMeshProUGUI tourStepTag = V9TextBox(callout.transform, "StepTagTxt", cw - 119f, 17f, 92f, 34f, "1 / 3", 20, colInk, TextAlignmentOptions.Center, true, false);

        // Mini Animated Crimson Comic Wedge + Pop-Out ALEKK on the left of Base Tour Callout!
        GameObject tourWedge = new GameObject("TourWedgeMask", typeof(RectTransform), typeof(Image), typeof(Mask));
        tourWedge.transform.SetParent(callout.transform, false);
        V9Place(tourWedge.GetComponent<RectTransform>(), 7f, 70f, 172f, 213f);
        Image twMaskImg = tourWedge.GetComponent<Image>();
        twMaskImg.sprite = spTourMask;
        twMaskImg.color = new Color(0.76f, 0.10f, 0.14f, 1f);
        twMaskImg.raycastTarget = false;
        tourWedge.GetComponent<Mask>().showMaskGraphic = true;

        GameObject tourStripesObj = new GameObject("TourStripesScroll", typeof(RectTransform), typeof(RawImage));
        tourStripesObj.transform.SetParent(tourWedge.transform, false);
        V9Place(tourStripesObj.GetComponent<RectTransform>(), -10f, -10f, 196f, 236f);
        RawImage tourStripesRaw = tourStripesObj.GetComponent<RawImage>();
        tourStripesRaw.texture = texStripes;
        tourStripesRaw.uvRect = new Rect(0f, 0f, 1.4f, 1.4f);
        tourStripesRaw.raycastTarget = false;

        Image tourBurstImg = V9ImgSp(tourWedge.transform, "TourBurstRays", spBurstRays, -72f, -48f, 310f, 310f);
        tourBurstImg.color = new Color(1f, 0.92f, 0.85f, 0.34f);

        V9ImgSp(callout.transform, "TourWedgeDivider", spTourBorder, 146f, 68f, 46f, 218f);
        Image tourHeroImg = V9Img(callout.transform, "TourHeroAlekk", "10_game_art_png/hero_cutout_alekk.png", 10f, 64f, 166f, 212f);
        tourHeroImg.preserveAspect = true;

        // Right Callout Copy & Skewed Comic Buttons
        float txStart = 202f, txW = cw - txStart - 28f;
        TextMeshProUGUI tourTitle = V9TextBox(callout.transform, "TourTitle", txStart, 82f, txW, 36f, "7 HEROES & SIGNATURE ARSENAL", 25, colGold, TextAlignmentOptions.MidlineLeft, true, false);
        tourTitle.enableAutoSizing = true; tourTitle.fontSizeMin = 18; tourTitle.fontSizeMax = 25;
        TextMeshProUGUI l1 = V9TextBox(callout.transform, "Line1", txStart, 122f, txW, 32f, "Unlock 7 unique Heroes — each brings a signature weapon!", 18, Color.white, TextAlignmentOptions.MidlineLeft, false, false);
        TextMeshProUGUI l2 = V9TextBox(callout.transform, "Line2", txStart, 156f, txW, 32f, "Upgrade Heroes LV.1 to LV.5 with Cash to boost HP, ATK & Mag!", 18, colSoft, TextAlignmentOptions.MidlineLeft, false, false);
        l1.enableAutoSizing = true; l1.fontSizeMin = 14; l1.fontSizeMax = 18;
        l2.enableAutoSizing = true; l2.fontSizeMin = 14; l2.fontSizeMax = 18;

        GameObject tourSkip = MakeComicBtn(callout.transform, "Btn_SKIP", txStart, ch - 94f, 174f, 68f, spSkip, spSkipHov, overlay.OnClickSkipTutorial);
        V9TextBox(tourSkip.transform, "SkipLbl", 12f, 8f, 148f, 46f, "SKIP", 22, colSoft, TextAlignmentOptions.Center, true, false);

        GameObject tourNext = MakeComicBtn(callout.transform, "Btn_NEXT", cw - 266f, ch - 94f, 238f, 68f, spStart, spStartHov, overlay.NextStep);
        TextMeshProUGUI nextSh = V9TextBox(tourNext.transform, "NextLbl_Shadow", 14f, 10f, 208f, 46f, "NEXT", 25, new Color(0f, 0f, 0f, 0.72f), TextAlignmentOptions.Center, true, false);
        TextMeshProUGUI nextMn = V9TextBox(tourNext.transform, "NextLbl",        11f, 7f,  208f, 46f, "NEXT", 25, Color.white, TextAlignmentOptions.Center, true, false);

        var dots = new GameObject[3];
        float dotCenterX = txStart + 174f + ((cw - 266f) - (txStart + 174f)) * 0.5f;
        for (int i = 0; i < 3; i++)
        {
            float dx = dotCenterX + (i - 1) * 28f, dy = ch - 62f;
            Image dOff = V9ImgSp(callout.transform, $"DotOff_{i + 1}", spCircle, dx - 9f, dy - 9f, 18f, 18f);
            dOff.color = new Color(0.32f, 0.35f, 0.42f, 1f);
            Image dOn = V9ImgSp(callout.transform, $"DotOn_{i + 1}", spCircle, dx - 11f, dy - 11f, 22f, 22f);
            dOn.color = colGold;
            dots[i] = dOn.gameObject;
        }
        spotRoot.SetActive(false);

        Undo.RecordObject(overlay, UndoName);
        overlay.SetupOnboardingV2(
            welcomePanel,
            trainPanel, tAccent, tStepBadge, tKeyTxt, tTitle, tDesc, tProgFill, tCounter,
            supRow, chipEBg, chipQBg, chipETxt, chipQTxt,
            spotRoot, shades, frames, callout.GetComponent<RectTransform>(), arrowImg.rectTransform,
            tourTitle, l1, l2, tourStepTag, new[] { nextSh, nextMn }, dots);
        overlay.SetupCutInAnimation(
            cutInRt, topPillRt, topDotImg,
            stripesRaw, burstRt, burstImg,
            streakRts, streakImgs,
            emberRts, emberImgs,
            heroImg.rectTransform, heroShadow.rectTransform,
            nameRt, sheenImg.rectTransform,
            tourStripesRaw, tourBurstImg.rectTransform, tourHeroImg.rectTransform);
        EditorUtility.SetDirty(overlay);
        tutRoot.gameObject.SetActive(false);

        return 1;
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
