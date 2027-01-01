#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Evidence-based art intake audit for all 14 Level 1 creatures.
/// Inspects imported model and prefab structure without generating placeholder art.
/// A report is not approval of realism, animation quality, licensing, or device performance.
/// </summary>
public static class MysteryWorldsLevel1CreatureArtAudit
{
    private sealed class CreatureSpec
    {
        public readonly string Id;
        public readonly string Folder;
        public CreatureSpec(string id, string folder) { Id = id; Folder = folder; }
    }

    private static readonly CreatureSpec[] Creatures =
    {
        new CreatureSpec("thornmaw-boar", "ThornmawBoar"),
        new CreatureSpec("mirefang-crocodile", "MirefangCrocodile"),
        new CreatureSpec("canopy-prowler", "CanopyProwler"),
        new CreatureSpec("venomcrest-serpent", "VenomcrestSerpent"),
        new CreatureSpec("stonehide-bear", "StonehideBear"),
        new CreatureSpec("webveil-spider", "WebveilSpider"),
        new CreatureSpec("emberclaw-scorpion", "EmberclawScorpion"),
        new CreatureSpec("mistfang-wolf", "MistfangWolf"),
        new CreatureSpec("cliffstorm-eagle", "CliffstormEagle"),
        new CreatureSpec("rootbreaker-ram", "RootbreakerRam"),
        new CreatureSpec("deepwater-guardian", "DeepwaterGuardian"),
        new CreatureSpec("nightglass-panther", "NightglassPanther"),
        new CreatureSpec("ironback-monitor", "IronbackMonitor"),
        new CreatureSpec("rock-titan", "RockTitan")
    };

    private const string ArtRoot = "Assets/MysteryWorlds/Art/Characters";

    [MenuItem("MYSTERY WORLDS/Creatures/Run All 14 Creature Art Intake Audits")]
    public static void Run()
    {
        var sb = new StringBuilder(8192);
        int completeEvidence = 0;
        int missingFolders = 0;
        int missingModels = 0;
        int missingPrefabs = 0;
        int missingSkinnedRigs = 0;
        int missingMaterials = 0;
        int meshIssues = 0;
        int missingAnimatorControllers = 0;
        int lowClipEvidence = 0;
        int missingLodEvidence = 0;
        int missingColliderEvidence = 0;

        sb.AppendLine("MYSTERY WORLDS — LEVEL 1 / 14 CREATURE ART INTAKE");
        sb.AppendLine("Root: " + ArtRoot);
        sb.AppendLine("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        sb.AppendLine("Evidence-only audit. No assets are created, modified, or approved by this tool.");
        sb.AppendLine();

        foreach (CreatureSpec creature in Creatures)
        {
            string root = ArtRoot + "/" + creature.Folder;
            sb.AppendLine("=== " + creature.Id + " ===");

            if (!AssetDatabase.IsValidFolder(root))
            {
                missingFolders++;
                sb.AppendLine("[MISSING] Art folder: " + root);
                sb.AppendLine();
                continue;
            }

            string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { root });
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { root });
            string[] materialGuids = AssetDatabase.FindAssets("t:Material", new[] { root });
            string[] textureGuids = AssetDatabase.FindAssets("t:Texture2D", new[] { root });

            if (modelGuids.Length == 0) missingModels++;
            if (prefabGuids.Length == 0) missingPrefabs++;
            if (materialGuids.Length == 0) missingMaterials++;

            int meshCount = 0;
            int skinnedCount = 0;
            int missingRootBoneCount = 0;
            int missingBoneCount = 0;
            int missingUvCount = 0;
            int missingNormalCount = 0;
            int invalidBoundsCount = 0;
            int animatorCount = 0;
            int animatorControllers = 0;
            int animationClipCount = 0;
            int lodGroupCount = 0;
            int colliderCount = 0;
            long triangleCount = 0;
            var seenMeshes = new HashSet<Mesh>();

            foreach (string guid in modelGuids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
                if (model == null) continue;

                foreach (SkinnedMeshRenderer skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    if (skin.sharedMesh == null) continue;
                    skinnedCount++;
                    if (skin.rootBone == null) missingRootBoneCount++;
                    if (skin.bones == null || skin.bones.Length == 0) missingBoneCount++;
                    InspectMesh(skin.sharedMesh, seenMeshes, ref meshCount, ref triangleCount,
                        ref missingUvCount, ref missingNormalCount, ref invalidBoundsCount);
                }

                foreach (MeshFilter filter in model.GetComponentsInChildren<MeshFilter>(true))
                    if (filter.sharedMesh != null)
                        InspectMesh(filter.sharedMesh, seenMeshes, ref meshCount, ref triangleCount,
                            ref missingUvCount, ref missingNormalCount, ref invalidBoundsCount);
            }

            foreach (string guid in prefabGuids)
            {
                string assetPath = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
                if (prefab == null) continue;
                foreach (SkinnedMeshRenderer skin in prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    if (skin.rootBone == null) missingRootBoneCount++;
                    if (skin.bones == null || skin.bones.Length == 0) missingBoneCount++;
                    if (skin.sharedMesh == null) continue;
                    InspectMesh(skin.sharedMesh, seenMeshes, ref meshCount, ref triangleCount,
                        ref missingUvCount, ref missingNormalCount, ref invalidBoundsCount);
                }

                Animator[] animators = prefab.GetComponentsInChildren<Animator>(true);
                animatorCount += animators.Length;
                foreach (Animator animator in animators)
                {
                    if (animator.runtimeAnimatorController == null) continue;
                    animatorControllers++;
                    if (animator.runtimeAnimatorController.animationClips != null)
                        animationClipCount += animator.runtimeAnimatorController.animationClips
                            .Where(clip => clip != null).Select(clip => clip.name).Distinct().Count();
                }

                lodGroupCount += prefab.GetComponentsInChildren<LODGroup>(true).Length;
                colliderCount += prefab.GetComponentsInChildren<Collider>(true).Length;
            }

            if (skinnedCount == 0) missingSkinnedRigs++;
            if (missingUvCount + missingNormalCount + invalidBoundsCount > 0)
                meshIssues += missingUvCount + missingNormalCount + invalidBoundsCount;
            if (animatorControllers == 0) missingAnimatorControllers++;
            if (animationClipCount < 5) lowClipEvidence++;
            if (lodGroupCount == 0) missingLodEvidence++;
            if (colliderCount == 0) missingColliderEvidence++;

            bool evidence = modelGuids.Length > 0 && prefabGuids.Length > 0 &&
                            meshCount > 0 && skinnedCount > 0 && materialGuids.Length > 0 &&
                            textureGuids.Length > 0 && missingRootBoneCount == 0 &&
                            missingBoneCount == 0 && missingUvCount == 0 &&
                            missingNormalCount == 0 && invalidBoundsCount == 0 &&
                            animatorControllers > 0 && animationClipCount >= 5;
            if (evidence) completeEvidence++;

            sb.AppendLine("Models: " + modelGuids.Length + " | Prefabs: " + prefabGuids.Length);
            sb.AppendLine("Meshes: " + meshCount + " | Approx triangles: " + triangleCount);
            sb.AppendLine("Skinned renderers: " + skinnedCount +
                          " | Missing root bones: " + missingRootBoneCount +
                          " | Missing bone arrays: " + missingBoneCount);
            sb.AppendLine("Materials: " + materialGuids.Length + " | Textures: " + textureGuids.Length);
            sb.AppendLine("Animators: " + animatorCount + " | Controllers: " + animatorControllers +
                          " | Distinct animation clips: " + animationClipCount);
            sb.AppendLine("LOD groups: " + lodGroupCount + " | Colliders: " + colliderCount);
            if (lodGroupCount == 0) sb.AppendLine("[REVIEW] No LODGroup evidence; check mobile distance LOD plan.");
            if (colliderCount == 0) sb.AppendLine("[REVIEW] No Collider evidence; check creature combat hitbox setup.");
            sb.AppendLine("Meshes missing complete UV0: " + missingUvCount +
                          " | Missing complete normals: " + missingNormalCount +
                          " | Near-zero bounds: " + invalidBoundsCount);
            sb.AppendLine(evidence
                ? "[STRUCTURAL EVIDENCE COMPLETE] Manual review and runtime tests still required."
                : "[INCOMPLETE] One or more production intake requirements are not evidenced.");
            sb.AppendLine();
        }

