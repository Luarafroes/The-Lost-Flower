
using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

public class SpikesController : MonoBehaviour
{
    [Header("Spikes")]
    public Animator spikesAnimator;
    public Collider2D[] blockingColliders;

    [Header("Message")]
    public TMP_Text spikesMessage;

    [Header("Button")]
    public GameObject buttonObject;

    private bool lilyNearby = false;
    private bool spikesDeactivated = false;
    private bool showMessage = false;

    private void Start()
    {
        // Reset bush interactions at the beginning
        BushInteraction.spikesDiscovered = false;

        // Hide the warning message
        spikesMessage.gameObject.SetActive(false);

        // Hide the button at the beginning
        buttonObject.SetActive(false);
    }

    private void Update()
    {
        if (lilyNearby && !spikesDeactivated)
        {
            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                showMessage = true;

                // Unlock all bushes
                BushInteraction.spikesDiscovered = true;

                // Reveal the button
                buttonObject.SetActive(true);
            }
        }

        // Update the warning message
        spikesMessage.gameObject.SetActive(
            showMessage && !spikesDeactivated
        );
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
            showMessage = false;
            spikesMessage.gameObject.SetActive(false);
        }
    }

    // Called when Lily presses E on the button
    public void DeactivateSpikes()
    {
        if (spikesDeactivated)
            return;

        spikesDeactivated = true;
        showMessage = false;

        // Hide the warning permanently
        spikesMessage.gameObject.SetActive(false);

        // Start lowering the spikes
        StartCoroutine(LowerSpikes());
    }

    private IEnumerator LowerSpikes()
    {
        // Play the lowering animation
        spikesAnimator.speed = 1f;
        spikesAnimator.Play("Spikes_Down", 0, 0f);

        yield return null;

        // Wait until the animation starts
        while (!spikesAnimator.GetCurrentAnimatorStateInfo(0)
            .IsName("Spikes_Down"))
        {
            yield return null;
        }

        // Wait until the animation finishes
        while (spikesAnimator.GetCurrentAnimatorStateInfo(0)
            .normalizedTime < 1f)
        {
            yield return null;
        }

        // Disable physical colliders
        foreach (Collider2D col in blockingColliders)
        {
            if (col != null)
            {
                col.enabled = false;
            }
        }

        // Stop on the lowered position
        spikesAnimator.speed = 0f;

        Debug.Log("Spikes lowered! Colliders disabled.");
    }
}
