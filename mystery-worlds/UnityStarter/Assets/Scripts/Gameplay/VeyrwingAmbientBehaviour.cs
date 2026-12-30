using UnityEngine;

/// <summary>
/// Day/night-aware, non-hostile ambient behaviour for the original Veyrwing.
/// Assign a sun light, head-look pivot, breathing pivot and player target.
/// </summary>
public sealed class VeyrwingAmbientBehaviour : MonoBehaviour
{
    [Header("Environment")]
    [SerializeField] private Light sunLight;
    [SerializeField, Range(0f, 1f)] private float daylightOverride = 1f;
    [SerializeField] private bool useSunLight = true;

    [Header("Creature Rig")]
    [SerializeField] private Transform headLookPivot;
    [SerializeField] private Transform breathingPivot;
    [SerializeField] private Transform playerTarget;

    [Header("Natural Behaviour")]
    [SerializeField, Min(1f)] private float awarenessRange = 12f;
    [SerializeField, Min(0.1f)] private float headTurnSpeed = 2f;
    [SerializeField, Range(0f, 20f)] private float headLookAngle = 12f;
    [SerializeField, Range(0f, 0.08f)] private float breathingAmount = 0.025f;
    [SerializeField, Min(0.1f)] private float breathingFrequency = 0.7f;

    private Quaternion headRest;
    private Vector3 breathingRestScale;
    private bool hasHead;
    private bool hasBreathing;
    private bool mountedOrFlying;
    private float alertBlend;
    private float daylight = 1f;

    public float Daylight => daylight;

    private void Awake()
    {
        if (headLookPivot != null) { headRest = headLookPivot.localRotation; hasHead = true; }
        if (breathingPivot != null) { breathingRestScale = breathingPivot.localScale; hasBreathing = true; }
        if (playerTarget == null)
        {
            VeyrwingFlightController controller = FindObjectOfType<VeyrwingFlightController>();
            if (controller != null) playerTarget = controller.transform;
        }
    }

    public void SetMountedOrFlying(bool value) => mountedOrFlying = value;

    public void SetDaylight(float normalizedDaylight)
    {
        daylightOverride = Mathf.Clamp01(normalizedDaylight);
        useSunLight = false;
    }

    private void Update()
    {
        daylight = daylightOverride;
        if (useSunLight && sunLight != null)
        {
            float sunElevation = -sunLight.transform.forward.y;
            daylight = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.12f, 0.22f, sunElevation));
        }

        float distance = playerTarget != null
            ? Vector3.Distance(transform.position, playerTarget.position)
            : float.MaxValue;
        bool nearby = !mountedOrFlying && distance <= awarenessRange;
        float nightAlert = 1f - daylight;
        float targetAlert = nearby ? Mathf.Lerp(0.35f, 0.8f, nightAlert) : nightAlert * 0.18f;
        alertBlend = Mathf.MoveTowards(alertBlend, targetAlert, Time.deltaTime * 0.6f);

        if (hasHead)
        {
            float scan = Mathf.Sin(Time.time * Mathf.Lerp(0.35f, 0.85f, nightAlert)) * headLookAngle * 0.35f;
            float look = nearby ? Mathf.Clamp(
                Vector3.SignedAngle(transform.forward,
                    (playerTarget.position - headLookPivot.position).normalized, Vector3.up),
                -headLookAngle, headLookAngle) : scan;
            Quaternion target = headRest * Quaternion.Euler(0f, Mathf.Lerp(scan, look, alertBlend), 0f);
            headLookPivot.localRotation = Quaternion.Slerp(headLookPivot.localRotation,
                target, Time.deltaTime * headTurnSpeed);
        }

        if (hasBreathing)
        {
            float breath = Mathf.Sin(Time.time * breathingFrequency * Mathf.PI * 2f);
            float amount = breathingAmount * breath * (mountedOrFlying ? 0.35f : 1f);
            breathingPivot.localScale = new Vector3(
                breathingRestScale.x * (1f + amount),
                breathingRestScale.y * (1f + amount),
                breathingRestScale.z * (1f - amount * 0.35f));
        }
    }
}
