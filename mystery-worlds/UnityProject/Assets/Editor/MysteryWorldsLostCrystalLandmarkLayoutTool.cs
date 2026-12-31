#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Places authored Lost Crystal landmark prefabs at explicit scene anchors.
/// It never creates placeholder geometry or overwrites an existing landmark root.
/// </summary>
public sealed class MysteryWorldsLostCrystalLandmarkLayoutTool : EditorWindow
{
    [System.Serializable]
    private sealed class LandmarkPlacement
    {
        public string label = "Landmark";
        public GameObject prefab;
        public Transform anchor;
        public Vector3 localPosition;
        public Vector3 localRotation;
        public Vector3 localScale = Vector3.one;
    }

    [SerializeField] private LandmarkPlacement[] placements = new LandmarkPlacement[0];
    [SerializeField] private string rootName = "Lost Crystal Authored Landmarks";

    [MenuItem("MYSTERY WORLDS/World Building/Lost Crystal Landmark Layout")]
    private static void Open()
    {
        GetWindow<MysteryWorldsLostCrystalLandmarkLayoutTool>("Landmark Layout");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Lost Crystal Landmark Layout", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Assign licensed prefab assets and Transform anchors in an authored scene. This tool places only the supplied assets; it does not invent bridges, water, buildings, secular research outposts, or boss models.",
            MessageType.Info);

        rootName = EditorGUILayout.TextField("Hierarchy Root", rootName);
        int count = Mathf.Max(0, EditorGUILayout.IntField("Placement Count", placements == null ? 0 : placements.Length));
        if (placements == null || placements.Length != count)
        {
            var resized = new LandmarkPlacement[count];
            for (int i = 0; i < count; i++)
                resized[i] = placements != null && i < placements.Length && placements[i] != null
                    ? placements[i] : new LandmarkPlacement();
            placements = resized;
        }

        for (int i = 0; i < placements.Length; i++)
        {
            if (placements[i] == null) placements[i] = new LandmarkPlacement();
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Placement " + (i + 1), EditorStyles.boldLabel);
            placements[i].label = EditorGUILayout.TextField("Label", placements[i].label);
            placements[i].prefab = (GameObject)EditorGUILayout.ObjectField("Prefab Asset", placements[i].prefab, typeof(GameObject), false);
            placements[i].anchor = (Transform)EditorGUILayout.ObjectField("Scene Anchor", placements[i].anchor, typeof(Transform), true);
            placements[i].localPosition = EditorGUILayout.Vector3Field("Local Position Offset", placements[i].localPosition);
            placements[i].localRotation = EditorGUILayout.Vector3Field("Local Rotation Offset", placements[i].localRotation);
            placements[i].localScale = EditorGUILayout.Vector3Field("Local Scale", placements[i].localScale);
            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.Space();
        if (GUILayout.Button("Validate Landmark Assignments"))
            ValidateAssignments(true);

        using (new EditorGUI.DisabledScope(!CanBuild()))
        {
            if (GUILayout.Button("Place Authored Landmarks"))
                PlaceLandmarks();
        }

        EditorGUILayout.HelpBox(
            "Suggested anchors: Bridge, River/Waterfall, Village, Research Outpost, Rock Titan. Use separate anchors for separate authored prefab parts. Existing root objects are never replaced.",
            MessageType.None);
    }

    private bool CanBuild()
    {
        if (placements == null || placements.Length == 0 || string.IsNullOrWhiteSpace(rootName))
            return false;
        foreach (LandmarkPlacement item in placements)
            if (item == null || item.prefab == null || item.anchor == null)
                return false;
        return true;
    }

