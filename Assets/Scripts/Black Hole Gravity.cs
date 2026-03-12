using UnityEngine;

public class BlackHoleGravity : MonoBehaviour
{
    [Header("Gravity Settings")]
    [SerializeField] private float gravityStrength = 30f; // Grundstärke der Anziehung
    [SerializeField] private float maxForce = 80f;        // Begrenzung, damit die Physik nicht explodiert
    [SerializeField] private float killRadius = 0.6f;     // Radius, bei dem Objekte zerstört werden

    private void OnTriggerStay2D(Collider2D other)
    {
        // Nur Objekte mit Rigidbody können beeinflusst werden
        Rigidbody2D rb = other.attachedRigidbody;
        if (!rb) return;

        // Richtung vom Objekt zum schwarzen Loch
        Vector2 toHole = (Vector2)transform.position - rb.position;
        float dist = toHole.magnitude;

        // Wenn Objekt im Event Horizon ist -> zerstören
        if (dist <= killRadius)
        {
            // Nur Asteroiden sollen gezählt werden
            if (rb.CompareTag("Asteroid"))
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.RegisterAsteroidConsumedByBlackHole();
                }
            }

            Destroy(rb.gameObject);
            return;
        }

        // Normalisierte Richtung zur Mitte
        // Mathf.Max verhindert Division durch 0
        Vector2 dir = toHole / Mathf.Max(dist, 0.001f);

        // Gravitation wird stärker je näher das Objekt ist
        // dist wird begrenzt, damit die Kraft nicht unendlich groß wird
        float force = gravityStrength / Mathf.Max(dist, 0.5f);

        // Kraft begrenzen für stabile Physik
        force = Mathf.Min(force, maxForce);

        // Kraft zur Mitte hinzufügen
        rb.AddForce(dir * force, ForceMode2D.Force);
    }
}