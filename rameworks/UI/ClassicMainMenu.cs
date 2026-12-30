
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class ClassicMainMenu : MonoBehaviour
{
    [Header("Lobby Character")]
    public GameObject lobbyCharacter;
    public Transform characterPosition;

    [Header("Game Scenes")]
    public string matchSceneName = "GameScene";

    [Header("UI Colors")]
    public Color backgroundColor = new Color(0.04f, 0.05f, 0.08f);
    public Color buttonColor = new Color(0.12f, 0.16f, 0.22f);
    public Color accentColor = new Color(1f, 0.65f, 0.08f);

    private Canvas canvas;
    private Text messageText;

    private void Start()
    {
        CreateLobby();
        PositionCharacter();
    }

    private void CreateLobby()
    {
        GameObject canvasObject = new GameObject("CLASSIC_LOBBY_CANVAS");
        canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObject.AddComponent<GraphicRaycaster>();

        GameObject background = CreatePanel(
            "LobbyBackground",
            canvas.transform,
            Vector2.zero,
            Vector2.one,
            backgroundColor
        );

        CreateText("CLASSIC MOBILE", canvas.transform,
            new Vector2(0.5f, 0.91f),
            new Vector2(0.5f, 0.91f),
            new Vector2(600, 90), 48, accentColor);

        CreateText("Telegram👇\nDev-@H4M4xIOS",
            canvas.transform,
            new Vector2(0.02f, 0.94f),
            new Vector2(0.02f, 0.94f),
            new Vector2(350, 100), 22, Color.white);

        CreateText("بەخێربێیت بۆ یاریی CLASSIC MOBILE",
            canvas.transform,
            new Vector2(0.5f, 0.82f),
            new Vector2(0.5f, 0.82f),
            new Vector2(700, 55), 25, Color.white);

        CreateText("$ 250,000",
            canvas.transform,
            new Vector2(0.91f, 0.94f),
            new Vector2(0.91f, 0.94f),
            new Vector2(300, 65), 30, accentColor);

        CreateButton("PLAY", new Vector2(0.5f, 0.16f),
            new Vector2(300, 90), StartMatch);

        CreateButton("INVENTORY", new Vector2(0.13f, 0.55f),
            new Vector2(250, 70), OpenInventory);

        CreateButton("CHARACTER", new Vector2(0.13f, 0.44f),
            new Vector2(250, 70), OpenCharacter);

        CreateButton("RANK", new Vector2(0.87f, 0.55f),
            new Vector2(250, 70), OpenRank);

        CreateButton("FRIENDS", new Vector2(0.87f, 0.44f),
            new Vector2(250, 70), OpenFriends);

        CreateButton("SETTINGS", new Vector2(0.87f, 0.33f),
            new Vector2(250, 70), OpenSettings);

        messageText = CreateText("",
            canvas.transform,
            new Vector2(0.5f, 0.28f),
            new Vector2(0.5f, 0.28f),
            new Vector2(650, 60), 24, Color.white);
    }

    private GameObject CreatePanel(
        string panelName,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Color color)
    {
        GameObject obj = new GameObject(panelName);
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = obj.AddComponent<Image>();
        image.color = color;

        return obj;
    }

    private Text CreateText(
        string value,
        Transform parent,
        Vector2 anchorMin,
        Vector2 anchorMax,
        Vector2 size,
        int fontSize,
        Color color)
    {
        GameObject obj = new GameObject("Text_" + value);
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;

        Text text = obj.AddComponent<Text>();
        text.text = value;
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;

        return text;
    }

    private void CreateButton(
        string label,
        Vector2 position,
        Vector2 size,
        Action action)
    {
        GameObject obj = new GameObject("Button_" + label);
        obj.transform.SetParent(canvas.transform, false);

        RectTransform rect = obj.AddComponent<RectTransform>();
        rect.anchorMin = position;
        rect.anchorMax = position;
        rect.sizeDelta = size;
        rect.anchoredPosition = Vector2.zero;

        Image image = obj.AddComponent<Image>();
        image.color = buttonColor;

        Button button = obj.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() => action?.Invoke());

        Text text = CreateText(label, obj.transform,
            Vector2.zero, Vector2.one, Vector2.zero, 24, Color.white);

        text.fontStyle = FontStyle.Bold;
    }

    private void PositionCharacter()
    {
        if (lobbyCharacter == null)
            return;

        if (characterPosition != null)
        {
            lobbyCharacter.transform.position =
                characterPosition.position;
            lobbyCharacter.transform.rotation =
                characterPosition.rotation;
        }

        lobbyCharacter.SetActive(true);
    }

    private void ShowMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;
    }

    public void StartMatch()
    {
        if (Application.CanStreamedLevelBeLoaded(matchSceneName))
            SceneManager.LoadScene(matchSceneName);
        else
            ShowMessage("Game Scene not found!");
    }

    public void OpenInventory()
    {
        ShowMessage("Inventory - کەلوپەلەکان");
    }

    public void OpenCharacter()
    {
        ShowMessage("Character - ڕێکخستنی کارەکتەر");
    }

    public void OpenRank()
    {
        ShowMessage("Rank - پلەی یاریزان");
    }

    public void OpenFriends()
    {
        ShowMessage("Friends - هاوڕێکان");
    }

    public void OpenSettings()
    {
        ShowMessage("Settings - ڕێکخستنەکان");
    }
}
