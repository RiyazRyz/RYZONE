using System;
using UnityEngine;

/// <summary>
/// Local UI proposal state for a life-transfer recall.
/// This class records explicit consent only. It does NOT deduct lives, revive
/// players, validate team state authoritatively, or replace a trusted server
/// transaction. The server must independently re-check every rule and consent.
/// </summary>
[DisallowMultipleComponent]
public sealed class LifeTransferConsentProposal : MonoBehaviour
{
    public enum ProposalState
    {
        Idle,
        AwaitingConsent,
        BothConsented,
        Cancelled
    }

    [SerializeField] private ProposalState state = ProposalState.Idle;
    [SerializeField] private string donorPlayerId;
    [SerializeField] private string recipientPlayerId;
    [SerializeField] private bool donorConsented;
    [SerializeField] private bool recipientConsented;

    public ProposalState State => state;
    public string DonorPlayerId => donorPlayerId;
    public string RecipientPlayerId => recipientPlayerId;
    public bool DonorConsented => donorConsented;
    public bool RecipientConsented => recipientConsented;
    public bool HasBothConsents => state == ProposalState.BothConsented;

    public event Action ConsentStateChanged;

    /// <summary>
    /// Begin a UI proposal for two distinct players. This is not server approval.
    /// </summary>
    public bool TryBegin(string donorId, string recipientId)
    {
        if (state == ProposalState.AwaitingConsent ||
            state == ProposalState.BothConsented)
            return false;

        if (string.IsNullOrWhiteSpace(donorId) ||
            string.IsNullOrWhiteSpace(recipientId) ||
            string.Equals(donorId, recipientId, StringComparison.Ordinal))
            return false;

        donorPlayerId = donorId;
        recipientPlayerId = recipientId;
        donorConsented = false;
        recipientConsented = false;
        state = ProposalState.AwaitingConsent;
        ConsentStateChanged?.Invoke();
        return true;
    }

    /// <summary>Record a positive response only for the exact donor identity.</summary>
    public bool ConfirmDonor(string respondingPlayerId)
    {
        if (state != ProposalState.AwaitingConsent ||
            !string.Equals(respondingPlayerId, donorPlayerId, StringComparison.Ordinal))
            return false;

        donorConsented = true;
        RefreshState();
        return true;
    }

    /// <summary>
    /// Record a positive response only for the exact recipient identity.
    /// The recipient can invoke this from the spectator consent UI.
    /// </summary>
    public bool ConfirmRecipient(string respondingPlayerId)
    {
        if (state != ProposalState.AwaitingConsent ||
            !string.Equals(respondingPlayerId, recipientPlayerId, StringComparison.Ordinal))
            return false;

        recipientConsented = true;
        RefreshState();
        return true;
    }

    public void Cancel()
    {
        if (state != ProposalState.AwaitingConsent)
            return;

        state = ProposalState.Cancelled;
        donorConsented = false;
        recipientConsented = false;
        ConsentStateChanged?.Invoke();
    }

    private void RefreshState()
    {
        if (donorConsented && recipientConsented)
            state = ProposalState.BothConsented;

        ConsentStateChanged?.Invoke();
    }
}
