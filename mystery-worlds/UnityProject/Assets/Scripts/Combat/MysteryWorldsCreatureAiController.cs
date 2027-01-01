using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

/// <summary>
/// Lightweight NavMesh-based creature encounter AI: idle, pursue, attack-window,
/// and return-to-home states. Assign a real NavMeshAgent and authored attack
/// trigger. This is a controller foundation, not a finished creature animation set.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(NavMeshAgent))]
public sealed class MysteryWorldsCreatureAiController : MonoBehaviour
{
    public enum AiState { Idle, Pursue, AttackWindow, ReturnHome }

    [Header("Identity and Creature-Specific Tuning")]
    [SerializeField] private string creatureId;
    [SerializeField] private MysteryWorldsCreatureAiProfile aiProfile;

    [Header("Target")]
    [SerializeField] private Transform avatarTarget;

    [Header("Ranges and Timing")]
    [SerializeField, Min(0.5f)] private float detectionRange = 16f;
    [SerializeField, Min(0.5f)] private float attackRange = 2.5f;
    [SerializeField, Min(0.1f)] private float attackWindowSeconds = 0.8f;
    [SerializeField, Min(0.1f)] private float attackCooldownSeconds = 2.2f;
    [SerializeField, Min(0.1f)] private float returnDistance = 1.2f;

    [Header("Scene References")]
    [SerializeField] private Collider attackContactTrigger;
    [SerializeField] private Animator animator;
    [SerializeField] private bool useAnimationEventsForAttackContact;

    [Header("Events")]
    [SerializeField] private UnityEvent onAttackWindowOpened = new UnityEvent();
    [SerializeField] private UnityEvent onAttackWindowClosed = new UnityEvent();
    [SerializeField] private UnityEvent<AiState> onStateChanged = new UnityEvent<AiState>();

