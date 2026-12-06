using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class OutbreakUIImporter
{
    private const string UiKitPath = "Assets/UI/OutbreakUI";
    private const string CsvPath = "Assets/UI/OutbreakUI/unity_9slice.csv";

    private static Dictionary<string, Vector4> LoadBorders()
    {
        var map = new Dictionary<string, Vector4>(StringComparer.OrdinalIgnoreCase);
        if (!File.Exists(CsvPath)) return map;
        var lines = File.ReadAllLines(CsvPath);
        for (int i = 1; i < lines.Length; i++)
        {
            var parts = lines[i].Trim().Split(',');
            if (parts.Length < 8) continue;
            if (!float.TryParse(parts[4], out float l) || !float.TryParse(parts[5], out float b) ||
                !float.TryParse(parts[6], out float r) || !float.TryParse(parts[7], out float t)) continue;
            map[Path.GetFileName(parts[0].Trim())] = new Vector4(l, b, r, t);
            map[Path.GetFileName(parts[1].Trim())] = new Vector4(l * 2, b * 2, r * 2, t * 2);
        }
        return map;
    }

    /// <summary>
    /// Forces every texture of the kit to: Sprite / Single / FullRect / no mipmap / uncompressed,
    /// and applies 9-slice borders from unity_9slice.csv. Returns number of reimported textures.
    /// </summary>
    [MenuItem("Outbreak UI/1. Setup All Sprites and 9-Slice")]
    public static int SetupSpritesAndSlicing()
    {
        AssetDatabase.Refresh();
        if (!Directory.Exists(UiKitPath))
        {
            Debug.LogError($"[OutbreakUI] Directory not found: {UiKitPath}");
            return 0;
        }

        var borders = LoadBorders();
        var files = Directory.GetFiles(UiKitPath, "*.*", SearchOption.AllDirectories);
        var changed = new List<TextureImporter>();

        foreach (var file in files)
        {
            var ext = Path.GetExtension(file).ToLowerInvariant();
            if (ext != ".png" && ext != ".jpg") continue;
            string assetPath = file.Replace('\\', '/');
            if (assetPath.Contains("/12_source/") || assetPath.Contains("/_SHEETS_")) continue;

            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) continue;

            Vector4 border = Vector4.zero;
            string fn = Path.GetFileName(file);
            if (!borders.TryGetValue(fn, out border) && fn.StartsWith("btn_mission_", StringComparison.OrdinalIgnoreCase))
            {
                border = new Vector4(18, 22, 18, 18);
            }

            var s = new TextureImporterSettings();
            importer.ReadTextureSettings(s);

            bool dirty = importer.textureType != TextureImporterType.Sprite
                         || importer.spriteImportMode != SpriteImportMode.Single
                         || s.spriteMeshType != SpriteMeshType.FullRect
                         || s.spriteBorder != border
                         || importer.mipmapEnabled
                         || importer.textureCompression != TextureImporterCompression.Uncompressed
                         || importer.maxTextureSize < 2048;
            if (!dirty) continue;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.spriteBorder = border;
            s.spriteAlignment = (int)SpriteAlignment.Center;
            s.spriteExtrude = 1;
            importer.SetTextureSettings(s);
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.npotScale = TextureImporterNPOTScale.None;
            if (importer.maxTextureSize < 2048) importer.maxTextureSize = 2048;
            changed.Add(importer);
        }

        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var imp in changed) imp.SaveAndReimport();
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
        }
        AssetDatabase.Refresh();

        Debug.Log($"[OutbreakUI] Re-imported {changed.Count} textures as Single sprites (9-slice applied).");
        return changed.Count;
    }
}
