using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Asteroids")]
    [SerializeField] private int asteroidsConsumed = 0;
    [SerializeField] private int asteroidsToWin = 100;
    [SerializeField] private int currentAsteroidsAlive = 0;
    [SerializeField] private int maxAsteroidsAlive = 200;

    private bool gameWon = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool CanSpawnAsteroid()
    {
        return currentAsteroidsAlive < maxAsteroidsAlive && !gameWon;
    }

    public void RegisterAsteroidSpawned()
    {
        currentAsteroidsAlive++;
    }

    public void RegisterAsteroidDestroyed()
    {
        currentAsteroidsAlive--;

        if (currentAsteroidsAlive < 0)
        {
            currentAsteroidsAlive = 0;
        }
    }

    public void RegisterAsteroidConsumedByBlackHole()
    {
        asteroidsConsumed++;
        RegisterAsteroidDestroyed();

        Debug.Log("Asteroids consumed: " + asteroidsConsumed + " / " + asteroidsToWin);

        if (asteroidsConsumed >= asteroidsToWin && !gameWon)
        {
            gameWon = true;
            Debug.Log("Sieg! Das Schwarze Loch hat genug Asteroiden gefressen.");
        }
    }

    public int GetAsteroidsConsumed()
    {
        return asteroidsConsumed;
    }

    public int GetCurrentAsteroidsAlive()
    {
        return currentAsteroidsAlive;
    }

    public int GetMaxAsteroidsAlive()
    {
        return maxAsteroidsAlive;
    }

    public bool HasWon()
    {
        return gameWon;
    }
}