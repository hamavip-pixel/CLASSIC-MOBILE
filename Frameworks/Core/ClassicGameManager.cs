using UnityEngine;
using System;

public class ClassicGameManager : MonoBehaviour
{
    public static ClassicGameManager Instance { get; private set; }

    public bool GameStarted { get; private set; }

    public event Action OnGameStarted;
    public event Action OnGameClosed;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartGame()
    {
        GameStarted = true;
        OnGameStarted?.Invoke();

        Debug.Log("CLASSIC MOBILE: Game Started");
    }

    public void CloseGame()
    {
        GameStarted = false;
        OnGameClosed?.Invoke();
    }
}
