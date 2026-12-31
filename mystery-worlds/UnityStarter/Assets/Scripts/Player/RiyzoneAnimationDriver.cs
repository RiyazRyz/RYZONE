using UnityEngine;

/// <summary>
/// Bridges CharacterController movement to an Animator.
/// Add an Animator with a controller containing Speed, Grounded,
/// VerticalSpeed and Jump parameters (or change the names below).
/// Animation clips/controller are project-specific and are not bundled.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class RiyzoneAnimationDriver : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private CharacterController characterController;
    [SerializeField, Min(0.01f)] private float speedDampTime = 0.12f;
    [SerializeField] private string speedParameter = "Speed";
    [SerializeField] private string groundedParameter = "IsGrounded";
    [SerializeField] private string verticalSpeedParameter = "VerticalSpeed";
    [SerializeField] private string jumpTrigger = "Jump";
    [SerializeField] private string climbingParameter = "Climbing";
    [SerializeField] private string swimmingParameter = "Swimming";

    private int speedHash;
    private int groundedHash;
    private int verticalSpeedHash;
    private int jumpHash;
    private int climbingHash;
    private int swimmingHash;
    private bool wasGrounded;

    private void Awake()
    {
        if (characterController == null) characterController = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        speedHash = Animator.StringToHash(speedParameter);
        groundedHash = Animator.StringToHash(groundedParameter);
        verticalSpeedHash = Animator.StringToHash(verticalSpeedParameter);
        jumpHash = Animator.StringToHash(jumpTrigger);
        climbingHash = Animator.StringToHash(climbingParameter);
        swimmingHash = Animator.StringToHash(swimmingParameter);

        wasGrounded = characterController != null && characterController.isGrounded;
        if (animator == null)
            Debug.LogWarning("RiyzoneAnimationDriver: assign an Animator to enable character animation.", this);
    }

    private void Update()
    {
        if (animator == null || characterController == null) return;

        Vector3 velocity = characterController.velocity;
        Vector3 horizontalVelocity = Vector3.ProjectOnPlane(velocity, Vector3.up);
        float normalizedSpeed = Mathf.Clamp01(horizontalVelocity.magnitude / 6f);
        bool grounded = characterController.isGrounded;

        animator.SetFloat(speedHash, normalizedSpeed, speedDampTime, Time.deltaTime);
        animator.SetBool(groundedHash, grounded);
        animator.SetFloat(verticalSpeedHash, velocity.y);

        if (wasGrounded && !grounded && velocity.y > 0.1f)
            animator.SetTrigger(jumpHash);

        wasGrounded = grounded;
    }

    /// <summary>Optional traversal states; add matching bools to the Animator Controller.</summary>
    public void SetTraversalState(bool climbing, bool swimming)
    {
        if (animator == null) return;
        animator.SetBool(climbingHash, climbing);
        animator.SetBool(swimmingHash, swimming);
    }
}
