using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Local match-roster rules for MYSTERY WORLDS.
/// A trusted online match service must call these methods after authenticating
/// friend membership and connection state. This component does not network players.
/// </summary>
public sealed class MatchPartyCreatureRoster : MonoBehaviour
{
    public const int MaximumPlayers = 4;

    [Serializable]
    public sealed class PlayerSlot
    {
        public string PlayerId;
        public string DisplayName;
        public bool IsOnline;
        public bool IsLocalPlayer;
        public bool IsReady;
        public int CreatureSlot;
    }

    [SerializeField] private bool matchRunning;
    [SerializeField] private bool matchFinished;
    [SerializeField] private bool gameplayStarted;
    [SerializeField] private string leaderPlayerId;
    [SerializeField] private List<PlayerSlot> players = new List<PlayerSlot>();

    public event Action<PlayerSlot> PlayerJoined;
    public event Action<PlayerSlot> PlayerWentOffline;
    public event Action<PlayerSlot> PlayerCreatureRequested;
    public event Action MatchExitRequested;
    public event Action RosterChanged;
    public event Action<PlayerSlot> PlayerReadyChanged;
    public event Action GameStartRequested;

    public string LeaderPlayerId => leaderPlayerId;
    public bool HasStartedGameplay => gameplayStarted;

    public int ActivePlayerCount
    {
        get
        {
            int count = 0;
            foreach (PlayerSlot player in players)
                if (player != null && player.IsOnline) count++;
            return count;
        }
    }

    public int ActiveCreatureCount => matchFinished ? 0 : ActivePlayerCount;
    public bool CanJoinMidMatch => matchRunning && !matchFinished && !gameplayStarted && ActivePlayerCount < MaximumPlayers;

    // Read-only roster queries for UI and future trusted match-service adapters.
    // These local values must never be treated as server-authoritative recall approval.
    public int RegisteredPlayerCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < players.Count; i++)
            {
                PlayerSlot player = players[i];
                if (player == null || string.IsNullOrWhiteSpace(player.PlayerId))
                    continue;

                bool duplicate = false;
                for (int previous = 0; previous < i; previous++)
                {
                    PlayerSlot earlier = players[previous];
                    if (earlier != null && string.Equals(
                        earlier.PlayerId, player.PlayerId, StringComparison.Ordinal))
                    {
                        duplicate = true;
                        break;
                    }
                }

                if (!duplicate) count++;
            }
            return count;
        }
    }

    public bool HasThreeRegisteredPlayers => RegisteredPlayerCount == 3;
    public bool IsMatchActive => matchRunning && !matchFinished;

    public bool IsPlayerRegistered(string playerId)
    {
        return FindPlayer(playerId) != null;
    }

    public bool IsPlayerOnline(string playerId)
    {
        PlayerSlot player = FindPlayer(playerId);
        return player != null && player.IsOnline;
    }

    /// <summary>Start a solo or friends match with the host as the first player.</summary>
    public bool StartMatch(string playerId, string displayName)
    {
        if (matchRunning || matchFinished || string.IsNullOrWhiteSpace(playerId))
            return false;

        players.Clear();
        matchRunning = true;
        gameplayStarted = false;
        leaderPlayerId = playerId;
        AddPlayerInternal(playerId, displayName, true);
        RosterChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// Called only after the trusted friends service verifies that the arriving
    /// friend is invited/eligible and the match has an open slot.
    /// </summary>
    public bool TryJoinMidMatch(string playerId, string displayName)
    {
        if (!CanJoinMidMatch || gameplayStarted || string.IsNullOrWhiteSpace(playerId))
            return false;

        if (FindPlayer(playerId) != null)
            return false;

        AddPlayerInternal(playerId, displayName, false);
        RosterChanged?.Invoke();
        return true;
    }

    /// <summary>Mark a disconnected/left friend offline; keep their slot history.</summary>
    public bool MarkPlayerOffline(string playerId)
    {
        PlayerSlot player = FindPlayer(playerId);
        if (player == null || !player.IsOnline || matchFinished)
            return false;

        player.IsOnline = false;
        player.IsReady = false;
        PlayerWentOffline?.Invoke(player);
        PlayerReadyChanged?.Invoke(player);
        RosterChanged?.Invoke();
        return true;
    }

    /// <summary>End the match and request all remaining players/creatures to exit.</summary>
    public void FinishMatch()
    {
        if (!matchRunning || matchFinished)
            return;

        matchFinished = true;
        matchRunning = false;
        foreach (PlayerSlot player in players)
            if (player != null) player.IsOnline = false;

        MatchExitRequested?.Invoke();
        RosterChanged?.Invoke();
    }


    /// <summary>
    /// Set ready state for an online player. The trusted lobby service must
    /// authenticate playerId before calling this local prototype method.
    /// </summary>
    public bool SetPlayerReady(string playerId, bool ready)
    {
        PlayerSlot player = FindPlayer(playerId);
        if (player == null || !player.IsOnline || matchFinished || gameplayStarted)
            return false;

        if (player.IsReady == ready)
            return true;

        player.IsReady = ready;
        PlayerReadyChanged?.Invoke(player);
        RosterChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// Leader may start once every connected lobby member is ready.
    /// Empty display slots do not block a smaller party from starting.
    /// </summary>
    public bool CanLeaderStart
    {
        get
        {
            if (!matchRunning || matchFinished || gameplayStarted ||
                ActivePlayerCount == 0 || !IsPlayerOnline(leaderPlayerId))
                return false;

            foreach (PlayerSlot player in players)
                if (player != null && player.IsOnline && !player.IsReady)
                    return false;

            return true;
        }
    }

    public bool TryStartGame(string requestingPlayerId)
    {
        if (!string.Equals(requestingPlayerId, leaderPlayerId, StringComparison.Ordinal) ||
            !CanLeaderStart)
            return false;

        gameplayStarted = true;
        GameStartRequested?.Invoke();
        RosterChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// Always returns four UI positions. Null entries are empty invite cards.
    /// </summary>
    public PlayerSlot[] GetFourLobbyDisplaySlots()
    {
        PlayerSlot[] displaySlots = new PlayerSlot[MaximumPlayers];
        int count = Mathf.Min(players.Count, MaximumPlayers);
        for (int i = 0; i < count; i++)
            displaySlots[i] = players[i];

        return displaySlots;
    }

    public IReadOnlyList<PlayerSlot> GetRoster()
    {
        return players.AsReadOnly();
    }

    private void AddPlayerInternal(string playerId, string displayName, bool isLocal)
    {
        PlayerSlot slot = new PlayerSlot
        {
            PlayerId = playerId,
            DisplayName = string.IsNullOrWhiteSpace(displayName) ? "Player" : displayName,
            IsOnline = true,
            IsLocalPlayer = isLocal,
            IsReady = false,
            CreatureSlot = players.Count
        };
        players.Add(slot);
        PlayerJoined?.Invoke(slot);
        PlayerCreatureRequested?.Invoke(slot);
    }

    private PlayerSlot FindPlayer(string playerId)
    {
        return players.Find(p => p != null &&
            string.Equals(p.PlayerId, playerId, StringComparison.Ordinal));
    }
}
