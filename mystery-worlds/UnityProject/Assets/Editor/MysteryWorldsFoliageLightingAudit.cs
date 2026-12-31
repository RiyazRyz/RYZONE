#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Structural audit for authored foliage wind and environment lighting.
/// Shader property checks are evidence only; visual behaviour must be reviewed in Unity.
/// </summary>
public sealed class MysteryWorldsFoliageLightingAudit : EditorWindow
{
    [SerializeField] private string foliageNameHint = "Tree";
    [SerializeField] private bool requireDirectionalSun = true;
    [SerializeField] private bool requireFoliageLod = true;

    private static readonly string[] WindPropertyHints =
    {
        "_WindStrength", "_WindSpeed", "_WindDirection", "_WindAmplitude",
        "_WindFrequency", "_WindScale", "_BendStrength", "_WindEnabled"
    };

    [MenuItem("MYSTERY WORLDS/Art Pipeline/Foliage Wind & Lighting Audit")]
    private static void Open()
    {
        GetWindow<MysteryWorldsFoliageLightingAudit>("Foliage & Lighting");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Foliage Wind & Environment Lighting Audit", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Checks scene lighting and authored foliage structure. Wind property names vary by shader, so a missing property is not proof that wind is absent. Review actual motion and lighting in Unity.",
            MessageType.Info);

        foliageNameHint = EditorGUILayout.TextField("Foliage Name Contains", foliageNameHint);
        requireDirectionalSun = EditorGUILayout.Toggle("Require Directional Sun", requireDirectionalSun);
        requireFoliageLod = EditorGUILayout.Toggle("Require Foliage LOD", requireFoliageLod);

        EditorGUILayout.Space();
        if (GUILayout.Button("Audit Active Scene"))
            RunAudit();
    }

    private void RunAudit()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded)
        {
            EditorUtility.DisplayDialog("Foliage & Lighting Audit", "Open a valid scene first.", "OK");
            return;
        }

        var errors = new List<string>();
        var warnings = new List<string>();

        GameObject[] foliage = FindNamedObjects(scene, foliageNameHint);
        if (foliage.Length == 0)
            errors.Add("No foliage objects matched the configured name hint.");

        int foliageRenderers = 0;
        int foliageLodGroups = 0;
        int windMaterialEvidence = 0;
        int foliageMaterials = 0;

        foreach (GameObject item in foliage)
        {
            Renderer[] renderers = item.GetComponentsInChildren<Renderer>(true);
            foliageRenderers += renderers.Length;
            if (renderers.Length == 0)
                warnings.Add(item.name + ": no Renderer found.");

            if (item.GetComponentInChildren<LODGroup>(true) != null)
                foliageLodGroups++;
            else if (requireFoliageLod)
                warnings.Add(item.name + ": no LODGroup found; verify whether this foliage asset needs LODs or billboards.");

            foreach (Renderer renderer in renderers)
            {
                foreach (Material material in renderer.sharedMaterials)
                {
                    if (material == null) continue;
                    foliageMaterials++;
                    if (HasWindPropertyEvidence(material))
                        windMaterialEvidence++;
                }
            }
        }

        if (foliageMaterials == 0)
            errors.Add("No foliage material references were found.");
        else if (windMaterialEvidence == 0)
            warnings.Add("No recognised wind-related shader properties were detected. Shader Graph or custom shaders may use different names; inspect foliage motion manually.");

        Light[] lights = FindComponents<Light>(scene);
        int directionalLights = 0;
        int shadowCastingDirectionalLights = 0;
        foreach (Light light in lights)
        {
            if (light.type != LightType.Directional) continue;
            directionalLights++;
            if (light.shadows != LightShadows.None) shadowCastingDirectionalLights++;
        }

        if (requireDirectionalSun && directionalLights == 0)
            errors.Add("No Directional Light was found for the scene sun.");
        else if (directionalLights > 1)
            warnings.Add("Multiple Directional Lights found; review the intended sun and fill-light setup.");

        if (directionalLights > 0 && shadowCastingDirectionalLights == 0)
            warnings.Add("Directional Light exists, but none has real-time or mixed shadow casting enabled.");

        if (RenderSettings.ambientMode == UnityEngine.Rendering.AmbientMode.Flat &&
            RenderSettings.ambientLight.maxColorComponent <= 0.001f)
            warnings.Add("Flat ambient lighting is nearly black; review environment illumination.");

        int reflectionProbes = FindComponents<ReflectionProbe>(scene).Length;
        int lightProbes = FindComponents<LightProbeGroup>(scene).Length;
        if (reflectionProbes == 0)
            warnings.Add("No Reflection Probe found. Check whether the chosen materials need local reflection data.");
        if (lightProbes == 0)
            warnings.Add("No Light Probe Group found. Review indirect lighting for moving characters and dynamic objects.");

        string report = "Foliage objects: " + foliage.Length +
            "\nFoliage renderers: " + foliageRenderers +
            "\nFoliage materials: " + foliageMaterials +
            "\nMaterials with recognised wind property evidence: " + windMaterialEvidence +
            "\nFoliage objects with LODGroup: " + foliageLodGroups +
            "\nDirectional lights: " + directionalLights +
            "\nShadow-casting directional lights: " + shadowCastingDirectionalLights +
            "\nReflection probes: " + reflectionProbes +
            "\nLight probe groups: " + lightProbes;

        if (errors.Count == 0)
            report += "\n\nStructural checks passed. Wind animation, colour grading, shadow quality, and device performance still need visual testing.";
        else
            report += "\n\nErrors:\n- " + string.Join("\n- ", errors);
        if (warnings.Count > 0)
            report += "\n\nWarnings:\n- " + string.Join("\n- ", warnings);

        if (errors.Count == 0)
            Debug.Log("MYSTERY WORLDS foliage/lighting audit:\n" + report);
        else
            Debug.LogError("MYSTERY WORLDS foliage/lighting audit:\n" + report);

        EditorUtility.DisplayDialog("Foliage & Lighting Audit", report, "OK");
    }

    private static bool HasWindPropertyEvidence(Material material)
    {
        foreach (string propertyName in WindPropertyHints)
            if (material.HasProperty(propertyName))
                return true;
        return false;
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
            foreach (Transform item in root.GetComponentsInChildren<Transform>(true))
                if (item.name.IndexOf(hint, System.StringComparison.OrdinalIgnoreCase) >= 0)
                    results.Add(item.gameObject);

        return results.ToArray();
    }
}
#endif
