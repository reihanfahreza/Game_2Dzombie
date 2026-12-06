using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Outbreak.UI;

[InitializeOnLoad]
public class OutbreakLayerStudioWindow : EditorWindow
{
    static OutbreakLayerStudioWindow()
    {
        SceneView.duringSceneGui += OnSceneGUIKeepShadowSynced;
        EditorApplication.delayCall += () =>
        {
            if (!SessionState.GetBool("OutbreakStudioOpenedOnce", false))
            {
                SessionState.SetBool("OutbreakStudioOpenedOnce", true);
                OpenWindow();
            }
        };
    }

    private static void OnSceneGUIKeepShadowSynced(SceneView sceneView)
    {
        GameObject sel = Selection.activeGameObject;
        if (sel == null) return;

        // If user accidentally clicked the _Shadow object in Scene View, redirect selection to the main text object
        if (sel.name.EndsWith("_Shadow") && sel.transform.parent != null)
        {
            string mainName = sel.name.Substring(0, sel.name.Length - "_Shadow".Length);
            Transform mainTr = sel.transform.parent.Find(mainName);
            if (mainTr != null)
            {
                Selection.activeGameObject = mainTr.gameObject;
                sel = mainTr.gameObject;
            }
        }

        // Keep _Shadow sibling automatically synced (+3px right, 4px down) when dragging in Scene View
        if (sel.transform.parent != null && sel.TryGetComponent<RectTransform>(out var rt))
        {
            Transform shTr = sel.transform.parent.Find(sel.name + "_Shadow");
            if (shTr != null && shTr.TryGetComponent<RectTransform>(out var shRt))
            {
                Vector2 targetPos = rt.anchoredPosition + new Vector2(3f, -4f);
                if ((shRt.anchoredPosition - targetPos).sqrMagnitude > 0.01f || shRt.sizeDelta != rt.sizeDelta)
                {
                    shRt.sizeDelta = rt.sizeDelta;
                    shRt.anchoredPosition = targetPos;
                }
            }
        }
    }

    private Vector2 _scrollPos;
    private Vector2 _hierarchyScrollPos;
    private int _activeLayerIndex = 2; // Default 02_MainMenu
    private float _nudgeStep = 5f;
    private string _searchFilter = "";

    private static readonly (string code, string label, ScreenType screen, ModalType modal, string hierarchyName)[] Layers =
    {
        ("00", "00 - Splash RRBY", ScreenType.Splash, ModalType.None, "00_SplashRRBY"),
        ("01", "01 - Loading Screen", ScreenType.Loading, ModalType.None, "01_LoadingScreen"),
        ("02", "02 - Main Menu (Map)", ScreenType.MainMenu, ModalType.None, "02_MainMenu"),
        ("03", "03 - Heroes Screen", ScreenType.Heroes, ModalType.None, "03_HeroesScreen"),
        ("04", "04 - Guns Screen", ScreenType.Guns, ModalType.None, "04_GunsScreen"),
        ("05", "05 - How To Play", ScreenType.HowToPlay, ModalType.None, "05_HowToPlayScreen"),
        ("06", "06 - About Screen", ScreenType.About, ModalType.None, "06_AboutScreen"),
        ("07", "07 - Settings Screen", ScreenType.Settings, ModalType.None, "07_SettingsScreen"),
        ("08", "08 - Shop Screen", ScreenType.Shop, ModalType.None, "08_ShopScreen"),
        ("09", "09 - Daily Reward", ScreenType.DailyReward, ModalType.None, "09_DailyRewardScreen"),
        ("10", "10 - Top Up Cash", ScreenType.TopUp, ModalType.None, "10_TopUpScreen"),
        ("11", "11 - Gameplay HUD", ScreenType.GameplayHUD, ModalType.None, "11_GameplayHUD"),
        ("12", "12 - Pause Modal", ScreenType.GameplayHUD, ModalType.Pause, "12_PauseModal"),
        ("13", "13 - Win Modal (Victory)", ScreenType.GameplayHUD, ModalType.Win, "13_WinModal"),
        ("14", "14 - Lose Modal (Defeat)", ScreenType.GameplayHUD, ModalType.Lose, "14_LoseModal"),
        ("15", "15 - Confirm Buy Popup", ScreenType.Shop, ModalType.ConfirmBuy, "15_ConfirmBuyPopup"),
        ("16", "16 - Not Enough Cash Popup", ScreenType.Shop, ModalType.NotEnoughCash, "16_NotEnoughCashPopup"),
        ("17", "17 - Purchase Success Popup", ScreenType.Shop, ModalType.PurchaseSuccess, "17_PurchaseSuccessPopup"),
        ("18", "18 - Confirm Quit Popup", ScreenType.GameplayHUD, ModalType.ConfirmQuit, "18_ConfirmQuitPopup"),
        ("19", "19 - Mission Loading", ScreenType.MissionLoading, ModalType.None, "19_MissionLoadingScreen"),
        ("20", "20 - Unlock Success Popup", ScreenType.Guns, ModalType.UnlockSuccess, "20_UnlockSuccessPopup"),
        ("21", "21 - Revive Popup", ScreenType.GameplayHUD, ModalType.Revive, "21_RevivePopup"),
        ("22", "22 - Quit Game Popup", ScreenType.Settings, ModalType.QuitGame, "22_QuitGamePopup"),
        ("23", "23 - Tutorial Overlay", ScreenType.GameplayHUD, ModalType.Tutorial, "23_TutorialOverlay")
    };

