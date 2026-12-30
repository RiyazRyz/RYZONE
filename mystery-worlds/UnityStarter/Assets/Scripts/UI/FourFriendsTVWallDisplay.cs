using UnityEngine;

/// <summary>
/// Displays up to four separately consented participant video feeds on four
/// physical TV screens in the Rest & Play Room. This is display-only:
/// a trusted WebRTC adapter must supply each participant's live Texture.
/// </summary>
public sealed class FourFriendsTVWallDisplay : MonoBehaviour
{
    [Header("Assign the four TV screen Renderers in the Rest Room")]
    [SerializeField] private Renderer[] tvScreens = new Renderer[4];

    [Header("Optional idle material for an empty TV")]
    [SerializeField] private Material idleMaterial;

    private static readonly int BaseMapId = Shader.PropertyToID("_BaseMap");
    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");
    private readonly MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();
    private readonly Texture[] activeFeeds = new Texture[4];

    private void Awake()
    {
        if (tvScreens == null || tvScreens.Length != 4)
        {
            Debug.LogWarning("FourFriendsTVWallDisplay needs exactly four TV screen slots.", this);
            return;
        }

        for (int i = 0; i < 4; i++)
            ClearParticipant(i);
    }

    /// <summary>Assigns an already-authorised live participant feed to one TV (0–3).</summary>
    public bool SetParticipantVideo(int slot, Texture liveTexture)
    {
        if (!IsValidSlot(slot) || liveTexture == null || tvScreens[slot] == null)
            return false;

        activeFeeds[slot] = liveTexture;
        ApplyTexture(tvScreens[slot], liveTexture);
        return true;
    }

    /// <summary>Clears a TV when its participant leaves or turns video off.</summary>
    public void ClearParticipant(int slot)
    {
        if (!IsValidSlot(slot))
            return;

        activeFeeds[slot] = null;
        Renderer screen = tvScreens[slot];
        if (screen == null)
            return;

        if (idleMaterial != null)
            screen.sharedMaterial = idleMaterial;
        else
        {
            screen.GetPropertyBlock(propertyBlock);
            propertyBlock.SetTexture(BaseMapId, null);
            propertyBlock.SetTexture(MainTexId, null);
            screen.SetPropertyBlock(propertyBlock);
        }
    }

    public void ClearAllParticipants()
    {
        for (int i = 0; i < 4; i++)
            ClearParticipant(i);
    }

    private bool IsValidSlot(int slot)
    {
        return slot >= 0 && slot < 4 && tvScreens != null && tvScreens.Length == 4;
    }

    private void ApplyTexture(Renderer screen, Texture texture)
    {
        screen.GetPropertyBlock(propertyBlock);
        propertyBlock.SetTexture(BaseMapId, texture);
        propertyBlock.SetTexture(MainTexId, texture);
        screen.SetPropertyBlock(propertyBlock);
    }

    private void OnDisable()
    {
        ClearAllParticipants();
    }
}
