#if UNITY_EDITOR
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using MysteryWorlds.Runtime;

/// <summary>
/// Read-only audit for Level 1 player-life architecture and direct-hit recovery wiring.
/// Never modifies prefabs, scenes, or runtime assets.
/// </summary>
public static class MysteryWorldsPlayerLifeArchitectureAudit
{
    [MenuItem("MYSTERY WORLDS/Player/Audit Player Life Architecture")]
    public static void Run()
    {
        var report = new StringBuilder(9000);
        int issues = 0, review = 0, scanned = 0, directLifePrefabs = 0;
        report.AppendLine("MYSTERY WORLDS — PLAYER LIFE ARCHITECTURE AUDIT");
        report.AppendLine("Read-only scan of serialized prefabs. No assets are modified.");
        report.AppendLine("Canonical Level 1 path: global MysteryWorldsPlayerLives (3 direct-hit lives) + DodgeAction + CreatureAttackContact + optional DirectHitRespawnController.");
        report.AppendLine("The separate MysteryWorlds.Runtime.MysteryWorldsPlayerLives health-based system must not be attached to the same Avatar.");
        report.AppendLine();

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;

            var direct = prefab.GetComponentsInChildren<global::MysteryWorldsPlayerLives>(true);
            var runtime = prefab.GetComponentsInChildren<MysteryWorlds.Runtime.MysteryWorldsPlayerLives>(true);
            var dodge = prefab.GetComponentsInChildren<MysteryWorldsPlayerDodgeAction>(true);
            var contacts = prefab.GetComponentsInChildren<MysteryWorldsCreatureAttackContact>(true);
            var bridges = prefab.GetComponentsInChildren<MysteryWorldsDirectHitRespawnController>(true);
            if (direct.Length + runtime.Length + dodge.Length + contacts.Length + bridges.Length == 0) continue;

            scanned++;
            report.AppendLine("Prefab: " + path);
            if (direct.Length > 0) directLifePrefabs++;

            if (direct.Length > 0 && runtime.Length > 0)
            {
                issues++;
                report.AppendLine("  [ISSUE] Both life architectures are present in this prefab hierarchy.");
            }
            if (runtime.Length > 0 && dodge.Length > 0 && direct.Length == 0)
            {
                issues++;
                report.AppendLine("  [ISSUE] DodgeAction requires global Character PlayerLives, not Runtime PlayerLives.");
            }
            if (contacts.Length > 0 && direct.Length == 0)
            {
                issues++;
                report.AppendLine("  [ISSUE] CreatureAttackContact has no global Character PlayerLives target in this prefab hierarchy.");
            }

            foreach (var life in direct)
            {
                var bridge = life.GetComponent<MysteryWorldsDirectHitRespawnController>();
                if (bridge == null)
                {
                    review++;
                    report.AppendLine("  [REVIEW] Direct-hit PlayerLives has no same-object DirectHitRespawnController; recovery/all-lives handling is not bridged.");
                    continue;
                }

                var so = new SerializedObject(life);
                bool recovery = HasPersistentListener(so, "onPlayerNeedsRecovery", bridge, "HandleRecoveryRequested");
                bool exhausted = HasPersistentListener(so, "onPlayerAllLivesUsed", bridge, "HandleAllLivesUsed");
                if (!recovery)
                {
                    issues++;
                    report.AppendLine("  [ISSUE] onPlayerNeedsRecovery is not persistently wired to this Avatar's HandleRecoveryRequested().");
                }
                else report.AppendLine("  [OK] Recovery event targets HandleRecoveryRequested().");

                if (!exhausted)
                {
                    issues++;
                    report.AppendLine("  [ISSUE] onPlayerAllLivesUsed is not persistently wired to this Avatar's HandleAllLivesUsed().");
                }
                else report.AppendLine("  [OK] All-lives-used event targets HandleAllLivesUsed().");

                var bridgeSo = new SerializedObject(bridge);
                CheckReference(bridgeSo, "movementController", "movement controller", ref issues, report);
                CheckReference(bridgeSo, "respawnPoint", "respawn point", ref review, report);
                CheckReference(bridgeSo, "combatant", "combatant health reset", ref review, report);
            }

            foreach (var action in dodge)
            {
                if (action.GetComponent<global::MysteryWorldsPlayerLives>() == null)
                {
                    issues++;
                    report.AppendLine("  [ISSUE] DodgeAction is not on the same GameObject as global PlayerLives.");
                }
            }
            report.AppendLine("  Counts: CharacterLives=" + direct.Length + ", RuntimeLives=" + runtime.Length +
                ", DodgeAction=" + dodge.Length + ", AttackContact=" + contacts.Length + ", RespawnBridge=" + bridges.Length);
        }

        report.AppendLine();
        report.AppendLine("Relevant prefabs scanned: " + scanned + " | Direct-life prefabs: " + directLifePrefabs);
        if (scanned == 0)
        {
            review++;
            report.AppendLine("[REVIEW] No serialized prefabs using these player-life/combat components were found. Actual Avatar Inspector wiring cannot currently be verified.");
        }
        report.AppendLine("Issues: " + issues + " | Review items: " + review);
        report.AppendLine("This audit does not validate scenes, runtime hit routing, NavMesh, animation, or Play Mode behavior.");
        string output = report.ToString();
        Debug.Log(output);
        EditorGUIUtility.systemCopyBuffer = output;
    }

    private static bool HasPersistentListener(SerializedObject so, string eventName, Object expectedTarget, string expectedMethod)
    {
        SerializedProperty calls = so.FindProperty(eventName + ".m_PersistentCalls.m_Calls");
        if (calls == null) return false;
        for (int i = 0; i < calls.arraySize; i++)
        {
            SerializedProperty call = calls.GetArrayElementAtIndex(i);
            Object target = call.FindPropertyRelative("m_Target")?.objectReferenceValue;
            string method = call.FindPropertyRelative("m_MethodName")?.stringValue;
            int state = call.FindPropertyRelative("m_CallState")?.intValue ?? 0;
            if (target == expectedTarget && method == expectedMethod && state != (int)UnityEventCallState.Off)
                return true;
        }
        return false;
    }

    private static void CheckReference(SerializedObject so, string propertyName, string label, ref int counter, StringBuilder report)
    {
        SerializedProperty property = so.FindProperty(propertyName);
        if (property == null || property.objectReferenceValue == null)
        {
            counter++;
            report.AppendLine("  [REVIEW] Optional " + label + " reference is not assigned.");
        }
    }
}
#endif
