
using UnityEngine;
using UnityEngine.InputSystem;

public class FlowerCollectible : MonoBehaviour
{
    private bool playerNearby = false;

    void Update()
    {
        if (playerNearby && Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                CollectFlower();
            }
        }
    }

    private void CollectFlower()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.CollectLostFlower();

            Debug.Log("You collected the Lost Flower!");

            Destroy(gameObject);
        }
        else
        {
            Debug.LogError("InventoryManager was not found!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            Debug.Log("Press E to collect the Lost Flower");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }
}
