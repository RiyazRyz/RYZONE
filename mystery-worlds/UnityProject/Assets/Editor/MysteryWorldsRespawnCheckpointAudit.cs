#if UNITY_EDITOR
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;
using MysteryWorlds.Runtime;

/// <summary>
/// Read-only audit for the runtime three-life checkpoint/respawn component.
/// Checks prefab references and required components; it cannot prove a baked NavMesh,
/// valid scene checkpoint placement, or Play Mode behavior.
/// </summary>
public static class MysteryWorldsRespawnCheckpointAudit
{
    private const BindingFlags Members = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    [MenuItem("MYSTERY WORLDS/Player/Audit Three-Life Respawn Checkpoints")]
    public static void Run()
    {
        var report = new StringBuilder(5000);
        int issues = 0;
        int review = 0;
        int playerPrefabs = 0;
        int lifeComponents = 0;

        report.AppendLine("MYSTERY WORLDS — THREE-LIFE RESPAWN / CHECKPOINT AUDIT");
        report.AppendLine("Read-only Editor audit. No assets are modified.");
        report.AppendLine();

        if (MysteryWorldsPlayerLives.StartingLives != 3)
        {
            issues++;
            report.AppendLine("[ISSUE] Runtime StartingLives constant is not 3.");
        }
        else report.AppendLine("[OK] Runtime StartingLives constant is exactly 3.");

        string[] guids = AssetDatabase.FindAssets("t:Prefab");
        foreach (string guid in guids)
        {
            string prefabPath = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) continue;

            var lives = prefab.GetComponentsInChildren<MysteryWorldsPlayerLives>(true);
            if (lives.Length == 0) continue;

            playerPrefabs++;
            lifeComponents += lives.Length;

            foreach (var life in lives)
            {
                SerializedObject so = new SerializedObject(life);
                SerializedProperty checkpoint = so.FindProperty("respawnPoint");
                SerializedProperty startingLives = so.FindProperty("startingLives");
                SerializedProperty delay = so.FindProperty("respawnDelaySeconds");

                if (prefab.GetComponentInChildren<MysteryWorldsCombatant>(true) == null)
                {
                    issues++;
                    report.AppendLine("[ISSUE] " + prefabPath + " has Runtime PlayerLives but no MysteryWorldsCombatant.");
                }
                else report.AppendLine("[OK] " + prefabPath + " has a MysteryWorldsCombatant.");

                if (prefab.GetComponentInChildren<MysteryWorldsThirdPersonController>(true) == null &&
                    prefab.GetComponentInChildren<CharacterController>(true) == null)
                {
                    review++;
                    report.AppendLine("[REVIEW] " + prefabPath + " has no movement controller or CharacterController to lock during respawn.");
                }

                if (checkpoint == null || checkpoint.objectReferenceValue == null)
                {
                    review++;
                    report.AppendLine("[REVIEW] " + prefabPath + " / " + life.name +
                        " has no serialized respawnPoint. Assign a scene checkpoint or set it at runtime.");
                }
                else
                {
                    issues++;
                    report.AppendLine("[ISSUE] " + prefabPath + " / " + life.name +
                        " references a checkpoint object in a prefab. Scene checkpoint references normally belong in the scene or must be assigned at runtime.");
                }

                if (startingLives == null || startingLives.intValue < 1 || startingLives.intValue > 3)
                {
                    issues++;
                    report.AppendLine("[ISSUE] " + prefabPath + " has startingLives outside 1..3.");
                }

                if (delay == null || float.IsNaN(delay.floatValue) || float.IsInfinity(delay.floatValue) || delay.floatValue < 0f)
                {
                    issues++;
                    report.AppendLine("[ISSUE] " + prefabPath + " has an invalid respawn delay.");
                }
            }
        }

        report.AppendLine();
        report.AppendLine("Player prefabs with Runtime PlayerLives: " + playerPrefabs);
        report.AppendLine("Runtime PlayerLives components: " + lifeComponents);
        if (playerPrefabs == 0)
        {
            review++;
            report.AppendLine("[REVIEW] No player prefab with the runtime respawn component was found. Scene wiring cannot be inspected from prefabs.");
        }

        report.AppendLine();
        report.AppendLine("LIMITS");
        report.AppendLine("This audit cannot verify scene checkpoint placement, checkpoint reachability, NavMesh baking, collision behavior, or respawn timing in Play Mode.");
        report.AppendLine("The Character namespace-global PlayerLives/DodgeAction system is separate; this audit checks only MysteryWorlds.Runtime.MysteryWorldsPlayerLives.");
        report.AppendLine("Issues: " + issues + " | Review items: " + review);
        report.AppendLine("Manual test: defeat the player twice and confirm checkpoint respawn with lives remaining; defeat again and confirm elimination/spectator flow.");

        string output = report.ToString();
        Debug.Log(output);
        EditorGUIUtility.systemCopyBuffer = output;
    }
}
#endif
