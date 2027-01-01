using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Small, reusable VFX pool for MYSTERY WORLDS creature, player, puzzle and reward effects.
/// Visual-only: never drives damage, rewards, movement, hit detection or progression.
/// Configure original URP ParticleSystem prefabs in the Inspector.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsVfxPool : MonoBehaviour
{
    [Serializable]
    public sealed class EffectDefinition
    {
        [Tooltip("Stable code key, e.g. mirefang.tail-charge or golden-egg.unlock.")]
        public string key;
        public GameObject prefab;
        [Min(1)] public int maxInstances = 2;
        [Min(1f)] public float maxPlaybackSeconds = 12f;
        public Vector3 localOffset;
        public Vector3 localEuler;
    }

    private sealed class PoolSlot
    {
        public GameObject instance;
        public ParticleSystem[] systems;
        public bool inUse;
        public float expiresAt;
    }

    [SerializeField] private EffectDefinition[] effects = Array.Empty<EffectDefinition>();
    [SerializeField, Min(1)] private int globalInstanceLimit = 24;
    [SerializeField] private bool warnOnMissingKey = true;

    private readonly Dictionary<string, List<PoolSlot>> pools =
        new Dictionary<string, List<PoolSlot>>(StringComparer.Ordinal);
    private readonly HashSet<string> warnedKeys = new HashSet<string>(StringComparer.Ordinal);
    private int activeCount;

    /// <summary>Play an effect at a world-space position. Returns false if unavailable or over budget.</summary>
    public bool PlayAt(string key, Vector3 worldPosition, Quaternion worldRotation)
    {
        EffectDefinition definition = FindDefinition(key);
        if (definition == null || definition.prefab == null) return false;

        PoolSlot slot = Acquire(definition);
        if (slot == null) return false;

        Transform item = slot.instance.transform;
        item.SetParent(transform, true);
        item.SetPositionAndRotation(worldPosition, worldRotation);
        return StartSlot(slot);
    }

    /// <summary>Play an effect attached to a moving character/creature anchor.</summary>
    public bool PlayAttached(string key, Transform anchor)
    {
        if (anchor == null) return false;
        EffectDefinition definition = FindDefinition(key);
        if (definition == null || definition.prefab == null) return false;

        PoolSlot slot = Acquire(definition);
        if (slot == null) return false;

        Transform item = slot.instance.transform;
        item.SetParent(anchor, false);
        item.localPosition = definition.localOffset;
        item.localRotation = Quaternion.Euler(definition.localEuler);
        return StartSlot(slot);
    }

    /// <summary>Stops every currently active visual effect without changing gameplay state.</summary>
    public void StopAll()
    {
        foreach (KeyValuePair<string, List<PoolSlot>> pair in pools)
        {
            List<PoolSlot> slots = pair.Value;
            for (int i = 0; i < slots.Count; i++)
                if (slots[i].inUse) Recycle(slots[i]);
        }
    }

    private void LateUpdate()
    {
        foreach (KeyValuePair<string, List<PoolSlot>> pair in pools)
        {
            List<PoolSlot> slots = pair.Value;
            for (int i = 0; i < slots.Count; i++)
            {
                PoolSlot slot = slots[i];
                if (!slot.inUse) continue;
                if (Time.time >= slot.expiresAt)
                {
                    Recycle(slot);
                    continue;
                }

                bool alive = false;
                for (int p = 0; p < slot.systems.Length; p++)
                {
                    ParticleSystem system = slot.systems[p];
                    if (system != null && system.IsAlive(true))
                    {
                        alive = true;
                        break;
                    }
                }

                if (!alive) Recycle(slot);
            }
        }
    }

    private EffectDefinition FindDefinition(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return null;
        for (int i = 0; i < effects.Length; i++)
        {
            EffectDefinition candidate = effects[i];
            if (candidate != null && string.Equals(candidate.key, key, StringComparison.Ordinal))
                return candidate;
        }

        if (warnOnMissingKey && warnedKeys.Add(key))
            Debug.LogWarning("MYSTERY WORLDS VFX: no effect is registered for key '" + key + "'.", this);
        return null;
    }

    private PoolSlot Acquire(EffectDefinition definition)
    {
        if (activeCount >= Mathf.Max(1, globalInstanceLimit)) return null;

        if (!pools.TryGetValue(definition.key, out List<PoolSlot> slots))
        {
            slots = new List<PoolSlot>();
            pools.Add(definition.key, slots);
        }

        for (int i = 0; i < slots.Count; i++)
        {
            if (!slots[i].inUse)
            {
                slots[i].inUse = true;
                slots[i].expiresAt = Time.time + Mathf.Max(1f, definition.maxPlaybackSeconds);
                activeCount++;
                return slots[i];
            }
        }

        int cap = Mathf.Max(1, definition.maxInstances);
        if (slots.Count >= cap) return null;

        GameObject instance = Instantiate(definition.prefab, transform);
        instance.name = "VFX_" + definition.key.Replace('.', '_');
        instance.SetActive(false);

        PoolSlot created = new PoolSlot
        {
            instance = instance,
            systems = instance.GetComponentsInChildren<ParticleSystem>(true),
            inUse = true,
            expiresAt = Time.time + Mathf.Max(1f, definition.maxPlaybackSeconds)
        };

        if (created.systems.Length == 0)
        {
            Debug.LogWarning("MYSTERY WORLDS VFX: prefab '" + definition.prefab.name +
                "' contains no ParticleSystem; it cannot be pooled.", definition.prefab);
            Destroy(instance);
            return null;
        }

        slots.Add(created);
        activeCount++;
        return created;
    }

    private bool StartSlot(PoolSlot slot)
    {
        slot.instance.SetActive(true);
        for (int i = 0; i < slot.systems.Length; i++)
        {
            ParticleSystem system = slot.systems[i];
            if (system == null) continue;
            system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            system.Play(true);
        }

        bool started = false;
        for (int i = 0; i < slot.systems.Length; i++)
            if (slot.systems[i] != null && slot.systems[i].isPlaying)
                started = true;

        if (!started)
        {
            Recycle(slot);
            return false;
        }
        return true;
    }

    private void Recycle(PoolSlot slot)
    {
        if (slot == null || !slot.inUse) return;
        for (int i = 0; i < slot.systems.Length; i++)
        {
            if (slot.systems[i] == null) continue;
            slot.systems[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        slot.instance.transform.SetParent(transform, false);
        slot.instance.SetActive(false);
        slot.inUse = false;
        activeCount = Mathf.Max(0, activeCount - 1);
    }

    private void OnDisable()
    {
        StopAll();
    }
}
