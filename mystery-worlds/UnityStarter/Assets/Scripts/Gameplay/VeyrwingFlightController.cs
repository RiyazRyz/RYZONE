using UnityEngine;

/// <summary>
/// First isolated Veyrwing flight prototype.
/// Attach to the player. Assign the creature root and rider seat anchor in the Inspector.
/// This controller does not create a creature model, rig, animations or AI.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public sealed class VeyrwingFlightController : MonoBehaviour
{
    [Header("Creature References")]
    [SerializeField] private Transform creatureRoot;
    [SerializeField] private Transform riderSeat;
    [SerializeField] private RiyzoneCameraFollow followCamera;

    [Header("Mount")]
    [SerializeField, Min(0.5f)] private float mountRange = 3f;
    [SerializeField] private bool creatureAcceptsRider;

    [Header("Flight")]
    [SerializeField, Min(0f)] private float forwardSpeed = 8f;
    [SerializeField, Min(0f)] private float climbSpeed = 3f;
    [SerializeField, Min(0f)] private float turnSpeed = 55f;
    [SerializeField, Min(0f)] private float acceleration = 5f;
    [SerializeField, Min(0f)] private float landingSpeed = 2.5f;
    [SerializeField, Min(0f)] private float groundCheckDistance = 1.5f;
    [SerializeField] private LayerMask groundLayers = ~0;
    [Header("Wind Response")]
    [SerializeField, Min(0f)] private float windInfluence = 0.8f;
    [SerializeField, Min(0f)] private float updraftInfluence = 1f;
    [SerializeField, Min(0f)] private float maxWindSpeed = 5f;
    [SerializeField, Min(0f)] private float maxUpdraftSpeed = 3f;

    private CharacterController playerController;
    private RiyzoneController groundController;
    private Vector2 steeringInput;
    private float verticalInput;
    private float currentSpeed;
    private bool mounted;
    private bool landingRequested;
    private VeyrwingProceduralFlightMotion creatureMotion;
    private VeyrwingFlightAudio creatureAudio;
    private VeyrwingAmbientBehaviour ambientBehaviour;
    private VeyrwingObstacleAwareness obstacleAwareness;

    public bool IsMounted => mounted;
    public bool IsLanding => landingRequested;

    private void Awake()
    {
        playerController = GetComponent<CharacterController>();
        groundController = GetComponent<RiyzoneController>();
    }

    private void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        if (mounted)
        {
            steeringInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            verticalInput = (Input.GetKey(KeyCode.Space) ? 1f : 0f) -
                            (Input.GetKey(KeyCode.LeftControl) ? 1f : 0f);
            if (Input.GetKeyDown(KeyCode.G)) RequestSafeLanding();
        }
#endif
        if (mounted) UpdateFlight();
    }

    /// <summary>Assign the creature and seat from its bonding component.</summary>
    public void ConfigureMount(Transform root, Transform seat)
    {
        creatureRoot = root;
        riderSeat = seat;
        creatureMotion = root != null ? root.GetComponent<VeyrwingProceduralFlightMotion>() : null;
        creatureAudio = root != null ? root.GetComponent<VeyrwingFlightAudio>() : null;
        ambientBehaviour = root != null ? root.GetComponent<VeyrwingAmbientBehaviour>() : null;
        obstacleAwareness = root != null ? root.GetComponent<VeyrwingObstacleAwareness>() : null;
    }

    /// <summary>Allow mounting only after the creature's acceptance behaviour confirms consent.</summary>
    public void SetCreatureAcceptsRider(bool accepts) => creatureAcceptsRider = accepts;

    public bool TryMount()
    {
        if (mounted || creatureRoot == null || riderSeat == null || !creatureAcceptsRider)
            return false;
        if (Vector3.Distance(transform.position, riderSeat.position) > mountRange)
            return false;

        mounted = true;
        if (ambientBehaviour != null) ambientBehaviour.SetMountedOrFlying(true);
        landingRequested = false;
        currentSpeed = 0f;
        if (groundController != null) groundController.enabled = false;
        playerController.enabled = false;
        transform.SetParent(riderSeat, true);
        SnapRiderToSeat();
        if (followCamera != null) followCamera.SetTarget(creatureRoot);
        return true;
    }

    public void SetSteeringInput(Vector2 input) =>
        steeringInput = Vector2.ClampMagnitude(input, 1f);

    public void SetVerticalInput(float input) =>
        verticalInput = Mathf.Clamp(input, -1f, 1f);

    public void RequestSafeLanding()
    {
        if (mounted) landingRequested = true;
    }

    private void UpdateFlight()
    {
        if (creatureRoot == null || riderSeat == null) { DismountSafely(); return; }

        float guidedSpeed = forwardSpeed * Mathf.Clamp(1f + steeringInput.y * 0.35f, 0.55f, 1.35f);
        float obstacleSpeedFactor = obstacleAwareness != null
            ? obstacleAwareness.GetSpeedFactor(creatureRoot.forward) : 1f;
        float targetSpeed = landingRequested ? landingSpeed : guidedSpeed * obstacleSpeedFactor;
        currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);

        creatureRoot.Rotate(Vector3.up, steeringInput.x * turnSpeed * Time.deltaTime, Space.World);
        Vector3 forward = creatureRoot.forward * currentSpeed;
        float lift = landingRequested ? -climbSpeed * 0.45f : verticalInput * climbSpeed;
        Vector3 windVelocity = VeyrwingWindZone.SampleWindAt(creatureRoot.position);
        Vector3 horizontalWind = Vector3.ProjectOnPlane(windVelocity, Vector3.up) * windInfluence;
        horizontalWind = Vector3.ClampMagnitude(horizontalWind, maxWindSpeed);
        float updraft = Mathf.Clamp(windVelocity.y * updraftInfluence, -maxUpdraftSpeed, maxUpdraftSpeed);
        Vector3 motion = forward + horizontalWind + Vector3.up * (lift + updraft);

        if (landingRequested && IsGroundNear() && Mathf.Abs(lift) < climbSpeed * 0.5f)
        {
            DismountSafely();
            return;
        }

        creatureRoot.position += motion * Time.deltaTime;
        if (creatureMotion != null)
            creatureMotion.SetFlightMotion(true, currentSpeed, steeringInput.x, verticalInput, landingRequested);
        if (creatureAudio != null)
            creatureAudio.SetFlightAudio(true, currentSpeed, landingRequested);
        SnapRiderToSeat();
    }

    private bool IsGroundNear()
    {
        Vector3 origin = creatureRoot.position + Vector3.up * 0.25f;
        return Physics.Raycast(origin, Vector3.down, groundCheckDistance, groundLayers,
            QueryTriggerInteraction.Ignore);
    }

    private void SnapRiderToSeat()
    {
        if (riderSeat == null) return;
        transform.position = riderSeat.position;
        transform.rotation = riderSeat.rotation;
    }

    private void DismountSafely()
    {
        mounted = false;
        if (ambientBehaviour != null) ambientBehaviour.SetMountedOrFlying(false);
        if (creatureMotion != null) creatureMotion.SetFlightMotion(false, 0f, 0f, 0f, false);
        if (creatureAudio != null) creatureAudio.SetFlightAudio(false, 0f, false);
        landingRequested = false;
        steeringInput = Vector2.zero;
        verticalInput = 0f;
        transform.SetParent(null, true);
        playerController.enabled = true;
        if (groundController != null) groundController.enabled = true;
        if (followCamera != null) followCamera.SetTarget(transform);
    }
}
