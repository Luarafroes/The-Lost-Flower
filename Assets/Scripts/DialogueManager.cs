
using UnityEngine;
using TMPro;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [Header("Dialogue UI")]
    public GameObject dialogueBox;
    public TMP_Text dialogueText;

    public float messageDuration = 3f;

    private Coroutine dialogueCoroutine;

    private void Awake()
    {
        Instance = this;

        dialogueBox.SetActive(false);
    }

    public void ShowDialogue(string message)
    {
        if (dialogueCoroutine != null)
        {
            StopCoroutine(dialogueCoroutine);
        }

        dialogueCoroutine = StartCoroutine(DisplayDialogue(message));
    }

    private IEnumerator DisplayDialogue(string message)
    {
        dialogueBox.SetActive(true);
        dialogueText.text = message;

        yield return new WaitForSeconds(messageDuration);

        dialogueBox.SetActive(false);
        dialogueCoroutine = null;
    }

    public void HideDialogue()
    {
        if (dialogueCoroutine != null)
        {
            StopCoroutine(dialogueCoroutine);
            dialogueCoroutine = null;
        }

        dialogueBox.SetActive(false);
    }
}
