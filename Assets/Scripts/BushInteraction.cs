
using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class BushInteraction : MonoBehaviour
{
    // Shared unlock condition for all bushes
    public static bool spikesDiscovered = false;

    [Header("Bush Sprites")]
    public SpriteRenderer bushRenderer;
    public Sprite bushNormal;
    public Sprite bushSearched;

    [Header("Special Bush")]
    public bool hasHiddenButton = false;
    public GameObject hiddenButton;

    [Header("Message")]
    public TMP_Text bushMessage;
    public float messageDuration = 2f;

    private bool lilyNearby = false;
    private bool isSearched = false;
    private bool bushFound = false;

    private Coroutine messageCoroutine;

    private void Start()
    {
        bushRenderer.sprite = bushNormal;
        bushMessage.gameObject.SetActive(false);

        // Hide the special button at the beginning
        if (hasHiddenButton && hiddenButton != null)
        {
            hiddenButton.SetActive(false);
        }
    }

    private void Update()
    {
        // Do nothing until Lily discovers the spikes
        if (!spikesDiscovered)
            return;

        if (lilyNearby &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame &&
            !bushFound)
        {
            SearchBush();
        }
    }

    private void SearchBush()
    {
        // SPECIAL BUSH
        if (hasHiddenButton)
        {
            bushFound = true;

            // Make the bush disappear
            bushRenderer.enabled = false;

            // Disable its interaction collider
            Collider2D bushCollider = GetComponent<Collider2D>();

            if (bushCollider != null)
            {
                bushCollider.enabled = false;
            }

            // Reveal the hidden button
            if (hiddenButton != null)
            {
                hiddenButton.SetActive(true);
            }

            ShowMessage("Aha! I found it!");

            return;
        }

        // NORMAL BUSH
        isSearched = !isSearched;

        if (isSearched)
        {
            bushRenderer.sprite = bushSearched;
        }
        else
        {
            bushRenderer.sprite = bushNormal;
        }

        ShowMessage("Nothing here!");
    }

    private void ShowMessage(string message)
    {
        if (messageCoroutine != null)
        {
            StopCoroutine(messageCoroutine);
        }

        messageCoroutine = StartCoroutine(DisplayMessage(message));
    }

    private IEnumerator DisplayMessage(string message)
    {
        bushMessage.text = message;
        bushMessage.gameObject.SetActive(true);

        yield return new WaitForSeconds(messageDuration);

        bushMessage.gameObject.SetActive(false);
        messageCoroutine = null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            lilyNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            lilyNearby = false;
            bushMessage.gameObject.SetActive(false);

            if (messageCoroutine != null)
            {
                StopCoroutine(messageCoroutine);
                messageCoroutine = null;
            }
        }
    }
}
