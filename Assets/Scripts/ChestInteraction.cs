
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ChestInteraction : MonoBehaviour
{
    [Header("Chest")]
    [SerializeField] private Animator chestAnimator;
    [SerializeField] private string openParameter = "IsOpen";
    [SerializeField] private float openAnimationSpeed = 0.7f;
    [SerializeField] private float keyRevealDelay = 1f;

    [Header("Key")]
    [SerializeField] private GameObject key;

    [Header("Audio")]
    [SerializeField] private AudioSource chestAudio;
    [SerializeField] private AudioClip keyCollectSound;

    private bool playerNearby = false;
    private bool isOpen = false;
    private bool keyCollected = false;
    private bool isOpening = false;

    private void Start()
    {
        if (key != null)
            key.SetActive(false);
    }

    private void Update()
    {
        if (!playerNearby || isOpening || keyCollected)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!isOpen)
                StartCoroutine(OpenChest());
            else
                CollectKey();
        }
    }

    private IEnumerator OpenChest()
    {
        isOpening = true;

        // Play chest opening sound.
        if (chestAudio != null)
            chestAudio.Play();

        if (chestAnimator != null)
        {
            chestAnimator.speed = openAnimationSpeed;
            chestAnimator.SetBool(openParameter, true);
        }

        // Wait until the key is ready to appear.
        yield return new WaitForSeconds(keyRevealDelay);

        if (key != null)
            key.SetActive(true);

        isOpen = true;
        isOpening = false;
    }

    private void CollectKey()
    {
        if (InventoryManager.Instance == null)
        {
            Debug.LogError("InventoryManager not found!");
            return;
        }

        // Play the key collection sound.
        if (chestAudio != null && keyCollectSound != null)
        {
            chestAudio.PlayOneShot(keyCollectSound);
        }
        else
        {
            Debug.LogWarning("Key collection sound or AudioSource is missing!");
        }

        // Add the key to Lily's inventory.
        InventoryManager.Instance.CollectKey();

        // Hide the key.
        if (key != null)
            key.SetActive(false);

        keyCollected = true;

        Debug.Log("Lily collected the key!");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNearby = false;
    }
}
