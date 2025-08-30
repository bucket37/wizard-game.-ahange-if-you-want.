using UnityEngine;

public class HealthManaIndicator : MonoBehaviour
{
    [Header("Indicator Settings")]
    public Transform player;
    
    [Header("Visual Settings")]
    public Color manaColor = Color.blue;
    public Color healthColor = Color.red;
    public Color emptyColor = Color.gray;
    
    [Header("Split Circle Sprites")]
    public SpriteRenderer topHalf; // Mana (top half of circle)
    public SpriteRenderer bottomHalf; // Health (bottom half of circle)
    
    private PlayerController playerController;
    private Camera mainCamera;

    void Start()
    {
        playerController = player.GetComponent<PlayerController>();
        mainCamera = Camera.main;
        
        // Hide the actual mouse cursor
        Cursor.visible = false;
    }

    void Update()
    {
        UpdatePosition();
        UpdateVisuals();
    }

    void UpdatePosition()
    {
        // Get mouse position and convert to world position
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0; // Keep it on the 2D plane
        
        // Position the indicator at the exact mouse position
        transform.position = mousePosition;
    }

    void UpdateVisuals()
    {
        if (playerController != null)
        {
            // Calculate health and mana percentages
            float healthPercent = (float)playerController.currentHealth / playerController.maxHealth;
            float manaPercent = (float)playerController.currentMana / playerController.maxMana;
            
            // Update top half (mana)
            if (topHalf != null)
            {
                // Set color based on mana level
                if (manaPercent > 0)
                {
                    topHalf.color = manaColor;
                    // Scale the top half based on mana percentage
                    float manaScale = Mathf.Lerp(0.1f, 1f, manaPercent);
                    topHalf.transform.localScale = new Vector3(manaScale, manaScale * 0.5f, 1);
                }
                else
                {
                    topHalf.color = emptyColor;
                    topHalf.transform.localScale = new Vector3(0.1f, 0.05f, 1);
                }
            }
            
            // Update bottom half (health)
            if (bottomHalf != null)
            {
                // Set color based on health level
                if (healthPercent > 0)
                {
                    bottomHalf.color = healthColor;
                    // Scale the bottom half based on health percentage
                    float healthScale = Mathf.Lerp(0.1f, 1f, healthPercent);
                    bottomHalf.transform.localScale = new Vector3(healthScale, healthScale * 0.5f, 1);
                }
                else
                {
                    bottomHalf.color = emptyColor;
                    bottomHalf.transform.localScale = new Vector3(0.1f, 0.05f, 1);
                }
            }
        }
    }

    void OnDestroy()
    {
        // Show the cursor again when the game ends
        Cursor.visible = true;
    }
}