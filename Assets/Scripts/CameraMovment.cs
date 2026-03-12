using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private Transform target;          // Objekt dem die Kamera folgt
    [SerializeField] private BoxCollider2D boundsCollider; // Begrenzung der Spielwelt

    [Header("Z")]
    [SerializeField] private float zOffset = -10f;      // Abstand der Kamera zur Szene

    [Header("Zoom On Speed")]
    [SerializeField] private float minZoom = 5f;
    [SerializeField] private float maxZoom = 9f;
    [SerializeField] private float zoomLerpSpeed = 4f;
    [SerializeField] private float speedForMaxZoom = 8f;

    private Camera cam;
    private Rigidbody2D targetRb;

    private float halfHeight;
    private float halfWidth;

    private Bounds bounds;

    private void Start()
    {
        // Kamera-Komponente holen
        cam = GetComponent<Camera>();

        // Rigidbody vom Ziel holen, um Geschwindigkeit für Zoom zu messen
        if (target != null)
            targetRb = target.GetComponent<Rigidbody2D>();

        // Bounds der Spielwelt einmal speichern (ändern sich nicht)
        if (boundsCollider != null)
            bounds = boundsCollider.bounds;

        UpdateCameraExtents();
    }

    private void LateUpdate()
    {
        // Ohne Ziel oder Bounds soll die Kamera nichts machen
        if (!target || !boundsCollider) return;

        HandleZoom();

        // Zielposition der Kamera (immer auf Spieler zentriert)
        Vector3 desired = new Vector3(
            target.position.x,
            target.position.y,
            zOffset
        );

        // Kamera darf die Levelgrenzen nicht verlassen
        float clampedX = Mathf.Clamp(
            desired.x,
            bounds.min.x + halfWidth,
            bounds.max.x - halfWidth
        );

        float clampedY = Mathf.Clamp(
            desired.y,
            bounds.min.y + halfHeight,
            bounds.max.y - halfHeight
        );

        transform.position = new Vector3(clampedX, clampedY, zOffset);
    }

    private void HandleZoom()
    {
        // Ohne Rigidbody keine Geschwindigkeit = kein Zoom
        if (targetRb == null) return;

        // Geschwindigkeit des Spielers bestimmen
        float speed = targetRb.linearVelocity.magnitude;

        // Wert zwischen 0 und 1 abhängig von Speed
        float t = Mathf.Clamp01(speed / speedForMaxZoom);

        // Zoom zwischen min und max interpolieren
        float targetZoom = Mathf.Lerp(minZoom, maxZoom, t);

        // Weicher Zoom statt sofortigem Wechsel
        cam.orthographicSize = Mathf.Lerp(
            cam.orthographicSize,
            targetZoom,
            zoomLerpSpeed * Time.deltaTime
        );
    }

    private void UpdateCameraExtents()
    {
        // Hälfte der sichtbaren Kamerahöhe
        halfHeight = cam.orthographicSize;

        // Breite hängt von Aspect Ratio ab
        halfWidth = halfHeight * cam.aspect;
    }
}