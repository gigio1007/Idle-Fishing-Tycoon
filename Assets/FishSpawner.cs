using UnityEngine;

public class FishSpawner : MonoBehaviour
{
    public GameObject fishPrefab;

    public float minX = 10f;
    public float maxX = 20f;
    public float minY = -5f;
    public float maxY = 5f;

    public int fishCount = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnFish();
    }

    void SpawnFish()
    {
        for (int i = 0; i < fishCount; i++)
        {
            float randomX = Random.Range(minX, maxX);
            float randomY = Random.Range(minY, maxY);
            Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);

            Instantiate(fishPrefab, spawnPosition, Quaternion.identity);
        }
    }
}
