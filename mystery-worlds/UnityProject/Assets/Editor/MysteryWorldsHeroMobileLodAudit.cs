#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MysteryWorlds.EditorTools
{
    /// <summary>
    /// Mobile-readiness evidence audit for an authored MYSTERY WORLDS hero prefab.
    /// Reports LOD coverage, mesh complexity, material slots, texture dimensions,
    /// and skinning counts. It never modifies assets and cannot certify visual quality.
    /// </summary>
    public sealed class MysteryWorldsHeroMobileLodAudit : EditorWindow
    {
        [SerializeField] private GameObject heroPrefab;
        [SerializeField, Min(1)] private int triangleWarning = 60000;
        [SerializeField, Min(1)] private int materialSlotWarning = 8;
        [SerializeField, Min(64)] private int textureDimensionWarning = 2048;
        [SerializeField, Min(1)] private int boneWarning = 120;
        private Vector2 scroll;
        private string report = "Assign the authored hero prefab and run the mobile LOD audit.";

        [MenuItem("MYSTERY WORLDS/Art Pipeline/Hero Mobile LOD Audit")]
        private static void Open()
        {
            GetWindow<MysteryWorldsHeroMobileLodAudit>("Hero Mobile LOD");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Hero Mobile LOD & Mesh Budget Audit", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Read-only structural audit. It checks LOD coverage and approximate mesh/material/texture budgets. Passing does not prove FPS, visual realism, deformation quality, or device compatibility.",
                MessageType.Info);

            heroPrefab = (GameObject)EditorGUILayout.ObjectField("Hero Prefab", heroPrefab, typeof(GameObject), false);
            triangleWarning = EditorGUILayout.IntField("Triangle Warning Threshold", triangleWarning);
            materialSlotWarning = EditorGUILayout.IntField("Material Slot Warning Threshold", materialSlotWarning);
            textureDimensionWarning = EditorGUILayout.IntField("Texture Dimension Warning (px)", textureDimensionWarning);
            boneWarning = EditorGUILayout.IntField("Bone Count Warning Threshold", boneWarning);

            using (new EditorGUI.DisabledScope(heroPrefab == null))
                if (GUILayout.Button("Run Read-only Audit", GUILayout.Height(28)))
                    report = BuildReport();

            if (GUILayout.Button("Copy Report"))
                EditorGUIUtility.systemCopyBuffer = report;

            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.TextArea(report, GUILayout.ExpandHeight(true), GUILayout.MinHeight(260));
            EditorGUILayout.EndScrollView();
        }

        private string BuildReport()
        {
            var sb = new StringBuilder(4096);
            var warnings = new List<string>();
            sb.AppendLine("MYSTERY WORLDS — HERO MOBILE LOD AUDIT");
            sb.AppendLine("Prefab: " + heroPrefab.name);
            sb.AppendLine("READ ONLY — no project assets are changed.");
            sb.AppendLine();

            LODGroup[] lodGroups = heroPrefab.GetComponentsInChildren<LODGroup>(true);
            SkinnedMeshRenderer[] skinned = heroPrefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            Renderer[] renderers = heroPrefab.GetComponentsInChildren<Renderer>(true);
            sb.AppendLine("LOD Groups: " + lodGroups.Length);
            sb.AppendLine("Renderers: " + renderers.Length);
            sb.AppendLine("Skinned Mesh Renderers: " + skinned.Length);

            if (lodGroups.Length == 0)
                warnings.Add("No LODGroup found. Add authored LOD meshes or document why the hero does not need LODs.");

            for (int i = 0; i < lodGroups.Length; i++)
            {
                LOD[] lods = lodGroups[i].GetLODs();
                sb.AppendLine("LODGroup " + lodGroups[i].name + ": " + lods.Length + " level(s)");
                if (lods.Length < 2)
                    warnings.Add(lodGroups[i].name + " has fewer than two LOD levels.");
                for (int level = 0; level < lods.Length; level++)
                {
                    int assigned = lods[level].renderers == null ? 0 : lods[level].renderers.Length;
                    sb.AppendLine("  LOD" + level + ": transition=" + lods[level].screenRelativeTransitionHeight.ToString("F3") +
                                  ", renderer references=" + assigned);
                    if (assigned == 0)
                        warnings.Add(lodGroups[i].name + " LOD" + level + " has no renderer references.");
                }
            }

            int totalTriangles = 0;
            int maxSingleMeshTriangles = 0;
            int materialSlots = 0;
            int maxTextureDimension = 0;
            var uniqueMaterials = new HashSet<Material>();
            var uniqueMeshes = new HashSet<Mesh>();

            foreach (Renderer renderer in renderers)
            {
                if (renderer == null) continue;
                materialSlots += renderer.sharedMaterials == null ? 0 : renderer.sharedMaterials.Length;
                if (renderer.sharedMaterials != null)
                    foreach (Material material in renderer.sharedMaterials)
                        if (material != null) uniqueMaterials.Add(material);

                Mesh mesh = null;
                if (renderer is SkinnedMeshRenderer skin)
                    mesh = skin.sharedMesh;
                else
                {
                    MeshFilter filter = renderer.GetComponent<MeshFilter>();
                    if (filter != null) mesh = filter.sharedMesh;
                }

                if (mesh != null && uniqueMeshes.Add(mesh))
                {
                    int triangles = 0;
                    for (int sub = 0; sub < mesh.subMeshCount; sub++)
                        triangles += (int)(mesh.GetIndexCount(sub) / 3);
                    totalTriangles += triangles;
                    maxSingleMeshTriangles = Mathf.Max(maxSingleMeshTriangles, triangles);
                    sb.AppendLine("Mesh " + mesh.name + ": vertices=" + mesh.vertexCount + ", triangles=" + triangles);
                }
            }

            foreach (Material material in uniqueMaterials)
            {
                if (material == null || material.shader == null) continue;
                int propertyCount = material.shader.GetPropertyCount();
                for (int p = 0; p < propertyCount; p++)
                {
                    if (material.shader.GetPropertyType(p) != UnityEngine.Rendering.ShaderPropertyType.Texture)
                        continue;
                    Texture texture = material.GetTexture(material.shader.GetPropertyName(p));
                    if (texture != null)
                        maxTextureDimension = Mathf.Max(maxTextureDimension, texture.width, texture.height);
                }
            }

            int totalBones = 0;
            int missingBones = 0;
            foreach (SkinnedMeshRenderer renderer in skinned)
            {
                if (renderer.sharedMesh == null)
                    warnings.Add(renderer.name + " has no skinned mesh.");
                totalBones += renderer.bones == null ? 0 : renderer.bones.Length;
                if (renderer.bones != null)
                    foreach (Transform bone in renderer.bones)
                        if (bone == null) missingBones++;
                if (renderer.rootBone == null)
                    warnings.Add(renderer.name + " has no root bone assigned.");
            }

            sb.AppendLine();
            sb.AppendLine("Unique meshes: " + uniqueMeshes.Count);
            sb.AppendLine("Approx. total unique-mesh triangles: " + totalTriangles);
            sb.AppendLine("Largest single mesh: " + maxSingleMeshTriangles + " triangles");
            sb.AppendLine("Material slots: " + materialSlots);
            sb.AppendLine("Unique materials: " + uniqueMaterials.Count);
            sb.AppendLine("Largest referenced texture dimension: " + maxTextureDimension + " px");
            sb.AppendLine("Skinned bone references: " + totalBones + " (missing: " + missingBones + ")");

            if (totalTriangles > triangleWarning)
                warnings.Add("Triangle count exceeds the configured review threshold (" + triangleWarning + ").");
            if (materialSlots > materialSlotWarning)
                warnings.Add("Material slots exceed the configured review threshold (" + materialSlotWarning + ").");
            if (maxTextureDimension > textureDimensionWarning)
                warnings.Add("A referenced texture exceeds the configured dimension threshold (" + textureDimensionWarning + " px).");
            if (totalBones > boneWarning)
                warnings.Add("Skinned bone references exceed the configured review threshold (" + boneWarning + ").");
            if (missingBones > 0)
                warnings.Add("Missing skin bone references were found: " + missingBones + ".");

            sb.AppendLine();
            sb.AppendLine(warnings.Count == 0 ? "STRUCTURAL REVIEW: no configured warnings." : "STRUCTURAL REVIEW: attention required.");
            foreach (string warning in warnings)
                sb.AppendLine("- " + warning);

            sb.AppendLine();
            sb.AppendLine("LIMITATIONS: shared meshes referenced by multiple LOD levels are counted once; triangle totals are not per-frame GPU cost. Texture streaming, shader variants, overdraw, skinning cost, animation CPU, memory, thermal throttling, and real Android FPS require an actual device build and profiling.");
            return sb.ToString();
        }
    }
}
#endif
