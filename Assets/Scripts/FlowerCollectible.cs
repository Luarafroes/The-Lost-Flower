
using UnityEngine;
using UnityEngine.InputSystem;

public class FlowerCollectible : MonoBehaviour
{
    private bool playerNearby = false;
    private bool collected = false;

    private SpriteRenderer spriteRenderer;
    private Collider2D flowerCollider;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        flowerCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (playerNearby && !collected && Keyboard.current != null)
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
            collected = true;

            InventoryManager.Instance.CollectLostFlower();

            spriteRenderer.enabled = false;
            flowerCollider.enabled = false;

            Debug.Log("You collected the Lost Flower!");
        }
        else
        {
            Debug.LogError("InventoryManager was not found!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !collected)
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
