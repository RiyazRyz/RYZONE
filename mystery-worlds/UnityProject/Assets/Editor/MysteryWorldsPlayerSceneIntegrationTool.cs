#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Integrates an authored, animation-ready player prefab into an authored MYSTERY WORLDS scene.
/// It never creates a dummy player or placeholder mesh.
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
            "Assign the actual rigged player prefab. The preflight checks its Humanoid rig, Animator Controller, required animation parameters and visible mesh. No capsule or placeholder character is generated.",
            MessageType.Info);

        playerPrefab = (GameObject)EditorGUILayout.ObjectField(
            "Player Prefab", playerPrefab, typeof(GameObject), false);
        spawnPosition = EditorGUILayout.Vector3Field("Spawn Position (X/Z)", spawnPosition);
        playerObjectName = EditorGUILayout.TextField("Scene Object Name", playerObjectName);

        bool validPrefabAsset = playerPrefab != null && PrefabUtility.IsPartOfPrefabAsset(playerPrefab);
        bool validScene = !string.IsNullOrEmpty(SceneManager.GetActiveScene().path);
        bool preflightPassed = validPrefabAsset && ValidatePlayerPrefab(playerPrefab, false);

        using (new EditorGUI.DisabledScope(!validPrefabAsset || !validScene || !preflightPassed))
        {
            if (GUILayout.Button("Integrate Player and Camera into Open Scene"))
                Integrate();
        }

        if (!validPrefabAsset)
            EditorGUILayout.HelpBox("Choose a real prefab asset from the Project window.", MessageType.Warning);
        if (!validScene)
            EditorGUILayout.HelpBox("Save or open the authored forest scene before integration.", MessageType.Warning);
    }

    private static bool ValidatePlayerPrefab(GameObject prefab, bool showDialog)
    {
        var errors = new List<string>();
        if (prefab == null)
            errors.Add("No player prefab is assigned.");
        else
        {
            Animator animator = prefab.GetComponentInChildren<Animator>(true);
            if (animator == null)
                errors.Add("No Animator component was found on the prefab or its children.");
            else
            {
                if (animator.avatar == null || !animator.avatar.isValid || !animator.avatar.isHuman)
                    errors.Add("Animator must reference a valid Humanoid Avatar.");
                if (animator.runtimeAnimatorController == null)
                    errors.Add("Animator has no Runtime Animator Controller.");

                if (animator.runtimeAnimatorController != null)
                {
                    string[] required = { "Speed", "IsGrounded", "Jump" };
                    foreach (string parameterName in required)
                    {
                        bool found = false;
                        foreach (AnimatorControllerParameter parameter in animator.parameters)
                        {
                            if (parameter.name == parameterName)
                            {
                                found = true;
                                break;
                            }
                        }
                        if (!found)
                            errors.Add("Animator Controller is missing required parameter: " + parameterName);
                    }
                }
            }

            Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);
            bool visibleMeshFound = false;
            foreach (Renderer renderer in renderers)
            {
                if (renderer != null && renderer.enabled && renderer.GetComponent<MeshFilter>() != null &&
                    renderer.GetComponent<MeshFilter>().sharedMesh != null)
                {
                    visibleMeshFound = true;
                    break;
                }
                SkinnedMeshRenderer skinned = renderer as SkinnedMeshRenderer;
                if (skinned != null && skinned.enabled && skinned.sharedMesh != null)
                {
                    visibleMeshFound = true;
                    break;
                }
            }
            if (!visibleMeshFound)
                errors.Add("No enabled MeshRenderer with a mesh or SkinnedMeshRenderer with a mesh was found.");

            if (prefab.GetComponentInChildren<Animator>(true) == null)
                errors.Add("A Humanoid Animator is required for the current third-person controller setup.");
        }

        if (errors.Count == 0)
            return true;

        if (showDialog)
            EditorUtility.DisplayDialog("Player Prefab Preflight Failed",
                "Fix these items in the source prefab before integration:\n\n• " +
                string.Join("\n• ", errors), "OK");
        return false;
    }

    private void Integrate()
    {
        if (!ValidatePlayerPrefab(playerPrefab, true))
            return;

        Scene scene = SceneManager.GetActiveScene();
        if (scene.isDirty && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Terrain terrain = Object.FindFirstObjectByType<Terrain>();
        if (terrain == null)
        {
            EditorUtility.DisplayDialog("Terrain Required",
                "The open scene has no Terrain. Create the authored forest scene first.", "OK");
            return;
        }

        if (Object.FindFirstObjectByType<MysteryWorldsThirdPersonController>() != null ||
            GameObject.Find("MYSTERY WORLDS Gameplay Camera") != null)
        {
            if (!EditorUtility.DisplayDialog("Existing Gameplay Setup",
                "A player controller or gameplay camera already exists. Add another setup anyway?",
                "Continue", "Cancel"))
                return;
        }

        GameObject player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab, scene);
        if (player == null)
        {
            EditorUtility.DisplayDialog("Integration Failed",
                "Unity could not instantiate the assigned prefab.", "OK");
            return;
        }

        Undo.RegisterCreatedObjectUndo(player, "Integrate MYSTERY WORLDS player");
        player.name = string.IsNullOrWhiteSpace(playerObjectName)
            ? "MYSTERY WORLDS Player" : playerObjectName;

        Vector3 groundedSpawn = spawnPosition;
        groundedSpawn.y = terrain.SampleHeight(groundedSpawn) + terrain.transform.position.y + 0.08f;
        player.transform.position = groundedSpawn;

        CharacterController characterController = player.GetComponent<CharacterController>();
        if (characterController == null)
            characterController = Undo.AddComponent<CharacterController>(player);

        Animator animator = player.GetComponentInChildren<Animator>(true);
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
        SerializedObject touchSettings = new SerializedObject(touchControls);
        SerializedProperty movementProperty = touchSettings.FindProperty("movement");
        SerializedProperty cameraProperty = touchSettings.FindProperty("orbitCamera");
        if (movementProperty != null) movementProperty.objectReferenceValue = movement;
        if (cameraProperty != null) cameraProperty.objectReferenceValue = followCamera;
        touchSettings.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        EditorUtility.DisplayDialog("Player Integration Added",
            "The preflight-approved prefab, movement controller, camera and touch-control references were added to:\n" +
            scene.path +
            "\n\nUnity Play Mode and a physical-device test are still required. Review capsule dimensions, rig scale, ground contact, animation transitions and touch input before calling this playable.",
            "OK");
    }
}
#endif
