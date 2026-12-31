#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Integrates an authored player prefab and the existing third-person camera
/// into an already-authored MYSTERY WORLDS scene. It never creates a dummy player.
/// </summary>
public sealed class MysteryWorldsPlayerSceneIntegrationTool : EditorWindow
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Vector3 spawnPosition = new Vector3(0f, 0.5f, 0f);
    [SerializeField] private string playerObjectName = "MYSTERY WORLDS Player";

    [MenuItem("MYSTERY WORLDS/World Building/Player + Camera Integration")]
    private static void Open()
    {
        GetWindow<MysteryWorldsPlayerSceneIntegrationTool>("Player Integration");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Real Player Prefab Integration", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Assign the actual rigged player prefab. This tool will not create a capsule, primitive, or placeholder character.",
            MessageType.Info);

        playerPrefab = (GameObject)EditorGUILayout.ObjectField(
            "Player Prefab", playerPrefab, typeof(GameObject), false);
        spawnPosition = EditorGUILayout.Vector3Field("Spawn Position", spawnPosition);
        playerObjectName = EditorGUILayout.TextField("Scene Object Name", playerObjectName);

        bool validPrefab = playerPrefab != null && PrefabUtility.IsPartOfPrefabAsset(playerPrefab);
        bool validScene = !string.IsNullOrEmpty(SceneManager.GetActiveScene().path);
        using (new EditorGUI.DisabledScope(!validPrefab || !validScene))
        {
            if (GUILayout.Button("Integrate Player and Camera into Open Scene"))
                Integrate();
        }

        if (!validPrefab)
            EditorGUILayout.HelpBox("Choose a real prefab asset from the Project window.", MessageType.Warning);
        if (!validScene)
            EditorGUILayout.HelpBox("Save or open the authored forest scene before integration.", MessageType.Warning);
    }

    private void Integrate()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.isDirty && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Terrain terrain = Object.FindFirstObjectByType<Terrain>();
        if (terrain == null)
        {
            EditorUtility.DisplayDialog(
                "Terrain Required",
                "The open scene has no Terrain. Create the authored forest scene first.",
                "OK");
            return;
        }

        if (Object.FindFirstObjectByType<MysteryWorldsThirdPersonController>() != null ||
            GameObject.Find("MYSTERY WORLDS Gameplay Camera") != null)
        {
            if (!EditorUtility.DisplayDialog(
                "Existing Gameplay Setup",
                "A player controller or gameplay camera already exists. Add another setup anyway?",
                "Continue",
                "Cancel"))
                return;
        }

        GameObject player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab, scene);
        if (player == null)
        {
            EditorUtility.DisplayDialog("Integration Failed", "Unity could not instantiate the assigned prefab.", "OK");
            return;
        }

        Undo.RegisterCreatedObjectUndo(player, "Integrate MYSTERY WORLDS player");
        player.name = string.IsNullOrWhiteSpace(playerObjectName) ? "MYSTERY WORLDS Player" : playerObjectName;
        player.transform.position = spawnPosition;

        CharacterController characterController = player.GetComponent<CharacterController>();
        if (characterController == null)
            characterController = Undo.AddComponent<CharacterController>(player);

        Animator animator = player.GetComponentInChildren<Animator>();
        MysteryWorldsThirdPersonController movement =
            player.GetComponent<MysteryWorldsThirdPersonController>();
        if (movement == null)
            movement = Undo.AddComponent<MysteryWorldsThirdPersonController>(player);

        GameObject cameraObject = new GameObject("MYSTERY WORLDS Gameplay Camera");
        Undo.RegisterCreatedObjectUndo(cameraObject, "Create MYSTERY WORLDS gameplay camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = player.transform.position + new Vector3(0f, 2.5f, -4.8f);
        cameraObject.transform.rotation = Quaternion.Euler(18f, 0f, 0f);
        Camera camera = Undo.AddComponent<Camera>(cameraObject);
        camera.fieldOfView = 60f;
        camera.nearClipPlane = 0.08f;
        Undo.AddComponent<AudioListener>(cameraObject);

        MysteryWorldsThirdPersonCamera followCamera =
            Undo.AddComponent<MysteryWorldsThirdPersonCamera>(cameraObject);
        SerializedObject cameraSettings = new SerializedObject(followCamera);
        cameraSettings.FindProperty("target").objectReferenceValue = player.transform;
        cameraSettings.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject movementSettings = new SerializedObject(movement);
        movementSettings.FindProperty("cameraTransform").objectReferenceValue = cameraObject.transform;
        SerializedProperty animatorProperty = movementSettings.FindProperty("animator");
        if (animatorProperty != null)
            animatorProperty.objectReferenceValue = animator;
        movementSettings.ApplyModifiedPropertiesWithoutUndo();

        MysteryWorldsMobileTouchControls touchControls =
            player.GetComponent<MysteryWorldsMobileTouchControls>();
        if (touchControls == null)
            touchControls = Undo.AddComponent<MysteryWorldsMobileTouchControls>(player);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog(
            "Player Integration Added",
            "The assigned prefab, CharacterController, movement script, and follow camera were added to:\n" +
            scene.path +
            "\n\nCheck the prefab's rig, scale, capsule dimensions, ground contact, animation parameters, and touch controls in Unity Play Mode.",
            "OK");
    }
}
#endif