    private bool ValidateAssignments(bool showDialog)
    {
        var errors = new List<string>();
        var usedAnchors = new HashSet<Transform>();
        if (placements == null || placements.Length == 0)
            errors.Add("Add at least one landmark placement.");
        if (string.IsNullOrWhiteSpace(rootName))
            errors.Add("Hierarchy root name is empty.");

        if (placements != null)
        {
            for (int i = 0; i < placements.Length; i++)
            {
                LandmarkPlacement item = placements[i];
                string label = item == null || string.IsNullOrWhiteSpace(item.label) ? "Placement " + (i + 1) : item.label;
                if (item == null)
                {
                    errors.Add(label + ": placement data is missing.");
                    continue;
                }
                if (item.prefab == null || !PrefabUtility.IsPartOfPrefabAsset(item.prefab))
                    errors.Add(label + ": assign a real prefab asset from the Project window.");
                else if (item.prefab.GetComponentInChildren<Renderer>(true) == null)
                    errors.Add(label + ": prefab has no Renderer; review the source asset.");
                if (item.anchor == null)
                    errors.Add(label + ": assign a Transform anchor in the open scene.");
                else if (EditorUtility.IsPersistent(item.anchor))
                    errors.Add(label + ": anchor must be a scene object, not an asset.");
                else if (!usedAnchors.Add(item.anchor))
                    errors.Add(label + ": anchor is already used; create a distinct anchor if intended.");
                if (item.localScale.x <= 0f || item.localScale.y <= 0f || item.localScale.z <= 0f)
                    errors.Add(label + ": scale values must all be greater than zero.");
            }
        }

        if (errors.Count == 0)
            Debug.Log("MYSTERY WORLDS landmark assignments passed structural checks. Visual quality, licensing, collisions, and Android performance still require manual review.");
        else
            Debug.LogError("MYSTERY WORLDS landmark validation failed:\n- " + string.Join("\n- ", errors));

        if (showDialog)
            EditorUtility.DisplayDialog("Lost Crystal Landmark Validation",
                errors.Count == 0 ? "Assignments passed structural checks. This is not a visual-quality or licence certification." : string.Join("\n", errors),
                "OK");
        return errors.Count == 0;
    }

    private void PlaceLandmarks()
    {
        if (!ValidateAssignments(true))
            return;

        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
        {
            EditorUtility.DisplayDialog("Landmark Layout", "Open a valid scene before placing landmarks.", "OK");
            return;
        }

        if (GameObject.Find(rootName) != null)
        {
            EditorUtility.DisplayDialog("Landmark Layout",
                "An object named '" + rootName + "' already exists. Nothing was changed. Rename or review it manually before retrying.",
                "OK");
            return;
        }

        if (!EditorUtility.DisplayDialog("Confirm Landmark Placement",
            "Place " + placements.Length + " supplied prefab(s) into the current scene? Existing scene content will be preserved.",
            "Place", "Cancel"))
            return;

        var root = new GameObject(rootName);
        Undo.RegisterCreatedObjectUndo(root, "Create Lost Crystal Landmark Root");

        foreach (LandmarkPlacement item in placements)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(item.prefab, scene);
            if (instance == null)
            {
                Undo.DestroyObjectImmediate(root);
                EditorUtility.DisplayDialog("Landmark Layout", "Prefab instantiation failed. The newly created root was removed; inspect the Console.", "OK");
                return;
            }

            Undo.RegisterCreatedObjectUndo(instance, "Place Lost Crystal Landmark");
            instance.name = string.IsNullOrWhiteSpace(item.label) ? item.prefab.name : item.label;
            instance.transform.SetParent(root.transform, true);
            instance.transform.position = item.anchor.TransformPoint(item.localPosition);
            instance.transform.rotation = item.anchor.rotation * Quaternion.Euler(item.localRotation);
            instance.transform.localScale = item.localScale;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        Selection.activeGameObject = root;
        Debug.Log("MYSTERY WORLDS placed " + placements.Length + " authored landmark prefab(s) at assigned anchors. Review composition, collisions, materials, lighting, and performance in Unity.");
        EditorUtility.DisplayDialog("Landmark Layout", "Assigned prefabs were placed. Save the scene after reviewing the result.", "OK");
    }
}
#endif
