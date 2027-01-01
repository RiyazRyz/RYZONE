#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Animation-intake audit for the 14 Level 1 creatures.
/// Does not create clips, change import settings, or certify motion quality.
/// Creature rigs are expected to use Generic import, not Humanoid retargeting.
/// </summary>
public static class MysteryWorldsLevel1CreatureAnimationAudit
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

    private const string ArtRoot = "Assets/MysteryWorlds/Art/Characters";
    private static readonly string[] RequiredClipNames =
    {
        "Idle", "Walk", "Run", "Charge", "Attack",
        "Hit", "Retreat", "Turn_L", "Turn_R", "Stagger"
    };

    [MenuItem("MYSTERY WORLDS/Creatures/Run All 14 Creature Animation Audits")]
    public static void Run()
    {
        var report = new StringBuilder(10000);
        int missingFolders = 0;
        int missingModels = 0;
        int nonGenericModels = 0;
        int missingControllers = 0;
        int insufficientClipSets = 0;
        int invalidClips = 0;
        int missingAnimators = 0;
        int missingMovementParameters = 0;
        int missingAttackParameters = 0;
        int prefabsWithoutAi = 0;
        int aiWithoutMatchingCombatant = 0;
        int aiWithMatchingCombatant = 0;
        int aiWithMissingAttackTrigger = 0;
        int aiWithInvalidAttackTrigger = 0;
        int aiWithMissingAttackContactComponent = 0;
        int aiWithMissingAnimatorReference = 0;
        int aiUsingAnimationEvents = 0;
        int animationEventModeWithoutCompletePair = 0;
        int creaturesWithOpenContactEvents = 0;
        int creaturesWithCloseContactEvents = 0;
        int invalidAttackEventPairs = 0;

        report.AppendLine("MYSTERY WORLDS — LEVEL 1 / CREATURE ANIMATION INTAKE");
        report.AppendLine("Expected import type: Generic (creature-specific rigs; no Humanoid assumption).");
        report.AppendLine("Evidence-only report. No files or import settings are modified.");
        report.AppendLine();

        foreach (CreatureSpec creature in Creatures)
        {
            string root = ArtRoot + "/" + creature.Folder;
            report.AppendLine("=== " + creature.Id + " ===");
            if (!AssetDatabase.IsValidFolder(root))
            {
                missingFolders++;
                report.AppendLine("[MISSING] " + root);
                report.AppendLine();
                continue;
            }

            string[] modelGuids = AssetDatabase.FindAssets("t:Model", new[] { root });
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { root });
            if (modelGuids.Length == 0) missingModels++;

            int genericCount = 0;
            int importedModelCount = 0;
            var clipNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var controllerClipNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int clipCount = 0;
            int loopingClips = 0;
            int invalidClipCount = 0;
            int openContactAnimationEvents = 0;
            int closeContactAnimationEvents = 0;
            int invalidClipAttackEventPairs = 0;

            foreach (string guid in modelGuids)
            {
                string modelPath = AssetDatabase.GUIDToAssetPath(guid);
                ModelImporter importer = AssetImporter.GetAtPath(modelPath) as ModelImporter;
                if (importer != null)
                {
                    importedModelCount++;
                    if (importer.animationType == ModelImporterAnimationType.Generic)
                        genericCount++;
                    else
                        report.AppendLine("[REVIEW] " + modelPath + " import type is " +
                                          importer.animationType + "; creature rigs should be Generic.");
                }

                UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(modelPath);
                foreach (AnimationClip clip in assets.OfType<AnimationClip>())
                {
                    if (clip == null || clip.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase))
                        continue;
                    if (!clipNames.Add(clip.name)) continue;
                    clipCount++;
                    if (clip.length <= 0f || float.IsNaN(clip.length) || float.IsInfinity(clip.length))
                    {
                        invalidClipCount++;
                        report.AppendLine("[ISSUE] Invalid clip duration: " + clip.name);
                    }
                    if (clip.isLooping) loopingClips++;
                    AnimationEvent[] clipEvents = AnimationUtility.GetAnimationEvents(clip);
                    AnimationEvent[] openEvents = clipEvents
                        .Where(animationEvent => animationEvent.functionName == "OpenAttackContactFromAnimation")
                        .ToArray();
                    AnimationEvent[] closeEvents = clipEvents
                        .Where(animationEvent => animationEvent.functionName == "CloseAttackContactFromAnimation")
                        .ToArray();
                    openContactAnimationEvents += openEvents.Length;
                    closeContactAnimationEvents += closeEvents.Length;
                    if (openEvents.Length > 0 || closeEvents.Length > 0)
                    {
                        bool validPair = openEvents.Length == 1 && closeEvents.Length == 1 &&
                            !float.IsNaN(openEvents[0].time) && !float.IsInfinity(openEvents[0].time) &&
                            !float.IsNaN(closeEvents[0].time) && !float.IsInfinity(closeEvents[0].time) &&
                            openEvents[0].time >= 0f && closeEvents[0].time <= clip.length &&
                            openEvents[0].time < closeEvents[0].time;
                        if (!validPair)
                        {
                            invalidClipAttackEventPairs++;
                            report.AppendLine("[ISSUE] " + clip.name +
                                " must contain exactly one finite OPEN event before one finite CLOSE event, both within clip duration.");
                        }
                    }
                    report.AppendLine("Clip: " + clip.name + " | seconds=" +
                                      clip.length.ToString("0.00") + " | looping=" + clip.isLooping);
                }
            }

            if (openContactAnimationEvents > 0) creaturesWithOpenContactEvents++;
            if (closeContactAnimationEvents > 0) creaturesWithCloseContactEvents++;
            invalidAttackEventPairs += invalidClipAttackEventPairs;

            int prefabAnimatorCount = 0;
            int prefabAiCount = 0;
            int prefabMatchingAiCombatantCount = 0;
            int prefabAiMismatchCount = 0;
            int prefabMissingAttackTriggerCount = 0;
            int prefabInvalidAttackTriggerCount = 0;
            int prefabMissingAttackContactComponentCount = 0;
            int prefabMissingAnimatorReferenceCount = 0;
            int prefabAnimationEventModeCount = 0;
            int prefabAnimationEventModeWithoutPairCount = 0;
            int assignedControllerCount = 0;
            int controllerClipCount = 0;
            int rootMotionEnabledCount = 0;
            int animatorsWithMovementParameters = 0;
            int animatorsWithAttackParameter = 0;
            foreach (string guid in prefabGuids)
            {
                string prefabPath = AssetDatabase.GUIDToAssetPath(guid);
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab == null) continue;

                MysteryWorldsCreatureCombatant[] combatants =
                    prefab.GetComponentsInChildren<MysteryWorldsCreatureCombatant>(true);
                MysteryWorldsCreatureAiController[] aiControllers =
                    prefab.GetComponentsInChildren<MysteryWorldsCreatureAiController>(true);
                prefabAiCount += aiControllers.Length;
                foreach (MysteryWorldsCreatureAiController ai in aiControllers)
                {
                    // Runtime AI uses GetComponent on its own GameObject, so a child-only
                    // Combatant must not be counted as a valid wiring match.
                    MysteryWorldsCreatureCombatant sameObjectCombatant =
                        ai.GetComponent<MysteryWorldsCreatureCombatant>();
                    bool matchingCombatant = sameObjectCombatant != null &&
                        sameObjectCombatant.CreatureId == creature.Id;
                    if (matchingCombatant)
                        prefabMatchingAiCombatantCount++;
                    else
                    {
                        prefabAiMismatchCount++;
                        report.AppendLine("[ISSUE] " + prefab.name + "/" + ai.name +
                            " lacks a same-GameObject CreatureCombatant with ID '" + creature.Id + "'.");
                    }

                    SerializedObject serializedAi = new SerializedObject(ai);
                    SerializedProperty triggerProperty = serializedAi.FindProperty("attackContactTrigger");
                    Collider attackTrigger = triggerProperty != null
                        ? triggerProperty.objectReferenceValue as Collider
                        : null;
                    if (attackTrigger == null)
                    {
                        prefabMissingAttackTriggerCount++;
                        report.AppendLine("[ISSUE] " + prefab.name + "/" + ai.name +
                            " has no assigned attackContactTrigger.");
                    }
                    else
                    {
                        if (!attackTrigger.isTrigger)
                        {
                            prefabInvalidAttackTriggerCount++;
                            report.AppendLine("[ISSUE] " + prefab.name + "/" + ai.name +
                                " attackContactTrigger is not marked Is Trigger.");
                        }
                        if (attackTrigger.GetComponent<MysteryWorldsCreatureAttackContact>() == null)
                        {
                            prefabMissingAttackContactComponentCount++;
                            report.AppendLine("[ISSUE] " + prefab.name + "/" + ai.name +
                                " attackContactTrigger has no MysteryWorldsCreatureAttackContact component on the same GameObject.");
                        }
                    }

                    SerializedProperty animatorProperty = serializedAi.FindProperty("animator");
                    Animator assignedAnimator = animatorProperty != null
                        ? animatorProperty.objectReferenceValue as Animator
                        : null;
                    if (assignedAnimator == null)
                    {
                        prefabMissingAnimatorReferenceCount++;
                        report.AppendLine("[REVIEW] " + prefab.name + "/" + ai.name +
                            " has no Animator reference assigned directly on its AI controller.");
                    }

                    SerializedProperty eventModeProperty =
                        serializedAi.FindProperty("useAnimationEventsForAttackContact");
                    bool usesAnimationEvents = eventModeProperty != null && eventModeProperty.boolValue;
                    if (usesAnimationEvents)
                    {
                        prefabAnimationEventModeCount++;
                        if (openContactAnimationEvents == 0 || closeContactAnimationEvents == 0)
                        {
                            prefabAnimationEventModeWithoutPairCount++;
                            report.AppendLine("[ISSUE] " + prefab.name + "/" + ai.name +
                                " enables animation-event attack contact, but this creature set has no complete imported OPEN/CLOSE event pair.");
                        }
                    }
                }

                foreach (Animator animator in prefab.GetComponentsInChildren<Animator>(true))
                {
                    prefabAnimatorCount++;
                    if (animator.applyRootMotion) rootMotionEnabledCount++;
                    bool hasMoving = false;
                    bool hasSpeed = false;
                    bool hasAttack = false;
                    foreach (AnimatorControllerParameter parameter in animator.parameters)
                    {
                        if (parameter.name == "IsMoving" && parameter.type == AnimatorControllerParameterType.Bool)
                            hasMoving = true;
                        else if (parameter.name == "Speed" && parameter.type == AnimatorControllerParameterType.Float)
                            hasSpeed = true;
                        else if (parameter.name == "Attack" && parameter.type == AnimatorControllerParameterType.Trigger)
                            hasAttack = true;
                    }

                    if (hasMoving || hasSpeed) animatorsWithMovementParameters++;
                    else report.AppendLine("[REVIEW] " + animator.name +
                        " has neither IsMoving (bool) nor Speed (float) for movement animation.");
                    if (hasAttack) animatorsWithAttackParameter++;
                    else report.AppendLine("[REVIEW] " + animator.name +
                        " has no Attack (trigger) parameter; connect attack animation another way if needed.");

                    RuntimeAnimatorController controller = animator.runtimeAnimatorController;
                    if (controller == null) continue;
                    assignedControllerCount++;
                    if (controller.animationClips != null)
                    {
                        foreach (AnimationClip controllerClip in controller.animationClips)
                        {
                            if (controllerClip != null)
                                controllerClipNames.Add(controllerClip.name);
                        }
                    }
                }
            }

            if (prefabAiCount == 0) prefabsWithoutAi++;
            aiWithMatchingCombatant += prefabMatchingAiCombatantCount;
            aiWithoutMatchingCombatant += prefabAiMismatchCount;
            aiWithMissingAttackTrigger += prefabMissingAttackTriggerCount;
            aiWithInvalidAttackTrigger += prefabInvalidAttackTriggerCount;
            aiWithMissingAttackContactComponent += prefabMissingAttackContactComponentCount;
            aiWithMissingAnimatorReference += prefabMissingAnimatorReferenceCount;
            aiUsingAnimationEvents += prefabAnimationEventModeCount;
            animationEventModeWithoutCompletePair += prefabAnimationEventModeWithoutPairCount;
            if (prefabAnimatorCount == 0) missingAnimators++;
            if (assignedControllerCount == 0) missingControllers++;
            if (prefabAnimatorCount > 0 && animatorsWithMovementParameters == 0)
                missingMovementParameters++;
            if (prefabAnimatorCount > 0 && animatorsWithAttackParameter == 0)
                missingAttackParameters++;
            controllerClipCount = controllerClipNames.Count;
            string[] missingModelClips = RequiredClipNames
                .Where(requiredName => !clipNames.Contains(requiredName)).ToArray();
            string[] missingControllerClips = RequiredClipNames
                .Where(requiredName => !controllerClipNames.Contains(requiredName)).ToArray();
            if (missingModelClips.Length > 0 || missingControllerClips.Length > 0)
            {
                insufficientClipSets++;
                report.AppendLine("[INCOMPLETE] Missing required model clips: " +
                    (missingModelClips.Length == 0 ? "none" : string.Join(", ", missingModelClips)));
                report.AppendLine("[INCOMPLETE] Missing required controller clips: " +
                    (missingControllerClips.Length == 0 ? "none" : string.Join(", ", missingControllerClips)));
            }
            invalidClips += invalidClipCount;
            if (genericCount != importedModelCount || importedModelCount == 0)
                nonGenericModels++;

            report.AppendLine("Model files: " + modelGuids.Length +
                              " | Imported model assets: " + importedModelCount +
                              " | Generic imports: " + genericCount);
            report.AppendLine("Unique imported clips: " + clipCount +
                              " | Looping clips: " + loopingClips +
                              " | Invalid durations: " + invalidClipCount);
            report.AppendLine("Attack contact animation events: open=" + openContactAnimationEvents +
                              " | close=" + closeContactAnimationEvents +
                              " | invalid clip pairs=" + invalidClipAttackEventPairs);
            if (openContactAnimationEvents == 0 || closeContactAnimationEvents == 0)
                report.AppendLine("[REVIEW] No complete open/close attack-contact Animation Event pair found in imported clips.");
            report.AppendLine("Creature AI controllers: " + prefabAiCount +
                              " | AI with matching combatant: " + prefabMatchingAiCombatantCount +
                              " | AI/combatant mismatches: " + prefabAiMismatchCount);
            report.AppendLine("Prefab Animators: " + prefabAnimatorCount +
                              " | Assigned controllers: " + assignedControllerCount +
                              " | Controller clip references: " + controllerClipCount);
            report.AppendLine("Animators with movement parameters: " + animatorsWithMovementParameters +
                              " | Animators with Attack trigger: " + animatorsWithAttackParameter);
            report.AppendLine("Animators with Apply Root Motion: " + rootMotionEnabledCount +
                              " (review per creature; not a universal pass/fail rule).");
            report.AppendLine(missingModelClips.Length == 0 &&
                              missingControllerClips.Length == 0 &&
                              assignedControllerCount > 0 &&
                              genericCount == importedModelCount && importedModelCount > 0 &&
                              invalidClipCount == 0
                ? "[STRUCTURAL ANIMATION EVIDENCE PRESENT] Manual motion review remains mandatory."
                : "[INCOMPLETE] Review model import, clips, prefab Animator, and controller wiring.");
            report.AppendLine();
        }

        report.AppendLine("=== SUMMARY ===");
        report.AppendLine("Creature IDs checked: " + Creatures.Length);
        report.AppendLine("Missing art folders: " + missingFolders);
        report.AppendLine("Missing model sets: " + missingModels);
        report.AppendLine("Model sets with missing/non-Generic imports: " + nonGenericModels);
        report.AppendLine("Prefab sets without Animator components: " + missingAnimators);
        report.AppendLine("Prefab sets without assigned controllers: " + missingControllers);
        report.AppendLine("Prefab sets without movement animation parameters: " + missingMovementParameters);
        report.AppendLine("Prefab sets without Attack trigger parameter: " + missingAttackParameters);
        report.AppendLine("Prefab sets without Creature AI: " + prefabsWithoutAi);
        report.AppendLine("AI controllers with matching combatant: " + aiWithMatchingCombatant);
        report.AppendLine("AI controllers without matching same-GameObject combatant: " + aiWithoutMatchingCombatant);
        report.AppendLine("AI controllers without assigned attack trigger: " + aiWithMissingAttackTrigger);
        report.AppendLine("Assigned attack colliders not marked Trigger: " + aiWithInvalidAttackTrigger);
        report.AppendLine("AI controllers whose attack collider lacks the required contact component: " + aiWithMissingAttackContactComponent);
        report.AppendLine("AI controllers without assigned Animator reference: " + aiWithMissingAnimatorReference);
        report.AppendLine("AI controllers using Animation Event contact mode: " + aiUsingAnimationEvents);
        report.AppendLine("Animation Event mode controllers without complete imported event pair: " + animationEventModeWithoutCompletePair);
        report.AppendLine("Creature sets with attack-contact OPEN animation events: " + creaturesWithOpenContactEvents);
        report.AppendLine("Creature sets with attack-contact CLOSE animation events: " + creaturesWithCloseContactEvents);
        report.AppendLine("Invalid attack-contact OPEN/CLOSE clip pairs: " + invalidAttackEventPairs);
        report.AppendLine("Creature sets missing one or more of the ten required named clips in model/controller: " + insufficientClipSets);
        report.AppendLine("Invalid clip durations: " + invalidClips);
        report.AppendLine("Not verified: animation naming suitability, pose quality, deformation, foot/wing contact, timing, transitions, root-motion correctness, combat responsiveness, visual polish, or Android performance.");
        report.AppendLine("Required named clips: " + string.Join(", ", RequiredClipNames));
        report.AppendLine("Do not approve animation production quality from clip names or counts alone.");

        string output = report.ToString();
        Debug.Log(output);
        EditorGUIUtility.systemCopyBuffer = output;
    }
}
#endif
