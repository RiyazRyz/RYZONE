#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Non-destructive structural validation for the artist-imported Thornmaw Boar prefab.
/// It never creates placeholder art, changes assets, or certifies visual/animation quality.
/// </summary>
public static class ThornmawBoarPrefabValidationAudit
{
    private const string PrefabPath =
        "Assets/MysteryWorlds/Art/Characters/ThornmawBoar/Prefabs/PF_ThornmawBoar.prefab";

    private static readonly string[] RequiredClips =
    {
        "TB_Idle", "TB_Walk", "TB_Run", "TB_Charge", "TB_Attack",
        "TB_Hit", "TB_Retreat", "TB_Turn_L", "TB_Turn_R", "TB_Stagger"
    };

    [MenuItem("MYSTERY WORLDS/Creatures/Run Thornmaw Boar Prefab Validation")]
    public static void Run()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null)
        {
            Debug.LogWarning("THORNMAW PREFAB VALIDATION\nPrefab not found: " + PrefabPath +
                             "\nImport and review the real creature model before building its prefab.");
            return;
        }

        var errors = new List<string>();
        var warnings = new List<string>();
        var summary = new List<string>();

        SkinnedMeshRenderer[] skinned = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        MeshFilter[] staticMeshes = prefab.GetComponentsInChildren<MeshFilter>(true);
        Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);
        Animator[] animators = prefab.GetComponentsInChildren<Animator>(true);
        Collider[] colliders = prefab.GetComponentsInChildren<Collider>(true);
        LODGroup[] lodGroups = prefab.GetComponentsInChildren<LODGroup>(true);

        int usableSkinned = skinned.Count(r => r.sharedMesh != null);
        int usableStatic = staticMeshes.Count(f => f.sharedMesh != null);
        if (usableSkinned == 0 && usableStatic == 0)
            errors.Add("No usable mesh geometry was found.");
        if (skinned.Length == 0)
            warnings.Add("No SkinnedMeshRenderer found; confirm this is intentional for the final creature.");

        var inspectedMeshes = new HashSet<Mesh>();
        foreach (SkinnedMeshRenderer renderer in skinned)
        {
            if (renderer.sharedMesh != null && inspectedMeshes.Add(renderer.sharedMesh))
                ValidateMeshData(renderer.sharedMesh, renderer.name, errors, warnings);
        }

        foreach (MeshFilter filter in staticMeshes)
        {
            if (filter.sharedMesh != null && inspectedMeshes.Add(filter.sharedMesh))
                ValidateMeshData(filter.sharedMesh, filter.name, errors, warnings);
        }

        foreach (SkinnedMeshRenderer renderer in skinned)
        {
            if (renderer.sharedMesh == null)
                errors.Add(renderer.name + " has no skinned mesh.");
            if (renderer.rootBone == null)
                errors.Add(renderer.name + " has no root bone.");
            if (renderer.bones == null || renderer.bones.Length == 0)
                errors.Add(renderer.name + " has no bound bones.");
        }

        if (animators.Length == 0)
            errors.Add("No Animator component found.");
        else
        {
            foreach (Animator animator in animators)
            {
                if (animator.avatar == null)
                    warnings.Add(animator.name + " has no Avatar asset assigned; verify the Generic rig setup.");
                if (animator.runtimeAnimatorController == null)
                {
                    errors.Add(animator.name + " has no Animator Controller.");
                    continue;
                }

                string[] clipNames = animator.runtimeAnimatorController.animationClips
                    .Where(clip => clip != null)
                    .Select(clip => clip.name)
                    .Distinct()
                    .ToArray();

                foreach (string required in RequiredClips)
                    if (!clipNames.Contains(required))
                        errors.Add("Animator Controller is missing required clip: " + required);

                summary.Add(animator.name + " controller: " +
                            animator.runtimeAnimatorController.name +
                            " | clips found: " + clipNames.Length);
            }
        }

        foreach (Renderer renderer in renderers)
        {
            Material[] materials = renderer.sharedMaterials;
            if (materials == null || materials.Length == 0)
                errors.Add(renderer.name + " has no material slots.");
            else if (materials.Any(material => material == null))
                errors.Add(renderer.name + " contains an empty material slot.");

            if (renderer is SkinnedMeshRenderer skin && skin.sharedMesh != null &&
                skin.sharedMesh.vertexCount <= 0)
                errors.Add(renderer.name + " has an empty skinned mesh.");
        }

        if (colliders.Length == 0)
            warnings.Add("No colliders found; add and test gameplay hit/interaction colliders as needed.");
        if (lodGroups.Length == 0)
            warnings.Add("No LODGroup found; mobile distance LODs still need review.");

        foreach (LODGroup group in lodGroups)
        {
            if (group.GetLODs().Length == 0)
                errors.Add(group.name + " has an empty LODGroup.");
        }

        summary.Insert(0, "Prefab: " + PrefabPath);
        summary.Add("Usable skinned meshes: " + usableSkinned);
        summary.Add("Usable static meshes: " + usableStatic);
        summary.Add("Renderers: " + renderers.Length);
        summary.Add("Colliders: " + colliders.Length);
        summary.Add("LOD groups: " + lodGroups.Length);
        summary.Add("Animator components: " + animators.Length);
        summary.Add("");
        summary.Add(errors.Count == 0
            ? "[STRUCTURAL CHECKS PASSED] Manual visual, deformation, animation and device tests remain required."
            : "[FAILED] " + errors.Count + " blocking structural issue(s).");
        summary.AddRange(errors.Select(item => "ERROR: " + item));
        summary.AddRange(warnings.Select(item => "REVIEW: " + item));
        summary.Add("This audit does not certify anatomy, texture quality, animation polish, combat balance, or Android performance.");

        string report = "THORNMAW BOAR PREFAB VALIDATION\n" + string.Join("\n", summary);
        if (errors.Count == 0 && warnings.Count == 0) Debug.Log(report);
        else Debug.LogWarning(report);
    }

    private static void ValidateMeshData(
        Mesh mesh, string ownerName, List<string> errors, List<string> warnings)
    {
        if (mesh.vertexCount <= 0)
        {
            errors.Add(ownerName + " mesh has no vertices: " + mesh.name);
            return;
        }

        if (mesh.triangles == null || mesh.triangles.Length < 3)
            errors.Add(ownerName + " mesh has no triangle data: " + mesh.name);

        if (mesh.uv == null || mesh.uv.Length != mesh.vertexCount)
            errors.Add(ownerName + " mesh is missing a complete UV0 channel: " + mesh.name);

        if (mesh.normals == null || mesh.normals.Length != mesh.vertexCount)
            warnings.Add(ownerName + " mesh has no complete imported normals; verify normal generation: " + mesh.name);

        Vector3 size = mesh.bounds.size;
        if (size.sqrMagnitude < 0.000001f)
            errors.Add(ownerName + " mesh has near-zero bounds; check model import scale and geometry: " + mesh.name);
    }
}
#endif
