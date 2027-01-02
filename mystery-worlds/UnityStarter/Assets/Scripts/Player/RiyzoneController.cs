using UnityEngine;

/// <summary>
/// First-pass RIYZONE movement controller for the MYSTERY WORLDS prototype.
/// Requires a CharacterController component on the player.
/// Mobile UI can call SetMoveInput(), JumpPressed(), and JumpReleased().
/// Desktop testing uses the legacy Horizontal/Vertical input axes.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class RiyzoneController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float walkSpeed = 3.5f;
    [SerializeField, Min(0f)] private float runSpeed = 6f;
    [SerializeField, Min(0f)] private float rotationSpeed = 12f;
    [SerializeField, Min(0f)] private float gravity = 22f;
    [SerializeField, Min(0f)] private float jumpHeight = 1.25f;

    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    private CharacterController characterController;
    private FantasyBattleVitals battleVitals;
    private Vector2 mobileMoveInput;
    private float verticalVelocity;
    private bool mobileJumpQueued;
    private bool mobileRunHeld;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        battleVitals = GetComponent<FantasyBattleVitals>();
        if (battleVitals == null)
            battleVitals = GetComponentInParent<FantasyBattleVitals>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        // Eliminated players stay in spectator state and cannot move or jump.
        if (battleVitals != null && battleVitals.IsEliminated)
        {
            mobileMoveInput = Vector2.zero;
            mobileJumpQueued = false;
            mobileRunHeld = false;
            return;
        }

        Vector2 input = ReadMoveInput();
        Vector3 moveDirection = GetCameraRelativeDirection(input);
        bool run = mobileRunHeld || Input.GetKey(KeyCode.LeftShift);

        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        if (characterController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (ConsumeJump() && characterController.isGrounded)
            verticalVelocity = Mathf.Sqrt(jumpHeight * 2f * gravity);

        verticalVelocity -= gravity * Time.deltaTime;

        float powerMultiplier = battleVitals != null ? battleVitals.SpeedMultiplier : 1f;
        float speed = (run ? runSpeed : walkSpeed) * Mathf.Max(0.1f, powerMultiplier);
        Vector3 velocity = moveDirection * speed;
        velocity.y = verticalVelocity;
        characterController.Move(velocity * Time.deltaTime);
    }

    private Vector2 ReadMoveInput()
    {
        if (mobileMoveInput.sqrMagnitude > 0.001f)
            return Vector2.ClampMagnitude(mobileMoveInput, 1f);

#if UNITY_EDITOR || UNITY_STANDALONE
        return Vector2.ClampMagnitude(
            new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
#else
        return mobileMoveInput;
#endif
    }

    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        Vector3 forward = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
            : Vector3.forward;
        Vector3 right = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
            : Vector3.right;

        return Vector3.ClampMagnitude(forward * input.y + right * input.x, 1f);
    }

    private bool ConsumeJump()
    {
        bool pressed = mobileJumpQueued;
        mobileJumpQueued = false;
#if UNITY_EDITOR || UNITY_STANDALONE
        pressed |= Input.GetButtonDown("Jump");
#endif
        return pressed;
    }

    // Connect a mobile joystick's normalized X/Y values to this method.
    public void SetMoveInput(Vector2 input) => mobileMoveInput = Vector2.ClampMagnitude(input, 1f);

    // Connect the mobile jump button's PointerDown/Click event to this method.
    public void JumpPressed() => mobileJumpQueued = true;

    // Connect the mobile run button's PointerDown and PointerUp events.
    public void SetRunHeld(bool held) => mobileRunHeld = held;
}
