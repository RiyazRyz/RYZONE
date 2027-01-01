#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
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
    [SerializeField, Min(0.1f)] private float capsuleHeight = 1.8f;
    [SerializeField, Min(0.05f)] private float capsuleRadius = 0.32f;
    [SerializeField] private Vector3 capsuleCenter = new Vector3(0f, 0.9f, 0f);
    [SerializeField, Min(0f)] private float capsuleStepOffset = 0.3f;
    [SerializeField, Range(0f, 89f)] private float capsuleSlopeLimit = 45f;
    [SerializeField, Min(0f)] private float capsuleSkinWidth = 0.03f;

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

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Character Controller Capsule", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "The mesh-bounds button gives an approximate starting capsule, not a finished fit. Check the feet, head, arms, root scale and gameplay stance manually; mesh bounds may include clothing or accessories.",
            MessageType.Warning);
        capsuleHeight = EditorGUILayout.FloatField("Height (m)", capsuleHeight);
        capsuleRadius = EditorGUILayout.FloatField("Radius (m)", capsuleRadius);
        capsuleCenter = EditorGUILayout.Vector3Field("Center (m)", capsuleCenter);
        capsuleStepOffset = EditorGUILayout.FloatField("Step Offset (m)", capsuleStepOffset);
        capsuleSlopeLimit = EditorGUILayout.Slider("Slope Limit", capsuleSlopeLimit, 0f, 89f);
        capsuleSkinWidth = EditorGUILayout.FloatField("Skin Width (m)", capsuleSkinWidth);

        if (playerPrefab != null)
        {
            Vector3 rootScale = playerPrefab.transform.localScale;
            EditorGUILayout.HelpBox(
                "Prefab root scale: " + rootScale.ToString("F3") +
                ". The suggested capsule is measured in prefab-root local units; non-uniform root scale can distort the capsule in world space.",
                Mathf.Abs(rootScale.x - rootScale.y) > 0.001f ||
                Mathf.Abs(rootScale.y - rootScale.z) > 0.001f
                    ? MessageType.Warning : MessageType.Info);

            if (GUILayout.Button("Suggest Capsule from Rendered Mesh Bounds"))
            {
                if (TryGetPrefabLocalRenderBounds(playerPrefab, out Bounds meshBounds))
                {
                    capsuleHeight = Mathf.Max(0.2f, meshBounds.size.y);
                    capsuleRadius = Mathf.Max(0.05f,
                        Mathf.Min(Mathf.Max(meshBounds.extents.x, meshBounds.extents.z),
                            capsuleHeight * 0.5f));
                    capsuleCenter = meshBounds.center;
                    capsuleStepOffset = Mathf.Clamp(capsuleHeight * 0.18f, 0.05f, 0.4f);
                    capsuleSkinWidth = Mathf.Clamp(capsuleRadius * 0.08f, 0.01f, 0.06f);
                }
                else
                {
                    EditorUtility.DisplayDialog("Mesh Bounds Unavailable",
                        "No enabled mesh renderer with valid mesh bounds was found.", "OK");
                }
            }
        }

        bool validPrefabAsset = playerPrefab != null && PrefabUtility.IsPartOfPrefabAsset(playerPrefab);
        bool validScene = !string.IsNullOrEmpty(SceneManager.GetActiveScene().path);
        bool capsuleSettingsValid = capsuleHeight > 0f && capsuleRadius > 0f &&
            capsuleRadius * 2f <= capsuleHeight && capsuleStepOffset >= 0f &&
            capsuleStepOffset <= capsuleHeight && capsuleSkinWidth >= 0f &&
            capsuleSkinWidth <= capsuleRadius && capsuleCenter.y >= 0f &&
            capsuleCenter.y <= capsuleHeight;
        bool preflightPassed = validPrefabAsset && capsuleSettingsValid &&
            ValidatePlayerPrefab(playerPrefab, false);

        using (new EditorGUI.DisabledScope(!validPrefabAsset || !validScene || !preflightPassed))
        {
            if (GUILayout.Button("Integrate Player and Camera into Open Scene"))
                Integrate();
        }

        if (!validPrefabAsset)
            EditorGUILayout.HelpBox("Choose a real prefab asset from the Project window.", MessageType.Warning);
        if (!validScene)
            EditorGUILayout.HelpBox("Save or open the authored forest scene before integration.", MessageType.Warning);
        if (!capsuleSettingsValid)
            EditorGUILayout.HelpBox("Capsule settings are invalid. Ensure height is at least twice the radius, values are non-negative, and the center Y is within the capsule height.", MessageType.Error);
    }

    private static bool TryGetPrefabLocalRenderBounds(GameObject prefab, out Bounds result)
    {
        result = new Bounds();
        if (prefab == null) return false;

        bool found = false;
        Matrix4x4 rootWorldToLocal = prefab.transform.worldToLocalMatrix;
        Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);

        foreach (Renderer renderer in renderers)
        {
            if (renderer == null || !renderer.enabled) continue;

            Bounds localBounds;
            if (renderer is SkinnedMeshRenderer skinned)
            {
                if (skinned.sharedMesh == null) continue;
                localBounds = skinned.localBounds;
            }
            else
            {
                MeshFilter meshFilter = renderer.GetComponent<MeshFilter>();
                if (meshFilter == null || meshFilter.sharedMesh == null) continue;
                localBounds = meshFilter.sharedMesh.bounds;
            }

            Matrix4x4 toRoot = rootWorldToLocal * renderer.transform.localToWorldMatrix;
            Vector3 min = localBounds.min;
            Vector3 max = localBounds.max;

            for (int x = 0; x < 2; x++)
            for (int y = 0; y < 2; y++)
            for (int z = 0; z < 2; z++)
            {
                Vector3 corner = new Vector3(
                    x == 0 ? min.x : max.x,
                    y == 0 ? min.y : max.y,
                    z == 0 ? min.z : max.z);
                Vector3 rootPoint = toRoot.MultiplyPoint3x4(corner);
                if (!found)
                {
                    result = new Bounds(rootPoint, Vector3.zero);
                    found = true;
                }
                else
                {
                    result.Encapsulate(rootPoint);
                }
            }
        }

        return found && result.size.y > 0.01f;
    }

    private static void ValidateAnimatorParameter(Animator animator, string parameterName,
        AnimatorControllerParameterType expectedType, List<string> errors)
    {
        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.name != parameterName) continue;
            if (parameter.type != expectedType)
                errors.Add("Animator parameter '" + parameterName + "' must be " +
                    expectedType + " but is " + parameter.type + ".");
            return;
        }

        errors.Add("Animator Controller is missing required parameter: " + parameterName +
            " (" + expectedType + ").");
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
                    ValidateAnimatorParameter(animator, "Speed",
                        AnimatorControllerParameterType.Float, errors);
                    ValidateAnimatorParameter(animator, "IsGrounded",
                        AnimatorControllerParameterType.Bool, errors);
                    ValidateAnimatorParameter(animator, "Jump",
                        AnimatorControllerParameterType.Trigger, errors);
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


    private static void EnsurePersistentListener(Object eventOwner, UnityEvent unityEvent,
        UnityAction action, string methodName)
    {
        if (eventOwner == null || unityEvent == null || action == null) return;

        for (int i = 0; i < unityEvent.GetPersistentEventCount(); i++)
        {
            if (unityEvent.GetPersistentTarget(i) == action.Target &&
                unityEvent.GetPersistentMethodName(i) == methodName)
                return;
        }

        Undo.RecordObject(eventOwner, "Wire MYSTERY WORLDS gameplay event");
        UnityEventTools.AddPersistentListener(unityEvent, action);
        EditorUtility.SetDirty(eventOwner);
    }

    private static string ValidateSpawnTerrain(Terrain terrain, Vector3 worldSpawnPosition)
    {
        if (terrain == null)
            return "The open scene has no Terrain. Create the authored forest scene first.";
        if (!terrain.gameObject.activeInHierarchy || !terrain.enabled)
            return "The Terrain component or its GameObject is inactive.";
        if (terrain.terrainData == null)
            return "The Terrain has no TerrainData asset assigned.";
        TerrainCollider terrainCollider = terrain.GetComponent<TerrainCollider>();
        if (terrainCollider == null || !terrainCollider.enabled ||
            terrainCollider.terrainData == null)
            return "An enabled TerrainCollider with assigned TerrainData is required for safe player spawning.";
        if (terrainCollider.terrainData != terrain.terrainData)
            return "Terrain and TerrainCollider reference different TerrainData assets.";

        Vector3 localSpawn = terrain.transform.InverseTransformPoint(worldSpawnPosition);
        Vector3 size = terrain.terrainData.size;
        const float edgeMargin = 0.25f;
        if (localSpawn.x < edgeMargin || localSpawn.z < edgeMargin ||
            localSpawn.x > size.x - edgeMargin || localSpawn.z > size.z - edgeMargin)
            return "The configured player spawn X/Z position is outside the Terrain or too close to its edge. Move the spawn point inside the authored Terrain.";

        return null;
    }

    private void Integrate()
    {
        if (!ValidatePlayerPrefab(playerPrefab, true))
            return;

        Scene scene = SceneManager.GetActiveScene();
        if (scene.isDirty && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        Terrain terrain = Object.FindFirstObjectByType<Terrain>();
        string terrainError = ValidateSpawnTerrain(terrain, spawnPosition);
        if (!string.IsNullOrEmpty(terrainError))
        {
            EditorUtility.DisplayDialog("Terrain Spawn Preflight Failed",
                terrainError, "OK");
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
        characterController.height = capsuleHeight;
        characterController.radius = capsuleRadius;
        characterController.center = capsuleCenter;
        characterController.stepOffset = capsuleStepOffset;
        characterController.slopeLimit = capsuleSlopeLimit;
        characterController.skinWidth = capsuleSkinWidth;

        Animator animator = player.GetComponentInChildren<Animator>(true);
        MysteryWorldsThirdPersonController movement =
            player.GetComponent<MysteryWorldsThirdPersonController>();
        if (movement == null)
            movement = Undo.AddComponent<MysteryWorldsThirdPersonController>(player);

        // Add the three-life and dodge runtime components without replacing authored ones.
        MysteryWorldsPlayerLives playerLives = player.GetComponent<MysteryWorldsPlayerLives>();
        if (playerLives == null)
            playerLives = Undo.AddComponent<MysteryWorldsPlayerLives>(player);

        MysteryWorldsPlayerDodgeAction dodgeAction = player.GetComponent<MysteryWorldsPlayerDodgeAction>();
        if (dodgeAction == null)
            dodgeAction = Undo.AddComponent<MysteryWorldsPlayerDodgeAction>(player);

        MysteryWorldsDirectHitRespawnController respawnBridge =
            player.GetComponent<MysteryWorldsDirectHitRespawnController>();
        if (respawnBridge == null)
            respawnBridge = Undo.AddComponent<MysteryWorldsDirectHitRespawnController>(player);

        EnsurePersistentListener(playerLives, playerLives.OnPlayerNeedsRecovery,
            respawnBridge.HandleRecoveryRequested, nameof(MysteryWorldsDirectHitRespawnController.HandleRecoveryRequested));
        EnsurePersistentListener(playerLives, playerLives.OnPlayerAllLivesUsed,
            respawnBridge.HandleAllLivesUsed, nameof(MysteryWorldsDirectHitRespawnController.HandleAllLivesUsed));
        EnsurePersistentListener(dodgeAction, dodgeAction.OnDodgeAccepted,
            movement.RequestDodge, nameof(MysteryWorldsThirdPersonController.RequestDodge));

        GameObject cameraObject = new GameObject("MYSTERY WORLDS Gameplay Camera");
        Undo.RegisterCreatedObjectUndo(cameraObject, "Create MYSTERY WORLDS gameplay camera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = player.transform.position + new Vector3(0f, 2.5f, -4.8f);
        cameraObject.transform.rotation = Quaternion.Euler(18f, 0f, 0f);
        Camera camera = Undo.AddComponent<Camera>(cameraObject);
        camera.fieldOfView = 60f;
        camera.nearClipPlane = 0.08f;

        // Unity should have only one active AudioListener. Reuse an existing
        // scene listener rather than silently introducing an audio warning.
        AudioListener[] existingListeners = Object.FindObjectsByType<AudioListener>(
            FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        bool hasActiveListener = false;
        foreach (AudioListener listener in existingListeners)
        {
            if (listener != null && listener.enabled && listener.gameObject.activeInHierarchy)
            {
                hasActiveListener = true;
                break;
            }
        }
        if (!hasActiveListener)
            Undo.AddComponent<AudioListener>(cameraObject);
        else
            Debug.LogWarning("MYSTERY WORLDS: an active AudioListener already exists; the new gameplay camera was created without a second listener.");

        MysteryWorldsThirdPersonCamera followCamera =
            Undo.AddComponent<MysteryWorldsThirdPersonCamera>(cameraObject);
        SerializedObject cameraSettings = new SerializedObject(followCamera);
        cameraSettings.FindProperty("target").objectReferenceValue = player.transform;
        cameraSettings.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject movementSettings = new SerializedObject(movement);
        movementSettings.FindProperty("cameraTransform").objectReferenceValue = cameraObject.transform;
        SerializedProperty livesProperty = movementSettings.FindProperty("playerLives");
        if (livesProperty != null) livesProperty.objectReferenceValue = playerLives;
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
            "The preflight-approved prefab, movement controller, three-life system, dodge action, recovery bridge, camera and touch-control references were added to:\n" +
            scene.path +
            "\n\nThe CharacterController capsule uses the dimensions entered in the integration window. Confirm these match the model's scale and feet position. Unity Play Mode and a physical-device test are still required before calling this playable.",
            "OK");
    }
}
#endif
