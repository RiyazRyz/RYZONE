using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

/// <summary>
/// Unity UI binding for the four-player MYSTERY WORLDS lobby.
/// Assign four card views and buttons in the Inspector. A trusted session layer
/// must supply the authenticated local player ID and populate the roster.
/// This component is a local UI adapter, not an online authority.
/// </summary>
public sealed class MatchLobbyReadyUI : MonoBehaviour
{
    [Serializable]
    public sealed class PlayerCard
    {
        public Text playerName;
        public Text readyStatus;
        public Text leaderStatus;
        public Button readyButton;
        public Text readyButtonLabel;
        public Button inviteButton;
    }

    [SerializeField] private MatchPartyCreatureRoster roster;
    [SerializeField] private FriendsInviteUI friendsInviteUI;
    [SerializeField] private PlayerCard[] playerCards = new PlayerCard[MatchPartyCreatureRoster.MaximumPlayers];
    [SerializeField] private Button leaderStartButton;
    [SerializeField] private Text leaderStartButtonLabel;
    [SerializeField] private Text lobbyStatusText;
    [SerializeField] private string authenticatedLocalPlayerId;

    public event Action<int> InviteSlotRequested;

    private UnityAction[] readyHandlers;
    private UnityAction[] inviteHandlers;

    private void OnEnable()
    {
        if (roster != null)
            roster.RosterChanged += Refresh;
        WireButtons();
        Refresh();
    }

    private void OnDisable()
    {
        if (roster != null)
            roster.RosterChanged -= Refresh;
        UnwireButtons();
    }

    /// <summary>
    /// Call after the trusted session layer has authenticated the local player.
    /// </summary>
    public void SetAuthenticatedLocalPlayer(string playerId)
    {
        authenticatedLocalPlayerId = playerId;
        Refresh();
    }

    private void WireButtons()
    {
        if (playerCards == null)
            return;

        readyHandlers = new UnityAction[playerCards.Length];
        inviteHandlers = new UnityAction[playerCards.Length];
        for (int i = 0; i < playerCards.Length; i++)
        {
            int slotIndex = i;
            PlayerCard card = playerCards[i];
            if (card == null)
                continue;

            readyHandlers[i] = ToggleLocalReady;
            inviteHandlers[i] = () =>
            {
                InviteSlotRequested?.Invoke(slotIndex);
                if (friendsInviteUI != null)
                    friendsInviteUI.OpenInvitePanel();
            };
            if (card.readyButton != null)
                card.readyButton.onClick.AddListener(readyHandlers[i]);
            if (card.inviteButton != null)
                card.inviteButton.onClick.AddListener(inviteHandlers[i]);
        }

        if (leaderStartButton != null)
            leaderStartButton.onClick.AddListener(StartAsLeader);
    }

    private void UnwireButtons()
    {
        if (playerCards != null)
        {
            for (int i = 0; i < playerCards.Length; i++)
            {
                PlayerCard card = playerCards[i];
                if (card == null) continue;
                if (card.readyButton != null && readyHandlers != null && i < readyHandlers.Length)
                    card.readyButton.onClick.RemoveListener(readyHandlers[i]);
                if (card.inviteButton != null && inviteHandlers != null && i < inviteHandlers.Length)
                    card.inviteButton.onClick.RemoveListener(inviteHandlers[i]);
            }
            readyHandlers = null;
            inviteHandlers = null;
        }

        if (leaderStartButton != null)
            leaderStartButton.onClick.RemoveListener(StartAsLeader);
    }

    private void ToggleLocalReady()
    {
        if (roster == null || string.IsNullOrWhiteSpace(authenticatedLocalPlayerId))
            return;

        bool currentReady = false;
        foreach (MatchPartyCreatureRoster.PlayerSlot slot in roster.GetRoster())
        {
            if (slot != null && string.Equals(
                slot.PlayerId, authenticatedLocalPlayerId, StringComparison.Ordinal))
            {
                currentReady = slot.IsReady;
                break;
            }
        }

        roster.SetPlayerReady(authenticatedLocalPlayerId, !currentReady);
        Refresh();
    }

    private void StartAsLeader()
    {
        if (roster == null || string.IsNullOrWhiteSpace(authenticatedLocalPlayerId))
            return;

        roster.TryStartGame(authenticatedLocalPlayerId);
        Refresh();
    }

    public void Refresh()
    {
        if (roster == null)
        {
            SetStatus("Lobby is not connected.");
            SetStartButton(false, "START");
            return;
        }

        MatchPartyCreatureRoster.PlayerSlot[] slots = roster.GetFourLobbyDisplaySlots();
        int count = Mathf.Min(playerCards == null ? 0 : playerCards.Length, slots.Length);

        for (int i = 0; i < count; i++)
        {
            PlayerCard card = playerCards[i];
            if (card == null) continue;

            MatchPartyCreatureRoster.PlayerSlot slot = slots[i];
            bool occupied = slot != null;
            bool isLocal = occupied && string.Equals(
                slot.PlayerId, authenticatedLocalPlayerId, StringComparison.Ordinal);

            SetText(card.playerName, occupied ? slot.DisplayName : "Invite Player");
            SetText(card.readyStatus, !occupied ? "EMPTY" :
                (!slot.IsOnline ? "OFFLINE" : (slot.IsReady ? "READY" : "NOT READY")));
            SetText(card.leaderStatus, occupied &&
                string.Equals(slot.PlayerId, roster.LeaderPlayerId, StringComparison.Ordinal)
                ? "LEADER" : string.Empty);

            if (card.readyButton != null)
                card.readyButton.interactable = isLocal && slot.IsOnline &&
                    !roster.HasStartedGameplay;
            SetText(card.readyButtonLabel, occupied && slot.IsReady ? "NOT READY" : "READY");

            if (card.inviteButton != null)
                card.inviteButton.gameObject.SetActive(!occupied && !roster.HasStartedGameplay);
        }

        bool localIsLeader = string.Equals(
            authenticatedLocalPlayerId, roster.LeaderPlayerId, StringComparison.Ordinal);
        SetStartButton(localIsLeader && roster.CanLeaderStart,
            roster.HasStartedGameplay ? "STARTED" : "START");

        if (roster.HasStartedGameplay)
            SetStatus("Game started.");
        else if (roster.CanLeaderStart)
            SetStatus("All players ready. Leader can start.");
        else
            SetStatus("Waiting for all connected players to press READY.");
    }

    private void SetStartButton(bool interactable, string label)
    {
        if (leaderStartButton != null)
            leaderStartButton.interactable = interactable;
        SetText(leaderStartButtonLabel, label);
    }

    private void SetStatus(string message)
    {
        SetText(lobbyStatusText, message);
    }

    private static void SetText(Text target, string value)
    {
        if (target != null)
            target.text = value;
    }
}
