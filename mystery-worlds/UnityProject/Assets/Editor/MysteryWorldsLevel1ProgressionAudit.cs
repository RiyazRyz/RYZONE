#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Runs a disposable local progression simulation without touching the player's save slot.
/// Covers ordered creature wins, duplicate rejection, egg gating, and one-time egg claim.
/// </summary>
public static class MysteryWorldsLevel1ProgressionAudit
{
    private static readonly string[] ExpectedIds =
    {
        "thornmaw-boar", "mirefang-crocodile", "canopy-prowler", "venomcrest-serpent",
        "stonehide-bear", "webveil-spider", "emberclaw-scorpion", "mistfang-wolf",
        "cliffstorm-eagle", "rootbreaker-ram", "deepwater-guardian", "nightglass-panther",
        "ironback-monitor", "rock-titan"
    };

    [MenuItem("Tools/MYSTERY WORLDS/Test Level 1 15-Step Progression")]
    public static void RunAudit()
    {
        string slot = "audit_" + Guid.NewGuid().ToString("N");
        string saveKey = "MW_LEVEL1_PROGRESS_V1_" + slot;
        GameObject host = new GameObject("TEMP_Level1ProgressionAudit");
        bool passed = false;
        string failure = string.Empty;

        try
        {
            PlayerPrefs.DeleteKey(saveKey);
            MysteryWorldsLevel1Progression progression =
                host.AddComponent<MysteryWorldsLevel1Progression>();

            SerializedObject serialized = new SerializedObject(progression);
            serialized.FindProperty("saveSlotId").stringValue = slot;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            MethodInfo load = typeof(MysteryWorldsLevel1Progression).GetMethod(
                "LoadProgress", BindingFlags.Instance | BindingFlags.NonPublic);
            if (load == null) throw new Exception("Could not find progression load method.");
            load.Invoke(progression, null);

            Require(progression.CompletedCreatureCount == 0, "Fresh save must begin at 0/14.");
            Require(progression.CurrentStepNumber == 1, "Fresh save must show Step 1.");
            Require(!progression.ConfirmCurrentCreatureVictory(ExpectedIds[0]),
                "Victory must be rejected before an encounter starts.");

            for (int i = 0; i < ExpectedIds.Length; i++)
            {
                Require(progression.GetCurrentCreatureId() == ExpectedIds[i],
                    "Wrong creature order at encounter " + (i + 1) + ".");
                Require(progression.TryBeginCurrentEncounter(),
                    "Could not begin encounter " + (i + 1) + ".");
                Require(!progression.TryBeginCurrentEncounter(),
                    "Duplicate begin must be rejected at encounter " + (i + 1) + ".");

                if (i == 0)
                    Require(!progression.ConfirmCurrentCreatureVictory("mirefang-crocodile"),
                        "Out-of-order creature victory must be rejected.");

                Require(progression.ConfirmCurrentCreatureVictory(ExpectedIds[i]),
                    "Expected victory was rejected at encounter " + (i + 1) + ".");
                Require(!progression.ConfirmCurrentCreatureVictory(ExpectedIds[i]),
                    "Duplicate victory must be rejected at encounter " + (i + 1) + ".");
                Require(progression.CompletedCreatureCount == i + 1,
                    "Completed count mismatch after encounter " + (i + 1) + ".");

                if (i == 6)
                {
                    Require(progression.TryBeginCurrentEncounter(),
                        "Step 8 should be startable before the simulated reload.");
                    load.Invoke(progression, null);
                    Require(progression.CompletedCreatureCount == 7,
                        "Saved progress must survive a reload after Step 7.");
                    Require(!progression.IsEncounterInProgress,
                        "An in-progress encounter must reset after reload.");
                }
            }

            Require(progression.IsGoldenEggUnlocked, "Golden Egg must unlock after 14 wins.");
            Require(progression.CurrentStepNumber == 15, "Final reward must be Step 15.");
            Require(!progression.TryBeginCurrentEncounter(), "No creature encounter may start after Step 14.");
            Require(!progression.IsGoldenEggRewardClaimed, "Egg reward must not auto-claim on unlock.");
            Require(progression.ConfirmGoldenEggRewardGranted(), "First egg reward confirmation must succeed.");
            Require(!progression.ConfirmGoldenEggRewardGranted(), "Egg reward must be one-time only.");
            Require(progression.IsLevel1Complete, "Level 1 must complete after the egg reward is confirmed.");

            passed = true;
        }
        catch (Exception exception)
        {
            failure = exception.Message;
            Debug.LogException(exception);
        }
        finally
        {
            PlayerPrefs.DeleteKey(saveKey);
            PlayerPrefs.Save();
            UnityEngine.Object.DestroyImmediate(host);
        }

        string message = passed
            ? "PASS: 14 ordered creature victories, then one-time Golden Egg reward (15/15)."
            : "FAIL: " + failure;
        Debug.Log("MYSTERY WORLDS LEVEL 1 PROGRESSION AUDIT — " + message);
        EditorUtility.DisplayDialog("MYSTERY WORLDS Progression Audit", message, "OK");
    }

