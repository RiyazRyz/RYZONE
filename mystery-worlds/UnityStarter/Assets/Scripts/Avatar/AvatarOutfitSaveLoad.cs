using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Saves and restores the player's equipped outfit across level scenes.
/// Stores only outfit asset IDs and slot metadata, never photos or personal
/// image data. Validate ownership with the game's inventory service before
/// calling SaveCurrentOutfit in a production multiplayer build.
/// </summary>
public class AvatarOutfitSaveLoad : MonoBehaviour
{
    private const string OutfitKey = "mw.savedAvatarOutfit";

    [Serializable]
    private class SavedOutfitItem
    {
        public int slot;
        public string assetId;
        public string displayName;
    }

    [Serializable]
    private class SavedOutfitData
    {
        public List<SavedOutfitItem> items = new List<SavedOutfitItem>();
    }

    /// <summary>Persist the currently equipped wardrobe slots locally.</summary>
    public bool SaveCurrentOutfit(AvatarOutfitSystem outfitSystem)
    {
        if (outfitSystem == null)
            return false;

        SavedOutfitData data = new SavedOutfitData();

        foreach (AvatarOutfitSystem.OutfitItem item in outfitSystem.EquippedItems)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.assetId))
                continue;

            data.items.Add(new SavedOutfitItem
            {
                slot = (int)item.slot,
                assetId = item.assetId,
                displayName = item.displayName ?? ""
            });
        }

        PlayerPrefs.SetString(OutfitKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
        return true;
    }

    /// <summary>Restore saved wardrobe slots into the outfit system.</summary>
    public bool RestoreSavedOutfit(AvatarOutfitSystem outfitSystem)
    {
        if (outfitSystem == null || !PlayerPrefs.HasKey(OutfitKey))
            return false;

        string json = PlayerPrefs.GetString(OutfitKey, "");
        if (string.IsNullOrWhiteSpace(json))
            return false;

        SavedOutfitData data;
        try
        {
            data = JsonUtility.FromJson<SavedOutfitData>(json);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Saved outfit data could not be read: " + exception.Message, this);
            return false;
        }

        if (data == null || data.items == null)
            return false;

        outfitSystem.ClearOutfit();

        foreach (SavedOutfitItem item in data.items)
        {
            if (item == null ||
                string.IsNullOrWhiteSpace(item.assetId) ||
                !Enum.IsDefined(typeof(AvatarOutfitSystem.OutfitSlot), item.slot))
                continue;

            outfitSystem.EquipItem(
                (AvatarOutfitSystem.OutfitSlot)item.slot,
                item.assetId,
                item.displayName);
        }

        return true;
    }

    public void ClearSavedOutfit()
    {
        PlayerPrefs.DeleteKey(OutfitKey);
        PlayerPrefs.Save();
    }
}
