#if UNITY_EDITOR
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Read-only prefab audit for Level 1 creature NavMesh and attack-contact wiring.
/// It cannot prove that a baked NavMesh exists or that runtime movement works.
/// </summary>
public static class MysteryWorldsLevel1NavMeshCombatAudit
{
    private const string ArtRoot = "Assets/MysteryWorlds/Art/Characters";

    private static readonly string[] CreatureFolders =
    {
        "ThornmawBoar", "MirefangCrocodile", "CanopyProwler", "VenomcrestSerpent",
        "StonehideBear", "WebveilSpider", "EmberclawScorpion", "MistfangWolf",
        "CliffstormEagle", "RootbreakerRam", "DeepwaterGuardian", "NightglassPanther",
        "IronbackMonitor", "RockTitan"
    };

    [MenuItem("MYSTERY WORLDS/Creatures/Audit NavMesh and Combat Wiring")]
    public static void Run()
    {
        var report = new StringBuilder(12000);
        int prefabCount = 0, aiCount = 0, missingAgent = 0, badAgentValues = 0;
        int missingAttackCollider = 0, nonTriggerCollider = 0, missingContactHandler = 0, invalidContactCooldown = 0, missingAnimator = 0;
        int missingFolder = 0, noAiPrefab = 0;

        report.AppendLine("MYSTERY WORLDS — LEVEL 1 / NAVMESH + COMBAT WIRING");
        report.AppendLine("Read-only prefab audit. No assets or settings are modified.");
        report.AppendLine("A prefab audit cannot validate baked NavMesh coverage or runtime behaviour.");
        report.AppendLine();

        foreach (string folder in CreatureFolders)
        {
            string root = ArtRoot + "/" + folder;
            report.AppendLine("=== " + folder + " ===");
            if (!AssetDatabase.IsValidFolder(root))
            {
                missingFolder++;
                report.AppendLine("[MISSING] Art folder: " + root);
                report.AppendLine();
                continue;
            }

            string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { root });
            int folderAiCount = 0;
            foreach (string guid in guids)
            {
                string prefabPath = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab == null) continue;
                prefabCount++;

                var controllers = prefab.GetComponentsInChildren<MysteryWorldsCreatureAiController>(true);
                if (controllers.Length == 0)
                {
                    noAiPrefab++;
                    continue;
                }

                foreach (var ai in controllers)
                {
                    aiCount++;
                    folderAiCount++;
                    string prefix = prefabPath + " / " + ai.name + ": ";
                    NavMeshAgent agent = ai.GetComponent<NavMeshAgent>();
                    if (agent == null)
                    {
                        missingAgent++;
                        report.AppendLine("[ISSUE] " + prefix + "missing same-object NavMeshAgent.");
                    }
                    else
                    {
                        bool valid = IsFinitePositive(agent.speed) &&
                                     IsFinitePositive(agent.acceleration) &&
                                     IsFinitePositive(agent.angularSpeed) &&
                                     IsFiniteNonNegative(agent.stoppingDistance) &&
                                     IsFinitePositive(agent.radius) &&
                                     IsFinitePositive(agent.height) &&
                                     IsFinite(agent.baseOffset);
                        if (!valid)
                        {
                            badAgentValues++;
                            report.AppendLine("[ISSUE] " + prefix +
                                "NavMeshAgent has non-finite or out-of-range movement/dimension values.");
                        }
                        report.AppendLine("NavMesh: speed=" + agent.speed +
                            ", acceleration=" + agent.acceleration +
                            ", angularSpeed=" + agent.angularSpeed +
                            ", stoppingDistance=" + agent.stoppingDistance +
                            ", radius=" + agent.radius + ", height=" + agent.height +
                            ", enabled=" + agent.enabled);
                    }

                    SerializedObject serializedAi = new SerializedObject(ai);
                    SerializedProperty contactProperty = serializedAi.FindProperty("attackContactTrigger");
                    Collider contact = contactProperty != null
                        ? contactProperty.objectReferenceValue as Collider : null;
                    if (contact == null)
                    {
                        missingAttackCollider++;
                        report.AppendLine("[ISSUE] " + prefix + "attackContactTrigger is not assigned.");
                    }
                    else
                    {
                        if (!contact.isTrigger)
                        {
                            nonTriggerCollider++;
                            report.AppendLine("[ISSUE] " + prefix + "attackContactTrigger must have Is Trigger enabled.");
                        }

                        // The contact handler's documented setup is to live on the trigger object itself.
                        MysteryWorldsCreatureAttackContact handler =
                            contact.GetComponent<MysteryWorldsCreatureAttackContact>();
                        if (handler == null)
                        {
                            missingContactHandler++;
                            report.AppendLine("[ISSUE] " + prefix +
                                "assigned attack trigger has no same-object MysteryWorldsCreatureAttackContact component.");
                        }
                        else
                        {
                            SerializedObject serializedHandler = new SerializedObject(handler);
                            SerializedProperty cooldown = serializedHandler.FindProperty("hitCooldownSeconds");
                            if (cooldown == null || !IsFinitePositive(cooldown.floatValue) ||
                                cooldown.floatValue < 0.1f)
                            {
                                invalidContactCooldown++;
                                report.AppendLine("[ISSUE] " + prefix +
                                    "attack contact hit cooldown is missing or below its 0.1s safe minimum.");
                            }
                        }

                        Vector3 boundsSize = contact.bounds.size;
                        if (!IsFinitePositive(boundsSize.x) || !IsFinitePositive(boundsSize.y) ||
                            !IsFinitePositive(boundsSize.z))
                            report.AppendLine("[REVIEW] " + prefix +
                                "attack trigger has zero/invalid world bounds; inspect collider geometry and prefab scale.");
                    }

                    SerializedProperty animatorProperty = serializedAi.FindProperty("animator");
                    Animator animator = animatorProperty != null
                        ? animatorProperty.objectReferenceValue as Animator : null;
                    if (animator == null)
                    {
                        missingAnimator++;
                        report.AppendLine("[REVIEW] " + prefix + "Animator reference is not assigned.");
                    }
                }
            }

            report.AppendLine("Prefabs scanned: " + guids.Length +
                " | AI controllers found: " + folderAiCount);
            report.AppendLine();
        }

        report.AppendLine("=== SUMMARY ===");
        report.AppendLine("Prefab assets scanned: " + prefabCount);
        report.AppendLine("AI controllers checked: " + aiCount);
        report.AppendLine("Missing same-object NavMeshAgent: " + missingAgent);
        report.AppendLine("Invalid NavMeshAgent values: " + badAgentValues);
        report.AppendLine("Missing attack trigger reference: " + missingAttackCollider);
        report.AppendLine("Attack colliders not marked Is Trigger: " + nonTriggerCollider);\n        report.AppendLine("Attack triggers missing same-object contact handler: " + missingContactHandler);\n        report.AppendLine("Invalid attack contact cooldowns: " + invalidContactCooldown);
        report.AppendLine("Missing Animator reference (review): " + missingAnimator);
        report.AppendLine("Missing creature folders: " + missingFolder);
        report.AppendLine("Prefabs with no AI controller: " + noAiPrefab);
        report.AppendLine("Next manual checks: bake NavMesh, verify each spawn position is on it, then test pursuit/return/attack in Play Mode.");

        string output = report.ToString();
        Debug.Log(output);
        EditorGUIUtility.systemCopyBuffer = output;
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

    private static bool IsFinitePositive(float value)
    {
        return IsFinite(value) && value > 0f;
    }

    private static bool IsFiniteNonNegative(float value)
    {
        return IsFinite(value) && value >= 0f;
    }
}
#endif
