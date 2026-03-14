using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    [Header("Spawn")]
    [SerializeField] private GameObject asteroidPrefab;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float randomOffset = 1f;

    private float spawnTimer;

    private void Start()
    {
        spawnTimer = spawnInterval;
    }

    private void Update()
    {
        if (asteroidPrefab == null) return;
        if (GameManager.Instance == null) return;
        if (!GameManager.Instance.CanSpawnAsteroid()) return;

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnAsteroid();
            spawnTimer = spawnInterval + Random.Range(-randomOffset, randomOffset);

            if (spawnTimer < 0.2f)
            {
                spawnTimer = 0.2f;
            }
        }
    }

    private void SpawnAsteroid()
    {
        Instantiate(asteroidPrefab, transform.position, transform.rotation);
        GameManager.Instance.RegisterAsteroidSpawned();
    }
}