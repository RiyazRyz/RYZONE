#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MysteryWorlds.EditorTools
{
    /// <summary>
    /// Read-only skin-weight and bind-pose audit for an authored Hero prefab.
    /// It checks structural data only; deformation must still be tested in motion.
    /// </summary>
    public sealed class MysteryWorldsHeroSkinWeightAudit : EditorWindow
    {
        [SerializeField] private GameObject heroRoot;
        [SerializeField] private float weightSumTolerance = 0.03f;
        private Vector2 scroll;
        private string report = "Assign the imported Hero prefab, then run the skin-weight audit.";

        [MenuItem("MYSTERY WORLDS/Art Pipeline/Hero Skin Weight & Bind Pose Audit")]
        private static void Open()
        {
            GetWindow<MysteryWorldsHeroSkinWeightAudit>("Hero Skin Audit");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Hero Skin Weight & Bind Pose Audit", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Read-only structural checks for every SkinnedMeshRenderer: mesh, bone array, root bone, bind-pose count, vertex weights, and bone indices. This does not deform the model or modify imported assets.",
                MessageType.Info);

            heroRoot = (GameObject)EditorGUILayout.ObjectField("Hero Prefab / Root", heroRoot, typeof(GameObject), true);
            weightSumTolerance = EditorGUILayout.Slider("Weight Sum Tolerance", weightSumTolerance, 0.001f, 0.1f);

            using (new EditorGUI.DisabledScope(heroRoot == null))
                if (GUILayout.Button("Run Skin Weight Audit", GUILayout.Height(30)))
                    report = BuildReport();

            if (GUILayout.Button("Copy Report"))
                EditorGUIUtility.systemCopyBuffer = report;

            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.TextArea(report, GUILayout.MinHeight(240), GUILayout.ExpandHeight(true));
            EditorGUILayout.EndScrollView();
        }

        private string BuildReport()
        {
            var sb = new StringBuilder(4096);
            var errors = new List<string>();
            var warnings = new List<string>();
            SkinnedMeshRenderer[] renderers = heroRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true);

            sb.AppendLine("MYSTERY WORLDS — HERO SKIN WEIGHT & BIND POSE AUDIT");
            sb.AppendLine("READ ONLY — no mesh, weights, bones, or import settings are changed.");
            sb.AppendLine("Hero: " + heroRoot.name);
            sb.AppendLine("Skinned Mesh Renderers: " + renderers.Length);
            sb.AppendLine();

            if (renderers.Length == 0)
                errors.Add("No SkinnedMeshRenderer found under the selected Hero root.");

            foreach (SkinnedMeshRenderer renderer in renderers)
            {
                sb.AppendLine("RENDERER: " + renderer.name);
                Mesh mesh = renderer.sharedMesh;
                Transform[] bones = renderer.bones ?? System.Array.Empty<Transform>();

                sb.AppendLine("  Mesh: " + (mesh == null ? "MISSING" : mesh.name));
                sb.AppendLine("  Vertices: " + (mesh == null ? 0 : mesh.vertexCount));
                sb.AppendLine("  Assigned bones: " + bones.Length);
                sb.AppendLine("  Root bone: " + (renderer.rootBone == null ? "MISSING" : renderer.rootBone.name));
                sb.AppendLine("  Bind poses: " + (mesh == null ? 0 : mesh.bindposes.Length));

                if (mesh == null)
                {
                    errors.Add(renderer.name + ": no mesh assigned.");
                    sb.AppendLine();
                    continue;
                }

                if (renderer.rootBone == null)
                    errors.Add(renderer.name + ": rootBone is not assigned.");
                if (bones.Length == 0)
                    errors.Add(renderer.name + ": no bones are assigned.");
                if (mesh.bindposes.Length == 0)
                    errors.Add(renderer.name + ": mesh has no bind poses.");
                if (mesh.bindposes.Length != bones.Length)
                    errors.Add(renderer.name + ": bind-pose count does not match assigned bone count.");

                BoneWeight[] weights = mesh.boneWeights;
                int verticesWithNoWeight = 0;
                int invalidBoneIndices = 0;
                int weightSumOutOfRange = 0;
                float minimumWeightSum = float.MaxValue;
                float maximumWeightSum = 0f;

                if (weights.Length != mesh.vertexCount)
                    errors.Add(renderer.name + ": legacy bone-weight array length does not match vertex count.");

                for (int i = 0; i < weights.Length; i++)
                {
                    BoneWeight w = weights[i];
                    float sum = w.weight0 + w.weight1 + w.weight2 + w.weight3;
                    minimumWeightSum = Mathf.Min(minimumWeightSum, sum);
                    maximumWeightSum = Mathf.Max(maximumWeightSum, sum);

                    if (sum <= 0.0001f)
                        verticesWithNoWeight++;
                    else if (Mathf.Abs(sum - 1f) > weightSumTolerance)
                        weightSumOutOfRange++;

                    if (w.weight0 > 0f && (w.boneIndex0 < 0 || w.boneIndex0 >= bones.Length)) invalidBoneIndices++;
                    if (w.weight1 > 0f && (w.boneIndex1 < 0 || w.boneIndex1 >= bones.Length)) invalidBoneIndices++;
                    if (w.weight2 > 0f && (w.boneIndex2 < 0 || w.boneIndex2 >= bones.Length)) invalidBoneIndices++;
                    if (w.weight3 > 0f && (w.boneIndex3 < 0 || w.boneIndex3 >= bones.Length)) invalidBoneIndices++;
                }

                if (weights.Length == 0)
                    warnings.Add(renderer.name + ": no legacy bone-weight data exposed; verify the mesh skinning format manually.");
                if (verticesWithNoWeight > 0)
                    errors.Add(renderer.name + ": vertices with no skin weight: " + verticesWithNoWeight);
                if (invalidBoneIndices > 0)
                    errors.Add(renderer.name + ": weighted bone indices outside assigned bone array: " + invalidBoneIndices);
                if (weightSumOutOfRange > 0)
                    warnings.Add(renderer.name + ": vertices whose weight sum differs from 1 beyond tolerance: " + weightSumOutOfRange);

                sb.AppendLine("  Weight records: " + weights.Length);
                sb.AppendLine("  Vertices without weights: " + verticesWithNoWeight);
                sb.AppendLine("  Invalid weighted bone indices: " + invalidBoneIndices);
                sb.AppendLine("  Weight sums outside tolerance: " + weightSumOutOfRange);
                if (weights.Length > 0)
                {
                    sb.AppendLine("  Minimum weight sum: " + minimumWeightSum.ToString("F4"));
                    sb.AppendLine("  Maximum weight sum: " + maximumWeightSum.ToString("F4"));
                }
                sb.AppendLine();
            }

            sb.AppendLine("STRUCTURAL RESULT: " + (errors.Count == 0 ? "NO BLOCKING STRUCTURE ERRORS DETECTED" : "REVIEW REQUIRED"));
            if (errors.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("ERRORS");
                foreach (string error in errors) sb.AppendLine("- " + error);
            }
            if (warnings.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("WARNINGS");
                foreach (string warning in warnings) sb.AppendLine("- " + warning);
            }

            sb.AppendLine();
            sb.AppendLine("MANUAL DEFORMATION TEST REQUIRED: rotate shoulders, elbows, wrists, hips, knees, ankles, neck, and spine through the intended range. Inspect twisting, collapsing, clipping, foot contact, and silhouette changes. A passing structural audit does not prove good deformation.");
            return sb.ToString();
        }
    }
}
#endif
