
using UnityEngine;
using UnityEngine.InputSystem;

public class DoorInteraction : MonoBehaviour
{
    private bool playerNearby = false;
    private bool doorOpened = false;

    private void Update()
    {
        if (playerNearby && !doorOpened && Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                TryOpenDoor();
            }
        }
    }

    private void TryOpenDoor()
    {
        if (InventoryManager.Instance != null &&
            InventoryManager.Instance.HasKey)
        {
            OpenDoor();
        }
        else
        {
            ShowLockedMessage();
        }
    }

    private void ShowLockedMessage()
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ShowDialogue("The door is locked I need to find the key!");
        }
    }

    private void OpenDoor()
    {
        doorOpened = true;

        InventoryManager.Instance.UseKey();

        Debug.Log("Door opened!");

        // Hide the shared dialogue box.
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.HideDialogue();
        }

        // Disable the door's collider and sprite.
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        Collider2D doorCollider = GetComponent<Collider2D>();

        if (sprite != null)
            sprite.enabled = false;

        if (doorCollider != null)
            doorCollider.enabled = false;

        // Remove the door from the scene.
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.HideDialogue();
            }
        }
    }
}
