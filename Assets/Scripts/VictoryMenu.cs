
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryMenu : MonoBehaviour
{
    [Header("Scene Names")]
    [SerializeField] private string nextLevelScene = "FutureLevels";
    [SerializeField] private string menuScene = "Menu";

    // Next Level button
    public void NextLevel()
    {
        SceneManager.LoadScene(nextLevelScene);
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
