#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Structural audit for authored river and waterfall content in the active scene.
/// This tool does not create water, shaders, meshes, or placeholder effects.
/// </summary>
public sealed class MysteryWorldsWaterFeatureAudit : EditorWindow
{
    [SerializeField] private string riverObjectName = "River";
    [SerializeField] private string waterfallObjectName = "Waterfall";
    [SerializeField] private bool requireRiverCollider;
    [SerializeField] private bool requireWaterfallMotion;

    [MenuItem("MYSTERY WORLDS/Art Pipeline/Water Feature Audit")]
    private static void Open()
    {
        GetWindow<MysteryWorldsWaterFeatureAudit>("Water Feature Audit");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("River & Waterfall Structural Audit", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Checks authored scene objects and their render components. It does not certify realistic water appearance, shader correctness, fluid simulation, or mobile performance.",
            MessageType.Info);

        riverObjectName = EditorGUILayout.TextField("River Object Name", riverObjectName);
        waterfallObjectName = EditorGUILayout.TextField("Waterfall Object Name", waterfallObjectName);
        requireRiverCollider = EditorGUILayout.Toggle("Require River Collider", requireRiverCollider);
        requireWaterfallMotion = EditorGUILayout.Toggle("Require Waterfall Motion", requireWaterfallMotion);

        EditorGUILayout.Space();
        if (GUILayout.Button("Audit Active Scene"))
            RunAudit();
    }

    private void RunAudit()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
        {
            EditorUtility.DisplayDialog("Water Feature Audit", "Open a valid scene first.", "OK");
            return;
        }

        var errors = new List<string>();
        var warnings = new List<string>();

        GameObject river = FindInScene(scene, riverObjectName);
        GameObject waterfall = FindInScene(scene, waterfallObjectName);

        AuditWaterObject("River", river, requireRiverCollider, false, errors, warnings);
        AuditWaterObject("Waterfall", waterfall, false, requireWaterfallMotion, errors, warnings);

        int reflectionProbeCount = CountComponents<ReflectionProbe>(scene);
        if (reflectionProbeCount == 0)
            warnings.Add("No Reflection Probe was found. Review reflections and environment lighting manually; a probe may not be required by the chosen water shader.");

        int waterMaterialCount = 0;
        if (river != null) waterMaterialCount += CountMaterials(river);
        if (waterfall != null) waterMaterialCount += CountMaterials(waterfall);
        if (waterMaterialCount == 0)
            errors.Add("No material references were found on the named river/waterfall renderers.");

        string report = errors.Count == 0
            ? "Structural checks passed. Manual visual, shader, collision, and Android performance review is still required."
            : "Structural checks found issues that need review.";
        if (warnings.Count > 0)
            report += "\n\nWarnings:\n- " + string.Join("\n- ", warnings);
        if (errors.Count > 0)
            report += "\n\nErrors:\n- " + string.Join("\n- ", errors);

        if (errors.Count == 0)
            Debug.Log("MYSTERY WORLDS water audit: " + report);
        else
            Debug.LogError("MYSTERY WORLDS water audit: " + report);

        EditorUtility.DisplayDialog("Water Feature Audit", report, "OK");
    }

    private static void AuditWaterObject(
        string label,
        GameObject target,
        bool requireCollider,
        bool requireMotion,
        List<string> errors,
        List<string> warnings)
    {
        if (target == null)
        {
            errors.Add(label + " object was not found in the active scene.");
            return;
        }

        Renderer[] renderers = target.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
            errors.Add(label + " has no Renderer in its hierarchy.");
        else
        {
            bool hasMaterial = false;
            foreach (Renderer renderer in renderers)
            {
                if (renderer.sharedMaterials != null && renderer.sharedMaterials.Length > 0)
                    hasMaterial = true;
                if (renderer is SkinnedMeshRenderer)
                    warnings.Add(label + " contains a SkinnedMeshRenderer; confirm this is intentional for the water asset.");
            }
            if (!hasMaterial)
                errors.Add(label + " renderers have no assigned materials.");
        }

        if (requireCollider && target.GetComponentInChildren<Collider>(true) == null)
            errors.Add(label + " requires a Collider but none was found.");
        else if (!requireCollider && target.GetComponentInChildren<Collider>(true) == null)
            warnings.Add(label + " has no Collider. Add one only if gameplay needs water interaction or collision.");

        if (requireMotion &&
            target.GetComponentInChildren<Animator>(true) == null &&
            target.GetComponentInChildren<ParticleSystem>(true) == null)
            warnings.Add(label + " has no Animator or ParticleSystem. Shader-driven motion may still be valid; review manually.");
    }

    private static GameObject FindInScene(Scene scene, string objectName)
    {
        if (string.IsNullOrWhiteSpace(objectName)) return null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
            foreach (Transform item in transforms)
                if (item.name == objectName) return item.gameObject;
        }
        return null;
    }

    private static int CountMaterials(GameObject target)
    {
        int count = 0;
        foreach (Renderer renderer in target.GetComponentsInChildren<Renderer>(true))
            if (renderer.sharedMaterials != null)
                foreach (Material material in renderer.sharedMaterials)
                    if (material != null) count++;
        return count;
    }

    private static int CountComponents<T>(Scene scene) where T : Component
    {
        int count = 0;
        foreach (GameObject root in scene.GetRootGameObjects())
            count += root.GetComponentsInChildren<T>(true).Length;
        return count;
    }
}
#endif
