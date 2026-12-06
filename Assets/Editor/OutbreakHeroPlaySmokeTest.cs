using System;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Outbreak.UI;

/// <summary>
/// Play mode smoke test for the hero roster. For ALEKK, ERIKA and HANK it presses SELECT on the Heroes screen, starts
/// Mission 1 and Mission 3, and checks max HP, the frames the hero is drawn with, where a shot leaves the gun, the speed
/// and damage scale, the HUD after a hit, the Mission 3 "HP > 50%" rule and the win stars. Then, for every hero + gun
/// frame set (e.g. ERIKA BUTCHER), it equips that gun and checks the frames, the HeroPlayer width and the shot again,
/// and finally that ALEKK with LUCKY gets his own size and muzzle back. Play mode changes are thrown away, nothing is saved.
///
/// Batch (no -quit: the editor must stay alive for Play mode, the test exits Unity itself):
///   Unity.exe -batchmode -projectPath . -executeMethod OutbreakHeroPlaySmokeTest.RunBatch -logFile &lt;file&gt;
///   (optional env OUTBREAK_TEST_OUT = output folder, default Temp/HeroPlaySmoke). Exit code 1 if a check fails.
/// </summary>
[InitializeOnLoad]
public static class OutbreakHeroPlaySmokeTest
{
    private const string ScenePath = "Assets/Scenes/OutbreakUIScene.unity";
    private const string ActiveKey = "OutbreakHeroPlaySmokeTest.active";
    private const string BatchKey = "OutbreakHeroPlaySmokeTest.batch";
    private const string StartKey = "OutbreakHeroPlaySmokeTest.start";
    private const float TimeoutSeconds = 180f;
    private static readonly string[] Heroes = { "ALEKK", "ERIKA", "HANK" };
    // Expected values, kept apart from OutbreakUIManager on purpose so a wrong table there shows up here
    private static readonly int[] Hp = { 100, 80, 160 };
    private static readonly int[] Atk = { 40, 55, 60 };
    private static readonly int[] Spd = { 235, 280, 180 };
    private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    private static readonly string[] Guns = { "LUCKY", "HAZMAT", "BUTCHER" };
    private static readonly Vector2 AlekkMuzzle = new Vector2(95f, -22f); // the controller's default, from (_heroX, _heroY)

    private static StringBuilder _report;
    private static int _fails, _step, _hero, _waitUntilFrame, _baseDamage, _gunSet;
    private static Vector2 _sceneHeroSize;
    private static System.Collections.Generic.List<int> _gunSets; // heroGunRoster indexes (hero * 3 + gun) that have frames

