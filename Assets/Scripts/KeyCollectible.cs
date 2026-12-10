
using UnityEngine;
using UnityEngine.InputSystem;

public class KeyCollectible : MonoBehaviour
{
    private bool playerNearby = false;
    private bool collected = false;

    private SpriteRenderer spriteRenderer;
    private Collider2D keyCollider;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        keyCollider = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (playerNearby && !collected && Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                CollectKey();
            }
        }
    }

    
private void CollectKey()
{
    if (InventoryManager.Instance != null)
    {
        collected = true;

        InventoryManager.Instance.CollectKey();

        spriteRenderer.enabled = false;
        keyCollider.enabled = false;

        Debug.Log("Lily collected the key!");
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
            Debug.Log("Press E to collect the key");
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
