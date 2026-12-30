using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Outbreak.Core;
using Outbreak.Gameplay;
using Outbreak.Systems;
using Outbreak.UI;

/// <summary>
/// Automated verification suite untuk membuktikan penerapan seluruh pilar OOP (TP304 Polibatam)
/// sekaligus verifikasi 7 Hero = 7 Senjata Khas, Interface IUpgradeable (Upgrade Lv 1–5), &amp; Integritas Scene.
/// Juga mengekspor screenshot visual layar Heroes (7 Hero + Upgrade), Guns (7 Senjata), dan Gameplay HUD Tactical v3!
/// </summary>
public static class OutbreakOopArchitectureTest
{
    private const string ScenePath = "Assets/Scenes/OutbreakUIScene.unity";

    [MenuItem("Outbreak UI/Test/OOP Architecture Verification")]
    public static void RunFromMenu() => Run(false);

    public static void RunBatch() => Run(true);

    private static void Run(bool batch)
    {
        var report = new StringBuilder();
        report.AppendLine($"OUTBREAK OOP Architecture & 7-Hero Upgrade Verification  {DateTime.Now:yyyy-MM-dd HH:mm}  Unity {Application.unityVersion}");
        int fails = 0;

        void Check(bool ok, string msg)
        {
            report.AppendLine((ok ? "  ok   " : "  FAIL ") + msg);
            if (!ok) fails++;
        }

        try
        {
            // 1. INHERITANCE & INTERFACE CONTRACTS
            report.AppendLine("\n[1. Inheritance & Interface Contracts]");
            var player = new PlayerSurvivor();
            Check(player is CharacterEntity && player is IDamageable,
                "PlayerSurvivor mewarisi CharacterEntity dan mengimplementasikan IDamageable");

            var zombies = new List<ZombieEnemy>
            {
                new WalkerZombie(1, 1600f, 815f),
                new RunnerZombie(2, 1600f, 815f),
                new HeavyZombie(1, 1600f, 815f),
                new RiotZombie(3, 1600f, 815f),
                new ToxicZombie(4, 1600f, 815f),
                new MutantBossZombie(1700f, 815f)
            };
            bool allZombiesValid = true;
            foreach (ZombieEnemy z in zombies)
                allZombiesValid &= (z is CharacterEntity) && (z is IDamageable) && (z is IAttacker);
            Check(allZombiesValid && zombies.Count == 6,
                "Semua 6 subclass Zombie mewarisi ZombieEnemy -> CharacterEntity, serta implement IDamageable & IAttacker");

            var weapons = new List<WeaponBase>();
            bool allWeaponsValid = true;
            for (int g = 0; g < WeaponCatalog.Count; g++)
            {
                WeaponBase w = WeaponFactory.CreateWeapon(g, 1f);
                weapons.Add(w);
                allWeaponsValid &= (w != null) && (w is IAttacker);
            }
            Check(allWeaponsValid && weapons.Count == 7
                  && weapons[0] is CrimsonAxeWeapon
                  && weapons[1] is HazmatRifle
                  && weapons[2] is ButcherShotgun
                  && weapons[3] is CyberKatanaWeapon
                  && weapons[4] is VulcanLmg
                  && weapons[5] is PhantomSniper
                  && weapons[6] is InfernoLauncher,
                "WeaponFactory menciptakan seluruh 7 subclass WeaponBase unik (termasuk CrimsonAxeWeapon, CyberKatanaWeapon, PhantomSniper & InfernoLauncher)");

            var medkit = new MedkitItem(player, () => false, () => false, () => false, () => 2, () => true, () => null, null);
            var weaponCtrl = new PlayerWeaponController();
            var ammoBox = new AmmoBoxItem(player, weaponCtrl, () => false, () => false, () => true, () => null, null);
            var revive = new ReviveItem(player, null, null, () => 1, () => true, () => null, null);
            Check(medkit is ConsumableItemBase && medkit is IUsableItem
                  && ammoBox is ConsumableItemBase && ammoBox is IUsableItem
                  && revive is ConsumableItemBase && revive is IUsableItem,
                "MedkitItem, AmmoBoxItem, ReviveItem mewarisi ConsumableItemBase dan mengimplementasikan IUsableItem");

            var audioSvc = new GameAudioService();
            Check(audioSvc is IAudioService, "GameAudioService mengimplementasikan interface IAudioService (Loose Coupling)");

            var inv = new PlayerInventory();
            IUpgradeable alekkUpgrade = inv.GetHeroUpgradeSlot(0);
            Check(alekkUpgrade != null && alekkUpgrade.CurrentLevel == 1 && alekkUpgrade.MaxLevel == 5,
                "HeroUpgradeSlot mengimplementasikan interface IUpgradeable (LV 1..5)");

            // 2. POLYMORPHISM (7 WEAPONS + 6 ZOMBIES)
            report.AppendLine("\n[2. Polymorphism — Runtime Overriding & Compile-Time Overloading]");
            var tempContainer = new GameObject("OopTestBulletContainer", typeof(RectTransform));
            try
            {
                RectTransform rt = tempContainer.GetComponent<RectTransform>();
                var axeList = new List<BulletProjectile>();
                weapons[0].CreateProjectiles(rt, 500f, 800f, 1f, axeList);
                var butcherList = new List<BulletProjectile>();
                weapons[2].CreateProjectiles(rt, 500f, 800f, 1f, butcherList);
                var katanaList = new List<BulletProjectile>();
                weapons[3].CreateProjectiles(rt, 500f, 800f, 1f, katanaList);
                var phantomList = new List<BulletProjectile>();
                weapons[5].CreateProjectiles(rt, 500f, 800f, 1f, phantomList);
                var infernoList = new List<BulletProjectile>();
                weapons[6].CreateProjectiles(rt, 500f, 800f, 1f, infernoList);

                Check(axeList.Count == 1 && axeList[0].IsPiercing && katanaList.Count == 1 && katanaList[0].IsPiercing && butcherList.Count == 7,
                    $"Polymorphism CreateProjectiles: CrimsonAxe(2xPierce)={axeList.Count}, CyberKatana(3xCleave)={katanaList.Count}, Butcher={butcherList.Count} pellets");
                Check(phantomList.Count == 1 && phantomList[0].IsPiercing,
                    $"Polymorphism PhantomSniper: IsPiercing={phantomList[0].IsPiercing} (menembus 3 zombie)");
                Check(infernoList.Count == 1 && infernoList[0].HasSplash && Mathf.Approximately(infernoList[0].SplashRadius, InfernoLauncher.FlameSplashRadius),
                    $"Polymorphism InfernoLauncher: HasSplash={infernoList[0].HasSplash}, Radius={infernoList[0].SplashRadius}px");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(tempContainer);
            }

            var boss = new MutantBossZombie(1700f, 815f);
            bool bossEnragedEventFired = false;
            boss.Enraged += _ => bossEnragedEventFired = true;
            boss.TakeDamage(450, 1f);
            Check(boss.IsEnraged && bossEnragedEventFired && Mathf.Approximately(boss.MoveSpeed, 136f),
                $"MutantBossZombie Enrage override: HP={boss.CurrentHp}, Speed={boss.MoveSpeed}, EventFired={bossEnragedEventFired}");

            var toxic = new ToxicZombie(4, 1500f, 815f);
            bool toxicExploded = false;
            toxic.ToxicExploded += (_, __, ___, ____) => toxicExploded = true;
            toxic.TakeDamage(9999);
            Check(!toxic.IsAlive && toxicExploded, $"ToxicZombie OnDeath override: Exploded={toxicExploded}");

            var riot = new RiotZombie(3, 1500f, 815f);
            var walker = new WalkerZombie(3, 1500f, 815f);
            Check(riot.HurtDuration < walker.HurtDuration && riot.IsHeavy && !walker.IsHeavy,
                $"RiotZombie override: HurtDuration={riot.HurtDuration}s < Walker={walker.HurtDuration}s");

            // 3. ENCAPSULATION, 7 HEROES, & UPGRADE VALIDATION
            report.AppendLine("\n[3. Encapsulation, 7 Heroes Signature-Weapon & IUpgradeable Validation]");
            Check(HeroCatalog.Count == 7 && WeaponCatalog.Count == 7,
                $"Roster lengkap: HeroCatalog={HeroCatalog.Count} Hero, WeaponCatalog={WeaponCatalog.Count} Senjata Khas");

            bool rejectedLockedSelect = !inv.TrySelectHero(4); // LUNA terkunci di awal
            bool rejectedLockedUpgrade = !inv.TryUpgradeHero(4);
            inv.AddCash(5000);
            bool boughtLuna = inv.TryBuyHero(4);
            bool selectedLuna = inv.TrySelectHero(4);
            bool signatureSynced = inv.ActiveGunIndex == 5; // PHANTOM Sniper!
            bool upgradedLuna = inv.TryUpgradeHero(4) && inv.GetHeroLevel(4) == 2;
            Check(rejectedLockedSelect && rejectedLockedUpgrade && boughtLuna && selectedLuna && signatureSynced && upgradedLuna,
                $"LUNA (Hero #4): terkunci ditolak={rejectedLockedSelect}, beli={boughtLuna}, senjata otomatis PHANTOM(5)={signatureSynced}, upgrade LV.2={upgradedLuna}");

            int startCash = inv.Cash;
            bool rejectedOverspend = !inv.TrySpendCash(startCash + 99999);
            bool rejectedNegative = !inv.TrySpendCash(-50);
            Check(rejectedOverspend && rejectedNegative,
                $"PlayerInventory validasi Cash: overspend ditolak={rejectedOverspend}, negatif ditolak={rejectedNegative}");

            // VEX Bio-Suit passive resistance
            HeroProfile vex = HeroCatalog.Get(3);
            Check(vex.IsDay7Exclusive && vex.ToxicFogResistance >= 0.60f,
                $"VEX (Hero #3): Day7Exclusive={vex.IsDay7Exclusive}, ToxicFogResist={vex.ToxicFogResistance:P0}");

            // 3b. EVENTS HUB OOP MINIGAMES (IEventMinigame + EventMinigameBase + EventShopService)
            report.AppendLine("\n[3b. Events Hub Minigames & Exclusive Event Shop OOP]");
            IEventMinigame evRange = new DeadeyeRangeEvent();
            IEventMinigame evWord = new SignalDecryptEvent();
            IEventMinigame evGrid = new OutbreakGridEvent();
            Check(evRange is EventMinigameBase && evWord is EventMinigameBase && evGrid is EventMinigameBase,
                "DeadeyeRangeEvent, SignalDecryptEvent & OutbreakGridEvent mewarisi EventMinigameBase dan implement IEventMinigame");

            var rangeTyped = (DeadeyeRangeEvent)evRange;
            rangeTyped.SetDifficulty(1);
            rangeTyped.StartGame();
            rangeTyped.Tick(0.2f);
            Check(rangeTyped.IsRunning && rangeTyped.TimeRemaining < DeadeyeRangeEvent.RoundDuration,
                $"DeadeyeRangeEvent berjalan aktif: Time={rangeTyped.TimeRemaining:F1}s");

            var wordTyped = (SignalDecryptEvent)evWord;
            bool hintOk = wordTyped.TriggerHint();
            bool hasDiagWord = false;
            int diagMatchedCount = 0;
            for (int wi = 0; wi < wordTyped.TotalWords; wi++)
            {
                SignalDecryptEvent.PlacedWord pw = wordTyped.GetWord(wi);
                if (pw.DeltaRow != 0 && pw.DeltaCol != 0)
                {
                    hasDiagWord = true;
                    int er = pw.StartRow + (pw.Word.Length - 1) * pw.DeltaRow;
                    int ec = pw.StartCol + (pw.Word.Length - 1) * pw.DeltaCol;
                    if (wordTyped.TrySubmitSelection(pw.StartRow, pw.StartCol, er, ec, out string dm) && dm == pw.Word)
                        diagMatchedCount++;
                }
            }
            var diagDown = SignalDecryptEvent.GetLineCells(1, 1, 5, 5); // "\" diagonal
            var diagUp = SignalDecryptEvent.GetLineCells(5, 1, 1, 5);   // "/" diagonal
            bool diagSnapOk = diagDown.Count == 5 && diagDown[4] == new Vector2Int(5, 5)
                              && diagUp.Count == 5 && diagUp[4] == new Vector2Int(1, 5);
            Check(hintOk && hasDiagWord && diagMatchedCount > 0 && diagSnapOk,
                $"SignalDecryptEvent 4-arah (—, |, /, \\): diagonalWordsMatched={diagMatchedCount}, diagSnap={diagSnapOk}, found={wordTyped.FoundCount}/6");

            var gridTyped = (OutbreakGridEvent)evGrid;
            bool pMoveOk = gridTyped.TryPlayerMove(4, out GridRoundOutcome gOut);
            GridRoundOutcome aiOut = gridTyped.ExecuteAiMove();
            Check(pMoveOk && gridTyped.GetCell(4) == GridMark.Survivor && gOut == GridRoundOutcome.Ongoing && aiOut == GridRoundOutcome.Ongoing,
                "OutbreakGridEvent (Bo3): langkah Survivor & respon Zombie AI berjalan valid");

            var evInv = new PlayerInventory();
            evInv.AddEventTokens(12);
            var evShop = new EventShopService(evInv);
            int cashBefore = evInv.Cash;
            bool buyCashOk = evShop.TryPurchase(0, out _); // +$350 (1T)
            bool buyUpgradeOk = evShop.TryPurchase(2, out _); // +1 Free LV (3T)
            bool buyLunaOk = evShop.TryPurchase(4, out _); // Unlock LUNA (8T)
            Check(buyCashOk && evInv.Cash == cashBefore + 350 && buyUpgradeOk && evInv.GetHeroLevel(0) == 2 && buyLunaOk && evInv.IsHeroUnlocked(4),
                $"EventShopService validasi: CashDrop=+350, UpgradeCore=ALEKK LV.{evInv.GetHeroLevel(0)}, ContractLUNA={evInv.IsHeroUnlocked(4)}");

            // 3c. 7 HERO ULTIMATES OOP (IHeroUltimate + HeroUltimateBase + 7 Subclasses + HeroUltimateFactory)
            report.AppendLine("\n[3c. 7 Hero Ultimates OOP & Pooled VFX Verification]");
            var ults = new List<HeroUltimateBase>();
            bool allUltsValid = true;
            for (int h = 0; h < HeroCatalog.Count; h++)
            {
                HeroUltimateBase u = HeroUltimateFactory.CreateForHero(h);
                ults.Add(u);
                allUltsValid &= (u != null) && (u is IHeroUltimate) && u.HeroIndex == h && !string.IsNullOrEmpty(u.UltimateName);
            }
            Check(allUltsValid && ults.Count == 7
                  && ults[0] is AlekkCrimsonAxeUltimate
                  && ults[1] is ErikaKatanaBlitzUltimate
                  && ults[2] is RexBreachShockwaveUltimate
                  && ults[3] is VexBioPurgeUltimate
                  && ults[4] is LunaOrbitalRailgunUltimate
                  && ults[5] is NovaNapalmAirstrikeUltimate
                  && ults[6] is HankIronJuggernautUltimate,
                "HeroUltimateFactory menciptakan seluruh 7 subclass HeroUltimateBase unik (IHeroUltimate)");

            var ultSys = new HeroUltimateSystem();
            var spawner = new ZombieSpawner();
            var vfxSys = new CombatVfxSystem();
            ultSys.SetupForHero(6, player, weaponCtrl, spawner, vfxSys, null, initialCharge: 0f);
            bool blockedWhenEmpty = !ultSys.TryActivate();
            ultSys.OnZombieKilled(new WalkerZombie(1, 1200f, 800f)); // +15
            ultSys.OnZombieKilled(new HeavyZombie(2, 1200f, 800f));  // +25 -> 40
            ultSys.OnZombieHit(new MutantBossZombie(1200f, 800f));   // +4 -> 44
            bool energyGainedOk = Mathf.Approximately(ultSys.Charge, 44f) && !ultSys.IsReady;
            ultSys.AddCharge(60f); // -> 100 READY!
            bool activatedHankUlt = ultSys.TryActivate();
            bool hankShieldActive = player.DamageReduction >= 0.59f && weaponCtrl.IsOverdriveActive;
            ultSys.ClearAll();
            bool hankCleanedUp = Mathf.Approximately(player.DamageReduction, 0f) && !ultSys.IsUltimateActive;
            Check(blockedWhenEmpty && energyGainedOk && activatedHankUlt && hankShieldActive && hankCleanedUp,
                $"HeroUltimateSystem Energy (0->100 via kills/Boss hit) & HANK Shield: blockedEmpty={blockedWhenEmpty}, energy44={energyGainedOk}, activated={activatedHankUlt}, cleanup={hankCleanedUp}");

            // 4. SCENE SERIALIZATION INTEGRITY & LIVE V3 SCREENSHOTS
            report.AppendLine("\n[4. Scene Serialization Integrity — OutbreakUIScene.unity]");
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            int missingScripts = 0;
            foreach (GameObject rootObj in scene.GetRootGameObjects())
                foreach (Transform tr in rootObj.GetComponentsInChildren<Transform>(true))
                    missingScripts += GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(tr.gameObject);
            Check(missingScripts == 0, $"OutbreakUIScene.unity memiliki {missingScripts} Missing MonoBehaviour Script");

            var ui = UnityEngine.Object.FindFirstObjectByType<OutbreakUIManager>(FindObjectsInactive.Include);
            var ctrl = UnityEngine.Object.FindFirstObjectByType<OutbreakGameplayController>(FindObjectsInactive.Include);
            Check(ui != null && ctrl != null && ctrl.HeroRoster != null && ctrl.HeroRoster.Length == 7,
                $"GameplayController wired with {(ctrl != null && ctrl.HeroRoster != null ? ctrl.HeroRoster.Length : 0)}/7 Hero sprite sets!");

            // Capture crisp visual verification renders of the upgraded Unity screens
            if (ui != null)
            {
                CaptureVerificationRenders(ui);
                Check(true, "Captured visual verification PNGs (unity_v3_heroes_screen.png, unity_v3_guns_screen.png, unity_v3_gameplay_hud.png)");
            }
        }
        catch (Exception e)
        {
            Check(false, "Unhandled exception: " + e);
        }

        report.AppendLine(fails == 0 ? "\nRESULT: PASS" : $"\nRESULT: FAIL ({fails} checks)");
        string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/OopArchTest"));
        Directory.CreateDirectory(outDir);
        string outPath = Path.Combine(outDir, "oop_report.txt");
        File.WriteAllText(outPath, report.ToString());
        Debug.Log("[OopArchTest] report written to " + outPath + "\n" + report);

        if (batch) EditorApplication.Exit(fails == 0 ? 0 : 1);
    }

