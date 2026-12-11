
using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonController : MonoBehaviour
{
    [Header("Button Sprites")]
    public SpriteRenderer buttonRenderer;
    public Sprite buttonUp;
    public Sprite buttonDown;

    [Header("Spikes")]
    public SpikesController spikesController;

    private bool lilyNearby = false;
    private bool buttonPressed = false;

    private void Start()
    {
        // Make sure the button starts in the up position
        buttonRenderer.sprite = buttonUp;
    }

    private void Update()
    {
        if (lilyNearby && !buttonPressed)
        {
            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                PressButton();
            }
        }
    }

    private void PressButton()
    {
        buttonPressed = true;

        // Change the button to its down sprite
        buttonRenderer.sprite = buttonDown;

        // Deactivate the spikes
        spikesController.DeactivateSpikes();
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
        }
    }
}
