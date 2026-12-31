#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Evidence-based import audit for Creature 01: Thornmaw Boar.
/// This tool checks imported assets; it does not create or certify them.
/// </summary>
public static class ThornmawBoarImportAudit
{
    private const string Root = "Assets/MysteryWorlds/Art/Characters/ThornmawBoar";

    private static readonly string[] RequiredAnimationEvidence =
    {
        "idle", "walk", "run", "charge", "attack", "hit", "retreat"
    };

    [MenuItem("MYSTERY WORLDS/Creatures/Run Thornmaw Boar Import Audit")]
    public static void Run()
    {
        var report = new List<string>();
        var issues = new List<string>();

        if (!AssetDatabase.IsValidFolder(Root))
        {
            report.Add("[MISSING] " + Root);
            report.Add("No creature assets are imported yet.");
            Debug.LogWarning("THORNMAW BOAR AUDIT\n" + string.Join("\n", report));
            return;
        }

        string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { Root });
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { Root });
        string[] materialGuids = AssetDatabase.FindAssets("t:Material", new[] { Root });
        string[] textureGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { Root });

        var clipNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int modelsWithMesh = 0;
        int modelsWithRig = 0;
        int skinnedRenderers = 0;
        int staticRenderers = 0;
        int validPrefabs = 0;
        int prefabsWithAnimator = 0;

        foreach (string guid in modelGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer != null && importer.animationType != ModelImporterAnimationType.None)
                modelsWithRig++;

            UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
            if (assets.OfType<Mesh>().Any())
                modelsWithMesh++;

            foreach (AnimationClip clip in assets.OfType<AnimationClip>())
            {
                if (clip != null && !clip.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase))
                    clipNames.Add(clip.name);
            }
        }

        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject root = null;
            try
            {
                root = PrefabUtility.LoadPrefabContents(path);
                if (root == null) continue;

                SkinnedMeshRenderer[] skinned = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                MeshRenderer[] staticMeshes = root.GetComponentsInChildren<MeshRenderer>(true);
                Animator animator = root.GetComponentInChildren<Animator>(true);

                skinnedRenderers += skinned.Count(x => x.sharedMesh != null);
                staticRenderers += staticMeshes.Length;
                if (animator != null) prefabsWithAnimator++;

                bool hasGeometry = skinned.Any(x => x.sharedMesh != null) ||
                                  root.GetComponentsInChildren<MeshFilter>(true).Any(x => x.sharedMesh != null);
                if (hasGeometry) validPrefabs++;
            }
            catch (Exception ex)
            {
                issues.Add("Prefab inspection failed: " + path + " — " + ex.Message);
            }
            finally
            {
                if (root != null) PrefabUtility.UnloadPrefabContents(root);
            }
        }

        foreach (string required in RequiredAnimationEvidence)
        {
            if (!clipNames.Any(name => name.IndexOf(required, StringComparison.OrdinalIgnoreCase) >= 0))
                issues.Add("Missing animation clip evidence: " + required);
        }

        report.Add("Creature: Thornmaw Boar (Level 1, Creature 01)");
        report.Add("Models: " + modelGuids.Length + " | Models containing mesh data: " + modelsWithMesh);
        report.Add("Models with a configured rig import type: " + modelsWithRig);
        report.Add("Prefabs: " + prefabGuids.Length + " | Prefabs containing geometry: " + validPrefabs);
        report.Add("Prefabs with Animator: " + prefabsWithAnimator);
        report.Add("Skinned mesh renderers with mesh: " + skinnedRenderers);
        report.Add("Static mesh renderers: " + staticRenderers);
        report.Add("Materials: " + materialGuids.Length + " | Textures: " + textureGuids.Length);
        report.Add("Animation clips detected: " +
                   (clipNames.Count == 0 ? "none" : string.Join(", ", clipNames.OrderBy(x => x))));
        report.Add("Required animation evidence: " + string.Join(", ", RequiredAnimationEvidence));

        if (modelGuids.Length == 0) issues.Add("No imported model found.");
        if (modelsWithMesh == 0) issues.Add("No model mesh data found.");
        if (prefabGuids.Length == 0) issues.Add("No authored creature prefab found.");
        if (validPrefabs == 0) issues.Add("No prefab with usable mesh geometry found.");
        if (skinnedRenderers == 0) issues.Add("No skinned mesh renderer found; production deformation rig is not evidenced.");
        if (prefabsWithAnimator == 0) issues.Add("No Animator component found on any creature prefab.");
        if (materialGuids.Length == 0 || textureGuids.Length == 0)
            issues.Add("Material/texture evidence is incomplete; inspect albedo, normal, roughness and other PBR maps manually.");

        report.Add("");
        report.Add(issues.Count == 0
            ? "[CHECKS PASSED] Automated import evidence exists. Artist review and device testing are still required."
            : "[INCOMPLETE] " + issues.Count + " issue(s) detected.");
        report.AddRange(issues.Select(x => "- " + x));
        report.Add("This audit does not judge anatomy, realism, animation quality, frame rate, or final visual quality.");

        string output = "THORNMAW BOAR IMPORT AUDIT\n" + string.Join("\n", report);
        if (issues.Count == 0) Debug.Log(output);
        else Debug.LogWarning(output);
    }
}
#endif
