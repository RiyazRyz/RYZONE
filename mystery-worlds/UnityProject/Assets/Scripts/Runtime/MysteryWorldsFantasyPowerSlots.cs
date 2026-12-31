using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Three configurable fantasy-power slots: Arcane Bolt, Crystal Pulse, and Guardian Shield.
/// No firearms or real-world weapon mechanics. Connect mobile HUD buttons to CastSlot.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(MysteryWorldsCombatant))]
public sealed class MysteryWorldsFantasyPowerSlots : MonoBehaviour
{
    public enum PowerType
    {
        ArcaneBolt,
        CrystalPulse,
        GuardianShield
    }

    [Serializable]
    public sealed class PowerSlot
    {
        public PowerType power = PowerType.ArcaneBolt;
        [Min(0.1f)] public float effectAmount = 20f;
        [Min(0.5f)] public float range = 12f;
        [Min(0f)] public float cooldownSeconds = 5f;
    }

    [SerializeField] private PowerSlot[] slots = new PowerSlot[3]
    {
        new PowerSlot { power = PowerType.ArcaneBolt, effectAmount = 20f, range = 12f, cooldownSeconds = 5f },
        new PowerSlot { power = PowerType.CrystalPulse, effectAmount = 12f, range = 7f, cooldownSeconds = 8f },
        new PowerSlot { power = PowerType.GuardianShield, effectAmount = 30f, range = 0.5f, cooldownSeconds = 14f }
    };

    [Header("HUD events")]
    public UnityEvent<int> onSlotReady;
    public UnityEvent<int, float> onCooldownUpdated;
    public UnityEvent<int, float> onPowerApplied;
    public UnityEvent<int> onPowerRejected;

    private MysteryWorldsCombatant owner;
    private float[] cooldowns;

    public int SlotCount => slots == null ? 0 : slots.Length;

    private void Awake()
    {
        owner = GetComponent<MysteryWorldsCombatant>();
        cooldowns = new float[SlotCount];
    }

    private void Update()
    {
        if (cooldowns == null) return;
        for (int i = 0; i < cooldowns.Length; i++)
        {
            if (cooldowns[i] <= 0f) continue;
            cooldowns[i] = Mathf.Max(0f, cooldowns[i] - Time.deltaTime);
            onCooldownUpdated?.Invoke(i, cooldowns[i]);
            if (cooldowns[i] <= 0f)
                onSlotReady?.Invoke(i);
        }
    }

    public float GetCooldownRemaining(int slotIndex)
    {
        if (cooldowns == null || slotIndex < 0 || slotIndex >= cooldowns.Length)
            return 0f;
        return cooldowns[slotIndex];
    }

    /// <summary>
    /// Casts a selected slot. Offensive powers require a living Enemy target;
    /// Guardian Shield applies to the caster and does not require a target.
    /// Returns the actual damage/shield value applied, or zero when rejected.
    /// </summary>
    public float CastSlot(int slotIndex, MysteryWorldsCombatant target)
    {
        if (!owner.IsAlive || slots == null || cooldowns == null ||
            slotIndex < 0 || slotIndex >= slots.Length ||
            slotIndex >= cooldowns.Length || slots[slotIndex] == null ||
            cooldowns[slotIndex] > 0f)
        {
            onPowerRejected?.Invoke(slotIndex);
            return 0f;
        }

        PowerSlot slot = slots[slotIndex];
        float applied = 0f;

        switch (slot.power)
        {
            case PowerType.ArcaneBolt:
            case PowerType.CrystalPulse:
                if (target == null)
                    target = FindNearestEnemy(slot.range);

                if (!IsValidEnemyTarget(target) ||
                    Vector3.Distance(transform.position, target.transform.position) > slot.range)
                {
                    onPowerRejected?.Invoke(slotIndex);
                    return 0f;
                }
                applied = target.ApplyDamage(slot.effectAmount);
                break;

            case PowerType.GuardianShield:
                owner.AddShield(slot.effectAmount);
                applied = slot.effectAmount;
                break;
        }

        if (applied <= 0f)
        {
            onPowerRejected?.Invoke(slotIndex);
            return 0f;
        }

        cooldowns[slotIndex] = slot.cooldownSeconds;
        onPowerApplied?.Invoke(slotIndex, applied);
        onCooldownUpdated?.Invoke(slotIndex, cooldowns[slotIndex]);
        return applied;
    }

    private MysteryWorldsCombatant FindNearestEnemy(float maxRange)
    {
        MysteryWorldsCombatant[] candidates =
            FindObjectsByType<MysteryWorldsCombatant>(FindObjectsSortMode.None);
        MysteryWorldsCombatant nearest = null;
        float nearestDistance = maxRange;

        for (int i = 0; i < candidates.Length; i++)
        {
            MysteryWorldsCombatant candidate = candidates[i];
            if (!IsValidEnemyTarget(candidate)) continue;
            float distance = Vector3.Distance(transform.position, candidate.transform.position);
            if (distance <= nearestDistance)
            {
                nearest = candidate;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    private bool IsValidEnemyTarget(MysteryWorldsCombatant target)
    {
        if (target == null || target == owner || !target.IsAlive)
            return false;

        bool ownerIsPlayerSide =
            owner.Team == MysteryWorldsTeam.Player ||
            owner.Team == MysteryWorldsTeam.Ally;

        return ownerIsPlayerSide && target.Team == MysteryWorldsTeam.Enemy;
    }

    private void OnValidate()
    {
        if (slots == null) return;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null) continue;
            slots[i].effectAmount = Mathf.Max(0.1f, slots[i].effectAmount);
            slots[i].range = Mathf.Max(0.5f, slots[i].range);
            slots[i].cooldownSeconds = Mathf.Max(0f, slots[i].cooldownSeconds);
        }
    }
}
