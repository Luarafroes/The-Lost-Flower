
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Opens the Level1 screen
    public void PlayGame()
    {
        SceneManager.LoadScene("Level1");
    }

    // Opens the Credits screen
    public void OpenCredits()
{
    PlayerPrefs.SetString("PreviousScene", "Menu");
    SceneManager.LoadScene("Credits");
}

    // Closes the game
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game closed!");
    }
}
