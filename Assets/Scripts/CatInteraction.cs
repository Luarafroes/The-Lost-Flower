
using UnityEngine;
using UnityEngine.InputSystem;

public class CatInteraction : MonoBehaviour
{
    [Header("Cat Animator")]
    [SerializeField] private Animator catAnimator;
    [SerializeField] private string wakeUpTrigger = "WakeUp";

    [Header("Interaction")]
    [TextArea(2, 4)]
    [SerializeField] private string catMessage =
        "Cat: Meow! Oh, hello Lily! Are you here to give me some cuddles?";

    [Header("Audio")]
    [SerializeField] private AudioSource catAudio;
    [SerializeField] private AudioClip interactionSound;

    private bool lilyNearby = false;
    private bool catHasWokenUp = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        lilyNearby = true;

        // Wake the cat only once.
        if (!catHasWokenUp && catAnimator != null)
        {
            catAnimator.SetTrigger(wakeUpTrigger);
            catHasWokenUp = true;
        }
    }

    private void Update()
    {
        if (!lilyNearby || Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            ShowCatMessage();
        }
    }

    private void ShowCatMessage()
    {
        // Display the message without stopping Lily.
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ShowDialogue(catMessage);
        }

        // Play the sound every time E is pressed.
        if (catAudio != null && interactionSound != null)
        {
            catAudio.PlayOneShot(interactionSound);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        lilyNearby = false;

        // Hide the message as soon as Lily walks away.
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.HideDialogue();
        }
    }
}