    [MenuItem("Tools/MYSTERY WORLDS/Validate Loaded Level 1 Scene Wiring")]
    public static void ValidateLoadedSceneWiring()
    {
        int errors = 0;
        int warnings = 0;
        var spawners = UnityEngine.Object.FindObjectsByType<MysteryWorldsLevel1CreatureSpawner>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        if (spawners.Length == 0) { Debug.LogWarning("MYSTERY WORLDS: No Level 1 creature spawner exists in the loaded scene."); warnings++; }

        foreach (MysteryWorldsLevel1CreatureSpawner spawner in spawners)
        {
            SerializedObject so = new SerializedObject(spawner);
            CheckReference(so, "spawnPoint", "Spawner spawn point", ref errors);
            CheckReference(so, "avatarPowerController", "Spawner Avatar Power Controller", ref errors);
            SerializedProperty entries = so.FindProperty("creaturePrefabs");
            foreach (string expectedId in ExpectedIds)
            {
                int matches = 0;
                if (entries != null && entries.isArray)
                {
                    for (int i = 0; i < entries.arraySize; i++)
                    {
                        SerializedProperty item = entries.GetArrayElementAtIndex(i);
                        string id = item.FindPropertyRelative("creatureId")?.stringValue;
                        if (!string.Equals(id, expectedId, StringComparison.Ordinal)) continue;
                        matches++;
                        GameObject prefab = item.FindPropertyRelative("prefab")?.objectReferenceValue as GameObject;
                        if (prefab == null) { Debug.LogError("MYSTERY WORLDS: Missing prefab for " + expectedId, spawner); errors++; }
                        else if (prefab.GetComponentInChildren<MysteryWorldsCreatureCombatant>(true) == null) { Debug.LogError("MYSTERY WORLDS: Prefab lacks CreatureCombatant: " + expectedId, prefab); errors++; }
                    }
                }
                if (matches != 1) { Debug.LogError("MYSTERY WORLDS: Expected one mapping for " + expectedId + ", found " + matches, spawner); errors++; }
            }
        }

        var runtimes = UnityEngine.Object.FindObjectsByType<MysteryWorldsLevel1CreatureVictoryRuntime>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (MysteryWorldsLevel1CreatureVictoryRuntime runtime in runtimes)
        {
            SerializedObject so = new SerializedObject(runtime);
            CheckReference(so, "encounterBridge", "Victory runtime encounter bridge", ref errors);
            CheckReference(so, "creatureSpawner", "Victory runtime creature spawner", ref errors);
        }

        var eggRuntimes = UnityEngine.Object.FindObjectsByType<MysteryWorldsLevel1GoldenEggRuntime>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (MysteryWorldsLevel1GoldenEggRuntime eggRuntime in eggRuntimes)
        {
            SerializedObject so = new SerializedObject(eggRuntime);
            CheckReference(so, "progression", "Golden Egg runtime progression", ref errors);
        }

        string summary = "Spawners: " + spawners.Length + "\nVictory runtimes: " + runtimes.Length + "\nGolden Egg runtimes: " + eggRuntimes.Length + "\nErrors: " + errors + " | Warnings: " + warnings + "\nScene references only; gameplay and Android build tests are not run.";
        Debug.Log("MYSTERY WORLDS SCENE WIRING AUDIT — " + summary);
        EditorUtility.DisplayDialog("MYSTERY WORLDS Scene Wiring Audit", summary, "OK");
    }

    private static void CheckReference(SerializedObject owner, string propertyName, string label, ref int errors)
    {
        SerializedProperty property = owner.FindProperty(propertyName);
        if (property == null || property.objectReferenceValue == null) { Debug.LogError("MYSTERY WORLDS: " + label + " is not assigned."); errors++; }
    }
    private static void Require(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
}
#endif
