using UnityEngine;

/// <summary>
/// Lightweight first-pass acceptance behaviour for the Veyrwing prototype.
/// Attach to the creature root and assign its rider seat and nearby player.
/// This is a simple interaction gate, not final creature AI or animation.
/// </summary>
public sealed class VeyrwingBondingBehaviour : MonoBehaviour
{
    [SerializeField] private VeyrwingFlightController riderController;
    [SerializeField] private Transform riderSeat;
    [SerializeField, Min(0.5f)] private float bondingRange = 3f;
    [SerializeField] private bool accepted;
    [SerializeField] private bool requireCalmApproach = true;
    [SerializeField, Min(0f)] private float calmSpeedLimit = 1.2f;

    public bool Accepted => accepted;

    private void Awake()
    {
        if (riderController == null)
            riderController = FindObjectOfType<VeyrwingFlightController>();
        if (riderSeat == null)
        {
            Transform existing = transform.Find("RiderAnchors/Seat");
            if (existing != null) riderSeat = existing;
        }
        if (riderController != null)
            riderController.SetCreatureAcceptsRider(false);
    }

    private void Update()
    {
        if (accepted || riderController == null || riderSeat == null) return;

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetKeyDown(KeyCode.E)) TryBond();
#endif
    }

    /// <summary>Called by the mobile INTERACT button or desktop E key.</summary>
    public bool TryBond()
    {
        if (accepted || riderController == null || riderSeat == null) return false;
        if (Vector3.Distance(riderController.transform.position, transform.position) > bondingRange)
            return false;

        if (requireCalmApproach)
        {
            Vector3 playerVelocity = riderController.GetComponent<CharacterController>() != null
                ? riderController.GetComponent<CharacterController>().velocity
                : Vector3.zero;
            if (playerVelocity.magnitude > calmSpeedLimit) return false;
        }

        accepted = true;
        riderController.ConfigureMount(transform, riderSeat);
        riderController.SetCreatureAcceptsRider(true);
        bool mounted = riderController.TryMount();
        if (mounted)
        {
            VeyrwingFlightAudio audio = GetComponent<VeyrwingFlightAudio>();
            if (audio != null) audio.PlayCreatureCall();
        }
        return mounted;
    }

    public void ResetAcceptance()
    {
        accepted = false;
        if (riderController != null)
            riderController.SetCreatureAcceptsRider(false);
    }
}
