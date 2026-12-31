#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Checks the imported Thornmaw Boar quadruped rig evidence.
/// It does not modify import settings, create a rig, or certify animation quality.
/// </summary>
public static class ThornmawBoarRigAudit
{
    private const string Root =
        "Assets/MysteryWorlds/Art/Characters/ThornmawBoar";

    private const int SuggestedDeformBoneBudget = 65;

    [MenuItem("MYSTERY WORLDS/Creatures/Run Thornmaw Boar Rig Audit")]
    public static void Run()
    {
        var report = new List<string>();
        var issues = new List<string>();
        string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { Root });

        if (modelGuids.Length == 0)
        {
            Debug.LogWarning("THORNMAW RIG AUDIT\nNo imported model found under " + Root +
                             ". The rig cannot be audited until a model is imported.");
            return;
        }

        int inspectedModels = 0;
        int genericImports = 0;
        int skinnedMeshes = 0;
        int meshesWithWeights = 0;
        int missingRootBones = 0;
        int overBudgetMeshes = 0;

        foreach (string guid in modelGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer != null)
            {
                inspectedModels++;
                if (importer.animationType == ModelImporterAnimationType.Generic)
                    genericImports++;
                else
                    issues.Add(path + " is not configured as a Generic quadruped rig.");
            }

            GameObject asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (asset == null) continue;

            foreach (SkinnedMeshRenderer renderer in asset.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (renderer.sharedMesh == null)
                {
                    issues.Add(path + " contains a SkinnedMeshRenderer without a mesh.");
                    continue;
                }

                skinnedMeshes++;
                if (renderer.rootBone == null)
                {
                    missingRootBones++;
                    issues.Add(path + " has a skinned mesh without a root bone.");
                }

                Mesh mesh = renderer.sharedMesh;
                bool hasWeightData = mesh.boneWeights.Length > 0;
                var perVertexWeights = mesh.GetBonesPerVertex();
                try
                {
                    hasWeightData = hasWeightData ||
                                    (perVertexWeights.IsCreated && perVertexWeights.Length > 0);
                }
                finally
                {
                    if (perVertexWeights.IsCreated) perVertexWeights.Dispose();
                }

                if (hasWeightData) meshesWithWeights++;
                else issues.Add(renderer.name + " has no skin weight data evidence.");

                int boneCount = renderer.bones == null ? 0 : renderer.bones.Length;
                report.Add(path + " | renderer=" + renderer.name +
                           " | bones=" + boneCount +
                           " | vertices=" + mesh.vertexCount);

                if (boneCount > SuggestedDeformBoneBudget)
                {
                    overBudgetMeshes++;
                    issues.Add(renderer.name + " uses " + boneCount +
                               " bones; profile against the suggested " +
                               SuggestedDeformBoneBudget + "-bone mobile budget.");
                }

                if (boneCount == 0)
                    issues.Add(renderer.name + " has no bound bones.");
            }
        }

        report.Insert(0, "Models inspected: " + inspectedModels);
        report.Add("Generic-rig model imports: " + genericImports);
        report.Add("Skinned mesh renderers: " + skinnedMeshes);
        report.Add("Meshes with weight data evidence: " + meshesWithWeights);
        report.Add("Renderers missing root bone: " + missingRootBones);
        report.Add("Renderers above suggested bone budget: " + overBudgetMeshes);
        report.Add("");
        report.Add(issues.Count == 0
            ? "[STRUCTURAL CHECKS PASSED] Inspect deformation and animation manually."
            : "[NEEDS REVIEW] " + issues.Count + " issue(s).");
        report.AddRange(issues.Select(issue => "- " + issue));
        report.Add("This audit does not verify anatomical quality, weight-paint smoothness, gait, foot contact, or runtime performance.");

        string output = "THORNMAW BOAR QUADRUPED RIG AUDIT\n" + string.Join("\n", report);
        if (issues.Count == 0) Debug.Log(output);
        else Debug.LogWarning(output);
    }
}
#endif
