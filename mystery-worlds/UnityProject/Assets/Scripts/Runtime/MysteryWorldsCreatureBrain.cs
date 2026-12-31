using UnityEngine;

/// <summary>
/// Reusable fantasy-creature encounter state machine for Level 1.
/// Attach to a real rigged creature prefab with MysteryWorldsCombatant.
/// It supplies readable telegraphs, approach movement, cooldowns and defeat reporting;
/// art, navigation/pathfinding, hit reactions and authored animation clips remain separate.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(MysteryWorldsCombatant))]
public sealed class MysteryWorldsCreatureBrain : MonoBehaviour
{
    public enum AttackPattern
    {
        Charge,
        Pounce,
        GroundPulse,
        LeapSlam,
        GuardedRush
    }

    public enum State
    {
        Dormant,
        Alert,
        Approaching,
        Telegraph,
        Attacking,
        Recovering,
        Defeated
    }

    [Header("Encounter links")]
    [SerializeField] private Transform playerTarget;
    [SerializeField] private MysteryWorldsCreatureEncounterBridge encounterBridge;
    [SerializeField] private Animator animator;

    [Header("Unique creature tuning")]
    [SerializeField] private AttackPattern attackPattern = AttackPattern.Charge;
    [SerializeField, Min(0.5f)] private float noticeRange = 14f;
    [SerializeField, Min(0.5f)] private float preferredAttackRange = 2.4f;
    [SerializeField, Min(0.1f)] private float movementSpeed = 2.8f;
    [SerializeField, Min(0.1f)] private float telegraphSeconds = 1.1f;
    [SerializeField, Min(0.1f)] private float recoverySeconds = 1.6f;
    [SerializeField, Min(0.1f)] private float attackCooldown = 3.2f;
    [SerializeField, Min(0.1f)] private float attackReach = 2.8f;
    [SerializeField, Min(0f)] private float attackDamage = 12f;
    [SerializeField, Min(0f)] private float gravity = 18f;
    [SerializeField] private bool rotateTowardTarget = true;

    [Header("Optional visual telegraph")]
    [SerializeField] private GameObject warningVisual;

    private MysteryWorldsCombatant self;
    private MysteryWorldsCreatureSignatureAbility signatureAbility;
    private MysteryWorldsMirefangTailCombo mirefangTailCombo;
    private MysteryWorldsCombatant targetCombatant;
    private CharacterController characterController;
    private State state = State.Dormant;
    private float stateTimer;
    private float cooldownTimer;
    private float verticalVelocity;
    private bool victoryReported;

    public State CurrentState => state;
    public AttackPattern Pattern => attackPattern;

    private void Awake()
    {
        self = GetComponent<MysteryWorldsCombatant>();
        signatureAbility = GetComponent<MysteryWorldsCreatureSignatureAbility>();
        mirefangTailCombo = GetComponent<MysteryWorldsMirefangTailCombo>();
        characterController = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        SetWarning(false);
    }

    private void Update()
    {
        if (state == State.Defeated) return;

        if (!self.IsAlive)
        {
            EnterDefeated();
            return;
        }

        if (playerTarget == null)
        {
            SetState(State.Dormant);
            ApplyGravityOnly();
            return;
        }

        if (targetCombatant == null)
            targetCombatant = playerTarget.GetComponentInParent<MysteryWorldsCombatant>();

        if (targetCombatant != null && !targetCombatant.IsAlive)
        {
            SetState(State.Alert);
            ApplyGravityOnly();
            return;
        }

        float distance = Vector3.Distance(
            new Vector3(transform.position.x, 0f, transform.position.z),
            new Vector3(playerTarget.position.x, 0f, playerTarget.position.z));

        if (state == State.Dormant)
        {
            if (distance <= noticeRange) SetState(State.Alert);
            ApplyGravityOnly();
            return;
        }

        if (rotateTowardTarget)
            FaceTarget();

        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        switch (state)
        {
            case State.Alert:
                SetState(distance > preferredAttackRange || cooldownTimer > 0f ? State.Approaching : State.Telegraph);
                break;

            case State.Approaching:
                if (distance <= preferredAttackRange && cooldownTimer <= 0f)
                    SetState(State.Telegraph);
                else if (distance > preferredAttackRange)
                    MoveTowardTarget();
                else
                    ApplyGravityOnly();
                break;

            case State.Telegraph:
                ApplyGravityOnly();
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                    PerformAttack();
                break;

            case State.Attacking:
                ApplyGravityOnly();
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                {
                    cooldownTimer = attackCooldown;
                    SetState(State.Recovering);
                }
                break;

            case State.Recovering:
                ApplyGravityOnly();
                stateTimer -= Time.deltaTime;
                if (stateTimer <= 0f)
                    SetState(distance > preferredAttackRange || cooldownTimer > 0f ? State.Approaching : State.Telegraph);
                break;
        }

        UpdateAnimator();
    }

