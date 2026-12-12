
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ChestInteraction : MonoBehaviour
{
    [Header("Chest")]
    [SerializeField] private Animator chestAnimator;
    [SerializeField] private string openParameter = "IsOpen";
    [SerializeField] private float openAnimationDuration = 1f;

    [Header("Key")]
    [SerializeField] private GameObject key;
    [SerializeField] private Sprite keySprite;

    private bool playerNearby = false;
    private bool isOpen = false;
    private bool keyCollected = false;
    private bool isOpening = false;

    private void Start()
    {
        // Keep the key hidden when the game starts.
        if (key != null)
        {
            SpriteRenderer keyRenderer = key.GetComponent<SpriteRenderer>();

            if (keyRenderer != null && keySprite != null)
            {
                keyRenderer.sprite = keySprite;
            }

            key.SetActive(false);
        }
    }

    private void Update()
    {
        if (!playerNearby || isOpening || keyCollected)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!isOpen)
            {
                StartCoroutine(OpenChest());
            }
            else
            {
                CollectKey();
            }
        }
    }

    private IEnumerator OpenChest()
    {
        isOpening = true;

        // Play the chest opening animation.
        if (chestAnimator != null)
        {
            chestAnimator.SetBool(openParameter, true);
        }

        ShowMessage("Opening chest...");

        // Wait until the opening animation finishes.
        yield return new WaitForSeconds(openAnimationDuration);

        // Show the key.
        if (key != null)
        {
            key.SetActive(true);
        }

        isOpen = true;
        isOpening = false;

        ShowMessage("Press E to collect the key");
    }

    private void CollectKey()
    {
        if (InventoryManager.Instance == null)
        {
            Debug.LogError("InventoryManager not found!");
            return;
        }

        // Add the key to Lily's inventory.
        InventoryManager.Instance.CollectKey();

        // Hide the key after collecting it.
        if (key != null)
        {
            key.SetActive(false);
        }

        keyCollected = true;

        ShowMessage("You found a key!");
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
        if (!other.CompareTag("Player"))
            return;

        playerNearby = true;

        if (!keyCollected)
        {
            if (!isOpen)
                ShowMessage("Press E to open chest");
            else
                ShowMessage("Press E to collect the key");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = false;

        // Hide the shared dialogue when leaving the chest.
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.HideDialogue();
        }
    }
}
