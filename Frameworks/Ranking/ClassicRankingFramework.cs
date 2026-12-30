using UnityEngine;
using System;

public enum ClassicFrameworkRank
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

public class ClassicRankingFramework : MonoBehaviour
{
    public int points;

    public int pointsPerStage = 100;

    public ClassicFrameworkRank Rank { get; private set; }

    public int Stage { get; private set; }

    public event Action OnRankChanged;

    public void AddPoints(int amount)
    {
        points = Mathf.Max(0, points + amount);

        UpdateRank();
        OnRankChanged?.Invoke();
    }

    private void UpdateRank()
    {
        int totalStages = points / pointsPerStage;

        if (totalStages >= 15)
        {
            Rank = ClassicFrameworkRank.Conqueror;
            Stage = 3;
            return;
        }

        Rank = (ClassicFrameworkRank)(totalStages / 3);
        Stage = (totalStages % 3) + 1;
    }
}
