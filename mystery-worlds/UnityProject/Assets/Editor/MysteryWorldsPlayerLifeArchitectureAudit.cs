#if UNITY_EDITOR
using System.Text;
using UnityEditor;
using UnityEngine;
using MysteryWorlds.Runtime;

/// <summary>
/// Detects accidental mixing of the two distinct Level 1 player-life architectures.
/// Does not merge or modify either runtime system.
/// </summary>
public static class MysteryWorldsPlayerLifeArchitectureAudit
{
    [MenuItem("MYSTERY WORLDS/Player/Audit Player Life Architecture")]
    public static void Run()
    {
        var report = new StringBuilder(7000);
        int issues = 0;
        int review = 0;
        int scanned = 0;

        report.AppendLine("MYSTERY WORLDS — PLAYER LIFE ARCHITECTURE AUDIT");
        report.AppendLine("Read-only prefab scan. No assets are modified.");
        report.AppendLine();
        report.AppendLine("Architecture A: global MysteryWorldsPlayerLives + DodgeAction + CreatureAttackContact.");
        report.AppendLine("Architecture B: MysteryWorlds.Runtime.MysteryWorldsPlayerLives + MysteryWorldsCombatant + checkpoint respawn.");
        report.AppendLine();

        string[] guids = AssetDatabase.FindAssets("t:Prefab");
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;

            var directLives = prefab.GetComponentsInChildren<global::MysteryWorldsPlayerLives>(true);
            var runtimeLives = prefab.GetComponentsInChildren<MysteryWorlds.Runtime.MysteryWorldsPlayerLives>(true);
            var dodgeActions = prefab.GetComponentsInChildren<MysteryWorldsPlayerDodgeAction>(true);
            var attackContacts = prefab.GetComponentsInChildren<MysteryWorldsCreatureAttackContact>(true);
            if (directLives.Length + runtimeLives.Length + dodgeActions.Length + attackContacts.Length == 0)
                continue;

            scanned++;
            report.AppendLine("Prefab: " + path);

            if (directLives.Length > 0 && runtimeLives.Length > 0)
            {
                issues++;
                report.AppendLine("  [ISSUE] Both life systems are attached. One canonical player-life architecture must be selected before wiring.");
            }

            if (runtimeLives.Length > 0 && dodgeActions.Length > 0 && directLives.Length == 0)
            {
                issues++;
                report.AppendLine("  [ISSUE] DodgeAction expects the global Character PlayerLives, but only Runtime PlayerLives is present.");
            }

            if (attackContacts.Length > 0 && directLives.Length == 0 && runtimeLives.Length > 0)
            {
                issues++;
                report.AppendLine("  [ISSUE] CreatureAttackContact currently resolves only the global Character PlayerLives; Runtime PlayerLives alone will not receive these contact hits.");
            }
            else if (attackContacts.Length > 0 && directLives.Length == 0)
            {
                review++;
                report.AppendLine("  [REVIEW] AttackContact exists without the global Character PlayerLives component.");
            }

            if (directLives.Length > 0 && runtimeLives.Length == 0)
                report.AppendLine("  [OK] Contact/dodge-compatible Character life system found; checkpoint respawn is not supplied by this component.");

            if (runtimeLives.Length > 0 && directLives.Length == 0 && attackContacts.Length == 0)
                report.AppendLine("  [OK] Runtime health/respawn system found; confirm its damage source and dodge design separately.");

            report.AppendLine("  Components: CharacterLives=" + directLives.Length +
                ", RuntimeLives=" + runtimeLives.Length +
                ", DodgeAction=" + dodgeActions.Length +
                ", CreatureAttackContact=" + attackContacts.Length);
        }

        report.AppendLine();
        report.AppendLine("Relevant prefabs scanned: " + scanned);
        if (scanned == 0)
        {
            review++;
            report.AppendLine("[REVIEW] No serialized prefabs using either life system or related combat components were found.");
        }

        report.AppendLine();
        report.AppendLine("RECOMMENDATION");
        report.AppendLine("Do not attach both life components to one Avatar. The two systems have different semantics: direct hit consumes one life and emits recovery events; Runtime PlayerLives tracks Combatant health reaching zero, then respawns at a checkpoint.");
        report.AppendLine("A bridge/adapter is intentionally not generated until the actual player prefab and intended damage/respawn rules are confirmed.");
        report.AppendLine("Issues: " + issues + " | Review items: " + review);
        report.AppendLine("This audit cannot verify scene-only wiring, runtime collision paths, or Play Mode behavior.");

        string output = report.ToString();
        Debug.Log(output);
        EditorGUIUtility.systemCopyBuffer = output;
    }
}
#endif
