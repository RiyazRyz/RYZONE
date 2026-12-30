using UnityEngine;

/// <summary>
/// Drives common Animator parameters from a companion creature's actual movement.
/// Configure matching parameters and animation transitions in the creature prefab.
/// This component does not contain or generate animation clips.
/// </summary>
[DisallowMultipleComponent]
public sealed class MatchCreatureAnimationDriver : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private string speedParameter = "MoveSpeed";
    [SerializeField] private string movingParameter = "IsMoving";
    [SerializeField] private string nearPlayerParameter = "NearPlayer";
    [SerializeField, Min(0.5f)] private float nearPlayerDistance = 3.5f;
    [SerializeField, Min(0.01f)] private float walkSpeed = 1.4f;
    [SerializeField, Min(0.02f)] private float runSpeed = 3.8f;
    [SerializeField, Min(0.01f)] private float smoothing = 8f;
    [SerializeField, Min(0f)] private float idleThreshold = 0.12f;

    private int speedHash;
    private int movingHash;
    private Vector3 previousPosition;
    private float smoothedSpeed;
    private bool hasSpeedParameter;
    private bool hasMovingParameter;
    private bool hasNearPlayerParameter;
    private MatchCreatureFollowTarget followTarget;

    private void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        speedHash = Animator.StringToHash(speedParameter);
        movingHash = Animator.StringToHash(movingParameter);
        previousPosition = transform.position;
        followTarget = GetComponent<MatchCreatureFollowTarget>();

        if (animator != null)
        {
            foreach (AnimatorControllerParameter parameter in animator.parameters)
            {
                if (parameter.nameHash == speedHash && parameter.type == AnimatorControllerParameterType.Float)
                    hasSpeedParameter = true;
                if (parameter.nameHash == movingHash && parameter.type == AnimatorControllerParameterType.Bool)
                    hasMovingParameter = true;
                if (parameter.name == nearPlayerParameter && parameter.type == AnimatorControllerParameterType.Bool)
                    hasNearPlayerParameter = true;
            }
        }
    }

    private void LateUpdate()
    {
        Vector3 delta = transform.position - previousPosition;
        delta.y = 0f;
        float rawSpeed = delta.magnitude / Mathf.Max(Time.deltaTime, 0.0001f);
        previousPosition = transform.position;
        smoothedSpeed = Mathf.Lerp(smoothedSpeed, rawSpeed, 1f - Mathf.Exp(-smoothing * Time.deltaTime));

        if (animator == null) return;
        float normalized = Mathf.InverseLerp(0f, runSpeed, smoothedSpeed);
        if (hasSpeedParameter) animator.SetFloat(speedHash, normalized);
        if (hasMovingParameter) animator.SetBool(movingHash, smoothedSpeed > idleThreshold);
        if (hasNearPlayerParameter && followTarget != null)
            animator.SetBool(nearPlayerParameter, followTarget.Target != null && followTarget.DistanceToTarget <= nearPlayerDistance);
    }

    public bool IsWalking => smoothedSpeed > idleThreshold && smoothedSpeed < runSpeed;
    public bool IsRunning => smoothedSpeed >= runSpeed;
}
