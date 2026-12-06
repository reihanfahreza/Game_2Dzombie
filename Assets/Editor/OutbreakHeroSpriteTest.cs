using System;
using System.Collections.Generic;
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
/// Hero sprite animation test. Renders every hero animation through Unity to PNG contact sheets and checks them
/// against ALEKK (frame size, import settings, foot baseline, body size, loop seam, playback timing), then renders
/// the gameplay lane and the Heroes screen with each hero. The scene is opened but NEVER saved.
/// Frame sets: one per hero (OutbreakSceneUpdater.HeroSpriteFolders) plus one per hero and gun where a hero has
/// frames for that gun (e.g. ERIKA BUTCHER). Frames may be ALEKK's 137x131 or an integer multiple in height and
/// wider (ERIKA: 382x262 = 2x, 191 wide at 1x); they are measured at 1x, in a 137-wide window around the frame centre.
///
/// Batch:  Unity.exe -batchmode -quit -projectPath . -executeMethod OutbreakHeroSpriteTest.RunBatch -logFile -
///         (optional env OUTBREAK_TEST_OUT = output folder, default Temp/HeroSpriteTest)
/// Output: anim_*.png (one sheet per animation, one row per frame set), sheet_*.png (6x6 per frame set),
///         scene_lane_*.png, scene_heroes_*.png, scene_loading_*.png and report.txt. Exit code 1 if a check fails.
/// </summary>
public static class OutbreakHeroSpriteTest
{
    private const string KitPath = "Assets/UI/OutbreakUI/";
    private const string ScenePath = "Assets/Scenes/OutbreakUIScene.unity";
    private const int FrameW = 137, FrameH = 131, AlphaCut = 16;
    private static readonly string[] Heroes = { "ALEKK", "ERIKA", "HANK" };
    private static readonly string[] Guns = { "LUCKY", "HAZMAT", "BUTCHER" };
    private static readonly string[] Anims = { "idle", "walk", "shoot", "hurt", "run", "death" };
    // Playback rates used by OutbreakGameplayController.UpdateHeroAnimation (walk/hurt fall back to the 10 fps default).
    // run is 12 fps x the hero's speed scale (ALEKK 12, ERIKA ~14.3, HANK ~9.2); the playback check runs ALEKK's rates.
    private static readonly float[] AnimFps = { 7f, 10f, 16f, 10f, 12f, 8f };
    // hurt and death are one-shots: ALEKK's own hurt row doesn't loop cleanly (last->first jump is bigger than any
    // in-row step) and the controller never loops it, so only idle, walk, shoot and run get the loop-seam check.
    private static readonly bool[] AnimLoops = { true, true, true, false, true, false };
    // Rows whose body pose every hero shares closely enough to compare frame by frame with ALEKK (centre x).
    // shoot (muzzle flash, long guns) and death (each artist's fall) are only reported.
    private static readonly bool[] CentreChecked = { true, true, false, true, true, false };

    private class FrameInfo
    {
        public Color32[] px;       // 1x, the 137x131 window around the frame centre, rows from the bottom (GetPixels32 order)
        public int x0, y0, x1, y1; // opaque bounds in that window's coordinates (x can run past 0..136 on wide frames), y from the TOP
        public int fullW, fx0, fx1; // frame width at 1x and opaque x bounds in the whole frame
        public bool empty;
        public int Baseline => y1;
        public int Height => y1 - y0 + 1;
        public float CenterX => (x0 + x1) * 0.5f;
    }

    [MenuItem("Outbreak UI/Test/Render Hero Sprite Animations")]
    public static void RunFromMenu()
    {
        if (EditorSceneManager.GetActiveScene().isDirty && !EditorUtility.DisplayDialog("Hero sprite test",
                "The test opens OutbreakUIScene without saving it. Unsaved changes in the open scene would be lost. Continue?", "Continue", "Cancel"))
            return;
        bool ok = Run(DefaultOut());
        EditorUtility.RevealInFinder(DefaultOut());
        Debug.Log(ok ? "[HeroSpriteTest] PASS" : "[HeroSpriteTest] FAIL (see report.txt)");
    }

