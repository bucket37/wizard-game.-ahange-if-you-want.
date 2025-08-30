using UnityEngine;

public class WizardAnimator : MonoBehaviour
{
    [Header("Character Sprites")]
    public Sprite facingForwardSprite;  // When moving down or right
    public Sprite facingBackwardSprite; // When moving up

    [Header("Walking Animation - Forward")]
    public Sprite walkingFrame1; // First walking frame (forward)
    public Sprite walkingFrame2; // Second walking frame (forward)

    [Header("Walking Animation - Backward")]
    public Sprite walkingBackwardFrame1; // First walking frame (backward)
    public Sprite walkingBackwardFrame2; // Second walking frame (backward)

    [Header("Animation Settings")]
    public float walkingAnimationSpeed = 20f; // How fast to cycle through frames

    [Header("Aiming")]
    public Transform aimingIndicator; // Visual indicator for aiming direction
    public bool showAimingIndicator = true; // Toggle to show/hide the indicator

    private SpriteRenderer spriteRenderer;
    private Vector2 aimingDirection;
    private Vector2 lastMovementDirection;
    private float walkingTimer = 0f;
    private bool isWalking = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        HandleMovementAnimation();
        HandleAiming();
    }

    void HandleMovementAnimation()
    {
        // Get current movement input
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        Vector2 movementInput = new Vector2(horizontalInput, verticalInput);

        // Check if moving
        isWalking = movementInput.magnitude > 0.1f;

        // Store last movement direction for aiming
        if (isWalking)
        {
            lastMovementDirection = movementInput.normalized;
            walkingTimer += Time.deltaTime * walkingAnimationSpeed;
        }
        else
        {
            walkingTimer = 0f;
        }

        // Use aiming direction to determine character facing
        if (aimingDirection.magnitude > 0.1f)
        {
            // Determine vertical direction first
            if (aimingDirection.y > 0.1f) // Aiming up
            {
                if (isWalking && walkingBackwardFrame1 != null && walkingBackwardFrame2 != null)
                {
                    // Use backward walking animation frames
                    if (Mathf.Sin(walkingTimer) > 0)
                    {
                        spriteRenderer.sprite = walkingBackwardFrame1;
                    }
                    else
                    {
                        spriteRenderer.sprite = walkingBackwardFrame2;
                    }
                }
                else
                {
                    spriteRenderer.sprite = facingBackwardSprite != null ? facingBackwardSprite : spriteRenderer.sprite;
                }
                
                // Flip based on horizontal direction for backward sprite too
                if (aimingDirection.x < 0) // Aiming left of the player
                {
                    spriteRenderer.flipX = true;
                }
                else // Aiming right of the player
                {
                    spriteRenderer.flipX = false;
                }
            }
            else // Aiming down or horizontal
            {
                if (isWalking && walkingFrame1 != null && walkingFrame2 != null)
                {
                    // Use forward walking animation frames
                    if (Mathf.Sin(walkingTimer) > 0)
                    {
                        spriteRenderer.sprite = walkingFrame1;
                    }
                    else
                    {
                        spriteRenderer.sprite = walkingFrame2;
                    }
                }
                else
                {
                    spriteRenderer.sprite = facingForwardSprite != null ? facingForwardSprite : spriteRenderer.sprite;
                }
                
                // Flip based on horizontal direction - this creates the horizontal line
                if (aimingDirection.x < 0) // Aiming left of the player
                {
                    spriteRenderer.flipX = true;
                }
                else // Aiming right of the player
                {
                    spriteRenderer.flipX = false;
                }
            }
        }
    }

    void HandleAiming()
    {
        // Get mouse position for aiming direction
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 directionToMouse = (mousePosition - transform.position).normalized;
        aimingDirection = directionToMouse;
    }

    public Vector2 GetAimingDirection()
    {
        return aimingDirection;
    }

    public Vector2 GetLastMovementDirection()
    {
        return lastMovementDirection;
    }
}