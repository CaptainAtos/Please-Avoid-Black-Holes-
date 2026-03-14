using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 3f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    void FixedUpdate()
    {

        // Richtung zum Spieler
        Vector2 direction = ((Vector2)player.position - rb.position).normalized;

        // Winkel berechnen
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Gegner drehen
        rb.rotation = angle - 90f;

        // Gegner bewegen
        rb.linearVelocity = direction * moveSpeed;
    }
}