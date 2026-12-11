
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // Opens the game scene
    public void PlayGame()
    {
        SceneManager.LoadScene("Level1");
    }

    // Closes the game
    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game closed!");
    }
}
