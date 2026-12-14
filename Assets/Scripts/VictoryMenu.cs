
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryMenu : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string creditsScene = "Credits";
    [SerializeField] private string menuScene = "Menu";

    // Credits button
    public void OpenCredits()
{
    PlayerPrefs.SetString("PreviousScene", "Victory");
    SceneManager.LoadScene("Credits");
}

    // Menu button
    public void BackToMenu()
    {
        SceneManager.LoadScene(menuScene);
    }

    // Close Game button
    public void CloseGame()
    {
        Debug.Log("Closing game...");
        Application.Quit();
    }
}
