#if UNITY_EDITOR
using System;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Evidence-only intake audit for the Level 1 Golden Egg reward art.
/// Does not generate placeholder art, wire the reward flow, or certify visual quality.
/// </summary>
public static class MysteryWorldsGoldenEggArtIntakeAudit
{
    private const string Root = "Assets/MysteryWorlds/Art/Rewards/GoldenEgg";
    private const string ExpectedPrefabName = "PF_GoldenEgg";
    private const string ExpectedControllerName = "AC_GoldenEgg";
    private const string ExpectedRevealClip = "GE_Reveal";
    private const string ExpectedVfxName = "VFX_GoldenEggReveal";

    [MenuItem("MYSTERY WORLDS/Rewards/Run Golden Egg Art Intake Audit")]
    public static void Run()
    {
        var report = new StringBuilder(4096);
        report.AppendLine("MYSTERY WORLDS — STEP 15 GOLDEN EGG ART INTAKE");
        report.AppendLine("Root: " + Root);
        report.AppendLine("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        report.AppendLine("Evidence-only. This audit does not create or approve assets.");
        report.AppendLine();

        if (!AssetDatabase.IsValidFolder(Root))
        {
            report.AppendLine("[BLOCKED] Golden Egg art folder is missing.");
            Finish(report);
            return;
        }

        string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { Root });
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { Root });
        string[] materialGuids = AssetDatabase.FindAssets("t:Material", new[] { Root });
        string[] textureGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { Root });
        string[] clipGuids = AssetDatabase.FindAssets("t:AnimationClip", new[] { Root });
        string[] controllerGuids = AssetDatabase.FindAssets("t:AnimatorController", new[] { Root });

        report.AppendLine("Models: " + modelGuids.Length);
        report.AppendLine("Prefabs: " + prefabGuids.Length);
        report.AppendLine("Materials: " + materialGuids.Length);
        report.AppendLine("Textures: " + textureGuids.Length);
        report.AppendLine("Animation clips: " + clipGuids.Length);
        report.AppendLine("Animator controllers: " + controllerGuids.Length);

        bool modelHasMesh = false;
        foreach (string guid in modelGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (model == null) continue;
            if (model.GetComponentsInChildren<MeshFilter>(true).Any(x => x.sharedMesh != null) ||
                model.GetComponentsInChildren<SkinnedMeshRenderer>(true).Any(x => x.sharedMesh != null))
                modelHasMesh = true;
        }
        report.AppendLine(modelHasMesh ? "[OK] Imported model contains mesh data." :
            "[MISSING] No imported model mesh data found.");

        bool revealClipFound = clipGuids
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<AnimationClip>)
            .Any(clip => clip != null && clip.name == ExpectedRevealClip);
        report.AppendLine(revealClipFound ? "[OK] GE_Reveal clip found." :
            "[MISSING] Exact GE_Reveal animation clip not found.");

        bool controllerFound = controllerGuids
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>)
            .Any(controller => controller != null && controller.name == ExpectedControllerName);
        report.AppendLine(controllerFound ? "[OK] AC_GoldenEgg controller found." :
            "[MISSING] Exact AC_GoldenEgg controller not found.");

        bool prefabFound = false;
        bool prefabHasRenderer = false;
        bool prefabHasCollider = false;
        bool prefabHasAnimator = false;
        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null || prefab.name != ExpectedPrefabName) continue;
            prefabFound = true;
            prefabHasRenderer |= prefab.GetComponentsInChildren<Renderer>(true).Length > 0;
            prefabHasCollider |= prefab.GetComponentsInChildren<Collider>(true).Length > 0;
            foreach (Animator animator in prefab.GetComponentsInChildren<Animator>(true))
                prefabHasAnimator |= animator.runtimeAnimatorController != null &&
                    animator.runtimeAnimatorController.name == ExpectedControllerName;
        }
        report.AppendLine(prefabFound ? "[OK] PF_GoldenEgg prefab found." :
            "[MISSING] Exact PF_GoldenEgg prefab not found.");
        report.AppendLine(prefabHasRenderer ? "[OK] Prefab has a Renderer." :
            "[MISSING] Prefab has no Renderer.");
        report.AppendLine(prefabHasCollider ? "[OK] Prefab has a Collider." :
            "[MISSING] Prefab has no Collider.");
        report.AppendLine(prefabHasAnimator ? "[OK] Prefab Animator references AC_GoldenEgg." :
            "[MISSING] Prefab Animator/controller wiring not evidenced.");

        bool vfxFound = prefabGuids
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(path => path.IndexOf("/VFX/", StringComparison.OrdinalIgnoreCase) >= 0)
            .Select(AssetDatabase.LoadAssetAtPath<GameObject>)
            .Any(prefab => prefab != null && prefab.name == ExpectedVfxName &&
                prefab.GetComponentsInChildren<ParticleSystem>(true).Length > 0);
        report.AppendLine(vfxFound ? "[OK] VFX_GoldenEggReveal prefab with ParticleSystem found." :
            "[MISSING] VFX_GoldenEggReveal prefab/ParticleSystem not evidenced.");

        string[] requiredTextures = {
            "GE_Albedo", "GE_Normal", "GE_MetallicSmoothness", "GE_AO"
        };
        foreach (string textureName in requiredTextures)
        {
            bool found = textureGuids.Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<Texture2D>)
                .Any(texture => texture != null && texture.name == textureName);
            report.AppendLine((found ? "[OK] " : "[MISSING] ") + textureName);
        }

        report.AppendLine();
        bool structuralEvidence = modelHasMesh && revealClipFound && controllerFound &&
            prefabFound && prefabHasRenderer && prefabHasCollider && prefabHasAnimator &&
            vfxFound && requiredTextures.All(name => textureGuids
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<Texture2D>)
                .Any(texture => texture != null && texture.name == name));
        report.AppendLine(structuralEvidence
            ? "[STRUCTURAL EVIDENCE COMPLETE] Manual visual/runtime review is still required."
            : "[INCOMPLETE] One or more Golden Egg intake requirements are missing.");
        report.AppendLine("Not checked: gold material appearance, UV distortion, texture channel correctness, animation polish, VFX quality, licensing, scene UI wiring, reward grant semantics, Android performance, or device compatibility.");
        report.AppendLine("Do not mark the Golden Egg production-ready from this report alone.");

        Finish(report);
    }

    private static void Finish(StringBuilder report)
    {
        string output = report.ToString();
        Debug.Log(output);
        EditorGUIUtility.systemCopyBuffer = output;
    }
}
#endif
