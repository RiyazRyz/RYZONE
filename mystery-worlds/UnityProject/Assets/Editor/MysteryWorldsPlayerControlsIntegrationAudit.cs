#if UNITY_EDITOR
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Read-only audit of Player movement, dodge, and direct-hit life component wiring.
/// Does not create or modify prefabs, scenes, clips, or controllers.
/// </summary>
public static class MysteryWorldsPlayerControlsIntegrationAudit
{
    [MenuItem("MYSTERY WORLDS/Player/Audit Controls and Life Integration")]
    public static void Run()
    {
        var report = new StringBuilder(7000);
        int scanned = 0, issues = 0, review = 0;
        report.AppendLine("MYSTERY WORLDS — PLAYER CONTROLS + LIFE INTEGRATION");
        report.AppendLine("Read-only prefab audit. No assets are modified.");
        report.AppendLine("Expected Avatar root: CharacterController + MysteryWorldsThirdPersonController + global MysteryWorldsPlayerLives + MysteryWorldsPlayerDodgeAction + optional DirectHitRespawnController.");
        report.AppendLine();

        foreach (string guid in AssetDatabase.FindAssets("t:Prefab"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;

            var movers = prefab.GetComponentsInChildren<MysteryWorldsThirdPersonController>(true);
            var lives = prefab.GetComponentsInChildren<global::MysteryWorldsPlayerLives>(true);
            var dodges = prefab.GetComponentsInChildren<MysteryWorldsPlayerDodgeAction>(true);
            if (movers.Length + lives.Length + dodges.Length == 0) continue;

            scanned++;
            report.AppendLine("Prefab: " + path);
            foreach (var mover in movers)
            {
                if (mover.GetComponent<CharacterController>() == null)
                {
                    issues++;
                    report.AppendLine("  [ISSUE] ThirdPersonController requires a same-object CharacterController.");
                }
                if (mover.GetComponent<global::MysteryWorldsPlayerLives>() == null)
                {
                    review++;
                    report.AppendLine("  [REVIEW] Movement controller is not on the same GameObject as direct-hit PlayerLives.");
                }
                SerializedObject moverSo = new SerializedObject(mover);
                CheckAssigned(moverSo, "cameraTransform", "cameraTransform", ref review, report);
                CheckAssigned(moverSo, "animator", "Animator", ref review, report);
            }

            foreach (var dodge in dodges)
            {
                var localLives = dodge.GetComponent<global::MysteryWorldsPlayerLives>();
                if (localLives == null)
                {
                    issues++;
                    report.AppendLine("  [ISSUE] DodgeAction has no same-object direct-hit PlayerLives.");
                }
                else
                {
                    SerializedObject dodgeSo = new SerializedObject(dodge);
                    SerializedProperty lifeRef = dodgeSo.FindProperty("playerLives");
                    if (lifeRef == null || lifeRef.objectReferenceValue != localLives)
                    {
                        issues++;
                        report.AppendLine("  [ISSUE] DodgeAction playerLives reference does not point to its same-object PlayerLives.");
                    }
                }

                var mover = dodge.GetComponent<MysteryWorldsThirdPersonController>();
                if (mover == null)
                {
                    review++;
                    report.AppendLine("  [REVIEW] DodgeAction has no same-object ThirdPersonController; accepted dodge will not move the Avatar.");
                }
                else if (!HasListener(new SerializedObject(dodge), "onDodgeAccepted", mover, "RequestDodge"))
                {
                    issues++;
                    report.AppendLine("  [ISSUE] onDodgeAccepted is not wired to the same-object ThirdPersonController.RequestDodge().");
                }
                else report.AppendLine("  [OK] Accepted dodge routes to RequestDodge().");
            }

            if (lives.Length > 0 && movers.Length == 0)
            {
                review++;
                report.AppendLine("  [REVIEW] PlayerLives exists but no ThirdPersonController was found in this prefab hierarchy.");
            }
            if (movers.Length > 1 || lives.Length > 1 || dodges.Length > 1)
            {
                review++;
                report.AppendLine("  [REVIEW] Multiple movement/lives/dodge components exist in this prefab hierarchy; confirm intended Avatar ownership.");
            }

            report.AppendLine("  Counts: Movement=" + movers.Length + ", CharacterLives=" + lives.Length + ", DodgeAction=" + dodges.Length);
        }

        report.AppendLine();
        report.AppendLine("Relevant prefabs scanned: " + scanned + " | Issues: " + issues + " | Review: " + review);
        if (scanned == 0)
            report.AppendLine("[REVIEW] No serialized player prefab was found. Component and Inspector wiring cannot be verified until a real Avatar prefab is added.");
        report.AppendLine("This audit cannot prove mobile touch UI bindings, imported animation quality, runtime movement, or Play Mode behavior.");
        string output = report.ToString();
        Debug.Log(output);
        EditorGUIUtility.systemCopyBuffer = output;
    }

    private static void CheckAssigned(SerializedObject so, string propertyName, string label, ref int review, StringBuilder report)
    {
        SerializedProperty property = so.FindProperty(propertyName);
        if (property == null || property.objectReferenceValue == null)
        {
            review++;
            report.AppendLine("  [REVIEW] " + label + " reference is not assigned.");
        }
    }

    private static bool HasListener(SerializedObject so, string eventName, Object expectedTarget, string expectedMethod)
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
}
#endif
