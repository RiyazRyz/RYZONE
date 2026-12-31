#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Applies a conservative mobile preset only to particle systems under MW_Mirefang_VFX
/// in the Mirefang prefab. It does not touch unrelated effects or project-wide quality settings.
/// Run after the VFX builder and review the result on target devices.
/// </summary>
public static class MirefangCrocodileMobileVfxOptimizer
{
    private const string PrefabPath =
        "Assets/MysteryWorlds/Art/Characters/MirefangCrocodile/Prefabs/PF_MirefangCrocodile.prefab";
    private const string ManagedRoot = "MW_Mirefang_VFX";

    [MenuItem("MYSTERY WORLDS/Creatures/Optimize Mirefang VFX For Mobile")]
    public static void Optimize()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null)
        {
            Debug.LogWarning("MIREfang MOBILE VFX: prefab not found. No assets changed: " + PrefabPath);
            return;
        }

        GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            Transform managedRoot = root.transform.Find(ManagedRoot);
            if (managedRoot == null)
            {
                Debug.LogWarning("MIREfang MOBILE VFX: " + ManagedRoot +
                    " was not found. Run the first-pass VFX builder first. No changes saved.");
                return;
            }

            ParticleSystem[] systems = managedRoot.GetComponentsInChildren<ParticleSystem>(true);
            if (systems.Length == 0)
            {
                Debug.LogWarning("MIREfang MOBILE VFX: no managed particle systems found. No changes saved.");
                return;
            }

            var report = new List<string>();
            foreach (ParticleSystem system in systems)
            {
                var main = system.main;
                main.maxParticles = Mathf.Min(main.maxParticles, 64);
                main.cullingMode = ParticleSystemCullingMode.PauseAndCatchup;
                main.simulationSpace = ParticleSystemSimulationSpace.Local;

                var emission = system.emission;
                emission.rateOverTime = Mathf.Min(emission.rateOverTime.constant, 12f);

                var collision = system.collision;
                collision.enabled = false;

                var trails = system.trails;
                trails.enabled = false;

                var noise = system.noise;
                noise.enabled = false;

                var lights = system.lights;
                lights.enabled = false;

                var subEmitters = system.subEmitters;
                if (subEmitters.enabled)
                    report.Add(system.name + ": review existing sub-emitter cost; left unchanged.");

                ParticleSystemRenderer renderer = system.GetComponent<ParticleSystemRenderer>();
                if (renderer != null)
                {
                    renderer.shadowCastingMode = ShadowCastingMode.Off;
                    renderer.receiveShadows = false;
                    renderer.renderMode = ParticleSystemRenderMode.Billboard;
                    renderer.minParticleSize = 0.01f;
                    renderer.maxParticleSize = 0.35f;
                }

                EditorUtility.SetDirty(system);
                if (renderer != null) EditorUtility.SetDirty(renderer);
            }

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("MIREfang MOBILE VFX OPTIMIZATION APPLIED\n" +
                "Managed particle systems: " + systems.Length + "\n" +
                "Per-system particle cap: 64\n" +
                "Emission cap: 12 particles/second per system\n" +
                "Collision, trails, noise and lights: disabled for managed effects\n" +
                "Particle shadows: off\n" +
                "This is a conservative starting preset, not a performance benchmark.\n" +
                string.Join("\n", report));
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }
}
#endif