    private void SetState(State next)
    {
        state = next;
        switch (next)
        {
            case State.Telegraph:
                stateTimer = telegraphSeconds;
                SetWarning(true);
                break;
            case State.Attacking:
                stateTimer = AttackDuration();
                SetWarning(false);
                break;
            case State.Recovering:
                stateTimer = recoverySeconds;
                SetWarning(false);
                break;
            case State.Defeated:
                SetWarning(false);
                break;
            default:
                if (next != State.Telegraph) SetWarning(false);
                break;
        }
        UpdateAnimator();
    }

    private void PerformAttack()
    {
        SetWarning(false);
        if (playerTarget == null)
        {
            SetState(State.Recovering);
            return;
        }

        float distance = Vector3.Distance(transform.position, playerTarget.position);
        float reach = attackReach;
        float damageScale = 1f;

        switch (attackPattern)
        {
            case AttackPattern.Charge:
                reach *= 1.15f;
                damageScale = 1.0f;
                break;
            case AttackPattern.Pounce:
                reach *= 1.35f;
                damageScale = 0.9f;
                break;
            case AttackPattern.GroundPulse:
                reach *= 1.7f;
                damageScale = 0.75f;
                break;
            case AttackPattern.LeapSlam:
                reach *= 1.45f;
                damageScale = 1.1f;
                break;
            case AttackPattern.GuardedRush:
                reach *= 1.05f;
                damageScale = 0.85f;
                break;
        }

        if (mirefangTailCombo != null)
        {
            // Mirefang uses its dedicated three-stage tail combo instead of a generic hit.
            mirefangTailCombo.ExecuteCombo();
        }
        else if (signatureAbility != null)
            signatureAbility.Execute(targetCombatant, attackDamage * damageScale, reach);
        else if (distance <= reach && targetCombatant != null)
            targetCombatant.ApplyDamage(attackDamage * damageScale);

        SetState(State.Attacking);
    }

    private float AttackDuration()
    {
        if (mirefangTailCombo != null) return 1.2f;
        switch (attackPattern)
        {
            case AttackPattern.Pounce: return 0.55f;
            case AttackPattern.GroundPulse: return 0.8f;
            case AttackPattern.LeapSlam: return 0.7f;
            case AttackPattern.GuardedRush: return 0.65f;
            default: return 0.6f;
        }
    }

    private void MoveTowardTarget()
    {
        Vector3 direction = playerTarget.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f)
        {
            ApplyGravityOnly();
            return;
        }

        direction.Normalize();
        Vector3 movement = direction * movementSpeed;
        movement.y = ApplyVerticalVelocity();
        if (characterController != null)
            characterController.Move(movement * Time.deltaTime);
        else
            transform.position += movement * Time.deltaTime;
    }

    private void ApplyGravityOnly()
    {
        float y = ApplyVerticalVelocity();
        if (characterController != null)
            characterController.Move(Vector3.up * y * Time.deltaTime);
        else
            transform.position += Vector3.up * y * Time.deltaTime;
    }

    private float ApplyVerticalVelocity()
    {
        bool grounded = characterController != null && characterController.isGrounded;
        if (grounded && verticalVelocity < 0f) verticalVelocity = -1f;
        else verticalVelocity -= gravity * Time.deltaTime;
        return verticalVelocity;
    }

    private void FaceTarget()
    {
        Vector3 direction = playerTarget.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f) return;
        Quaternion desired = Quaternion.LookRotation(direction.normalized, Vector3.up);
        transform.rotation = Quaternion.Slerp(
            transform.rotation, desired, 7f * Time.deltaTime);
    }

    private void EnterDefeated()
    {
        SetState(State.Defeated);
        if (!victoryReported && encounterBridge != null)
        {
            victoryReported = true;
            encounterBridge.NotifyEncounterWon();
        }
        enabled = false;
    }

    private void SetWarning(bool visible)
    {
        if (warningVisual != null && warningVisual.activeSelf != visible)
            warningVisual.SetActive(visible);
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;
        animator.SetFloat("Speed", state == State.Approaching ? movementSpeed : 0f);
        animator.SetBool("IsGrounded", characterController == null || characterController.isGrounded);
        animator.SetBool("IsTelegraphing", state == State.Telegraph);
        animator.SetBool("IsDefeated", state == State.Defeated);
    }

    public void SetPlayerTarget(Transform target)
    {
        playerTarget = target;
        targetCombatant = target != null
            ? target.GetComponentInParent<MysteryWorldsCombatant>()
            : null;
    }

    private void OnValidate()
    {
        noticeRange = Mathf.Max(0.5f, noticeRange);
        preferredAttackRange = Mathf.Clamp(preferredAttackRange, 0.5f, noticeRange);
        movementSpeed = Mathf.Max(0.1f, movementSpeed);
        telegraphSeconds = Mathf.Max(0.1f, telegraphSeconds);
        recoverySeconds = Mathf.Max(0.1f, recoverySeconds);
        attackCooldown = Mathf.Max(0.1f, attackCooldown);
        attackReach = Mathf.Max(0.1f, attackReach);
        attackDamage = Mathf.Max(0f, attackDamage);
    }
}
