
using UnityEngine;
using UnityEngine.InputSystem;

public class KeyCollectible : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource collectAudio;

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

            // Play key collection sound.
            if (collectAudio != null && collectAudio.clip != null)
            {
                collectAudio.PlayOneShot(collectAudio.clip);
            }
            else
            {
                Debug.LogWarning("Key collection AudioSource or AudioClip is missing!");
            }

            InventoryManager.Instance.CollectKey();

            // Hide the key after collecting it.
            if (spriteRenderer != null)
                spriteRenderer.enabled = false;

            if (keyCollider != null)
                keyCollider.enabled = false;

            ShowMessage("Lily collected the key!");

            Debug.Log("Lily collected the key!");
        }
        else
        {
            Debug.LogError("InventoryManager was not found!");
        }
    }

    private void ShowMessage(string message)
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ShowDialogue(message);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !collected)
        {
            playerNearby = true;
            ShowMessage("Press E to collect the key");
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