    public static void RunBatch()
    {
        string outDir = Environment.GetEnvironmentVariable("OUTBREAK_TEST_OUT");
        if (string.IsNullOrEmpty(outDir)) outDir = DefaultOut();
        bool ok = Run(outDir);
        EditorApplication.Exit(ok ? 0 : 1);
    }

    private static string DefaultOut() => Path.GetFullPath(Path.Combine(Application.dataPath, "../Temp/HeroSpriteTest"));

    private static bool Run(string outDir)
    {
        Directory.CreateDirectory(outDir);
        var report = new StringBuilder();
        int fails = 0;
        void Check(bool cond, string msg) { report.AppendLine((cond ? "  ok   " : "  FAIL ") + msg); if (!cond) fails++; }

        report.AppendLine($"OUTBREAK hero sprite test  {DateTime.Now:yyyy-MM-dd HH:mm}  Unity {Application.unityVersion}");

        // Frame sets: the three heroes first (index = hero), then every hero + gun set that exists
        var labels = new List<string>(Heroes);
        var sets = new List<CharacterSpriteSet>();
        for (int h = 0; h < Heroes.Length; h++) sets.Add(OutbreakSceneUpdater.LoadHeroSpriteSet(OutbreakSceneUpdater.HeroSpriteFolders[h]));
        for (int h = 0; h < Heroes.Length; h++)
            for (int g = 0; g < Guns.Length; g++)
                if (OutbreakSceneUpdater.HasHeroGunSprites(h, g))
                {
                    labels.Add($"{Heroes[h]} {Guns[g]}");
                    sets.Add(OutbreakSceneUpdater.LoadHeroSpriteSet(OutbreakSceneUpdater.HeroGunSpriteFolder(h, g)));
                }
        int n = sets.Count;
        report.AppendLine("Frame sets: " + string.Join(", ", labels));

        var info = new FrameInfo[n][][];
        for (int h = 0; h < n; h++)
        {
            info[h] = new FrameInfo[Anims.Length][];
            Sprite[][] rows = Rows(sets[h]);
            for (int a = 0; a < Anims.Length; a++)
            {
                info[h][a] = new FrameInfo[rows[a].Length];
                for (int f = 0; f < rows[a].Length; f++) info[h][a][f] = Measure(rows[a][f]);
            }
        }

        // 1) Assets: 6x6 frames, ALEKK's 137x131 or k x 131 tall and at least 137 wide at 1x, same import settings as ALEKK
        report.AppendLine("\n[1] Frames and import settings");
        var refImp = Importer(Rows(sets[0])[0][0]);
        for (int h = 0; h < n; h++)
        {
            Sprite[][] rows = Rows(sets[h]);
            int count = 0, badSize = 0, badImport = 0;
            Vector2 first = Vector2.zero;
            foreach (var row in rows)
                foreach (var sp in row)
                {
                    count++;
                    if (first == Vector2.zero) first = sp.rect.size;
                    if (!GoodSize(sp.rect.size) || sp.rect.size != first) badSize++;
                    var imp = Importer(sp);
                    if (imp == null || refImp == null || imp.spritePixelsPerUnit != refImp.spritePixelsPerUnit || imp.filterMode != refImp.filterMode
                        || imp.mipmapEnabled != refImp.mipmapEnabled || imp.spriteImportMode != refImp.spriteImportMode
                        || imp.textureCompression != refImp.textureCompression || imp.alphaIsTransparency != refImp.alphaIsTransparency) badImport++;
                }
            int k = Mathf.Max(1, Mathf.RoundToInt(first.y / FrameH));
            Check(count == 36, $"{labels[h]}: {count}/36 frames");
            Check(badSize == 0, $"{labels[h]}: frames {first.x}x{first.y} ({k}x ALEKK's scale, {first.x / k} wide at 1x), {badSize} of a wrong or different size");
            Check(badImport == 0, $"{labels[h]}: {badImport} frames with import settings different from ALEKK");
        }

        // 2) Per frame against ALEKK. Feet: every standing frame on ALEKK's foot row (+-1 px); death frames on the
        //    ground, no lower than the feet and no higher than ALEKK's death row. Size: the idle row (a standing pose every
        //    hero shares) within 0.90-1.12 of ALEKK frame by frame; the other rows are different poses in a new hero's
        //    own art, so they only get a 0.75-1.35 band that catches scale mistakes. Centre x: rows without flash or fall.
        report.AppendLine("\n[2] Baseline / size / centre vs ALEKK (per frame, at 1x; baseline = lowest opaque row, frame is 131 tall)");
        int refStand = 0, refDeathMin = int.MaxValue;
        foreach (var fi in info[0][0]) refStand = Mathf.Max(refStand, fi.Baseline);
        foreach (var fi in info[0][5]) refDeathMin = Mathf.Min(refDeathMin, fi.Baseline);
        for (int h = 1; h < n; h++)
        {
            for (int a = 0; a < Anims.Length; a++)
            {
                var line = new StringBuilder();
                int maxBase = 0; bool deathOk = true; float minH = 9f, maxH = 0f, maxDx = 0f;
                for (int f = 0; f < info[h][a].Length && f < info[0][a].Length; f++)
                {
                    FrameInfo r = info[0][a][f], c = info[h][a][f];
                    maxBase = Mathf.Max(maxBase, Mathf.Abs(c.Baseline - r.Baseline));
                    if (c.Baseline < refDeathMin - 1 || c.Baseline > refStand + 1) deathOk = false;
                    float hr = (float)c.Height / r.Height;
                    minH = Mathf.Min(minH, hr); maxH = Mathf.Max(maxH, hr); maxDx = Mathf.Max(maxDx, Mathf.Abs(c.CenterX - r.CenterX));
                    line.Append($" {c.Baseline}/{r.Baseline}");
                }
                if (a == 5)
                    Check(deathOk, $"{labels[h]} {Anims[a],-5} baseline {labels[h]}/ALEKK:{line}  (allowed {refDeathMin - 1}-{refStand + 1}: on the ground)");
                else
                    Check(maxBase <= 1, $"{labels[h]} {Anims[a],-5} baseline {labels[h]}/ALEKK:{line}  (max diff {maxBase}px)");
                float lo = a == 0 ? 0.9f : 0.75f, hi = a == 0 ? 1.12f : 1.35f;
                Check(minH >= lo && maxH <= hi, $"{labels[h]} {Anims[a],-5} height ratio {minH:0.00}-{maxH:0.00} (allowed {lo:0.00}-{hi:0.00})");
                if (CentreChecked[a]) Check(maxDx <= 10f, $"{labels[h]} {Anims[a],-5} centre x shift max {maxDx:0.0}px (allowed 10)");
                else report.AppendLine($"  info {labels[h]} {Anims[a],-5} centre x shift max {maxDx:0.0}px (not checked: flash / fall)");
            }
        }
        for (int h = 0; h < n; h++)
        {
            int edge = 0;
            foreach (var row in info[h]) foreach (var fi in row) if (!fi.empty && (fi.fx0 <= 0 || fi.fx1 >= fi.fullW - 1 || fi.y0 <= 0)) edge++;
            Check(edge <= 4, $"{labels[h]}: {edge} frames touch the frame edge (clipping risk)");
        }

        // 3) Loops: the last->first seam should be no rougher than the roughest step inside the loop. Sets drawn from
        //    ALEKK (his frame size: the recolors) move like him, so their seam must also be no rougher than his. A hero's
        //    own art moves differently (hand-drawn frames change more from one to the next), so there the seam only has
        //    to stay within its own loop's steps, with 25% room: a frame drawn off-model still fails (1.5x and more).
        report.AppendLine("\n[3] Loop seams (mean pixel change last->first vs largest in-loop step; hurt and death are one-shots, not checked)");
        for (int a = 0; a < Anims.Length; a++)
        {
            if (!AnimLoops[a]) continue;
            float refSeam = Diff(info[0][a][info[0][a].Length - 1], info[0][a][0]);
            for (int h = 0; h < n; h++)
            {
                var fr = info[h][a];
                float seam = Diff(fr[fr.Length - 1], fr[0]);
                float maxStep = 0f;
                for (int f = 1; f < fr.Length; f++) maxStep = Mathf.Max(maxStep, Diff(fr[f - 1], fr[f]));
                bool alekkSized = fr[0].fullW == FrameW && Rows(sets[h])[a][0].rect.height == FrameH;
                bool ok = alekkSized
                    ? seam <= maxStep * 1.05f + 0.5f && seam <= refSeam * 1.35f + 1f
                    : seam <= maxStep * 1.25f + 0.5f;
                Check(ok, $"{labels[h]} {Anims[a],-5} seam {seam:0.0}  max step {maxStep:0.0}  ALEKK seam {refSeam:0.0}" +
                          (alekkSized ? "" : $"  (own art: seam up to {maxStep * 1.25f + 0.5f:0.0})"));
            }
        }

        // 4) Playback timing: simulate the controller's clock at 60 Hz for 2 s, every frame must show and loop in order
        report.AppendLine("\n[4] Playback (controller fps, sampled at 60 Hz for 2 s)");
        for (int a = 0; a < Anims.Length; a++)
        {
            int len = info[0][a].Length;
            var seen = new HashSet<int>(); int prev = -1; bool order = true; var seq = new StringBuilder();
            for (int tick = 0; tick < 120; tick++)
            {
                float t = tick / 60f;
                int idx = AnimLoops[a] ? Mathf.FloorToInt(t * AnimFps[a]) % len : Mathf.Min(len - 1, Mathf.FloorToInt(t * AnimFps[a]));
                if (idx != prev)
                {
                    if (prev >= 0 && idx != (prev + 1) % len && !(!AnimLoops[a] && idx == prev)) order = false;
                    seq.Append(idx);
                    prev = idx;
                }
                seen.Add(idx);
            }
            float cycle = len / AnimFps[a];
            Check(seen.Count == len && order, $"{Anims[a],-5} {AnimFps[a]:0} fps, {len} frames, cycle {cycle:0.00}s, order {seq}");
        }

        // 5) Sheets
        for (int a = 0; a < Anims.Length; a++) WriteAnimSheet(Path.Combine(outDir, $"anim_{a}_{Anims[a]}.png"), info, a);
        for (int h = 0; h < n; h++) WriteHeroSheet(Path.Combine(outDir, $"sheet_{labels[h].ToLower().Replace(' ', '_')}.png"), info[h]);

        // 6) The real scene, rendered with each hero, then thrown away (never saved)
        report.AppendLine("\n[5] Scene renders (scene is not saved)");
        try
        {
            RenderScene(outDir, labels, sets, report, Check);
        }
        catch (Exception e)
        {
            Check(false, "scene render threw " + e);
        }
        finally
        {
            // Throw the in-memory test edits away (nothing is saved), then reload the real scene from disk, so Unity's
            // "last open scene" stays OutbreakUIScene. Ending on an empty scene made the editor start on "Untitled".
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        report.AppendLine(fails == 0 ? "\nRESULT: PASS" : $"\nRESULT: FAIL ({fails} checks)");
        File.WriteAllText(Path.Combine(outDir, "report.txt"), report.ToString());
        Debug.Log("[HeroSpriteTest] report written to " + outDir + "\n" + report);
        return fails == 0;
    }

    // 137x131, or k x 131 tall with a width of at least 137 x k that keeps the frame centre on a 1x pixel centre
    private static bool GoodSize(Vector2 size)
    {
        int w = Mathf.RoundToInt(size.x), h = Mathf.RoundToInt(size.y);
        int k = Mathf.Max(1, Mathf.RoundToInt(h / (float)FrameH));
        if (h != FrameH * k || w % k != 0) return false;
        int w1 = w / k;
        return w1 >= FrameW && (w1 - FrameW) % 2 == 0;
    }

    private static Sprite[][] Rows(CharacterSpriteSet s) => new[] { s.idle, s.walk, s.shootOrAttack, s.hurt, s.run, s.death };

    private static TextureImporter Importer(Sprite sp) => sp == null ? null : AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(sp.texture)) as TextureImporter;

