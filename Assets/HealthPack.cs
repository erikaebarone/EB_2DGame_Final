using UnityEngine;

public class HealthPack : MonoBehaviour
{
    public PlayerHealth playerHealth;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealth = other.GetComponentInParent<PlayerHealth>();

            if (playerHealth == null) return;

            if (playerHealth.health < 100)
            {
                playerHealth.health += 10;

                if (playerHealth.health > 100)
                {
                    playerHealth.health = 100;
                }
            }

            Destroy(gameObject);
        }
    }
}