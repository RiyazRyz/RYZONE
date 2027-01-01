#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Authored forest scene builder; never generates primitive placeholder geometry.
public sealed class MysteryWorldsForestSceneAuthoringTool : EditorWindow
{
    [SerializeField] private TerrainData terrainData;
    [SerializeField] private Material skyboxMaterial;
    [SerializeField] private GameObject[] treePrefabs = new GameObject[0];
    [SerializeField] private GameObject[] rockPrefabs = new GameObject[0];
    [SerializeField] private GameObject[] landmarkPrefabs = new GameObject[0];
    [SerializeField] private int treeCount = 180;
    [SerializeField] private int rockCount = 45;
    [SerializeField] private int landmarkCount = 4;
    [SerializeField] private int randomSeed = 2401;
    [SerializeField] private float minTreeScale = 0.85f;
    [SerializeField] private float maxTreeScale = 1.15f;
    [SerializeField] private float maxPlacementSlope = 32f;
    [SerializeField] private int placementAttemptsPerObject = 40;
    [SerializeField] private string scenePath = "Assets/MysteryWorlds/Scenes/MysteryForestWorld.unity";

    [MenuItem("MYSTERY WORLDS/World Building/Forest Scene Authoring")]
    private static void Open() { GetWindow<MysteryWorldsForestSceneAuthoringTool>("Forest Authoring"); }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Authored Forest Scene", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Assign real, licensed TerrainData and authored prefabs. This tool does not create placeholder meshes, materials, or trees.", MessageType.Info);
        terrainData = (TerrainData)EditorGUILayout.ObjectField("Terrain Data", terrainData, typeof(TerrainData), false);
        skyboxMaterial = (Material)EditorGUILayout.ObjectField("Skybox Material", skyboxMaterial, typeof(Material), false);
        treePrefabs = DrawPrefabList("Tree Prefabs", treePrefabs);
        rockPrefabs = DrawPrefabList("Rock Prefabs", rockPrefabs);
        landmarkPrefabs = DrawPrefabList("Landmark Prefabs", landmarkPrefabs);
        EditorGUILayout.Space();
        treeCount = EditorGUILayout.IntSlider("Tree Count", treeCount, 0, 1200);
        rockCount = EditorGUILayout.IntSlider("Rock Count", rockCount, 0, 500);
        landmarkCount = EditorGUILayout.IntSlider("Landmark Count", landmarkCount, 0, 20);
        randomSeed = EditorGUILayout.IntField("Random Seed", randomSeed);
        minTreeScale = EditorGUILayout.Slider("Minimum Tree Scale", minTreeScale, 0.5f, 1.5f);
        maxTreeScale = EditorGUILayout.Slider("Maximum Tree Scale", maxTreeScale, minTreeScale, 2f);
        maxPlacementSlope = EditorGUILayout.Slider("Maximum Placement Slope", maxPlacementSlope, 0f, 60f);
        placementAttemptsPerObject = EditorGUILayout.IntSlider("Placement Attempts / Object", placementAttemptsPerObject, 5, 120);
        scenePath = EditorGUILayout.TextField("Scene Save Path", scenePath);
        EditorGUILayout.Space();
        using (new EditorGUI.DisabledScope(!CanBuild()))
        {
            if (GUILayout.Button("Validate Assigned Assets")) ValidateAssets(true);
            if (GUILayout.Button("Create Forest Scene")) BuildScene();
        }
        if (!CanBuild()) EditorGUILayout.HelpBox("Assign TerrainData, valid prefabs for requested categories, and a safe .unity path inside Assets/.", MessageType.Warning);
    }

    private static GameObject[] DrawPrefabList(string label, GameObject[] current)
    {
        int size = Mathf.Max(0, EditorGUILayout.IntField(label + " Size", current == null ? 0 : current.Length));
        var result = new GameObject[size];
        for (int i = 0; i < size; i++)
        {
            GameObject existing = current != null && i < current.Length ? current[i] : null;
            result[i] = (GameObject)EditorGUILayout.ObjectField(label + " " + (i + 1), existing, typeof(GameObject), false);
        }
        return result;
    }

    private bool CanBuild()
    {
        return terrainData != null &&
               (treeCount == 0 || HasPrefab(treePrefabs)) &&
               (rockCount == 0 || HasPrefab(rockPrefabs)) &&
               (landmarkCount == 0 || HasPrefab(landmarkPrefabs)) &&
               IsSafeSceneAssetPath(scenePath);
    }

    // Reject traversal, rooted paths, non-scene extensions, and paths outside this Unity project.
    private static bool IsSafeSceneAssetPath(string candidate)
    {
        if (string.IsNullOrWhiteSpace(candidate)) return false;
        string normalized = candidate.Replace('\\', '/');
        if (!normalized.StartsWith("Assets/", System.StringComparison.Ordinal) ||
            !normalized.EndsWith(".unity", System.StringComparison.OrdinalIgnoreCase)) return false;
        string[] segments = normalized.Split('/');
        foreach (string segment in segments)
            if (string.IsNullOrWhiteSpace(segment) || segment == "." || segment == "..") return false;
        if (normalized.IndexOfAny(System.IO.Path.GetInvalidPathChars()) >= 0) return false;
        try
        {
            string projectRoot = System.IO.Directory.GetParent(Application.dataPath).FullName;
            string fullPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(projectRoot, normalized));
            string assetsRoot = System.IO.Path.GetFullPath(Application.dataPath);
            string prefix = assetsRoot.TrimEnd(System.IO.Path.DirectorySeparatorChar, System.IO.Path.AltDirectorySeparatorChar)
                + System.IO.Path.DirectorySeparatorChar;
            return fullPath.StartsWith(prefix, System.StringComparison.OrdinalIgnoreCase);
        }
        catch (System.Exception) { return false; }
    }

    private static bool HasPrefab(GameObject[] prefabs)
    {
        if (prefabs == null) return false;
        foreach (GameObject prefab in prefabs)
            if (prefab != null && PrefabUtility.IsPartOfPrefabAsset(prefab)) return true;
        return false;
    }

    private bool ValidateAssets(bool showDialog)
    {
        var errors = new List<string>();
        var warnings = new List<string>();
        if (terrainData == null) errors.Add("TerrainData is not assigned.");
        else if (terrainData.size.x <= 0f || terrainData.size.z <= 0f || terrainData.size.y < 0f)
            errors.Add("TerrainData dimensions are invalid.");
        ValidatePrefabList("Tree", treePrefabs, treeCount, errors, warnings, true);
        ValidatePrefabList("Rock", rockPrefabs, rockCount, errors, warnings, false);
        ValidatePrefabList("Landmark", landmarkPrefabs, landmarkCount, errors, warnings, false);
        if (!IsSafeSceneAssetPath(scenePath)) errors.Add("Scene path must be a valid .unity path strictly inside Assets/; traversal and rooted paths are not allowed.");
        if (minTreeScale <= 0f || maxTreeScale < minTreeScale) errors.Add("Tree scale range is invalid.");
        if (maxPlacementSlope < 0f || maxPlacementSlope > 60f) errors.Add("Maximum placement slope must be between 0 and 60 degrees.");
        if (placementAttemptsPerObject < 5 || placementAttemptsPerObject > 120) errors.Add("Placement attempts must be between 5 and 120.");
        if (errors.Count == 0)
            Debug.Log("MYSTERY WORLDS forest asset validation passed. This validates references only, not visual quality.\n" +
                (warnings.Count == 0 ? "No structural warnings." : "Warnings:\n- " + string.Join("\n- ", warnings)));
        else Debug.LogError("MYSTERY WORLDS forest asset validation failed:\n- " + string.Join("\n- ", errors));
        if (showDialog)
        {
            string message = errors.Count == 0 ? "Assigned assets passed structural validation." : string.Join("\n", errors);
            if (warnings.Count > 0) message += "\n\nWarnings:\n- " + string.Join("\n- ", warnings);
            message += "\n\nThis does not certify visual quality, licences, or Android performance.";
            EditorUtility.DisplayDialog("Forest Asset Validation", message, "OK");
        }
        return errors.Count == 0;
    }

    private static void ValidatePrefabList(string label, GameObject[] prefabs, int count, List<string> errors, List<string> warnings, bool requireLodReview)
    {
        if (count == 0) return;
        if (!HasPrefab(prefabs)) { errors.Add(label + " count is above zero but no prefab asset is assigned."); return; }
        foreach (GameObject prefab in prefabs)
        {
            if (prefab == null) continue;
            if (!PrefabUtility.IsPartOfPrefabAsset(prefab)) { errors.Add(label + " reference '" + prefab.name + "' is not a prefab asset."); continue; }
            if (prefab.GetComponentsInChildren<Renderer>(true).Length == 0)
                errors.Add(label + " prefab '" + prefab.name + "' has no Renderer and will not be visible.");
            if (requireLodReview && prefab.GetComponentsInChildren<LODGroup>(true).Length == 0)
                warnings.Add("Tree prefab '" + prefab.name + "' has no LOD Group; inspect its mobile cost and add LODs where appropriate.");
            if (prefab.GetComponentsInChildren<Collider>(true).Length == 0)
                warnings.Add(label + " prefab '" + prefab.name + "' has no Collider; confirm whether gameplay collision is required.");
        }
    }

    private void BuildScene()
    {
        if (!ValidateAssets(true) || !IsSafeSceneAssetPath(scenePath)) return;
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null &&
            !EditorUtility.DisplayDialog("Replace scene?", "A scene already exists at this path. Replace it?", "Replace", "Cancel")) return;
        string folder = System.IO.Path.GetDirectoryName(scenePath).Replace("\\", "/");
        EnsureFolder(folder);
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var terrainObject = Terrain.CreateTerrainGameObject(terrainData);
        terrainObject.name = "Authored Forest Terrain";
        terrainObject.transform.position = Vector3.zero;
        Undo.RegisterCreatedObjectUndo(terrainObject, "Create forest terrain");
        var root = new GameObject("Authored Forest Dressing");
        Undo.RegisterCreatedObjectUndo(root, "Create forest dressing root");
        var random = new System.Random(randomSeed);
        int placedTrees = Scatter(treePrefabs, treeCount, terrainObject.GetComponent<Terrain>(), root.transform, random, true, minTreeScale, maxTreeScale, maxPlacementSlope, placementAttemptsPerObject);
        int placedRocks = Scatter(rockPrefabs, rockCount, terrainObject.GetComponent<Terrain>(), root.transform, random, false, 1f, 1f, Mathf.Min(50f, maxPlacementSlope + 10f), placementAttemptsPerObject);
        int placedLandmarks = Scatter(landmarkPrefabs, landmarkCount, terrainObject.GetComponent<Terrain>(), root.transform, random, false, 1f, 1f, Mathf.Min(45f, maxPlacementSlope), placementAttemptsPerObject);
        Debug.Log("MYSTERY WORLDS forest placement: trees " + placedTrees + "/" + treeCount + ", rocks " + placedRocks + "/" + rockCount + ", landmarks " + placedLandmarks + "/" + landmarkCount + ". Review all placements manually.");
        var sunObject = new GameObject("Forest Sun");
        var sun = sunObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.15f;
        sun.shadows = LightShadows.Soft;
        sunObject.transform.rotation = Quaternion.Euler(42f, -28f, 0f);
        RenderSettings.sun = sun;
        if (skyboxMaterial != null) RenderSettings.skybox = skyboxMaterial;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
        RenderSettings.ambientIntensity = 1f;
        EditorSceneManager.SaveScene(scene, scenePath);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Forest Scene Created",
            "Created " + scenePath + "\nOnly assigned prefabs were used. Review placements, lighting, collisions, LODs, and mobile performance in Unity.", "OK");
    }

    private static int Scatter(GameObject[] prefabs, int count, Terrain terrain, Transform parent, System.Random random,
        bool randomizeScale, float scaleMin, float scaleMax, float maxSlopeAngle, int attemptsPerObject)
    {
        if (count <= 0 || prefabs == null || terrain == null) return 0;
        var validPrefabs = new List<GameObject>();
        foreach (GameObject candidate in prefabs)
            if (candidate != null && PrefabUtility.IsPartOfPrefabAsset(candidate)) validPrefabs.Add(candidate);
        if (validPrefabs.Count == 0) throw new System.InvalidOperationException("No valid prefab assets were available for a requested scatter category.");
        TerrainData data = terrain.terrainData;
        Vector3 origin = terrain.transform.position;
        int placed = 0, rejected = 0;
        for (int i = 0; i < count; i++)
        {
            bool foundPosition = false;
            Vector3 position = Vector3.zero;
            for (int attempt = 0; attempt < attemptsPerObject; attempt++)
            {
                float x = (float)random.NextDouble() * data.size.x;
                float z = (float)random.NextDouble() * data.size.z;
                float nx = x / data.size.x, nz = z / data.size.z;
                Vector3 normal = data.GetInterpolatedNormal(nx, nz);
                if (Vector3.Angle(normal, Vector3.up) > maxSlopeAngle) continue;
                position = origin + new Vector3(x, data.GetInterpolatedHeight(nx, nz), z);
                foundPosition = true;
                break;
            }
            if (!foundPosition) { rejected++; continue; }
            GameObject prefab = validPrefabs[random.Next(validPrefabs.Count)];
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            instance.transform.position = position;
            instance.transform.rotation = Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f);
            if (randomizeScale) instance.transform.localScale *= Mathf.Lerp(scaleMin, scaleMax, (float)random.NextDouble());
            placed++;
        }
        if (rejected > 0)
            Debug.LogWarning("MYSTERY WORLDS: " + rejected + " placements skipped because terrain slope exceeded the placement limit. Review terrain or increase attempts.");
        return placed;
    }

    private static void EnsureFolder(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = current + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(current, parts[i]);
            current = next;
        }
    }
}
#endif
