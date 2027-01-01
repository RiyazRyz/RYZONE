#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Creates editable VFX profile assets for all 14 original Level 1 creatures.
/// Run from Tools > MYSTERY WORLDS > Build Level 1 Creature VFX Profiles.
/// Prefabs are intentionally not fabricated; assign authored effects in the Inspector.
/// </summary>
public static class MysteryWorldsLevel1CreatureVfxProfileBuilder
{
    private const string OutputFolder = "Assets/MysteryWorlds/VFX/CreatureProfiles";

    private static readonly string[] CreatureIds =
    {
        "thornmaw-boar",
        "mirefang-crocodile",
        "canopy-prowler",
        "venomcrest-serpent",
        "stonehide-bear",
        "webveil-spider",
        "emberclaw-scorpion",
        "mistfang-wolf",
        "cliffstorm-eagle",
        "rootbreaker-ram",
        "deepwater-guardian",
        "nightglass-panther",
        "ironback-monitor",
        "rock-titan"
    };

    [MenuItem("Tools/MYSTERY WORLDS/Build Level 1 Creature VFX Profiles")]
    public static void BuildProfiles()
    {
        if (!AssetDatabase.IsValidFolder("Assets/MysteryWorlds"))
            AssetDatabase.CreateFolder("Assets", "MysteryWorlds");
        if (!AssetDatabase.IsValidFolder("Assets/MysteryWorlds/VFX"))
            AssetDatabase.CreateFolder("Assets/MysteryWorlds", "VFX");
        if (!AssetDatabase.IsValidFolder(OutputFolder))
            AssetDatabase.CreateFolder("Assets/MysteryWorlds/VFX", "CreatureProfiles");

        int created = 0;
        int existing = 0;

        foreach (string id in CreatureIds)
        {
            string assetPath = OutputFolder + "/VFX_" + ToPascalCase(id) + ".asset";
            if (AssetDatabase.LoadAssetAtPath<MysteryWorldsCreatureVfxProfile>(assetPath) != null)
            {
                existing++;
                continue;
            }

            MysteryWorldsCreatureVfxProfile profile =
                ScriptableObject.CreateInstance<MysteryWorldsCreatureVfxProfile>();

            SerializedObject serialized = new SerializedObject(profile);
            Set(serialized, "creatureId", id);
            Set(serialized, "chargeEffectKey", id + ".charge");
            Set(serialized, "attackEffectKey", id + ".attack");
            Set(serialized, "impactEffectKey", id + ".impact");
            Set(serialized, "victoryEffectKey", id + ".victory");
            serialized.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.CreateAsset(profile, assetPath);
            created++;
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("MYSTERY WORLDS: Level 1 VFX profiles ready. Created: " +
            created + ", already existed: " + existing +
            ". Assign authored ParticleSystem prefabs to the shared VFX pool.");
        EditorUtility.DisplayDialog("MYSTERY WORLDS VFX",
            "14 creature profile assets checked. Created: " + created +
            "\nAlready existed: " + existing +
            "\nNext: assign original authored VFX prefabs in the shared pool.",
            "OK");
    }

    private static void Set(SerializedObject serialized, string propertyName, string value)
    {
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property != null) property.stringValue = value;
    }

    private static string ToPascalCase(string id)
    {
        string[] parts = id.Split('_', '-');
        string result = string.Empty;
        foreach (string part in parts)
            if (!string.IsNullOrEmpty(part))
                result += char.ToUpperInvariant(part[0]) + part.Substring(1);
        return result;
    }
}
#endif
