using UnityEngine;
using UnityEngine.InputSystem;
using MysteryWorlds.Runtime;

/// <summary>
/// Camera-relative third-person movement for MYSTERY WORLDS.
/// Add to a player root with CharacterController and Animator.
/// Mobile UI can call SetMoveInput and RequestJump from its touch controls.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class MysteryWorldsThirdPersonController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;
    [SerializeField] private MysteryWorldsPlayerLives playerLives;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float walkSpeed = 3.2f;
    [SerializeField, Min(0f)] private float runSpeed = 5.4f;
    [SerializeField, Min(0.1f)] private float turnSpeed = 14f;
    [SerializeField, Min(0f)] private float animationDampTime = 0.12f;
    [SerializeField, Min(0f)] private float jumpHeight = 1.15f;
    [SerializeField] private float gravity = -22f;

    [Header("Dodge Movement")]
    [SerializeField, Min(0f)] private float dodgeSpeed = 7f;
    [SerializeField, Min(0.05f)] private float dodgeDuration = 0.22f;

    private CharacterController characterController;
    private Vector2 mobileMoveInput;
    private bool mobileRunHeld;
    private bool jumpQueued;
    private float verticalVelocity;
    private float dodgeTimeRemaining;
    private Vector3 dodgeDirection;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int GroundedHash = Animator.StringToHash("IsGrounded");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int DodgeHash = Animator.StringToHash("Dodge");
    private bool hasDodgeParameter;

    private void OnValidate()
    {
        // The jump equation requires downward (negative) gravity.
        gravity = Mathf.Min(-0.01f, gravity);
        walkSpeed = Mathf.Max(0f, walkSpeed);
        runSpeed = Mathf.Max(0f, runSpeed);
        turnSpeed = Mathf.Max(0.1f, turnSpeed);
        animationDampTime = Mathf.Max(0f, animationDampTime);
        jumpHeight = Mathf.Max(0f, jumpHeight);
        dodgeSpeed = Mathf.Max(0f, dodgeSpeed);
        dodgeDuration = Mathf.Max(0.05f, dodgeDuration);
    }

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        if (playerLives == null)
            playerLives = GetComponent<MysteryWorldsPlayerLives>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        // CharacterController owns translation; root motion would compete with it.
        if (animator != null)
        {
            animator.applyRootMotion = false;
            foreach (AnimatorControllerParameter parameter in animator.parameters)
                if (parameter.name == "Dodge" && parameter.type == AnimatorControllerParameterType.Trigger)
                    hasDodgeParameter = true;
        }
    }

    /// <summary>Connect a virtual joystick; values should be in the -1..1 range.</summary>
    public void SetMoveInput(Vector2 value)
    {
        mobileMoveInput = Vector2.ClampMagnitude(value, 1f);
    }

    /// <summary>Connect the mobile jump button.</summary>
    public void RequestJump()
    {
        // Do not queue a jump that fires unexpectedly after a dodge finishes.
        if (dodgeTimeRemaining > 0f) return;
        jumpQueued = true;
    }

    /// <summary>Begin a short directional dodge burst; wire from the accepted dodge event.</summary>
    public void RequestDodge()
    {
        if (playerLives == null || !playerLives.CanContinue ||
            dodgeDuration <= 0f || dodgeSpeed <= 0f || dodgeTimeRemaining > 0f)
            return;

        // Dodge takes temporary priority over jump; discard any pending jump edge.
        jumpQueued = false;
        Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
        Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        Vector3 inputDirection = forward * mobileMoveInput.y + right * mobileMoveInput.x;
        dodgeDirection = inputDirection.sqrMagnitude > 0.001f ? inputDirection.normalized : transform.forward;
        dodgeTimeRemaining = dodgeDuration;
        if (animator != null && hasDodgeParameter)
            animator.SetTrigger(DodgeHash);
    }

    /// <summary>Hold to run from a mobile touch control.</summary>
    public void SetRunInput(bool held)
    {
        mobileRunHeld = held;
    }

    private void Update()
    {
        // A zero-life player must remain inactive even if an Inspector UnityEvent
        // was not wired. The recovery bridge may re-enable this component later.
        if (playerLives != null && !playerLives.CanContinue)
        {
            mobileMoveInput = Vector2.zero;
            mobileRunHeld = false;
            jumpQueued = false;
            dodgeTimeRemaining = 0f;
            verticalVelocity = 0f;
            if (animator != null)
            {
                animator.SetFloat(SpeedHash, 0f);
                animator.SetBool(GroundedHash, true);
            }
            return;
        }

        Vector2 input = mobileMoveInput;
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            Vector2 keys = Vector2.zero;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) keys.y += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) keys.y -= 1f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) keys.x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) keys.x += 1f;
            if (keys.sqrMagnitude > 0f) input = Vector2.ClampMagnitude(keys, 1f);
            if (keyboard.spaceKey.wasPressedThisFrame) jumpQueued = true;
        }

        Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
        Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 desiredDirection = forward * input.y + right * input.x;
        if (desiredDirection.sqrMagnitude > 1f)
            desiredDirection.Normalize();

        bool grounded = characterController.isGrounded;
        if (grounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (jumpQueued && grounded && dodgeTimeRemaining <= 0f)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            if (animator != null) animator.SetTrigger(JumpHash);
        }
        jumpQueued = false;
        verticalVelocity += gravity * Time.deltaTime;

        bool keyboardRun = keyboard != null && keyboard.leftShiftKey.isPressed;
        float speed = keyboardRun || mobileRunHeld ? runSpeed : walkSpeed;
        Vector3 horizontalVelocity = desiredDirection * speed;
        if (dodgeTimeRemaining > 0f)
        {
            horizontalVelocity = dodgeDirection * dodgeSpeed;
            dodgeTimeRemaining = Mathf.Max(0f, dodgeTimeRemaining - Time.deltaTime);
        }

        if (desiredDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(desiredDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        characterController.Move(velocity * Time.deltaTime);

        if (animator != null)
        {
            float normalizedSpeed = horizontalVelocity.magnitude / Mathf.Max(runSpeed, 0.01f);
            animator.SetFloat(SpeedHash, normalizedSpeed, animationDampTime, Time.deltaTime);
            animator.SetBool(GroundedHash, characterController.isGrounded);
        }
    }

    private void OnDisable()
    {
        // Prevent stale touch input or a queued jump/dodge from firing after recovery.
        mobileMoveInput = Vector2.zero;
        mobileRunHeld = false;
        jumpQueued = false;
        dodgeTimeRemaining = 0f;
        verticalVelocity = 0f;
    }
}