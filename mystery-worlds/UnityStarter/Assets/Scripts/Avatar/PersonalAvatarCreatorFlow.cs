using System;
using UnityEngine;

/// <summary>
/// MYSTERY WORLDS personal avatar creator flow prototype.
/// This manages the selection/preview/approval state only.
/// A secure, consent-based photo picker, AI generation service, storage,
/// and rigged 3D avatar pipeline must be integrated separately.
/// Do not store raw photo data in this component.
/// </summary>
public class PersonalAvatarCreatorFlow : MonoBehaviour
{
    public enum AvatarStyle
    {
        Cartoon,
        RealHuman
    }

    public enum CreatorState
    {
        NotStarted,
        StyleSelected,
        PreviewReady,
        Approved
    }

    [Header("Creator selection")]
    [SerializeField] private AvatarStyle selectedStyle = AvatarStyle.Cartoon;
    [SerializeField] private CreatorState state = CreatorState.NotStarted;

    [Header("Generated avatar reference")]
    [SerializeField] private string generatedAvatarId = "";
    [SerializeField] private string recreatedOutfitId = "";

    public AvatarStyle SelectedStyle => selectedStyle;
    public CreatorState State => state;
    public string GeneratedAvatarId => generatedAvatarId;
    public string RecreatedOutfitId => recreatedOutfitId;

    public event Action<AvatarStyle> StyleSelected;
    public event Action<string, string> PreviewBecameReady;
    public event Action<string> AvatarApproved;

    public bool SelectStyle(AvatarStyle style)
    {
        if (state == CreatorState.Approved) return false;

        selectedStyle = style;
        state = CreatorState.StyleSelected;
        generatedAvatarId = "";
        recreatedOutfitId = "";
        StyleSelected?.Invoke(selectedStyle);
        return true;
    }

    /// <summary>
    /// Called only after a future secure AI service returns a preview asset ID.
    /// The service must separately enforce photo consent, privacy, and moderation.
    /// </summary>
    public bool SetGeneratedPreview(string avatarId, string outfitId)
    {
        if (state != CreatorState.StyleSelected ||
            string.IsNullOrWhiteSpace(avatarId))
            return false;

        generatedAvatarId = avatarId;
        recreatedOutfitId = outfitId ?? "";
        state = CreatorState.PreviewReady;
        PreviewBecameReady?.Invoke(generatedAvatarId, recreatedOutfitId);
        return true;
    }

    /// <summary>Only a player-approved preview can become the active avatar.</summary>
    public bool ApprovePreview()
    {
        if (state != CreatorState.PreviewReady ||
            string.IsNullOrWhiteSpace(generatedAvatarId))
            return false;

        state = CreatorState.Approved;
        AvatarApproved?.Invoke(generatedAvatarId);
        return true;
    }

    public void StartOver()
    {
        generatedAvatarId = "";
        recreatedOutfitId = "";
        state = CreatorState.NotStarted;
    }
}
