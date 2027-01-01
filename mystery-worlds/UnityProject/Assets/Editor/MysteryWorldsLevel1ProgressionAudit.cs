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

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
}
#endif
