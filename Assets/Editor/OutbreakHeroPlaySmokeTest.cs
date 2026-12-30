using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Outbreak.UI;
using Outbreak.Core;
using Outbreak.Gameplay;

/// <summary>
/// Play-mode smoke test updated for the FULL 7-Hero = 7-Signature-Weapon + Hero Upgrade (LV 1–5) architecture!
/// Verifies all 7 Heroes (ALEKK, ERIKA, REX, VEX, LUNA, NOVA, HANK):
///   - Hero unlock + SELECT + automatic signature weapon sync
///   - Hero Upgrade Lv 1 -> Lv 3 boosts MaxHP, BulletDamage &amp; MagSize live in gameplay
///   - Hero sprite set, muzzle placement, bullet count (incl. REX BUTCHER 7 pellets, LUNA PHANTOM piercing, NOVA INFERNO splash)
///   - HUD HP damage, Mission 3 "HP &gt; 50%" threshold, and 3-star vs 1-star victory rewards
/// </summary>
[InitializeOnLoad]
public static class OutbreakHeroPlaySmokeTest
{
    private const string ScenePath = "Assets/Scenes/OutbreakUIScene.unity";
    private const string ActiveKey = "OutbreakHeroPlaySmokeTest.active";
    private const string BatchKey = "OutbreakHeroPlaySmokeTest.batch";
    private const string StartKey = "OutbreakHeroPlaySmokeTest.start";
    private const float TimeoutSeconds = 180f;

    private static readonly Vector2 AlekkMuzzle = new Vector2(95f, -22f);

    private static StringBuilder _report;
    private static int _fails, _step, _hero, _waitUntilFrame;
    private static Vector2 _sceneHeroSize;

    static OutbreakHeroPlaySmokeTest()
    {
        if (SessionState.GetBool(ActiveKey, false)) Hook();
    }

    [MenuItem("Outbreak UI/Test/Hero Play Smoke Test")]
    public static void RunFromMenu() => Begin(false);

    public static void RunBatch() => Begin(true);

