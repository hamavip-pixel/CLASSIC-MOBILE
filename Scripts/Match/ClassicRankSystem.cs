using UnityEngine;
using System;

public enum ClassicRank
{
    Bronze,
    Gold,
    Platinum,
    Diamond,
    Crown,
    Ace,
    AceMaster,
    AceDominator,
    Conqueror
}

public class ClassicRankSystem : MonoBehaviour
{
    [Header("Player Points")]
    public int points = 0;

    [Header("Rank Progress")]
    public int pointsPerStage = 100;

    public ClassicRank CurrentRank { get; private set; }

    public int CurrentStage { get; private set; }

    public event Action OnRankUpdated;

    private readonly string[] ranks =
    {
        "Bronze",
        "Gold",
        "Platinum",
        "Diamond",
        "Crown",
        "Ace",
        "Ace Master",
        "Ace Dominator",
        "Conqueror"
    };

    public void AddKillPoints()
    {
        AddPoints(10);
    }

    public void AddWinPoints()
    {
        AddPoints(50);
    }

    public void AddPlacementPoints(int position)
    {
        if (position == 1)
            AddPoints(50);
        else if (position <= 5)
            AddPoints(25);
        else if (position <= 10)
            AddPoints(10);
    }

    public void AddPoints(int amount)
    {
        points += Mathf.Max(0, amount);

        UpdateRank();

        OnRankUpdated?.Invoke();
    }

    private void UpdateRank()
    {
        int stage = points / pointsPerStage;

        if (stage >= 15)
        {
            CurrentRank = ClassicRank.Conqueror;
            CurrentStage = 3;
            return;
        }

        int rankIndex = stage / 3;

        CurrentRank = (ClassicRank)Mathf.Min(
            rankIndex,
            ranks.Length - 1
        );

        CurrentStage = (stage % 3) + 1;
    }

    public string GetRankName()
    {
        return ranks[(int)CurrentRank];
    }

    public int GetPoints()
    {
        return points;
    }

    public int GetPointsToNextStage()
    {
        if (CurrentRank == ClassicRank.Conqueror)
            return 0;

        return pointsPerStage - (points % pointsPerStage);
    }
}
