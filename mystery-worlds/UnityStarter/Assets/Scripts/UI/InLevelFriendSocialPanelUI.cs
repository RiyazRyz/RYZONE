using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Inspector-wired UI adapter for the in-level friend social panel.
/// Assign buttons and status Text in the Unity Inspector. Friend selection and
/// all call/gift decisions must come from the authenticated app/backend layer.
/// This class does not create network calls, transfer media, spend coins, or
/// activate membership on its own.
/// </summary>
[DisallowMultipleComponent]
public sealed class InLevelFriendSocialPanelUI : MonoBehaviour
{
    [Header("Controller")]
    [SerializeField] private InLevelFriendSocialActions socialActions;
    [SerializeField] private FourFriendVideoCallPolicy callPolicy;

    [Header("Call buttons")]
    [SerializeField] private Button videoCallButton;
    [SerializeField] private Button acceptCallButton;
    [SerializeField] private Button declineCallButton;
    [SerializeField] private Button cameraToggleButton;
    [SerializeField] private Button microphoneToggleButton;
    [SerializeField] private Button endCallButton;

    [Header("Gift buttons")]
    [SerializeField] private Button acceptGiftButton;
    [SerializeField] private Button declineGiftButton;

    [Header("Status")]
    [SerializeField] private Text statusText;
    [SerializeField] private Text cameraStateText;
    [SerializeField] private Text microphoneStateText;

    private string selectedVerifiedFriendId;

    private void Awake()
    {
        if (socialActions == null) socialActions = GetComponent<InLevelFriendSocialActions>();
        if (callPolicy == null) callPolicy = GetComponent<FourFriendVideoCallPolicy>();
        Bind(videoCallButton, OnVideoCallPressed);
        Bind(acceptCallButton, OnAcceptCallPressed);
        Bind(declineCallButton, OnDeclineCallPressed);
        Bind(cameraToggleButton, OnCameraTogglePressed);
        Bind(microphoneToggleButton, OnMicrophoneTogglePressed);
        Bind(endCallButton, OnEndCallPressed);
        Bind(acceptGiftButton, OnAcceptGiftPressed);
        Bind(declineGiftButton, OnDeclineGiftPressed);
    }

    private void OnEnable()
    {
        if (socialActions != null) socialActions.SocialStatusChanged += SetStatus;
        Refresh();
    }

    private void OnDisable()
    {
        if (socialActions != null) socialActions.SocialStatusChanged -= SetStatus;
    }

    /// <summary>Call from the authenticated friend picker after a friend is selected.</summary>
    public void SetSelectedVerifiedFriend(string authenticatedFriendUserId)
    {
        selectedVerifiedFriendId = authenticatedFriendUserId;
        if (videoCallButton != null) videoCallButton.interactable = !string.IsNullOrWhiteSpace(selectedVerifiedFriendId);
    }

    public void Refresh()
    {
        if (videoCallButton != null) videoCallButton.interactable = !string.IsNullOrWhiteSpace(selectedVerifiedFriendId) && socialActions != null;
        if (acceptCallButton != null) acceptCallButton.interactable = socialActions != null && socialActions.HasIncomingCall;
        if (declineCallButton != null) declineCallButton.interactable = socialActions != null && socialActions.HasIncomingCall;
        if (acceptGiftButton != null) acceptGiftButton.interactable = socialActions != null && socialActions.HasPendingGift;
        if (declineGiftButton != null) declineGiftButton.interactable = socialActions != null && socialActions.HasPendingGift;
        if (cameraToggleButton != null) cameraToggleButton.interactable = callPolicy != null && callPolicy.IsJoined;
        if (microphoneToggleButton != null) microphoneToggleButton.interactable = callPolicy != null && callPolicy.IsJoined;
        if (endCallButton != null) endCallButton.interactable = callPolicy != null && callPolicy.IsJoined;
        UpdateDeviceLabels();
    }

    private void OnVideoCallPressed()
    {
        if (socialActions == null || string.IsNullOrWhiteSpace(selectedVerifiedFriendId))
        {
            SetStatus("Choose an authenticated friend first.");
            return;
        }
        socialActions.RequestCall(selectedVerifiedFriendId);
        Refresh();
    }

    private void OnAcceptCallPressed() { if (socialActions != null) socialActions.AcceptIncomingCall(); Refresh(); }
    private void OnDeclineCallPressed() { if (socialActions != null) socialActions.DeclineIncomingCall(); Refresh(); }

    private void OnCameraTogglePressed()
    {
        if (callPolicy == null || !callPolicy.IsJoined) return;
        callPolicy.SetCameraOptIn(!callPolicy.CameraOptedIn);
        UpdateDeviceLabels();
    }

    private void OnMicrophoneTogglePressed()
    {
        if (callPolicy == null || !callPolicy.IsJoined) return;
        callPolicy.SetMicrophoneOptIn(!callPolicy.MicrophoneOptedIn);
        UpdateDeviceLabels();
    }

    private void OnEndCallPressed() { if (socialActions != null) socialActions.EndCall(); Refresh(); }
    private void OnAcceptGiftPressed() { if (socialActions != null) socialActions.AcceptGift(); Refresh(); }
    private void OnDeclineGiftPressed() { if (socialActions != null) socialActions.DeclineGift(); Refresh(); }

    private void UpdateDeviceLabels()
    {
        if (cameraStateText != null)
            cameraStateText.text = "Camera: " + (callPolicy != null && callPolicy.CameraOptedIn ? "ON" : "OFF");
        if (microphoneStateText != null)
            microphoneStateText.text = "Microphone: " + (callPolicy != null && callPolicy.MicrophoneOptedIn ? "ON" : "OFF");
    }

    private void SetStatus(string message)
    {
        if (statusText != null) statusText.text = message;
        Refresh();
    }

    private static void Bind(Button button, UnityEngine.Events.UnityAction action)
    {
        if (button == null) return;
        button.onClick.RemoveListener(action);
        button.onClick.AddListener(action);
    }
}
