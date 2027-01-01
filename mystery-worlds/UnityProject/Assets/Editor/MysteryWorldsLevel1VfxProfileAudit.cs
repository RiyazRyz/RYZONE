#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Read-only audit for the 14 Level 1 creature VFX profile assets.
/// Run from Tools > MYSTERY WORLDS > Audit Level 1 Creature VFX Profiles.
/// </summary>
public static class MysteryWorldsLevel1VfxProfileAudit
{
    private static readonly string[] ExpectedIds =
    {
        "thornmaw-boar", "mirefang-crocodile", "canopy-prowler", "venomcrest-serpent",
        "stonehide-bear", "webveil-spider", "emberclaw-scorpion", "mistfang-wolf",
        "cliffstorm-eagle", "rootbreaker-ram", "deepwater-guardian", "nightglass-panther",
        "ironback-monitor", "rock-titan"
    };

    [MenuItem("Tools/MYSTERY WORLDS/Audit Level 1 Creature VFX Profiles")]
    public static void Audit()
    {
        string[] guids = AssetDatabase.FindAssets("t:MysteryWorldsCreatureVfxProfile",
            new[] { "Assets/MysteryWorlds/VFX/CreatureProfiles" });
        var found = new HashSet<string>();
        int invalid = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var profile = AssetDatabase.LoadAssetAtPath<MysteryWorldsCreatureVfxProfile>(path);
            if (profile == null)
            {
                invalid++;
                Debug.LogError("MYSTERY WORLDS VFX AUDIT: unreadable profile at " + path);
                continue;
            }

            SerializedObject serialized = new SerializedObject(profile);
            string id = Read(serialized, "creatureId");
            string[] keys = {
                Read(serialized, "chargeEffectKey"),
                Read(serialized, "attackEffectKey"),
                Read(serialized, "impactEffectKey"),
                Read(serialized, "victoryEffectKey")
            };

            if (string.IsNullOrWhiteSpace(id) || !found.Add(id))
            {
                invalid++;
                Debug.LogError("MYSTERY WORLDS VFX AUDIT: blank or duplicate creature ID at " + path);
            }

            for (int i = 0; i < keys.Length; i++)
                if (string.IsNullOrWhiteSpace(keys[i]))
                {
                    invalid++;
                    Debug.LogError("MYSTERY WORLDS VFX AUDIT: missing effect key in " + path);
                }
        }

        int missing = 0;
        foreach (string expected in ExpectedIds)
            if (!found.Contains(expected))
            {
                missing++;
                Debug.LogError("MYSTERY WORLDS VFX AUDIT: missing profile for " + expected);
            }

        bool passed = missing == 0 && invalid == 0 && found.Count == ExpectedIds.Length;
        string summary = "Profiles found: " + found.Count + "/14; missing IDs: " +
            missing + "; invalid entries: " + invalid + ".";
        Debug.Log((passed ? "PASS — " : "NOT READY — ") + summary);
        EditorUtility.DisplayDialog("MYSTERY WORLDS VFX Audit",
            (passed ? "Profile audit passed.\n" : "Profile audit needs attention.\n") + summary,
            "OK");
    }

    private static string Read(SerializedObject serialized, string propertyName)
    {
        SerializedProperty property = serialized.FindProperty(propertyName);
        return property != null ? property.stringValue : string.Empty;
    }
}
#endif
