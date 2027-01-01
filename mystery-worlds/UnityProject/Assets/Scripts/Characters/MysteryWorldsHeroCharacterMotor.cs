using UnityEngine;

namespace MysteryWorlds.Characters
{
    /// <summary>
    /// Mobile-friendly third-person character motor.
    /// Receives joystick values from a UI input adapter; it does not create UI or read device input.
    /// CharacterController is the sole movement authority; Animator root motion must remain disabled.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class MysteryWorldsHeroCharacterMotor : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterController characterController;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private MysteryWorldsHeroAnimatorParameterDriver animatorDriver;

        [Header("Movement")]
        [SerializeField, Min(0.1f)] private float walkSpeed = 2.2f;
        [SerializeField, Min(0.1f)] private float runSpeed = 4.6f;
        [SerializeField, Min(0.1f)] private float rotationDegreesPerSecond = 720f;
        [SerializeField, Min(0.1f)] private float acceleration = 18f;
        [SerializeField, Min(0.1f)] private float deceleration = 22f;

        [Header("Jump and Gravity")]
        [SerializeField, Min(0f)] private float jumpHeight = 1.15f;
        [SerializeField, Min(0.1f)] private float gravity = 22f;
        [SerializeField, Min(0f)] private float groundedStickVelocity = 2f;

        private Vector2 moveInput;
        private bool runHeld;
        private bool jumpQueued;
        private Vector3 planarVelocity;
        private float verticalVelocity;
        private bool wasMoving;
        private int lastTurnSign;

        public bool IsGrounded { get { return characterController != null && characterController.isGrounded; } }
        public float CurrentSpeed { get { return planarVelocity.magnitude; } }

        private void Reset()
        {
            characterController = GetComponent<CharacterController>();
            animatorDriver = GetComponent<MysteryWorldsHeroAnimatorParameterDriver>();
        }

        private void Awake()
        {
            if (characterController == null)
                characterController = GetComponent<CharacterController>();

            if (characterController == null)
            {
                Debug.LogError("Hero motor requires a CharacterController.", this);
                enabled = false;
                return;
            }

            if (animatorDriver == null)
                animatorDriver = GetComponent<MysteryWorldsHeroAnimatorParameterDriver>();
        }

        /// <summary>Feed normalized joystick input in the range -1..1 from a mobile UI adapter.</summary>
        public void SetMoveInput(Vector2 value)
        {
            moveInput = Vector2.ClampMagnitude(value, 1f);
        }

        public void SetRunHeld(bool value) { runHeld = value; }

        /// <summary>Supply the gameplay camera transform; camera pitch is ignored for ground movement.</summary>
        public void SetCameraTransform(Transform value) { cameraTransform = value; }

        /// <summary>Queue one jump; it is consumed only when the CharacterController is grounded.</summary>
        public void RequestJump() { jumpQueued = true; }

        private void Update()
        {
            if (characterController == null)
                return;

            float dt = Time.deltaTime;
            Vector3 desiredDirection = GetCameraRelativeDirection(moveInput);
            float inputMagnitude = Mathf.Clamp01(moveInput.magnitude);
            float targetSpeed = (runHeld ? runSpeed : walkSpeed) * inputMagnitude;
            Vector3 desiredPlanarVelocity = desiredDirection * targetSpeed;

            float rate = inputMagnitude > 0.01f ? acceleration : deceleration;
            planarVelocity = Vector3.MoveTowards(planarVelocity, desiredPlanarVelocity, rate * dt);

            float turnAngle = desiredDirection.sqrMagnitude > 0.0001f
                ? Vector3.SignedAngle(transform.forward, desiredDirection, Vector3.up)
                : 0f;

            if (desiredDirection.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(desiredDirection, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, targetRotation, rotationDegreesPerSecond * dt);
            }

            bool groundedBeforeMove = characterController.isGrounded;
            if (groundedBeforeMove && verticalVelocity < 0f)
                verticalVelocity = -groundedStickVelocity;

            if (jumpQueued)
            {
                if (groundedBeforeMove)
                {
                    verticalVelocity = Mathf.Sqrt(2f * gravity * jumpHeight);
                    if (animatorDriver != null)
                        animatorDriver.NotifyJump();
                }
                jumpQueued = false;
            }

            verticalVelocity -= gravity * dt;
            Vector3 frameVelocity = planarVelocity + Vector3.up * verticalVelocity;
            characterController.Move(frameVelocity * dt);

            bool movingNow = planarVelocity.sqrMagnitude > 0.01f;
            if (animatorDriver != null)
            {
                float normalizedSpeed = runSpeed > 0f
                    ? Mathf.Clamp01(planarVelocity.magnitude / runSpeed)
                    : 0f;

                animatorDriver.SetMovement(
                    normalizedSpeed,
                    characterController.isGrounded,
                    verticalVelocity);

                if (movingNow && !wasMoving)
                    animatorDriver.NotifyMoveStarted();
                else if (!movingNow && wasMoving)
                    animatorDriver.NotifyMoveStopped();

                int turnSign = movingNow && Mathf.Abs(turnAngle) > 35f
                    ? (turnAngle > 0f ? 1 : -1)
                    : 0;

                if (turnSign != 0 && turnSign != lastTurnSign)
                {
                    if (turnSign > 0) animatorDriver.NotifyTurnRight();
                    else animatorDriver.NotifyTurnLeft();
                }
                lastTurnSign = turnSign;
            }

            wasMoving = movingNow;
        }

        private Vector3 GetCameraRelativeDirection(Vector2 input)
        {
            Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;

            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 direction = forward * input.y + right * input.x;
            return direction.sqrMagnitude > 1f ? direction.normalized : direction;
        }
    }
}
