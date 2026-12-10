
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class MushroomInteraction : MonoBehaviour
{
    [Header("Dialogue Balloons")]
    [SerializeField] private GameObject dialogueBalloon1;
    [SerializeField] private GameObject dialogueBalloon2;
    [SerializeField] private GameObject dialogueBalloon3;

    [Header("Quest Object")]
    [SerializeField] private GameObject lostFlower;

    [Header("Disappear Animation")]
    [SerializeField] private float disappearDuration = 2f;
    [SerializeField] private float riseDistance = 1f;

    private bool playerNearby = false;
    private bool dialogueActive = false;
    private bool hasTalkedBefore = false;

    private int dialogueIndex = 0;

    private PlayerMovement playerMovement;

    void Start()
    {
        dialogueBalloon1.SetActive(false);
        dialogueBalloon2.SetActive(false);
        dialogueBalloon3.SetActive(false);

        // Hide the flower when the game starts.
        lostFlower.SetActive(false);
    }

    void Update()
    {
        if (playerNearby && Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (dialogueActive)
            {
                NextDialogue();
            }
            else if (InventoryManager.Instance != null &&
                     InventoryManager.Instance.HasLostFlower)
            {
                GiveFlowerToMushroom();
            }
            else
            {
                StartDialogue();
            }
        }
    }

    private void StartDialogue()
    {
        dialogueActive = true;
        playerMovement.CanMove = false;

        dialogueIndex = hasTalkedBefore ? 2 : 0;

        ShowCurrentBalloon();
    }

    private void NextDialogue()
    {
        if (!hasTalkedBefore)
        {
            dialogueIndex++;

            if (dialogueIndex >= 3)
            {
                hasTalkedBefore = true;

                // Reveal the Lost Flower after the first conversation.
                lostFlower.SetActive(true);

                Debug.Log("The Lost Flower has appeared!");

                EndDialogue();
                return;
            }

            ShowCurrentBalloon();
        }
        else
        {
            EndDialogue();
        }
    }

    private void ShowCurrentBalloon()
    {
        dialogueBalloon1.SetActive(dialogueIndex == 0);
        dialogueBalloon2.SetActive(dialogueIndex == 1);
        dialogueBalloon3.SetActive(dialogueIndex == 2);
    }

    private void GiveFlowerToMushroom()
    {
        InventoryManager.Instance.GiveLostFlower();

        Debug.Log("Quest completed! The mushroom received the Lost Flower.");

        playerMovement.CanMove = false;

        dialogueBalloon1.SetActive(false);
        dialogueBalloon2.SetActive(false);
        dialogueBalloon3.SetActive(false);

        dialogueActive = false;

        StartCoroutine(DisappearAnimation());
    }

    private IEnumerator DisappearAnimation()
    {
        float elapsed = 0f;

        Vector3 startPosition = transform.position;

        SpriteRenderer[] sprites =
            GetComponentsInChildren<SpriteRenderer>();

        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        while (elapsed < disappearDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / disappearDuration);

            transform.position = startPosition +
                Vector3.up * riseDistance * progress;

            foreach (SpriteRenderer sprite in sprites)
            {
                Color color = sprite.color;
                color.a = 1f - progress;
                sprite.color = color;
            }

            yield return null;
        }

        gameObject.SetActive(false);

        playerMovement.CanMove = true;
    }

    private void EndDialogue()
    {
        dialogueActive = false;

        dialogueBalloon1.SetActive(false);
        dialogueBalloon2.SetActive(false);
        dialogueBalloon3.SetActive(false);

        playerMovement.CanMove = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            playerMovement = other.GetComponent<PlayerMovement>();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            if (dialogueActive)
            {
                EndDialogue();
            }

            playerMovement = null;
        }
    }
}
