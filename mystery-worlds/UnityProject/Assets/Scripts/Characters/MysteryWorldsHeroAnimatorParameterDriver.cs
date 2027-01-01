using UnityEngine;

namespace MysteryWorlds.Characters
{
    /// <summary>
    /// Feeds movement telemetry and explicit action events into the Hero Animator.
    /// A movement/controller system must call SetMovement and the action methods.
    /// This component does not read input or move the character.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator))]
    public sealed class MysteryWorldsHeroAnimatorParameterDriver : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator animator;

        [Header("Smoothing")]
        [SerializeField, Min(0f)] private float speedDampTime = 0.12f;
        [SerializeField, Min(0f)] private float verticalSpeedDampTime = 0.08f;

        [Header("Ground State")]
        [SerializeField] private bool initiallyGrounded = true;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int VerticalSpeedHash = Animator.StringToHash("VerticalSpeed");
        private static readonly int MoveStartHash = Animator.StringToHash("MoveStart");
        private static readonly int MoveStopHash = Animator.StringToHash("MoveStop");
        private static readonly int TurnLeftHash = Animator.StringToHash("TurnLeft");
        private static readonly int TurnRightHash = Animator.StringToHash("TurnRight");
        private static readonly int JumpHash = Animator.StringToHash("Jump");
        private static readonly int HitHash = Animator.StringToHash("Hit");

        private bool grounded;
        private bool moving;
        private bool parametersValidated;

        public bool IsReady { get { return animator != null && parametersValidated; } }

        private void Reset()
        {
            animator = GetComponent<Animator>();
        }

        private void Awake()
        {
            if (animator == null)
                animator = GetComponent<Animator>();

            grounded = initiallyGrounded;
            parametersValidated = ValidateParameters();
            if (animator != null && parametersValidated)
            {
                animator.SetBool(IsGroundedHash, grounded);
                animator.SetFloat(SpeedHash, 0f);
                animator.SetFloat(VerticalSpeedHash, 0f);
            }
            else
            {
                Debug.LogWarning(
                    "Hero Animator parameter driver is not ready. Assign the controller built with the MYSTERY WORLDS Hero Movement Controller Builder.",
                    this);
                enabled = false;
            }
        }

        /// <summary>
        /// Call from the character motor. speed01 is normalized: idle 0, walk ~0.45, run 1.
        /// verticalVelocity is world-space vertical velocity in metres per second.
        /// </summary>
        public void SetMovement(float speed01, bool isGrounded, float verticalVelocity)
        {
            if (!IsReady)
                return;

            float normalizedSpeed = Mathf.Clamp01(speed01);
            bool nowMoving = normalizedSpeed > 0.05f;

            animator.SetFloat(SpeedHash, normalizedSpeed, speedDampTime, Time.deltaTime);
            animator.SetBool(IsGroundedHash, isGrounded);
            animator.SetFloat(VerticalSpeedHash, verticalVelocity, verticalSpeedDampTime, Time.deltaTime);

            if (nowMoving && !moving)
                animator.ResetTrigger(MoveStopHash);

            moving = nowMoving;
            grounded = isGrounded;
        }

        public void NotifyMoveStarted()
        {
            if (!IsReady) return;
            animator.ResetTrigger(MoveStopHash);
            animator.SetTrigger(MoveStartHash);
            moving = true;
        }

        public void NotifyMoveStopped()
        {
            if (!IsReady) return;
            animator.ResetTrigger(MoveStartHash);
            animator.SetTrigger(MoveStopHash);
            animator.SetFloat(SpeedHash, 0f, speedDampTime, Time.deltaTime);
            moving = false;
        }

        public void NotifyTurnLeft()
        {
            if (IsReady) animator.SetTrigger(TurnLeftHash);
        }

        public void NotifyTurnRight()
        {
            if (IsReady) animator.SetTrigger(TurnRightHash);
        }

        public void NotifyJump()
        {
            if (!IsReady || !grounded) return;
            animator.ResetTrigger(HitHash);
            animator.SetTrigger(JumpHash);
            grounded = false;
            animator.SetBool(IsGroundedHash, false);
        }

        /// <summary>Use for a non-graphic hit/knockback reaction only.</summary>
        public void NotifyHit()
        {
            if (IsReady) animator.SetTrigger(HitHash);
        }

        private bool ValidateParameters()
        {
            if (animator == null || animator.runtimeAnimatorController == null)
                return false;

            AnimatorControllerParameter[] parameters = animator.parameters;
            return HasParameter(parameters, "Speed", AnimatorControllerParameterType.Float) &&
                   HasParameter(parameters, "IsGrounded", AnimatorControllerParameterType.Bool) &&
                   HasParameter(parameters, "VerticalSpeed", AnimatorControllerParameterType.Float) &&
                   HasParameter(parameters, "MoveStart", AnimatorControllerParameterType.Trigger) &&
                   HasParameter(parameters, "MoveStop", AnimatorControllerParameterType.Trigger) &&
                   HasParameter(parameters, "TurnLeft", AnimatorControllerParameterType.Trigger) &&
                   HasParameter(parameters, "TurnRight", AnimatorControllerParameterType.Trigger) &&
                   HasParameter(parameters, "Jump", AnimatorControllerParameterType.Trigger) &&
                   HasParameter(parameters, "Hit", AnimatorControllerParameterType.Trigger);
        }

        private static bool HasParameter(
            AnimatorControllerParameter[] parameters,
            string parameterName,
            AnimatorControllerParameterType expectedType)
        {
            foreach (AnimatorControllerParameter parameter in parameters)
                if (parameter.name == parameterName && parameter.type == expectedType)
                    return true;

            return false;
        }
    }
}
