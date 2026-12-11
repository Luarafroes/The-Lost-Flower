
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelsManager : MonoBehaviour
{
    // Opens Level 1
    public void LoadLevel1()
    {
        SceneManager.LoadScene("Level1");
    }

    // Opens the Future Levels screen
    public void LoadFutureLevels()
    {
        SceneManager.LoadScene("FutureLevels");
    }

    // Returns to the Main Menu
    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
