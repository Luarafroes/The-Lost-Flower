
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class BushInteraction : MonoBehaviour
{
    // Shared unlock condition for all bushes.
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
        if (bushRenderer != null)
            bushRenderer.sprite = bushNormal;

        // Hide the special button at the beginning.
        if (hasHiddenButton && hiddenButton != null)
            hiddenButton.SetActive(false);
    }

    private void Update()
    {
        // Wait until Lily discovers the spikes.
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
        // SPECIAL BUSH.
        if (hasHiddenButton)
        {
            bushFound = true;
            StartCoroutine(RevealButton());
            return;
        }

        // NORMAL BUSH.
        isSearched = !isSearched;

        if (bushRenderer != null)
        {
            bushRenderer.sprite = isSearched
                ? bushSearched
                : bushNormal;
        }

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ShowDialogue("Nothing here!");
        }
    }

    private IEnumerator RevealButton()
    {
        // Make the bush disappear.
        if (bushRenderer != null)
            bushRenderer.enabled = false;

        // Disable the interaction Circle Collider on this child.
        CircleCollider2D circleCollider =
            GetComponent<CircleCollider2D>();

        if (circleCollider != null)
            circleCollider.enabled = false;

        // Disable the physical Box Collider on the parent.
        BoxCollider2D boxCollider =
            GetComponentInParent<BoxCollider2D>();

        if (boxCollider != null)
            boxCollider.enabled = false;

        // Show the discovery message.
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ShowDialogue("Aha! I found it!");

            // Wait until the message duration finishes.
            yield return new WaitForSeconds(
                DialogueManager.Instance.messageDuration
            );
        }
        else
        {
            Debug.LogWarning("DialogueManager not found!");
            yield return new WaitForSeconds(3f);
        }

        // Reveal the button without activating it.
        if (hiddenButton != null)
        {
            hiddenButton.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Hidden Button is not assigned!");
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

            // Hide the message when Lily walks away.
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.HideDialogue();
            }
        }
    }
}
