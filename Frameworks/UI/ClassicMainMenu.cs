using UnityEngine;
using UnityEngine.SceneManagement;

public class ClassicMainMenu : MonoBehaviour
{
    public void Play()
    {
        Debug.Log("دەستپێکردنی یاری");

        if (ClassicGameManager.Instance != null)
            ClassicGameManager.Instance.StartGame();
    }

    public void OpenInventory()
    {
        Debug.Log("کەلوپەلەکان");
    }

    public void OpenCharacter()
    {
        Debug.Log("کارەکتەر و قژ و دەموچاو");
    }

    public void OpenShop()
    {
        Debug.Log("دووکان");
    }

    public void OpenCrates()
    {
        Debug.Log("سنووقەکان");
    }

    public void OpenRanking()
    {
        Debug.Log("پلەبەندی یاریزانان");
    }

    public void OpenFriends()
    {
        Debug.Log("هاوڕێکان");
    }

    public void OpenSettings()
    {
        Debug.Log("ڕێکخستنەکان");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