    private static readonly string[] ButtonVariants = { "red", "green", "yellow", "bone", "dark" };
    private static readonly string[] ButtonSizes = { "S", "M", "L" };

    [MenuItem("Outbreak UI/🎨 Open Layer & Design Studio (Geser & Edit UI)", false, 0)]
    public static void OpenWindow()
    {
        var win = GetWindow<OutbreakLayerStudioWindow>("Outbreak UI Studio");
        win.minSize = new Vector2(420, 620);
        win.Show();
    }

    private void OnEnable()
    {
        Selection.selectionChanged += Repaint;
    }

    private void OnDisable()
    {
        Selection.selectionChanged -= Repaint;
    }

    private void OnGUI()
    {
        _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);

        DrawBanner();
        EditorGUILayout.Space(6);

        var uiManager = Object.FindFirstObjectByType<OutbreakUIManager>();
        if (uiManager == null)
        {
            EditorGUILayout.HelpBox("OutbreakUIManager belum ditemukan di Scene ini.", MessageType.Warning);
            if (GUILayout.Button("Build Outbreak UI Scene Sekarang", GUILayout.Height(36)))
            {
                OutbreakSceneBuilder.BuildCompleteUIScene();
            }
            EditorGUILayout.EndScrollView();
            return;
        }

        DrawTestDemoSettings(uiManager);
        EditorGUILayout.Space(8);

        DrawLayerSwitcher(uiManager);
        EditorGUILayout.Space(8);

        DrawElementQuickBrowser(uiManager);
        EditorGUILayout.Space(8);

        DrawSelectedElementEditor();
        EditorGUILayout.Space(8);

        DrawSpawnNewElementTools(uiManager);
        EditorGUILayout.Space(10);

        DrawSaveAndResetBar(uiManager);

