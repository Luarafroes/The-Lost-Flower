
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;

    // The mushroom can disable movement during dialogue.
    public bool CanMove { get; set; } = true;

    private Rigidbody2D rb;
    private Animator animator;
    private Vector2 input;

    // 0 = Down, 1 = Up, 2 = Right, 3 = Left
    private int direction = 0;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!CanMove)
        {
            input = Vector2.zero;
            animator.SetBool("IsMoving", false);
            return;
        }

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            input = Vector2.zero;
            animator.SetBool("IsMoving", false);
            return;
        }

        float x = 0f;
        float y = 0f;

        if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)
            x -= 1f;

        if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed)
            x += 1f;

        if (keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed)
            y -= 1f;

        if (keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed)
            y += 1f;

        input = new Vector2(x, y);

        // No diagonal movement.
        if (input.x != 0)
            input.y = 0;

        bool isMoving = input != Vector2.zero;

        // Update direction only while moving.
        if (isMoving)
        {
            if (input.y > 0)
                direction = 1;
            else if (input.y < 0)
                direction = 0;
            else if (input.x > 0)
                direction = 2;
            else if (input.x < 0)
                direction = 3;
        }

        animator.SetBool("IsMoving", isMoving);
        animator.SetInteger("Direction", direction);
        Debug.Log("Input: " + input + " | Direction: " + direction);
    }

    void FixedUpdate()
    {
        rb.MovePosition(
            rb.position +
            input * moveSpeed * Time.fixedDeltaTime
        );
    }
}
