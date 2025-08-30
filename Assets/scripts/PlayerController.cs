using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 3f;
    public float boundaryLeft = -8f;
    public float boundaryRight = 8f;
    public float boundaryTop = 4f;
    public float boundaryBottom = -4f;

    [Header("Shooting Settings")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 0.5f;
    private float nextFireTime;

    [Header("Player Stats")]
    public int maxHealth = 100;
    public int currentHealth;
    public int maxMana = 100;
    public int currentMana;
    public int manaCostPerShot = 10; // How much mana each shot costs

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;
        currentMana = maxMana;
    }

    void Update()
    {
        HandleMovement();
        HandleShooting();
    }

    void HandleMovement()
    {
        // Get input for both horizontal and vertical movement
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        
        // Calculate movement (now works in all directions)
        Vector2 movement = new Vector2(horizontalInput * moveSpeed, verticalInput * moveSpeed);
        
        // Apply movement to rigidbody
        rb.velocity = movement;
        
        // If no input, stop moving
        if (horizontalInput == 0 && verticalInput == 0)
        {
            rb.velocity = Vector2.zero;
        }
        
        // Clamp position to boundaries
        Vector3 clampedPosition = transform.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, boundaryLeft, boundaryRight);
        clampedPosition.y = Mathf.Clamp(clampedPosition.y, boundaryBottom, boundaryTop);
        transform.position = clampedPosition;
    }

    void HandleShooting()
    {
        // Check if fire button is pressed, enough time has passed, and enough mana
        if (Input.GetButton("Fire1") && Time.time >= nextFireTime && currentMana >= manaCostPerShot)
        {
            FireProjectile();
            nextFireTime = Time.time + fireRate;
            currentMana -= manaCostPerShot; // Spend mana
        }
    }

    void FireProjectile()
    {
        if (projectilePrefab != null)
        {
            // Get the aiming direction from the WizardAnimator
            WizardAnimator animator = GetComponent<WizardAnimator>();
            if (animator != null)
            {
                Vector2 shootingDirection = animator.GetAimingDirection();
                
                // Normalize the direction to remove distance influence
                Vector2 normalizedDirection = shootingDirection.normalized;
                
                // Create projectile at player position
                GameObject projectile = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                
                // Add force in the shooting direction (using fixed speed)
                Rigidbody2D projectileRb = projectile.GetComponent<Rigidbody2D>();
                if (projectileRb != null)
                {
                    projectileRb.AddForce(normalizedDirection * 10f, ForceMode2D.Impulse);
                }
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        // Flash red when taking damage
        StartCoroutine(FlashRed());
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    System.Collections.IEnumerator FlashRed()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
    }

    void Die()
    {
        // Game over logic
        Debug.Log("Player died!");
        // You can add game over screen or restart logic here
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Handle collisions with enemies
        if (other.CompareTag("Enemy"))
        {
            TakeDamage(10);
            Destroy(other.gameObject);
        }
    }

    // Add mana regeneration
    void FixedUpdate()
    {
        // Regenerate mana over time
        if (currentMana < maxMana)
        {
            currentMana += 1; // Regenerate 1 mana per physics frame
            currentMana = Mathf.Min(currentMana, maxMana); // Don't exceed max mana
        }
    }
}