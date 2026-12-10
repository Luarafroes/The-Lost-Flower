
using UnityEngine;
using UnityEngine.InputSystem;

public class MushroomInteraction : MonoBehaviour
{
    [Header("Dialogue Balloons")]
    [SerializeField] private GameObject dialogueBalloon1;
    [SerializeField] private GameObject dialogueBalloon2;
    [SerializeField] private GameObject dialogueBalloon3;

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
    }

    void Update()
    {
        if (playerNearby && Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!dialogueActive)
            {
                StartDialogue();
            }
            else
            {
                NextDialogue();
            }
        }
    }

    private void StartDialogue()
    {
        dialogueActive = true;
        playerMovement.CanMove = false;

        if (hasTalkedBefore)
        {
            dialogueIndex = 2;
        }
        else
        {
            dialogueIndex = 0;
        }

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
