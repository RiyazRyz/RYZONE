#if UNITY_EDITOR
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MysteryWorlds.EditorTools
{
    /// <summary>
    /// Evidence-oriented intake audit for a selected character or environment prefab.
    /// This reports measurable structure only; it cannot certify artistic realism.
    /// </summary>
    public sealed class MysteryWorldsHDAssetIntakeAudit : EditorWindow
    {
        private GameObject assetRoot;
        private Vector2 scroll;
        private string report = "Select a model prefab or scene object, then run the audit.";

        [MenuItem("MYSTERY WORLDS/Art Pipeline/HD Asset Intake Audit")]
        private static void Open()
        {
            GetWindow<MysteryWorldsHDAssetIntakeAudit>("HD Asset Audit");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("HD Asset Intake Audit", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Checks measurable import evidence such as meshes, materials, textures, LODs, and humanoid rig data. " +
                "A passing report is not proof of realistic visual quality, licence permission, or Android performance.",
                MessageType.Info);

            assetRoot = (GameObject)EditorGUILayout.ObjectField(
                "Model / Prefab", assetRoot, typeof(GameObject), true);

            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.enabled = assetRoot != null;
                if (GUILayout.Button("Run Audit", GUILayout.Height(28)))
                    report = BuildReport(assetRoot);

                if (GUILayout.Button("Copy Report", GUILayout.Height(28)))
                    EditorGUIUtility.systemCopyBuffer = report;
                GUI.enabled = true;
            }

            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.TextArea(report, GUILayout.ExpandHeight(true), GUILayout.MinHeight(260));
            EditorGUILayout.EndScrollView();
        }

        private static string BuildReport(GameObject root)
        {
            var sb = new StringBuilder(4096);
            sb.AppendLine("MYSTERY WORLDS — HD ASSET INTAKE AUDIT");
            sb.AppendLine("Asset: " + root.name);
            sb.AppendLine("Generated: " + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            sb.AppendLine("NOTE: structural evidence only; manual visual, licence, and device review remain mandatory.");
            sb.AppendLine();

            var renderers = root.GetComponentsInChildren<Renderer>(true);
            var meshFilters = root.GetComponentsInChildren<MeshFilter>(true);
            var skinned = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            var lodGroups = root.GetComponentsInChildren<LODGroup>(true);
            var animators = root.GetComponentsInChildren<Animator>(true);

            long triangles = 0;
            int meshCount = 0;
            int meshesWithoutNormals = 0;
            int meshesWithoutUv0 = 0;
            foreach (var filter in meshFilters)
            {
                if (filter.sharedMesh == null) continue;
                meshCount++;
                triangles += CountTriangles(filter.sharedMesh);
                if (filter.sharedMesh.normals == null || filter.sharedMesh.normals.Length == 0)
                    meshesWithoutNormals++;
                if (filter.sharedMesh.uv == null || filter.sharedMesh.uv.Length == 0)
                    meshesWithoutUv0++;
            }
            foreach (var skin in skinned)
            {
                if (skin.sharedMesh == null) continue;
                meshCount++;
                triangles += CountTriangles(skin.sharedMesh);
                if (skin.sharedMesh.normals == null || skin.sharedMesh.normals.Length == 0)
                    meshesWithoutNormals++;
                if (skin.sharedMesh.uv == null || skin.sharedMesh.uv.Length == 0)
                    meshesWithoutUv0++;
            }

            int materialCount = 0;
            int renderersWithMissingMaterials = 0;
            int submeshMaterialMismatches = 0;
            int urpMaterialCount = 0;
            int materialWithoutTextureCount = 0;
            int materialsWithoutBaseColorMap = 0;
            int materialsWithoutNormalMap = 0;
            int materialsWithoutMetallicMap = 0;
            int maxTextureDimension = 0;
            var seenMaterials = new System.Collections.Generic.HashSet<Material>();
            foreach (var renderer in renderers)
            {
                var assignedMaterials = renderer.sharedMaterials;
                bool hasMissingMaterial = false;
                foreach (var material in assignedMaterials)
                    if (material == null) hasMissingMaterial = true;
                if (hasMissingMaterial) renderersWithMissingMaterials++;

                Mesh rendererMesh = renderer is SkinnedMeshRenderer skinnedRenderer
                    ? skinnedRenderer.sharedMesh
                    : (renderer.GetComponent<MeshFilter>() != null
                        ? renderer.GetComponent<MeshFilter>().sharedMesh : null);
                if (rendererMesh != null && assignedMaterials.Length != rendererMesh.subMeshCount)
                    submeshMaterialMismatches++;

                foreach (var material in assignedMaterials)
                {
                    if (material == null || !seenMaterials.Add(material)) continue;
                    materialCount++;
                    string shaderName = material.shader != null ? material.shader.name : "(missing shader)";
                    if (shaderName.StartsWith("Universal Render Pipeline", System.StringComparison.OrdinalIgnoreCase))
                        urpMaterialCount++;

                    bool hasTexture = false;
                    if (material.shader != null)
                    {
                        int propertyCount = material.shader.GetPropertyCount();
                        for (int i = 0; i < propertyCount; i++)
                        {
                            if (material.shader.GetPropertyType(i) != UnityEngine.Rendering.ShaderPropertyType.Texture)
                                continue;
                            string propertyName = material.shader.GetPropertyName(i);
                            var texture = material.GetTexture(propertyName);
                            if (texture == null) continue;
                            hasTexture = true;
                            maxTextureDimension = Mathf.Max(maxTextureDimension, texture.width, texture.height);
                        }
                    }
                    if (!hasTexture) materialWithoutTextureCount++;
                    if (!HasAssignedTexture(material, "_BaseMap", "_MainTex")) materialsWithoutBaseColorMap++;
                    if (!HasAssignedTexture(material, "_BumpMap", "_NormalMap")) materialsWithoutNormalMap++;
                    if (!HasAssignedTexture(material, "_MetallicGlossMap", "_MetallicMap")) materialsWithoutMetallicMap++;
                }
            }

            sb.AppendLine("STRUCTURE");
            sb.AppendLine("- Renderer components: " + renderers.Length);
            sb.AppendLine("- Mesh assets found: " + meshCount);
            sb.AppendLine("- Approx. source triangles: " + triangles);
            sb.AppendLine("- Unique materials: " + materialCount);
            sb.AppendLine("- URP shader materials: " + urpMaterialCount);
            sb.AppendLine("- Materials with no assigned texture properties: " + materialWithoutTextureCount);
            sb.AppendLine("- Largest referenced texture dimension: " + maxTextureDimension + " px");
            sb.AppendLine("- Materials without base-colour texture: " + materialsWithoutBaseColorMap);
            sb.AppendLine("- Materials without normal texture: " + materialsWithoutNormalMap);
            sb.AppendLine("- Materials without metallic texture: " + materialsWithoutMetallicMap);
            sb.AppendLine("- Meshes missing normals: " + meshesWithoutNormals);
            sb.AppendLine("- Meshes missing UV0: " + meshesWithoutUv0);
            sb.AppendLine("- Renderers with missing material slots: " + renderersWithMissingMaterials);
            sb.AppendLine("- Mesh/material submesh-count mismatches: " + submeshMaterialMismatches);
            sb.AppendLine("- LOD Groups: " + lodGroups.Length);
            for (int i = 0; i < lodGroups.Length; i++)
                sb.AppendLine("  LOD Group " + (i + 1) + ": " + lodGroups[i].GetLODs().Length + " levels");

            sb.AppendLine();
            sb.AppendLine("RIG AND ANIMATION");
            sb.AppendLine("- Animator components: " + animators.Length);
            for (int i = 0; i < animators.Length; i++)
            {
                var animator = animators[i];
                sb.AppendLine("  Animator " + (i + 1) + ": Avatar=" +
                    (animator.avatar != null ? animator.avatar.name : "MISSING") +
                    ", Humanoid=" + (animator.avatar != null && animator.avatar.isHuman) +
                    ", Controller=" + (animator.runtimeAnimatorController != null));
                if (animator.runtimeAnimatorController != null)
                {
                    var clips = animator.runtimeAnimatorController.animationClips;
                    sb.AppendLine("    Animation clips: " + (clips != null ? clips.Length : 0));
                }
            }

            sb.AppendLine();
            sb.AppendLine("REVIEW FLAGS");
            AddFlag(sb, renderers.Length > 0, "At least one Renderer exists.");
            AddFlag(sb, meshCount > 0, "At least one readable mesh reference exists.");
            AddFlag(sb, meshesWithoutNormals == 0, "All found meshes expose normals; inspect shading visually.");
            AddFlag(sb, meshesWithoutUv0 == 0, "All found meshes expose UV0; inspect UV quality visually.");
            AddFlag(sb, renderersWithMissingMaterials == 0, "No renderer has a null material slot.");
            AddFlag(sb, submeshMaterialMismatches == 0, "Renderer material-slot counts match mesh submesh counts.");
            AddFlag(sb, materialCount > 0, "At least one material exists.");
            AddFlag(sb, materialsWithoutBaseColorMap == 0, "Every material exposes an assigned base-colour texture; review intentional exceptions such as solid-colour materials.");
            AddFlag(sb, materialsWithoutNormalMap == 0, "Every material exposes an assigned normal texture; review intentional exceptions for simple materials.");
            AddFlag(sb, urpMaterialCount == materialCount && materialCount > 0,
                "All unique materials use a URP shader (verify shader appearance in the actual project).");
            AddFlag(sb, lodGroups.Length > 0, "At least one LOD Group exists; inspect every renderer and transition.");
            AddFlag(sb, animators.Length > 0, "Animator exists.");
            bool hasHumanoid = false;
            foreach (var animator in animators)
                if (animator.avatar != null && animator.avatar.isHuman) hasHumanoid = true;
            AddFlag(sb, hasHumanoid, "At least one valid Humanoid Avatar exists (required only for humanoid characters).");

            sb.AppendLine();
            sb.AppendLine("NOT CHECKED BY THIS TOOL");
            sb.AppendLine("- Artistic realism, topology quality, UV correctness, skinning deformation, facial quality, or animation naturalness.");
            sb.AppendLine("- Texture compression, mipmaps, normal-map correctness, material channel packing, and shader visual output.");
            sb.AppendLine("- UV distortion, overlapping UVs, tangent quality, mesh scale, and visual artefacts.");
            sb.AppendLine("- Asset licence, creator permissions, commercial-use rights, or redistribution terms.");
            sb.AppendLine("- Android frame time, memory, thermals, loading, touch layout, or foldable-screen behaviour.");
            sb.AppendLine("- Scene collision, gameplay correctness, multiplayer, or level integration.");
            sb.AppendLine();
            sb.AppendLine("DECISION: Treat this as a technical intake report only. Do not mark the asset approved until the full licence, visual, Unity, and Android gates pass.");
            return sb.ToString();
        }

        private static bool HasAssignedTexture(Material material, params string[] propertyNames)\n        {\n            if (material == null || material.shader == null) return false;\n            foreach (string propertyName in propertyNames)\n                if (material.HasProperty(propertyName) && material.GetTexture(propertyName) != null)\n                    return true;\n            return false;\n        }\n\n        private static long CountTriangles(Mesh mesh)
        {
            long count = 0;
            for (int i = 0; i < mesh.subMeshCount; i++)
            {
                if (mesh.GetTopology(i) != MeshTopology.Triangles) continue;
                count += (long)mesh.GetIndexCount(i) / 3L;
            }
            return count;
        }

        private static void AddFlag(StringBuilder sb, bool passed, string description)
        {
            sb.AppendLine((passed ? "[FOUND] " : "[REVIEW] ") + description);
        }
    }
}
#endif