        sb.AppendLine("=== SUMMARY ===");
        sb.AppendLine("Creature IDs checked: " + Creatures.Length);
        sb.AppendLine("Complete structural evidence sets: " + completeEvidence);
        sb.AppendLine("Missing art folders: " + missingFolders);
        sb.AppendLine("Missing model sets: " + missingModels);
        sb.AppendLine("Missing prefab sets: " + missingPrefabs);
        sb.AppendLine("Missing skinned-rig evidence: " + missingSkinnedRigs);
        sb.AppendLine("Missing material sets: " + missingMaterials);
        sb.AppendLine("Mesh structural findings: " + meshIssues);
        sb.AppendLine("Prefab sets without Animator Controller: " + missingAnimatorControllers);
        sb.AppendLine("Prefab sets with fewer than five distinct animation clips: " + lowClipEvidence);
        sb.AppendLine("Prefab sets without LODGroup review evidence: " + missingLodEvidence);
        sb.AppendLine("Prefab sets without Collider review evidence: " + missingColliderEvidence);
        sb.AppendLine("Not checked: artistic realism, topology quality, UV distortion, weight-paint quality, gait, animation polish, texture channel correctness, collider shape suitability, LOD transition quality, licence rights, scene integration, Android frame time, memory, or thermals.");
        sb.AppendLine("Do not mark any creature production-ready from this report alone.");

        string report = sb.ToString();
        Debug.Log(report);
        EditorGUIUtility.systemCopyBuffer = report;
    }

    private static void InspectMesh(
        Mesh mesh, HashSet<Mesh> seen, ref int meshCount, ref long triangles,
        ref int missingUv, ref int missingNormals, ref int invalidBounds)
    {
        if (mesh == null || !seen.Add(mesh)) return;
        meshCount++;
        triangles += CountTriangles(mesh);
        if (mesh.uv == null || mesh.uv.Length != mesh.vertexCount) missingUv++;
        if (mesh.normals == null || mesh.normals.Length != mesh.vertexCount) missingNormals++;
        if (mesh.bounds.size.sqrMagnitude < 0.000001f) invalidBounds++;
    }

    private static long CountTriangles(Mesh mesh)
    {
        long total = 0;
        for (int i = 0; i < mesh.subMeshCount; i++)
            if (mesh.GetTopology(i) == MeshTopology.Triangles)
                total += (long)mesh.GetIndexCount(i) / 3L;
        return total;
    }
}
#endif
