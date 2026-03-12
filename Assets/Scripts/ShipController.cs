using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ShipController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float forwardAcceleration = 10f;
    [SerializeField] private float reverseAcceleration = 8f;
    [SerializeField] private float brakePower = 14f;
    [SerializeField] private float maxForwardSpeed = 8f;
    [SerializeField] private float maxReverseSpeed = 4f;

    [Header("Steering")]
    [SerializeField] private float turnSpeed = 220f;
    [SerializeField] private float turnSmoothing = 12f;

    [Header("Drift")]
    [SerializeField] private float lateralDamping = 4f;
    [SerializeField] private float idleForwardDamping = 0.15f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 5;
    [SerializeField] private int currentHealth;

    private Rigidbody2D rb;

    private float engineSpeed;
    private float angVel;

    private bool prevS;
    private bool reverseArmed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.gravityScale = 0f;
        rb.linearDamping = 0f;
        rb.angularDamping = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        currentHealth = maxHealth;
    }

    private void FixedUpdate()
    {
        HandleMovement();
        HandleSteering();
        ApplyDriftDamping();
    }

    private void HandleMovement()
    {
        bool w = Input.GetKey(KeyCode.W);
        bool s = Input.GetKey(KeyCode.S);
        bool sDown = s && !prevS;

        float dt = Time.fixedDeltaTime;

        Vector2 forwardDir = transform.up;
        Vector2 rightDir = transform.right;

        float currentForwardVelocity = Vector2.Dot(rb.linearVelocity, forwardDir);
        float sideVelocity = Vector2.Dot(rb.linearVelocity, rightDir);

        if (w && !s)
        {
            reverseArmed = false;
            engineSpeed = Mathf.MoveTowards(engineSpeed, maxForwardSpeed, forwardAcceleration * dt);
        }
        else if (s && !w)
        {
            if (engineSpeed > 0f)
            {
                engineSpeed = Mathf.MoveTowards(engineSpeed, 0f, brakePower * dt);

                if (Mathf.Abs(engineSpeed) <= 0.05f)
                {
                    engineSpeed = 0f;
                    reverseArmed = true;
                }
            }
            else if (Mathf.Approximately(engineSpeed, 0f))
            {
                if (sDown && reverseArmed)
                {
                    engineSpeed = -0.01f;
                }
            }
            else
            {
                engineSpeed = Mathf.MoveTowards(engineSpeed, -maxReverseSpeed, reverseAcceleration * dt);
            }
        }
        else
        {
            if (engineSpeed > 0f)
            {
                engineSpeed = Mathf.MoveTowards(engineSpeed, 0f, idleForwardDamping * dt);
            }
            else if (engineSpeed < 0f)
            {
                engineSpeed = Mathf.MoveTowards(engineSpeed, 0f, brakePower * dt);
            }
        }

        float newForwardVelocity = Mathf.MoveTowards(currentForwardVelocity, engineSpeed, forwardAcceleration * dt);

        rb.linearVelocity = forwardDir * newForwardVelocity + rightDir * sideVelocity;

        prevS = s;
    }

    private void HandleSteering()
    {
        float input = 0f;

        if (Input.GetKey(KeyCode.A)) input = 1f;
        if (Input.GetKey(KeyCode.D)) input = -1f;

        float dt = Time.fixedDeltaTime;

        float targetAngVel = input * turnSpeed;
        angVel = Mathf.Lerp(angVel, targetAngVel, turnSmoothing * dt);
        rb.angularVelocity = angVel;
    }

    private void ApplyDriftDamping()
    {
        if (lateralDamping <= 0f) return;

        float dt = Time.fixedDeltaTime;

        Vector2 vel = rb.linearVelocity;
        Vector2 forwardDir = transform.up;
        Vector2 rightDir = transform.right;

        float forward = Vector2.Dot(vel, forwardDir);
        float side = Vector2.Dot(vel, rightDir);

        side = Mathf.Lerp(side, 0f, lateralDamping * dt);

        rb.linearVelocity = forwardDir * forward + rightDir * side;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }
}