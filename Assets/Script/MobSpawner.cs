using UnityEngine;

public class MobSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnInterval = 2f;
    public bool isSpawning = true;

    private float timer = 0f;

    void Update()
    {
        if (!isSpawning) return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            timer = 0f;
            Vector2 spawnPos = new Vector2(Random.Range(-8f, 8f), Random.Range(-4f, 4f));
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
        }
    }
}
