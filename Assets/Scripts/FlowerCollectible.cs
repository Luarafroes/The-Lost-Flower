
using UnityEngine;
using UnityEngine.InputSystem;

public class FlowerCollectible : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource collectAudio;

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

            // Play flower collection sound.
            if (collectAudio != null && collectAudio.clip != null)
            {
                collectAudio.PlayOneShot(collectAudio.clip);
            }
            else
            {
                Debug.LogWarning("Flower collection AudioSource or AudioClip is missing!");
            }

            InventoryManager.Instance.CollectLostFlower();

            // Hide the flower after collecting it.
            if (spriteRenderer != null)
                spriteRenderer.enabled = false;

            if (flowerCollider != null)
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
