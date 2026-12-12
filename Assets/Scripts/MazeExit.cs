
using UnityEngine;
using UnityEngine.SceneManagement;

public class MazeExit : MonoBehaviour
{
    [Header("Victory Scene")]
    [SerializeField] private string victorySceneName = "Victory";

    private bool hasFinished = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasFinished)
            return;

        if (other.CompareTag("Player"))
        {
            hasFinished = true;

            Debug.Log("Lily reached the exit! Victory!");

            SceneManager.LoadScene("Victory");
        }
    }
}
