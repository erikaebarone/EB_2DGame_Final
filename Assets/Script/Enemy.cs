using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int enemyHealth = 10;
    public int damage = 10;
    public int scoreValue = 10;

    private bool isDead = false;

    void Update()
    {
        Death();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Sword"))
        {
            enemyHealth -= 10;
        }

        if (other.CompareTag("Player"))
        {
            DamagePlayer(other);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            DamagePlayer(collision.collider);
        }
    }

    void DamagePlayer(Collider2D other)
    {
        if (isDead) return;

        PlayerShield shield = other.GetComponentInParent<PlayerShield>();

        if (shield != null && shield.isShieldActive)
        {
            return;
        }

        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.health = Mathf.Max(0, playerHealth.health - damage);

            isDead = true;
            Destroy(gameObject);
        }
    }

    void Death()
    {
        if (enemyHealth <= 0)
        {
            KillEnemy();
        }
    }

    void KillEnemy()
    {
        if (isDead) return;

        isDead = true;

        PlayerScore playerScore = FindFirstObjectByType<PlayerScore>();

        if (playerScore != null)
        {
            playerScore.AddScore(scoreValue);
        }

        Destroy(gameObject);
    }
}