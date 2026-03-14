using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("EnemySpawn")]
    [SerializeField] private GameObject Enemy1Prefab;
    [SerializeField] private float spawnInterval = 3f;
    [SerializeField] private float rotationSpeed = 90f;

    private float spawnTimer;

    void Start()
    {
        spawnTimer = spawnInterval;    
    }

    void Update()
    {
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f) 
        {
            SpawnEnemy();
            spawnTimer = spawnInterval + 0.2f;
        }
    }

    private void SpawnEnemy() 
    {
        Instantiate(Enemy1Prefab, transform.position, transform.rotation);
        // Gamemanager register Enemy 
    
    }

}
