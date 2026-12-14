
using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

public class SpikesController : MonoBehaviour
{
    [Header("Spikes")]
    public Animator spikesAnimator;
    public Collider2D[] blockingColliders;

    [Header("Button")]
    public GameObject buttonObject;

    private bool lilyNearby = false;
    private bool spikesDeactivated = false;
    private bool firstMessageShown = false;

    private void Start()
    {
        // Reset bush interactions at the beginning.
        BushInteraction.spikesDiscovered = false;

        // Hide the button at the beginning.
        if (buttonObject != null)
        {
            buttonObject.SetActive(false);
        }
    }

    private void Update()
    {
        if (lilyNearby && !spikesDeactivated)
        {
            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (!firstMessageShown)
                {
                    // First interaction: show the full message.
                    ShowMessage(
                        "Oh no! There must be a button nearby to deactivate them.\n Maybe it's hidden in one of the bushes. I should search around!"
                    );

                    firstMessageShown = true;

                    // Unlock all bushes.
                    BushInteraction.spikesDiscovered = true;

                    // Reveal the button if it is assigned.
                    if (buttonObject != null)
                    {
                        buttonObject.SetActive(true);
                    }
                }
                else
                {
                    // Following interactions: show a shorter message.
                    ShowMessage(
                       "The spikes are still active! I should look for a button hidden in the bushes."
                    );
                }
            }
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

            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.HideDialogue();
            }
        }
    }

    // Called when Lily presses E on the button.
    public void DeactivateSpikes()
    {
        if (spikesDeactivated)
            return;

        spikesDeactivated = true;

        // Hide the shared dialogue.
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.HideDialogue();
        }

        // Start lowering the spikes.
        StartCoroutine(LowerSpikes());
    }

    private IEnumerator LowerSpikes()
    {
        // Play the lowering animation.
        spikesAnimator.speed = 1f;
        spikesAnimator.Play("Spikes_Down", 0, 0f);

        yield return null;

        // Wait until the animation starts.
        while (!spikesAnimator.GetCurrentAnimatorStateInfo(0)
            .IsName("Spikes_Down"))
        {
            yield return null;
        }

        // Wait until the animation finishes.
        while (spikesAnimator.GetCurrentAnimatorStateInfo(0)
            .normalizedTime < 1f)
        {
            yield return null;
        }

        // Disable physical colliders.
        foreach (Collider2D col in blockingColliders)
        {
            if (col != null)
            {
                col.enabled = false;
            }
        }

        // Stop on the lowered position.
        spikesAnimator.speed = 0f;

        Debug.Log("Spikes lowered! Colliders disabled.");
    }
}
