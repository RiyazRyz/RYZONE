using System;
using UnityEngine;

/// <summary>
/// Local prototype for the player's account-style XP and level progression.
/// Game stage/mission numbers are separate from this player level.
/// IMPORTANT: PlayerPrefs is only local prototype storage. A production game
/// must validate XP awards and sync progression through an authenticated server.
/// </summary>
public sealed class PlayerLevelProgression : MonoBehaviour
{
    public event Action<int, int> ExperienceChanged; // level, XP remaining to next level
    public event Action<int> LevelUp;

    [Header("Progression curve")]
    [SerializeField, Min(1)] private int startingLevel = 1;
    [SerializeField, Min(1)] private int xpForFirstLevel = 100;
    [SerializeField, Min(0)] private int extraXpPerLevel = 50;

    private const string TotalXpKey = "MW_Player_TotalXP_v1";
    private long totalXp;

    public int Level { get; private set; }
    public long TotalXP => totalXp;
    public long XPIntoCurrentLevel { get; private set; }
    public long XPRequiredForNextLevel { get; private set; }
    public long XPRemaining => Math.Max(0L, XPRequiredForNextLevel - XPIntoCurrentLevel);

    private void Awake()
    {
        totalXp = Math.Max(0L, (long)PlayerPrefs.GetInt(TotalXpKey, 0));
        Recalculate(false);
    }

    /// <summary>
    /// Adds XP from a verified gameplay event. Do not call directly from
    /// untrusted client events in a networked release.
    /// </summary>
    public void AddXP(int amount)
    {
        if (amount <= 0) return;

        int oldLevel = Level;
        totalXp = Math.Min(long.MaxValue / 2, totalXp + amount);
        PlayerPrefs.SetInt(TotalXpKey, (int)Math.Min(int.MaxValue, totalXp));
        PlayerPrefs.Save();

        Recalculate(false);
        ExperienceChanged?.Invoke(Level, (int)Math.Min(int.MaxValue, XPRemaining));

        if (Level > oldLevel)
            LevelUp?.Invoke(Level);
    }

    /// <summary>Call after loading the authenticated profile from a future server.</summary>
    public void LoadServerTotalXP(long serverTotalXp)
    {
        totalXp = Math.Max(0L, serverTotalXp);
        PlayerPrefs.SetInt(TotalXpKey, (int)Math.Min(int.MaxValue, totalXp));
        PlayerPrefs.Save();
        Recalculate(true);
    }

    private void Recalculate(bool notify)
    {
        long remainingTotal = totalXp;
        int calculatedLevel = Mathf.Max(1, startingLevel);
        long threshold = Math.Max(1, xpForFirstLevel);

        while (remainingTotal >= threshold && calculatedLevel < 100000)
        {
            remainingTotal -= threshold;
            calculatedLevel++;
            threshold = Math.Min(long.MaxValue / 2,
                threshold + Math.Max(0, extraXpPerLevel));
        }

        Level = calculatedLevel;
        XPIntoCurrentLevel = remainingTotal;
        XPRequiredForNextLevel = threshold;

        if (notify)
            ExperienceChanged?.Invoke(Level, (int)Math.Min(int.MaxValue, XPRemaining));
    }
}
