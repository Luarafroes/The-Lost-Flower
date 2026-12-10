
using UnityEngine;
using UnityEngine.InputSystem;

public class MushroomInteraction : MonoBehaviour
{
    private bool playerNearby = false;
    private PlayerMovement playerMovement;

    void Update()
    {
        if (playerNearby && Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                Debug.Log("Talking to the mushroom!");
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            playerMovement = other.GetComponent<PlayerMovement>();

            Debug.Log("Press E to talk");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            playerMovement = null;

            Debug.Log("You moved away from the mushroom.");
        }
    }
}
