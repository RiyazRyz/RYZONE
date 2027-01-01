#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MysteryWorlds.EditorTools
{
    /// <summary>
    /// Read-only validation of Unity Humanoid Avatar mapping on an authored Hero.
    /// Checks required HumanBodyBones through Animator.GetBoneTransform.
    /// </summary>
    public sealed class MysteryWorldsHeroHumanoidMappingAudit : EditorWindow
    {
        [SerializeField] private GameObject heroRoot;
        private Vector2 scroll;
        private string report = "Assign the imported Hero prefab or scene root, then run the Humanoid mapping audit.";

        private static readonly HumanBodyBones[] RequiredBones =
        {
            HumanBodyBones.Hips,
            HumanBodyBones.Spine,
            HumanBodyBones.Head,
            HumanBodyBones.LeftUpperArm,
            HumanBodyBones.LeftLowerArm,
            HumanBodyBones.LeftHand,
            HumanBodyBones.RightUpperArm,
            HumanBodyBones.RightLowerArm,
            HumanBodyBones.RightHand,
            HumanBodyBones.LeftUpperLeg,
            HumanBodyBones.LeftLowerLeg,
            HumanBodyBones.LeftFoot,
            HumanBodyBones.RightUpperLeg,
            HumanBodyBones.RightLowerLeg,
            HumanBodyBones.RightFoot
        };

        private static readonly HumanBodyBones[] RecommendedBones =
        {
            HumanBodyBones.Chest,
            HumanBodyBones.Neck,
            HumanBodyBones.LeftShoulder,
            HumanBodyBones.RightShoulder,
            HumanBodyBones.LeftToes,
            HumanBodyBones.RightToes
        };

        [MenuItem("MYSTERY WORLDS/Art Pipeline/Hero Humanoid Mapping Audit")]
        private static void Open()
        {
            GetWindow<MysteryWorldsHeroHumanoidMappingAudit>("Hero Humanoid Audit");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Hero Humanoid Bone Mapping Audit", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Read-only check of Unity Humanoid Avatar validity and required body-bone mappings. It does not remap bones, edit the rig, or prove that the model deforms naturally.",
                MessageType.Info);

            heroRoot = (GameObject)EditorGUILayout.ObjectField("Hero Prefab / Root", heroRoot, typeof(GameObject), true);

            using (new EditorGUI.DisabledScope(heroRoot == null))
                if (GUILayout.Button("Run Humanoid Mapping Audit", GUILayout.Height(30)))
                    report = BuildReport();

            if (GUILayout.Button("Copy Report"))
                EditorGUIUtility.systemCopyBuffer = report;

            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.TextArea(report, GUILayout.MinHeight(240), GUILayout.ExpandHeight(true));
            EditorGUILayout.EndScrollView();
        }

        private string BuildReport()
        {
            var sb = new StringBuilder(4096);
            var errors = new List<string>();
            var warnings = new List<string>();
            Animator[] animators = heroRoot.GetComponentsInChildren<Animator>(true);

            sb.AppendLine("MYSTERY WORLDS — HERO HUMANOID MAPPING AUDIT");
            sb.AppendLine("READ ONLY — no rig or Avatar data is modified.");
            sb.AppendLine("Hero: " + heroRoot.name);
            sb.AppendLine("Animator components: " + animators.Length);
            sb.AppendLine();

            if (animators.Length == 0)
                errors.Add("No Animator component found under the selected Hero root.");

            foreach (Animator animator in animators)
            {
                sb.AppendLine("ANIMATOR: " + animator.name);
                Avatar avatar = animator.avatar;
                bool validHumanoid = avatar != null && avatar.isValid && avatar.isHuman;

                sb.AppendLine("  Avatar: " + (avatar == null ? "MISSING" : avatar.name));
                sb.AppendLine("  Avatar valid: " + (avatar != null && avatar.isValid));
                sb.AppendLine("  Avatar Humanoid: " + (avatar != null && avatar.isHuman));

                if (!validHumanoid)
                {
                    errors.Add(animator.name + ": Avatar is missing, invalid, or not configured as Humanoid.");
                    sb.AppendLine("  Bone mapping skipped because there is no valid Humanoid Avatar.");
                    sb.AppendLine();
                    continue;
                }

                var mappedTransforms = new Dictionary<Transform, HumanBodyBones>();
                int requiredMapped = 0;

                sb.AppendLine("  REQUIRED BODY MAPPING");
                foreach (HumanBodyBones bone in RequiredBones)
                {
                    Transform mapped = animator.GetBoneTransform(bone);
                    bool found = mapped != null;
                    if (found) requiredMapped++;
                    sb.AppendLine("    " + bone + ": " + (found ? mapped.name : "MISSING"));
                    if (!found)
                        errors.Add(animator.name + ": required Humanoid bone is not mapped: " + bone + ".");
                    else
                        TrackTransform(animator.name, bone, mapped, mappedTransforms, warnings);
                }

                sb.AppendLine("  RECOMMENDED BODY MAPPING");
                foreach (HumanBodyBones bone in RecommendedBones)
                {
                    Transform mapped = animator.GetBoneTransform(bone);
                    sb.AppendLine("    " + bone + ": " + (mapped == null ? "not mapped" : mapped.name));
                    if (mapped == null)
                        warnings.Add(animator.name + ": recommended Humanoid bone is not mapped: " + bone + ".");
                    else
                        TrackTransform(animator.name, bone, mapped, mappedTransforms, warnings);
                }

                sb.AppendLine("  Required bones mapped: " + requiredMapped + " / " + RequiredBones.Length);
                sb.AppendLine();
            }

            sb.AppendLine("STRUCTURAL RESULT: " + (errors.Count == 0 ? "REQUIRED MAPPING CHECKS PASSED" : "REVIEW REQUIRED"));
            if (errors.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("ERRORS");
                foreach (string error in errors) sb.AppendLine("- " + error);
            }
            if (warnings.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("WARNINGS");
                foreach (string warning in warnings) sb.AppendLine("- " + warning);
            }

            sb.AppendLine();
            sb.AppendLine("MANUAL REVIEW REQUIRED: verify the Avatar Configure pose, left/right orientation, proportions, retargeted animation, shoulder/hip twists, wrist/ankle alignment, and full-body deformation in motion.");
            return sb.ToString();
        }

        private static void TrackTransform(
            string animatorName,
            HumanBodyBones bone,
            Transform mapped,
            Dictionary<Transform, HumanBodyBones> seen,
            List<string> warnings)
        {
            if (seen.TryGetValue(mapped, out HumanBodyBones previous))
                warnings.Add(animatorName + ": " + previous + " and " + bone + " resolve to the same Transform '" + mapped.name + "'. Verify this is intentional.");
            else
                seen.Add(mapped, bone);
        }
    }
}
#endif
