using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// A local wind or updraft region for Veyrwing flight.
/// Add a trigger Collider to define the region and assign its wind values.
/// Multiple overlapping regions contribute together, with safe caps applied by the flight controller.
/// </summary>
[RequireComponent(typeof(Collider))]
public sealed class VeyrwingWindZone : MonoBehaviour
{
    private static readonly List<VeyrwingWindZone> ActiveZones = new List<VeyrwingWindZone>();

    [Header("Wind Field")]
    [SerializeField] private Vector3 localWindDirection = Vector3.forward;
    [SerializeField, Min(0f)] private float horizontalStrength = 2f;
    [SerializeField, Min(0f)] private float upwardStrength = 1.5f;
    [SerializeField, Range(0f, 1f)] private float gustAmount = 0.15f;
    [SerializeField, Min(0.05f)] private float gustFrequency = 0.35f;

    private Collider zoneCollider;

    private void Awake()
    {
        zoneCollider = GetComponent<Collider>();
        zoneCollider.isTrigger = true;
    }

    private void OnEnable()
    {
        if (!ActiveZones.Contains(this)) ActiveZones.Add(this);
    }

    private void OnDisable() => ActiveZones.Remove(this);

    private void OnDestroy() => ActiveZones.Remove(this);

    private Vector3 Sample(Vector3 worldPosition)
    {
        if (zoneCollider == null) return Vector3.zero;
        Vector3 closest = zoneCollider.ClosestPoint(worldPosition);
        if ((closest - worldPosition).sqrMagnitude > 0.0001f) return Vector3.zero;

        float gust = 1f + Mathf.Sin(Time.time * gustFrequency * Mathf.PI * 2f) * gustAmount;
        Vector3 direction = transform.TransformDirection(localWindDirection.normalized);
        Vector3 horizontal = Vector3.ProjectOnPlane(direction, Vector3.up).normalized;
        return horizontal * horizontalStrength * gust + Vector3.up * upwardStrength * gust;
    }

    /// <summary>Returns combined local wind velocity at a world position.</summary>
    public static Vector3 SampleWindAt(Vector3 worldPosition)
    {
        Vector3 total = Vector3.zero;
        for (int i = ActiveZones.Count - 1; i >= 0; i--)
        {
            VeyrwingWindZone zone = ActiveZones[i];
            if (zone == null)
            {
                ActiveZones.RemoveAt(i);
                continue;
            }
            total += zone.Sample(worldPosition);
        }
        return total;
    }
}
