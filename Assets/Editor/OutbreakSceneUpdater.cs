using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using UnityEngine;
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
        EditorSceneManager.OpenScene("Assets/Scenes/OutbreakUIScene.unity", OpenSceneMode.Single);
        var uiManager = Object.FindFirstObjectByType<OutbreakUIManager>(FindObjectsInactive.Include);
        if (uiManager == null) throw new System.Exception("[OutbreakUI] OutbreakUIManager not found in OutbreakUIScene");
        ApplyAndSave(uiManager);
    }

    private static int ApplyAndSave(OutbreakUIManager uiManager)
    {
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
        changes += ApplyHeroRoster(root, uiManager);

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
        var displays = new List<Image>();
        foreach (var img in root.GetComponentsInChildren<Image>(true))
        {
            if (img.sprite == null || System.Array.IndexOf(arts, img.sprite) < 0) continue;
            if (heroesScreen != null && img.transform.IsChildOf(heroesScreen)) continue;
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
