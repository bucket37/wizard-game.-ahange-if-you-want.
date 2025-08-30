using UnityEngine;

public class StaffController : MonoBehaviour
{
    [Header("Staff Settings")]
    public float rotationSpeed = 15f;
    public Transform pivotPoint; // The point where the staff pivots from
    public float staffLength = 0.5f;
    public SpriteRenderer staffSprite; // Add this line

    private Transform playerTransform;
    private Vector2 aimingDirection;
    

    void Start()
    {
        playerTransform = transform.parent;
        
        // Get the Sprite Renderer component
        staffSprite = GetComponent<SpriteRenderer>();
        
        // Debug: Check if we found the Sprite Renderer
        if (staffSprite != null)
        {
            Debug.Log("Found Sprite Renderer: " + staffSprite.name);
        }
        else
        {
            Debug.LogError("No Sprite Renderer found on Staff object!");
        }
        
        // If no pivot point is set, create one at the character's center
        if (pivotPoint == null)
        {
            GameObject pivot = new GameObject("StaffPivot");
            pivot.transform.SetParent(playerTransform);
            pivot.transform.localPosition = Vector3.zero;
            pivotPoint = pivot.transform;
        }
    }

    void Update()
    {
        HandleStaffRotation();
    }

    void HandleStaffRotation()
    {
        // Get the aiming direction from the WizardAnimator
        WizardAnimator animator = playerTransform.GetComponent<WizardAnimator>();
        if (animator != null)
        {
            aimingDirection = animator.GetAimingDirection();
            
            if (aimingDirection.magnitude > 0.1f)
            {
                // Normalize the direction to remove distance influence
                Vector2 normalizedDirection = aimingDirection.normalized;
                
                // Calculate the angle to point toward the mouse
                float targetAngle = Mathf.Atan2(normalizedDirection.y, normalizedDirection.x) * Mathf.Rad2Deg;
                
                // Smooth rotation around the pivot point
                float currentAngle = transform.eulerAngles.z;
                float newAngle = Mathf.LerpAngle(currentAngle, targetAngle, Time.deltaTime * rotationSpeed);
                
                // Position the staff at the pivot point
                transform.position = pivotPoint.position;
                transform.rotation = Quaternion.Euler(0, 0, newAngle);
                
                // Extend the staff in the aiming direction (using fixed length)
                transform.position += (Vector3)(normalizedDirection * staffLength * 0.5f);
                
                // Handle sprite flipping to prevent upside down appearance
                if (staffSprite != null)
                {
                    // Debug: Print the angle
                    Debug.Log("Staff Angle: " + newAngle);
                    
                    // Flip the sprite when pointing left (between 90 and 270 degrees)
                    if (newAngle > 90f && newAngle < 270f)
                    {
                        staffSprite.flipY = true;
                        Debug.Log("Staff Flipped: TRUE");
                    }
                    else
                    {
                        staffSprite.flipY = false;
                        Debug.Log("Staff Flipped: FALSE");
                    }
                }
                else
                {
                    Debug.Log("Staff Sprite Renderer is null!");
                }
            }
        }
    }
}