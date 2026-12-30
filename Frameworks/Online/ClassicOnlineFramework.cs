using UnityEngine;
using System;

public class ClassicOnlineFramework : MonoBehaviour
{
    public bool IsConnected { get; private set; }

    public string PlayerId { get; private set; }

    public event Action OnConnected;
    public event Action OnDisconnected;

    public void SetConnected(string playerId)
    {
        if (string.IsNullOrEmpty(playerId))
            return;

        PlayerId = playerId;
        IsConnected = true;

        OnConnected?.Invoke();
    }

    public void SetDisconnected()
    {
        IsConnected = false;
        PlayerId = null;

        OnDisconnected?.Invoke();
    }
}
