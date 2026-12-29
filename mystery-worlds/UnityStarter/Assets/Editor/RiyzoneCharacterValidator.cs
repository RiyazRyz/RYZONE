using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Editor-only quality checks for an imported RIYZONE humanoid prefab.
/// Reports issues without modifying the selected asset.
/// </summary>
public static class RiyzoneCharacterValidator
{
    [MenuItem("Tools/MYSTERY WORLDS/Validate Selected RIYZONE Character")]
    public static void ValidateSelected()
    {
        GameObject selected = Selection.activeObject as GameObject;
        if (selected == null)
        {
            EditorUtility.DisplayDialog("RIYZONE Character Check",
                "Select the RIYZONE character prefab or model in the Project window.", "OK");
            return;
        }

        List<string> errors = new List<string>();
        List<string> warnings = new List<string>();

        Animator animator = selected.GetComponentInChildren<Animator>(true);
        if (animator == null)
            errors.Add("No Animator component was found.");
        else
        {
            if (animator.avatar == null)
                errors.Add("Animator has no Avatar assigned.");
            else
            {
                if (!animator.avatar.isValid)
                    errors.Add("Avatar is not valid.");
                if (!animator.avatar.isHuman)
                    errors.Add("Avatar is not configured as Humanoid.");
            }

            if (animator.runtimeAnimatorController == null)
                warnings.Add("No Animator Controller is assigned.");
        }

        SkinnedMeshRenderer[] skinnedMeshes =
            selected.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        if (skinnedMeshes.Length == 0)
            errors.Add("No SkinnedMeshRenderer found. The model may not have a skinned character mesh.");

        foreach (SkinnedMeshRenderer renderer in skinnedMeshes)
        {
            if (renderer.sharedMesh == null)
                errors.Add(renderer.name + " has no mesh assigned.");
            if (renderer.bones == null || renderer.bones.Length == 0)
                errors.Add(renderer.name + " has no bone references.");
            if (renderer.rootBone == null)
                warnings.Add(renderer.name + " has no root bone assigned.");
            if (renderer.sharedMaterials == null || renderer.sharedMaterials.Length == 0)
                warnings.Add(renderer.name + " has no materials assigned.");
        }

        if (animator != null && animator.avatar != null && animator.avatar.isValid && animator.avatar.isHuman)
        {
            Transform hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            Transform spine = animator.GetBoneTransform(HumanBodyBones.Spine);
            Transform head = animator.GetBoneTransform(HumanBodyBones.Head);
            Transform leftHand = animator.GetBoneTransform(HumanBodyBones.LeftHand);
            Transform rightHand = animator.GetBoneTransform(HumanBodyBones.RightHand);
            Transform leftFoot = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            Transform rightFoot = animator.GetBoneTransform(HumanBodyBones.RightFoot);

            CheckBone(hips, "Hips", errors);
            CheckBone(spine, "Spine", errors);
            CheckBone(head, "Head", errors);
            CheckBone(leftHand, "Left Hand", errors);
            CheckBone(rightHand, "Right Hand", errors);
            CheckBone(leftFoot, "Left Foot", errors);
            CheckBone(rightFoot, "Right Foot", errors);
        }

        string report = "RIYZONE Character Validation\n\n";
        report += "Errors: " + errors.Count + "\n";
        foreach (string error in errors) report += "ERROR: " + error + "\n";
        report += "\nWarnings: " + warnings.Count + "\n";
        foreach (string warning in warnings) report += "WARNING: " + warning + "\n";

        if (errors.Count == 0)
            report += "\nCore checks passed. Review warnings and test all animations in Unity.";

        Debug.Log(report, selected);
        EditorUtility.DisplayDialog("RIYZONE Character Check", report, "OK");
    }

    [MenuItem("Tools/MYSTERY WORLDS/Validate Selected RIYZONE Character", true)]
    private static bool ValidateMenu()
    {
        return Selection.activeObject is GameObject;
    }

    private static void CheckBone(Transform bone, string label, List<string> errors)
    {
        if (bone == null)
            errors.Add("Required Humanoid bone is missing: " + label + ".");
    }
}