    static OutbreakHeroPlaySmokeTest()
    {
        // In case entering Play mode reloads the domain, pick the run back up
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
        if (!batch && EditorSceneManager.GetActiveScene().isDirty && !EditorUtility.DisplayDialog("Hero play smoke test",
                "The test reopens OutbreakUIScene without saving it. Unsaved changes in the open scene would be lost. Continue?", "Continue", "Cancel"))
            return;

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
            _report = new StringBuilder($"OUTBREAK hero play smoke test  {DateTime.Now:yyyy-MM-dd HH:mm}  Unity {Application.unityVersion}\n");
            _fails = 0; _step = 0; _hero = 0; _waitUntilFrame = 0; _baseDamage = 0; _gunSet = 0; _gunSets = null;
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
            Check(false, $"{Heroes[Mathf.Clamp(_hero, 0, 2)]} step {_step} threw {e}");
            Finish();
        }
    }

    private static void Wait(int frames, int nextStep)
    {
        _waitUntilFrame = Time.frameCount + frames;
        _step = nextStep;
    }

    private static void Step(OutbreakUIManager ui, OutbreakGameplayController ctrl)
    {
        int heroIdx = Mathf.Min(_hero, Heroes.Length - 1); // steps 5+ run after the hero loop
        string name = Heroes[heroIdx];
        int max = Hp[heroIdx];
        switch (_step)
        {
            case 0: // let Awake/Start run
                if (ctrl == null) { Check(false, "OutbreakGameplayController not found"); Finish(); return; }
                _sceneHeroSize = Get<RectTransform>(ctrl, "heroRect").sizeDelta;
                Wait(5, 1);
                break;

            case 1: // Heroes screen: preview the hero, press SELECT, start Mission 1
                _report.AppendLine($"\n[{name}]");
                if (_hero == 0) ui.SelectHero0(); else if (_hero == 1) ui.SelectHero1(); else ui.SelectHero2();
                ui.OnHeroActionButton();
                Check(ui.SelectedHeroIndex == _hero, $"{name}: SELECT makes it the selected hero (index {ui.SelectedHeroIndex})");
                StartMission(ui, ctrl, 1);
                Wait(5, 2);
                break;

            case 2: // stats and frames in a running mission
            {
                int maxHp = Get<int>(ctrl, "_maxHp");
                float hp = Get<float>(ctrl, "_currentHp");
                Check(maxHp == max && Mathf.Approximately(hp, maxHp), $"{name}: max HP {maxHp} (expected {max}), starts at {hp:0}");

                var roster = Get<CharacterSpriteSet[]>(ctrl, "heroRoster");
                var active = Get<CharacterSpriteSet>(ctrl, "_activeHeroSprites");
                Check(roster != null && roster.Length == 3 && active == roster[_hero], $"{name}: plays with its own sprite set (roster[{_hero}])");
                Sprite shown = Get<Image>(ctrl, "heroImage")?.sprite;
                int owner = -1;
                for (int i = 0; roster != null && i < roster.Length; i++) if (Contains(roster[i], shown)) owner = owner == -1 ? i : -2;
                string path = shown != null ? AssetDatabase.GetAssetPath(shown) : "<none>";
                Check(owner == _hero, $"{name}: hero image shows its own frame ({path})");
                CheckLayoutAndShot(name, ctrl, active);

                float speed = Get<float>(ctrl, "_moveSpeedScale");
                float wantSpeed = Spd[_hero] / 235f;
                Check(Mathf.Abs(speed - wantSpeed) < 0.001f, $"{name}: move speed x{speed:0.000} (SPD {Spd[_hero]} / 235 = x{wantSpeed:0.000})");

                int dmg = Get<int>(ctrl, "_bulletDamage");
                if (_hero == 0) _baseDamage = dmg;
                int wantDmg = Mathf.Max(1, Mathf.RoundToInt(_baseDamage * Atk[_hero] / 40f));
                Check(dmg == wantDmg, $"{name}: bullet damage {dmg} (ALEKK {_baseDamage} x ATK {Atk[_hero]}/40 = {wantDmg})");

                Set(ctrl, "_invulnerableTimer", 0f);
                Call(ctrl, "DamagePlayer", 10);
                Wait(2, 3);
                break;
            }

            case 3: // HUD after a 10 damage hit
            {
                float hp = Get<float>(ctrl, "_currentHp");
                var texts = Get<TextMeshProUGUI[]>(ctrl, "hpValueTexts");
                Image fill = Get<Image>(ctrl, "hpFillImage");
                string hudText = texts != null && texts.Length > 0 && texts[0] != null ? texts[0].text : "<none>";
                float fillAmount = fill != null ? fill.fillAmount : -1f;
                Check(Mathf.Approximately(hp, max - 10) && hudText == (max - 10).ToString() && Mathf.Abs(fillAmount - (max - 10f) / max) < 0.01f,
                    $"{name}: after 10 damage HP {hp:0}, HUD '{hudText}', bar {fillAmount:0.000} (expected {max - 10} and {(max - 10f) / max:0.000})");
                StartMission(ui, ctrl, 3);
                Wait(3, 4);
                break;
            }

            case 4: // Mission 3: "HP > 50%" of this hero's max
            {
                Set(ctrl, "_invulnerableTimer", 0f);
                Call(ctrl, "DamagePlayer", Mathf.CeilToInt(max * 0.5f) - 1);
                float hp = Get<float>(ctrl, "_currentHp");
                bool alive = !Get<bool>(ctrl, "_isDead") && ui.ActiveModal == ModalType.None;
                Check(alive, $"{name}: Mission 3 at {hp:0}/{max} HP (above half) keeps going");

                Set(ctrl, "_invulnerableTimer", 0f);
                Call(ctrl, "DamagePlayer", 2);
                hp = Get<float>(ctrl, "_currentHp");
                bool failed = Get<bool>(ctrl, "_isDead") || ui.ActiveModal == ModalType.Revive;
                Check(failed, $"{name}: Mission 3 at {hp:0}/{max} HP (below half) fails (dead or revive offer, modal {ui.ActiveModal})");
                ctrl.CancelInvoke(); // drop the pending defeat screen
                ui.CloseModal();

                // Win stars: 3 with more than half HP (and 60 s left), 1 with less
                var starsImg = Get<Image>(ui, "winStarsImage");
                var starSprites = Get<Sprite[]>(ui, "winStarSprites");
                int above = max / 2 + 1, below = (max - 1) / 2;
                ui.CompleteCurrentMission(20f, 60f, above, "65/65", false);
                Check(starsImg != null && starSprites != null && starSprites.Length >= 3 && starsImg.sprite == starSprites[2],
                    $"{name}: win with {above}/{max} HP gives 3 stars");
                ui.CompleteCurrentMission(20f, 60f, below, "65/65", false);
                Check(starsImg != null && starSprites != null && starsImg.sprite == starSprites[0],
                    $"{name}: win with {below}/{max} HP gives 1 star");
                ui.CloseModal();

                _hero++;
                if (_hero < Heroes.Length) Wait(2, 1);
                else Wait(2, 5);
                break;
            }

            case 5: // hero + gun frame sets: select the hero, equip the gun, start Mission 1
            {
                if (_gunSets == null)
                {
                    _report.AppendLine("\n[hero + gun frame sets]");
                    _gunSets = new System.Collections.Generic.List<int>();
                    var gunRoster = Get<CharacterSpriteSet[]>(ctrl, "heroGunRoster");
                    for (int i = 0; gunRoster != null && i < gunRoster.Length; i++)
                        if (gunRoster[i]?.idle != null && gunRoster[i].idle.Length > 0) _gunSets.Add(i);
                    Check(gunRoster != null && gunRoster.Length == Heroes.Length * Guns.Length,
                        $"heroGunRoster has {(gunRoster == null ? 0 : gunRoster.Length)} slots (3 heroes x 3 guns), {_gunSets.Count} with frames");
                }
                if (_gunSet >= _gunSets.Count) { Wait(1, 7); break; }
                int slot = _gunSets[_gunSet], h = slot / Guns.Length, g = slot % Guns.Length;
                Equip(ui, h, g);
                Check(ui.SelectedHeroIndex == h && ui.ActiveGunIndex == g, $"{Heroes[h]} {Guns[g]}: selected hero {ui.SelectedHeroIndex}, active gun {ui.ActiveGunIndex}");
                StartMission(ui, ctrl, 1);
                Wait(5, 6);
                break;
            }

            case 6: // the hero is drawn with that gun's frames, at the right width, and shoots from that gun
            {
                int slot = _gunSets[_gunSet], h = slot / Guns.Length, g = slot % Guns.Length;
                string label = $"{Heroes[h]} {Guns[g]}";
                var gunRoster = Get<CharacterSpriteSet[]>(ctrl, "heroGunRoster");
                var active = Get<CharacterSpriteSet>(ctrl, "_activeHeroSprites");
                Check(active == gunRoster[slot], $"{label}: plays the gun's own frame set (heroGunRoster[{slot}])");
                Sprite shown = Get<Image>(ctrl, "heroImage")?.sprite;
                Check(Contains(gunRoster[slot], shown), $"{label}: hero image shows a frame of that set ({(shown != null ? AssetDatabase.GetAssetPath(shown) : "<none>")})");
                CheckLayoutAndShot(label, ctrl, active);
                _gunSet++;
                Wait(2, 5);
                break;
            }

            case 7: // back to ALEKK with LUCKY: his own size and muzzle again
                _report.AppendLine("\n[back to ALEKK + LUCKY]");
                Equip(ui, 0, 0);
                StartMission(ui, ctrl, 1);
                Wait(5, 8);
                break;

            case 8:
            {
                var active = Get<CharacterSpriteSet>(ctrl, "_activeHeroSprites");
                Check(active == Get<CharacterSpriteSet[]>(ctrl, "heroRoster")[0], "ALEKK LUCKY: plays ALEKK's own set again");
                CheckLayoutAndShot("ALEKK LUCKY", ctrl, active);
                Finish();
                break;
            }
        }
    }

    // Select a hero and equip a gun the way a player would end up with it (the gun owned / unlocked)
    private static void Equip(OutbreakUIManager ui, int hero, int gun)
    {
        if (hero == 0) ui.SelectHero0(); else if (hero == 1) ui.SelectHero1(); else ui.SelectHero2();
        ui.OnHeroActionButton();
        if (gun == 1) Set(ui, "_unlockedDailyGun", true);
        if (gun == 2) Set(ui, "_ownsButcher", true);
        Set(ui, "_equippedGunIndex", gun);
    }

    // HeroPlayer keeps the scene height and widens with the frame's aspect (ALEKK's frame = the scene size), and a shot
    // leaves the gun at the set's muzzle point ((0,0) = ALEKK's default (95, -22) from the hero's position)
    private static void CheckLayoutAndShot(string label, OutbreakGameplayController ctrl, CharacterSpriteSet set)
    {
        RectTransform rect = Get<RectTransform>(ctrl, "heroRect");
        Sprite alekk = Get<CharacterSpriteSet>(ctrl, "heroSprites").idle[0];
        Sprite frame = set.idle[0];
        float wantW = _sceneHeroSize.x * (frame.rect.width / frame.rect.height) / (alekk.rect.width / alekk.rect.height);
        Vector2 size = rect.sizeDelta;
        Check(Mathf.Abs(size.x - wantW) < 0.5f && Mathf.Abs(size.y - _sceneHeroSize.y) < 0.5f,
            $"{label}: HeroPlayer {size.x:0.#}x{size.y:0.#} for {frame.rect.width}x{frame.rect.height} frames (expected {wantW:0.#}x{_sceneHeroSize.y:0.#})");

        Vector2 want = set.muzzle == Vector2.zero ? AlekkMuzzle : new Vector2(
            (set.muzzle.x - frame.rect.width / 2f) * size.x / frame.rect.width,
            -12f + (set.muzzle.y - frame.rect.height / 2f) * size.y / frame.rect.height);
        // Fire once, facing right, and look at the bullets it spawned
        Set(ctrl, "_facingRight", true);
        Set(ctrl, "_shootCooldown", 0f);
        Set(ctrl, "_reloadTimer", 0f);
        Set(ctrl, "_currentMag", 5);
        var bullets = Get<System.Collections.IList>(ctrl, "_bullets");
        int before = bullets.Count;
        ctrl.TriggerShootFromButton();
        float hx = Get<float>(ctrl, "_heroX"), hy = Get<float>(ctrl, "_heroY");
        bool ok = bullets.Count > before;
        var seen = new StringBuilder();
        for (int i = before; i < bullets.Count; i++)
        {
            float bx = Get<float>(bullets[i], "x") - hx, by = Get<float>(bullets[i], "y") - hy;
            ok &= Mathf.Abs(bx - want.x) < 0.5f && Mathf.Abs(by - want.y) <= 5.01f; // the controller adds +-5 px of spread in y
            if (i - before < 3) seen.Append($" ({bx:0.#}, {by:0.#})");
        }
        Check(ok, $"{label}: {bullets.Count - before} bullet(s) leave the gun at{seen} from the hero (expected ({want.x:0.#}, {want.y:0.#}) +-5 in y)");
    }

    private static void StartMission(OutbreakUIManager ui, OutbreakGameplayController ctrl, int mission)
    {
        ctrl.CancelInvoke();
        ui.CloseModal();
        ui.SelectMission(mission);
        ui.BeginSelectedMission();
        ui.CloseModal(); // the first-run tutorial, if it shows
    }

    private static bool Contains(CharacterSpriteSet set, Sprite sp)
    {
        if (set == null || sp == null) return false;
        foreach (var row in new[] { set.idle, set.walk, set.run, set.shootOrAttack, set.hurt, set.death })
            if (row != null && Array.IndexOf(row, sp) >= 0) return true;
        return false;
    }

    private static T Get<T>(object obj, string field)
    {
        FieldInfo f = obj.GetType().GetField(field, Any);
        if (f == null) throw new MissingFieldException(obj.GetType().Name, field);
        return (T)f.GetValue(obj);
    }

    private static void Set(object obj, string field, object value)
    {
        FieldInfo f = obj.GetType().GetField(field, Any);
        if (f == null) throw new MissingFieldException(obj.GetType().Name, field);
        f.SetValue(obj, value);
    }

    private static void Call(object obj, string method, params object[] args)
    {
        MethodInfo m = obj.GetType().GetMethod(method, Any);
        if (m == null) throw new MissingMethodException(obj.GetType().Name, method);
        m.Invoke(obj, args);
    }

    private static void Finish()
    {
        EditorApplication.update -= Tick;
        SessionState.EraseBool(ActiveKey);
        bool batch = SessionState.GetBool(BatchKey, false);
        _report.AppendLine(_fails == 0 ? "\nRESULT: PASS" : $"\nRESULT: FAIL ({_fails} checks)");
        string outDir = Environment.GetEnvironmentVariable("OUTBREAK_TEST_OUT");
        if (string.IsNullOrEmpty(outDir)) outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "../Temp/HeroPlaySmoke"));
        Directory.CreateDirectory(outDir);
        File.WriteAllText(Path.Combine(outDir, "play_report.txt"), _report.ToString());
        Debug.Log("[HeroPlaySmoke] report written to " + outDir + "\n" + _report);
        int code = _fails == 0 ? 0 : 1;
        EditorApplication.isPlaying = false;
        if (batch) EditorApplication.Exit(code);
    }
}
