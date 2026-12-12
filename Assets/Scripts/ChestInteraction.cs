
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class ChestInteraction : MonoBehaviour
{
    [Header("Chest")]
    [SerializeField] private Animator chestAnimator;
    [SerializeField] private string openParameter = "IsOpen";
    [SerializeField] private float openAnimationDuration = 1f;

    [Header("Key")]
    [SerializeField] private GameObject key;
    [SerializeField] private Sprite keySprite;

    [Header("Message")]
    [SerializeField] private TMP_Text messageText;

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

        if (messageText != null)
        {
            messageText.gameObject.SetActive(false);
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

        if (messageText != null)
        {
            messageText.text = "Opening chest...";
        }

        // Wait until the opening animation finishes.
        yield return new WaitForSeconds(openAnimationDuration);

        // Show the key and keep it visible.
        if (key != null)
        {
            key.SetActive(true);
        }

        isOpen = true;
        isOpening = false;

        if (messageText != null)
        {
            messageText.text = "Press E to collect the key";
        }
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

        // Hide the key only after collecting it.
        if (key != null)
        {
            key.SetActive(false);
        }

        keyCollected = true;

        if (messageText != null)
        {
            messageText.text = "You found a key!";
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = true;

        if (messageText != null)
        {
            messageText.gameObject.SetActive(true);

            if (!isOpen)
                messageText.text = "Press E to open chest";
            else if (!keyCollected)
                messageText.text = "Press E to collect the key";
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerNearby = false;

        if (messageText != null)
        {
            messageText.gameObject.SetActive(false);
        }
    }
}
