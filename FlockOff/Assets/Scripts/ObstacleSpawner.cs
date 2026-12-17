using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject[] prefabs;
    public float spawnInterval = 2f;
    public float minSpawnInterval = 0.5f;
    public float difficultyIncrease = 0.05f;
    public float spawnX = 12f;
    public float minY = -3f;
    public float maxY = 3f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObject();
            timer = 0f;

            spawnInterval -= difficultyIncrease;
            spawnInterval = Mathf.Max(spawnInterval, minSpawnInterval);
        }
    }

    void SpawnObject()
    {
        if (prefabs.Length == 0)
            return;

        int randomIndex = Random.Range(0, prefabs.Length);
        float randomY = Random.Range(minY, maxY);
        Vector3 spawnPosition = new Vector3(spawnX, randomY, 0f);

        Instantiate(prefabs[randomIndex], spawnPosition, Quaternion.identity);
    }
}
