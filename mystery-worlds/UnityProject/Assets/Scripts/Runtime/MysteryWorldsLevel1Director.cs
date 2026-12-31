using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Runtime progression for MYSTERY WORLDS Level 1: Golden Egg.
/// Puzzle solving is submitted by authored puzzle UI/interactors; this component
/// does not auto-complete puzzles when the player enters a trigger.
/// </summary>
[DisallowMultipleComponent]
public sealed class MysteryWorldsLevel1Director : MonoBehaviour
{
    [Serializable]
    public sealed class PuzzleDefinition
    {
        public string id;
        [TextArea] public string clue;
        [Tooltip("Author the actual answer in the Inspector. Do not expose this field in player UI.")]
        public string solution;
    }

    [Header("Level 1 puzzle sequence")]
    [SerializeField] private PuzzleDefinition[] puzzles;
    [SerializeField] private Transform startCheckpoint;
    [SerializeField] private Transform goldenEggSpawn;

    [Header("Events for HUD/audio/scene objects")]
    public UnityEvent<string> onObjectiveChanged;
    public UnityEvent<string> onPuzzleSolved;
    public UnityEvent onGoldenEggUnlocked;
    public UnityEvent onLevelCompleted;
    public UnityEvent onCheckpointRespawn;

    private readonly HashSet<string> solvedPuzzleIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    private bool goldenEggCollected;
    private bool levelCompleted;

    public int PuzzleCount => puzzles == null ? 0 : puzzles.Length;
    public int SolvedPuzzleCount => solvedPuzzleIds.Count;
    public bool IsGoldenEggUnlocked => AllPuzzlesSolved();
    public bool IsLevelCompleted => levelCompleted;

    private void Start()
    {
        PublishObjective();
    }

    /// <summary>
    /// Called by a puzzle UI/interactor after the player submits an answer.
    /// Returns false for unknown puzzle IDs, incorrect answers, or completed levels.
    /// </summary>
    public bool SubmitPuzzleAnswer(string puzzleId, string submittedAnswer)
    {
        if (levelCompleted || string.IsNullOrWhiteSpace(puzzleId) || string.IsNullOrWhiteSpace(submittedAnswer))
            return false;

        PuzzleDefinition puzzle = FindPuzzle(puzzleId);
        if (puzzle == null || string.IsNullOrWhiteSpace(puzzle.solution))
            return false;

        if (!string.Equals(puzzle.solution.Trim(), submittedAnswer.Trim(), StringComparison.OrdinalIgnoreCase))
            return false;

        if (solvedPuzzleIds.Add(puzzle.id))
        {
            onPuzzleSolved?.Invoke(puzzle.id);
            if (AllPuzzlesSolved())
            {
                onGoldenEggUnlocked?.Invoke();
                onObjectiveChanged?.Invoke("Golden Egg unlocked — reach the crystal chamber.");
            }
            else
            {
                PublishObjective();
            }
        }

        return true;
    }

    /// <summary>Call from the Golden Egg interaction button after range/trigger validation.</summary>
    public bool TryCollectGoldenEgg()
    {
        if (levelCompleted || goldenEggCollected || !AllPuzzlesSolved())
            return false;

        goldenEggCollected = true;
        levelCompleted = true;
        onObjectiveChanged?.Invoke("Level 1 complete — Golden Egg discovered!");
        onLevelCompleted?.Invoke();
        return true;
    }

    /// <summary>Respawn helper for a player-death or fall-recovery system.</summary>
    public void RespawnAtCheckpoint(Transform player)
    {
        if (player == null) return;
        Transform point = startCheckpoint != null ? startCheckpoint : transform;
        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;
        player.SetPositionAndRotation(point.position, point.rotation);
        if (controller != null) controller.enabled = true;
        onCheckpointRespawn?.Invoke();
    }

    /// <summary>Allows a checkpoint trigger to set a new respawn point at runtime.</summary>
    public void SetCheckpoint(Transform checkpoint)
    {
        if (checkpoint != null)
            startCheckpoint = checkpoint;
    }

    private PuzzleDefinition FindPuzzle(string id)
    {
        if (puzzles == null) return null;
        foreach (PuzzleDefinition puzzle in puzzles)
        {
            if (puzzle != null && string.Equals(puzzle.id, id, StringComparison.OrdinalIgnoreCase))
                return puzzle;
        }
        return null;
    }

    private bool AllPuzzlesSolved()
    {
        if (puzzles == null || puzzles.Length == 0) return false;
        foreach (PuzzleDefinition puzzle in puzzles)
        {
            if (puzzle == null || string.IsNullOrWhiteSpace(puzzle.id) || !solvedPuzzleIds.Contains(puzzle.id))
                return false;
        }
        return true;
    }

    private void PublishObjective()
    {
        if (levelCompleted) return;
        int total = PuzzleCount;
        onObjectiveChanged?.Invoke($"Solve the Lost Crystal mysteries ({SolvedPuzzleCount}/{total}).");
    }
}
