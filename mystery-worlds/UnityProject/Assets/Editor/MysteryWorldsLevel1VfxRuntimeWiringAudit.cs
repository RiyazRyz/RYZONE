#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Read-only runtime-wiring audit for all 14 Level 1 creature VFX profiles and
/// every registered shared-pool effect. It never creates placeholder effects.
/// </summary>
public static class MysteryWorldsLevel1VfxRuntimeWiringAudit
{
    private static readonly string[] CreatureIds =
    {
        "thornmaw-boar", "mirefang-crocodile", "canopy-prowler", "venomcrest-serpent",
        "stonehide-bear", "webveil-spider", "emberclaw-scorpion", "mistfang-wolf",
        "cliffstorm-eagle", "rootbreaker-ram", "deepwater-guardian", "nightglass-panther",
        "ironback-monitor", "rock-titan"
    };

    private const string ProfileRoot = "Assets/MysteryWorlds/VFX/CreatureProfiles";

    [MenuItem("MYSTERY WORLDS/VFX/Run Level 1 Runtime Wiring Audit")]
    public static void Run()
    {
        var registered = new Dictionary<string, bool>(StringComparer.Ordinal);
        int poolCount = 0;
        int invalidPoolEntries = 0;
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });

        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;

            foreach (MysteryWorldsVfxPool pool in prefab.GetComponentsInChildren<MysteryWorldsVfxPool>(true))
            {
                poolCount++;
                var serialized = new SerializedObject(pool);
                SerializedProperty effects = serialized.FindProperty("effects");
                if (effects == null || !effects.isArray) continue;

                for (int i = 0; i < effects.arraySize; i++)
                {
                    SerializedProperty entry = effects.GetArrayElementAtIndex(i);
                    string key = ReadString(entry, "key");
                    GameObject effectPrefab = ReadObject<GameObject>(entry, "prefab");
                    if (string.IsNullOrWhiteSpace(key) || effectPrefab == null)
                    {
                        invalidPoolEntries++;
                        Debug.LogError("MW VFX WIRING: invalid pool entry in " + path + " at index " + i);
                        continue;
                    }

                    bool hasParticles = effectPrefab.GetComponentInChildren<ParticleSystem>(true) != null;
                    if (!hasParticles)
                    {
                        invalidPoolEntries++;
                        Debug.LogError("MW VFX WIRING: registered prefab has no ParticleSystem: " + effectPrefab.name);
                    }
                    if (registered.ContainsKey(key))
                    {
                        invalidPoolEntries++;
                        Debug.LogError("MW VFX WIRING: duplicate registered key '" + key + "'.");
                    }
                    else registered.Add(key, hasParticles);
                }
            }
        }

        var profiles = new Dictionary<string, MysteryWorldsCreatureVfxProfile>(StringComparer.Ordinal);
        string[] profileGuids = AssetDatabase.FindAssets("t:MysteryWorldsCreatureVfxProfile", new[] { ProfileRoot });
        foreach (string guid in profileGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            MysteryWorldsCreatureVfxProfile profile =
                AssetDatabase.LoadAssetAtPath<MysteryWorldsCreatureVfxProfile>(path);
            if (profile == null) continue;
            if (string.IsNullOrWhiteSpace(profile.CreatureId) || profiles.ContainsKey(profile.CreatureId))
            {
                Debug.LogError("MW VFX WIRING: blank or duplicate creature profile ID at " + path);
                continue;
            }
            profiles.Add(profile.CreatureId, profile);
        }

        int missingProfiles = 0;
        int missingKeys = 0;
        foreach (string id in CreatureIds)
        {
            if (!profiles.TryGetValue(id, out MysteryWorldsCreatureVfxProfile profile))
            {
                missingProfiles++;
                Debug.LogError("MW VFX WIRING: missing profile for " + id);
                continue;
            }

            string[] keys = { profile.ChargeEffectKey, profile.AttackEffectKey,
                profile.ImpactEffectKey, profile.VictoryEffectKey };
            foreach (string key in keys)
            {
                if (string.IsNullOrWhiteSpace(key) || !registered.ContainsKey(key) || !registered[key])
                {
                    missingKeys++;
                    Debug.LogWarning("MW VFX WIRING: effect key is not backed by a valid pool prefab: " +
                        id + " -> " + (string.IsNullOrWhiteSpace(key) ? "<blank>" : key));
                }
            }
        }

        bool passed = missingProfiles == 0 && missingKeys == 0 && invalidPoolEntries == 0;
        string summary = "Profiles: " + profiles.Count + "/14; pool prefabs scanned: " +
            prefabGuids.Length + "; pool components: " + poolCount + "; registered keys: " +
            registered.Count + "; missing profiles: " + missingProfiles +
            "; unresolved profile keys: " + missingKeys + "; invalid pool entries: " + invalidPoolEntries + ".";
        Debug.Log((passed ? "PASS — " : "NOT READY — ") + summary);
        EditorUtility.DisplayDialog("MYSTERY WORLDS VFX Runtime Wiring",
            (passed ? "Structural wiring checks passed.\n" : "Runtime VFX wiring needs work.\n") +
            summary + "\nScene instances, anchor placement, visual quality, frame-time and device behavior still require manual testing.",
            "OK");
    }

    private static string ReadString(SerializedProperty parent, string name)
    {
        SerializedProperty property = parent != null ? parent.FindPropertyRelative(name) : null;
        return property != null ? property.stringValue : string.Empty;
    }

    private static T ReadObject<T>(SerializedProperty parent, string name) where T : UnityEngine.Object
    {
        SerializedProperty property = parent != null ? parent.FindPropertyRelative(name) : null;
        return property != null ? property.objectReferenceValue as T : null;
    }
}
#endif
