#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Applies conservative mobile import defaults to approved MYSTERY WORLDS
/// character and texture source folders. Human rigs are selected only for
/// explicit Player/Hero paths; creatures and other non-human models use Generic.
/// This processor does not create assets or certify import/visual quality.
/// </summary>
public sealed class MysteryWorldsMobileAssetImportProcessor : AssetPostprocessor
{
    private const string CharacterRoot = "Assets/MysteryWorlds/Art/Characters/";
    private const string TextureRoot = "Assets/MysteryWorlds/Art/Textures/";

    // Bump when import rules change so Unity can re-evaluate imported assets.
    public override uint GetVersion() => 3;

    private void OnPreprocessModel()
    {
        if (!assetPath.StartsWith(CharacterRoot, StringComparison.OrdinalIgnoreCase))
            return;

        var importer = (ModelImporter)assetImporter;
        bool isHumanoid = IsHumanoidCharacterPath(assetPath);

        // Creatures (quadrupeds, serpents, spiders, etc.) must not be forced
        // through Unity's Humanoid avatar mapper.
        importer.animationType = isHumanoid
            ? ModelImporterAnimationType.Human
            : ModelImporterAnimationType.Generic;
        importer.avatarSetup = isHumanoid
            ? ModelImporterAvatarSetup.CreateFromThisModel
            : ModelImporterAvatarSetup.NoAvatar;
        importer.importAnimation = true;
        importer.resampleCurves = true;
        importer.meshCompression = ModelImporterMeshCompression.Medium;
        importer.optimizeMesh = true;
        importer.isReadable = false;
        importer.importCameras = false;
        importer.importLights = false;
    }

    private static bool IsHumanoidCharacterPath(string path)
    {
        return HasPathSegment(path, "Player") || HasPathSegment(path, "Hero");
    }

    private static bool HasPathSegment(string path, string segment)
    {
        string normalized = path.Replace('\\', '/');
        string[] parts = normalized.Split('/');
        foreach (string part in parts)
        {
            if (string.Equals(part, segment, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    private void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(TextureRoot, StringComparison.OrdinalIgnoreCase))
            return;

        var importer = (TextureImporter)assetImporter;
        string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
        string upper = file.ToUpperInvariant();

        bool normal = EndsWithAny(upper, "_NORMAL", "_NORMALS", "_NORM", "_NRM", "_N");
        bool dataMap = normal || EndsWithAny(
            upper, "_ORM", "_MRA", "_RMA", "_METALLIC", "_ROUGHNESS",
            "_AO", "_OCCLUSION", "_HEIGHT", "_DISP", "_MASK");

        importer.textureType = normal ? TextureImporterType.NormalMap : TextureImporterType.Default;
        importer.sRGBTexture = !dataMap;
        importer.mipmapEnabled = true;
        importer.maxTextureSize = 2048;
        importer.textureCompression = TextureImporterCompression.Compressed;
        importer.filterMode = FilterMode.Trilinear;
        importer.anisoLevel = 4;
        importer.alphaIsTransparency = !dataMap && upper.Contains("ALPHA");
    }

    private static bool EndsWithAny(string value, params string[] suffixes)
    {
        foreach (string suffix in suffixes)
            if (value.EndsWith(suffix, StringComparison.Ordinal))
                return true;
        return false;
    }
}
#endif
