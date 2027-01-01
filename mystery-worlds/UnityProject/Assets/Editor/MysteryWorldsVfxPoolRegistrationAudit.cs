#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Audits loaded VFX pool components for the 56 Level 1 creature effects and
/// two Golden Egg effects. It never creates placeholders or edits scene data.
/// </summary>
public static class MysteryWorldsVfxPoolRegistrationAudit
{
    private static readonly string[] CreatureIds =
    {
        "thornmaw-boar", "mirefang-crocodile", "canopy-prowler", "venomcrest-serpent",
        "stonehide-bear", "webveil-spider", "emberclaw-scorpion", "mistfang-wolf",
        "cliffstorm-eagle", "rootbreaker-ram", "deepwater-guardian", "nightglass-panther",
        "ironback-monitor", "rock-titan"
    };

    [MenuItem("Tools/MYSTERY WORLDS/Audit Loaded VFX Pool Registrations")]
    public static void Audit()
    {
        var expected = new HashSet<string>();
        foreach (string id in CreatureIds)
        {
            expected.Add(id + ".charge");
            expected.Add(id + ".attack");
            expected.Add(id + ".impact");
            expected.Add(id + ".victory");
        }
        expected.Add("golden-egg.reveal");
        expected.Add("golden-egg.reward-sparkle");

        MysteryWorldsVfxPool[] pools = Object.FindObjectsByType<MysteryWorldsVfxPool>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        int missing = 0;
        int invalid = 0;
        int duplicate = 0;
        var registered = new HashSet<string>();

        if (pools.Length == 0)
        {
            Debug.LogWarning("MYSTERY WORLDS VFX AUDIT: no MysteryWorldsVfxPool is present in the currently loaded scenes.");
        }

        foreach (MysteryWorldsVfxPool pool in pools)
        {
            SerializedObject serialized = new SerializedObject(pool);
            SerializedProperty definitions = serialized.FindProperty("effects");
            if (definitions == null || !definitions.isArray)
            {
                invalid++;
                Debug.LogError("VFX pool has no readable effects array: " + pool.name, pool);
                continue;
            }

            for (int i = 0; i < definitions.arraySize; i++)
            {
                SerializedProperty item = definitions.GetArrayElementAtIndex(i);
                string key = item.FindPropertyRelative("key")?.stringValue;
                Object prefab = item.FindPropertyRelative("prefab")?.objectReferenceValue;
                float timeout = item.FindPropertyRelative("maxPlaybackSeconds")?.floatValue ?? 0f;

                if (string.IsNullOrWhiteSpace(key))
                {
                    invalid++;
                    Debug.LogError("VFX pool entry " + i + " has a blank key.", pool);
                    continue;
                }

                if (!registered.Add(key))
                {
                    duplicate++;
                    Debug.LogError("Duplicate VFX key: " + key, pool);
                }

                if (prefab == null)
                {
                    invalid++;
                    Debug.LogError("VFX key has no authored prefab: " + key, pool);
                }
                else
                {
                    GameObject prefabObject = prefab as GameObject;
                    if (prefabObject == null || prefabObject.GetComponentInChildren<ParticleSystem>(true) == null)
                    {
                        invalid++;
                        Debug.LogError("VFX prefab must contain a ParticleSystem: " + key, prefab);
                    }
                }

                if (timeout < 1f)
                {
                    invalid++;
                    Debug.LogError("VFX playback timeout must be at least 1 second: " + key, pool);
                }
            }
        }

        foreach (string key in expected)
            if (!registered.Contains(key))
            {
                missing++;
                Debug.LogWarning("Missing Level 1 VFX registration: " + key);
            }

        string summary = "Loaded pools: " + pools.Length + "; registered keys: " +
            registered.Count + "/58; missing expected keys: " + missing +
            "; invalid entries: " + invalid + "; duplicate keys: " + duplicate + ".";
        bool passed = pools.Length > 0 && missing == 0 && invalid == 0 && duplicate == 0;
        Debug.Log((passed ? "PASS — " : "NOT READY — ") + summary);
        EditorUtility.DisplayDialog("MYSTERY WORLDS VFX Pool Audit",
            (passed ? "Audit passed.\n" : "Audit needs authored prefabs and scene setup.\n") + summary,
            "OK");
    }
}
#endif
