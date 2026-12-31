#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Validates the authored MYSTERY WORLDS scene before Play Mode or an Android build.
/// Reports missing setup; it does not create or repair assets automatically.
/// </summary>
public static class MysteryWorldsSceneReadinessValidator
{
    [MenuItem("MYSTERY WORLDS/Validation/Validate Active Gameplay Scene")]
    public static void ValidateActiveScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        var errors = new List<string>();
        var warnings = new List<string>();

        if (string.IsNullOrEmpty(scene.path))
            errors.Add("Active scene is not saved as an asset.");

        Terrain terrain = Object.FindFirstObjectByType<Terrain>();
        if (terrain == null)
            errors.Add("No Terrain component found.");
        else if (terrain.terrainData == null)
            errors.Add("Terrain has no TerrainData assigned.");

        Light sun = RenderSettings.sun;
        if (sun == null || sun.type != LightType.Directional)
            errors.Add("RenderSettings.sun must reference a Directional Light.");

        Camera[] cameras = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
        Camera gameplayCamera = null;
        foreach (Camera camera in cameras)
            if (camera != null && camera.CompareTag("MainCamera"))
            {
                gameplayCamera = camera;
                break;
            }

        if (gameplayCamera == null)
            errors.Add("No enabled MainCamera-tagged gameplay camera found.");
        else if (Object.FindFirstObjectByType<MysteryWorldsThirdPersonCamera>() == null)
            errors.Add("Main camera has no MysteryWorldsThirdPersonCamera component.");

        MysteryWorldsThirdPersonController player =
            Object.FindFirstObjectByType<MysteryWorldsThirdPersonController>();
        if (player == null)
        {
            errors.Add("No MysteryWorldsThirdPersonController found on a player.");
        }
        else
        {
            CharacterController character = player.GetComponent<CharacterController>();
            if (character == null)
                errors.Add("Player controller has no CharacterController.");
            else if (character.height <= 0f || character.radius <= 0f)
                errors.Add("Player CharacterController dimensions are invalid.");

            Animator animator = player.GetComponentInChildren<Animator>();
            if (animator == null)
                errors.Add("Player prefab has no child Animator.");
            else
            {
                if (animator.runtimeAnimatorController == null)
                    errors.Add("Player Animator has no RuntimeAnimatorController.");
                if (animator.avatar == null || !animator.avatar.isValid || !animator.avatar.isHuman)
                    errors.Add("Player Animator does not have a valid Humanoid Avatar.");
            }

            if (player.GetComponent<MysteryWorldsMobileTouchControls>() == null)
                warnings.Add("Player has no mobile touch-controls component.");
        }

        if (Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Length == 0)
            errors.Add("Scene contains no rendered geometry.");
        if (Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Length == 0)
            warnings.Add("No colliders found; check terrain and environment collision.");

        GameObject[] roots = scene.GetRootGameObjects();
        int prefabInstances = 0;
        int missingScripts = 0;
        foreach (GameObject root in roots)
        {
            Component[] components = root.GetComponentsInChildren<Component>(true);
            foreach (Component component in components)
                if (component == null) missingScripts++;

            Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
            foreach (Transform item in transforms)
                if (PrefabUtility.IsPartOfPrefabInstance(item.gameObject))
                    prefabInstances++;
        }

        if (missingScripts > 0)
            errors.Add("Found " + missingScripts + " missing script component(s).");
        if (prefabInstances == 0)
            warnings.Add("No prefab instances found. Confirm that authored environment prefabs were placed.");

        string report = "Scene: " + (string.IsNullOrEmpty(scene.path) ? "(unsaved)" : scene.path) +
                        "\nPrefab instance transforms: " + prefabInstances +
                        "\nErrors: " + errors.Count +
                        "\nWarnings: " + warnings.Count;

        foreach (string error in errors) Debug.LogError("[MYSTERY WORLDS] " + error);
        foreach (string warning in warnings) Debug.LogWarning("[MYSTERY WORLDS] " + warning);

        if (errors.Count == 0 && warnings.Count == 0)
            Debug.Log("[MYSTERY WORLDS] Scene readiness checks passed. This is not a visual-quality or device-performance certification.");

        EditorUtility.DisplayDialog(
            "MYSTERY WORLDS Scene Validation",
            report + (errors.Count > 0 ? "\n\nERRORS:\n- " + string.Join("\n- ", errors) : "") +
            (warnings.Count > 0 ? "\n\nWARNINGS:\n- " + string.Join("\n- ", warnings) : "") +
            "\n\nThis checks scene structure only; Play Mode, animation, touch, graphics, and device tests are still required.",
            "OK");
    }
}
#endif
