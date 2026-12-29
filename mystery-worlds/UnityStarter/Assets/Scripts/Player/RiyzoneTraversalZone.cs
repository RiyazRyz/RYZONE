using UnityEngine;

public enum RiyzoneTraversalType
{
    Climb,
    Swim
}

/// <summary>Place on a trigger volume to define a climbable or swimmable area.</summary>
[RequireComponent(typeof(Collider))]
public sealed class RiyzoneTraversalZone : MonoBehaviour
{
    [SerializeField] private RiyzoneTraversalType traversalType;
    public RiyzoneTraversalType Type => traversalType;

    private void Reset()
    {
        Collider zoneCollider = GetComponent<Collider>();
        zoneCollider.isTrigger = true;
    }

    private void OnValidate()
    {
        Collider zoneCollider = GetComponent<Collider>();
        if (zoneCollider != null && !zoneCollider.isTrigger)
            zoneCollider.isTrigger = true;
    }
}
