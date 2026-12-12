
using UnityEngine;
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

    private bool lilyNearby = false;
    private bool isSearched = false;
    private bool bushFound = false;

    private void Start()
    {
        bushRenderer.sprite = bushNormal;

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

            // Show discovery dialogue
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.ShowDialogue("Aha! I found it!");
            }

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

        // Show dialogue
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ShowDialogue("Nothing here!");
        }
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
        }
    }
}
