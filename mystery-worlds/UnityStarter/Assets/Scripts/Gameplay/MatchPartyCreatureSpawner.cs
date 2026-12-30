using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Local companion-creature spawner for MatchPartyCreatureRoster.
/// Assign an original creature prefab and up to four spawn points in the Inspector.
/// Register each authenticated player's local/network avatar Transform through
/// RegisterPlayerTransform. A trusted multiplayer adapter must update the roster.
/// </summary>
[DisallowMultipleComponent]
public sealed class MatchPartyCreatureSpawner : MonoBehaviour
{
    [SerializeField] private MatchPartyCreatureRoster roster;
    [SerializeField] private GameObject creaturePrefab;
    [SerializeField] private Transform[] spawnPoints = new Transform[MatchPartyCreatureRoster.MaximumPlayers];
    [SerializeField] private bool parentCreaturesToThisObject;

    private readonly Dictionary<string, GameObject> spawned = new Dictionary<string, GameObject>(StringComparer.Ordinal);
    private readonly Dictionary<string, int> assignedPoints = new Dictionary<string, int>(StringComparer.Ordinal);
    private readonly Dictionary<string, Transform> playerTargets = new Dictionary<string, Transform>(StringComparer.Ordinal);
    private readonly HashSet<int> usedPoints = new HashSet<int>();

    private void OnEnable()
    {
        if (roster == null) roster = FindObjectOfType<MatchPartyCreatureRoster>();
        if (roster == null)
        {
            Debug.LogWarning("MatchPartyCreatureSpawner: assign a MatchPartyCreatureRoster.", this);
            return;
        }

        roster.PlayerJoined += HandlePlayerJoined;
        roster.PlayerWentOffline += HandlePlayerOffline;
        roster.MatchExitRequested += HandleMatchExit;
        ReconcileRoster();
    }

    private void OnDisable()
    {
        if (roster != null)
        {
            roster.PlayerJoined -= HandlePlayerJoined;
            roster.PlayerWentOffline -= HandlePlayerOffline;
            roster.MatchExitRequested -= HandleMatchExit;
        }
    }

    private void OnDestroy()
    {
        DespawnAll();
    }

    /// <summary>
    /// Register the player avatar after the trusted match adapter has verified
    /// that player identity and avatar belong to this active match.
    /// May be called before or after the creature is spawned.
    /// </summary>
    public bool RegisterPlayerTransform(string playerId, Transform playerTransform)
    {
        if (string.IsNullOrWhiteSpace(playerId) || playerTransform == null || roster == null)
            return false;

        IReadOnlyList<MatchPartyCreatureRoster.PlayerSlot> players = roster.GetRoster();
        bool isActive = false;
        for (int i = 0; i < players.Count; i++)
        {
            MatchPartyCreatureRoster.PlayerSlot player = players[i];
            if (player != null && player.IsOnline &&
                string.Equals(player.PlayerId, playerId, StringComparison.Ordinal))
            {
                isActive = true;
                break;
            }
        }
        if (!isActive) return false;

        playerTargets[playerId] = playerTransform;
        AttachFollow(playerId);
        return true;
    }

    public void UnregisterPlayerTransform(string playerId)
    {
        if (string.IsNullOrWhiteSpace(playerId)) return;
        playerTargets.Remove(playerId);
        if (spawned.TryGetValue(playerId, out GameObject instance) && instance != null)
        {
            MatchCreatureFollowTarget follow = instance.GetComponent<MatchCreatureFollowTarget>();
            if (follow != null) follow.ClearTarget();
        }
    }

    private void ReconcileRoster()
    {
        if (roster == null) return;
        IReadOnlyList<MatchPartyCreatureRoster.PlayerSlot> players = roster.GetRoster();
        for (int i = 0; i < players.Count; i++)
        {
            MatchPartyCreatureRoster.PlayerSlot player = players[i];
            if (player != null && player.IsOnline) SpawnFor(player);
        }
    }