    private NavMeshAgent agent;
    private MysteryWorldsCreatureCombatant combatant;
    private Vector3 homePosition;
    private AiState state = AiState.Idle;
    private float attackWindowEndsAt;
    private float nextAttackAt;
    private bool victoryStopped;
    private bool attackContactIsOpen;
    private bool hasIsMovingParameter;
    private bool hasSpeedParameter;
    private bool hasAttackParameter;

    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    public AiState CurrentState => state;
    public bool IsVictoryStopped => victoryStopped;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        combatant = GetComponent<MysteryWorldsCreatureCombatant>();
        if (combatant != null)
        {
            if (combatant.CreatureId == creatureId)
                combatant.VictoryAccepted += HandleVictoryAccepted;
            else
                Debug.LogError("MYSTERY WORLDS: AI and Combatant creature IDs do not match. Victory auto-stop was not connected.", this);
        }
        CacheAnimatorParameters();
        ApplyAssignedProfile();
        homePosition = transform.position;
        if (attackContactTrigger != null)
            attackContactTrigger.enabled = false;
    }

    private void Update()
    {
        if (victoryStopped) return;

        if (avatarTarget == null)
        {
            SetState(AiState.ReturnHome);
            TickReturnHome();
            return;
        }

        float distance = Vector3.Distance(transform.position, avatarTarget.position);
        if (state == AiState.AttackWindow)
        {
            TickAttackWindow();
            return;
        }

        if (distance <= attackRange && Time.time >= nextAttackAt)
        {
            BeginAttackWindow();
            return;
        }

        if (distance <= detectionRange)
        {
            SetState(AiState.Pursue);
            TickPursue();
            return;
        }

        if (Vector3.Distance(transform.position, homePosition) > returnDistance)
        {
            SetState(AiState.ReturnHome);
            TickReturnHome();
        }
        else
        {
            if (agent.isOnNavMesh)
                agent.isStopped = true;
            SetState(AiState.Idle);
            SetMoveAnimation(false);
        }
    }

    public void SetAvatarTarget(Transform target)
    {
        if (victoryStopped) return;
        avatarTarget = target;
    }

    /// <summary>Automatically stops this creature when its matching combatant accepts victory.</summary>
    private void HandleVictoryAccepted(string defeatedCreatureId)
    {
        if (defeatedCreatureId == creatureId)
            StopForVictory();
    }

    /// <summary>Stops movement and attack contacts after a validated encounter victory.</summary>
    public void StopForVictory()
    {
        if (victoryStopped) return;
        victoryStopped = true;
        bool attackContactWasOpen = attackContactIsOpen;
        CloseAttackContact();
        if (attackContactWasOpen)
            onAttackWindowClosed.Invoke();
        if (agent != null && agent.isOnNavMesh) agent.isStopped = true;
        SetMoveAnimation(false);
        SetState(AiState.Idle);
    }


    /// <summary>Applies a validated profile only when its stable creature ID matches this controller.</summary>
    public bool ApplyProfile(MysteryWorldsCreatureAiProfile profile)
    {
        if (profile == null || !profile.IsValidFor(creatureId))
        {
            Debug.LogError("MYSTERY WORLDS: AI profile is missing or its creature ID does not match '" + creatureId + "'.", this);
            return false;
        }
        aiProfile = profile;
        detectionRange = Mathf.Max(0.5f, profile.detectionRange);
        attackRange = Mathf.Max(0.5f, profile.attackRange);
        attackWindowSeconds = Mathf.Max(0.1f, profile.attackWindowSeconds);
        attackCooldownSeconds = Mathf.Max(0.1f, profile.attackCooldownSeconds);
        returnDistance = Mathf.Max(0.1f, profile.returnDistance);
        if (agent != null)
        {
            agent.speed = Mathf.Max(0.1f, profile.moveSpeed);
            agent.acceleration = Mathf.Max(0.1f, profile.acceleration);
            agent.angularSpeed = Mathf.Max(1f, profile.angularSpeed);
            agent.stoppingDistance = Mathf.Max(0f, profile.stoppingDistance);
        }
        return true;
    }

    private void ApplyAssignedProfile()
    {
        if (aiProfile != null && !ApplyProfile(aiProfile))
            Debug.LogWarning("MYSTERY WORLDS: Falling back to controller Inspector values for " + creatureId + ".", this);
    }

    private void TickPursue()
    {
        if (avatarTarget == null || !agent.isOnNavMesh) return;
        agent.isStopped = false;
        agent.SetDestination(avatarTarget.position);
        SetMoveAnimation(agent.velocity.sqrMagnitude > 0.05f);
    }

    private void BeginAttackWindow()
    {
        if (!agent.isOnNavMesh) return;
        agent.isStopped = true;
        SetMoveAnimation(false);
        if (animator != null && hasAttackParameter)
            animator.SetTrigger(AttackHash);
        FaceTarget();
        SetState(AiState.AttackWindow);
        attackWindowEndsAt = Time.time + attackWindowSeconds;
        nextAttackAt = Time.time + attackCooldownSeconds;
        if (!useAnimationEventsForAttackContact)
            OpenAttackContact();
        onAttackWindowOpened.Invoke();
    }

    private void TickAttackWindow()
    {
        FaceTarget();
        if (Time.time < attackWindowEndsAt) return;

        CloseAttackContact();
        onAttackWindowClosed.Invoke();

        if (agent.isOnNavMesh)
            agent.isStopped = false;
        SetState(AiState.Pursue);
    }

    /// <summary>
    /// Animation Event: place this at the exact frame the creature's attack should become active.
    /// Used only when Use Animation Events For Attack Contact is enabled.
    /// </summary>
    public void OpenAttackContactFromAnimation()
    {
        if (state != AiState.AttackWindow || victoryStopped || !useAnimationEventsForAttackContact)
            return;
        OpenAttackContact();
    }

    /// <summary>Animation Event: place this at the frame the attack's active motion ends.</summary>
    public void CloseAttackContactFromAnimation()
    {
        if (state != AiState.AttackWindow || !useAnimationEventsForAttackContact)
            return;
        CloseAttackContact();
    }

    private void OpenAttackContact()
    {
        if (attackContactTrigger == null || attackContactIsOpen || victoryStopped) return;
        attackContactTrigger.enabled = true;
        attackContactIsOpen = true;
    }

    private void CloseAttackContact()
    {
        if (attackContactTrigger != null)
        {
            attackContactTrigger.enabled = false;
            MysteryWorldsCreatureAttackContact contact =
                attackContactTrigger.GetComponent<MysteryWorldsCreatureAttackContact>();
            if (contact != null)
                contact.ResetActiveContacts();
        }
        attackContactIsOpen = false;
    }

    private void TickReturnHome()
    {
        if (!agent.isOnNavMesh) return;
        agent.isStopped = false;
        agent.SetDestination(homePosition);
        SetMoveAnimation(agent.velocity.sqrMagnitude > 0.05f);
        if (Vector3.Distance(transform.position, homePosition) <= returnDistance)
        {
            agent.isStopped = true;
            SetMoveAnimation(false);
            SetState(AiState.Idle);
        }
    }

    private void FaceTarget()
    {
        if (avatarTarget == null) return;
        Vector3 direction = avatarTarget.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 8f);
    }

    private void CacheAnimatorParameters()
    {
        hasIsMovingParameter = false;
        hasSpeedParameter = false;
        hasAttackParameter = false;
        if (animator == null || animator.runtimeAnimatorController == null)
            return;

        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.name == "IsMoving" && parameter.type == AnimatorControllerParameterType.Bool)
                hasIsMovingParameter = true;
            else if (parameter.name == "Speed" && parameter.type == AnimatorControllerParameterType.Float)
                hasSpeedParameter = true;
            else if (parameter.name == "Attack" && parameter.type == AnimatorControllerParameterType.Trigger)
                hasAttackParameter = true;
        }
    }

    private void SetMoveAnimation(bool moving)
    {
        if (animator == null) return;

        if (hasIsMovingParameter)
            animator.SetBool(IsMovingHash, moving);

        if (hasSpeedParameter)
        {
            float normalizedSpeed = moving && agent != null && agent.speed > 0.01f
                ? Mathf.Clamp01(agent.velocity.magnitude / agent.speed)
                : 0f;
            animator.SetFloat(SpeedHash, normalizedSpeed);
        }
    }

    private void SetState(AiState next)
    {
        if (state == next) return;

        // Never leave a live contact trigger enabled after leaving the attack state.
        // This also covers target loss and any future state transition path.
        if (next != AiState.AttackWindow && attackContactIsOpen)
        {
            CloseAttackContact();
            onAttackWindowClosed.Invoke();
        }

        state = next;
        onStateChanged.Invoke(state);
    }

    private void OnDisable()
    {
        bool attackContactWasOpen = attackContactIsOpen;
        CloseAttackContact();
        if (attackContactWasOpen)
            onAttackWindowClosed.Invoke();
    }

    private void OnDestroy()
    {
        if (combatant != null)
            combatant.VictoryAccepted -= HandleVictoryAccepted;
    }

    private static float Sanitize(float value, float fallback, float minimum)
    {
        return float.IsNaN(value) || float.IsInfinity(value)
            ? fallback
            : Mathf.Max(minimum, value);
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        detectionRange = Sanitize(detectionRange, 16f, 0.5f);
        attackRange = Sanitize(attackRange, 2.5f, 0.5f);
        attackRange = Mathf.Min(attackRange, detectionRange);
        attackWindowSeconds = Sanitize(attackWindowSeconds, 0.8f, 0.1f);
        attackCooldownSeconds = Sanitize(attackCooldownSeconds, 2.2f, 0.1f);
        returnDistance = Sanitize(returnDistance, 1.2f, 0.1f);
    }
#endif
}