    // GPU readback (the textures are not CPU-readable): blit to an sRGB RT, read it back, bring it to 1x (box filter on
    // premultiplied colour), keep the 137-wide window around the frame centre for the pixel comparisons
    private static FrameInfo Measure(Sprite sp)
    {
        var tex = sp.texture;
        var rt = RenderTexture.GetTemporary(tex.width, tex.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        var prev = RenderTexture.active;
        Graphics.Blit(tex, rt);
        RenderTexture.active = rt;
        var read = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
        read.ReadPixels(new Rect(0, 0, tex.width, tex.height), 0, 0);
        read.Apply();
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);
        Color32[] full = read.GetPixels32();
        UnityEngine.Object.DestroyImmediate(read);

        int k = Mathf.Max(1, Mathf.RoundToInt(tex.height / (float)FrameH));
        int w1 = tex.width / k, off = (w1 - FrameW) / 2;
        var fi = new FrameInfo { px = new Color32[FrameW * FrameH], fullW = w1, fx0 = int.MaxValue, fx1 = -1, y0 = int.MaxValue, y1 = -1 };
        for (int y = 0; y < FrameH; y++)       // y from the TOP, like the source PNGs
            for (int x = 0; x < w1; x++)
            {
                float r = 0, g = 0, b = 0, a = 0;
                for (int dy = 0; dy < k; dy++)
                    for (int dx = 0; dx < k; dx++)
                    {
                        Color32 p = full[(tex.height - 1 - (y * k + dy)) * tex.width + x * k + dx]; // GetPixels32 rows start at the bottom
                        r += p.r * p.a; g += p.g * p.a; b += p.b * p.a; a += p.a;
                    }
                byte alpha = (byte)Mathf.RoundToInt(a / (k * k));
                var c = a > 0 ? new Color32((byte)Mathf.RoundToInt(r / a), (byte)Mathf.RoundToInt(g / a), (byte)Mathf.RoundToInt(b / a), alpha) : new Color32(0, 0, 0, 0);
                if (x >= off && x < off + FrameW) fi.px[(FrameH - 1 - y) * FrameW + (x - off)] = c;
                if (alpha <= AlphaCut) continue;
                fi.fx0 = Mathf.Min(fi.fx0, x); fi.fx1 = Mathf.Max(fi.fx1, x); fi.y0 = Mathf.Min(fi.y0, y); fi.y1 = Mathf.Max(fi.y1, y);
            }
        fi.empty = fi.fx1 < 0;
        fi.x0 = fi.fx0 - off; fi.x1 = fi.fx1 - off;
        return fi;
    }