        EditorGUILayout.EndScrollView();
    }

    private void DrawBanner()
    {
        GUIStyle headerStyle = new GUIStyle(EditorStyles.boldLabel)
        {
            fontSize = 14,
            alignment = TextAnchor.MiddleLeft
        };
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("🛠️ OUTBREAK LAYER & DESIGN STUDIO", headerStyle);
        EditorGUILayout.LabelField("Pilih layer untuk menampilkan layar, lalu geser langsung di Scene View (Rect Tool) atau pakai tombol geser & ganti button di bawah.", EditorStyles.wordWrappedMiniLabel);
        EditorGUILayout.EndVertical();
    }

    // There is no save system on purpose (many testers share one build), so the start state is chosen here
    private void DrawTestDemoSettings(OutbreakUIManager uiManager)
    {
        var so = new SerializedObject(uiManager);
        SerializedProperty profile = so.FindProperty("startProfile");
        SerializedProperty dailyTest = so.FindProperty("dailyTestMode");
        SerializedProperty language = so.FindProperty("startLanguage");
        if (profile == null || dailyTest == null || language == null) return;

        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("🧪 MODE TES & DEMO (berlaku saat Play / Build)", EditorStyles.boldLabel);

        bool wasEnabled = GUI.enabled;
        GUI.enabled = !EditorApplication.isPlayingOrWillChangePlaymode;

        bool changed = false;
        if (ChoiceRow("Mulai game", new[] { "Dari Awal (tester)", "Semua Ter-unlock (demo)" }, profile.enumValueIndex, out int pickedProfile))
        {
            profile.enumValueIndex = pickedProfile;
            changed = true;
        }
        if (ChoiceRow("Daily reward", new[] { "Tanggal Asli", "Mode Tes (claim beruntun)" }, dailyTest.boolValue ? 1 : 0, out int pickedDaily))
        {
            dailyTest.boolValue = pickedDaily == 1;
            changed = true;
        }
        if (ChoiceRow("Bahasa awal", new[] { "English", "Indonesia" }, language.enumValueIndex, out int pickedLang))
        {
            language.enumValueIndex = pickedLang;
            changed = true;
        }

        GUI.enabled = wasEnabled;
        string note = profile.enumValueIndex == 1
            ? "DEMO: 50.000 cash, semua misi kebuka, HAZMAT & BUTCHER udah dimiliki, daily 7 hari udah diklaim."
            : "TESTER: tiap game dijalankan mulai dari nol (100 cash, misi 1, LUCKY).";
        if (EditorApplication.isPlayingOrWillChangePlaymode) note = "Stop Play dulu untuk mengubah mode.";
        EditorGUILayout.LabelField(note, EditorStyles.wordWrappedMiniLabel);

        if (changed)
        {
            so.ApplyModifiedProperties();
            EditorSceneManager.MarkSceneDirty(uiManager.gameObject.scene);
            EditorSceneManager.SaveScene(uiManager.gameObject.scene);
        }
        EditorGUILayout.EndVertical();
    }

    // Row of toggle buttons; returns true when a different option was clicked
    private static bool ChoiceRow(string label, string[] options, int current, out int picked)
    {
        picked = current;
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField(label, GUILayout.Width(84));
        for (int i = 0; i < options.Length; i++)
        {
            Color prev = GUI.backgroundColor;
            if (i == current) GUI.backgroundColor = new Color(0.45f, 0.9f, 0.35f, 1f);
            if (GUILayout.Button(options[i], GUILayout.Height(26)) && i != current) picked = i;
            GUI.backgroundColor = prev;
        }
        EditorGUILayout.EndHorizontal();
        return picked != current;
    }

    private void DrawLayerSwitcher(OutbreakUIManager uiManager)
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField($"1. PILIH LAYER / SCREEN ({Layers.Length} LAYAR)", EditorStyles.boldLabel);

        int cols = 2;
        for (int i = 0; i < Layers.Length; i += cols)
        {
            EditorGUILayout.BeginHorizontal();
            for (int c = 0; c < cols && (i + c) < Layers.Length; c++)
            {
                int idx = i + c;
                var layer = Layers[idx];
                bool isActive = (_activeLayerIndex == idx);

                Color prevBg = GUI.backgroundColor;
                if (isActive) GUI.backgroundColor = new Color(0.45f, 0.9f, 0.35f, 1f);

                if (GUILayout.Button(layer.label, GUILayout.Height(28)))
                {
                    SwitchToLayer(uiManager, idx, true);
                }

                GUI.backgroundColor = prevBg;
            }
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("🎯 Fokus Kamera Scene ke Canvas", GUILayout.Height(24)))
        {
            FocusSceneViewOnCanvas(uiManager.gameObject);
        }
        if (GUILayout.Button("📐 Aktifkan Rect Tool (Geser Bebas)", GUILayout.Height(24)))
        {
            Tools.current = Tool.Rect;
            SceneView.RepaintAll();
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.EndVertical();
    }

    private void SwitchToLayer(OutbreakUIManager uiManager, int idx, bool selectRoot)
    {
        _activeLayerIndex = idx;
        var layer = Layers[idx];

        Undo.RecordObject(uiManager.gameObject, "Switch Outbreak Layer");
        uiManager.ShowScreen(layer.screen);
        uiManager.ShowModal(layer.modal);

        // Reset timeScale in Edit mode just in case
        Time.timeScale = 1f;

        Tools.current = Tool.Rect;

        Transform targetTrans = FindLayerTransform(uiManager.transform, layer.hierarchyName);
        if (targetTrans != null && selectRoot)
        {
            Selection.activeGameObject = targetTrans.gameObject;
            EditorGUIUtility.PingObject(targetTrans.gameObject);
        }

        EditorUtility.SetDirty(uiManager.gameObject);
        SceneView.RepaintAll();
        Repaint();
    }

    private static Transform FindLayerTransform(Transform canvasRoot, string name)
    {
        foreach (Transform child in canvasRoot.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == name) return child;
        }
        return null;
    }

    private static void FocusSceneViewOnCanvas(GameObject canvasObj)
    {
        Tools.current = Tool.Rect;
        if (SceneView.lastActiveSceneView != null)
        {
            SceneView.lastActiveSceneView.in2DMode = true;
            Selection.activeGameObject = canvasObj;
            SceneView.lastActiveSceneView.FrameSelected();
            SceneView.lastActiveSceneView.Repaint();
        }
    }

    private void DrawElementQuickBrowser(OutbreakUIManager uiManager)
    {
        var layer = Layers[Mathf.Clamp(_activeLayerIndex, 0, Layers.Length - 1)];
        Transform layerRoot = FindLayerTransform(uiManager.transform, layer.hierarchyName);
        if (layerRoot == null) return;

        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField($"2. DAFTAR ELEMEN DI [{layer.hierarchyName}]", EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Cari:", GUILayout.Width(38));
        _searchFilter = EditorGUILayout.TextField(_searchFilter);
        if (GUILayout.Button("Clear", GUILayout.Width(50))) _searchFilter = "";
        EditorGUILayout.EndHorizontal();

        _hierarchyScrollPos = EditorGUILayout.BeginScrollView(_hierarchyScrollPos, GUILayout.Height(135));
        RectTransform[] allRects = layerRoot.GetComponentsInChildren<RectTransform>(true);
        foreach (var rt in allRects)
        {
            if (rt == layerRoot) continue;
            // Skip shadow duplicate text rows in browser so list is super clean
            if (rt.name.EndsWith("_Shadow")) continue;
            if (!string.IsNullOrEmpty(_searchFilter) &&
                rt.name.IndexOf(_searchFilter, System.StringComparison.OrdinalIgnoreCase) < 0)
                continue;

            EditorGUILayout.BeginHorizontal();
            bool isSel = (Selection.activeGameObject == rt.gameObject);
            Color prev = GUI.backgroundColor;
            if (isSel) GUI.backgroundColor = new Color(1f, 0.85f, 0.3f, 1f);

            string tag = rt.GetComponent<Button>() != null ? "[BTN] "
                       : (rt.GetComponent<TextMeshProUGUI>() != null ? "[TXT] "
                       : (rt.GetComponent<Image>() != null ? "[IMG] " : "[GRP] "));

            if (GUILayout.Button(tag + rt.name, EditorStyles.miniButtonLeft))
            {
                Tools.current = Tool.Rect;
                Selection.activeGameObject = rt.gameObject;
                EditorGUIUtility.PingObject(rt.gameObject);
            }

            bool activeSelf = rt.gameObject.activeSelf;
            bool newActive = GUILayout.Toggle(activeSelf, activeSelf ? "👁️" : "🚫", EditorStyles.miniButtonRight, GUILayout.Width(32));
            if (newActive != activeSelf)
            {
                Undo.RecordObject(rt.gameObject, "Toggle Visibility");
                rt.gameObject.SetActive(newActive);
                SyncShadowSiblingVisibility(rt, newActive);
            }

            GUI.backgroundColor = prev;
            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.EndScrollView();
        EditorGUILayout.EndVertical();
    }

    private void DrawSelectedElementEditor()
    {
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("3. EDIT ELEMEN YANG DIPILIH (GESER / GANTI BUTTON / TEKS)", EditorStyles.boldLabel);

        GameObject sel = Selection.activeGameObject;
        if (sel == null || sel.GetComponent<RectTransform>() == null)
        {
            EditorGUILayout.HelpBox("Klik elemen apa saja di Scene View atau dari daftar di atas untuk menggeser posisi, mengubah ukuran, mengganti button, atau mengedit teks.", MessageType.Info);
            EditorGUILayout.EndVertical();
            return;
        }

        RectTransform rt = sel.GetComponent<RectTransform>();
        EditorGUILayout.LabelField($"Elemen Aktif: {sel.name}", EditorStyles.boldLabel);

        // --- A. Position & Size (1920x1080 Top-Left Coordinates + Nudge Pad) ---
        GetTopLeftPositionAndSize(rt, out float x, out float y, out float w, out float h);

        EditorGUILayout.BeginHorizontal();
        float newX = EditorGUILayout.FloatField("Posisi X (Kiri)", Mathf.Round(x * 10f) / 10f);
        float newY = EditorGUILayout.FloatField("Posisi Y (Atas)", Mathf.Round(y * 10f) / 10f);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        float newW = EditorGUILayout.FloatField("Lebar (Width)", Mathf.Round(w * 10f) / 10f);
        float newH = EditorGUILayout.FloatField("Tinggi (Height)", Mathf.Round(h * 10f) / 10f);
        EditorGUILayout.EndHorizontal();

        if (!Mathf.Approximately(newX, x) || !Mathf.Approximately(newY, y) ||
            !Mathf.Approximately(newW, w) || !Mathf.Approximately(newH, h))
        {
            ApplyPositionAndSizeWithShadow(rt, newX, newY, Mathf.Max(2f, newW), Mathf.Max(2f, newH));
        }

        // Nudge Pad
        EditorGUILayout.Space(4);
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("Geser Presisi (px):", GUILayout.Width(120));
        if (GUILayout.Toggle(_nudgeStep == 1f, "1 px", EditorStyles.miniButtonLeft)) _nudgeStep = 1f;
        if (GUILayout.Toggle(_nudgeStep == 5f, "5 px", EditorStyles.miniButtonMid)) _nudgeStep = 5f;
        if (GUILayout.Toggle(_nudgeStep == 10f, "10 px", EditorStyles.miniButtonMid)) _nudgeStep = 10f;
        if (GUILayout.Toggle(_nudgeStep == 25f, "25 px", EditorStyles.miniButtonRight)) _nudgeStep = 25f;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button($"⬅️ Kiri (-{_nudgeStep})")) NudgeSelected(rt, -_nudgeStep, 0f);
        if (GUILayout.Button($"⬆️ Atas (-{_nudgeStep})")) NudgeSelected(rt, 0f, -_nudgeStep);
        if (GUILayout.Button($"⬇️ Bawah (+{_nudgeStep})")) NudgeSelected(rt, 0f, _nudgeStep);
        if (GUILayout.Button($"➡️ Kanan (+{_nudgeStep})")) NudgeSelected(rt, _nudgeStep, 0f);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("↔️ Flip Horizontal"))
        {
            Undo.RecordObject(rt, "Flip Horizontal");
            Vector3 sc = rt.localScale;
            sc.x = -sc.x;
            rt.localScale = sc;
            EditorUtility.SetDirty(rt);
        }
        if (GUILayout.Button("⬆️ Ke Layer Depan"))
        {
            Undo.SetTransformParent(rt, rt.parent, "Bring Forward");
            rt.SetAsLastSibling();
        }
        if (GUILayout.Button("⬇️ Ke Layer Belakang"))
        {
            Undo.SetTransformParent(rt, rt.parent, "Send Backward");
            rt.SetAsFirstSibling();
        }
        EditorGUILayout.EndHorizontal();

        // --- B. Button / Image Swapper ---
        Image img = sel.GetComponent<Image>();
        if (img != null)
        {
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Ganti Gambar / Style Button:", EditorStyles.boldLabel);

            EditorGUI.BeginChangeCheck();
            Sprite newSp = (Sprite)EditorGUILayout.ObjectField("Sprite Gambar", img.sprite, typeof(Sprite), false);
            Color newCol = EditorGUILayout.ColorField("Warna / Tint", img.color);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(img, "Change Sprite/Color");
                img.sprite = newSp;
                img.color = newCol;
                EditorUtility.SetDirty(img);
            }

            EditorGUILayout.LabelField("Ganti Cepat Warna Button Blank:", EditorStyles.miniLabel);
            EditorGUILayout.BeginHorizontal();
            foreach (var variant in ButtonVariants)
            {
                if (GUILayout.Button(variant.ToUpper(), EditorStyles.miniButton))
                {
                    SwapButtonVariant(sel, img, variant);
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        // --- C. Text & Button Label Editor ---
        OutbreakButton obBtn = sel.GetComponent<OutbreakButton>();
        TextMeshProUGUI tmp = sel.GetComponent<TextMeshProUGUI>();
        if (tmp == null && obBtn == null)
        {
            tmp = sel.GetComponentInChildren<TextMeshProUGUI>();
        }

        if (obBtn != null || tmp != null)
        {
            EditorGUILayout.Space(6);
            EditorGUILayout.LabelField("Edit Teks / Label:", EditorStyles.boldLabel);

            Transform textChild = sel.transform.Find("Text");
            TextMeshProUGUI mainTmp = tmp != null ? tmp : (textChild != null ? textChild.GetComponent<TextMeshProUGUI>() : sel.GetComponentInChildren<TextMeshProUGUI>());
            if (mainTmp != null)
            {
                EditorGUI.BeginChangeCheck();
                string newText = EditorGUILayout.TextField("Isi Teks", mainTmp.text);
                float newFontSize = EditorGUILayout.FloatField("Ukuran Font", mainTmp.fontSize);
                Color newTxtCol = EditorGUILayout.ColorField("Warna Teks", mainTmp.color);
                if (EditorGUI.EndChangeCheck())
                {
                    UpdateTextAndShadow(sel, mainTmp, obBtn, newText, newFontSize, newTxtCol);
                }
            }
        }

        EditorGUILayout.EndVertical();
    }

    private void DrawSpawnNewElementTools(OutbreakUIManager uiManager)
    {
        var layer = Layers[Mathf.Clamp(_activeLayerIndex, 0, Layers.Length - 1)];
        Transform layerRoot = FindLayerTransform(uiManager.transform, layer.hierarchyName);
        if (layerRoot == null) return;

        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("4. TAMBAH ELEMEN BARU KE LAYER INI", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("➕ Tambah Button Blank", GUILayout.Height(26)))
        {
            SpawnCustomButton(layerRoot);
        }
        if (GUILayout.Button("➕ Tambah Gambar / Icon", GUILayout.Height(26)))
        {
            SpawnCustomImage(layerRoot);
        }
        if (GUILayout.Button("➕ Tambah Teks TMP", GUILayout.Height(26)))
        {
            SpawnCustomText(layerRoot);
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }

    private void DrawSaveAndResetBar(OutbreakUIManager uiManager)
    {
        EditorGUILayout.BeginVertical("box");
        Color prev = GUI.backgroundColor;
        GUI.backgroundColor = new Color(0.3f, 0.85f, 0.4f, 1f);
        if (GUILayout.Button("💾 SIMPAN PERUBAHAN DESAIN (SCENE & PREFAB)", GUILayout.Height(36)))
        {
            SaveDesignChanges(uiManager);
        }
        GUI.backgroundColor = prev;

        EditorGUILayout.Space(4);
        if (GUILayout.Button("🔄 Reset Semua Layer ke Posisi Awal (Rebuild Default)"))
        {
            if (EditorUtility.DisplayDialog(
                "Reset Semua Layer?",
                "Ini akan merakit ulang semua layar ke tata letak awal. Perubahan geser manual yang belum di-backup akan di-reset. Lanjutkan?",
                "Ya, Reset", "Batal"))
            {
                OutbreakSceneBuilder.BuildCompleteUIScene();
            }
        }
        EditorGUILayout.EndVertical();
    }

    #region Helpers for Positioning, Button Swapping & Saving

    private static void GetTopLeftPositionAndSize(RectTransform rt, out float x, out float y, out float w, out float h)
    {
        w = rt.sizeDelta.x;
        h = rt.sizeDelta.y;
        x = rt.anchoredPosition.x - w * 0.5f;
        y = -rt.anchoredPosition.y - h * 0.5f;
    }

    private static void ApplyPositionAndSizeWithShadow(RectTransform rt, float x, float y, float w, float h)
    {
        GetTopLeftPositionAndSize(rt, out float oldX, out float oldY, out _, out _);
        float dx = x - oldX;
        float dy = y - oldY;

        Undo.RecordObject(rt, "Move/Resize UI Element");
        rt.sizeDelta = new Vector2(w, h);
        rt.anchoredPosition = new Vector2(x + w * 0.5f, -(y + h * 0.5f));
        EditorUtility.SetDirty(rt);

        // If this text has a paired "<Name>_Shadow" sibling, move it together automatically!
        if (rt.parent != null)
        {
            Transform shadowSibling = rt.parent.Find(rt.name + "_Shadow");
            if (shadowSibling != null && shadowSibling.TryGetComponent<RectTransform>(out var shRt))
            {
                Undo.RecordObject(shRt, "Move Shadow Text");
                shRt.sizeDelta = new Vector2(w, h);
                shRt.anchoredPosition += new Vector2(dx, -dy);
                EditorUtility.SetDirty(shRt);
            }
        }
    }

    private static void NudgeSelected(RectTransform rt, float dx, float dy)
    {
        GetTopLeftPositionAndSize(rt, out float x, out float y, out float w, out float h);
        ApplyPositionAndSizeWithShadow(rt, x + dx, y + dy, w, h);
        SceneView.RepaintAll();
    }

    private static void SyncShadowSiblingVisibility(RectTransform rt, bool active)
    {
        if (rt.parent == null) return;
        Transform shadowSibling = rt.parent.Find(rt.name + "_Shadow");
        if (shadowSibling != null)
        {
            Undo.RecordObject(shadowSibling.gameObject, "Toggle Shadow Visibility");
            shadowSibling.gameObject.SetActive(active);
        }
    }

    private static void SwapButtonVariant(GameObject btnObj, Image img, string variant)
    {
        RectTransform rt = btnObj.GetComponent<RectTransform>();
        float w = rt != null ? rt.sizeDelta.x : 200f;
        float h = rt != null ? rt.sizeDelta.y : 64f;
        string sizeKey = (w >= 340f && h >= 76f) ? "L" : ((w >= 220f && h >= 60f) ? "M" : "S");

        string path = $"Assets/UI/OutbreakUI/04_buttons/png/btn_{variant}_{sizeKey}_blank.png";
        Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sp == null) return;

        Undo.RecordObject(img, "Swap Button Variant");
        img.sprite = sp;
        img.type = Image.Type.Sliced;
        EditorUtility.SetDirty(img);

        // Update label color to dark ink for yellow/bone, or white for red/green/dark
        bool darkText = (variant == "yellow" || variant == "bone");
        var tmps = btnObj.GetComponentsInChildren<TextMeshProUGUI>(true);
        foreach (var t in tmps)
        {
            if (t.name == "Shadow") continue;
            Undo.RecordObject(t, "Update Button Text Color");
            t.color = darkText ? new Color(0.043f, 0.043f, 0.043f, 1f) : Color.white;
            EditorUtility.SetDirty(t);
        }
    }

    private static void UpdateTextAndShadow(GameObject sel, TextMeshProUGUI mainTmp, OutbreakButton obBtn, string newText, float newSize, Color newCol)
    {
        if (obBtn != null)
        {
            var allLabels = sel.GetComponentsInChildren<TextMeshProUGUI>(true);
            foreach (var lbl in allLabels)
            {
                Undo.RecordObject(lbl, "Edit Button Text");
                lbl.text = newText;
                lbl.fontSize = newSize;
                if (lbl.name != "Shadow") lbl.color = newCol;
                EditorUtility.SetDirty(lbl);
            }
            return;
        }

        Undo.RecordObject(mainTmp, "Edit Text");
        mainTmp.text = newText;
        mainTmp.fontSize = newSize;
        mainTmp.color = newCol;
        EditorUtility.SetDirty(mainTmp);

        if (mainTmp.transform.parent != null)
        {
            Transform sh = mainTmp.transform.parent.Find(mainTmp.name + "_Shadow");
            if (sh != null && sh.TryGetComponent<TextMeshProUGUI>(out var shTmp))
            {
                Undo.RecordObject(shTmp, "Edit Shadow Text");
                shTmp.text = newText;
                shTmp.fontSize = newSize;
                EditorUtility.SetDirty(shTmp);
            }
        }
    }

    private static void SpawnCustomButton(Transform parent)
    {
        GameObject btnObj = new GameObject("Btn_Custom", typeof(RectTransform), typeof(Image), typeof(Button), typeof(OutbreakButton));
        Undo.RegisterCreatedObjectUndo(btnObj, "Create Custom Button");
        btnObj.transform.SetParent(parent, false);

        RectTransform rt = btnObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(220f, 68f);
        rt.anchoredPosition = new Vector2(960f, -540f);

        Image img = btnObj.GetComponent<Image>();
        img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/OutbreakUI/04_buttons/png/btn_red_M_blank.png");
        img.type = Image.Type.Sliced;

        GameObject txtObj = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform txtRt = txtObj.GetComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero;
        txtRt.anchorMax = Vector2.one;
        txtRt.sizeDelta = Vector2.zero;
        txtRt.anchoredPosition = new Vector2(0f, 4f);

        TextMeshProUGUI tmp = txtObj.GetComponent<TextMeshProUGUI>();
        tmp.text = "BUTTON";
        tmp.fontSize = 32;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;

        Tools.current = Tool.Rect;
        Selection.activeGameObject = btnObj;
    }

    private static void SpawnCustomImage(Transform parent)
    {
        GameObject imgObj = new GameObject("Img_Custom", typeof(RectTransform), typeof(Image));
        Undo.RegisterCreatedObjectUndo(imgObj, "Create Custom Image");
        imgObj.transform.SetParent(parent, false);

        RectTransform rt = imgObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(128f, 128f);
        rt.anchoredPosition = new Vector2(960f, -540f);

        Image img = imgObj.GetComponent<Image>();
        img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/OutbreakUI/06_icons_ui/png/uiicon_medkit.png");

        Tools.current = Tool.Rect;
        Selection.activeGameObject = imgObj;
    }

    private static void SpawnCustomText(Transform parent)
    {
        GameObject txtObj = new GameObject("Txt_Custom", typeof(RectTransform), typeof(TextMeshProUGUI));
        Undo.RegisterCreatedObjectUndo(txtObj, "Create Custom Text");
        txtObj.transform.SetParent(parent, false);

        RectTransform rt = txtObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(400f, 60f);
        rt.anchoredPosition = new Vector2(960f, -540f);

        TextMeshProUGUI tmp = txtObj.GetComponent<TextMeshProUGUI>();
        tmp.text = "CUSTOM TEXT";
        tmp.fontSize = 36;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;

        Tools.current = Tool.Rect;
        Selection.activeGameObject = txtObj;
    }

    private static void SaveDesignChanges(OutbreakUIManager uiManager)
    {
        EditorUtility.SetDirty(uiManager.gameObject);
        EditorSceneManager.MarkSceneDirty(uiManager.gameObject.scene);
        EditorSceneManager.SaveOpenScenes();

        string prefabPath = "Assets/UI/Prefabs/OutbreakMasterCanvas.prefab";
        if (Directory.Exists("Assets/UI/Prefabs"))
        {
            PrefabUtility.SaveAsPrefabAsset(uiManager.gameObject, prefabPath);
        }
        AssetDatabase.SaveAssets();
        Debug.Log("[Outbreak UI Studio] Desain berhasil disimpan ke Scene dan Prefab!");
    }

    #endregion
}
