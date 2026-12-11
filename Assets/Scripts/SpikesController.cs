
using UnityEngine;
using TMPro;
using System.Collections;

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

    private void Start()
    {
        spikesMessage.gameObject.SetActive(false);
        buttonObject.SetActive(false);
    }

    private void Update()
    {
        // Show warning while Lily is near the spikes
        spikesMessage.gameObject.SetActive(
            lilyNearby && !spikesDeactivated
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            lilyNearby = true;

            // Reveal the button
            buttonObject.SetActive(true);

            Debug.Log("Lily discovered the spikes!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            lilyNearby = false;
        }
    }

    public void DeactivateSpikes()
    {
        if (spikesDeactivated)
            return;

        spikesDeactivated = true;
        spikesMessage.gameObject.SetActive(false);

        StartCoroutine(LowerSpikes());
    }

    private IEnumerator LowerSpikes()
    {
        spikesAnimator.speed = 1f;
        spikesAnimator.Play("Spikes_Down", 0, 0f);

        yield return null;

        while (!spikesAnimator.GetCurrentAnimatorStateInfo(0)
            .IsName("Spikes_Down"))
        {
            yield return null;
        }

        while (spikesAnimator.GetCurrentAnimatorStateInfo(0)
            .normalizedTime < 1f)
        {
            yield return null;
        }

        foreach (Collider2D col in blockingColliders)
        {
            if (col != null)
                col.enabled = false;
        }

        spikesAnimator.speed = 0f;

        Debug.Log("Spikes lowered! Colliders disabled.");
    }
}
