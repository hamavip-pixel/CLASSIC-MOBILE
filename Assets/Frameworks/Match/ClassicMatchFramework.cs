
// File: Assets/Frameworks/Match/ClassicMatchFramework.cs

using UnityEngine;
using System;
using System.Collections.Generic;

public class ClassicMatchFramework : MonoBehaviour
{
    public static ClassicMatchFramework Instance { get; private set; }

    [Header("Match Settings")]
    public int maximumPlayers = 250;
    public int minimumPlayers = 2;
    public int currentPlayers = 0;

    [Header("Match Status")]
    public bool matchStarted = false;
    public bool matchFinished = false;

    public List<string> connectedPlayers = new List<string>();

    public event Action OnMatchStarted;
    public event Action OnMatchFinished;
    public event Action<int> OnPlayerCountChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public bool AddPlayer(string playerId)
    {
        if (string.IsNullOrWhiteSpace(playerId))
            return false;

        if (matchStarted || matchFinished)
            return false;

        if (connectedPlayers.Contains(playerId))
            return false;

        if (connectedPlayers.Count >= maximumPlayers)
            return false;

        connectedPlayers.Add(playerId);
        currentPlayers = connectedPlayers.Count;

        OnPlayerCountChanged?.Invoke(currentPlayers);
        return true;
    }

    public bool RemovePlayer(string playerId)
    {
        if (matchStarted || matchFinished)
            return false;

        bool removed = connectedPlayers.Remove(playerId);

        if (removed)
        {
            currentPlayers = connectedPlayers.Count;
            OnPlayerCountChanged?.Invoke(currentPlayers);
        }

        return removed;
    }

    public bool StartMatch()
    {
        if (matchStarted || matchFinished)
            return false;

        if (currentPlayers < minimumPlayers)
        {
            Debug.LogWarning("CLASSIC MOBILE: Not enough players.");
            return false;
        }

        matchStarted = true;
        OnMatchStarted?.Invoke();

        Debug.Log("CLASSIC MOBILE: Match Started!");
        return true;
    }

    public void FinishMatch()
    {
        if (!matchStarted)
            return;

        matchStarted = false;
        matchFinished = true;

        OnMatchFinished?.Invoke();

        Debug.Log("CLASSIC MOBILE: Match Finished!");
    }

    public void ResetMatch()
    {
        connectedPlayers.Clear();

        currentPlayers = 0;
        matchStarted = false;
        matchFinished = false;

        OnPlayerCountChanged?.Invoke(currentPlayers);
    }

    public int GetPlayerCount()
    {
        return connectedPlayers.Count;
    }

    public bool IsMatchFull()
    {
        return connectedPlayers.Count >= maximumPlayers;
    }
}