    private static float Diff(FrameInfo a, FrameInfo b)
    {
        double sum = 0;
        for (int i = 0; i < a.px.Length; i++)
        {
            Color32 p = a.px[i], q = b.px[i];
            sum += (Mathf.Abs(p.r * p.a - q.r * q.a) + Mathf.Abs(p.g * p.a - q.g * q.a) + Mathf.Abs(p.b * p.a - q.b * q.a)) / (3f * 255f);
        }
        return (float)(sum / a.px.Length);
    }

    // ---- PNG sheets (2x, checker background, red line = ALEKK baseline of that frame, grey outline = ALEKK silhouette) ----
    // Cells show the 137x131 window around each frame's centre (a wide frame's muzzle flash can run past it).
    private const int S = 2;

    private static void WriteAnimSheet(string path, FrameInfo[][][] info, int a)
    {
        int cols = info[0][a].Length, rows = info.Length;
        var tex = NewSheet(cols, rows);
        for (int h = 0; h < rows; h++)
            for (int f = 0; f < cols && f < info[h][a].Length; f++)
                DrawCell(tex, f, rows - 1 - h, info[h][a][f], info[0][a][f], h > 0);
        Save(tex, path);
    }

    private static void WriteHeroSheet(string path, FrameInfo[][] rows)
    {
        var tex = NewSheet(6, rows.Length);
        for (int a = 0; a < rows.Length; a++)
            for (int f = 0; f < rows[a].Length; f++)
                DrawCell(tex, f, rows.Length - 1 - a, rows[a][f], null, false);
        Save(tex, path);
    }

