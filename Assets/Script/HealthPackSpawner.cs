
using UnityEngine;

public class HealthPackSpawner : MonoBehaviour
{
    public GameObject healthPackPrefab;
    public float spawnInterval = 5f;

    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;

            Vector2 spawnPos = new Vector2(
                Random.Range(-5.5f, 8f),
                Random.Range(-4f, 4f)
            );

            Instantiate(healthPackPrefab,
                spawnPos, Quaternion.identity);
        }
    }
}