    private void HandlePlayerJoined(MatchPartyCreatureRoster.PlayerSlot player) => SpawnFor(player);

    private void HandlePlayerOffline(MatchPartyCreatureRoster.PlayerSlot player)
    {
        if (player == null || string.IsNullOrWhiteSpace(player.PlayerId)) return;
        DespawnFor(player.PlayerId);
    }

    private void HandleMatchExit() => DespawnAll();

    private void SpawnFor(MatchPartyCreatureRoster.PlayerSlot player)
    {
        if (player == null || string.IsNullOrWhiteSpace(player.PlayerId) || !player.IsOnline)
            return;
        if (spawned.ContainsKey(player.PlayerId)) return;
        if (creaturePrefab == null)
        {
            Debug.LogWarning("MatchPartyCreatureSpawner: assign the creature prefab in the Inspector.", this);
            return;
        }

        int pointIndex = FindFreePoint();
        if (pointIndex < 0)
        {
            Debug.LogWarning("MatchPartyCreatureSpawner: no free creature spawn point (maximum four).", this);
            return;
        }

        Transform point = GetPoint(pointIndex);
        Vector3 position = point != null ? point.position : transform.position + FallbackOffset(pointIndex);
        Quaternion rotation = point != null ? point.rotation : transform.rotation;
        GameObject instance = Instantiate(creaturePrefab, position, rotation,
            parentCreaturesToThisObject ? transform : null);
        instance.name = "Companion_" + SafeName(player.DisplayName) + "_" + pointIndex;
        spawned.Add(player.PlayerId, instance);
        assignedPoints.Add(player.PlayerId, pointIndex);
        usedPoints.Add(pointIndex);
        AttachFollow(player.PlayerId);
    }

    private void AttachFollow(string playerId)
    {
        if (!spawned.TryGetValue(playerId, out GameObject instance) || instance == null)
            return;
        if (!playerTargets.TryGetValue(playerId, out Transform target) || target == null)
            return;

        MatchCreatureFollowTarget follow = instance.GetComponent<MatchCreatureFollowTarget>();
        if (follow == null) follow = instance.AddComponent<MatchCreatureFollowTarget>();
        follow.SetTarget(target);
    }

    private void DespawnFor(string playerId)
    {
        playerTargets.Remove(playerId);
        if (spawned.TryGetValue(playerId, out GameObject instance))
        {
            if (instance != null) Destroy(instance);
            spawned.Remove(playerId);
        }

        if (assignedPoints.TryGetValue(playerId, out int pointIndex))
        {
            assignedPoints.Remove(playerId);
            usedPoints.Remove(pointIndex);
        }
    }

    private void DespawnAll()
    {
        foreach (GameObject instance in spawned.Values)
            if (instance != null) Destroy(instance);
        spawned.Clear();
        assignedPoints.Clear();
        playerTargets.Clear();
        usedPoints.Clear();
    }

    private int FindFreePoint()
    {
        int count = spawnPoints == null ? 0 : Mathf.Min(spawnPoints.Length, MatchPartyCreatureRoster.MaximumPlayers);
        for (int i = 0; i < count; i++)
            if (!usedPoints.Contains(i)) return i;
        return -1;
    }

    private Transform GetPoint(int index)
    {
        if (spawnPoints != null && index < spawnPoints.Length && spawnPoints[index] != null)
            return spawnPoints[index];
        return null;
    }

    private static Vector3 FallbackOffset(int index)
    {
        switch (index)
        {
            case 0: return new Vector3(-2f, 0f, -2f);
            case 1: return new Vector3(2f, 0f, -2f);
            case 2: return new Vector3(-2f, 0f, 2f);
            default: return new Vector3(2f, 0f, 2f);
        }
    }

    private static string SafeName(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "Player";
        foreach (char c in System.IO.Path.GetInvalidFileNameChars())
            value = value.Replace(c, '_');
        return value.Replace(' ', '_');
    }
}
