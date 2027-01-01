namespace MysteryWorlds.Runtime
{
    using System.Collections;
    using UnityEngine;
    using UnityEngine.Events;
    
    /// <summary>
    /// Three-life rule for a player in a MYSTERY WORLDS encounter.
    /// A defeated player respawns at the assigned checkpoint while lives remain;
    /// after the third defeat, movement is disabled and the spectator event fires.
    /// Wire the events to the HUD and spectator camera in the Unity scene.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(MysteryWorldsCombatant))]
    public sealed class MysteryWorldsPlayerLives : MonoBehaviour
    {
        public const int StartingLives = 3;
    
        [Header("Life rules")]
        [SerializeField, Min(1)] private int startingLives = StartingLives;
        [SerializeField, Min(0f)] private float respawnDelaySeconds = 2f;
        [SerializeField] private Transform respawnPoint;
    
        [Header("Scene events")]
        public UnityEvent<int> onLivesChanged = new UnityEvent<int>();
        public UnityEvent onPlayerRespawned = new UnityEvent();
        public UnityEvent onPlayerEliminated = new UnityEvent();
    
        private MysteryWorldsCombatant combatant;
        private CharacterController characterController;
        private MysteryWorldsThirdPersonController movementController;
        private int livesRemaining;
        private bool handlingDefeat;
        private bool eliminated;
    
        public int LivesRemaining => livesRemaining;
        // Compatibility aliases used by the existing movement and mobile HUD scripts.
        public int CurrentLives => livesRemaining;
        public bool IsEliminated => eliminated;
        public bool CanContinue => !eliminated && !handlingDefeat && livesRemaining > 0;
        public bool IsInvulnerable => Time.time < invulnerableUntil;

        private float invulnerableUntil;

        /// <summary>Grants a bounded dodge-protection window on the authoritative local life component.</summary>
        public void GrantInvulnerability(float durationSeconds)
        {
            if (!CanContinue || float.IsNaN(durationSeconds) || float.IsInfinity(durationSeconds) || durationSeconds <= 0f)
                return;
            float requestedUntil = Time.time + Mathf.Min(durationSeconds, 5f);
            if (float.IsNaN(requestedUntil) || float.IsInfinity(requestedUntil))
                return;
            invulnerableUntil = Mathf.Max(invulnerableUntil, requestedUntil);
        }

        /// <summary>Applies one accepted creature hit unless dodge protection is active.</summary>
        public bool TryApplyAcceptedHit(float damage)
        {
            if (!CanContinue || IsInvulnerable || float.IsNaN(damage) || float.IsInfinity(damage) || damage <= 0f)
                return false;

            float healthBefore = combatant.CurrentHealth;
            float shieldBefore = combatant.ShieldPoints;
            combatant.ApplyDamage(damage);
            return combatant.CurrentHealth < healthBefore || combatant.ShieldPoints < shieldBefore;
        }
    
        private void Awake()
        {
            combatant = GetComponent<MysteryWorldsCombatant>();
            characterController = GetComponent<CharacterController>();
            movementController = GetComponent<MysteryWorldsThirdPersonController>();
            startingLives = Mathf.Clamp(startingLives, 1, StartingLives);
            livesRemaining = startingLives;
        }
    
        private void Start()
        {
            onLivesChanged?.Invoke(livesRemaining);
        }
    
        private void Update()
        {
            if (eliminated || handlingDefeat || combatant.IsAlive)
                return;
    
            handlingDefeat = true;
            invulnerableUntil = 0f;
            livesRemaining = Mathf.Max(0, livesRemaining - 1);
            onLivesChanged?.Invoke(livesRemaining);
    
            if (livesRemaining == 0)
            {
                eliminated = true;
                SetPlayerControlEnabled(false);
                onPlayerEliminated?.Invoke();
                return;
            }
    
            StartCoroutine(RespawnAfterDelay());
        }
    
        private IEnumerator RespawnAfterDelay()
        {
            SetPlayerControlEnabled(false);
            yield return new WaitForSeconds(respawnDelaySeconds);
    
            if (respawnPoint != null)
            {
                if (characterController != null) characterController.enabled = false;
                transform.SetPositionAndRotation(respawnPoint.position, respawnPoint.rotation);
                if (characterController != null) characterController.enabled = true;
            }
    
            combatant.ResetForRespawn();
            invulnerableUntil = 0f;
            SetPlayerControlEnabled(true);
            handlingDefeat = false;
            onPlayerRespawned?.Invoke();
        }
    
        private void SetPlayerControlEnabled(bool enabledState)
        {
            if (movementController != null)
                movementController.enabled = enabledState;
            else if (characterController != null)
                characterController.enabled = enabledState;
        }
    
    
        /// <summary>Checks a saved life value without mutating player state.</summary>
        public bool CanRestoreLives(int savedLives)
        {
            return savedLives >= 0 && savedLives <= Mathf.Clamp(startingLives, 1, StartingLives);
        }

        /// <summary>Restores a validated local save value without consuming a life.</summary>
        public bool RestoreLives(int savedLives)
        {
            if (!CanRestoreLives(savedLives))
                return false;
    
            StopAllCoroutines();
            invulnerableUntil = 0f;
            livesRemaining = savedLives;
            handlingDefeat = false;
            eliminated = savedLives == 0;
    
            // A save may have been written during the short respawn delay.
            // Re-enter at the assigned checkpoint with clean health when lives remain.
            if (savedLives > 0)
            {
                if (respawnPoint != null)
                {
                    if (characterController != null) characterController.enabled = false;
                    transform.SetPositionAndRotation(respawnPoint.position, respawnPoint.rotation);
                    if (characterController != null) characterController.enabled = true;
                }
                combatant.ResetForRespawn();
            }
            else
            {
                // Keep a zero-life restored player defeated as well as movement-locked.
                combatant.ApplyDamage(combatant.MaximumHealth + combatant.ShieldPoints + 1f);
            }
    
            SetPlayerControlEnabled(!eliminated);
    
            if (eliminated)
                onPlayerEliminated?.Invoke();
    
            onLivesChanged?.Invoke(livesRemaining);
            return true;
        }
    
        public void SetRespawnPoint(Transform point)
        {
            if (point != null)
                respawnPoint = point;
        }
    
        private void OnValidate()
        {
            startingLives = Mathf.Clamp(startingLives, 1, StartingLives);
            respawnDelaySeconds = float.IsNaN(respawnDelaySeconds) || float.IsInfinity(respawnDelaySeconds)
                ? 2f
                : Mathf.Max(0f, respawnDelaySeconds);
        }
    }
    
}
