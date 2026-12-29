using UnityEngine;

/// <summary>
/// Optional climb/swim mode adapter. Add beside RiyzoneController and
/// configure trigger volumes with RiyzoneTraversalZone.
/// Mobile UI should forward joystick values to SetTraversalInput as well.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class RiyzoneTraversalController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RiyzoneController groundController;
    [SerializeField] private RiyzoneAnimationDriver animationDriver;
    [SerializeField] private Transform cameraTransform;

    [Header("Traversal Speeds")]
    [SerializeField, Min(0.1f)] private float climbSpeed = 2.2f;
    [SerializeField, Min(0.1f)] private float swimSpeed = 3f;
    [SerializeField, Min(0f)] private float swimVerticalSpeed = 2f;

    private CharacterController characterController;
    private RiyzoneTraversalType? activeMode;
    private Vector2 traversalInput;

    public bool IsClimbing => activeMode == RiyzoneTraversalType.Climb;
    public bool IsSwimming => activeMode == RiyzoneTraversalType.Swim;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        if (groundController == null) groundController = GetComponent<RiyzoneController>();
        if (animationDriver == null) animationDriver = GetComponent<RiyzoneAnimationDriver>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        if (!activeMode.HasValue) return;

        Vector3 direction;
        float speed;

        if (activeMode.Value == RiyzoneTraversalType.Climb)
        {
            Vector3 right = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
                : transform.right;
            direction = right * traversalInput.x + Vector3.up * traversalInput.y;
            speed = climbSpeed;
        }
        else
        {
            Vector3 forward = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
                : transform.forward;
            Vector3 right = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
                : transform.right;
            direction = forward * traversalInput.y + right * traversalInput.x;
            direction.y = traversalInput.y * swimVerticalSpeed;
            speed = swimSpeed;
        }

        direction = Vector3.ClampMagnitude(direction, 1f);
        characterController.Move(direction * speed * Time.deltaTime);

        Vector3 faceDirection = new Vector3(direction.x, 0f, direction.z);
        if (faceDirection.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(faceDirection), 8f * Time.deltaTime);

        if (animationDriver != null)
            animationDriver.SetTraversalState(IsClimbing, IsSwimming);
    }

    public void SetTraversalInput(Vector2 input)
    {
        traversalInput = Vector2.ClampMagnitude(input, 1f);
    }

    private void OnTriggerEnter(Collider other)
    {
        RiyzoneTraversalZone zone = other.GetComponent<RiyzoneTraversalZone>();
        if (zone != null) EnterMode(zone.Type);
    }

    private void OnTriggerExit(Collider other)
    {
        RiyzoneTraversalZone zone = other.GetComponent<RiyzoneTraversalZone>();
        if (zone != null && activeMode == zone.Type) ExitMode();
    }

    private void EnterMode(RiyzoneTraversalType type)
    {
        activeMode = type;
        traversalInput = Vector2.zero;
        if (groundController != null) groundController.enabled = false;
        if (animationDriver != null) animationDriver.SetTraversalState(IsClimbing, IsSwimming);
    }

    private void ExitMode()
    {
        activeMode = null;
        traversalInput = Vector2.zero;
        if (groundController != null) groundController.enabled = true;
        if (animationDriver != null) animationDriver.SetTraversalState(false, false);
    }
}