    private static Texture2D NewSheet(int cols, int rows) => new Texture2D(cols * FrameW * S, rows * FrameH * S, TextureFormat.RGBA32, false);

    private static void DrawCell(Texture2D tex, int col, int row, FrameInfo fi, FrameInfo reference, bool onion)
    {
        int ox = col * FrameW * S, oy = row * FrameH * S;
        int baseline = reference != null ? reference.Baseline : fi.Baseline;
        for (int y = 0; y < FrameH * S; y++)
            for (int x = 0; x < FrameW * S; x++)
            {
                int sx = x / S, syTop = FrameH - 1 - y / S; // y in the texture grows upwards
                Color32 bg = ((x >> 3) + (y >> 3)) % 2 == 0 ? new Color32(58, 58, 66, 255) : new Color32(70, 70, 78, 255);
                if (x == 0 || y == 0) bg = new Color32(20, 20, 20, 255);
                if (syTop == baseline) bg = new Color32(200, 40, 40, 255);
                if (onion && reference != null && IsEdge(reference, sx, syTop)) bg = new Color32(150, 150, 160, 255);
                Color32 p = fi.px[(FrameH - 1 - syTop) * FrameW + sx];
                float al = p.a / 255f;
                tex.SetPixel(ox + x, oy + y, new Color(
                    (p.r * al + bg.r * (1 - al)) / 255f, (p.g * al + bg.g * (1 - al)) / 255f, (p.b * al + bg.b * (1 - al)) / 255f, 1f));
            }
    }

