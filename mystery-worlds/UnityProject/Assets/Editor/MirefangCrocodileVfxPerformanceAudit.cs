#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Read-only performance preflight for the managed Mirefang VFX hierarchy.
/// Reports structural risk indicators; it does not measure FPS, GPU overdraw,
/// memory, thermal behavior, or certify performance on an Android device.
/// </summary>
public static class MirefangCrocodileVfxPerformanceAudit
{
    private const string PrefabPath =
        "Assets/MysteryWorlds/Art/Characters/MirefangCrocodile/Prefabs/PF_MirefangCrocodile.prefab";
    private const string ManagedRoot = "MW_Mirefang_VFX";
    private const int RecommendedParticleCap = 64;
    private const float RecommendedEmissionCap = 12f;

    [MenuItem("MYSTERY WORLDS/Creatures/Run Mirefang VFX Performance Audit")]
    public static void Run()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null)
        {
            Debug.LogWarning("MIREfang VFX PERFORMANCE AUDIT\nPrefab not found: " +
                PrefabPath + "\nImport the real model and build its VFX prefab first.");
            return;
        }

        GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            Transform managed = root.transform.Find(ManagedRoot);
            if (managed == null)
            {
                Debug.LogWarning("MIREfang VFX PERFORMANCE AUDIT\nManaged VFX root not found: " +
                    ManagedRoot + "\nRun the VFX builder first.");
                return;
            }

            var errors = new List<string>();
            var warnings = new List<string>();
            var notes = new List<string>();
            ParticleSystem[] systems = managed.GetComponentsInChildren<ParticleSystem>(true);
            if (systems.Length == 0)
                errors.Add("No particle systems found under the managed VFX root.");

            int totalParticleBudget = 0;
            float totalEmission = 0f;
            int transparentMaterials = 0;
            int shadowedRenderers = 0;

            foreach (ParticleSystem system in systems)
            {
                var main = system.main;
                var emission = system.emission;
                var collision = system.collision;
                var trails = system.trails;
                var noise = system.noise;
                var lights = system.lights;
                ParticleSystemRenderer renderer = system.GetComponent<ParticleSystemRenderer>();

                totalParticleBudget += main.maxParticles;
                totalEmission += emission.rateOverTime.constant;

                if (main.maxParticles > RecommendedParticleCap)
                    warnings.Add(system.name + " maxParticles exceeds " + RecommendedParticleCap + ".");
                if (emission.rateOverTime.constant > RecommendedEmissionCap)
                    warnings.Add(system.name + " emission exceeds " + RecommendedEmissionCap + "/sec.");
                if (collision.enabled) warnings.Add(system.name + " has particle collision enabled.");
                if (trails.enabled) warnings.Add(system.name + " has particle trails enabled.");
                if (noise.enabled) warnings.Add(system.name + " has particle noise enabled.");
                if (lights.enabled) warnings.Add(system.name + " has particle lights enabled.");

                if (renderer == null)
                {
                    errors.Add(system.name + " has no ParticleSystemRenderer.");
                    continue;
                }

                if (renderer.shadowCastingMode != ShadowCastingMode.Off || renderer.receiveShadows)
                    shadowedRenderers++;
                if (renderer.renderMode != ParticleSystemRenderMode.Billboard)
                    warnings.Add(system.name + " is not using Billboard render mode.");

                foreach (Material material in renderer.sharedMaterials)
                {
                    if (material == null)
                    {
                        warnings.Add(system.name + " has a missing particle material.");
                        continue;
                    }
                    if (material.renderQueue >= (int)RenderQueue.Transparent)
                        transparentMaterials++;
                    if (material.shader == null || !material.shader.isSupported)
                        errors.Add(system.name + " uses a missing or unsupported shader: " + material.name);
                }
            }

            notes.Add("Particle systems: " + systems.Length);
            notes.Add("Configured maximum particle budget (sum of maxParticles): " + totalParticleBudget);
            notes.Add("Configured continuous emission (sum of rateOverTime): " +
                totalEmission.ToString("0.##") + "/sec");
            notes.Add("Transparent material slots: " + transparentMaterials);
            notes.Add("Renderers with shadows enabled: " + shadowedRenderers);

            if (totalParticleBudget > 320)
                warnings.Add("Combined particle capacity exceeds the 320-particle first-pass budget.");
            if (transparentMaterials > 8)
                warnings.Add("Many transparent material slots may increase overdraw; inspect on-device.");
            if (shadowedRenderers > 0)
                warnings.Add("Particle shadows are enabled on one or more renderers.");

            string result = "MIREfang VFX PERFORMANCE PREFLIGHT\n" +
                string.Join("\n", notes) + "\n\n" +
                (errors.Count == 0 ? "[NO BLOCKING STRUCTURAL ERRORS]" :
                    "[BLOCKED] " + errors.Count + " error(s)") + "\n" +
                string.Join("\n", errors.Select(x => "ERROR: " + x)) + "\n" +
                string.Join("\n", warnings.Select(x => "REVIEW: " + x)) + "\n\n" +
                "This is a static prefab audit only. It does not measure actual FPS, GPU overdraw, " +
                "device memory, heat, battery use, or frame-time spikes. Test on the target Android device.";
            if (errors.Count == 0 && warnings.Count == 0) Debug.Log(result);
            else Debug.LogWarning(result);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}
#endif
