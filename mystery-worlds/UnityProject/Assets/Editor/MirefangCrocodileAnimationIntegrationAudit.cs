#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Non-destructive structural preflight for the artist-authored Mirefang prefab.
/// It checks animation clip presence and the tail-combo presentation hookups.
/// It does not create assets, modify the prefab, or certify animation quality.
/// </summary>
public static class MirefangCrocodileAnimationIntegrationAudit
{
    private const string PrefabPath =
        "Assets/MysteryWorlds/Art/Characters/MirefangCrocodile/Prefabs/PF_MirefangCrocodile.prefab";

    private static readonly string[] RequiredClips =
    {
        "MF_Idle", "MF_Walk", "MF_Turn_L", "MF_Turn_R", "MF_Alert",
        "MF_Tail_Charge", "MF_Tail_Sweep_L", "MF_Tail_Sweep_R",
        "MF_Marshbreaker_Pulse", "MF_Recovery", "MF_Retreat"
    };

    [MenuItem("MYSTERY WORLDS/Creatures/Run Mirefang Animation Integration Audit")]
    public static void Run()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (prefab == null)
        {
            Debug.LogWarning("MIREfang ANIMATION INTEGRATION AUDIT\nPrefab not found: " +
                PrefabPath + "\nThis is expected until the real artist-authored model is imported.");
            return;
        }

        var errors = new List<string>();
        var reviews = new List<string>();
        var report = new List<string> { "Prefab: " + PrefabPath };

        Animator[] animators = prefab.GetComponentsInChildren<Animator>(true);
        if (animators.Length == 0)
            errors.Add("No Animator component exists on the prefab.");

        foreach (Animator animator in animators)
        {
            if (animator.runtimeAnimatorController == null)
            {
                errors.Add(animator.name + " has no Animator Controller.");
                continue;
            }

            string[] found = animator.runtimeAnimatorController.animationClips
                .Where(clip => clip != null)
                .Select(clip => clip.name)
                .Distinct()
                .ToArray();

            foreach (string required in RequiredClips)
                if (!found.Contains(required))
                    errors.Add("Missing required animation clip: " + required);

            if (animator.avatar == null)
                reviews.Add(animator.name + " has no Avatar assigned; verify the imported rig type.");

            report.Add("Animator: " + animator.name +
                " | Controller: " + animator.runtimeAnimatorController.name +
                " | Clips: " + found.Length);
        }

        Component combo = prefab.GetComponentInChildren(
            System.Type.GetType("MysteryWorldsMirefangTailCombo, Assembly-CSharp"), true);

        if (combo == null)
        {
            errors.Add("MysteryWorldsMirefangTailCombo component is missing.");
        }
        else
        {
            SerializedObject serializedCombo = new SerializedObject(combo);
            CheckObjectReference(serializedCombo, "tailJoint",
                "Tail joint reference is not assigned.", errors);
            CheckObjectReference(serializedCombo, "chargeGlowVfx",
                "Charge glow VFX is not assigned.", reviews);
            CheckObjectReference(serializedCombo, "rippleRingVfx",
                "Ripple ring VFX is not assigned.", reviews);
            CheckObjectReference(serializedCombo, "leftCurrentVfx",
                "Left current VFX is not assigned.", reviews);
            CheckObjectReference(serializedCombo, "rightCurrentVfx",
                "Right current VFX is not assigned.", reviews);
            CheckObjectReference(serializedCombo, "marshbreakerPulseVfx",
                "Marshbreaker pulse VFX is not assigned.", reviews);
            CheckObjectReference(serializedCombo, "chargeWarningVisual",
                "Charge warning visual is not assigned.", reviews);
        }

        SkinnedMeshRenderer[] skins = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        if (skins.Length == 0)
            errors.Add("No SkinnedMeshRenderer found; the production creature should be rigged.");
        foreach (SkinnedMeshRenderer skin in skins)
        {
            if (skin.sharedMesh == null)
                errors.Add(skin.name + " has no mesh.");
            if (skin.rootBone == null || skin.bones == null || skin.bones.Length == 0)
                errors.Add(skin.name + " has incomplete bone binding.");
        }

        report.Add("Skinned mesh renderers: " + skins.Length);
        report.Add("");
        report.Add(errors.Count == 0
            ? "[STRUCTURAL PREFLIGHT PASSED] Manual pose, timing, visual and device tests are still required."
            : "[BLOCKED] " + errors.Count + " structural issue(s) found.");
        report.AddRange(errors.Select(item => "ERROR: " + item));
        report.AddRange(reviews.Select(item => "REVIEW: " + item));
        report.Add("This audit does not prove that clips are correctly animated or synced to combat events.");
        string output = "MIREfang ANIMATION INTEGRATION AUDIT\n" + string.Join("\n", report);
        if (errors.Count == 0 && reviews.Count == 0) Debug.Log(output);
        else Debug.LogWarning(output);
    }

    private static void CheckObjectReference(
        SerializedObject serialized, string propertyName, string message, List<string> destination)
    {
        SerializedProperty property = serialized.FindProperty(propertyName);
        if (property == null)
        {
            destination.Add("Serialized field not found: " + propertyName);
            return;
        }
        if (property.objectReferenceValue == null)
            destination.Add(message);
    }
}
#endif
