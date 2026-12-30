
using System;
using UnityEngine;

public class ClassicRankingSystem : MonoBehaviour
{
    public static ClassicRankingSystem Instance;

    public enum RankTier
    {
        Bronze,
        Silver,
        Gold,
        Platinum,
        Diamond,
        Crown,
        Ace,
        Conqueror
    }

    [Header("Player Ranking")]
    public int rankingPoints = 0;
    public int seasonNumber = 1;
    public int totalWins = 0;
    public int totalKills = 0;
    public int totalMatches = 0;

    [Header("Rank Settings")]
    public int pointsPerKill = 5;
    public int pointsPerWin = 25;
    public int pointsPerMatch = 5;

    public RankTier CurrentRank { get; private set; }

    public event Action OnRankChanged;
    public event Action OnRankingUpdated;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        LoadRanking();
        UpdateRank();
    }

    public void AddMatchResult(
        int kills,
        bool won,
        bool survived)
    {
        kills = Mathf.Max(0, kills);

        totalMatches++;
        totalKills += kills;

        int earnedPoints = kills * pointsPerKill;

        if (won)
        {
            totalWins++;
            earnedPoints += pointsPerWin;
        }

        if (survived)
            earnedPoints += pointsPerMatch;

        AddPoints(earnedPoints);
        SaveRanking();
    }

    public void AddPoints(int amount)
    {
        RankTier oldRank = CurrentRank;

        rankingPoints = Mathf.Max(0, rankingPoints + amount);

        UpdateRank();

        if (oldRank != CurrentRank)
            OnRankChanged?.Invoke();

        OnRankingUpdated?.Invoke();
        SaveRanking();
    }

    public void RemovePoints(int amount)
    {
        AddPoints(-Mathf.Abs(amount));
    }

    private void UpdateRank()
    {
        RankTier oldRank = CurrentRank;

        if (rankingPoints >= 5000)
            CurrentRank = RankTier.Conqueror;
        else if (rankingPoints >= 4200)
            CurrentRank = RankTier.Ace;
        else if (rankingPoints >= 3500)
            CurrentRank = RankTier.Crown;
        else if (rankingPoints >= 2800)
            CurrentRank = RankTier.Diamond;
        else if (rankingPoints >= 2100)
            CurrentRank = RankTier.Platinum;
        else if (rankingPoints >= 1400)
            CurrentRank = RankTier.Gold;
        else if (rankingPoints >= 700)
            CurrentRank = RankTier.Silver;
        else
            CurrentRank = RankTier.Bronze;

        if (oldRank != CurrentRank)
            OnRankChanged?.Invoke();
    }

    public string GetRankName()
    {
        switch (CurrentRank)
        {
            case RankTier.Bronze: return "Bronze";
            case RankTier.Silver: return "Silver";
            case RankTier.Gold: return "Gold";
            case RankTier.Platinum: return "Platinum";
            case RankTier.Diamond: return "Diamond";
            case RankTier.Crown: return "Crown";
            case RankTier.Ace: return "Ace";
            case RankTier.Conqueror: return "Conqueror";
            default: return "Bronze";
        }
    }

    public int GetPointsToNextRank()
    {
        switch (CurrentRank)
        {
            case RankTier.Bronze: return 700 - rankingPoints;
            case RankTier.Silver: return 1400 - rankingPoints;
            case RankTier.Gold: return 2100 - rankingPoints;
            case RankTier.Platinum: return 2800 - rankingPoints;
            case RankTier.Diamond: return 3500 - rankingPoints;
            case RankTier.Crown: return 4200 - rankingPoints;
            case RankTier.Ace: return 5000 - rankingPoints;
            default: return 0;
        }
    }

    public float GetRankProgress()
    {
        int lower = GetRankMinimumPoints();
        int upper = GetRankMaximumPoints();

        if (upper <= lower)
            return 1f;

        return Mathf.Clamp01(
            (float)(rankingPoints - lower) / (upper - lower)
        );
    }

    private int GetRankMinimumPoints()
    {
        switch (CurrentRank)
        {
            case RankTier.Silver: return 700;
            case RankTier.Gold: return 1400;
            case RankTier.Platinum: return 2100;
            case RankTier.Diamond: return 2800;
            case RankTier.Crown: return 3500;
            case RankTier.Ace: return 4200;
            case RankTier.Conqueror: return 5000;
            default: return 0;
        }
    }

    private int GetRankMaximumPoints()
    {
        switch (CurrentRank)
        {
            case RankTier.Bronze: return 700;
            case RankTier.Silver: return 1400;
            case RankTier.Gold: return 2100;
            case RankTier.Platinum: return 2800;
            case RankTier.Diamond: return 3500;
            case RankTier.Crown: return 4200;
            case RankTier.Ace: return 5000;
            default: return 5000;
        }
    }

    public float GetWinRate()
    {
        if (totalMatches == 0)
            return 0f;

        return (float)totalWins / totalMatches * 100f;
    }

    public float GetAverageKills()
    {
        if (totalMatches == 0)
            return 0f;

        return (float)totalKills / totalMatches;
    }

    public void StartNewSeason()
    {
        seasonNumber++;
        rankingPoints = 0;

        UpdateRank();
        SaveRanking();

        OnRankingUpdated?.Invoke();
        OnRankChanged?.Invoke();
    }

    public void SaveRanking()
    {
        PlayerPrefs.SetInt("CM_RankPoints", rankingPoints);
        PlayerPrefs.SetInt("CM_Season", seasonNumber);
        PlayerPrefs.SetInt("CM_TotalWins", totalWins);
        PlayerPrefs.SetInt("CM_TotalKills", totalKills);
        PlayerPrefs.SetInt("CM_TotalMatches", totalMatches);

        PlayerPrefs.Save();
    }

    private void LoadRanking()
    {
        rankingPoints = PlayerPrefs.GetInt("CM_RankPoints", 0);
        seasonNumber = PlayerPrefs.GetInt("CM_Season", 1);
        totalWins = PlayerPrefs.GetInt("CM_TotalWins", 0);
        totalKills = PlayerPrefs.GetInt("CM_TotalKills", 0);
        totalMatches = PlayerPrefs.GetInt("CM_TotalMatches", 0);
    }
}
