using UnityEngine;

public class SafeZone : MonoBehaviour
{
    public MobSpawner spawner;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            spawner.isSpawning = false;

            // Remove the enemies that are already on screen
            Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
            foreach (Enemy e in enemies)
            {
                Destroy(e.gameObject);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            spawner.isSpawning = true;
        }
    }
}
