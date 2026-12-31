#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Structural audit for authored terrain, mountains, cliffs, and LOD coverage.
/// It does not generate placeholder terrain or certify visual quality.
/// </summary>
public sealed class MysteryWorldsTerrainMountainAudit : EditorWindow
{
    [SerializeField] private string mountainNameHint = "Mountain";
    [SerializeField] private string cliffNameHint = "Cliff";
    [SerializeField] private bool requireMountainLod = true;
    [SerializeField] private bool requireCliffCollider = true;

    [MenuItem("MYSTERY WORLDS/Art Pipeline/Terrain Mountain LOD Audit")]
    private static void Open()
    {
        GetWindow<MysteryWorldsTerrainMountainAudit>("Terrain & Mountain Audit");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Terrain, Mountain & Cliff Audit", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Checks authored scene structure, terrain layers, collision, mesh renderers, and LOD Groups. This is not a visual-quality, licence, or Android-performance certification.",
            MessageType.Info);

        mountainNameHint = EditorGUILayout.TextField("Mountain Name Contains", mountainNameHint);
        cliffNameHint = EditorGUILayout.TextField("Cliff Name Contains", cliffNameHint);
        requireMountainLod = EditorGUILayout.Toggle("Require LOD on Mountain Objects", requireMountainLod);
        requireCliffCollider = EditorGUILayout.Toggle("Require Cliff Collider", requireCliffCollider);

        EditorGUILayout.Space();
        if (GUILayout.Button("Audit Active Scene"))
            RunAudit();
    }

    private void RunAudit()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
        {
            EditorUtility.DisplayDialog("Terrain & Mountain Audit", "Open a valid scene first.", "OK");
            return;
        }

        var errors = new List<string>();
        var warnings = new List<string>();

        Terrain[] terrains = FindComponents<Terrain>(scene);
        if (terrains.Length == 0)
            errors.Add("No Terrain component was found.");
        else
        {
            foreach (Terrain terrain in terrains)
            {
                if (terrain.terrainData == null)
                {
                    errors.Add(terrain.name + ": TerrainData is missing.");
                    continue;
                }

                TerrainData data = terrain.terrainData;
                if (data.size.x <= 0f || data.size.z <= 0f || data.size.y <= 0f)
                    errors.Add(terrain.name + ": TerrainData dimensions are invalid.");
                if (data.terrainLayers == null || data.terrainLayers.Length == 0)
                    errors.Add(terrain.name + ": no Terrain Layers are assigned.");
                else
                {
                    int missingDiffuse = 0;
                    foreach (TerrainLayer layer in data.terrainLayers)
                        if (layer == null || layer.diffuseTexture == null) missingDiffuse++;
                    if (missingDiffuse > 0)
                        warnings.Add(terrain.name + ": " + missingDiffuse + " Terrain Layer(s) have no diffuse texture.");
                }

                TerrainCollider terrainCollider = terrain.GetComponent<TerrainCollider>();
                if (terrainCollider == null || terrainCollider.terrainData == null)
                    errors.Add(terrain.name + ": TerrainCollider or its TerrainData is missing.");
            }
        }

        GameObject[] mountainObjects = FindNamedObjects(scene, mountainNameHint);
        GameObject[] cliffObjects = FindNamedObjects(scene, cliffNameHint);
        AuditNamedGroup("Mountain", mountainObjects, requireMountainLod, false, errors, warnings);
        AuditNamedGroup("Cliff", cliffObjects, false, requireCliffCollider, errors, warnings);

        int allLods = FindComponents<LODGroup>(scene).Length;
        int allRenderers = FindComponents<Renderer>(scene).Length;
        if (allLods == 0)
            warnings.Add("No LODGroup exists in the scene. Review whether distant environment assets need LODs or billboards.");
        if (allRenderers == 0)
            errors.Add("No Renderer components were found in the scene.");

        string report = "Terrain components: " + terrains.Length +
            "\nMountain matches: " + mountainObjects.Length +
            "\nCliff matches: " + cliffObjects.Length +
            "\nLOD Groups: " + allLods +
            "\nRenderers: " + allRenderers;

        if (errors.Count == 0)
            report += "\n\nStructural checks passed. Manual visual and device review remains required.";
        else
            report += "\n\nErrors:\n- " + string.Join("\n- ", errors);
        if (warnings.Count > 0)
            report += "\n\nWarnings:\n- " + string.Join("\n- ", warnings);

        if (errors.Count == 0)
            Debug.Log("MYSTERY WORLDS terrain/mountain audit:\n" + report);
        else
            Debug.LogError("MYSTERY WORLDS terrain/mountain audit:\n" + report);

        EditorUtility.DisplayDialog("Terrain & Mountain Audit", report, "OK");
    }

    private static void AuditNamedGroup(
        string label,
        GameObject[] objects,
        bool requireLod,
        bool requireCollider,
        List<string> errors,
        List<string> warnings)
    {
        if (objects.Length == 0)
        {
            errors.Add("No scene objects matched the " + label + " name hint.");
            return;
        }

        foreach (GameObject item in objects)
        {
            Renderer[] renderers = item.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
                errors.Add(item.name + ": no Renderer found in " + label + " hierarchy.");

            if (requireLod && item.GetComponentInChildren<LODGroup>(true) == null)
                warnings.Add(item.name + ": no LODGroup found; confirm whether this asset needs LODs.");

            if (requireCollider && item.GetComponentInChildren<Collider>(true) == null)
                errors.Add(item.name + ": required " + label + " Collider is missing.");
        }
    }

    private static T[] FindComponents<T>(Scene scene) where T : Component
    {
        var results = new List<T>();
        foreach (GameObject root in scene.GetRootGameObjects())
            results.AddRange(root.GetComponentsInChildren<T>(true));
        return results.ToArray();
    }

    private static GameObject[] FindNamedObjects(Scene scene, string hint)
    {
        var results = new List<GameObject>();
        if (string.IsNullOrWhiteSpace(hint)) return results.ToArray();

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform item in root.GetComponentsInChildren<Transform>(true))
                if (item.name.IndexOf(hint, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    results.Add(item.gameObject);
        }
        return results.ToArray();
    }
}
#endif
