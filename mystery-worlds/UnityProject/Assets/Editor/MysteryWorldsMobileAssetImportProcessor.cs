#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Applies conservative import defaults to assets placed in the MYSTERY WORLDS
/// art folders. It does not create assets or change files outside those folders.
/// Review imported materials and animation clips in Unity before use.
/// </summary>
public sealed class MysteryWorldsMobileAssetImportProcessor : AssetPostprocessor
{
    private const string CharacterSourceRoot = "Assets/MysteryWorlds/Art/Characters/Source/";
    private const string TextureRoot = "Assets/MysteryWorlds/Art/Textures/";

    // Bump this when import rules change so Unity can re-evaluate imported assets.
    public override uint GetVersion() => 2;

    private void OnPreprocessModel()
    {
        if (!assetPath.StartsWith(CharacterSourceRoot, StringComparison.OrdinalIgnoreCase))
            return;

        var importer = (ModelImporter)assetImporter;
        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation = true;
        importer.resampleCurves = true;
        importer.meshCompression = ModelImporterMeshCompression.Medium;
        importer.optimizeMesh = true;
        importer.isReadable = false;
        importer.importCameras = false;
        importer.importLights = false;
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
