
using UnityEngine;
using UnityEngine.InputSystem;

public class HowToPlayManager : MonoBehaviour
{
    [Header("How To Play Panel")]
    [SerializeField] private GameObject howToPlayPanel;

    private bool instructionsOpen = true;

    void Start()
    {
        // Make sure the game is not paused.
        Time.timeScale = 1f;

        // Show the instructions.
        howToPlayPanel.SetActive(true);

        // Pause the game.
        Time.timeScale = 0f;
    }

    void Update()
    {
        // Wait for the player to press E.
        if (instructionsOpen && Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                StartGame();
            }
        }
    }

    void StartGame()
    {
        instructionsOpen = false;

        // Hide the instructions.
        howToPlayPanel.SetActive(false);

        // Resume the game.
        Time.timeScale = 1f;
    }

    void OnDestroy()
    {
        // Prevent the game from staying paused.
        Time.timeScale = 1f;
    }
}
