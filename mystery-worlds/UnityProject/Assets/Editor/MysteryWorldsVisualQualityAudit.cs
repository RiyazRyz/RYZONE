#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Audits authored game assets without creating fake placeholder art.
/// Reports whether the project has the minimum asset categories for a
/// realistic mobile-game art pipeline. It does not certify visual quality.
/// </summary>
public static class MysteryWorldsVisualQualityAudit
{
    private const string Root = "Assets/MysteryWorlds/Art";
    private static readonly string[] RequiredFolders =
    {
        Root + "/Characters",
        Root + "/Environment",
        Root + "/Vehicles",
        Root + "/Materials",
        Root + "/Animations"
    };

    [MenuItem("MYSTERY WORLDS/Art Pipeline/Run Visual Quality Audit")]
    public static void Run()
    {
        var issues = new List<string>();
        var summary = new List<string>();

        foreach (string folder in RequiredFolders)
        {
            bool exists = AssetDatabase.IsValidFolder(folder);
            summary.Add((exists ? "[OK] " : "[MISSING] ") + folder);
            if (!exists) issues.Add("Create and populate " + folder);
        }

        string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { Root });
        int humanoidModels = 0;
        int modelClips = 0;
        var clipNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string guid in modelGuids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            var importer = AssetImporter.GetAtPath(assetPath) as ModelImporter;
            if (importer != null && importer.animationType == ModelImporterAnimationType.Human)
                humanoidModels++;

            foreach (AnimationClip clip in AssetDatabase.LoadAllAssetsAtPath(assetPath).OfType<AnimationClip>())
            {
                if (clip == null || clip.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase))
                    continue;
                modelClips++;
                clipNames.Add(clip.name);
            }
        }

        int prefabCount = AssetDatabase.FindAssets("t:Prefab", new[] { Root }).Length;
        int materialCount = AssetDatabase.FindAssets("t:Material", new[] { Root }).Length;
        int textureCount = AssetDatabase.FindAssets("t:Texture2D", new[] { Root }).Length;
        string[] standaloneClipGuids = AssetDatabase.FindAssets("t:AnimationClip", new[] { Root });
        int standaloneClipCount = 0;
        foreach (string clipGuid in standaloneClipGuids)
        {
            string clipPath = AssetDatabase.GUIDToAssetPath(clipGuid);
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null) continue;
            standaloneClipCount++;
            clipNames.Add(clip.name);
        }

        string[] requiredClipNames = { "idle", "walk", "run", "jump" };
        var missingClipNames = new List<string>();
        foreach (string requiredName in requiredClipNames)
        {
            bool found = false;
            foreach (string clipName in clipNames)
            {
                if (clipName.IndexOf(requiredName, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    found = true;
                    break;
                }
            }
            if (!found) missingClipNames.Add(requiredName);
        }

        int mappedMaterials = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { Root }))
        {
            string materialPath = AssetDatabase.GUIDToAssetPath(guid);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
            if (material == null) continue;
            bool hasAlbedo = HasTexture(material, "_BaseMap") || HasTexture(material, "_MainTex");
            bool hasNormal = HasTexture(material, "_BumpMap");
            bool hasSurfaceMap = HasTexture(material, "_MetallicGlossMap") ||
                                 HasTexture(material, "_OcclusionMap");
            if (hasAlbedo && (hasNormal || hasSurfaceMap)) mappedMaterials++;
        }

        summary.Add("Models: " + modelGuids.Length + " | Humanoid-rigged models: " + humanoidModels);
        summary.Add("Animation clips (model + standalone): " + (modelClips + standaloneClipCount));
        summary.Add("Required locomotion clip names missing: " +
                    (missingClipNames.Count == 0 ? "none detected" : string.Join(", ", missingClipNames)));
        summary.Add("Prefabs: " + prefabCount + " | Materials: " + materialCount +
                    " | Textures: " + textureCount + " | Materials with PBR map evidence: " + mappedMaterials);

        if (humanoidModels == 0) issues.Add("No humanoid-rigged model found under " + Root);
        if (modelClips + standaloneClipCount < 4)
            issues.Add("Fewer than four animation clips found; add idle, walk, run, and jump clips.");
        if (missingClipNames.Count > 0)
            issues.Add("Animation clip-name evidence is missing for: " + string.Join(", ", missingClipNames) +
                       ". Rename or map clips clearly, then inspect actual motion in Play Mode.");
        if (prefabCount < 3)
            issues.Add("Fewer than three authored prefabs found; verify character, environment, and vehicle prefabs.");
        if (materialCount == 0 || textureCount == 0)
            issues.Add("No authored material/texture set found under " + Root);
        if (mappedMaterials == 0)
            issues.Add("No material has detectable albedo plus normal/surface texture maps.");

        bool hasSun = RenderSettings.sun != null;
        summary.Add("Current open scene directional sun: " + (hasSun ? "present" : "not assigned"));
        if (!hasSun) issues.Add("Assign a directional Light as RenderSettings.sun in the gameplay scene.");

        Debug.Log("MYSTERY WORLDS VISUAL QUALITY AUDIT\n" + string.Join("\n", summary));
        if (issues.Count == 0)
            Debug.Log("Asset-presence checks passed. This is not a visual-quality or device-performance certification.");
        else
            Debug.LogWarning("MYSTERY WORLDS audit needs work:\n- " + string.Join("\n- ", issues));

        EditorUtility.DisplayDialog(
            "MYSTERY WORLDS Visual Audit",
            "Models: " + modelGuids.Length + "\nHumanoid rigs: " + humanoidModels +
            "\nAnimation clips: " + (modelClips + standaloneClipCount) +
            "\nMissing clip names: " + (missingClipNames.Count == 0 ? "none" : string.Join(", ", missingClipNames)) +
            "\nPrefabs: " + prefabCount + "\nPBR-mapped materials: " + mappedMaterials +
            "\n\nItems to fix: " + issues.Count +
            "\n\nSee the Console for details. This audit does not certify graphics quality.",
            "OK");
    }

    private static bool HasTexture(Material material, string propertyName)
    {
        return material.HasProperty(propertyName) && material.GetTexture(propertyName) != null;
    }
}
#endif
