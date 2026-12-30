using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Local policy scaffold for a private four-person call.
/// This does NOT capture, transmit, receive, or render audio/video.
/// Connect a reviewed WebRTC client and authenticated room service before release.
/// </summary>
public sealed class FourFriendVideoCallPolicy : MonoBehaviour
{
    public const int MaxParticipants = 4;

    [SerializeField] private bool cameraOptedIn;
    [SerializeField] private bool microphoneOptedIn;
    [SerializeField] private bool joinedByExplicitAction;

    private readonly HashSet<string> participantIds = new HashSet<string>();

    public bool CameraOptedIn => joinedByExplicitAction && cameraOptedIn;
    public bool MicrophoneOptedIn => joinedByExplicitAction && microphoneOptedIn;
    public bool IsJoined => joinedByExplicitAction;
    public int ParticipantCount => participantIds.Count;

    public event Action<bool> CameraConsentChanged;
    public event Action<bool> MicrophoneConsentChanged;
    public event Action<int> ParticipantCountChanged;
    public event Action<string> PolicyNotice;

    /// <summary>Call only from the player's explicit Join Call button.</summary>
    public bool TryJoinCall()
    {
        joinedByExplicitAction = true;
        cameraOptedIn = false;
        microphoneOptedIn = false;
        CameraConsentChanged?.Invoke(false);
        MicrophoneConsentChanged?.Invoke(false);
        PolicyNotice?.Invoke("Joined call. Camera and microphone are off.");
        return true;
    }

    /// <summary>Call only from the player's explicit camera toggle.</summary>
    public void SetCameraOptIn(bool enabled)
    {
        if (!joinedByExplicitAction && enabled)
        {
            PolicyNotice?.Invoke("Join the call before enabling the camera.");
            return;
        }

        cameraOptedIn = enabled;
        CameraConsentChanged?.Invoke(CameraOptedIn);
    }

    /// <summary>Call only from the player's explicit microphone toggle.</summary>
    public void SetMicrophoneOptIn(bool enabled)
    {
        if (!joinedByExplicitAction && enabled)
        {
            PolicyNotice?.Invoke("Join the call before enabling the microphone.");
            return;
        }

        microphoneOptedIn = enabled;
        MicrophoneConsentChanged?.Invoke(MicrophoneOptedIn);
    }

    /// <summary>
    /// Apply only server-verified participant changes. Never trust a client-supplied
    /// participant list as proof of room membership or consent.
    /// </summary>
    public bool TrySetVerifiedParticipant(string authenticatedUserId, bool present)
    {
        if (string.IsNullOrWhiteSpace(authenticatedUserId))
            return false;

        if (present)
        {
            if (participantIds.Contains(authenticatedUserId))
                return true;

            if (participantIds.Count >= MaxParticipants)
            {
                PolicyNotice?.Invoke("This call already has four participants.");
                return false;
            }

            participantIds.Add(authenticatedUserId);
        }
        else
        {
            participantIds.Remove(authenticatedUserId);
        }

        ParticipantCountChanged?.Invoke(participantIds.Count);
        return true;
    }

    public void LeaveCall()
    {
        joinedByExplicitAction = false;
        cameraOptedIn = false;
        microphoneOptedIn = false;
        CameraConsentChanged?.Invoke(false);
        MicrophoneConsentChanged?.Invoke(false);
        participantIds.Clear();
        ParticipantCountChanged?.Invoke(0);
        PolicyNotice?.Invoke("You left the call. Camera and microphone are off.");
    }

    private void OnDisable()
    {
        // Fail closed if this component or scene is disabled.
        LeaveCall();
    }
}
