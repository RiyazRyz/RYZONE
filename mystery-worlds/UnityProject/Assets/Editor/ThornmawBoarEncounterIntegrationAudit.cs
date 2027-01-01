#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Read-only structural audit of Thornmaw Boar AI/combat wiring on the real prefab.
/// It does not create assets, alter prefab values, bake a NavMesh, or certify gameplay.
/// </summary>
public static class ThornmawBoarEncounterIntegrationAudit
{
    private const string ExpectedId = "thornmaw-boar";
    private const string PrefabPath =
        "Assets/MysteryWorlds/Art/Characters/ThornmawBoar/Prefabs/PF_ThornmawBoar.prefab";

    private static readonly string[] RequiredClips =
    {
        "TB_Idle", "TB_Walk", "TB_Run", "TB_Charge", "TB_Attack",
        "TB_Hit", "TB_Retreat", "TB_Turn_L", "TB_Turn_R", "TB_Stagger"
    };

    [MenuItem("MYSTERY WORLDS/Creatures/Run Thornmaw Boar Encounter Integration Audit")]
    public static void Run()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null)
        {
            Debug.LogWarning("THORNMAW ENCOUNTER INTEGRATION AUDIT\\nReal prefab not found: " + PrefabPath);
            return;
        }

        var errors = new List<string>();
        var reviews = new List<string>();

        MysteryWorldsCreatureAiController[] controllers =
            prefab.GetComponentsInChildren<MysteryWorldsCreatureAiController>(true);
        MysteryWorldsCreatureCombatant[] combatants =
            prefab.GetComponentsInChildren<MysteryWorldsCreatureCombatant>(true);
        NavMeshAgent[] agents = prefab.GetComponentsInChildren<NavMeshAgent>(true);
        MysteryWorldsCreatureAttackContact[] contacts =
            prefab.GetComponentsInChildren<MysteryWorldsCreatureAttackContact>(true);

        if (controllers.Length != 1)
            errors.Add("Expected exactly one MysteryWorldsCreatureAiController; found " + controllers.Length + ".");
        if (combatants.Length != 1)
            errors.Add("Expected exactly one MysteryWorldsCreatureCombatant; found " + combatants.Length + ".");
        if (agents.Length != 1)
            errors.Add("Expected exactly one NavMeshAgent; found " + agents.Length + ".");
        if (contacts.Length != 1)
            errors.Add("Expected exactly one MysteryWorldsCreatureAttackContact; found " + contacts.Length + ".");

        if (controllers.Length == 1 && combatants.Length == 1)
        {
            if (controllers[0].gameObject != combatants[0].gameObject)
                errors.Add("AI controller and combatant must be on the same root GameObject.");
            string aiId = ReadString(controllers[0], "creatureId");
            string combatantId = ReadString(combatants[0], "creatureId");
            if (aiId != ExpectedId)
                errors.Add("AI creatureId must equal '" + ExpectedId + "'; found '" + aiId + "'.");
            if (combatantId != ExpectedId)
                errors.Add("Combatant creatureId must equal '" + ExpectedId + "'; found '" + combatantId + "'.");
        }

        if (controllers.Length == 1)
        {
            MysteryWorldsCreatureAiController controller = controllers[0];
            SerializedObject serialized = new SerializedObject(controller);
            MysteryWorldsCreatureAiProfile profile =
                serialized.FindProperty("aiProfile")?.objectReferenceValue as MysteryWorldsCreatureAiProfile;
            if (profile == null)
                errors.Add("AI controller has no assigned creature-specific AI profile.");
            else if (!profile.IsValidFor(ExpectedId))
                errors.Add("Assigned AI profile is invalid or its creatureId does not match '" + ExpectedId + "'.");

            Collider attackTrigger = serialized.FindProperty("attackContactTrigger")?.objectReferenceValue as Collider;
            if (attackTrigger == null)
                errors.Add("AI controller has no attackContactTrigger reference.");
            else
            {
                if (!attackTrigger.isTrigger)
                    errors.Add("Assigned attack contact collider is not marked as a trigger.");
                MysteryWorldsCreatureAttackContact contact =
                    attackTrigger.GetComponent<MysteryWorldsCreatureAttackContact>();
                if (contact == null)
                    errors.Add("Assigned attack trigger has no MysteryWorldsCreatureAttackContact component.");
                if (contacts.Length == 1 && contacts[0].gameObject != attackTrigger.gameObject)
                    errors.Add("The sole attack-contact component is not on the collider assigned to the AI.");
            }

            Animator assignedAnimator =
                serialized.FindProperty("animator")?.objectReferenceValue as Animator;
            if (assignedAnimator == null)
                errors.Add("AI controller has no assigned Animator reference.");
            else
            {
                if (assignedAnimator.runtimeAnimatorController == null)
                    errors.Add("Assigned creature Animator has no RuntimeAnimatorController.");
                else
                {
                    string[] clipNames = assignedAnimator.runtimeAnimatorController.animationClips
                        .Where(clip => clip != null).Select(clip => clip.name).Distinct().ToArray();
                    foreach (string clip in RequiredClips)
                        if (!clipNames.Contains(clip))
                            errors.Add("Animator Controller is missing required clip '" + clip + "'.");
                    reviews.Add("Animator clips found: " + clipNames.Length + ".");
                }

                bool hasMoving = assignedAnimator.parameters.Any(p =>
                    p.name == "IsMoving" && p.type == AnimatorControllerParameterType.Bool);
                bool hasSpeed = assignedAnimator.parameters.Any(p =>
                    p.name == "Speed" && p.type == AnimatorControllerParameterType.Float);
                bool hasAttack = assignedAnimator.parameters.Any(p =>
                    p.name == "Attack" && p.type == AnimatorControllerParameterType.Trigger);
                if (!hasMoving) errors.Add("Animator is missing bool parameter 'IsMoving'.");
                if (!hasSpeed) errors.Add("Animator is missing float parameter 'Speed'.");
                if (!hasAttack) errors.Add("Animator is missing trigger parameter 'Attack'.");
            }
        }

        if (agents.Length == 1 && controllers.Length == 1 &&
            agents[0].gameObject != controllers[0].gameObject)
            errors.Add("NavMeshAgent must be on the AI controller root GameObject.");

        if (contacts.Length == 1)
        {
            Collider contactCollider = contacts[0].GetComponent<Collider>();
            if (contactCollider == null)
                errors.Add("Attack-contact component has no Collider on the same GameObject.");
            else if (!contactCollider.isTrigger)
                errors.Add("Attack-contact Collider must have Is Trigger enabled.");
        }

        reviews.Add("Avatar target is a scene/runtime reference and must be assigned by encounter setup.");
        reviews.Add("A baked, walkable NavMesh and valid spawn position must be verified in the actual scene.");
        reviews.Add("Attack timing, animation-event placement, hitbox shape, and contact fairness require Play Mode review.");
        reviews.Add("This audit is structural only; it does not judge creature appearance or Android performance.");

        var lines = new List<string>
        {
            "THORNMAW BOAR ENCOUNTER INTEGRATION AUDIT",
            "Prefab: " + PrefabPath,
            "AI controllers: " + controllers.Length,
            "Combatants: " + combatants.Length,
            "NavMesh agents: " + agents.Length,
            "Attack contacts: " + contacts.Length,
            errors.Count == 0 ? "[STRUCTURAL CHECKS PASSED]" : "[FAILED] " + errors.Count + " blocking issue(s)."
        };
        lines.AddRange(errors.Select(e => "ERROR: " + e));
        lines.AddRange(reviews.Select(r => "REVIEW: " + r));
        string report = string.Join("\\n", lines);
        if (errors.Count == 0) Debug.Log(report);
        else Debug.LogWarning(report);
    }

    private static string ReadString(Object target, string propertyName)
    {
        var serialized = new SerializedObject(target);
        SerializedProperty property = serialized.FindProperty(propertyName);
        return property == null ? string.Empty : property.stringValue;
    }
}
#endif
