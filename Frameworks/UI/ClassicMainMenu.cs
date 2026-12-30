
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;

public class ClassicMainMenu : MonoBehaviour
{
    public static ClassicMainMenu Instance;

    [Header("Scene Names")]
    public string lobbyScene = "Lobby";
    public string gameScene = "GameScene";

    [Header("UI References")]
    public GameObject inventoryPanel;
    public GameObject characterPanel;
    public GameObject shopPanel;
    public GameObject cratesPanel;
    public GameObject rankingPanel;
    public GameObject friendsPanel;
    public GameObject settingsPanel;

    [Header("Lobby")]
    public GameObject lobbyCharacter;

    [Header("Currency")]
    public int playerMoney = 250000;
    public Text moneyText;

    [Header("Music")]
    public ClassicMusicManager musicManager;

    private GameObject currentPanel;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        CloseAllPanels();
        UpdateMoney();

        if (musicManager == null)
            musicManager = ClassicMusicManager.Instance;

        if (lobbyCharacter != null)
            lobbyCharacter.SetActive(true);
    }

    public void Play()
    {
        CloseAllPanels();

        if (ClassicGameManager.Instance != null)
        {
            ClassicGameManager.Instance.StartGame();
            return;
        }

        if (!string.IsNullOrEmpty(gameScene))
            SceneManager.LoadScene(gameScene);
    }

    public void OpenInventory()
    {
        OpenPanel(inventoryPanel);
    }

    public void OpenCharacter()
    {
        OpenPanel(characterPanel);
    }

    public void OpenShop()
    {
        OpenPanel(shopPanel);
    }

    public void OpenCrates()
    {
        OpenPanel(cratesPanel);
    }

    public void OpenRanking()
    {
        OpenPanel(rankingPanel);
    }

    public void OpenFriends()
    {
        OpenPanel(friendsPanel);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
        {
            OpenPanel(settingsPanel);
            return;
        }

        if (ClassicSettingsFramework.Instance != null)
            ClassicSettingsFramework.Instance.OpenSettings();
    }

    private void OpenPanel(GameObject panel)
    {
        CloseAllPanels();

        if (panel == null)
        {
            Debug.LogWarning("CLASSIC MENU: Panel is not assigned!");
            return;
        }

        panel.SetActive(true);
        currentPanel = panel;

        if (lobbyCharacter != null)
            lobbyCharacter.SetActive(false);
    }

    public void CloseCurrentPanel()
    {
        if (currentPanel != null)
            currentPanel.SetActive(false);

        currentPanel = null;

        if (lobbyCharacter != null)
            lobbyCharacter.SetActive(true);
    }

    public void CloseAllPanels()
    {
        SetPanelOff(inventoryPanel);
        SetPanelOff(characterPanel);
        SetPanelOff(shopPanel);
        SetPanelOff(cratesPanel);
        SetPanelOff(rankingPanel);
        SetPanelOff(friendsPanel);
        SetPanelOff(settingsPanel);

        currentPanel = null;
    }

    private void SetPanelOff(GameObject panel)
    {
        if (panel != null)
            panel.SetActive(false);
    }

    public void UpdateMoney()
    {
        if (moneyText != null)
            moneyText.text = "$ " + playerMoney.ToString("N0");
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0)
            return;

        playerMoney += amount;
        UpdateMoney();
    }

    public bool SpendMoney(int amount)
    {
        if (amount <= 0 || playerMoney < amount)
            return false;

        playerMoney -= amount;
        UpdateMoney();

        return true;
    }

    public void ToggleMusic(bool enabled)
    {
        if (musicManager != null)
            musicManager.SetMusicEnabled(enabled);
    }

    public void SetMusicVolume(float volume)
    {
        if (musicManager != null)
            musicManager.SetMusicVolume(volume);
    }

    public void QuitGame()
    {
        Debug.Log("CLASSIC MOBILE: Closing game");
        Application.Quit();
    }
}
