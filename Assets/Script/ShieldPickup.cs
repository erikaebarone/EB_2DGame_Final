using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerShield shield = other.GetComponent<PlayerShield>();

        if (shield != null)
        {
            shield.ActivateShield();
            Destroy(gameObject);
        }
    }
}