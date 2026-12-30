using UnityEngine;

/// <summary>
/// Procedural motion layer for an original Veyrwing rig.
/// Assign the membrane pivots, body pivot and tail pivot in the Inspector.
/// This drives transforms only; it does not create a mesh, skeleton or animation clips.
/// </summary>
public sealed class VeyrwingProceduralFlightMotion : MonoBehaviour
{
    [Header("Rig Pivots")]
    [SerializeField] private Transform leftMembrane;
    [SerializeField] private Transform rightMembrane;
    [SerializeField] private Transform bodyPivot;
    [SerializeField] private Transform tailPivot;

    [Header("Motion")]
    [SerializeField, Min(0.1f)] private float flapFrequency = 1.35f;
    [SerializeField, Range(0f, 45f)] private float flapAngle = 22f;
    [SerializeField, Range(0f, 30f)] private float bodyBankAngle = 14f;
    [SerializeField, Range(0f, 25f)] private float bodyPitchAngle = 9f;
    [SerializeField, Min(0.1f)] private float blendSpeed = 3f;

    private Quaternion leftRest, rightRest, bodyRest, tailRest;
    private bool restCaptured;
    private bool inFlight;
    private bool landing;
    private float speed;
    private float turn;
    private float lift;
    private float blend;
    private float phase;

    private void Awake() => CaptureRestPose();

    private void CaptureRestPose()
    {
        if (leftMembrane != null) leftRest = leftMembrane.localRotation;
        if (rightMembrane != null) rightRest = rightMembrane.localRotation;
        if (bodyPivot != null) bodyRest = bodyPivot.localRotation;
        if (tailPivot != null) tailRest = tailPivot.localRotation;
        restCaptured = true;
    }

    public void SetFlightMotion(bool flying, float currentSpeed, float turnInput,
        float verticalInput, bool landingRequested)
    {
        inFlight = flying;
        speed = Mathf.Max(0f, currentSpeed);
        turn = Mathf.Clamp(turnInput, -1f, 1f);
        lift = Mathf.Clamp(verticalInput, -1f, 1f);
        landing = landingRequested;
    }

    private void LateUpdate()
    {
        if (!restCaptured) CaptureRestPose();
        float targetBlend = inFlight ? 1f : 0f;
        blend = Mathf.MoveTowards(blend, targetBlend, blendSpeed * Time.deltaTime);
        phase += Time.deltaTime * flapFrequency * Mathf.Lerp(0.45f, 1.5f,
            Mathf.InverseLerp(0f, 12f, speed));

        float flap = Mathf.Sin(phase * Mathf.PI * 2f) * flapAngle * blend;
        float asymmetry = turn * 7f * blend;
        if (leftMembrane != null)
            leftMembrane.localRotation = leftRest * Quaternion.Euler(flap + asymmetry, 0f, -flap * 0.18f);
        if (rightMembrane != null)
            rightMembrane.localRotation = rightRest * Quaternion.Euler(flap - asymmetry, 0f, flap * 0.18f);

        float bank = -turn * bodyBankAngle * blend;
        float pitch = (-lift * bodyPitchAngle + (landing ? 5f : 0f)) * blend;
        if (bodyPivot != null)
            bodyPivot.localRotation = Quaternion.Slerp(bodyPivot.localRotation,
                bodyRest * Quaternion.Euler(pitch, 0f, bank), Time.deltaTime * 5f);

        if (tailPivot != null)
        {
            Quaternion targetTail = tailRest * Quaternion.Euler(0f,
                Mathf.Sin(Time.time * 1.2f) * 5f * blend, turn * 9f * blend);
            tailPivot.localRotation = Quaternion.Slerp(tailPivot.localRotation,
                targetTail, Time.deltaTime * 3f);
        }
    }
}
