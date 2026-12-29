using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// MYSTERY WORLDS avatar outfit and wardrobe prototype.
/// Stores approved outfit asset IDs and selected wardrobe slots.
/// A secure photo-to-outfit AI service, asset storage, 3D clothing meshes,
/// materials, fitting/cloth simulation, and server persistence must be
/// integrated separately. Do not store raw player photos in this component.
/// </summary>
public class AvatarOutfitSystem : MonoBehaviour
{
    public enum OutfitSlot
    {
        FullOutfit,
        Headwear,
        Top,
        Bottom,
        Footwear,
        Cape,
        Accessory
    }

    [Serializable]
    public class OutfitItem
    {
        public OutfitSlot slot;
        [Tooltip("Opaque approved clothing asset ID from the content service.")]
        public string assetId;
        public string displayName;
    }

    [Header("Current equipped items")]
    [SerializeField] private List<OutfitItem> equippedItems = new List<OutfitItem>();

    [Header("Photo recreation result")]
    [SerializeField] private string pendingRecreatedOutfitId = "";
    [SerializeField] private bool pendingOutfitApproved;

    public IReadOnlyList<OutfitItem> EquippedItems => equippedItems;
    public string PendingRecreatedOutfitId => pendingRecreatedOutfitId;
    public bool HasPendingOutfit => !string.IsNullOrWhiteSpace(pendingRecreatedOutfitId);

    public event Action<OutfitSlot, string> OutfitItemEquipped;
    public event Action<string> RecreatedOutfitApproved;
    public event Action OutfitCleared;

    /// <summary>
    /// Called when an external, consent-based AI service returns an outfit
    /// asset ID. The player must preview and approve it before equipping.
    /// </summary>
    public bool SetRecreatedOutfitPreview(string outfitAssetId)
    {
        if (string.IsNullOrWhiteSpace(outfitAssetId))
            return false;

        pendingRecreatedOutfitId = outfitAssetId;
        pendingOutfitApproved = false;
        return true;
    }

    public bool ApproveAndEquipRecreatedOutfit(string displayName = "My Recreated Outfit")
    {
        if (!HasPendingOutfit || pendingOutfitApproved)
            return false;

        pendingOutfitApproved = true;
        EquipItem(OutfitSlot.FullOutfit, pendingRecreatedOutfitId, displayName);
        RecreatedOutfitApproved?.Invoke(pendingRecreatedOutfitId);
        return true;
    }

    /// <summary>Equip a wardrobe item after the game inventory validates ownership.</summary>
    public bool EquipItem(OutfitSlot slot, string assetId, string displayName)
    {
        if (string.IsNullOrWhiteSpace(assetId))
            return false;

        OutfitItem existing = equippedItems.Find(item =>
            item != null && item.slot == slot);

        if (existing == null)
        {
            existing = new OutfitItem { slot = slot };
            equippedItems.Add(existing);
        }

        existing.assetId = assetId;
        existing.displayName = displayName ?? "";
        OutfitItemEquipped?.Invoke(slot, assetId);
        return true;
    }

    public bool UnequipItem(OutfitSlot slot)
    {
        int index = equippedItems.FindIndex(item =>
            item != null && item.slot == slot);

        if (index < 0)
            return false;

        equippedItems.RemoveAt(index);
        return true;
    }

    public void ClearOutfit()
    {
        equippedItems.Clear();
        OutfitCleared?.Invoke();
    }

    public void CancelRecreatedOutfitPreview()
    {
        pendingRecreatedOutfitId = "";
        pendingOutfitApproved = false;
    }
}