    private static bool IsEdge(FrameInfo fi, int x, int yTop)
    {
        bool In(int xx, int yy) => xx >= 0 && yy >= 0 && xx < FrameW && yy < FrameH && fi.px[(FrameH - 1 - yy) * FrameW + xx].a > AlphaCut;
        return In(x, yTop) && (!In(x - 1, yTop) || !In(x + 1, yTop) || !In(x, yTop - 1) || !In(x, yTop + 1));
    }

    private static void Save(Texture2D tex, string path)
    {
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    // ---- Scene renders ----
    private static void RenderScene(string outDir, List<string> labels, List<CharacterSpriteSet> sets, StringBuilder report, Action<bool, string> check)
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        var ui = UnityEngine.Object.FindFirstObjectByType<OutbreakUIManager>(FindObjectsInactive.Include);
        check(ui != null, "OutbreakUIManager found");
        if (ui == null) return;
        var canvas = ui.GetComponentInParent<Canvas>(true) ?? ui.GetComponentInChildren<Canvas>(true);
        Transform root = canvas.transform;

        var ctrl = root.GetComponentInChildren<OutbreakGameplayController>(true);
        var rosterField = typeof(OutbreakGameplayController).GetField("heroRoster", BindingFlags.NonPublic | BindingFlags.Instance);
        var roster = rosterField?.GetValue(ctrl) as CharacterSpriteSet[];
        check(roster != null && roster.Length == 3 && roster[1]?.idle?.Length == 6 && roster[2]?.idle?.Length == 6,
            "scene: gameplay controller has the 3-hero roster wired (run menu 3 / OutbreakSceneUpdater.ApplyBatch if not)");
        // Per-gun sets: same slots as OutbreakSceneUpdater.LoadHeroGunSpriteSets, the scene must hold what is on disk
        var gunField = typeof(OutbreakGameplayController).GetField("heroGunRoster", BindingFlags.NonPublic | BindingFlags.Instance);
        var gunRoster = gunField?.GetValue(ctrl) as CharacterSpriteSet[];
        var wantGun = OutbreakSceneUpdater.LoadHeroGunSpriteSets();
        bool gunOk = gunRoster != null && gunRoster.Length == wantGun.Length;
        var gunLine = new StringBuilder();
        for (int i = 0; gunOk && i < wantGun.Length; i++)
        {
            int want = wantGun[i].idle.Length, have = gunRoster[i]?.idle?.Length ?? 0;
            gunOk &= have == want && (want == 0 || (gunRoster[i].idle[0] == wantGun[i].idle[0] && gunRoster[i].muzzle == wantGun[i].muzzle));
            if (want > 0) gunLine.Append($" {Heroes[i / Guns.Length]} {Guns[i % Guns.Length]} ({have} idle frames, muzzle {gunRoster[i].muzzle})");
        }
        check(gunOk, $"scene: per-gun hero frame sets wired:{(gunLine.Length > 0 ? gunLine.ToString() : " none on disk")}");
        for (int h = 0; h < Heroes.Length; h++)
        {
            var want = OutbreakSceneUpdater.LoadHeroSpriteSet(OutbreakSceneUpdater.HeroSpriteFolders[h]);
            check(roster != null && h < roster.Length && roster[h] != null && roster[h].muzzle == want.muzzle,
                $"scene: {Heroes[h]} muzzle {(roster != null && h < roster.Length && roster[h] != null ? roster[h].muzzle.ToString() : "?")} (expected {want.muzzle}, (0,0) = ALEKK's default)");
        }

        var camGo = new GameObject("TestCam");
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        cam.orthographic = true;
        var rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        cam.targetTexture = rt;
        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;
        canvas.planeDistance = 10f;

        // Gameplay lane: every frame set side by side at the controller's start Y, plus one at each lane edge
        Transform hud = Find(root, "11_GameplayHUD");
        Image hero = Find(root, "HeroPlayer")?.GetComponent<Image>();
        RectTransform shadow = Find(root, "HeroShadow") as RectTransform;
        check(hud != null && hero != null && shadow != null, "scene: gameplay HUD, HeroPlayer and HeroShadow found");
        if (hud != null && hero != null)
        {
            ShowOnly(root, hud);
            Vector2 baseSize = hero.rectTransform.sizeDelta;
            Sprite refSprite = sets[0].idle[0];
            var heroes = new List<(Image img, RectTransform sh)> { (hero, shadow) };
            for (int i = 1; i < sets.Count; i++)
            {
                var hi = UnityEngine.Object.Instantiate(hero.gameObject, hero.transform.parent).GetComponent<Image>();
                var si = UnityEngine.Object.Instantiate(shadow.gameObject, shadow.parent).GetComponent<RectTransform>();
                si.SetSiblingIndex(hero.transform.GetSiblingIndex());
                heroes.Add((hi, si));
            }
            var xs = new float[sets.Count];
            for (int h = 0; h < xs.Length; h++) xs[h] = Mathf.Lerp(330f, 1590f, xs.Length == 1 ? 0.5f : h / (float)(xs.Length - 1));
            var shots = new (string name, int anim, int frame, float y)[]
            {
                ("idle", 0, 0, 815f), ("run", 4, 2, 815f), ("shoot", 2, 1, 815f), ("death", 5, 5, 815f), ("lane_top", 0, 0, 695f), ("lane_bottom", 0, 0, 935f)
            };
            foreach (var shot in shots)
            {
                for (int h = 0; h < sets.Count; h++)
                {
                    var (img, sh) = heroes[h];
                    img.sprite = Rows(sets[h])[shot.anim][shot.frame];
                    // Same size and placement as OutbreakGameplayController.ApplyHeroFrameLayout / UpdatePlayerVisualPosition
                    img.rectTransform.sizeDelta = new Vector2(OutbreakGameplayController.HeroRectWidth(baseSize.x, refSprite, img.sprite), baseSize.y);
                    img.rectTransform.anchoredPosition = new Vector2(xs[h], -(shot.y - 12f));
                    img.rectTransform.localScale = Vector3.one;
                    if (sh != null) sh.anchoredPosition = new Vector2(xs[h], -(shot.y + 95f));
                }
                RenderTo(cam, rt, Path.Combine(outDir, $"scene_lane_{shot.name}.png"));
            }
            var where = new StringBuilder();
            for (int h = 0; h < sets.Count; h++) where.Append($"{(h > 0 ? ", " : "")}{labels[h]} x{xs[h]:0}");
            report.AppendLine($"  rendered scene_lane_*.png ({where})");
        }

        // Heroes screen: preview each hero; HANK selected so ALEKK/ERIKA show SELECT
        Transform heroesScreen = Find(root, "03_HeroesScreen");
        if (heroesScreen != null)
        {
            ShowOnly(root, heroesScreen);
            var t = typeof(OutbreakUIManager);
            var previewF = t.GetField("_previewHeroIndex", BindingFlags.NonPublic | BindingFlags.Instance);
            var selectedF = t.GetField("_selectedHeroIndex", BindingFlags.NonPublic | BindingFlags.Instance);
            selectedF?.SetValue(ui, 2);
            for (int h = 0; h < 3; h++)
            {
                previewF?.SetValue(ui, h);
                ui.RefreshHeroesUI();
                RenderTo(cam, rt, Path.Combine(outDir, $"scene_heroes_{Heroes[h].ToLower()}.png"));
            }
            report.AppendLine("  rendered scene_heroes_*.png (HANK selected)");
        }

        // Mission loading tile + main menu card follow the selected hero
        var refresh = typeof(OutbreakUIManager).GetMethod("RefreshHeroDisplays", BindingFlags.NonPublic | BindingFlags.Instance);
        refresh?.Invoke(ui, null);
        Transform heroTile = Find(root, "HeroTile");
        Transform loading = heroTile;
        while (loading != null && loading.parent != root) loading = loading.parent;
        if (loading != null)
        {
            ShowOnly(root, loading);
            RenderTo(cam, rt, Path.Combine(outDir, "scene_loading_hank.png"));
        }
        Transform menu = Find(root, "02_MainMenu") ?? Find(root, "MainMenu");
        if (menu != null && menu.parent == root)
        {
            ShowOnly(root, menu);
            RenderTo(cam, rt, Path.Combine(outDir, "scene_menu_hank.png"));
        }
        var dispF = typeof(OutbreakUIManager).GetField("heroDisplayImages", BindingFlags.NonPublic | BindingFlags.Instance);
        var disp = dispF?.GetValue(ui) as Image[];
        check(disp != null && disp.Length > 0, $"scene: {(disp == null ? 0 : disp.Length)} hero display images follow the selected hero");
        // The loading tile's name (and its shadow) must say the selected hero too, not stay "ALEKK" under HANK's art
        var namesF = typeof(OutbreakUIManager).GetField("heroDisplayNameTexts", BindingFlags.NonPublic | BindingFlags.Instance);
        var names = namesF?.GetValue(ui) as TextMeshProUGUI[];
        bool namesOk = names != null && names.Length > 0;
        var shown = new StringBuilder();
        if (names != null)
            foreach (var nm in names) { namesOk &= nm != null && nm.text == "HANK"; shown.Append(nm == null ? " <null>" : $" {nm.name}='{nm.text}'"); }
        check(namesOk, $"scene: {(names == null ? 0 : names.Length)} hero name labels follow the selected hero (HANK):{shown}");

        canvas.worldCamera = null;
        cam.targetTexture = null;
        UnityEngine.Object.DestroyImmediate(rt);
        UnityEngine.Object.DestroyImmediate(camGo);
    }

    private static void ShowOnly(Transform root, Transform screen)
    {
        foreach (Transform child in root)
        {
            if (child.GetComponent<RectTransform>() == null) continue;
            child.gameObject.SetActive(child == screen);
        }
        for (Transform t = screen; t != null && t != root; t = t.parent) t.gameObject.SetActive(true);
    }

    private static void RenderTo(Camera cam, RenderTexture rt, string path)
    {
        Canvas.ForceUpdateCanvases();
        cam.Render();
        var prev = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        tex.Apply();
        RenderTexture.active = prev;
        File.WriteAllBytes(path, tex.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(tex);
    }

    private static Transform Find(Transform root, string name)
    {
        if (root == null) return null;
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
    }
}
