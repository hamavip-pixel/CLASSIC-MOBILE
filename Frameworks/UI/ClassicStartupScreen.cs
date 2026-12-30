using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ClassicStartupScreen : MonoBehaviour
{
    public Text gameTitle;
    public Text telegramText;
    public Text developerText;
    public Text welcomeText;

    public GameObject startupPanel;
    public GameObject mainMenuPanel;

    private IEnumerator Start()
    {
        if (gameTitle != null)
            gameTitle.text = "CLASSIC MOBILE";

        if (telegramText != null)
            telegramText.text = "Telegram 👇";

        if (developerText != null)
            developerText.text = "Dev-@H4M4xIOS";

        if (welcomeText != null)
            welcomeText.text = "بەخێربێن بۆ یارییەکە";

        yield return new WaitForSeconds(4f);

        if (startupPanel != null)
            startupPanel.SetActive(false);

        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
    }
}