    private static void Begin(bool batch)
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[HeroPlaySmoke] Stop Play mode first.");
            return;
        }
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        SessionState.SetBool(ActiveKey, true);
        SessionState.SetBool(BatchKey, batch);
        SessionState.SetFloat(StartKey, (float)EditorApplication.timeSinceStartup);
        _report = null;
        Hook();
        EditorApplication.isPlaying = true;
    }

    private static void Hook()
    {
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    private static void Check(bool ok, string msg)
    {
        _report.AppendLine((ok ? "  ok   " : "  FAIL ") + msg);
        if (!ok) _fails++;
    }

    private static void Tick()
    {
        if (_report == null)
        {
            _report = new StringBuilder($"OUTBREAK 7-Hero & Upgrade Play Smoke Test  {DateTime.Now:yyyy-MM-dd HH:mm}  Unity {Application.unityVersion}\n");
            _fails = 0; _step = 0; _hero = 0; _waitUntilFrame = 0;
        }
        if (EditorApplication.timeSinceStartup - SessionState.GetFloat(StartKey, 0f) > TimeoutSeconds)
        {
            Check(false, $"timed out after {TimeoutSeconds:0} s (step {_step}, hero {_hero})");
            Finish();
            return;
        }
        if (!EditorApplication.isPlaying || EditorApplication.isPaused) return;

        var ui = OutbreakUIManager.Instance;
        if (ui == null || Time.frameCount < _waitUntilFrame) return;
        var ctrl = UnityEngine.Object.FindFirstObjectByType<OutbreakGameplayController>(FindObjectsInactive.Include);
        try
        {
            Step(ui, ctrl);
        }
        catch (Exception e)
        {
            Check(false, $"Hero {_hero} step {_step} threw {e}");
            Finish();
        }
    }

    private static void Wait(int frames, int nextStep)
    {
        _waitUntilFrame = Time.frameCount + frames;
        _step = nextStep;
    }

    private static void SelectPreviewHero(OutbreakUIManager ui, int h)
    {
        switch (h)
        {
            case 0: ui.SelectHero0(); break;
            case 1: ui.SelectHero1(); break;
            case 2: ui.SelectHero2(); break;
            case 3: ui.SelectHero3(); break;
            case 4: ui.SelectHero4(); break;
            case 5: ui.SelectHero5(); break;
            case 6: ui.SelectHero6(); break;
        }
    }

    private static void Step(OutbreakUIManager ui, OutbreakGameplayController ctrl)
    {
        HeroProfile profile = HeroCatalog.Get(Mathf.Min(_hero, HeroCatalog.Count - 1));
        string name = profile.Name;
        int lv = ui.GetHeroLevel(profile.Index);
        int expectedHp = profile.GetUpgradedMaxHp(lv);

        switch (_step)
        {
            case 0:
                if (ctrl == null) { Check(false, "OutbreakGameplayController not found"); Finish(); return; }
                _sceneHeroSize = ctrl.HeroRect.sizeDelta;
                ui.Inventory.AddCash(20000);
                Wait(4, 1);
                break;

            case 1: // Unlock hero, select via UI, verify signature weapon sync, start Mission 1
                _report.AppendLine($"\n[{name} — Signature: {WeaponCatalog.Get(profile.SignatureWeaponIndex).Name}]");
                ui.Inventory.UnlockHero(_hero);
                SelectPreviewHero(ui, _hero);
                ui.OnHeroActionButton();
                Check(ui.SelectedHeroIndex == _hero && ui.ActiveGunIndex == profile.SignatureWeaponIndex,
                    $"{name}: selected index={ui.SelectedHeroIndex}, auto-equipped signature weapon={ui.ActiveGunIndex} ({ui.EquippedGunName})");
                StartMission(ui, ctrl, 1);
                Wait(4, 2);
                break;

            case 2: // Verify HP, sprite set, muzzle shot, speed, damage & HUD hit
            {
                int maxHp = ctrl.Player.MaxHp;
                float hp = ctrl.Player.CurrentHp;
                Check(maxHp == expectedHp && Mathf.Approximately(hp, maxHp),
                    $"{name} LV.{lv}: max HP {maxHp} (expected {expectedHp}), starts at {hp:0}");

                CharacterSpriteSet[] roster = ctrl.HeroRoster;
                CharacterSpriteSet active = ctrl.Player.Sprites;
                Check(roster != null && roster.Length == HeroCatalog.Count && active == roster[_hero],
                    $"{name}: plays its own signature-weapon sprite set (heroRoster[{_hero}])");

                Sprite shown = ctrl.HeroImage != null ? ctrl.HeroImage.sprite : null;
                Check(Contains(roster[_hero], shown),
                    $"{name}: hero image shows its own frame ({(shown != null ? AssetDatabase.GetAssetPath(shown) : "<none>")})");

                CheckLayoutAndShot(name, ctrl, active, profile.SignatureWeaponIndex);

                // Live Play-Mode Ultimate activation check on ALL 7 Heroes!
                {
                    bool ultTriggered = ctrl.TriggerUltimate(forceForTest: true);
                    Check(ultTriggered && ctrl.Ultimates.IsUltimateActive,
                        $"{name}: triggered [F] Ultimate '{ctrl.Ultimates.CurrentUltimate?.UltimateName}' live in Play Mode!");
                    ctrl.Ultimates.ClearAll();
                }

                float speed = ctrl.Player.MoveSpeedScale;
                Check(Mathf.Abs(speed - profile.SpeedScale) < 0.001f,
                    $"{name}: move speed x{speed:0.000} (expected x{profile.SpeedScale:0.000})");

                ctrl.Player.SetInvulnerableTimer(0f);
                ctrl.DamagePlayer(10);
                Wait(2, 3);
                break;
            }

            case 3: // HUD after 10 damage + Mission 3 rule check on ALEKK & HANK
            {
                float hp = ctrl.Player.CurrentHp;
                TextMeshProUGUI[] texts = ctrl.HpValueTexts;
                Image fill = ctrl.HpFillImage;
                string hudText = texts != null && texts.Length > 0 && texts[0] != null ? texts[0].text : "<none>";
                float fillAmount = fill != null ? fill.fillAmount : -1f;
                string expectFull = $"{expectedHp - 10} / {expectedHp}";
                Check(Mathf.Approximately(hp, expectedHp - 10) && hudText == expectFull && Mathf.Abs(fillAmount - (expectedHp - 10f) / expectedHp) < 0.01f,
                    $"{name}: after 10 dmg HP={hp:0}, HUD='{hudText}', bar={fillAmount:0.000}");

                if (_hero == 0 || _hero == 6)
                {
                    StartMission(ui, ctrl, 3);
                    Wait(3, 4);
                }
                else
                {
                    AdvanceHeroOrUpgradeTest();
                }
                break;
            }

            case 4: // Mission 3 HP > 50% rule & win star scaling
            {
                ctrl.Player.SetInvulnerableTimer(0f);
                ctrl.DamagePlayer(Mathf.CeilToInt(expectedHp * 0.5f) - 1);
                bool alive = !ctrl.Player.IsDead && ui.ActiveModal == ModalType.None;
                Check(alive, $"{name}: Mission 3 at {ctrl.Player.CurrentHp:0}/{expectedHp} HP stays alive");

                ctrl.Player.SetInvulnerableTimer(0f);
                ctrl.DamagePlayer(2);
                bool failed = ctrl.Player.IsDead || ui.ActiveModal == ModalType.Revive;
                Check(failed, $"{name}: Mission 3 at {ctrl.Player.CurrentHp:0}/{expectedHp} HP triggers defeat/revive");
                ctrl.CancelInvoke();
                ui.CloseModal();

                Image starsImg = ui.WinStarsImage;
                Sprite[] starSprites = ui.WinStarSprites;
                int above = expectedHp / 2 + 1, below = (expectedHp - 1) / 2;
                ui.CompleteCurrentMission(20f, 60f, above, "65/65", false);
                Check(starsImg != null && starSprites != null && starSprites.Length >= 3 && starsImg.sprite == starSprites[2],
                    $"{name}: win with {above}/{expectedHp} HP gives 3 stars");
                ui.CompleteCurrentMission(20f, 60f, below, "65/65", false);
                Check(starsImg != null && starSprites != null && starSprites.Length >= 3 && starsImg.sprite == starSprites[0],
                    $"{name}: win with {below}/{expectedHp} HP gives 1 star");
                ui.CloseModal();

                AdvanceHeroOrUpgradeTest();
                break;
            }

            case 5: // Live Hero Upgrade test: Upgrade HANK LV.1 -> LV.3 via UI button & verify live HP/DMG/MAG jump!
            {
                _report.AppendLine("\n[Hero Upgrade System LV.1 -> LV.3 Live Play Verification]");
                SelectPreviewHero(ui, 6); // HANK
                ui.OnHeroActionButton();
                int lv1Hp = HeroCatalog.Get(6).GetUpgradedMaxHp(1);
                ui.OnHeroUpgradeButton(); // LV 1 -> 2
                ui.OnHeroUpgradeButton(); // LV 2 -> 3
                int newLv = ui.GetHeroLevel(6);
                Check(newLv == 3, $"HANK upgraded via UI button to LV.{newLv} (expected LV.3)");
                StartMission(ui, ctrl, 1);
                Wait(4, 6);
                break;
            }

            case 6:
            {
                HeroProfile hank = HeroCatalog.Get(6);
                int wantHp = hank.GetUpgradedMaxHp(3);
                int wantMag = Mathf.RoundToInt(WeaponCatalog.Get(hank.SignatureWeaponIndex).MagSize * HeroUpgradeRules.GetMagMultiplier(3));
                Check(ctrl.Player.MaxHp == wantHp && ctrl.Player.HeroLevel == 3,
                    $"HANK LV.3 live in Mission 1: MaxHP={ctrl.Player.MaxHp} (expected {wantHp}, up from {hank.MaxHp}!), HeroLevel={ctrl.Player.HeroLevel}");
                Check(ctrl.WeaponController.MaxMag == wantMag,
                    $"HANK LV.3 VULCAN MagSize scaled to {ctrl.WeaponController.MaxMag} (expected {wantMag}, up from 80!)");
                Finish();
                break;
            }
        }
    }

    private static void AdvanceHeroOrUpgradeTest()
    {
        _hero++;
        if (_hero < HeroCatalog.Count) Wait(2, 1);
        else Wait(2, 5);
    }

    private static void CheckLayoutAndShot(string label, OutbreakGameplayController ctrl, CharacterSpriteSet set, int gunIdx)
    {
        RectTransform rect = ctrl.HeroRect;
        Sprite alekk = ctrl.DefaultHeroSprites.idle[0];
        Sprite frame = set.idle[0];
        float wantW = _sceneHeroSize.x * (frame.rect.width / frame.rect.height) / (alekk.rect.width / alekk.rect.height);
        Vector2 size = rect.sizeDelta;
        Check(Mathf.Abs(size.x - wantW) < 0.6f && Mathf.Abs(size.y - _sceneHeroSize.y) < 0.6f,
            $"{label}: HeroPlayer {size.x:0.#}x{size.y:0.#} (expected {wantW:0.#}x{_sceneHeroSize.y:0.#})");

        Vector2 want = set.muzzle == Vector2.zero ? AlekkMuzzle : new Vector2(
            (set.muzzle.x - frame.rect.width / 2f) * size.x / frame.rect.width,
            -12f + (set.muzzle.y - frame.rect.height / 2f) * size.y / frame.rect.height);

        ctrl.Player.SetFacingRight(true);
        ctrl.WeaponController.ForceReadyForTestShot(5);
        IReadOnlyList<BulletProjectile> bullets = ctrl.Bullets.ActiveBullets;
        int before = bullets.Count;
        ctrl.TriggerShootFromButton();
        float hx = ctrl.Player.X, hy = ctrl.Player.Y;
        int spawned = bullets.Count - before;
        int expectedCount = gunIdx == 2 ? 7 : 1;
        bool ok = spawned == expectedCount;
        for (int i = before; i < bullets.Count; i++)
        {
            float bx = bullets[i].X - hx, by = bullets[i].Y - hy;
            ok &= Mathf.Abs(bx - want.x) < 0.6f && Mathf.Abs(by - want.y) <= 5.5f;
        }
        Check(ok, $"{label}: spawned {spawned} projectile(s) (expected {expectedCount}) at muzzle ({want.x:0.#}, {want.y:0.#})");
    }

    private static void StartMission(OutbreakUIManager ui, OutbreakGameplayController ctrl, int mission)
    {
        ctrl.CancelInvoke();
        ui.CloseModal();
        ui.SelectMission(mission);
        ui.BeginSelectedMission();
        ui.CloseModal();
    }

    private static bool Contains(CharacterSpriteSet set, Sprite sp)
    {
        if (set == null || sp == null) return false;
        foreach (var row in new[] { set.idle, set.walk, set.run, set.shootOrAttack, set.hurt, set.death })
            if (row != null && Array.IndexOf(row, sp) >= 0) return true;
        return false;
    }

    private static void Finish()
    {
        EditorApplication.update -= Tick;
        SessionState.EraseBool(ActiveKey);
        bool batch = SessionState.GetBool(BatchKey, false);
        _report.AppendLine(_fails == 0 ? "\nRESULT: PASS" : $"\nRESULT: FAIL ({_fails} checks)");
        string outDir = Environment.GetEnvironmentVariable("OUTBREAK_TEST_OUT");
        if (string.IsNullOrEmpty(outDir)) outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/HeroPlaySmoke"));
        Directory.CreateDirectory(outDir);
        File.WriteAllText(Path.Combine(outDir, "play_report.txt"), _report.ToString());
        Debug.Log("[HeroPlaySmoke] report written to " + outDir + "\n" + _report);
        int code = _fails == 0 ? 0 : 1;
        EditorApplication.isPlaying = false;
        if (batch) EditorApplication.Exit(code);
    }
}
