using System;
using UnityEngine;

/// <summary>
/// Safe in-level social action coordinator. It exposes events for a future
/// authenticated backend adapter; it does not implement media, currency,
/// gift delivery, or membership activation.
/// </summary>
[DisallowMultipleComponent]
public sealed class InLevelFriendSocialActions : MonoBehaviour
{
    [SerializeField] private FourFriendVideoCallPolicy callPolicy;

    private string pendingIncomingCallId;
    private string pendingGiftId;
    private bool outgoingCallPending;

    public bool HasIncomingCall => !string.IsNullOrEmpty(pendingIncomingCallId);
    public bool HasPendingGift => !string.IsNullOrEmpty(pendingGiftId);
    public bool IsOutgoingCallPending => outgoingCallPending;

    public event Action<string> FriendCallInviteRequested;
    public event Action<string> IncomingCallAccepted;
    public event Action<string> IncomingCallDeclined;
    public event Action<string> GiftClaimRequested;
    public event Action<string> GiftDeclined;
    public event Action<string> SocialStatusChanged;

    private void Awake()
    {
        if (callPolicy == null)
            callPolicy = GetComponent<FourFriendVideoCallPolicy>();
    }

    /// <summary>Wire to the VIDEO CALL button after selecting a verified friend.</summary>
    public bool RequestCall(string verifiedFriendUserId)
    {
        if (string.IsNullOrWhiteSpace(verifiedFriendUserId) || outgoingCallPending || HasIncomingCall)
        {
            SocialStatusChanged?.Invoke("Select a valid friend or finish the current call request.");
            return false;
        }

        outgoingCallPending = true;
        FriendCallInviteRequested?.Invoke(verifiedFriendUserId);
        SocialStatusChanged?.Invoke("Call invitation sent. Waiting for your friend's acceptance.");
        return true;
    }

    /// <summary>Backend adapter calls this only after authenticating an incoming invitation.</summary>
    public void ReceiveVerifiedIncomingCall(string callId)
    {
        if (string.IsNullOrWhiteSpace(callId) || HasIncomingCall || (callPolicy != null && callPolicy.IsJoined))
            return;

        pendingIncomingCallId = callId;
        SocialStatusChanged?.Invoke("Incoming friend call. Accept or decline.");
    }

    /// <summary>Wire to an explicit ACCEPT button. This is the only path that joins.</summary>
    public bool AcceptIncomingCall()
    {
        if (!HasIncomingCall || callPolicy == null)
            return false;

        string acceptedCallId = pendingIncomingCallId;
        pendingIncomingCallId = null;
        if (!callPolicy.TryJoinCall())
            return false;

        IncomingCallAccepted?.Invoke(acceptedCallId);
        SocialStatusChanged?.Invoke("Call accepted. Camera and microphone are still OFF.");
        return true;
    }

    public void DeclineIncomingCall()
    {
        if (!HasIncomingCall) return;
        string declinedCallId = pendingIncomingCallId;
        pendingIncomingCallId = null;
        IncomingCallDeclined?.Invoke(declinedCallId);
        SocialStatusChanged?.Invoke("Call declined.");
    }

    /// <summary>Backend adapter reports the final state of an outgoing invite.</summary>
    public void ResolveOutgoingCallInvite(bool accepted)
    {
        outgoingCallPending = false;
        SocialStatusChanged?.Invoke(accepted
            ? "Your friend accepted. Waiting for secure call setup."
            : "Your friend did not accept the call.");
    }

    /// <summary>Backend adapter calls this only after the recipient accepted and the secure room was authorised.</summary>
    public bool JoinOutgoingCallAfterServerAcceptance(string authorisedCallId)
    {
        if (string.IsNullOrWhiteSpace(authorisedCallId) || callPolicy == null)
            return false;
        outgoingCallPending = false;
        bool joined = callPolicy.TryJoinCall();
        SocialStatusChanged?.Invoke(joined
            ? "Friend accepted. Joined call; camera and microphone are OFF."
            : "Could not join the call.");
        return joined;
    }

    /// <summary>Backend adapter calls this only after verifying a gift addressed to this account.</summary>
    public void ReceiveVerifiedGift(string giftId)
    {
        if (string.IsNullOrWhiteSpace(giftId) || HasPendingGift) return;
        pendingGiftId = giftId;
        SocialStatusChanged?.Invoke("A friend sent you a membership gift. Accept or decline.");
    }

    /// <summary>Wire to an explicit ACCEPT GIFT button. Only requests server redemption.</summary>
    public bool AcceptGift()
    {
        if (!HasPendingGift) return false;
        string gift = pendingGiftId;
        pendingGiftId = null;
        GiftClaimRequested?.Invoke(gift);
        SocialStatusChanged?.Invoke("Gift acceptance requested. Membership activates only after server confirmation.");
        return true;
    }

    public void DeclineGift()
    {
        if (!HasPendingGift) return;
        string gift = pendingGiftId;
        pendingGiftId = null;
        GiftDeclined?.Invoke(gift);
        SocialStatusChanged?.Invoke("Gift declined.");
    }

    /// <summary>Call only after the trusted service confirms the entitlement.</summary>
    public void ConfirmGiftActivatedByServer(DateTime expiresAtUtc)
    {
        if (expiresAtUtc.Kind != DateTimeKind.Utc)
        {
            SocialStatusChanged?.Invoke("Invalid membership expiry response.");
            return;
        }
        SocialStatusChanged?.Invoke("Membership gift active until " + expiresAtUtc.ToString("u") + ".");
    }

    public void EndCall()
    {
        if (callPolicy != null) callPolicy.LeaveCall();
        outgoingCallPending = false;
        pendingIncomingCallId = null;
        SocialStatusChanged?.Invoke("Call ended. Camera and microphone are OFF.");
    }
}
