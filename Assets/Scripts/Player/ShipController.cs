using UnityEngine;

public class ShipController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveForce = 8f;
    [SerializeField] private float turboForce = 14f;
    [SerializeField] private float turnSpeed = 200f;
    [SerializeField] private float maxSpeed = 8f;
    [SerializeField] private float maxTurboSpeed = 13f;

    [Header("Turbo")]
    [SerializeField] private float turboDuration = 3f;
    [SerializeField] private float turboCooldown = 7f;

    private Rigidbody2D rb;

    private float turboTimeLeft;
    private float turboCooldownTimer;
    private bool isTurboActive;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        turboTimeLeft = turboDuration;
    }

    private void FixedUpdate()
    {
        UpdateTurbo();
        MoveShip();
        TurnShip();
        LimitSpeed();
    }

    private void UpdateTurbo()
    {
        bool wantsTurbo = Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.W);

        if (turboCooldownTimer > 0f)
        {
            turboCooldownTimer -= Time.fixedDeltaTime;
        }

        if (wantsTurbo && turboCooldownTimer <= 0f && turboTimeLeft > 0f)
        {
            isTurboActive = true;
            turboTimeLeft -= Time.fixedDeltaTime;

            if (turboTimeLeft <= 0f)
            {
                turboTimeLeft = 0f;
                isTurboActive = false;
                turboCooldownTimer = turboCooldown;
            }
        }
        else
        {
            isTurboActive = false;
        }

        if (turboCooldownTimer <= 0f && turboTimeLeft <= 0f)
        {
            turboTimeLeft = turboDuration;
        }
    }

    private void MoveShip()
    {
        if (Input.GetKey(KeyCode.W))
        {
            if (isTurboActive)
            {
                rb.AddForce(transform.up * turboForce);
            }
            else
            {
                rb.AddForce(transform.up * moveForce);
            }
        }

        if (Input.GetKey(KeyCode.S))
        {
            rb.AddForce(-transform.up * moveForce);
        }
    }

    private void TurnShip()
    {
        float turnInput = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            turnInput = 1f;
        }

        if (Input.GetKey(KeyCode.D))
        {
            turnInput = -1f;
        }

        rb.angularVelocity = turnInput * turnSpeed;
    }

    private void LimitSpeed()
    {
        float currentMaxSpeed = isTurboActive ? maxTurboSpeed : maxSpeed;

        if (rb.linearVelocity.magnitude > currentMaxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * currentMaxSpeed;
        }
    }

    public bool IsTurboActive()
    {
        return isTurboActive;
    }

    public float GetTurboTimeLeft()
    {
        return turboTimeLeft;
    }

    public float GetTurboCooldownTimer()
    {
        return turboCooldownTimer;
    }

    public float GetTurboDuration()
    {
        return turboDuration;
    }

    public float GetTurboCooldown()
    {
        return turboCooldown;
    }
}