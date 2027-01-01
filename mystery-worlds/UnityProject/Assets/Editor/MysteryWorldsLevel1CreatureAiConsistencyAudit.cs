#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Read-only consistency audit for the 14 Level 1 creature AI profiles and prefab assignments.
/// Does not create or modify profile assets, prefabs, or controller settings.
/// </summary>
public static class MysteryWorldsLevel1CreatureAiConsistencyAudit
{
    private sealed class CreatureSpec
    {
        public readonly string Id;
        public readonly string Folder;
        public CreatureSpec(string id, string folder) { Id = id; Folder = folder; }
    }

    private static readonly CreatureSpec[] Creatures =
    {
        new CreatureSpec("thornmaw-boar", "ThornmawBoar"),
        new CreatureSpec("mirefang-crocodile", "MirefangCrocodile"),
        new CreatureSpec("canopy-prowler", "CanopyProwler"),
        new CreatureSpec("venomcrest-serpent", "VenomcrestSerpent"),
        new CreatureSpec("stonehide-bear", "StonehideBear"),
        new CreatureSpec("webveil-spider", "WebveilSpider"),
        new CreatureSpec("emberclaw-scorpion", "EmberclawScorpion"),
        new CreatureSpec("mistfang-wolf", "MistfangWolf"),
        new CreatureSpec("cliffstorm-eagle", "CliffstormEagle"),
        new CreatureSpec("rootbreaker-ram", "RootbreakerRam"),
        new CreatureSpec("deepwater-guardian", "DeepwaterGuardian"),
        new CreatureSpec("nightglass-panther", "NightglassPanther"),
        new CreatureSpec("ironback-monitor", "IronbackMonitor"),
        new CreatureSpec("rock-titan", "RockTitan")
    };

    private const string ProfileRoot = "Assets/MysteryWorlds/Data/CreatureAIProfiles";
    private const string ArtRoot = "Assets/MysteryWorlds/Art/Characters";

    [MenuItem("MYSTERY WORLDS/Creatures/Audit AI Profile and Prefab Consistency")]
    public static void Run()
    {
        var report = new System.Text.StringBuilder(10000);
        var seenIds = new HashSet<string>(StringComparer.Ordinal);
        int missingProfiles = 0;
        int invalidProfiles = 0;
        int duplicateProfileIds = 0;
        int missingCreatureFolders = 0;
        int prefabsWithoutAi = 0;
        int aiWithoutProfile = 0;
        int aiWithWrongProfile = 0;
        int aiWithInvalidProfile = 0;
        int checkedAi = 0;

        report.AppendLine("MYSTERY WORLDS — LEVEL 1 / AI PROFILE CONSISTENCY");
        report.AppendLine("Read-only structural audit. No assets or settings are modified.");
        report.AppendLine();

        foreach (CreatureSpec creature in Creatures)
        {
            report.AppendLine("=== " + creature.Id + " ===");
            string profilePath = ProfileRoot + "/AI_" + ToPascal(creature.Id) + ".asset";
            MysteryWorldsCreatureAiProfile profile =
                AssetDatabase.LoadAssetAtPath<MysteryWorldsCreatureAiProfile>(profilePath);

            if (profile == null)
            {
                missingProfiles++;
                report.AppendLine("[MISSING] AI profile asset: " + profilePath);
            }
            else
            {
                if (!profile.IsValidFor(creature.Id))
                {
                    invalidProfiles++;
                    report.AppendLine("[ISSUE] Profile ID or one/more tuning values are invalid for " + creature.Id + ".");
                }
                if (!seenIds.Add(profile.creatureId))
                {
                    duplicateProfileIds++;
                    report.AppendLine("[ISSUE] Duplicate profile creatureId: " + profile.creatureId);
                }
                report.AppendLine("Profile: " + profilePath + " | ID=" + profile.creatureId +
                    " | valid=" + profile.IsValidFor(creature.Id));
            }

            string creatureRoot = ArtRoot + "/" + creature.Folder;
            if (!AssetDatabase.IsValidFolder(creatureRoot))
            {
                missingCreatureFolders++;
                report.AppendLine("[MISSING] Creature art folder: " + creatureRoot);
                report.AppendLine();
                continue;
            }

            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { creatureRoot });
            int aiCountForCreature = 0;
            foreach (string guid in prefabGuids)
            {
                string prefabPath = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab == null) continue;

                MysteryWorldsCreatureAiController[] controllers =
                    prefab.GetComponentsInChildren<MysteryWorldsCreatureAiController>(true);
                aiCountForCreature += controllers.Length;
                foreach (MysteryWorldsCreatureAiController ai in controllers)
                {
                    checkedAi++;
                    SerializedObject serializedAi = new SerializedObject(ai);
                    SerializedProperty profileProperty = serializedAi.FindProperty("aiProfile");
                    MysteryWorldsCreatureAiProfile assignedProfile = profileProperty != null
                        ? profileProperty.objectReferenceValue as MysteryWorldsCreatureAiProfile
                        : null;

                    if (assignedProfile == null)
                    {
                        aiWithoutProfile++;
                        report.AppendLine("[ISSUE] " + prefabPath + " / " + ai.name +
                            " has no AI profile assigned.");
                        continue;
                    }

                    if (!string.Equals(assignedProfile.creatureId, creature.Id, StringComparison.Ordinal))
                    {
                        aiWithWrongProfile++;
                        report.AppendLine("[ISSUE] " + prefabPath + " / " + ai.name +
                            " uses profile ID '" + assignedProfile.creatureId +
                            "'; expected '" + creature.Id + "'.");
                    }
                    if (!assignedProfile.IsValidFor(creature.Id))
                    {
                        aiWithInvalidProfile++;
                        report.AppendLine("[ISSUE] " + prefabPath + " / " + ai.name +
                            " references a profile with invalid ID/tuning values.");
                    }
                }
            }

            if (aiCountForCreature == 0)
                prefabsWithoutAi++;
            report.AppendLine("Prefab AI controllers found: " + aiCountForCreature);
            report.AppendLine();
        }

        report.AppendLine("=== SUMMARY ===");
        report.AppendLine("Creature IDs checked: " + Creatures.Length);
        report.AppendLine("Missing profile assets: " + missingProfiles);
        report.AppendLine("Invalid profile assets: " + invalidProfiles);
        report.AppendLine("Duplicate profile IDs: " + duplicateProfileIds);
        report.AppendLine("Missing creature art folders: " + missingCreatureFolders);
        report.AppendLine("Creature prefab sets without AI: " + prefabsWithoutAi);
        report.AppendLine("AI controllers checked: " + checkedAi);
        report.AppendLine("AI controllers without assigned profile: " + aiWithoutProfile);
        report.AppendLine("AI controllers with wrong profile ID: " + aiWithWrongProfile);
        report.AppendLine("AI controllers with invalid profile values: " + aiWithInvalidProfile);
        report.AppendLine("This audit does not prove runtime NavMesh behaviour, animation quality, or encounter balance.");

        string output = report.ToString();
        Debug.Log(output);
        EditorGUIUtility.systemCopyBuffer = output;
    }

    private static string ToPascal(string kebab)
    {
        string[] parts = kebab.Split('-');
        for (int i = 0; i < parts.Length; i++)
            parts[i] = char.ToUpperInvariant(parts[i][0]) + parts[i].Substring(1);
        return string.Join(string.Empty, parts);
    }
}
#endif
