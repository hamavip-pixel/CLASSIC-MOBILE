
// File: Assets/Frameworks/UI/ClassicMainMenu.cs

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ClassicMainMenu : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject inventoryPanel;
    public GameObject friendsPanel;
    public GameObject profilePanel;

    [Header("UI Text")]
    public Text moneyText;
    public Text playerNameText;

    [Header("Game Scene")]
    public string gameScene = "GameScene";

    [Header("Player Information")]
    public string playerName = "Player";
    public int playerMoney = 250000;

    private void Start()
    {
        UpdateMoney();

        if (playerNameText != null)
            playerNameText.text = playerName;

        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        SetPanel(mainMenuPanel, true);
        SetPanel(settingsPanel, false);
        SetPanel(inventoryPanel, false);
        SetPanel(friendsPanel, false);
        SetPanel(profilePanel, false);
    }

    public void Play()
    {
        if (string.IsNullOrWhiteSpace(gameScene))
        {
            Debug.LogError("CLASSIC MOBILE: Game Scene name is empty!");
            return;
        }

        SceneManager.LoadScene(gameScene);
    }

    public void OpenSettings()
    {
        SetPanel(mainMenuPanel, false);
        SetPanel(settingsPanel, true);
    }

    public void OpenInventory()
    {
        SetPanel(mainMenuPanel, false);
        SetPanel(inventoryPanel, true);
    }

    public void OpenFriends()
    {
        SetPanel(mainMenuPanel, false);
        SetPanel(friendsPanel, true);
    }

    public void OpenProfile()
    {
        SetPanel(mainMenuPanel, false);
        SetPanel(profilePanel, true);
    }

    public void BackToMainMenu()
    {
        ShowMainMenu();
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;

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

    private void UpdateMoney()
    {
        if (moneyText != null)
            moneyText.text = "$" + playerMoney.ToString("N0");
    }

    private void SetPanel(GameObject panel, bool state)
    {
        if (panel != null)
            panel.SetActive(state);
    }
}
