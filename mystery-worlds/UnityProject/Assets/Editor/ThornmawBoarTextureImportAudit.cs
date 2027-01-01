#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Validates texture import settings for the artist-authored Thornmaw Boar maps.
/// Does not generate textures or silently change import settings.
/// </summary>
public static class ThornmawBoarTextureImportAudit
{
    private const string TextureFolder =
        "Assets/MysteryWorlds/Art/Characters/ThornmawBoar/Textures";

    private static readonly string[] RequiredMaps =
    {
        "TB_Albedo",
        "TB_Normal",
        "TB_MetallicSmoothness",
        "TB_AO"
    };

    [MenuItem("MYSTERY WORLDS/Creatures/Validate Thornmaw Boar Texture Imports")]
    public static void Validate()
    {
        var report = new List<string>();
        var issues = new List<string>();

        if (!AssetDatabase.IsValidFolder(TextureFolder))
        {
            Debug.LogWarning("THORNMAW TEXTURE AUDIT\nMissing folder: " + TextureFolder);
            return;
        }

        foreach (string mapName in RequiredMaps)
        {
            string[] guids = AssetDatabase.FindAssets(mapName + " t:Texture2D", new[] { TextureFolder });
            string path = null;
            foreach (string guid in guids)
            {
                string candidate = AssetDatabase.GUIDToAssetPath(guid);
                if (System.IO.Path.GetFileNameWithoutExtension(candidate) == mapName)
                {
                    path = candidate;
                    break;
                }
            }

            if (path == null)
            {
                issues.Add("Missing texture: " + mapName);
                continue;
            }

            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (importer == null || texture == null)
            {
                issues.Add("Could not inspect texture importer: " + path);
                continue;
            }

            report.Add(mapName + ": " + texture.width + "x" + texture.height +
                       ", sRGB=" + importer.sRGBTexture +
                       ", type=" + importer.textureType +
                       ", maxSize=" + importer.maxTextureSize +
                       ", compression=" + importer.textureCompression);

            if (texture.width < 1024 || texture.height < 1024)
                issues.Add(mapName + " is below the 1024x1024 review threshold; confirm detail is sufficient.");

            if (mapName == "TB_Albedo" && !importer.sRGBTexture)
                issues.Add("TB_Albedo should use sRGB color sampling.");

            if (mapName == "TB_Normal" && importer.textureType != TextureImporterType.NormalMap)
                issues.Add("TB_Normal must be imported as Texture Type = Normal map.");

            if ((mapName == "TB_MetallicSmoothness" || mapName == "TB_AO") && importer.sRGBTexture)
                issues.Add(mapName + " is a data map and should use linear (sRGB off) sampling.");

            if (mapName == "TB_MetallicSmoothness")
                report.Add("  Manual channel review required: confirm metallic is authored in RGB and smoothness is authored in alpha for the active URP/Lit material convention. Importer transparency settings do not prove smoothness-channel content.");
        }

        report.Add("");
        report.Add(issues.Count == 0
            ? "[IMPORT CHECKS PASSED] Visual channel content still requires artist inspection."
            : "[NEEDS REVIEW] " + issues.Count + " issue(s).");
        foreach (string issue in issues) report.Add("- " + issue);
        report.Add("This audit does not verify texture painting quality, correct channel values, UV layout, or final in-game appearance.");

        string output = "THORNMAW BOAR TEXTURE IMPORT AUDIT\n" + string.Join("\n", report);
        if (issues.Count == 0) Debug.Log(output);
        else Debug.LogWarning(output);
    }
}
#endif
