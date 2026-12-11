
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Opens the Levels screen
    public void PlayGame()
    {
        SceneManager.LoadScene("Levels");
    }

    // Closes the game
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game closed!");
    }
}
