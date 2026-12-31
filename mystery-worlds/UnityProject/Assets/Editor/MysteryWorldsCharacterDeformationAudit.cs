#if UNITY_EDITOR
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace MysteryWorlds.EditorTools
{
    /// <summary>
    /// Structural evidence audit for facial blendshapes, cloth components,
    /// hair/secondary-motion setup, and character deformation readiness.
    /// Does not certify the quality or naturalness of the resulting motion.
    /// </summary>
    public sealed class MysteryWorldsCharacterDeformationAudit : EditorWindow
    {
        [SerializeField] private GameObject characterRoot;
        [SerializeField] private string faceNameHint = "Face";
        [SerializeField] private string hairNameHint = "Hair";
        [SerializeField] private string clothingNameHint = "Cloth";
        [SerializeField] private int recommendedBlendshapeEvidence = 1;
        [SerializeField] private string[] expectedFacialBlendshapeHints = { "Blink", "Jaw", "Brow", "Smile", "Frown" };
        private Vector2 scroll;
        private string report = "Assign a character prefab or scene object, then run the audit.";

        [MenuItem("MYSTERY WORLDS/Art Pipeline/Character Deformation & Cloth Audit")]
        private static void Open()
        {
            GetWindow<MysteryWorldsCharacterDeformationAudit>("Character Deformation");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Character Facial, Cloth & Hair Motion Audit", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Checks blendshape and component evidence only. Cloth, hair, and facial motion must be played and visually reviewed in Unity; this tool does not generate physics or animations.",
                MessageType.Info);

            characterRoot = (GameObject)EditorGUILayout.ObjectField("Character Root", characterRoot, typeof(GameObject), true);
            faceNameHint = EditorGUILayout.TextField("Face Name Contains", faceNameHint);
            hairNameHint = EditorGUILayout.TextField("Hair Name Contains", hairNameHint);
            clothingNameHint = EditorGUILayout.TextField("Clothing Name Contains", clothingNameHint);
            recommendedBlendshapeEvidence = EditorGUILayout.IntSlider("Minimum Face Blendshape Evidence", recommendedBlendshapeEvidence, 0, 100);

            using (new EditorGUI.DisabledScope(characterRoot == null))
                if (GUILayout.Button("Run Deformation Audit", GUILayout.Height(28)))
                    report = BuildReport();

            using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(report)))
                if (GUILayout.Button("Copy Report"))
                    EditorGUIUtility.systemCopyBuffer = report;

            scroll = EditorGUILayout.BeginScrollView(scroll);
            EditorGUILayout.TextArea(report, GUILayout.ExpandHeight(true), GUILayout.MinHeight(240));
            EditorGUILayout.EndScrollView();
        }

        private string BuildReport()
        {
            var sb = new StringBuilder(4096);
            var errors = new List<string>();
            var warnings = new List<string>();

            SkinnedMeshRenderer[] skins = characterRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            Cloth[] clothComponents = characterRoot.GetComponentsInChildren<Cloth>(true);
            Animator[] animators = characterRoot.GetComponentsInChildren<Animator>(true);

            int totalBlendshapes = 0;
            int faceBlendshapes = 0;
            int hairRenderers = 0;
            int clothingRenderers = 0;
            int skinnedRenderersWithoutRootBone = 0;
            int skinnedRenderersWithoutBones = 0;
            var facialBlendshapeNames = new List<string>();

            foreach (SkinnedMeshRenderer skin in skins)
            {
                int blendshapes = skin.sharedMesh != null ? skin.sharedMesh.blendShapeCount : 0;
                totalBlendshapes += blendshapes;

                if (Contains(skin.name, faceNameHint) ||
                    (skin.sharedMesh != null && Contains(skin.sharedMesh.name, faceNameHint)))
                {
                    faceBlendshapes += blendshapes;
                    if (skin.sharedMesh != null)
                    {
                        for (int shapeIndex = 0; shapeIndex < skin.sharedMesh.blendShapeCount; shapeIndex++)
                            facialBlendshapeNames.Add(skin.sharedMesh.GetBlendShapeName(shapeIndex));
                    }
                }

                if (Contains(skin.name, hairNameHint) ||
                    (skin.sharedMesh != null && Contains(skin.sharedMesh.name, hairNameHint)))
                    hairRenderers++;

                if (Contains(skin.name, clothingNameHint) ||
                    (skin.sharedMesh != null && Contains(skin.sharedMesh.name, clothingNameHint)))
                    clothingRenderers++;

                if (skin.rootBone == null) skinnedRenderersWithoutRootBone++;
                if (skin.bones == null || skin.bones.Length == 0) skinnedRenderersWithoutBones++;
            }

            sb.AppendLine("MYSTERY WORLDS — CHARACTER DEFORMATION AUDIT");
            sb.AppendLine("Character: " + characterRoot.name);
            sb.AppendLine("Skinned Mesh Renderers: " + skins.Length);
            sb.AppendLine("Total blendshapes: " + totalBlendshapes);
            sb.AppendLine("Face-matched blendshapes: " + faceBlendshapes);
            sb.AppendLine("Facial blendshape names:");
            if (facialBlendshapeNames.Count == 0)
                sb.AppendLine("- None found on face-matched meshes.");
            else
                foreach (string shapeName in facialBlendshapeNames) sb.AppendLine("- " + shapeName);
            sb.AppendLine("Expected facial expression evidence:");
            if (expectedFacialBlendshapeHints != null)
            {
                foreach (string hint in expectedFacialBlendshapeHints)
                {
                    bool found = false;
                    foreach (string shapeName in facialBlendshapeNames)
                        if (Contains(shapeName, hint)) { found = true; break; }
                    sb.AppendLine("- " + hint + ": " + (found ? "name evidence found" : "not found; manual review or alternate rig may apply"));
                }
            }
            sb.AppendLine("Hair-matched SkinnedMeshRenderers: " + hairRenderers);
            sb.AppendLine("Clothing-matched SkinnedMeshRenderers: " + clothingRenderers);
            sb.AppendLine("Cloth components: " + clothComponents.Length);
            sb.AppendLine("Animator components: " + animators.Length);
            sb.AppendLine("Skinned renderers missing rootBone: " + skinnedRenderersWithoutRootBone);
            sb.AppendLine("Skinned renderers missing bone arrays: " + skinnedRenderersWithoutBones);

            if (skins.Length == 0)
                errors.Add("No SkinnedMeshRenderer found.");
            if (skinnedRenderersWithoutRootBone > 0)
                errors.Add("One or more skinned renderers have no rootBone.");
            if (skinnedRenderersWithoutBones > 0)
                errors.Add("One or more skinned renderers have no bone references.");
            if (faceBlendshapes < recommendedBlendshapeEvidence)
                warnings.Add("Face blendshape evidence is below the configured threshold. A face rig may use bones or another facial system instead.");
            if (hairRenderers == 0)
                warnings.Add("No hair renderer matched the configured name hint. Check naming or update the hint.");
            if (clothingRenderers == 0)
                warnings.Add("No clothing renderer matched the configured name hint. Check naming or update the hint.");
            if (clothComponents.Length == 0)
                warnings.Add("No Unity Cloth component found. Cloth may use skeletal animation or a custom simulation; verify garment movement manually.");

            foreach (Cloth cloth in clothComponents)
            {
                SkinnedMeshRenderer clothRenderer = cloth.GetComponent<SkinnedMeshRenderer>();
                if (clothRenderer == null)
                    errors.Add(cloth.name + ": Cloth component has no SkinnedMeshRenderer on the same GameObject.");
                else if (clothRenderer.sharedMesh == null)
                    errors.Add(cloth.name + ": cloth SkinnedMeshRenderer has no mesh.");

                if (cloth.enabled && clothRenderer != null && clothRenderer.sharedMesh != null &&
                    clothRenderer.sharedMesh.vertexCount == 0)
                    errors.Add(cloth.name + ": cloth mesh has no vertices.");
            }

            foreach (Animator animator in animators)
            {
                if (animator.cullingMode == AnimatorCullingMode.AlwaysAnimate)
                    warnings.Add(animator.name + ": AlwaysAnimate may increase mobile CPU cost; profile before using broadly.");
                if (animator.runtimeAnimatorController == null)
                    warnings.Add(animator.name + ": Animator Controller is not assigned.");
            }

            sb.AppendLine();
            sb.AppendLine(errors.Count == 0 ? "STRUCTURAL RESULT: no blocking structure errors detected." : "STRUCTURAL RESULT: review errors.");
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

            sb.AppendLine();
            sb.AppendLine("Manual Unity review required: facial expressions, eyelids and mouth motion, hair sway, cloth clipping, skin deformation, animation transitions, collision behaviour, frame time, and device thermals.");
            return sb.ToString();
        }

        private static bool Contains(string value, string hint)
        {
            return !string.IsNullOrWhiteSpace(value) &&
                   !string.IsNullOrWhiteSpace(hint) &&
                   value.IndexOf(hint, System.StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
#endif
