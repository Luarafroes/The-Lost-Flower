
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class DoorInteraction : MonoBehaviour
{
    [Header("Door Message")]
    [SerializeField] private GameObject lockedMessage;
    [SerializeField] private float messageDuration = 2f;

    private bool playerNearby = false;
    private bool doorOpened = false;
    private Coroutine messageCoroutine;

    void Start()
    {
        lockedMessage.SetActive(false);
    }

    void Update()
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
        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }

        messageCoroutine = StartCoroutine(HideMessageAfterDelay());
    }

    private IEnumerator HideMessageAfterDelay()
    {
        lockedMessage.SetActive(true);

        yield return new WaitForSeconds(messageDuration);

        lockedMessage.SetActive(false);
        messageCoroutine = null;
    }

    private void OpenDoor()
    {
        doorOpened = true;

        InventoryManager.Instance.UseKey();

        Debug.Log("Door opened!");

        lockedMessage.SetActive(false);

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
            lockedMessage.SetActive(false);
        }
    }
}
