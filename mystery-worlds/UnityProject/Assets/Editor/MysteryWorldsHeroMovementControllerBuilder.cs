#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace MysteryWorlds.EditorTools
{
    /// <summary>
    /// Creates a full Hero Animator Controller from explicitly assigned authored clips.
    /// Does not generate placeholder clips, models, rigs, or animation content.
    /// </summary>
    public sealed class MysteryWorldsHeroMovementControllerBuilder : EditorWindow
    {
        [Header("Locomotion")]
        [SerializeField] private AnimationClip idle;
        [SerializeField] private AnimationClip walk;
        [SerializeField] private AnimationClip run;
        [SerializeField] private AnimationClip startMove;
        [SerializeField] private AnimationClip stopMove;
        [SerializeField] private AnimationClip turnLeft;
        [SerializeField] private AnimationClip turnRight;

        [Header("Airborne")]
        [SerializeField] private AnimationClip jump;
        [SerializeField] private AnimationClip fall;
        [SerializeField] private AnimationClip land;

        [Header("Non-graphic Reactions")]
        [SerializeField] private AnimationClip hit;
        [SerializeField] private AnimationClip recovery;
        [SerializeField] private AnimationClip dodge;

        [SerializeField] private string savePath = "Assets/MysteryWorlds/Animation/MW_Hero_Full.controller";
        [SerializeField, Min(0f)] private float transitionSeconds = 0.12f;

        [MenuItem("MYSTERY WORLDS/Art Pipeline/Create Hero Full Movement Controller")]
        private static void Open()
        {
            GetWindow<MysteryWorldsHeroMovementControllerBuilder>("Hero Movement Builder");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Hero Full Movement Animator Builder", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Assign original, reviewed animation clips. This creates a controller with locomotion blend tree, start/stop, turns, jump/fall/land, and non-graphic hit/recovery states. It does not create clips or a character.",
                MessageType.Info);

            DrawClip("Idle", ref idle);
            DrawClip("Walk", ref walk);
            DrawClip("Run", ref run);
            DrawClip("Start Move", ref startMove);
            DrawClip("Stop Move", ref stopMove);
            DrawClip("Turn Left", ref turnLeft);
            DrawClip("Turn Right", ref turnRight);
            EditorGUILayout.Space(6);
            DrawClip("Jump", ref jump);
            DrawClip("Fall", ref fall);
            DrawClip("Land", ref land);
            EditorGUILayout.Space(6);
            DrawClip("Hit / Knockback", ref hit);
            DrawClip("Recovery", ref recovery);
            DrawClip("Dodge (optional)", ref dodge);

            EditorGUILayout.Space(8);
            savePath = EditorGUILayout.TextField("Controller Save Path", savePath);
            transitionSeconds = EditorGUILayout.Slider("Transition Duration", transitionSeconds, 0f, 0.5f);

            using (new EditorGUI.DisabledScope(!CanBuild()))
            {
                if (GUILayout.Button("Create Full Movement Controller", GUILayout.Height(32)))
                    CreateController();
            }

            if (!CanBuild())
                EditorGUILayout.HelpBox("All 12 authored clips are required. Existing controller files will never be overwritten.", MessageType.Warning);
        }

        private static void DrawClip(string label, ref AnimationClip clip)
        {
            clip = (AnimationClip)EditorGUILayout.ObjectField(label, clip, typeof(AnimationClip), false);
        }

        private bool CanBuild()
        {
            return idle != null && walk != null && run != null &&
                   startMove != null && stopMove != null &&
                   turnLeft != null && turnRight != null &&
                   jump != null && fall != null && land != null &&
                   hit != null && recovery != null &&
                   !string.IsNullOrWhiteSpace(savePath) &&
                   savePath.StartsWith("Assets/") &&
                   savePath.EndsWith(".controller");
        }

        private void CreateController()
        {
            if (AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(savePath) != null)
            {
                EditorUtility.DisplayDialog("Controller already exists",
                    "Choose a new save path. Existing assets will not be overwritten.", "OK");
                return;
            }

            string folder = Path.GetDirectoryName(savePath)?.Replace('\\', '/');
            if (string.IsNullOrEmpty(folder) || !AssetDatabase.IsValidFolder(folder))
            {
                EditorUtility.DisplayDialog("Folder missing",
                    "Create the destination folder in the Unity Project window first.", "OK");
                return;
            }

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(savePath);
            AddParameters(controller);

            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            AnimatorState locomotion = machine.AddState("Locomotion");
            locomotion.motion = CreateLocomotionBlendTree(controller);
            machine.defaultState = locomotion;

            AnimatorState start = AddState(machine, "StartMove", startMove);
            AnimatorState stop = AddState(machine, "StopMove", stopMove);
            AnimatorState left = AddState(machine, "TurnLeft", turnLeft);
            AnimatorState right = AddState(machine, "TurnRight", turnRight);
            AnimatorState jumpState = AddState(machine, "Jump", jump);
            AnimatorState fallState = AddState(machine, "Fall", fall);
            AnimatorState landState = AddState(machine, "Land", land);
            AnimatorState hitState = AddState(machine, "Hit", hit);
            AnimatorState recoveryState = AddState(machine, "Recovery", recovery);
            AnimatorState dodgeState = dodge != null ? AddState(machine, "Dodge", dodge) : null;

            AddAnyStateTrigger(machine, start, "MoveStart");
            AddAnyStateTrigger(machine, stop, "MoveStop");
            AddAnyStateTrigger(machine, left, "TurnLeft");
            AddAnyStateTrigger(machine, right, "TurnRight");
            AddAnyStateTrigger(machine, jumpState, "Jump");
            AddAnyStateTrigger(machine, hitState, "Hit");
            if (dodgeState != null) AddAnyStateTrigger(machine, dodgeState, "Dodge");

            AnimatorStateTransition toFall = machine.AddAnyStateTransition(fallState);
            toFall.hasExitTime = false;
            toFall.duration = transitionSeconds;
            toFall.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsGrounded");
            toFall.AddCondition(AnimatorConditionMode.Less, -0.1f, "VerticalSpeed");

            AddExitToLocomotion(start, locomotion);
            AddExitToLocomotion(stop, locomotion);
            AddExitToLocomotion(left, locomotion);
            AddExitToLocomotion(right, locomotion);
            AddExitToLocomotion(landState, locomotion);
            AddExitToLocomotion(recoveryState, locomotion);

            AnimatorStateTransition jumpToFall = jumpState.AddTransition(fallState);
            jumpToFall.hasExitTime = false;
            jumpToFall.duration = transitionSeconds;
            jumpToFall.AddCondition(AnimatorConditionMode.IfNot, 0f, "IsGrounded");
            jumpToFall.AddCondition(AnimatorConditionMode.Less, -0.1f, "VerticalSpeed");

            AnimatorStateTransition fallToLand = fallState.AddTransition(landState);
            fallToLand.hasExitTime = false;
            fallToLand.duration = transitionSeconds;
            fallToLand.AddCondition(AnimatorConditionMode.If, 0f, "IsGrounded");

            AddExitToLocomotion(hitState, recoveryState);
            if (dodgeState != null) AddExitToLocomotion(dodgeState, locomotion);
            AddExitToLocomotion(jumpState, locomotion);

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Selection.activeObject = controller;
            EditorGUIUtility.PingObject(controller);

            EditorUtility.DisplayDialog("Hero movement controller created",
                "Controller created from assigned clips. Connect the documented parameters from the player controller, inspect transition priority, and test in Play Mode before use.", "OK");
        }

        private static void AddParameters(AnimatorController controller)
        {
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveStart", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("MoveStop", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("TurnLeft", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("TurnRight", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Hit", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("Dodge", AnimatorControllerParameterType.Trigger);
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
            tree.AddChild(idle, 0f);
            tree.AddChild(walk, 0.45f);
            tree.AddChild(run, 1f);
            AssetDatabase.AddObjectToAsset(tree, controller);
            return tree;
        }

        private AnimatorState AddState(AnimatorStateMachine machine, string stateName, Motion motion)
        {
            AnimatorState state = machine.AddState(stateName);
            state.motion = motion;
            return state;
        }

        private void AddAnyStateTrigger(AnimatorStateMachine machine, AnimatorState destination, string parameter)
        {
            AnimatorStateTransition transition = machine.AddAnyStateTransition(destination);
            transition.hasExitTime = false;
            transition.duration = transitionSeconds;
            transition.AddCondition(AnimatorConditionMode.If, 0f, parameter);
        }

        private void AddExitToLocomotion(AnimatorState source, AnimatorState destination)
        {
            AnimatorStateTransition transition = source.AddTransition(destination);
            transition.hasExitTime = true;
            transition.exitTime = 0.9f;
            transition.duration = transitionSeconds;
        }
    }
}
#endif
