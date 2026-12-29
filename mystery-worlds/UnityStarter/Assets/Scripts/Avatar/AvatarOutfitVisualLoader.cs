using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Loads approved 3D clothing prefabs onto the avatar using the saved outfit
/// asset IDs. Populate the catalogue and mount transforms in the Unity Inspector.
/// Asset IDs must come from the trusted game content catalogue; this component
/// does not download assets or validate purchases/ownership.
/// </summary>
public class AvatarOutfitVisualLoader : MonoBehaviour
{
    [System.Serializable]
    public class OutfitVisualEntry
    {
        public AvatarOutfitSystem.OutfitSlot slot;
        [Tooltip("Must exactly match the approved outfit asset ID.")]
        public string assetId;
        public GameObject prefab;
    }

    [Header("Avatar attachment points")]
    [SerializeField] private Transform fullOutfitMount;
    [SerializeField] private Transform headwearMount;
    [SerializeField] private Transform topMount;
    [SerializeField] private Transform bottomMount;
    [SerializeField] private Transform footwearMount;
    [SerializeField] private Transform capeMount;
    [SerializeField] private Transform accessoryMount;

    [Header("Trusted local visual catalogue")]
    [SerializeField] private List<OutfitVisualEntry> visualCatalogue =
        new List<OutfitVisualEntry>();

    private readonly Dictionary<AvatarOutfitSystem.OutfitSlot, GameObject> spawned =
        new Dictionary<AvatarOutfitSystem.OutfitSlot, GameObject>();

    /// <summary>
    /// Rebuilds the visible outfit from the equipped asset IDs.
    /// Missing catalogue entries are skipped and reported as warnings.
    /// </summary>
    public int ApplyOutfit(AvatarOutfitSystem outfitSystem)
    {
        if (outfitSystem == null)
            return 0;

        ClearVisuals();
        int applied = 0;

        foreach (AvatarOutfitSystem.OutfitItem item in outfitSystem.EquippedItems)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.assetId))
                continue;

            OutfitVisualEntry entry = visualCatalogue.Find(candidate =>
                candidate != null &&
                candidate.slot == item.slot &&
                candidate.assetId == item.assetId &&
                candidate.prefab != null);

            Transform mount = GetMount(item.slot);
            if (entry == null || mount == null)
            {
                Debug.LogWarning("No outfit visual or mount configured for " +
                    item.slot + " (" + item.assetId + ").", this);
                continue;
            }

            GameObject instance = Instantiate(entry.prefab, mount, false);
            instance.transform.localPosition = Vector3.zero;
            instance.transform.localRotation = Quaternion.identity;
            instance.transform.localScale = Vector3.one;
            spawned[item.slot] = instance;
            applied++;
        }

        return applied;
    }

    /// <summary>Removes visuals created by this loader, without touching the avatar.</summary>
    public void ClearVisuals()
    {
        foreach (GameObject instance in spawned.Values)
        {
            if (instance != null)
                Destroy(instance);
        }

        spawned.Clear();
    }

    private Transform GetMount(AvatarOutfitSystem.OutfitSlot slot)
    {
        switch (slot)
        {
            case AvatarOutfitSystem.OutfitSlot.FullOutfit: return fullOutfitMount;
            case AvatarOutfitSystem.OutfitSlot.Headwear: return headwearMount;
            case AvatarOutfitSystem.OutfitSlot.Top: return topMount;
            case AvatarOutfitSystem.OutfitSlot.Bottom: return bottomMount;
            case AvatarOutfitSystem.OutfitSlot.Footwear: return footwearMount;
            case AvatarOutfitSystem.OutfitSlot.Cape: return capeMount;
            case AvatarOutfitSystem.OutfitSlot.Accessory: return accessoryMount;
            default: return null;
        }
    }

    private void OnDestroy()
    {
        ClearVisuals();
    }
}
