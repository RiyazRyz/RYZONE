using System;
using UnityEngine;

/// <summary>
/// MYSTERY WORLDS avatar motion driver prototype.
/// Drives an Animator using configured parameters. Actual animation clips,
/// rig/avatar compatibility, and Animator Controller setup must be supplied
/// and tested in Unity separately.
/// </summary>
[RequireComponent(typeof(Animator))]
public class AvatarMotionDriver : MonoBehaviour
{
    [Header("Animator parameters (must match the Animator Controller)")]
    [SerializeField] private string moveSpeedParameter = "MoveSpeed";
    [SerializeField] private string groundedParameter = "Grounded";
    [SerializeField] private string jumpTriggerParameter = "Jump";
    [SerializeField] private string emoteTriggerParameter = "Emote";
    [SerializeField] private string emoteIndexParameter = "EmoteIndex";

    [Header("Motion tuning")]
    [SerializeField, Min(0f)] private float dampTime = 0.12f;
    [SerializeField, Min(0f)] private float maxMoveSpeed = 1f;

    private Animator animator;
    private int moveSpeedHash;
    private int groundedHash;
    private int jumpHash;
    private int emoteHash;
    private int emoteIndexHash;

    public event Action<int> EmoteRequested;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        moveSpeedHash = Animator.StringToHash(moveSpeedParameter);
        groundedHash = Animator.StringToHash(groundedParameter);
        jumpHash = Animator.StringToHash(jumpTriggerParameter);
        emoteHash = Animator.StringToHash(emoteTriggerParameter);
        emoteIndexHash = Animator.StringToHash(emoteIndexParameter);
    }

    /// <summary>Call with normalized movement speed from the game movement system.</summary>
    public void SetMovement(float normalizedSpeed, bool isGrounded)
    {
        if (animator == null) return;

        animator.SetFloat(
            moveSpeedHash,
            Mathf.Clamp(normalizedSpeed, 0f, maxMoveSpeed),
            dampTime,
            Time.deltaTime);

        animator.SetBool(groundedHash, isGrounded);
    }

    public void TriggerJump()
    {
        if (animator != null)
            animator.SetTrigger(jumpHash);
    }

    /// <summary>
    /// Requests an emote by index. Configure matching emote clips/states
    /// in the Animator Controller; this script does not create those clips.
    /// </summary>
    public void PlayEmote(int emoteIndex)
    {
        if (animator == null || emoteIndex < 0) return;

        animator.SetInteger(emoteIndexHash, emoteIndex);
        animator.SetTrigger(emoteHash);
        EmoteRequested?.Invoke(emoteIndex);
    }

    public void SetAnimatorEnabled(bool enabledState)
    {
        if (animator != null)
            animator.enabled = enabledState;
    }
}
