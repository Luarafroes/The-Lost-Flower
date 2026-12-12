
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MushroomInteraction : MonoBehaviour
{
    [Header("Flower")]
    [SerializeField] private GameObject lostFlower;

    [Header("Audio")]
    [SerializeField] private AudioSource interactionAudio;
    [SerializeField] private AudioClip dialogueSound;
    [SerializeField] private AudioClip flowerAppearSound;
    [SerializeField] private AudioClip thankYouSound;

    [Header("Disappearance")]
    [SerializeField] private float disappearDuration = 3f;
    [SerializeField] private float riseDistance = 1.5f;

    private bool lilyNearby = false;
    private bool dialogueActive = false;
    private bool hasTalkedBefore = false;
    private bool questCompleted = false;

    private int dialogueIndex = 0;

    private PlayerMovement playerMovement;
    private SpriteRenderer[] mushroomSprites;

    private string[] conversation =
    {
        "Mushroom: Stop! You can't pass!",
        "Lily: Why not?",

        "Mushroom: I've lost my favourite flower and I need your help. Can you help me find it?",
        "Lily: Sure!",

        "Mushroom: Find my flower and I'll let you through. Promise!",
        "Lily: OK!"
    };

    private string thankYouDialogue =
        "Mushroom: You found my flower! Thank you so much, Lily!";

    private void Start()
    {
        mushroomSprites = GetComponentsInChildren<SpriteRenderer>();

        if (lostFlower != null)
        {
            lostFlower.SetActive(false);
        }
    }

    private void Update()
    {
        if (!lilyNearby || Keyboard.current == null)
            return;

        if (!Keyboard.current.eKey.wasPressedThisFrame)
            return;

        if (questCompleted)
            return;

        if (InventoryManager.Instance != null &&
            InventoryManager.Instance.HasLostFlower)
        {
            GiveFlowerToMushroom();
            return;
        }

        if (!dialogueActive)
        {
            StartDialogue();
        }
        else
        {
            NextDialogue();
        }
    }

    private void StartDialogue()
    {
        dialogueActive = true;
        dialogueIndex = 0;

        if (playerMovement != null)
        {
            playerMovement.CanMove = false;
        }

        ShowCurrentDialogue();
    }

    private void NextDialogue()
    {
        dialogueIndex++;

        // Finish the conversation after all six messages.
        if (dialogueIndex >= conversation.Length)
        {
            EndDialogue();

            hasTalkedBefore = true;

            // Play sound when the flower appears.
            PlaySound(flowerAppearSound);

            // Reveal the flower.
            if (lostFlower != null)
            {
                lostFlower.SetActive(true);
            }

            Debug.Log("The Lost Flower has appeared!");
            return;
        }

        ShowCurrentDialogue();
    }

    private void ShowCurrentDialogue()
    {
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ShowDialogue(
                conversation[dialogueIndex]
            );
        }

        // Play every time a new conversation line appears.
        PlaySound(dialogueSound);
    }

    private void EndDialogue()
    {
        dialogueActive = false;
        dialogueIndex = 0;

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.HideDialogue();
        }

        if (playerMovement != null)
        {
            playerMovement.CanMove = true;
        }
    }

    private void GiveFlowerToMushroom()
    {
        if (InventoryManager.Instance == null)
            return;

        questCompleted = true;

        InventoryManager.Instance.GiveLostFlower();

        if (playerMovement != null)
        {
            playerMovement.CanMove = false;
        }

        // Play sound when the mushroom thanks Lily.
        PlaySound(thankYouSound);

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.ShowDialogue(thankYouDialogue);
        }

        StartCoroutine(DisappearAnimation());
    }

    private IEnumerator DisappearAnimation()
    {
        float elapsed = 0f;
        Vector3 startPosition = transform.position;

        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        while (elapsed < disappearDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsed / disappearDuration
            );

            transform.position = startPosition +
                Vector3.up * riseDistance * progress;

            foreach (SpriteRenderer sprite in mushroomSprites)
            {
                Color color = sprite.color;
                color.a = 1f - progress;
                sprite.color = color;
            }

            yield return null;
        }

        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.HideDialogue();
        }

        if (playerMovement != null)
        {
            playerMovement.CanMove = true;
        }

        gameObject.SetActive(false);
    }

    private void PlaySound(AudioClip clip)
    {
        if (interactionAudio != null && clip != null)
        {
            interactionAudio.PlayOneShot(clip);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            lilyNearby = true;
            playerMovement = other.GetComponent<PlayerMovement>();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        lilyNearby = false;

        if (!questCompleted && dialogueActive)
        {
            EndDialogue();
        }
    }
}
