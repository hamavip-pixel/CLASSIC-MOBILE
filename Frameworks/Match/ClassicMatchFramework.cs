using UnityEngine;
using System;

public class ClassicMatchFramework : MonoBehaviour
{
    public int maxPlayers = 250;
    public int currentPlayers = 0;

    public bool matchStarted;

    public event Action OnMatchStarted;
    public event Action OnMatchEnded;

    public bool StartMatch()
    {
        if (matchStarted || currentPlayers < 1)
            return false;

        matchStarted = true;
        OnMatchStarted?.Invoke();

        return true;
    }

    public void EndMatch()
    {
        if (!matchStarted)
            return;

        matchStarted = false;
        OnMatchEnded?.Invoke();
    }

    public bool AddPlayer()
    {
        if (currentPlayers >= maxPlayers)
            return false;

        currentPlayers++;
        return true;
    }

    public void RemovePlayer()
    {
        currentPlayers = Mathf.Max(0, currentPlayers - 1);
    }
}
