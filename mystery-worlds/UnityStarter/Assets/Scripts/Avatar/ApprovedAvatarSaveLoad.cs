using System;
using UnityEngine;

/// <summary>
/// MYSTERY WORLDS approved-avatar selection persistence prototype.
/// Stores only opaque avatar/outfit asset IDs, never raw photos or personal
/// image data. PlayerPrefs is local prototype storage only; production
/// multiplayer must use an authenticated, server-validated profile service.
/// </summary>
public class ApprovedAvatarSaveLoad : MonoBehaviour
{
    private const string AvatarIdKey = "mw.approvedAvatarId";
    private const string OutfitIdKey = "mw.approvedOutfitId";

    [Header("Runtime selection")]
    [SerializeField] private string activeAvatarId = "";
    [SerializeField] private string activeOutfitId = "";

    public string ActiveAvatarId => activeAvatarId;
    public string ActiveOutfitId => activeOutfitId;
    public bool HasApprovedAvatar => !string.IsNullOrWhiteSpace(activeAvatarId);

    public event Action<string, string> AvatarLoaded;
    public event Action<string, string> AvatarSaved;
    public event Action AvatarCleared;

    /// <summary>
    /// Save only after the player approves the preview and the content service
    /// confirms that the avatar and outfit asset IDs belong to this account.
    /// </summary>
    public bool SaveApprovedAvatar(string avatarId, string outfitId)
    {
        if (string.IsNullOrWhiteSpace(avatarId))
            return false;

        activeAvatarId = avatarId;
        activeOutfitId = outfitId ?? "";

        PlayerPrefs.SetString(AvatarIdKey, activeAvatarId);
        PlayerPrefs.SetString(OutfitIdKey, activeOutfitId);
        PlayerPrefs.Save();

        AvatarSaved?.Invoke(activeAvatarId, activeOutfitId);
        return true;
    }

    /// <summary>Load the locally saved selection for a prototype session.</summary>
    public bool LoadApprovedAvatar()
    {
        activeAvatarId = PlayerPrefs.GetString(AvatarIdKey, "");
        activeOutfitId = PlayerPrefs.GetString(OutfitIdKey, "");

        if (string.IsNullOrWhiteSpace(activeAvatarId))
        {
            activeOutfitId = "";
            return false;
        }

        AvatarLoaded?.Invoke(activeAvatarId, activeOutfitId);
        return true;
    }

    public void ClearSavedAvatar()
    {
        PlayerPrefs.DeleteKey(AvatarIdKey);
        PlayerPrefs.DeleteKey(OutfitIdKey);
        PlayerPrefs.Save();

        activeAvatarId = "";
        activeOutfitId = "";
        AvatarCleared?.Invoke();
    }
}
