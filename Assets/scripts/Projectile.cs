using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    public int damage = 25;
    public float speed = 10f;
    public float lifetime = 3f;
    public bool isPlayerProjectile = true;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        
        // Destroy projectile after lifetime
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // Move projectile in the direction it was fired
        if (isPlayerProjectile)
        {
            transform.Translate(Vector2.up * speed * Time.deltaTime);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Player projectiles hit enemies
        if (isPlayerProjectile && other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        
        // Enemy projectiles hit player
        if (!isPlayerProjectile && other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        
        // Destroy projectile if it hits walls or other obstacles
        if (other.CompareTag("Wall") || other.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }

    void OnBecameInvisible()
    {
        // Destroy projectile if it goes off screen
        Destroy(gameObject);
    }
}