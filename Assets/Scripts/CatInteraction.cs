
using UnityEngine;
using UnityEngine.InputSystem;

public class CatInteraction : MonoBehaviour
{
    [Header("Cat Type")]
    [SerializeField] private bool isCat2 = false;

    [Header("Animator")]
    [SerializeField] private Animator catAnimator;

    [Header("Cat 1 Animation")]
    [SerializeField] private string wakeUpTrigger = "WakeUp";

    [Header("Cat 2 Animation")]
    [SerializeField] private string interactTrigger = "Interact";
    [SerializeField] private string walkingState = "Walking";

    [Header("Message")]
    [TextArea(2, 4)]
    [SerializeField] private string catMessage =
        "Meow!";

    [Header("Audio")]
    [SerializeField] private AudioSource catAudio;
    [SerializeField] private AudioClip catSound;

    private bool lilyNearby = false;
    private bool cat1WokenUp = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        lilyNearby = true;

        // CAT 1: Wake up when Lily approaches.
        if (!isCat2 && !cat1WokenUp && catAnimator != null)
        {
            catAnimator.SetTrigger(wakeUpTrigger);
            cat1WokenUp = true;
        }

        // CAT 2: Do nothing to the animation.
        // Cat 2 keeps walking until Lily presses E.
    }

    private void Update()
    {
        if (!lilyNearby || Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            InteractWithCat();
        }
    }

    private void InteractWithCat()
    {
        // CAT 2: Play interaction animation only when E is pressed.
        if (isCat2 && catAnimator != null)
        {
            catAnimator.ResetTrigger(interactTrigger);
            catAnimator.SetTrigger(interactTrigger);
        }

        // CAT 1: Its wake-up animation is triggered on approach.
        // No additional animation change is needed when E is pressed.

        // Show the correct cat message.
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ShowDialogue(catMessage);
        }

        // Play the correct cat sound.
        if (catAudio != null && catSound != null)
        {
            catAudio.PlayOneShot(catSound);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        lilyNearby = false;

        // CAT 2: Return to walking when Lily leaves.
        if (isCat2 && catAnimator != null)
        {
            catAnimator.ResetTrigger(interactTrigger);
            catAnimator.Play(walkingState, 0, 0f);
        }

        // Hide the message when Lily walks away.
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.HideDialogue();
        }
    }
}
