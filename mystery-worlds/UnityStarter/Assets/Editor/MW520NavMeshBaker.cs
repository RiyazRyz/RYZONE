// MYSTERY WORLDS V5.20 - Unity Editor NavMesh baker
// Uses Unity's built-in Navigation API; no third-party package is required.
// Place under Assets/Editor and run Tools > MYSTERY WORLDS > Bake V5.20 NavMesh.

#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

public static class MW520NavMeshBaker
{
    private const string MenuPath = "Tools/MYSTERY WORLDS/Bake V5.20 NavMesh";
    private const string OutputFolder = "Assets/MYSTERY_WORLDS/Generated";
    private const string OutputAsset = OutputFolder + "/MW520_Forest_NavMesh.asset";

    [MenuItem(MenuPath)]
    public static void Bake()
    {
        var sources = new List<NavMeshBuildSource>();
        var renderers = UnityEngine.Object.FindObjectsOfType<MeshRenderer>();

        Bounds bounds = default;
        bool hasBounds = false;
        int included = 0;
        int skipped = 0;

        foreach (var renderer in renderers)
        {
            if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy)
                continue;

            string objectName = renderer.gameObject.name.ToLowerInvariant();
            // Foliage is intentionally excluded from walkable geometry.
            if (objectName.Contains("canopy") ||
                objectName.Contains("grassclump") ||
                objectName.Contains("forestbush") ||
                objectName.Contains("navigation_reference") ||
                objectName.Contains("forestlake") ||
                objectName.EndsWith("_col") ||
                objectName.Contains("_lod1") ||
                objectName.Contains("_lod2"))
            {
                skipped++;
                continue;
            }

            var filter = renderer.GetComponent<MeshFilter>();
            if (filter == null || filter.sharedMesh == null)
            {
                skipped++;
                continue;
            }

            var source = new NavMeshBuildSource
            {
                shape = NavMeshBuildSourceShape.Mesh,
                sourceObject = filter.sharedMesh,
                transform = filter.transform.localToWorldMatrix,
                area = 0
            };
            sources.Add(source);
            included++;

            if (!hasBounds)
            {
                bounds = renderer.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }

        if (sources.Count == 0 || !hasBounds)
            throw new InvalidOperationException(
                "No eligible mesh geometry found. Import the V5.20 FBX into the open scene first.");

        // Add margin so the bake bounds cover the complete imported environment.
        bounds.Expand(new Vector3(4f, 8f, 4f));

        var settings = NavMesh.GetSettingsByID(0);
        if (settings.agentRadius <= 0f)
            settings.agentRadius = 0.35f;
        if (settings.agentHeight <= 0f)
            settings.agentHeight = 1.8f;
        if (settings.agentClimb <= 0f)
            settings.agentClimb = 0.35f;

        var data = NavMeshBuilder.BuildNavMeshData(
            settings, sources, bounds, Vector3.zero, Quaternion.identity);

        if (data == null)
            throw new InvalidOperationException("Unity NavMeshBuilder returned no NavMeshData.");

        if (!AssetDatabase.IsValidFolder("Assets/MYSTERY_WORLDS"))
            AssetDatabase.CreateFolder("Assets", "MYSTERY_WORLDS");
        if (!AssetDatabase.IsValidFolder(OutputFolder))
            AssetDatabase.CreateFolder("Assets/MYSTERY_WORLDS", "Generated");

        // Never delete a previously baked asset automatically. Keep each bake
        // recoverable and let the runtime loader reference the newly created asset.
        string outputAssetPath = AssetDatabase.GenerateUniqueAssetPath(OutputAsset);
        AssetDatabase.CreateAsset(data, outputAssetPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        var loaderObject = GameObject.Find("MW520_NavMesh_Runtime");
        if (loaderObject == null)
        {
            loaderObject = new GameObject("MW520_NavMesh_Runtime");
            Undo.RegisterCreatedObjectUndo(loaderObject, "Create MW520 NavMesh runtime loader");
        }

        var loader = loaderObject.GetComponent<MW520NavMeshRuntimeLoader>();
        if (loader == null)
            loader = Undo.AddComponent<MW520NavMeshRuntimeLoader>(loaderObject);
        loader.Data = data;

        EditorSceneManager.MarkSceneDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene());

        Debug.Log(
            "[MW520 NAVMESH] BAKE SUCCESS. " +
            "Sources=" + included + ", skipped=" + skipped +
            ", asset=" + outputAssetPath +
            ", runtimeLoader=MW520_NavMesh_Runtime.");

        EditorUtility.DisplayDialog(
            "MYSTERY WORLDS V5.20",
            "Unity NavMeshData created.\nIncluded mesh sources: " + included +
            "\nSkipped meshes: " + skipped +
            "\nAsset: " + outputAssetPath +
            "\n\nPlease inspect the blue walkable areas and test agent traversal before shipping.",
            "OK");
    }
}
#endif
