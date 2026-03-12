using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public float minMoveSpeed = 2f;
    public float maxMoveSpeed = 5f;

    public float minRotationSpeed = -150f;
    public float maxRotationSpeed = 150f;

    public float minDirectionX = -1f;
    public float maxDirectionX = -0.2f;

    public float minDirectionY = -1f;
    public float maxDirectionY = 1f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        float moveSpeed = Random.Range(minMoveSpeed, maxMoveSpeed);
        float rotationSpeed = Random.Range(minRotationSpeed, maxRotationSpeed);

        Vector2 randomDirection = new Vector2(
            Random.Range(minDirectionX, maxDirectionX),
            Random.Range(minDirectionY, maxDirectionY)
        ).normalized;

        rb.linearVelocity = randomDirection * moveSpeed;
        rb.angularVelocity = rotationSpeed;
    }

    void Update()
    {
        if (transform.position.x < -200f || transform.position.x > 200f ||
            transform.position.y < -200f || transform.position.y > 200f)
        {
            Destroy(gameObject);
        }
    }

    private void OnParticleCollision(GameObject other)
    {
        Destroy(gameObject);
    }
}