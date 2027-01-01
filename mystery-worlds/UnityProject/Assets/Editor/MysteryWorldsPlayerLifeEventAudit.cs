#if UNITY_EDITOR
using System;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Read-only source/API and prefab-presence audit for the local three-life and dodge systems.
/// It does not claim that UnityEvent listeners are wired in scenes unless serialized assets exist.
/// </summary>
public static class MysteryWorldsPlayerLifeEventAudit
{
    private const BindingFlags InstanceMembers = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    [MenuItem("MYSTERY WORLDS/Player/Audit Life and Dodge Event Wiring")]
    public static void Run()
    {
        var report = new StringBuilder(6000);
        int issues = 0;
        int review = 0;

        report.AppendLine("MYSTERY WORLDS — PLAYER LIFE / DODGE EVENT AUDIT");
        report.AppendLine("Read-only source/API and serialized prefab scan.");
        report.AppendLine();

        Type livesType = typeof(global::MysteryWorldsPlayerLives);
        Type dodgeType = typeof(global::MysteryWorldsPlayerDodgeAction);

        issues += CheckField(report, livesType, "onLivesChanged", typeof(global::MysteryWorldsPlayerLives.LivesChangedEvent));
        issues += CheckField(report, livesType, "onPlayerNeedsRecovery", typeof(UnityEngine.Events.UnityEvent));
        issues += CheckField(report, livesType, "onPlayerAllLivesUsed", typeof(UnityEngine.Events.UnityEvent));
        issues += CheckMethod(report, livesType, "RegisterAcceptedHit", typeof(bool));
        issues += CheckMethod(report, livesType, "RestoreOneLife", typeof(bool));
        issues += CheckMethod(report, livesType, "RestoreAllLives", typeof(void));
        issues += CheckField(report, dodgeType, "playerLives", livesType);
        issues += CheckMethod(report, dodgeType, "TryDodge", typeof(bool));

        report.AppendLine();
        report.AppendLine("=== SERIALIZED PREFAB SCAN ===");
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
        int playerPrefabs = 0;
        int livesComponents = 0;
        int dodgeComponents = 0;
        int missingLivesOnDodge = 0;
        int missingDodgeLives = 0;

        foreach (string guid in prefabGuids)
        {
            string prefabPath = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null) continue;

            var lives = prefab.GetComponentsInChildren<global::MysteryWorldsPlayerLives>(true);
            var dodges = prefab.GetComponentsInChildren<global::MysteryWorldsPlayerDodgeAction>(true);
            if (lives.Length == 0 && dodges.Length == 0) continue;

            playerPrefabs++;
            livesComponents += lives.Length;
            dodgeComponents += dodges.Length;
            foreach (var dodge in dodges)
            {
                SerializedObject so = new SerializedObject(dodge);
                SerializedProperty property = so.FindProperty("playerLives");
                if (property == null || property.objectReferenceValue == null)
                {
                    missingLivesOnDodge++;
                    report.AppendLine("[ISSUE] " + prefabPath + " / " + dodge.name +
                        " has no playerLives reference.");
                }
            }

            if (dodges.Length > 0 && lives.Length == 0)
            {
                missingDodgeLives++;
                report.AppendLine("[ISSUE] " + prefabPath +
                    " contains DodgeAction but no Character PlayerLives component.");
            }
        }

        report.AppendLine("Player-related prefabs found: " + playerPrefabs);
        report.AppendLine("Character PlayerLives components: " + livesComponents);
        report.AppendLine("DodgeAction components: " + dodgeComponents);
        report.AppendLine("Dodge components missing PlayerLives reference: " + missingLivesOnDodge);
        report.AppendLine("Dodge prefabs without PlayerLives: " + missingDodgeLives);

        if (playerPrefabs == 0)
        {
            review++;
            report.AppendLine("[REVIEW] No serialized player prefab containing the Character life/dodge components was found.");
        }

        report.AppendLine();
        report.AppendLine("=== EVENT WIRING LIMITS ===");
        report.AppendLine("The Character PlayerLives API exposes life-changed, recovery-needed, and all-lives-used events.");
        report.AppendLine("This audit does not inspect UnityEvent target/method listeners in scenes or prove HUD, recovery, or defeat presentation wiring.");
        report.AppendLine("The separate MysteryWorlds.Runtime.MysteryWorldsPlayerLives is a respawn/checkpoint system and is not the same component as the local dodge/life API.");
        report.AppendLine("Issues: " + issues + " | Review items: " + review);
        report.AppendLine("Manual next step: add the player prefab and scene, then wire HUD/recovery/defeat listeners and run Play Mode tests.");

        string output = report.ToString();
        Debug.Log(output);
        EditorGUIUtility.systemCopyBuffer = output;
    }

    private static int CheckField(StringBuilder report, Type type, string name, Type expectedType)
    {
        FieldInfo field = type.GetField(name, InstanceMembers);
        if (field == null || !expectedType.IsAssignableFrom(field.FieldType))
        {
            report.AppendLine("[ISSUE] " + type.Name + "." + name + " missing or has unexpected type.");
            return 1;
        }
        report.AppendLine("[OK] " + type.Name + "." + name + " exists.");
        return 0;
    }

    private static int CheckMethod(StringBuilder report, Type type, string name, Type returnType)
    {
        MethodInfo method = type.GetMethod(name, InstanceMembers);
        if (method == null || method.ReturnType != returnType)
        {
            report.AppendLine("[ISSUE] " + type.Name + "." + name + " missing or has unexpected return type.");
            return 1;
        }
        report.AppendLine("[OK] " + type.Name + "." + name + " exists.");
        return 0;
    }
}
#endif
