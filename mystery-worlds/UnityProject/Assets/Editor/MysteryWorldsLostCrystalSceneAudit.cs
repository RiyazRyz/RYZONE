#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Checks whether the authored Lost Crystal production scene contains its
/// required world and gameplay systems. This is a presence audit only; it
/// cannot certify visual quality, gameplay correctness, or device performance.
/// </summary>
public static class MysteryWorldsLostCrystalSceneAudit
{
    private static readonly string[][] RequiredNameGroups =
    {
        new[] { "forest", "tree", "foliage" },
        new[] { "mountain", "cliff", "rock" },
        new[] { "river", "water" },
        new[] { "waterfall" },
        new[] { "bridge" },
        new[] { "village", "building", "house" },
        new[] { "castle" },
        new[] { "rock titan", "rocktitan" }
    };

    private static readonly string[] RequiredLabels =
    {
        "Forest / foliage",
        "Mountain / cliff / rock",
        "River / water",
        "Waterfall",
        "Bridge",
        "Village / buildings",
        "Castle",
        "Rock Titan boss"
    };

    [MenuItem("MYSTERY WORLDS/World Building/Audit Lost Crystal Scene")]
    public static void Run()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || string.IsNullOrEmpty(scene.path))
        {
            EditorUtility.DisplayDialog("Lost Crystal Audit",
                "Open and save the authored Lost Crystal scene before running this audit.", "OK");
            return;
        }

        GameObject[] objects = UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        var missing = new List<string>();
        var report = new List<string>();
        report.Add("Scene: " + scene.path);

        for (int i = 0; i < RequiredNameGroups.Length; i++)
        {
            bool found = ContainsNamedObject(objects, RequiredNameGroups[i]);
            report.Add((found ? "[FOUND] " : "[MISSING] ") + RequiredLabels[i]);
            if (!found) missing.Add("Add and name an authored " + RequiredLabels[i] + " object.");
        }

        Terrain terrain = UnityEngine.Object.FindFirstObjectByType<Terrain>();
        bool hasTerrain = terrain != null;
        bool hasTerrainCollider = terrain != null && terrain.GetComponent<TerrainCollider>() != null;
        bool hasDirectionalSun = RenderSettings.sun != null &&
                                 RenderSettings.sun.type == LightType.Directional;
        bool hasPlayer = UnityEngine.Object.FindFirstObjectByType<MysteryWorldsThirdPersonController>() != null;
        bool hasCamera = Camera.main != null;
        bool hasCharacterController = UnityEngine.Object.FindFirstObjectByType<CharacterController>() != null;

        report.Add((hasTerrain ? "[FOUND] " : "[MISSING] ") + "Unity Terrain");
        report.Add((hasTerrainCollider ? "[FOUND] " : "[MISSING] ") + "Terrain collision component");
        report.Add((hasDirectionalSun ? "[FOUND] " : "[MISSING] ") + "Directional sun");
        report.Add((hasPlayer ? "[FOUND] " : "[MISSING] ") + "Third-person player controller");
        report.Add((hasCamera ? "[FOUND] " : "[MISSING] ") + "Main gameplay camera");
        report.Add((hasCharacterController ? "[FOUND] " : "[MISSING] ") + "CharacterController collision");

        if (!hasTerrain) missing.Add("Add the authored terrain and validate terrain materials/collision.");
        if (!hasTerrainCollider) missing.Add("Add or restore the TerrainCollider so the player can stand on the terrain.");
        if (!hasDirectionalSun) missing.Add("Assign a directional gameplay sun.");
        if (!hasPlayer) missing.Add("Integrate the real animated player prefab and third-person controller.");
        if (!hasCamera) missing.Add("Add and configure the third-person gameplay camera.");
        if (!hasCharacterController) missing.Add("Configure player collision with a fitted CharacterController.");

        bool hasVisibleWaterRenderer = ContainsNamedRenderer(objects, "river", "water", "waterfall");
        report.Add((hasVisibleWaterRenderer ? "[FOUND] " : "[MISSING] ") + "Visible water renderer near river/waterfall");
        if (!hasVisibleWaterRenderer)
            missing.Add("Add a real water surface/river/waterfall renderer and validate shoreline transitions.");

        bool hasLodGroup = UnityEngine.Object.FindFirstObjectByType<LODGroup>() != null;
        bool hasSkinnedMesh = UnityEngine.Object.FindFirstObjectByType<SkinnedMeshRenderer>() != null;
        bool hasAnimatedController = HasAnimatorControllerWithClips(objects);
        bool hasPbrMaterialEvidence = HasPbrMaterialEvidence(objects);
        bool hasHumanoidPlayerAvatar = HasHumanoidAvatar(objects);

        report.Add((hasLodGroup ? "[FOUND] " : "[MISSING] ") + "At least one LODGroup for scalable scene detail");
        report.Add((hasSkinnedMesh ? "[FOUND] " : "[MISSING] ") + "SkinnedMeshRenderer for a deforming character/creature");
        report.Add((hasAnimatedController ? "[FOUND] " : "[MISSING] ") + "Animator with controller and at least one animation clip");
        report.Add((hasPbrMaterialEvidence ? "[FOUND] " : "[MISSING] ") + "URP material with base-colour and normal/metallic texture evidence");
        report.Add((hasHumanoidPlayerAvatar ? "[FOUND] " : "[MISSING] ") + "Valid Humanoid Avatar");

        if (!hasLodGroup) missing.Add("Add and configure LODGroups for appropriate environment or character assets.");
        if (!hasSkinnedMesh) missing.Add("Add a real skinned character or creature mesh.");
        if (!hasAnimatedController) missing.Add("Assign an Animator Controller containing usable animation clips.");
        if (!hasPbrMaterialEvidence) missing.Add("Assign URP-compatible PBR materials with suitable texture maps.");
        if (!hasHumanoidPlayerAvatar) missing.Add("Assign a valid Humanoid Avatar to the player Animator.");

        Debug.Log("MYSTERY WORLDS — LOST CRYSTAL SCENE AUDIT\n" +
                  string.Join("\n", report) +
                  "\n\nMissing requirements:\n- " +
                  (missing.Count == 0 ? "None detected by presence checks." : string.Join("\n- ", missing)));

        EditorUtility.DisplayDialog("Lost Crystal Scene Audit",
            "Presence/evidence checks passed: " + (20 - missing.Count) + " / 20" +
            "\nMissing checks: " + missing.Count +
            "\n\nSee the Console for details. This audit checks presence and names only; it does not certify realistic visuals, animation quality, boss behaviour, multiplayer, or Android performance.",
            "OK");
    }

    private static bool ContainsNamedObject(GameObject[] objects, string[] keywords)
    {
        foreach (GameObject obj in objects)
        {
            if (obj == null || !obj.scene.IsValid()) continue;
            string name = obj.name.ToLowerInvariant();
            foreach (string keyword in keywords)
                if (name.Contains(keyword)) return true;
        }
        return false;
    }

    private static bool HasAnimatorControllerWithClips(GameObject[] objects)
    {
        foreach (GameObject obj in objects)
        {
            if (obj == null || !obj.scene.IsValid()) continue;
            Animator animator = obj.GetComponent<Animator>();
            if (animator == null || animator.runtimeAnimatorController == null) continue;
            AnimationClip[] clips = animator.runtimeAnimatorController.animationClips;
            if (clips != null && clips.Length > 0) return true;
        }
        return false;
    }

    private static bool HasPbrMaterialEvidence(GameObject[] objects)
    {
        foreach (GameObject obj in objects)
        {
            if (obj == null || !obj.scene.IsValid()) continue;
            Renderer[] renderers = obj.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer renderer in renderers)
            {
                if (renderer == null) continue;
                foreach (Material material in renderer.sharedMaterials)
                {
                    if (material == null || material.shader == null) continue;
                    bool isUrp = material.shader.name.StartsWith("Universal Render Pipeline", StringComparison.OrdinalIgnoreCase);
                    bool hasBaseTexture = material.HasProperty("_BaseMap") && material.GetTexture("_BaseMap") != null;
                    bool hasLegacyBaseTexture = material.HasProperty("_MainTex") && material.GetTexture("_MainTex") != null;
                    bool hasNormalMap = material.HasProperty("_BumpMap") && material.GetTexture("_BumpMap") != null;
                    bool hasMetallicMap = material.HasProperty("_MetallicGlossMap") && material.GetTexture("_MetallicGlossMap") != null;
                    if (isUrp && (hasBaseTexture || hasLegacyBaseTexture) && (hasNormalMap || hasMetallicMap)) return true;
                }
            }
        }
        return false;
    }

    private static bool HasHumanoidAvatar(GameObject[] objects)
    {
        foreach (GameObject obj in objects)
        {
            if (obj == null || !obj.scene.IsValid()) continue;
            Animator[] animators = obj.GetComponentsInChildren<Animator>(true);
            foreach (Animator animator in animators)
                if (animator != null && animator.avatar != null && animator.avatar.isValid && animator.avatar.isHuman)
                    return true;
        }
        return false;
    }

    private static bool ContainsNamedRenderer(GameObject[] objects, params string[] keywords)
    {
        foreach (GameObject obj in objects)
        {
            if (obj == null || !obj.scene.IsValid() || obj.GetComponent<Renderer>() == null) continue;
            string name = obj.name.ToLowerInvariant();
            foreach (string keyword in keywords)
                if (name.Contains(keyword)) return true;
        }
        return false;
    }
}
#endif
