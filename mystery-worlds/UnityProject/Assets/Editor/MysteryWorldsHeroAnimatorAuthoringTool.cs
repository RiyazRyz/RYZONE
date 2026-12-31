#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace MysteryWorlds.EditorTools
{
    /// <summary>
    /// Creates an Animator Controller only from clips explicitly assigned by the developer.
    /// It never creates placeholder animation clips or character assets.
    /// </summary>
    public sealed class MysteryWorldsHeroAnimatorAuthoringTool : EditorWindow
    {
        [SerializeField] private AnimationClip idleClip;
        [SerializeField] private AnimationClip walkClip;
        [SerializeField] private AnimationClip runClip;
        [SerializeField] private AnimationClip jumpClip;
        [SerializeField] private string controllerPath = "Assets/MysteryWorlds/Animation/MW_Hero.controller";

        [MenuItem("MYSTERY WORLDS/Art Pipeline/Create Hero Animator Controller")]
        private static void Open()
        {
            GetWindow<MysteryWorldsHeroAnimatorAuthoringTool>("Hero Animator Builder");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Original Hero Animator Controller", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Assign real, approved animation clips. This tool creates an Animator Controller and locomotion Blend Tree; it does not create a character, rig, or animation clips.", MessageType.Info);
            idleClip = (AnimationClip)EditorGUILayout.ObjectField("Idle Clip", idleClip, typeof(AnimationClip), false);
            walkClip = (AnimationClip)EditorGUILayout.ObjectField("Walk Clip", walkClip, typeof(AnimationClip), false);
            runClip = (AnimationClip)EditorGUILayout.ObjectField("Run Clip", runClip, typeof(AnimationClip), false);
            jumpClip = (AnimationClip)EditorGUILayout.ObjectField("Jump Clip", jumpClip, typeof(AnimationClip), false);
            controllerPath = EditorGUILayout.TextField("Save Path", controllerPath);
            EditorGUILayout.HelpBox("Required runtime parameters: Speed (float), IsGrounded (bool), Jump (trigger). Root motion is disabled because the current third-person controller owns movement.", MessageType.Info);

            using (new EditorGUI.DisabledScope(!CanBuild()))
            {
                if (GUILayout.Button("Create Animator Controller", GUILayout.Height(30)))
                    CreateController();
            }
        }

        private bool CanBuild()
        {
            return idleClip != null && walkClip != null && runClip != null && jumpClip != null &&
                   !string.IsNullOrWhiteSpace(controllerPath) && controllerPath.StartsWith("Assets/") &&
                   controllerPath.EndsWith(".controller");
        }

        private void CreateController()
        {
            if (AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(controllerPath) != null)
            {
                EditorUtility.DisplayDialog("Controller already exists", "Choose a new save path. Existing assets will not be overwritten.", "OK");
                return;
            }

            string folder = System.IO.Path.GetDirectoryName(controllerPath).Replace('\\', '/');
            if (!AssetDatabase.IsValidFolder(folder))
            {
                EditorUtility.DisplayDialog("Folder missing", "Create the destination folder in the Project window first.", "OK");
                return;
            }

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);

            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            AnimatorState locomotion = machine.AddState("Locomotion");
            locomotion.motion = CreateLocomotionBlendTree(controller);
            machine.defaultState = locomotion;

            AnimatorState jump = machine.AddState("Jump");
            jump.motion = jumpClip;
            AnimatorStateTransition toJump = machine.AddAnyStateTransition(jump);
            toJump.hasExitTime = false;
            toJump.duration = 0.08f;
            toJump.AddCondition(AnimatorConditionMode.If, 0f, "Jump");

            AnimatorStateTransition backToLocomotion = jump.AddTransition(locomotion);
            backToLocomotion.hasExitTime = true;
            backToLocomotion.exitTime = 0.9f;
            backToLocomotion.duration = 0.12f;
            backToLocomotion.AddCondition(AnimatorConditionMode.If, 0f, "IsGrounded");

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = controller;
            EditorGUIUtility.PingObject(controller);
            EditorUtility.DisplayDialog("Animator Controller created", "Review the generated states and transitions, then assign the controller to the approved hero Animator. Test in Play Mode before use.", "OK");
        }

        private BlendTree CreateLocomotionBlendTree(AnimatorController controller)
        {
            BlendTree tree = new BlendTree
            {
                name = "Hero Locomotion Blend Tree",
                blendType = BlendTreeType.Simple1D,
                blendParameter = "Speed",
                useAutomaticThresholds = false
            };
            tree.AddChild(idleClip, 0f);
            tree.AddChild(walkClip, 0.45f);
            tree.AddChild(runClip, 1f);
            AssetDatabase.AddObjectToAsset(tree, controller);
            return tree;
        }
    }
}
#endif