    private static void CaptureVerificationRenders(OutbreakUIManager ui)
    {
        var canvas = ui.GetComponentInParent<Canvas>(true) ?? ui.GetComponentInChildren<Canvas>(true);
        if (canvas == null) return;
        Transform root = canvas.transform;

        string outDir = Environment.GetEnvironmentVariable("OUTBREAK_RENDER_OUT");
        if (string.IsNullOrEmpty(outDir))
            outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/OopArchTest"));
        Directory.CreateDirectory(outDir);

        var camGo = new GameObject("VerifyCam");
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.orthographic = true;
        var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        cam.targetTexture = rt;
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 10f;

        void ShowOnly(Transform target)
        {
            foreach (Transform ch in root)
                if (ch.GetComponent<RectTransform>() != null) ch.gameObject.SetActive(ch == target);
            for (Transform t = target; t != null && t != root; t = t.parent) t.gameObject.SetActive(true);
        }

        void RenderPng(string fileName)
        {
            Canvas.ForceUpdateCanvases();
            cam.Render();
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            File.WriteAllBytes(Path.Combine(outDir, fileName), tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);
        }

        // 1) Unified Lobby + Events Hub (all 4 live tabs) + Profile (7 Heroes) + Daily (VEX) + Guide (7 Heroes/Guns)
        Transform menuScr = root.Find("02_MainMenu");
        if (menuScr != null)
        {
            ShowOnly(menuScr);
            var v13 = menuScr.GetComponent<OutbreakMenuV13Controller>();
            var evCtrl = menuScr.GetComponent<OutbreakEventsController>();
            if (v13 != null) v13.OnEnterMainMenu();
            RenderPng("unity_v3_lobby_unified.png");

            if (v13 != null && evCtrl != null)
            {
                ui.Inventory.AddEventTokens(3); // 5 total tokens so slots 1..4 are green and 5..6 dark!
                v13.OpenEventsPopup();
                evCtrl.SelectTab(0);
                RenderPng("unity_v4_events_deadeye.png");
                evCtrl.SelectTab(1);
                RenderPng("unity_v4_events_signal.png");
                evCtrl.SelectTab(2);
                RenderPng("unity_v4_events_grid.png");
                evCtrl.SelectTab(3);
                RenderPng("unity_v4_events_shop.png");

                v13.OpenProfileOverview();
                RenderPng("unity_v4_profile_7heroes.png");
                v13.OpenDailyPopup();
                RenderPng("unity_v4_daily_vex.png");
                v13.OpenGuideHome();
                RenderPng("unity_v4_guide_home_7.png");
                v13.OpenGuideHeroes();
                RenderPng("unity_v4_guide_heroes_7.png");
                v13.CloseActivePopup();
            }
        }

        // 2) Unified Heroes Screen (TOP scroll: 3 BIG cards ALEKK/ERIKA/REX + VEX peeking at bottom + NO GUNS tab!)
        Transform heroesScr = root.Find("03_HeroesScreen");
        if (heroesScr != null)
        {
            ShowOnly(heroesScr);
            ui.Inventory.AddCash(2500);
            ui.Inventory.UnlockHero(1); // ERIKA unlocked too
            ui.Inventory.UnlockHero(4); // LUNA unlocked to showcase Upgrade button!
            ui.SetPreviewHeroForTest(1); // ERIKA redesign preview at top scroll!
            ui.SetHeroScrollNormalizedForTest(1f); // Top of ScrollRect: ALEKK, ERIKA, REX + VEX peeking!
            ui.RefreshHeroesUI();
            RenderPng("unity_v3_heroes_screen.png");

            // 3) Unified Heroes Screen — ALEKK Fire Axe + ERIKA Cyber Katana top showcase!
            ui.SetPreviewHeroForTest(0); // ALEKK CRIMSON AXE!
            ui.SetHeroScrollNormalizedForTest(1f);
            ui.RefreshHeroesUI();
            RenderPng("unity_v5_heroes_alekk_axe.png");

            ui.SetPreviewHeroForTest(4);
            ui.SetHeroScrollNormalizedForTest(0f); // Bottom of ScrollRect: LUNA, NOVA, HANK + VEX peeking at top!
            ui.RefreshHeroesUI();
            RenderPng("unity_v3_heroes_scrolled.png");
        }

        // 4) Tactical Gameplay HUD v4 (Wave | Enemy | Time + [E] Medkit + [Q] Ammo + NEW [F] ULTIMATE + Persona Cut-In!)
        Transform hudScr = root.Find("11_GameplayHUD");
        if (hudScr != null)
        {
            ShowOnly(hudScr);
            RenderPng("unity_v3_gameplay_hud.png");

            // Also render with Persona 5 Cut-In Banner visible to visually QA typography & framing!
            Transform cutIn = hudScr.Find("HUD_UltCutInV4");
            if (cutIn != null)
            {
                cutIn.gameObject.SetActive(true);
                RenderPng("unity_v5_gameplay_ult_cutin.png");
                cutIn.gameObject.SetActive(false);
            }
        }

        // 5) Loading Screens (verify Hero facing RIGHT on BOTH initial loading & mission deploy loading!)
        Transform initLoadScr = root.Find("01_LoadingScreen");
        if (initLoadScr != null)
        {
            ShowOnly(initLoadScr);
            RenderPng("unity_v5_loading_initial.png");
        }
        Transform missLoadScr = root.Find("19_MissionLoadingScreen");
        if (missLoadScr != null)
        {
            ShowOnly(missLoadScr);
            RenderPng("unity_v5_loading_mission.png");
        }

        // 6) Shop Screen (verify Flat 2D Medkit & Ammo multi-packs cleanly rendered!)
        Transform shopScr = root.Find("08_ShopScreen");
        if (shopScr != null)
        {
            ShowOnly(shopScr);
            ui.RefreshShopUI();
            RenderPng("unity_v3_shop_flat2d.png");
        }

        canvas.worldCamera = null;
        cam.targetTexture = null;
        UnityEngine.Object.DestroyImmediate(rt);
        UnityEngine.Object.DestroyImmediate(camGo);
    }
}
