#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MysteryWorlds.EditorTools
{
    /// <summary>
    /// Character rig and animation evidence audit for a selected authored player prefab.
    /// It checks configuration, not animation quality or character realism.
    /// </summary>
    public sealed class MysteryWorldsCharacterRigAnimationAudit : EditorWindow
    {
        [SerializeField] private GameObject characterPrefab;
        [SerializeField] private RuntimeAnimatorController animatorController;
        [SerializeField] private string[] requiredParameters = { "Speed", "IsGrounded", "Jump" };
        [SerializeField] private string[] requiredClipHints = { "Idle", "Walk", "Run", "Jump" };
        private Vector2 scroll;
        private string report = "Assign a character prefab and Animator Controller, then run the audit.";

        [MenuItem("MYSTERY WORLDS/Art Pipeline/Character Rig & Animation Audit")]
        private static void Open()
        {
            GetWindow<MysteryWorldsCharacterRigAnimationAudit>("Character Rig Audit");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Character Rig & Animation Audit", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Checks Humanoid Avatar, Skinned Mesh Renderers, Animator Controller parameters, and clip-name evidence. It cannot certify realistic appearance, deformation quality, or natural motion.",
                MessageType.Info);

            characterPrefab = (GameObject)EditorGUILayout.ObjectField("Character Prefab", characterPrefab, typeof(GameObject), false);
            animatorController = (RuntimeAnimatorController)EditorGUILayout.ObjectField("Animator Controller", animatorController, typeof(RuntimeAnimatorController), false);
            DrawStringArray("Required Animator Parameters", ref requiredParameters);
            DrawStringArray("Required Clip Name Hints", ref requiredClipHints);

            using (new EditorGUI.DisabledScope(characterPrefab == null))
            {
                if (GUILayout.Button("Run Character Audit", GUILayout.Height(28)))
                    report = BuildReport();
            }

            using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(report)))
                if (GUILayout.Button("Copy Report"))
                    EditorGUIUtility.systemCopyBuffer = report;

            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.TextArea(report, GUILayout.ExpandHeight(true), GUILayout.MinHeight(240));
            EditorGUILayout.EndScrollView();
        }

        private static void DrawStringArray(string label, ref string[] values)
        {
            int count = Mathf.Max(0, EditorGUILayout.IntField(label + " Count", values == null ? 0 : values.Length));
            if (values == null || values.Length != count)
            {
                var resized = new string[count];
                for (int i = 0; i < count; i++)
                    resized[i] = values != null && i < values.Length ? values[i] : string.Empty;
                values = resized;
            }

            for (int i = 0; i < values.Length; i++)
                values[i] = EditorGUILayout.TextField(label + " " + (i + 1), values[i]);
        }

        private string BuildReport()
        {
            var sb = new StringBuilder(4096);
            var errors = new List<string>();
            var warnings = new List<string>();

            sb.AppendLine("MYSTERY WORLDS — CHARACTER RIG & ANIMATION AUDIT");
            sb.AppendLine("Character: " + characterPrefab.name);
            sb.AppendLine("Structural evidence only; review visuals and motion manually.");
            sb.AppendLine();

            Animator[] animators = characterPrefab.GetComponentsInChildren<Animator>(true);
            SkinnedMeshRenderer[] skinned = characterPrefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            sb.AppendLine("Animator components: " + animators.Length);
            sb.AppendLine("Skinned Mesh Renderers: " + skinned.Length);

            if (animators.Length == 0)
                errors.Add("No Animator component found.");
            if (skinned.Length == 0)
                errors.Add("No SkinnedMeshRenderer found; a rigged visible character mesh is required.");

            bool humanoidAvatarFound = false;
            foreach (Animator animator in animators)
            {
                Avatar avatar = animator.avatar;
                if (avatar != null && avatar.isValid && avatar.isHuman)
                    humanoidAvatarFound = true;
                else
                    warnings.Add(animator.name + ": Animator Avatar is missing, invalid, or not Humanoid.");
            }

            if (!humanoidAvatarFound)
                errors.Add("No valid Humanoid Avatar found.");

            int missingBones = 0;
            int totalBones = 0;
            foreach (SkinnedMeshRenderer renderer in skinned)
            {
                if (renderer.sharedMesh == null)
                {
                    errors.Add(renderer.name + ": SkinnedMeshRenderer has no mesh.");
                    continue;
                }

                totalBones += renderer.bones == null ? 0 : renderer.bones.Length;
                if (renderer.rootBone == null)
                    warnings.Add(renderer.name + ": rootBone is not assigned.");

                if (renderer.bones != null)
                    foreach (Transform bone in renderer.bones)
                        if (bone == null) missingBones++;
            }

            if (missingBones > 0)
                errors.Add("Missing bone references: " + missingBones);

            sb.AppendLine("Valid Humanoid Avatar found: " + humanoidAvatarFound);
            sb.AppendLine("Total assigned skin bones: " + totalBones);
            sb.AppendLine("Missing bone references: " + missingBones);

            if (animatorController == null)
                errors.Add("Animator Controller is not assigned.");
            else
            {
                sb.AppendLine("Animator Controller: " + animatorController.name);
                AnimatorControllerParameter[] parameters = animatorController is UnityEditor.Animations.AnimatorController controller
                    ? controller.parameters
                    : System.Array.Empty<AnimatorControllerParameter>();

                if (parameters.Length == 0)
                    warnings.Add("Controller parameters could not be inspected or none are defined.");

                foreach (string required in requiredParameters ?? System.Array.Empty<string>())
                {
                    if (string.IsNullOrWhiteSpace(required)) continue;
                    bool found = false;
                    foreach (AnimatorControllerParameter parameter in parameters)
                        if (parameter.name == required) found = true;
                    if (!found) errors.Add("Required Animator parameter missing: " + required);
                }

                AnimationClip[] clips = animatorController.animationClips;
                sb.AppendLine("Animation clips: " + clips.Length);
                foreach (AnimationClip clip in clips)
                    if (clip != null) sb.AppendLine("- " + clip.name);

                foreach (string hint in requiredClipHints ?? System.Array.Empty<string>())
                {
                    if (string.IsNullOrWhiteSpace(hint)) continue;
                    bool found = false;
                    foreach (AnimationClip clip in clips)
                        if (clip != null && clip.name.IndexOf(hint, System.StringComparison.OrdinalIgnoreCase) >= 0)
                            found = true;
                    if (!found) errors.Add("No animation clip name matched: " + hint);
                }
            }

            sb.AppendLine();
            sb.AppendLine("RESULT: " + (errors.Count == 0 ? "STRUCTURAL CHECKS PASSED" : "REVIEW REQUIRED"));
            if (errors.Count > 0)
            {
                sb.AppendLine("Errors:");
                foreach (string error in errors) sb.AppendLine("- " + error);
            }
            if (warnings.Count > 0)
            {
                sb.AppendLine("Warnings:");
                foreach (string warning in warnings) sb.AppendLine("- " + warning);
            }

            sb.AppendLine("Manual review still required: skin weights, retargeting, foot contact, transition quality, cloth/hair motion, visual realism, licensing, and Android performance.");
            return sb.ToString();
        }
    }
}
#endif
